 using System;

public class ExamenProgramacion : ExamenPrototype
    {
        public ExamenProgramacion()
        {
            _materia = "Programación";
            _clave = "PR202";
            _salon = "9303";
        }

        public override ExamenPrototype Clone()
        {
            return (ExamenProgramacion)this.MemberwiseClone();
        }

        public override string VerExamen()
        {
            return $"Materia: {_materia} | Clave: {_clave} | Docente: {_docente} | Grupo: {_grupo} | Salón: {_salon}";
        }
    }