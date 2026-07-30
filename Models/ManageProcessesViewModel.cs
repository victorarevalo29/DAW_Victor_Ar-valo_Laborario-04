namespace DAW_Victor_Arévalo_Laborario_04.Models;

public class ManageProcessesViewModel
{
    public int OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public List<ProcessCheckItem> AllProcesses { get; set; } = new();
}

public class ProcessCheckItem
{
    public int ProcessId { get; set; }
    public string ProcessName { get; set; } = string.Empty;
    public bool IsSelected { get; set; }
    public bool IsCompleted { get; set; }
}
