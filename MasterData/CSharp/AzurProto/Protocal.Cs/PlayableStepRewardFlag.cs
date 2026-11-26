using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PlayableStepRewardFlag : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__playId;

	private ulong? __pbn__flag;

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

	[ProtoMember(2, Name = "flag")]
	public ulong flag
	{
		get
		{
			return __pbn__flag.GetValueOrDefault();
		}
		set
		{
			__pbn__flag = value;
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

	public void SetFlag(ulong flag)
	{
		if (!ProtoPoolBase.CheckDefault(flag))
		{
			this.flag = flag;
		}
	}

	public bool ShouldSerializeFlag()
	{
		return __pbn__flag.HasValue;
	}

	public void ResetFlag()
	{
		__pbn__flag = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPlayId();
		ResetFlag();
	}
}
