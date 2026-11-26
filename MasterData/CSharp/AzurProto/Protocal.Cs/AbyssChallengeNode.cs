using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class AbyssChallengeNode : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__dungeonId;

	private ulong? __pbn__control;

	private uint? __pbn__buffId;

	private bool? __pbn__win;

	private uint? __pbn__battleTime;

	private uint? __pbn__deadHeroNum;

	[ProtoMember(1, Name = "dungeon_id")]
	public uint dungeonId
	{
		get
		{
			return __pbn__dungeonId.GetValueOrDefault();
		}
		set
		{
			__pbn__dungeonId = value;
		}
	}

	[ProtoMember(2, Name = "control")]
	public ulong control
	{
		get
		{
			return __pbn__control.GetValueOrDefault();
		}
		set
		{
			__pbn__control = value;
		}
	}

	[ProtoMember(3, Name = "heros")]
	public List<AbyssHeroUnit> heros { get; } = new List<AbyssHeroUnit>();

	[ProtoMember(4, Name = "buff_id")]
	public uint buffId
	{
		get
		{
			return __pbn__buffId.GetValueOrDefault();
		}
		set
		{
			__pbn__buffId = value;
		}
	}

	[ProtoMember(5, Name = "win")]
	public bool win
	{
		get
		{
			return __pbn__win == true;
		}
		set
		{
			__pbn__win = value;
		}
	}

	[ProtoMember(6, Name = "battle_time")]
	public uint battleTime
	{
		get
		{
			return __pbn__battleTime.GetValueOrDefault();
		}
		set
		{
			__pbn__battleTime = value;
		}
	}

	[ProtoMember(7, Name = "dead_hero_num")]
	public uint deadHeroNum
	{
		get
		{
			return __pbn__deadHeroNum.GetValueOrDefault();
		}
		set
		{
			__pbn__deadHeroNum = value;
		}
	}

	[ProtoMember(8, Name = "protect_enemy_list")]
	public List<ProtectEnemyNode> protectEnemyLists { get; } = new List<ProtectEnemyNode>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetDungeonId(uint dungeonId)
	{
		if (!ProtoPoolBase.CheckDefault(dungeonId))
		{
			this.dungeonId = dungeonId;
		}
	}

	public bool ShouldSerializeDungeonId()
	{
		return __pbn__dungeonId.HasValue;
	}

	public void ResetDungeonId()
	{
		__pbn__dungeonId = null;
	}

	public void SetControl(ulong control)
	{
		if (!ProtoPoolBase.CheckDefault(control))
		{
			this.control = control;
		}
	}

	public bool ShouldSerializeControl()
	{
		return __pbn__control.HasValue;
	}

	public void ResetControl()
	{
		__pbn__control = null;
	}

	public void SetBuffId(uint buffId)
	{
		if (!ProtoPoolBase.CheckDefault(buffId))
		{
			this.buffId = buffId;
		}
	}

	public bool ShouldSerializeBuffId()
	{
		return __pbn__buffId.HasValue;
	}

	public void ResetBuffId()
	{
		__pbn__buffId = null;
	}

	public void SetWin(bool win)
	{
		if (!ProtoPoolBase.CheckDefault(win))
		{
			this.win = win;
		}
	}

	public bool ShouldSerializeWin()
	{
		return __pbn__win.HasValue;
	}

	public void ResetWin()
	{
		__pbn__win = null;
	}

	public void SetBattleTime(uint battleTime)
	{
		if (!ProtoPoolBase.CheckDefault(battleTime))
		{
			this.battleTime = battleTime;
		}
	}

	public bool ShouldSerializeBattleTime()
	{
		return __pbn__battleTime.HasValue;
	}

	public void ResetBattleTime()
	{
		__pbn__battleTime = null;
	}

	public void SetDeadHeroNum(uint deadHeroNum)
	{
		if (!ProtoPoolBase.CheckDefault(deadHeroNum))
		{
			this.deadHeroNum = deadHeroNum;
		}
	}

	public bool ShouldSerializeDeadHeroNum()
	{
		return __pbn__deadHeroNum.HasValue;
	}

	public void ResetDeadHeroNum()
	{
		__pbn__deadHeroNum = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetDungeonId();
		ResetControl();
		foreach (AbyssHeroUnit hero in heros)
		{
			if (hero != null)
			{
				ProtoFactory.Recycle(hero);
			}
		}
		heros.Clear();
		ResetBuffId();
		ResetWin();
		ResetBattleTime();
		ResetDeadHeroNum();
		foreach (ProtectEnemyNode protectEnemyList in protectEnemyLists)
		{
			if (protectEnemyList != null)
			{
				ProtoFactory.Recycle(protectEnemyList);
			}
		}
		protectEnemyLists.Clear();
	}
}
