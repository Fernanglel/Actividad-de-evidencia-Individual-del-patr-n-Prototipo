 using System;

public class ExamenBaseDatos : ExamenPrototype
    {
        public ExamenBaseDatos()
        {
            _materia = "Base de Datos";
            _clave = "BD303";
            _salon = "9101";
        }

        public override ExamenPrototype Clone()
        {
            return (ExamenBaseDatos)this.MemberwiseClone();
        }

        public override string VerExamen()
        {
            return $"Materia: {_materia} | Clave: {_clave} | Docente: {_docente} | Grupo: {_grupo} | Salón: {_salon}";
        }
    }