using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class GuildBattleAttackIndexInfo
{
	[CompilerGenerated]
	private int _0024uiA;

	[CompilerGenerated]
	private int _0024UiA;

	[CompilerGenerated]
	private ulong _0024viA;

	[CompilerGenerated]
	private string _0024ViA;

	[CompilerGenerated]
	private string _0024wiA;

	[CompilerGenerated]
	private ulong _0024WiA;

	public List<int> AttackCrystalLostHpPercentList = new List<int>();

	public HashSet<int> AttackCharacterKilledSet = new HashSet<int>();

	public int AttackIdx
	{
		[CompilerGenerated]
		get
		{
			return _0024uiA;
		}
		[CompilerGenerated]
		set
		{
			_0024uiA = value;
		}
	}

	public int AttackTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024UiA;
		}
		[CompilerGenerated]
		set
		{
			_0024UiA = value;
		}
	}

	public ulong AttackGuildId
	{
		[CompilerGenerated]
		get
		{
			return _0024viA;
		}
		[CompilerGenerated]
		set
		{
			_0024viA = value;
		}
	}

	public string AttackUserId
	{
		[CompilerGenerated]
		get
		{
			return _0024ViA;
		}
		[CompilerGenerated]
		set
		{
			_0024ViA = value;
		}
	}

	public string AttackUserName
	{
		[CompilerGenerated]
		get
		{
			return _0024wiA;
		}
		[CompilerGenerated]
		set
		{
			_0024wiA = value;
		}
	}

	public ulong LastRecordInstanceId
	{
		[CompilerGenerated]
		get
		{
			return _0024WiA;
		}
		[CompilerGenerated]
		set
		{
			_0024WiA = value;
		}
	}

	public GuildBattleAttackIndexInfo()
	{
		_0024qIb();
	}

	public void _0024qIb()
	{
		AttackCrystalLostHpPercentList.Clear();
		for (int i = 0; i < ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildBattleDefFormationCrystalCount); i++)
		{
			AttackCrystalLostHpPercentList.Add(0);
		}
	}

	public void _0024QIb(ulong _1, string _1, string _1)
	{
		AttackTimes++;
		AttackGuildId = _1;
		AttackUserId = _1;
		AttackUserName = _1;
	}

	public void _0024rIb(bool _1, ulong _1 = 0uL, List<int> _1 = null, HashSet<int> _1 = null)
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
			_0024qIb();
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
