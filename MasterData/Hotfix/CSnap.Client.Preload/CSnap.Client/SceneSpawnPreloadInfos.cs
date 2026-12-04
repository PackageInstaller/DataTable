using System.Collections.Generic;

namespace CSnap.Client;

public class SceneSpawnPreloadInfos : INativeArchive
{
	public SceneSpawnPreloadInfo[] infos;

	private Dictionary<int, int> _idMs2Index;

	public SceneSpawnPreloadInfo GetInfoByIdMs(uint idMs)
	{
		if (_idMs2Index.TryGetValue((int)idMs, out var value))
		{
			return infos[value];
		}
		return null;
	}

	public void Read(NativeByteReader reader)
	{
		int value = 0;
		reader.Serialize(ref value);
		infos = new SceneSpawnPreloadInfo[value];
		_idMs2Index = new Dictionary<int, int>(value);
		for (int i = 0; i < value; i++)
		{
			infos[i] = new SceneSpawnPreloadInfo();
			infos[i].Read(reader);
			_idMs2Index.Add(infos[i].idMs, i);
		}
	}

	public void Write(NativeByteWriter writer)
	{
		int value = infos.Length;
		writer.Serialize(ref value);
		for (int i = 0; i < value; i++)
		{
			infos[i].Write(writer);
		}
	}
}
