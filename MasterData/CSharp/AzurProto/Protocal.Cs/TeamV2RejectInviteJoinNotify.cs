using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class TeamV2RejectInviteJoinNotify : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__playerId;

	private string __pbn__name;

	[ProtoMember(1, Name = "player_id")]
	public uint playerId
	{
		get
		{
			return __pbn__playerId.GetValueOrDefault();
		}
		set
		{
			__pbn__playerId = value;
		}
	}

	[ProtoMember(2, Name = "name")]
	[DefaultValue("")]
	public string name
	{
		get
		{
			return __pbn__name ?? "";
		}
		set
		{
			__pbn__name = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetPlayerId(uint playerId)
	{
		if (!ProtoPoolBase.CheckDefault(playerId))
		{
			this.playerId = playerId;
		}
	}

	public bool ShouldSerializePlayerId()
	{
		return __pbn__playerId.HasValue;
	}

	public void ResetPlayerId()
	{
		__pbn__playerId = null;
	}

	public void SetName(string name)
	{
		if (!ProtoPoolBase.CheckDefault(name))
		{
			this.name = name;
		}
	}

	public bool ShouldSerializeName()
	{
		return __pbn__name != null;
	}

	public void ResetName()
	{
		__pbn__name = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPlayerId();
		ResetName();
	}
}
