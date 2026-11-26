using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class WorldCheckpointArgsInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__checkpointType;

	[ProtoMember(1, Name = "checkpoint_type")]
	public uint checkpointType
	{
		get
		{
			return __pbn__checkpointType.GetValueOrDefault();
		}
		set
		{
			__pbn__checkpointType = value;
		}
	}

	[ProtoMember(2, Name = "args")]
	public int[] args { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetCheckpointType(uint checkpointType)
	{
		if (!ProtoPoolBase.CheckDefault(checkpointType))
		{
			this.checkpointType = checkpointType;
		}
	}

	public bool ShouldSerializeCheckpointType()
	{
		return __pbn__checkpointType.HasValue;
	}

	public void ResetCheckpointType()
	{
		__pbn__checkpointType = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetCheckpointType();
		args = null;
	}
}
