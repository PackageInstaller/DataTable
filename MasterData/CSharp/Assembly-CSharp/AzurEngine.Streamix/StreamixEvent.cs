namespace AzurEngine.Streamix;

public struct StreamixEvent
{
	public int Frame;

	public int SequenceId;

	public StreamixEventType Type;

	public int InstanceIndex;

	public int InstanceGeneration;

	public int ArchetypeId;

	public int Payload0;

	public int Payload1;
}
