namespace CitasMedicas.Models
{
    public class Paciente
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Documento { get; set; } = string.Empty;
        public ICollection<Cita> Citas { get; set; } = new List<Cita>();
    }
}
