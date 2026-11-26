using Lens.Framework;
using Lens.Gameplay.UI;
using Protocal.Cs;

namespace Azur.Gameplay.WorldPlayable;

public class PlayableArchivePersistentTempData : IStoreData<PlayableSaveData>, IClass
{
	public int playableId;

	public int archiveId;

	public byte[] data;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void Populate(PlayableSaveData saveData)
	{
		playableId = (int)saveData.playId;
		archiveId = (int)saveData.subId;
		data = saveData.saveData;
	}

	public void OnReset()
	{
		playableId = 0;
		archiveId = 0;
		data = null;
	}
}
