 using System;

public class ExamenInteligenciaArtificial : ExamenPrototype
    {
        public ExamenInteligenciaArtificial()
        {
            _materia = "Inteligencia Artificial";
            _clave = "IA505";
            _salon = "0305";
        }

        public override ExamenPrototype Clone()
        {
            return (ExamenInteligenciaArtificial)this.MemberwiseClone();
        }

        public override string VerExamen()
        {
            return $"Materia: {_materia} | Clave: {_clave} | Docente: {_docente} | Grupo: {_grupo} | Salón: {_salon}";
        }
    }