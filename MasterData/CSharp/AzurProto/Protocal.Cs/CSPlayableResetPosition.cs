using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSPlayableResetPosition : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__playId;

	private uint? __pbn__objectId;

	[ProtoMember(1, Name = "play_id")]
	public uint playId
	{
		get
		{
			return __pbn__playId.GetValueOrDefault();
		}
		set
		{
			__pbn__playId = value;
		}
	}

	[ProtoMember(2, Name = "object_id")]
	public uint objectId
	{
		get
		{
			return __pbn__objectId.GetValueOrDefault();
		}
		set
		{
			__pbn__objectId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetPlayId(uint playId)
	{
		if (!ProtoPoolBase.CheckDefault(playId))
		{
			this.playId = playId;
		}
	}

	public bool ShouldSerializePlayId()
	{
		return __pbn__playId.HasValue;
	}

	public void ResetPlayId()
	{
		__pbn__playId = null;
	}

	public void SetObjectId(uint objectId)
	{
		if (!ProtoPoolBase.CheckDefault(objectId))
		{
			this.objectId = objectId;
		}
	}

	public bool ShouldSerializeObjectId()
	{
		return __pbn__objectId.HasValue;
	}

	public void ResetObjectId()
	{
		__pbn__objectId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPlayId();
		ResetObjectId();
	}
}
