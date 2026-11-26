using Lens.Framework;
using Lens.Gameplay.UI;
using ProtoBuf;
using Protocal.Cs;

namespace Azur.Gameplay.WorldPlayable;

[ProtoContract]
public class StepArchiveInfo : PlayableArchiveInfoBase, IPlayableArchivePersistence, IPlayableArchiveInfo, IClass, IStoreData<PlayableSaveData>
{
	public uint step;

	public override int infoVersion => 1;

	public override EArchiveInfoType infoType => EArchiveInfoType.PlayableStep;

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
	public uint protoStep
	{
		get
		{
			return step;
		}
		set
		{
			step = value;
		}
	}

	public override void OnReset()
	{
		step = 0u;
		base.OnReset();
	}
}
