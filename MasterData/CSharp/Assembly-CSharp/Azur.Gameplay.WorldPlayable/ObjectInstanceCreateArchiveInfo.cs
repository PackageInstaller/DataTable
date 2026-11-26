using Lens.Framework;
using Lens.Gameplay.UI;
using ProtoBuf;
using Protocal.Cs;

namespace Azur.Gameplay.WorldPlayable;

[ProtoContract]
public class ObjectInstanceCreateArchiveInfo : PlayableArchiveInfoBase, IPlayableArchivePersistence, IPlayableArchiveInfo, IClass, IStoreData<PlayableSaveData>
{
	public enum EInstanceCreateOperateType
	{
		None,
		Create,
		Destroy
	}

	public int objectId;

	public EInstanceCreateOperateType createOperateType;

	public override int infoVersion => 1;

	public override EArchiveInfoType infoType => EArchiveInfoType.ObjectInstanceCreateState;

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
	public int protoObjectId
	{
		get
		{
			return objectId;
		}
		set
		{
			objectId = value;
		}
	}

	[ProtoMember(3)]
	public EInstanceCreateOperateType protoCreateOperateType
	{
		get
		{
			return createOperateType;
		}
		set
		{
			createOperateType = value;
		}
	}

	public override void OnReset()
	{
		objectId = 0;
		createOperateType = EInstanceCreateOperateType.None;
		base.OnReset();
	}
}
