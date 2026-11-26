using Lens.Framework;
using Lens.Gameplay.UI;
using ProtoBuf;
using Protocal.Cs;

namespace Azur.Gameplay.WorldPlayable;

[ProtoContract]
public class CrashedAirshipArchiveInfo : PlayableArchiveInfoBase, IPlayableArchivePersistence, IPlayableArchiveInfo, IClass, IStoreData<PlayableSaveData>
{
	public int clueFlags;

	public override int infoVersion => 1;

	public override EArchiveInfoType infoType => EArchiveInfoType.CrashedAirship;

	[ProtoMember(1)]
	public int currentVersion
	{
		get
		{
			return infoVersion;
		}
		set
		{
		}
	}

	[ProtoMember(2)]
	public int protoClueFlags
	{
		get
		{
			return clueFlags;
		}
		set
		{
			clueFlags = value;
		}
	}

	public override void OnReset()
	{
		clueFlags = 0;
		base.OnReset();
	}
}
