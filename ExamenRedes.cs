 using System;

 public class ExamenRedes : ExamenPrototype
    {
        public ExamenRedes()
        {
            _materia = "Redes";
            _clave = "RD404";
            _salon = "LD";
        }

        public override ExamenPrototype Clone()
        {
            return (ExamenRedes)this.MemberwiseClone();
        }

        public override string VerExamen()
        {
            return $"Materia: {_materia} | Clave: {_clave} | Docente: {_docente} | Grupo: {_grupo} | Salón: {_salon}";
        }
    }