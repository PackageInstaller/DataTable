using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSEnterDungeonScene : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__sceneId;

	private uint? __pbn__creatorId;

	private int? __pbn__pointId;

	[ProtoMember(1, Name = "scene_id")]
	public uint sceneId
	{
		get
		{
			return __pbn__sceneId.GetValueOrDefault();
		}
		set
		{
			__pbn__sceneId = value;
		}
	}

	[ProtoMember(2, Name = "creator_id")]
	public uint creatorId
	{
		get
		{
			return __pbn__creatorId.GetValueOrDefault();
		}
		set
		{
			__pbn__creatorId = value;
		}
	}

	[ProtoMember(3, Name = "point_id")]
	public int pointId
	{
		get
		{
			return __pbn__pointId.GetValueOrDefault();
		}
		set
		{
			__pbn__pointId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetSceneId(uint sceneId)
	{
		if (!ProtoPoolBase.CheckDefault(sceneId))
		{
			this.sceneId = sceneId;
		}
	}

	public bool ShouldSerializeSceneId()
	{
		return __pbn__sceneId.HasValue;
	}

	public void ResetSceneId()
	{
		__pbn__sceneId = null;
	}

	public void SetCreatorId(uint creatorId)
	{
		if (!ProtoPoolBase.CheckDefault(creatorId))
		{
			this.creatorId = creatorId;
		}
	}

	public bool ShouldSerializeCreatorId()
	{
		return __pbn__creatorId.HasValue;
	}

	public void ResetCreatorId()
	{
		__pbn__creatorId = null;
	}

	public void SetPointId(int pointId)
	{
		if (!ProtoPoolBase.CheckDefault(pointId))
		{
			this.pointId = pointId;
		}
	}

	public bool ShouldSerializePointId()
	{
		return __pbn__pointId.HasValue;
	}

	public void ResetPointId()
	{
		__pbn__pointId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetSceneId();
		ResetCreatorId();
		ResetPointId();
	}
}
