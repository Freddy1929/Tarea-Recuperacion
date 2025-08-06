using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using Tarea_Recuperacion.BaseDeDatos;
using Tarea_Recuperacion.Clase;

namespace Tarea_Recuperacion
{
    public static class Persistencia
    {
        private const string RUTA_ARCHIVO = "datos.bin";

        public static void GuardarDatos(DatosSistema datos)
        {
            using (FileStream fs = new FileStream(RUTA_ARCHIVO, FileMode.Create, FileAccess.Write))
            {
                BinaryFormatter bf = new BinaryFormatter();
                bf.Serialize(fs, datos);
            }
        }

        public static DatosSistema CargarDatos()
        {
            if (!File.Exists(RUTA_ARCHIVO))
                return new DatosSistema();

            using (FileStream fs = new FileStream(RUTA_ARCHIVO, FileMode.Open, FileAccess.Read))
            {
                BinaryFormatter bf = new BinaryFormatter();
                return (DatosSistema)bf.Deserialize(fs);
            }
        }
    }
}
