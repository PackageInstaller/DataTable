using Lens.Framework;
using Lens.Gameplay.UI;
using ProtoBuf;
using Protocal.Cs;

namespace Azur.Gameplay.WorldPlayable;

[ProtoContract]
public class BooleanArchiveInfo : PlayableArchiveInfoBase, IPlayableArchivePersistence, IPlayableArchiveInfo, IClass, IStoreData<PlayableSaveData>
{
	public bool flag;

	public override int infoVersion => 1;

	public override EArchiveInfoType infoType => EArchiveInfoType.PlayableBoolean;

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
	public bool protoFlag
	{
		get
		{
			return flag;
		}
		set
		{
			flag = value;
		}
	}

	public override void OnReset()
	{
		flag = false;
		base.OnReset();
	}
}
