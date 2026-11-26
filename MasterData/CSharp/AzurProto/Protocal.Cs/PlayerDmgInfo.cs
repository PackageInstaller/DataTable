using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PlayerDmgInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__playerId;

	private ulong? __pbn__sumDmg;

	private ulong? __pbn__bossDmg;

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

	[ProtoMember(2, Name = "sum_dmg")]
	public ulong sumDmg
	{
		get
		{
			return __pbn__sumDmg.GetValueOrDefault();
		}
		set
		{
			__pbn__sumDmg = value;
		}
	}

	[ProtoMember(3, Name = "boss_dmg")]
	public ulong bossDmg
	{
		get
		{
			return __pbn__bossDmg.GetValueOrDefault();
		}
		set
		{
			__pbn__bossDmg = value;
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

	public void SetSumDmg(ulong sumDmg)
	{
		if (!ProtoPoolBase.CheckDefault(sumDmg))
		{
			this.sumDmg = sumDmg;
		}
	}

	public bool ShouldSerializeSumDmg()
	{
		return __pbn__sumDmg.HasValue;
	}

	public void ResetSumDmg()
	{
		__pbn__sumDmg = null;
	}

	public void SetBossDmg(ulong bossDmg)
	{
		if (!ProtoPoolBase.CheckDefault(bossDmg))
		{
			this.bossDmg = bossDmg;
		}
	}

	public bool ShouldSerializeBossDmg()
	{
		return __pbn__bossDmg.HasValue;
	}

	public void ResetBossDmg()
	{
		__pbn__bossDmg = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPlayerId();
		ResetSumDmg();
		ResetBossDmg();
	}
}
