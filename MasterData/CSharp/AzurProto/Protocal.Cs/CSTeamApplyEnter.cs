using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSTeamApplyEnter : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__teamId;

	private uint? __pbn__src;

	[ProtoMember(1, Name = "team_id")]
	public ulong teamId
	{
		get
		{
			return __pbn__teamId.GetValueOrDefault();
		}
		set
		{
			__pbn__teamId = value;
		}
	}

	[ProtoMember(2, Name = "src")]
	public uint src
	{
		get
		{
			return __pbn__src.GetValueOrDefault();
		}
		set
		{
			__pbn__src = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetTeamId(ulong teamId)
	{
		if (!ProtoPoolBase.CheckDefault(teamId))
		{
			this.teamId = teamId;
		}
	}

	public bool ShouldSerializeTeamId()
	{
		return __pbn__teamId.HasValue;
	}

	public void ResetTeamId()
	{
		__pbn__teamId = null;
	}

	public void SetSrc(uint src)
	{
		if (!ProtoPoolBase.CheckDefault(src))
		{
			this.src = src;
		}
	}

	public bool ShouldSerializeSrc()
	{
		return __pbn__src.HasValue;
	}

	public void ResetSrc()
	{
		__pbn__src = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTeamId();
		ResetSrc();
	}
}
