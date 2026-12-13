using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public abstract class GuildCompBasicBase : GuildCompBase, IGuildCompBasicBase, IGuildCompBase, IGuildBasicBase
{
	protected IGuildBasicDataContainerBase m_dcBase;

	protected IGuildCompEventPipeBase m_compEventPipeBase;

	protected IGuildCompSummaryBase m_compSummaryBase;

	private IGuildContextEnvBase _0024lf;

	protected IGuildCompMembersBase m_compMembersBase;

	private Random _0024Lf = new Random();

	[CompilerGenerated]
	private Action _0024mf;

	[CompilerGenerated]
	private Action _0024Mf;

	[CompilerGenerated]
	private Action<string> _0024nf;

	public event Action EventOnDailyRefresh
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024mf;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024mf, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024mf;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024mf, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action EvenOnWeeklyRefresh
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024Mf;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Mf, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024Mf;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Mf, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<string> EventOnGuildNameModify
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = _0024nf;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024nf, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string> action = _0024nf;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024nf, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	protected GuildCompBasicBase(IGuildCompOwner _1, IGuildBasicDataContainerBase _1, IGuildContextEnvBase _1)
		: base(_1)
	{
		m_dcBase = _1;
		_0024lf = _1;
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_compMembersBase = m_owner._0024HcC();
		m_compEventPipeBase = m_owner._0024JcC();
		m_compSummaryBase = m_owner._0024icC();
		return true;
	}

	public override bool PostInit()
	{
		if (!base.PostInit())
		{
			return false;
		}
		return true;
	}

	public ulong _0024wAC()
	{
		return m_dcBase._0024vcC();
	}

	public string _0024WAC()
	{
		return m_dcBase._0024wcC();
	}

	public string _0024xAC()
	{
		return m_dcBase._0024xcC();
	}

	public string _0024XAC()
	{
		return m_dcBase._0024ACC();
	}

	public bool _0024yAC()
	{
		return m_dcBase._0024ZcC();
	}

	public bool _0024YAC()
	{
		return m_dcBase._0024YcC();
	}

	public bool _0024zAC(string _1, string _1, string _1, out int _1)
	{
		GuildMemberInfo guildMemberInfo = m_compMembersBase._0024FBC(_1);
		if (guildMemberInfo == null)
		{
			_1 = 6110;
			return false;
		}
		if (guildMemberInfo.Title != GuildTitle.Chairman)
		{
			_1 = 6111;
			return false;
		}
		if (!_0024ug(_1, _1, out _1))
		{
			return false;
		}
		m_dcBase._0024XcC(_1);
		_1 = 0;
		return true;
	}

	public bool _0024ZAC(string _1, string _1, string _1, out int _1)
	{
		GuildMemberInfo guildMemberInfo = m_compMembersBase._0024FBC(_1);
		if (guildMemberInfo == null)
		{
			_1 = 6110;
			return false;
		}
		if (guildMemberInfo.Title != GuildTitle.Chairman)
		{
			_1 = 6111;
			return false;
		}
		if (!_0024Ug(_1, _1, out _1))
		{
			return false;
		}
		if (_0024cbC() >= _0024jbC())
		{
			_1 = 6179;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024abC(string _1, bool _1, out int _1)
	{
		GuildMemberInfo guildMemberInfo = m_compMembersBase._0024FBC(_1);
		if (guildMemberInfo == null)
		{
			_1 = 6110;
			return;
		}
		if (guildMemberInfo.Title != GuildTitle.Chairman && guildMemberInfo.Title != GuildTitle.ViceChairman)
		{
			_1 = 6111;
			return;
		}
		_1 = 0;
		m_dcBase._0024zcC(_1);
	}

	public bool _0024AbC(string _1, string _1, out int _1)
	{
		_1 = 0;
		GuildMemberInfo guildMemberInfo = m_compMembersBase._0024FBC(_1);
		if (guildMemberInfo == null)
		{
			_1 = 6105;
			return false;
		}
		if (guildMemberInfo.Title != GuildTitle.Chairman)
		{
			_1 = 6111;
			return false;
		}
		GuildMemberInfo guildMemberInfo2 = m_compMembersBase._0024FBC(_1);
		if (guildMemberInfo2 == null)
		{
			_1 = 6110;
			return false;
		}
		if (guildMemberInfo2.Title != GuildTitle.ViceChairman)
		{
			_1 = 6121;
			return false;
		}
		if (m_dcBase._0024ZcC())
		{
			_1 = 6123;
			return false;
		}
		DateTime dateTime = _0024cbC();
		if (m_dcBase._0024bCC() > dateTime)
		{
			_1 = 6125;
			return false;
		}
		m_dcBase._0024aCC(_1: true, _1);
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildDemiseCD);
		m_dcBase._0024BCC(dateTime.AddMinutes(configDataConfigableConstInt));
		int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildApplyDemiseInterval);
		m_dcBase._0024CCC(dateTime.AddMinutes(configDataConfigableConstInt2));
		return true;
	}

	public bool _0024bbC(string _1, out int _1)
	{
		_1 = 0;
		GuildMemberInfo guildMemberInfo = m_compMembersBase._0024FBC(_1);
		if (guildMemberInfo == null)
		{
			_1 = 6105;
			return false;
		}
		if (guildMemberInfo.Title != GuildTitle.Chairman)
		{
			_1 = 6111;
			return false;
		}
		if (!m_dcBase._0024ZcC())
		{
			_1 = 6124;
			return false;
		}
		m_dcBase._0024aCC(false);
		return true;
	}

	public bool _0024BbC(string _1)
	{
		DateTime dateTime = _0024cbC();
		m_dcBase._0024DCC(_1: true);
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildImpeachCD);
		m_dcBase._0024ECC(dateTime.AddMinutes(configDataConfigableConstInt));
		int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildApplyImpeachInterval);
		m_dcBase._0024FCC(dateTime.AddMinutes(configDataConfigableConstInt2));
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.GuildImpeach, 0);
		m_compEventPipeBase._0024rbC(objectGameEvent);
		return true;
	}

	public DateTime _0024cbC()
	{
		return _0024lf.GetCurrDateTime();
	}

	public Random _0024CbC()
	{
		return _0024Lf;
	}

	public void _0024dbC()
	{
		m_dcBase._0024GCC(DateTime.MinValue);
	}

	public void _0024DbC()
	{
		m_dcBase._0024JCC();
	}

	public bool _0024ebC()
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildMemeberFlowFrequentlyCount);
		int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ChairmanContinueLessActiveLevelDays);
		if (m_dcBase._0024KCC() >= configDataConfigableConstInt)
		{
			return m_dcBase._0024mCC() >= configDataConfigableConstInt2;
		}
		return false;
	}

	public void _0024EbC(DateTime _1)
	{
		DateTime dateTime = ((_1.Hour < 5) ? _1.Date.AddHours(5.0) : _1.Date.AddDays(1.0).AddHours(5.0));
		m_dcBase._0024GCC(dateTime);
		m_dcBase._0024kCC();
		m_dcBase._0024nCC();
		_0024vg();
		if (_0024mf != null)
		{
			_0024mf();
		}
	}

	public DateTime _0024fbC()
	{
		return m_dcBase._0024hCC();
	}

	public virtual void _0024FbC(DateTime _1)
	{
		DateTime dateTime = UnnaturalTimeCalculator._0024xMb(_1);
		m_dcBase._0024HCC(dateTime);
		List<long> list = new List<long>();
		foreach (GuildMemberInfo item in m_compMembersBase._0024BBC())
		{
			if (item != null)
			{
				list.Add(item.ActivityPoint);
			}
		}
		list.Sort((long value, long num3) => num3.CompareTo(value));
		long num = 0L;
		for (int num2 = 0; num2 < 20 && num2 < list.Count; num2++)
		{
			num += list.get_Item(num2);
		}
		m_dcBase._0024QCC(num);
		if (_0024Mf != null)
		{
			_0024Mf();
		}
	}

	public void _0024gbC()
	{
		DateTime dateTime = _0024cbC();
		m_dcBase._0024BCC(dateTime);
	}

	public void _0024GbC()
	{
		DateTime dateTime = _0024cbC();
		m_dcBase._0024ECC(dateTime);
	}

	public bool _0024hbC(string _1, out int _1)
	{
		GuildMemberInfo guildMemberInfo = m_compMembersBase._0024FBC(_1);
		if (guildMemberInfo == null)
		{
			_1 = 6105;
			return false;
		}
		if (guildMemberInfo.Title != GuildTitle.Chairman)
		{
			_1 = 6111;
			return false;
		}
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.GuildDisband);
		m_compEventPipeBase._0024rbC(gameEventDefault);
		_1 = 0;
		return true;
	}

	public bool _0024HbC(string _1, out int _1)
	{
		_1 = 0;
		GuildMemberInfo guildMemberInfo = m_compMembersBase._0024FBC(_1);
		if (guildMemberInfo == null)
		{
			_1 = 6105;
			return false;
		}
		if (guildMemberInfo.Title != GuildTitle.Chairman && guildMemberInfo.Title != GuildTitle.ViceChairman)
		{
			_1 = 6111;
			return false;
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildRecruitMaxNum);
		if (m_dcBase._0024NCC() >= configDataConfigableConstInt)
		{
			_1 = 6171;
			return false;
		}
		DateTime dateTime = _0024cbC();
		if (m_dcBase._0024OCC() > dateTime)
		{
			_1 = 6172;
			return false;
		}
		return true;
	}

	public virtual void _0024ibC(string _1)
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildRecruitCD);
		int num = m_dcBase._0024NCC() + 1;
		DateTime dateTime = _0024cbC();
		m_dcBase._0024oCC(num);
		m_dcBase._0024pCC(dateTime.AddMinutes(configDataConfigableConstInt));
		m_dcBase._0024RCC(DateTime.Now);
	}

	public int _0024IbC()
	{
		return m_dcBase._0024NCC();
	}

	public DateTime _0024jbC()
	{
		return m_dcBase._0024PCC();
	}

	public void _0024JbC(DateTime _1)
	{
		m_dcBase._0024qCC(_1);
	}

	public virtual void OnGuildNameModify(string _1)
	{
		if (_0024nf != null)
		{
			_0024nf(_1);
		}
	}

	public long _0024kbC()
	{
		return m_dcBase._0024rCC();
	}

	public DateTime _0024KbC()
	{
		return m_dcBase._0024sCC();
	}

	protected bool _0024ug(string _1, string _1, out int _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			_1 = 6168;
			return false;
		}
		if (_1.Length > ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildAnnounceMaxLength))
		{
			_1 = 6162;
			return false;
		}
		if (Singleton<SensitiveWordManager>.Default._0024ldb(_1, _1))
		{
			_1 = 6167;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected bool _0024Ug(string _1, string _1, out int _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			_1 = 6160;
			return false;
		}
		if (_1.Length > ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildNameMaxLength))
		{
			_1 = 6161;
			return false;
		}
		if (Singleton<SensitiveWordManager>.Default._0024ldb(_1, _1))
		{
			_1 = 6107;
			return false;
		}
		if (_0024WAC() == _1)
		{
			_1 = 6165;
			return false;
		}
		_1 = 0;
		return true;
	}

	private void _0024vg()
	{
		GuildMemberInfo guildMemberInfo = m_compMembersBase._0024DBC();
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ChairmanActiveLevel);
		if (guildMemberInfo.Summary.Level <= configDataConfigableConstInt)
		{
			m_dcBase._0024LCC();
		}
	}
}
