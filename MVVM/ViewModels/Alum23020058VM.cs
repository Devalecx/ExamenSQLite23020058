using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bogus;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ExamenSQLite23020058.MVVM.Models;
using ExamenSQLite23020058.Services;
using System.Collections.ObjectModel;

namespace ExamenSQLite23020058.MVVM.ViewModels
{
    public partial class Alum23020058VM : ObservableObject
    {
        private readonly DatabaseService _databaseService;

        // Colección para la lista en pantalla
        public ObservableCollection<Alum23020058> ListaAlumnos { get; set; } = new();

        // Propiedad para el alumno actual (Binding)
        [ObservableProperty]
        private Alum23020058 actualAlumno;

        public Alum23020058VM(DatabaseService databaseService)
        {
            _databaseService = databaseService;
            GenerarNuevoAlumno(); // Inicializa el formulario
            Task.Run(async () => await Refresh()); // Carga datos iniciales
        }

        private void GenerarNuevoAlumno()
        {
            // Usamos Bogus como pide el PDF para generar datos falsos
            var faker = new Faker();
            ActualAlumno = new Alum23020058
            {
                Nombre = faker.Person.FullName,
                Direccion = faker.Address.StreetAddress(),
                Telefono = faker.Phone.PhoneNumber("###-###-####"),
                Edad = faker.Random.Int(18, 60)
            };
        }

        [RelayCommand]
        public async Task Guardar()
        {
            if (ActualAlumno == null) return;

            await _databaseService.SaveAsync(ActualAlumno);
            await Refresh();

            // Reseteamos para agregar otro
            GenerarNuevoAlumno();
        }

        [RelayCommand]
        public async Task Eliminar(Alum23020058 alumno)
        {
            if (alumno == null) return;

            bool confirm = await Shell.Current.DisplayAlert("Eliminar",
                $"¿Borrar a {alumno.Nombre}?", "Sí", "No");

            if (confirm)
            {
                await _databaseService.DeleteAsync(alumno);
                await Refresh();
            }
        }

        [RelayCommand]
        public void Seleccionar(Alum23020058 alumno)
        {
            // Al tocar un elemento de la lista, lo ponemos en los Entry para editar
            if (alumno != null)
            {
                ActualAlumno = alumno;
            }
        }

        private async Task Refresh()
        {
            var datos = await _databaseService.GetAllAsync();
            MainThread.BeginInvokeOnMainThread(() =>
            {
                ListaAlumnos.Clear();
                foreach (var item in datos)
                    ListaAlumnos.Add(item);
            });
        }
    }
}