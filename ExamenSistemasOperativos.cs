 using System;

public class ExamenSistemasOperativos : ExamenPrototype
    {
        public ExamenSistemasOperativos()
        {
            _materia = "Sistemas Operativos";
            _clave = "SO707";
            _salon = "9204";
        }

        public override ExamenPrototype Clone()
        {
            return (ExamenSistemasOperativos)this.MemberwiseClone();
        }

        public override string VerExamen()
        {
            return $"Materia: {_materia} | Clave: {_clave} | Docente: {_docente} | Grupo: {_grupo} | Salón: {_salon}";
        }
    }