namespace CSnap.Performance;

public class DevicePerformance : INativeArchive
{
	public string name;

	public float normalScore;

	public void Read(NativeByteReader reader)
	{
		reader.Serialize(ref name);
		reader.Serialize(ref normalScore);
	}

	public void Write(NativeByteWriter writer)
	{
		writer.Serialize(ref name);
		writer.Serialize(ref normalScore);
	}
}
