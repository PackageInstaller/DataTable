using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSWorldCheckpointClose : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__checkpointId;

	[ProtoMember(1, Name = "checkpoint_id")]
	public uint checkpointId
	{
		get
		{
			return __pbn__checkpointId.GetValueOrDefault();
		}
		set
		{
			__pbn__checkpointId = value;
		}
	}

	[ProtoMember(2, Name = "checkpoint_info")]
	public WorldCheckpointArgsInfo checkpointInfo { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetCheckpointId(uint checkpointId)
	{
		if (!ProtoPoolBase.CheckDefault(checkpointId))
		{
			this.checkpointId = checkpointId;
		}
	}

	public bool ShouldSerializeCheckpointId()
	{
		return __pbn__checkpointId.HasValue;
	}

	public void ResetCheckpointId()
	{
		__pbn__checkpointId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetCheckpointId();
		if (checkpointInfo != null)
		{
			ProtoFactory.Recycle(checkpointInfo);
			checkpointInfo = null;
		}
	}
}
