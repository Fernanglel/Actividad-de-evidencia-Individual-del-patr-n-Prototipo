 using System;

public class ExamenMatematicas : ExamenPrototype
    {
        public ExamenMatematicas()
        {
            _materia = "Matemáticas";
            _clave = "MT101";
            _salon = "9301";
        }

        public override ExamenPrototype Clone()
        {
            return (ExamenMatematicas)this.MemberwiseClone();
        }

        public override string VerExamen()
        {
            return $"Materia: {_materia} | Clave: {_clave} | Docente: {_docente} | Grupo: {_grupo} | Salón: {_salon}";
        }
    }