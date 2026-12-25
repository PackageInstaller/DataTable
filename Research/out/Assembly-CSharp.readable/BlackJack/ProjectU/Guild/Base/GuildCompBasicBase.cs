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

	protected GuildCompBasicBase(IGuildCompOwner p1, IGuildBasicDataContainerBase p2, IGuildContextEnvBase p3)
		: base(p1)
	{
		m_dcBase = p2;
		_0024lf = p3;
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_compMembersBase = m_owner._0024CdC();
		m_compEventPipeBase = m_owner._0024EdC();
		m_compSummaryBase = m_owner._0024ddC();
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

	public ulong _0024rBC()
	{
		return m_dcBase._0024qdC();
	}

	public string _0024RBC()
	{
		return m_dcBase._0024rdC();
	}

	public string _0024sBC()
	{
		return m_dcBase._0024sdC();
	}

	public string _0024SBC()
	{
		return m_dcBase._0024VdC();
	}

	public bool _0024tBC()
	{
		return m_dcBase._0024UdC();
	}

	public bool _0024TBC()
	{
		return m_dcBase._0024TdC();
	}

	public bool _0024uBC(string p1, string p2, string p3, out int p4)
	{
		GuildMemberInfo guildMemberInfo = m_compMembersBase._0024ACC(p2);
		if (guildMemberInfo == null)
		{
			p4 = 6110;
			return false;
		}
		if (guildMemberInfo.Title != GuildTitle.Chairman)
		{
			p4 = 6111;
			return false;
		}
		if (!_0024ug(p1, p3, out p4))
		{
			return false;
		}
		m_dcBase._0024SdC(p3);
		p4 = 0;
		return true;
	}

	public bool _0024UBC(string p1, string p2, string p3, out int p4)
	{
		GuildMemberInfo guildMemberInfo = m_compMembersBase._0024ACC(p2);
		if (guildMemberInfo == null)
		{
			p4 = 6110;
			return false;
		}
		if (guildMemberInfo.Title != GuildTitle.Chairman)
		{
			p4 = 6111;
			return false;
		}
		if (!_0024Ug(p1, p3, out p4))
		{
			return false;
		}
		if (_0024xBC() >= _0024ecC())
		{
			p4 = 6179;
			return false;
		}
		p4 = 0;
		return true;
	}

	public void _0024vBC(string p1, bool p2, out int p3)
	{
		GuildMemberInfo guildMemberInfo = m_compMembersBase._0024ACC(p1);
		if (guildMemberInfo == null)
		{
			p3 = 6110;
			return;
		}
		if (guildMemberInfo.Title != GuildTitle.Chairman && guildMemberInfo.Title != GuildTitle.ViceChairman)
		{
			p3 = 6111;
			return;
		}
		p3 = 0;
		m_dcBase._0024udC(p2);
	}

	public bool _0024VBC(string p1, string p2, out int p3)
	{
		p3 = 0;
		GuildMemberInfo guildMemberInfo = m_compMembersBase._0024ACC(p1);
		if (guildMemberInfo == null)
		{
			p3 = 6105;
			return false;
		}
		if (guildMemberInfo.Title != GuildTitle.Chairman)
		{
			p3 = 6111;
			return false;
		}
		GuildMemberInfo guildMemberInfo2 = m_compMembersBase._0024ACC(p2);
		if (guildMemberInfo2 == null)
		{
			p3 = 6110;
			return false;
		}
		if (guildMemberInfo2.Title != GuildTitle.ViceChairman)
		{
			p3 = 6121;
			return false;
		}
		if (m_dcBase._0024UdC())
		{
			p3 = 6123;
			return false;
		}
		DateTime dateTime = _0024xBC();
		if (m_dcBase._0024wdC() > dateTime)
		{
			p3 = 6125;
			return false;
		}
		m_dcBase._0024vdC(p1: true, p2);
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildDemiseCD);
		m_dcBase._0024WdC(dateTime.AddMinutes(configDataConfigableConstInt));
		int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildApplyDemiseInterval);
		m_dcBase._0024XdC(dateTime.AddMinutes(configDataConfigableConstInt2));
		return true;
	}

	public bool _0024wBC(string p1, out int p2)
	{
		p2 = 0;
		GuildMemberInfo guildMemberInfo = m_compMembersBase._0024ACC(p1);
		if (guildMemberInfo == null)
		{
			p2 = 6105;
			return false;
		}
		if (guildMemberInfo.Title != GuildTitle.Chairman)
		{
			p2 = 6111;
			return false;
		}
		if (!m_dcBase._0024UdC())
		{
			p2 = 6124;
			return false;
		}
		m_dcBase._0024vdC(p1: false);
		return true;
	}

	public bool _0024WBC(string p1)
	{
		DateTime dateTime = _0024xBC();
		m_dcBase._0024YdC(p1: true);
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildImpeachCD);
		m_dcBase._0024ZdC(dateTime.AddMinutes(configDataConfigableConstInt));
		int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildApplyImpeachInterval);
		m_dcBase._0024ADC(dateTime.AddMinutes(configDataConfigableConstInt2));
		ObjectGameEvent p2 = new ObjectGameEvent(GameEventIdDefine.GuildImpeach, 0);
		m_compEventPipeBase._0024mcC(p2);
		return true;
	}

	public DateTime _0024xBC()
	{
		return _0024lf.GetCurrDateTime();
	}

	public Random _0024XBC()
	{
		return _0024Lf;
	}

	public void _0024yBC()
	{
		m_dcBase._0024BDC(DateTime.MinValue);
	}

	public void _0024YBC()
	{
		m_dcBase._0024EDC();
	}

	public bool _0024zBC()
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildMemeberFlowFrequentlyCount);
		int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ChairmanContinueLessActiveLevelDays);
		if (m_dcBase._0024FDC() >= configDataConfigableConstInt)
		{
			return m_dcBase._0024hDC() >= configDataConfigableConstInt2;
		}
		return false;
	}

	public void _0024ZBC(DateTime p1)
	{
		DateTime p2 = ((p1.Hour < 5) ? p1.Date.AddHours(5.0) : p1.Date.AddDays(1.0).AddHours(5.0));
		m_dcBase._0024BDC(p2);
		m_dcBase._0024fDC();
		m_dcBase._0024iDC();
		_0024vg();
		if (_0024mf != null)
		{
			_0024mf();
		}
	}

	public DateTime _0024acC()
	{
		return m_dcBase._0024cDC();
	}

	public virtual void _0024AcC(DateTime p1)
	{
		DateTime p2 = UnnaturalTimeCalculator._0024dNb(p1);
		m_dcBase._0024CDC(p2);
		List<long> list = new List<long>();
		foreach (GuildMemberInfo item in m_compMembersBase._0024WcC())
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
		m_dcBase._0024LDC(num);
		if (_0024Mf != null)
		{
			_0024Mf();
		}
	}

	public void _0024bcC()
	{
		DateTime p = _0024xBC();
		m_dcBase._0024WdC(p);
	}

	public void _0024BcC()
	{
		DateTime p = _0024xBC();
		m_dcBase._0024ZdC(p);
	}

	public bool _0024ccC(string p1, out int p2)
	{
		GuildMemberInfo guildMemberInfo = m_compMembersBase._0024ACC(p1);
		if (guildMemberInfo == null)
		{
			p2 = 6105;
			return false;
		}
		if (guildMemberInfo.Title != GuildTitle.Chairman)
		{
			p2 = 6111;
			return false;
		}
		GameEventDefault p3 = new GameEventDefault(GameEventIdDefine.GuildDisband);
		m_compEventPipeBase._0024mcC(p3);
		p2 = 0;
		return true;
	}

	public bool _0024CcC(string p1, out int p2)
	{
		p2 = 0;
		GuildMemberInfo guildMemberInfo = m_compMembersBase._0024ACC(p1);
		if (guildMemberInfo == null)
		{
			p2 = 6105;
			return false;
		}
		if (guildMemberInfo.Title != GuildTitle.Chairman && guildMemberInfo.Title != GuildTitle.ViceChairman)
		{
			p2 = 6111;
			return false;
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildRecruitMaxNum);
		if (m_dcBase._0024IDC() >= configDataConfigableConstInt)
		{
			p2 = 6171;
			return false;
		}
		DateTime dateTime = _0024xBC();
		if (m_dcBase._0024JDC() > dateTime)
		{
			p2 = 6172;
			return false;
		}
		return true;
	}

	public virtual void _0024dcC(string p1)
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildRecruitCD);
		int p2 = m_dcBase._0024IDC() + 1;
		DateTime dateTime = _0024xBC();
		m_dcBase._0024jDC(p2);
		m_dcBase._0024kDC(dateTime.AddMinutes(configDataConfigableConstInt));
		m_dcBase._0024MDC(DateTime.Now);
	}

	public int _0024DcC()
	{
		return m_dcBase._0024IDC();
	}

	public DateTime _0024ecC()
	{
		return m_dcBase._0024KDC();
	}

	public void _0024EcC(DateTime p1)
	{
		m_dcBase._0024lDC(p1);
	}

	public virtual void OnGuildNameModify(string p1)
	{
		if (_0024nf != null)
		{
			_0024nf(p1);
		}
	}

	public long _0024fcC()
	{
		return m_dcBase._0024mDC();
	}

	public DateTime _0024FcC()
	{
		return m_dcBase._0024nDC();
	}

	protected bool _0024ug(string p1, string p2, out int p3)
	{
		if (string.IsNullOrEmpty(p2))
		{
			p3 = 6168;
			return false;
		}
		if (p2.Length > ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildAnnounceMaxLength))
		{
			p3 = 6162;
			return false;
		}
		if (Singleton<SensitiveWordManager>.Default._0024QDb(p1, p2))
		{
			p3 = 6167;
			return false;
		}
		p3 = 0;
		return true;
	}

	protected bool _0024Ug(string p1, string p2, out int p3)
	{
		if (string.IsNullOrEmpty(p2))
		{
			p3 = 6160;
			return false;
		}
		if (p2.Length > ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildNameMaxLength))
		{
			p3 = 6161;
			return false;
		}
		if (Singleton<SensitiveWordManager>.Default._0024QDb(p1, p2))
		{
			p3 = 6107;
			return false;
		}
		if (_0024RBC() == p2)
		{
			p3 = 6165;
			return false;
		}
		p3 = 0;
		return true;
	}

	private void _0024vg()
	{
		GuildMemberInfo guildMemberInfo = m_compMembersBase._0024YcC();
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ChairmanActiveLevel);
		if (guildMemberInfo.Summary.Level <= configDataConfigableConstInt)
		{
			m_dcBase._0024GDC();
		}
	}
}
