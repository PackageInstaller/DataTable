using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCPlayableFinish : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__playId;

	[ProtoMember(1)]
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

	[ProtoMember(2, Name = "reward")]
	public Rewards reward { get; set; }

	[ProtoMember(3, Name = "drop_id")]
	public uint[] dropIds { get; set; }

	[ProtoMember(4, Name = "pos")]
	public Position pos { get; set; }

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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPlayId();
		if (reward != null)
		{
			ProtoFactory.Recycle(reward);
			reward = null;
		}
		dropIds = null;
		if (pos != null)
		{
			ProtoFactory.Recycle(pos);
			pos = null;
		}
	}
}
