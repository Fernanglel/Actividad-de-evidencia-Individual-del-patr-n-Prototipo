 using System;

 public abstract class ExamenPrototype
    {
        protected string _materia;
        protected string _clave;
        protected string _docente;
        protected string _salon;
        protected string _grupo;

        public string Docente { set => _docente = value; }
        public string Grupo { set => _grupo = value; }

        public abstract ExamenPrototype Clone();
        public abstract string VerExamen();
    }