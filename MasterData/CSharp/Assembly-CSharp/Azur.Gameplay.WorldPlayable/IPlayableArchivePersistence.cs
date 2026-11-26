using Lens.Framework;
using Lens.Gameplay.UI;
using Protocal.Cs;

namespace Azur.Gameplay.WorldPlayable;

public interface IPlayableArchivePersistence : IPlayableArchiveInfo, IClass, IStoreData<PlayableSaveData>
{
	void Decode(PlayableSaveData data)
	{
		if (playableId == data.playId && archiveId == data.subId)
		{
			OnDecode(data.saveData);
		}
	}

	void Decode(PlayableArchivePersistentTempData tempData)
	{
		if (playableId == tempData.playableId && archiveId == tempData.archiveId)
		{
			OnDecode(in tempData.data);
		}
	}

	protected void OnDecode(in byte[] bytes)
	{
		PlayableArchivePersistenceSerializer.Decode(this, in bytes);
	}

	void Encode(PlayableSaveData data)
	{
		if (data != null)
		{
			data.playId = (uint)playableId;
			data.subId = (uint)archiveId;
			data.saveData = OnEncode();
		}
	}

	protected byte[] OnEncode()
	{
		return PlayableArchivePersistenceSerializer.Encode(this);
	}

	void IStoreData<PlayableSaveData>.Populate(PlayableSaveData data)
	{
		Decode(data);
	}
}
