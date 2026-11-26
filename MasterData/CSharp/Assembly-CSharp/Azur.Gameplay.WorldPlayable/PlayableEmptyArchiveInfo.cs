using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Gameplay.UI;
using Protocal.Cs;

namespace Azur.Gameplay.WorldPlayable;

public class PlayableEmptyArchiveInfo : PlayableArchiveInfoBase, IPlayableArchivePersistence, IPlayableArchiveInfo, IClass, IStoreData<PlayableSaveData>
{
	public override int infoVersion => 0;

	public override EArchiveInfoType infoType => EArchiveInfoType.None;

	public void Populate(PlayableSaveData data)
	{
		MJLog.LogError("空存档不应该进行读档!玩法id:{0},存档id:{1}", playableId, archiveId, ELogModule.Playable);
	}

	void IPlayableArchivePersistence.OnDecode(in byte[] bytes)
	{
		MJLog.LogError("空存档不应该进行读档!玩法id:{0},存档id:{1}", playableId, archiveId, ELogModule.Playable);
	}

	byte[] IPlayableArchivePersistence.OnEncode()
	{
		return null;
	}
}
