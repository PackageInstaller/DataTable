namespace CSnap.Client;

public class SceneSpawnPreloadInfo : INativeArchive
{
	public int idMs;

	public int[] monsterIds;

	public int[] monsterCounts;

	public int[] interactIds;

	public int[] interactCounts;

	public void Read(NativeByteReader reader)
	{
		reader.Serialize(ref idMs);
		int value = 0;
		reader.Serialize(ref value);
		monsterIds = new int[value];
		monsterCounts = new int[value];
		for (int i = 0; i < value; i++)
		{
			reader.Serialize(ref monsterIds[i]);
			reader.Serialize(ref monsterCounts[i]);
		}
		reader.Serialize(ref value);
		interactIds = new int[value];
		interactCounts = new int[value];
		for (int j = 0; j < value; j++)
		{
			reader.Serialize(ref interactIds[j]);
			reader.Serialize(ref interactCounts[j]);
		}
	}

	public void Write(NativeByteWriter writer)
	{
		writer.Serialize(ref idMs);
		int value = monsterIds.Length;
		writer.Serialize(ref value);
		for (int i = 0; i < value; i++)
		{
			writer.Serialize(ref monsterIds[i]);
			writer.Serialize(ref monsterCounts[i]);
		}
		value = interactIds.Length;
		writer.Serialize(ref value);
		for (int j = 0; j < value; j++)
		{
			writer.Serialize(ref interactIds[j]);
			writer.Serialize(ref interactCounts[j]);
		}
	}
}
