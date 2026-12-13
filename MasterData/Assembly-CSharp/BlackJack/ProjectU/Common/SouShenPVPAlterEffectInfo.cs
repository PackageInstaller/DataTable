using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SouShenPVPAlterEffectInfo
{
	[CompilerGenerated]
	private DateTime _0024WsA;

	[CompilerGenerated]
	private ConfigDataSouShenPVPAlterEffectInfo _0024xsA;

	public int EffectId => EffectConf.ID;

	public int GroupId => EffectConf.groupId;

	public SouShenPVPCardGroupSelectType CardGroupSelectType => EffectConf.CardGroupSelectType;

	public DateTime EndDate
	{
		[CompilerGenerated]
		get
		{
			return _0024WsA;
		}
		[CompilerGenerated]
		set
		{
			_0024WsA = value;
		}
	}

	public ConfigDataSouShenPVPAlterEffectInfo EffectConf
	{
		[CompilerGenerated]
		get
		{
			return _0024xsA;
		}
		[CompilerGenerated]
		set
		{
			_0024xsA = value;
		}
	}

	public SouShenPVPAlterEffectInfo(int _1, DateTime? _1)
	{
		EffectConf = ConfigDataLoader.Instance.GetConfigDataSouShenPVPAlterEffectInfo(_1);
		EndDate = DateTime.MinValue;
		if (_1.HasValue)
		{
			EndDate = _1.Value;
		}
	}

	public bool _0024cmb(DateTime _1)
	{
		if (EndDate == DateTime.MinValue)
		{
			return false;
		}
		return _1 < EndDate;
	}

	public List<int> _0024Cmb()
	{
		return EffectConf.attackBattleAssertIds;
	}

	public List<int> _0024dmb()
	{
		return EffectConf.defendBattleAssertIds;
	}

	public List<int> _0024Dmb()
	{
		return EffectConf.CardCustomBufIds;
	}
}
