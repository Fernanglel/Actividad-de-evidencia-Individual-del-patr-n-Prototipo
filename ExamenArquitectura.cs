using System;

public class ExamenArquitectura : ExamenPrototype
    {
        public ExamenArquitectura()
        {
            _materia = "Arquitectura de Computadoras";
            _clave = "AC808";
            _salon = "0300";
        }

        public override ExamenPrototype Clone()
        {
            return (ExamenArquitectura)this.MemberwiseClone();
        }

        public override string VerExamen()
        {
            return $"Materia: {_materia} | Clave: {_clave} | Docente: {_docente} | Grupo: {_grupo} | Salón: {_salon}";
        }
    }