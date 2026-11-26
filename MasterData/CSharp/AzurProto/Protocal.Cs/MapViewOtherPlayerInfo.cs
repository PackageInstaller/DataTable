using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class MapViewOtherPlayerInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__playerId;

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

	[ProtoMember(2, Name = "player_info")]
	public WorldMapPlayer playerInfo { get; set; }

	[ProtoMember(3, Name = "hero")]
	public HeroItemInfo hero { get; set; }

	[ProtoMember(4, Name = "mount")]
	public MountItemInfo mount { get; set; }

	[ProtoMember(5, Name = "hero_attr")]
	public HeroAttrInfo heroAttr { get; set; }

	[ProtoMember(6, Name = "pet_attr")]
	public HeroAttrInfo petAttr { get; set; }

	[ProtoMember(7, Name = "mount_attr")]
	public HeroAttrInfo mountAttr { get; set; }

	[ProtoMember(8, Name = "hero_battle_info")]
	public ObjBattleInfo heroBattleInfo { get; set; }

	[ProtoMember(9, Name = "pet_battle_info")]
	public ObjBattleInfo petBattleInfo { get; set; }

	[ProtoMember(10, Name = "mount_battle_info")]
	public ObjBattleInfo mountBattleInfo { get; set; }

	[ProtoMember(11, Name = "pet_full_attr")]
	public PetAttrInfo petFullAttr { get; set; }

	[ProtoMember(12, Name = "mount_full_attr")]
	public PetAttrInfo mountFullAttr { get; set; }

	[ProtoMember(13, Name = "pet_battle_data")]
	public BattleEntitySyncInfo petBattleData { get; set; }

	[ProtoMember(14, Name = "hero_battle_data")]
	public BattleEntitySyncInfo heroBattleData { get; set; }

	[ProtoMember(15, Name = "pet_base_info")]
	public PetbaseInfo petBaseInfo { get; set; }

	[ProtoMember(16, Name = "mount_base_info")]
	public PetbaseInfo mountBaseInfo { get; set; }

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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPlayerId();
		if (playerInfo != null)
		{
			ProtoFactory.Recycle(playerInfo);
			playerInfo = null;
		}
		if (hero != null)
		{
			ProtoFactory.Recycle(hero);
			hero = null;
		}
		if (mount != null)
		{
			ProtoFactory.Recycle(mount);
			mount = null;
		}
		if (heroAttr != null)
		{
			ProtoFactory.Recycle(heroAttr);
			heroAttr = null;
		}
		if (petAttr != null)
		{
			ProtoFactory.Recycle(petAttr);
			petAttr = null;
		}
		if (mountAttr != null)
		{
			ProtoFactory.Recycle(mountAttr);
			mountAttr = null;
		}
		if (heroBattleInfo != null)
		{
			ProtoFactory.Recycle(heroBattleInfo);
			heroBattleInfo = null;
		}
		if (petBattleInfo != null)
		{
			ProtoFactory.Recycle(petBattleInfo);
			petBattleInfo = null;
		}
		if (mountBattleInfo != null)
		{
			ProtoFactory.Recycle(mountBattleInfo);
			mountBattleInfo = null;
		}
		if (petFullAttr != null)
		{
			ProtoFactory.Recycle(petFullAttr);
			petFullAttr = null;
		}
		if (mountFullAttr != null)
		{
			ProtoFactory.Recycle(mountFullAttr);
			mountFullAttr = null;
		}
		if (petBattleData != null)
		{
			ProtoFactory.Recycle(petBattleData);
			petBattleData = null;
		}
		if (heroBattleData != null)
		{
			ProtoFactory.Recycle(heroBattleData);
			heroBattleData = null;
		}
		if (petBaseInfo != null)
		{
			ProtoFactory.Recycle(petBaseInfo);
			petBaseInfo = null;
		}
		if (mountBaseInfo != null)
		{
			ProtoFactory.Recycle(mountBaseInfo);
			mountBaseInfo = null;
		}
	}
}
