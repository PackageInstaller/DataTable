using System.Collections.Generic;
using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class TeamV2TeamUpdateNotify : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private TeamV2UpdateReason? __pbn__reason;

	private uint? __pbn__playerId;

	private long? __pbn__worldInvite;

	[ProtoMember(1, Name = "reason")]
	[DefaultValue(TeamV2UpdateReason.T2urNone)]
	public TeamV2UpdateReason reason
	{
		get
		{
			return __pbn__reason.GetValueOrDefault();
		}
		set
		{
			__pbn__reason = value;
		}
	}

	[ProtoMember(2, Name = "team")]
	public TeamV2 team { get; set; }

	[ProtoMember(3, Name = "player_id")]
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

	[ProtoMember(4, Name = "world_invite")]
	public long worldInvite
	{
		get
		{
			return __pbn__worldInvite.GetValueOrDefault();
		}
		set
		{
			__pbn__worldInvite = value;
		}
	}

	[ProtoMember(5, Name = "check_list")]
	public List<PlayerCheck> checkLists { get; } = new List<PlayerCheck>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetReason(TeamV2UpdateReason reason)
	{
		if (!ProtoPoolBase.CheckDefault(in reason))
		{
			this.reason = reason;
		}
	}

	public bool ShouldSerializeReason()
	{
		return __pbn__reason.HasValue;
	}

	public void ResetReason()
	{
		__pbn__reason = null;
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

	public void SetWorldInvite(long worldInvite)
	{
		if (!ProtoPoolBase.CheckDefault(worldInvite))
		{
			this.worldInvite = worldInvite;
		}
	}

	public bool ShouldSerializeWorldInvite()
	{
		return __pbn__worldInvite.HasValue;
	}

	public void ResetWorldInvite()
	{
		__pbn__worldInvite = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetReason();
		if (team != null)
		{
			ProtoFactory.Recycle(team);
			team = null;
		}
		ResetPlayerId();
		ResetWorldInvite();
		foreach (PlayerCheck checkList in checkLists)
		{
			if (checkList != null)
			{
				ProtoFactory.Recycle(checkList);
			}
		}
		checkLists.Clear();
	}
}
