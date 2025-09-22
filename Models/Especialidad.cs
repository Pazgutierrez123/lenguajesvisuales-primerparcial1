namespace CitasMedicas.Models
{
    public class Especialidad
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public ICollection<MedicoEspecialidad> MedicoEspecialidades { get; set; } = new List<MedicoEspecialidad>();
    }

    public class MedicoEspecialidad
    {
        public int MedicoId { get; set; }
        public Medico? Medico { get; set; }
        public int EspecialidadId { get; set; }
        public Especialidad? Especialidad { get; set; }
    }
}
