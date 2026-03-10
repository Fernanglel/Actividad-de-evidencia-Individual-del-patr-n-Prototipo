 using System;

public class ExamenPatrones : ExamenPrototype
    {
        public ExamenPatrones()
        {
            _materia = "Patrones de Diseño";
            _clave = "PD101";
            _salon = "91L2";
        }

        public override ExamenPrototype Clone()
        {
            return (ExamenPatrones)this.MemberwiseClone();
        }

        public override string VerExamen()
        {
            return $"Materia: {_materia} | Clave: {_clave} | Docente: {_docente} | Grupo: {_grupo} | Salón: {_salon}";
        }
    }