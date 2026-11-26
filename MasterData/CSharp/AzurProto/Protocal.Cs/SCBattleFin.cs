using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCBattleFin : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__res;

	private uint? __pbn__playerExp;

	private uint? __pbn__mvpGuid;

	private uint? __pbn__star;

	private uint? __pbn__morale;

	private uint? __pbn__totalMorale;

	private uint? __pbn__itemId;

	[ProtoMember(1, Name = "res")]
	public uint res
	{
		get
		{
			return __pbn__res.GetValueOrDefault();
		}
		set
		{
			__pbn__res = value;
		}
	}

	[ProtoMember(2, Name = "items")]
	public Rewards items { get; set; }

	[ProtoMember(3, Name = "player_exp")]
	public uint playerExp
	{
		get
		{
			return __pbn__playerExp.GetValueOrDefault();
		}
		set
		{
			__pbn__playerExp = value;
		}
	}

	[ProtoMember(4, Name = "conds")]
	public uint[] conds { get; set; }

	[ProtoMember(5, Name = "mvp_guid")]
	public uint mvpGuid
	{
		get
		{
			return __pbn__mvpGuid.GetValueOrDefault();
		}
		set
		{
			__pbn__mvpGuid = value;
		}
	}

	[ProtoMember(6, Name = "star")]
	public uint star
	{
		get
		{
			return __pbn__star.GetValueOrDefault();
		}
		set
		{
			__pbn__star = value;
		}
	}

	[ProtoMember(7, Name = "morale")]
	public uint morale
	{
		get
		{
			return __pbn__morale.GetValueOrDefault();
		}
		set
		{
			__pbn__morale = value;
		}
	}

	[ProtoMember(8, Name = "total_morale")]
	public uint totalMorale
	{
		get
		{
			return __pbn__totalMorale.GetValueOrDefault();
		}
		set
		{
			__pbn__totalMorale = value;
		}
	}

	[ProtoMember(9, Name = "item_id")]
	public uint itemId
	{
		get
		{
			return __pbn__itemId.GetValueOrDefault();
		}
		set
		{
			__pbn__itemId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetRes(uint res)
	{
		if (!ProtoPoolBase.CheckDefault(res))
		{
			this.res = res;
		}
	}

	public bool ShouldSerializeRes()
	{
		return __pbn__res.HasValue;
	}

	public void ResetRes()
	{
		__pbn__res = null;
	}

	public void SetPlayerExp(uint playerExp)
	{
		if (!ProtoPoolBase.CheckDefault(playerExp))
		{
			this.playerExp = playerExp;
		}
	}

	public bool ShouldSerializePlayerExp()
	{
		return __pbn__playerExp.HasValue;
	}

	public void ResetPlayerExp()
	{
		__pbn__playerExp = null;
	}

	public void SetMvpGuid(uint mvpGuid)
	{
		if (!ProtoPoolBase.CheckDefault(mvpGuid))
		{
			this.mvpGuid = mvpGuid;
		}
	}

	public bool ShouldSerializeMvpGuid()
	{
		return __pbn__mvpGuid.HasValue;
	}

	public void ResetMvpGuid()
	{
		__pbn__mvpGuid = null;
	}

	public void SetStar(uint star)
	{
		if (!ProtoPoolBase.CheckDefault(star))
		{
			this.star = star;
		}
	}

	public bool ShouldSerializeStar()
	{
		return __pbn__star.HasValue;
	}

	public void ResetStar()
	{
		__pbn__star = null;
	}

	public void SetMorale(uint morale)
	{
		if (!ProtoPoolBase.CheckDefault(morale))
		{
			this.morale = morale;
		}
	}

	public bool ShouldSerializeMorale()
	{
		return __pbn__morale.HasValue;
	}

	public void ResetMorale()
	{
		__pbn__morale = null;
	}

	public void SetTotalMorale(uint totalMorale)
	{
		if (!ProtoPoolBase.CheckDefault(totalMorale))
		{
			this.totalMorale = totalMorale;
		}
	}

	public bool ShouldSerializeTotalMorale()
	{
		return __pbn__totalMorale.HasValue;
	}

	public void ResetTotalMorale()
	{
		__pbn__totalMorale = null;
	}

	public void SetItemId(uint itemId)
	{
		if (!ProtoPoolBase.CheckDefault(itemId))
		{
			this.itemId = itemId;
		}
	}

	public bool ShouldSerializeItemId()
	{
		return __pbn__itemId.HasValue;
	}

	public void ResetItemId()
	{
		__pbn__itemId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetRes();
		if (items != null)
		{
			ProtoFactory.Recycle(items);
			items = null;
		}
		ResetPlayerExp();
		conds = null;
		ResetMvpGuid();
		ResetStar();
		ResetMorale();
		ResetTotalMorale();
		ResetItemId();
	}
}
