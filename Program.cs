using System;

namespace PatronPrototypeExamenes
{
    class Program
    {
        static void Main(string[] args)
        {
            ExamenPrototype patrones = new ExamenPatrones();
            ExamenPrototype programacion = new ExamenProgramacion();
            ExamenPrototype bd = new ExamenBaseDatos();
            ExamenPrototype redes = new ExamenRedes();
            ExamenPrototype ia = new ExamenInteligenciaArtificial();
            ExamenPrototype matematicas = new ExamenMatematicas();
            ExamenPrototype so = new ExamenSistemasOperativos();
            ExamenPrototype arq = new ExamenArquitectura();

            ExamenPrototype examen1 = patrones.Clone();
            examen1.Docente = "Maribel";
            examen1.Grupo = "3A";
            Console.WriteLine(examen1.VerExamen());

            ExamenPrototype examen2 = patrones.Clone();
            examen2.Docente = "MIsael";
            examen2.Grupo = "3B";
            Console.WriteLine(examen2.VerExamen());

            ExamenPrototype examen3 = programacion.Clone();
            examen3.Docente = "Cesar";
            examen3.Grupo = "2A";
            Console.WriteLine(examen3.VerExamen());

            ExamenPrototype examen4 = bd.Clone();
            examen4.Docente = "Luis";
            examen4.Grupo = "4A";
            Console.WriteLine(examen4.VerExamen());

            ExamenPrototype examen5 = redes.Clone();
            examen5.Docente = "Angel";
            examen5.Grupo = "5A";
            Console.WriteLine(examen5.VerExamen());

            ExamenPrototype examen6 = ia.Clone();
            examen6.Docente = "Polo";
            examen6.Grupo = "6A";
            Console.WriteLine(examen6.VerExamen());

            ExamenPrototype examen7 = matematicas.Clone();
            examen7.Docente = "Chavira";
            examen7.Grupo = "1A";
            Console.WriteLine(examen7.VerExamen());

            ExamenPrototype examen8 = so.Clone();
            examen8.Docente = "Pancrasio";
            examen8.Grupo = "4B";
            Console.WriteLine(examen8.VerExamen());

            Console.ReadKey();
        }
    }

}