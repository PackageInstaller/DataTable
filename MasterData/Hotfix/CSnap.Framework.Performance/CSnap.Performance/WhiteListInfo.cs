namespace CSnap.Performance;

public class WhiteListInfo : INativeArchive
{
	public string deviceModel;

	public float score;

	public int mainThreadCpuAffinity;

	public int renderThreadCpuAffinity;

	public int jobWorkerThreadCpuAffinity;

	public int lobbyThreadCpuAffinity;

	public int inGameThreadCpuAffinity;

	public void Read(NativeByteReader reader)
	{
		reader.Serialize(ref deviceModel);
		reader.Serialize(ref score);
		reader.Serialize(ref mainThreadCpuAffinity);
		reader.Serialize(ref renderThreadCpuAffinity);
		reader.Serialize(ref jobWorkerThreadCpuAffinity);
		reader.Serialize(ref lobbyThreadCpuAffinity);
		reader.Serialize(ref inGameThreadCpuAffinity);
	}

	public void Write(NativeByteWriter writer)
	{
		writer.Serialize(ref deviceModel);
		writer.Serialize(ref score);
		writer.Serialize(ref mainThreadCpuAffinity);
		writer.Serialize(ref renderThreadCpuAffinity);
		writer.Serialize(ref jobWorkerThreadCpuAffinity);
		writer.Serialize(ref lobbyThreadCpuAffinity);
		writer.Serialize(ref inGameThreadCpuAffinity);
	}
}
