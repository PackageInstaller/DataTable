using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCFightFinish : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__status;

	[ProtoMember(1, Name = "status")]
	public uint status
	{
		get
		{
			return __pbn__status.GetValueOrDefault();
		}
		set
		{
			__pbn__status = value;
		}
	}

	[ProtoMember(2, Name = "rewards")]
	public Rewards rewards { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetStatus(uint status)
	{
		if (!ProtoPoolBase.CheckDefault(status))
		{
			this.status = status;
		}
	}

	public bool ShouldSerializeStatus()
	{
		return __pbn__status.HasValue;
	}

	public void ResetStatus()
	{
		__pbn__status = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetStatus();
		if (rewards != null)
		{
			ProtoFactory.Recycle(rewards);
			rewards = null;
		}
	}
}
