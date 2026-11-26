using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class TimeScaleInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__entityUuid;

	private float? __pbn__timeScale;

	[ProtoMember(1, Name = "entity_uuid")]
	public ulong entityUuid
	{
		get
		{
			return __pbn__entityUuid.GetValueOrDefault();
		}
		set
		{
			__pbn__entityUuid = value;
		}
	}

	[ProtoMember(2, Name = "time_scale")]
	public float timeScale
	{
		get
		{
			return __pbn__timeScale.GetValueOrDefault();
		}
		set
		{
			__pbn__timeScale = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetEntityUuid(ulong entityUuid)
	{
		if (!ProtoPoolBase.CheckDefault(entityUuid))
		{
			this.entityUuid = entityUuid;
		}
	}

	public bool ShouldSerializeEntityUuid()
	{
		return __pbn__entityUuid.HasValue;
	}

	public void ResetEntityUuid()
	{
		__pbn__entityUuid = null;
	}

	public void SetTimeScale(float timeScale)
	{
		if (!ProtoPoolBase.CheckDefault(timeScale))
		{
			this.timeScale = timeScale;
		}
	}

	public bool ShouldSerializeTimeScale()
	{
		return __pbn__timeScale.HasValue;
	}

	public void ResetTimeScale()
	{
		__pbn__timeScale = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetEntityUuid();
		ResetTimeScale();
	}
}
