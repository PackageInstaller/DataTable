using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SouShenPVPAlterEffectInfo
{
	[CompilerGenerated]
	private DateTime _0024PSA;

	[CompilerGenerated]
	private ConfigDataSouShenPVPAlterEffectInfo _0024qSA;

	public int EffectId => EffectConf.ID;

	public int GroupId => EffectConf.groupId;

	public SouShenPVPCardGroupSelectType CardGroupSelectType => EffectConf.CardGroupSelectType;

	public DateTime EndDate
	{
		[CompilerGenerated]
		get
		{
			return _0024PSA;
		}
		[CompilerGenerated]
		set
		{
			_0024PSA = value;
		}
	}

	public ConfigDataSouShenPVPAlterEffectInfo EffectConf
	{
		[CompilerGenerated]
		get
		{
			return _0024qSA;
		}
		[CompilerGenerated]
		set
		{
			_0024qSA = value;
		}
	}

	public SouShenPVPAlterEffectInfo(int p1, DateTime? p2)
	{
		EffectConf = ConfigDataLoader.Instance.GetConfigDataSouShenPVPAlterEffectInfo(p1);
		EndDate = DateTime.MinValue;
		if (p2.HasValue)
		{
			EndDate = p2.Value;
		}
	}

	public bool _0024iMb(DateTime p1)
	{
		if (EndDate == DateTime.MinValue)
		{
			return false;
		}
		return p1 < EndDate;
	}

	public List<int> _0024IMb()
	{
		return EffectConf.attackBattleAssertIds;
	}

	public List<int> _0024jMb()
	{
		return EffectConf.defendBattleAssertIds;
	}

	public List<int> _0024JMb()
	{
		return EffectConf.CardCustomBufIds;
	}
}
