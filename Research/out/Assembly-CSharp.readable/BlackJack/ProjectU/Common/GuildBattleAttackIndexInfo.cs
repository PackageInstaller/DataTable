using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class GuildBattleAttackIndexInfo
{
	[CompilerGenerated]
	private int _0024mIA;

	[CompilerGenerated]
	private int _0024MIA;

	[CompilerGenerated]
	private ulong _0024nIA;

	[CompilerGenerated]
	private string _0024NIA;

	[CompilerGenerated]
	private string _0024oIA;

	[CompilerGenerated]
	private ulong _0024OIA;

	public List<int> AttackCrystalLostHpPercentList = new List<int>();

	public HashSet<int> AttackCharacterKilledSet = new HashSet<int>();

	public int AttackIdx
	{
		[CompilerGenerated]
		get
		{
			return _0024mIA;
		}
		[CompilerGenerated]
		set
		{
			_0024mIA = value;
		}
	}

	public int AttackTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024MIA;
		}
		[CompilerGenerated]
		set
		{
			_0024MIA = value;
		}
	}

	public ulong AttackGuildId
	{
		[CompilerGenerated]
		get
		{
			return _0024nIA;
		}
		[CompilerGenerated]
		set
		{
			_0024nIA = value;
		}
	}

	public string AttackUserId
	{
		[CompilerGenerated]
		get
		{
			return _0024NIA;
		}
		[CompilerGenerated]
		set
		{
			_0024NIA = value;
		}
	}

	public string AttackUserName
	{
		[CompilerGenerated]
		get
		{
			return _0024oIA;
		}
		[CompilerGenerated]
		set
		{
			_0024oIA = value;
		}
	}

	public ulong LastRecordInstanceId
	{
		[CompilerGenerated]
		get
		{
			return _0024OIA;
		}
		[CompilerGenerated]
		set
		{
			_0024OIA = value;
		}
	}

	public GuildBattleAttackIndexInfo()
	{
		_0024wjb();
	}

	public void _0024wjb()
	{
		AttackCrystalLostHpPercentList.Clear();
		for (int i = 0; i < ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildBattleDefFormationCrystalCount); i++)
		{
			AttackCrystalLostHpPercentList.Add(0);
		}
	}

	public void _0024Wjb(ulong p1, string p2, string p3)
	{
		AttackTimes++;
		AttackGuildId = p1;
		AttackUserId = p2;
		AttackUserName = p3;
	}

	public void _0024xjb(bool p1, ulong p2 = 0uL, List<int> p3 = null, HashSet<int> p4 = null)
	{
		AttackGuildId = 0uL;
		AttackUserId = null;
		AttackUserName = null;
		if (p1)
		{
			AttackIdx++;
			AttackTimes = 0;
			LastRecordInstanceId = 0uL;
			AttackCharacterKilledSet.Clear();
			_0024wjb();
			return;
		}
		if (p2 != 0)
		{
			LastRecordInstanceId = p2;
		}
		if (p3 != null)
		{
			for (int i = 0; i < p3.Count && i < ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildBattleDefFormationCrystalCount); i++)
			{
				if (p3.get_Item(i) > AttackCrystalLostHpPercentList.get_Item(i))
				{
					AttackCrystalLostHpPercentList.set_Item(i, p3.get_Item(i));
				}
			}
		}
		if (p4 != null)
		{
			AttackCharacterKilledSet.UnionWith(p4);
		}
	}
}
