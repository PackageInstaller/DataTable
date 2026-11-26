using Lens.Framework;
using Lens.Gameplay.UI;
using ProtoBuf;
using Protocal.Cs;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable;

[ProtoContract]
public class ObjectTransformArchiveInfo : PlayableArchiveInfoBase, IPlayableArchivePersistence, IPlayableArchiveInfo, IClass, IStoreData<PlayableSaveData>
{
	public int objectId;

	public Vector3 position;

	public Quaternion rotation;

	public override int infoVersion => 1;

	public override EArchiveInfoType infoType => EArchiveInfoType.ObjectTransform;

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
	public float positionX
	{
		get
		{
			return position.x;
		}
		set
		{
			position.x = value;
		}
	}

	[ProtoMember(4)]
	public float positionY
	{
		get
		{
			return position.y;
		}
		set
		{
			position.y = value;
		}
	}

	[ProtoMember(5)]
	public float positionZ
	{
		get
		{
			return position.z;
		}
		set
		{
			position.z = value;
		}
	}

	[ProtoMember(6)]
	public float rotationX
	{
		get
		{
			return rotation.x;
		}
		set
		{
			rotation.x = value;
		}
	}

	[ProtoMember(7)]
	public float rotationY
	{
		get
		{
			return rotation.y;
		}
		set
		{
			rotation.y = value;
		}
	}

	[ProtoMember(8)]
	public float rotationZ
	{
		get
		{
			return rotation.z;
		}
		set
		{
			rotation.z = value;
		}
	}

	[ProtoMember(9)]
	public float rotationW
	{
		get
		{
			return rotation.w;
		}
		set
		{
			rotation.w = value;
		}
	}

	public override void OnReset()
	{
		objectId = 0;
		position = Vector3.zero;
		rotation = Quaternion.identity;
		base.OnReset();
	}
}
