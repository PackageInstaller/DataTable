using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class GuildBattleAttackIndexInfo
{
	[CompilerGenerated]
	private int _0024riA;

	[CompilerGenerated]
	private int _0024RiA;

	[CompilerGenerated]
	private ulong _0024siA;

	[CompilerGenerated]
	private string _0024SiA;

	[CompilerGenerated]
	private string _0024tiA;

	[CompilerGenerated]
	private ulong _0024TiA;

	public List<int> AttackCrystalLostHpPercentList = new List<int>();

	public HashSet<int> AttackCharacterKilledSet = new HashSet<int>();

	public int AttackIdx
	{
		[CompilerGenerated]
		get
		{
			return _0024riA;
		}
		[CompilerGenerated]
		set
		{
			_0024riA = value;
		}
	}

	public int AttackTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024RiA;
		}
		[CompilerGenerated]
		set
		{
			_0024RiA = value;
		}
	}

	public ulong AttackGuildId
	{
		[CompilerGenerated]
		get
		{
			return _0024siA;
		}
		[CompilerGenerated]
		set
		{
			_0024siA = value;
		}
	}

	public string AttackUserId
	{
		[CompilerGenerated]
		get
		{
			return _0024SiA;
		}
		[CompilerGenerated]
		set
		{
			_0024SiA = value;
		}
	}

	public string AttackUserName
	{
		[CompilerGenerated]
		get
		{
			return _0024tiA;
		}
		[CompilerGenerated]
		set
		{
			_0024tiA = value;
		}
	}

	public ulong LastRecordInstanceId
	{
		[CompilerGenerated]
		get
		{
			return _0024TiA;
		}
		[CompilerGenerated]
		set
		{
			_0024TiA = value;
		}
	}

	public GuildBattleAttackIndexInfo()
	{
		_0024NIb();
	}

	public void _0024NIb()
	{
		AttackCrystalLostHpPercentList.Clear();
		for (int i = 0; i < ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildBattleDefFormationCrystalCount); i++)
		{
			AttackCrystalLostHpPercentList.Add(0);
		}
	}

	public void _0024oIb(ulong _1, string _1, string _1)
	{
		AttackTimes++;
		AttackGuildId = _1;
		AttackUserId = _1;
		AttackUserName = _1;
	}

	public void _0024OIb(bool _1, ulong _1 = 0uL, List<int> _1 = null, HashSet<int> _1 = null)
	{
		AttackGuildId = 0uL;
		AttackUserId = null;
		AttackUserName = null;
		if (_1)
		{
			AttackIdx++;
			AttackTimes = 0;
			LastRecordInstanceId = 0uL;
			AttackCharacterKilledSet.Clear();
			_0024NIb();
			return;
		}
		if (_1 != 0)
		{
			LastRecordInstanceId = _1;
		}
		if (_1 != null)
		{
			for (int i = 0; i < _1.Count && i < ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildBattleDefFormationCrystalCount); i++)
			{
				if (_1.get_Item(i) > AttackCrystalLostHpPercentList.get_Item(i))
				{
					AttackCrystalLostHpPercentList.set_Item(i, _1.get_Item(i));
				}
			}
		}
		if (_1 != null)
		{
			AttackCharacterKilledSet.UnionWith(_1);
		}
	}
}
