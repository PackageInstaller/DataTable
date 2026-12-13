using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public abstract class GuildBase : IGuildCompOwner, IGuildBase, IGuildBasicBase, IGuildMembersBase, IGuildSummaryBase, IGuildMomentBase, IGuildMissionBase, IGuildLogBase, IGuildEventPipeBase, IGuildEventDispatcherBase, IGuildActivityBase, IGuildMailBase, IGuildGMCmdBase, IGuildOperationalActivityBase, IGuildGuildBattleBase, IGuildTalentBase, IGuildExpeditionTeamBase, IGuildEnvBase
{
	protected List<IGuildCompBase> m_compList = new List<IGuildCompBase>();

	protected IGuildDataContainerProvider m_dcProvider;

	protected IGuildCompBasicBase m_compBasicBase;

	protected IGuildCompMembersBase m_compMembersBase;

	protected IGuildCompSummaryBase m_compSummaryBase;

	protected IGuildCompMomentBase m_compMomentBase;

	protected IGuildCompMissionBase m_compMissionBase;

	protected IGuildCompLogBase m_compLogBase;

	protected IGuildCompEventPipeBase m_compEventPipeBase;

	protected IGuildCompEventDispatcherBase m_compEventDispatcherBase;

	protected IGuildCompActivityBase m_compActivityBase;

	protected IGuildCompMailBase m_compMailBase;

	protected IGuildCompGMCmdBase m_compGMCmdBase;

	protected IGuildCompOperationalActivityBase m_compOperationalActivityBase;

	protected IGuildCompTalentBase m_compTalentBase;

	protected IGuildCompExpeditionTeamBase m_compExpeditionTeamBase;

	protected IGuildCompGuildBattleBase m_compGuildBattleBase;

	protected IGuildCompBattlePveBase m_compBattlePveBase;

	protected bool m_isCompCreated;

	public GuildBase(IGuildDataContainerProvider _1)
	{
		m_dcProvider = _1;
	}

	public virtual bool _0024fcC()
	{
		if (!m_isCompCreated)
		{
			_0024PG();
			AfterCreateComps();
			m_isCompCreated = true;
		}
		if (!_0024FcC())
		{
			DebugUtility._0024rdb("GuildBase::Initialize InitComps Failed");
			return false;
		}
		if (!_0024gcC())
		{
			DebugUtility._0024rdb("GuildBase::Initialize PostInitComps Failed");
			return false;
		}
		_0024GcC();
		return true;
	}

	protected void _0024PG()
	{
		m_compBasicBase = CreateCompBasic();
		m_compList.Add(m_compBasicBase);
		m_compMembersBase = CreateCompMembers();
		m_compList.Add(m_compMembersBase);
		m_compSummaryBase = CreateCompSummary();
		m_compList.Add(m_compSummaryBase);
		m_compMomentBase = CreateCompMoment();
		m_compList.Add(m_compMomentBase);
		m_compMissionBase = CreateCompMission();
		m_compList.Add(m_compMissionBase);
		m_compLogBase = CreateCompLog();
		m_compList.Add(m_compLogBase);
		m_compEventPipeBase = CreateCompEventPipe();
		m_compList.Add(m_compEventPipeBase);
		m_compEventDispatcherBase = CreateCompEventDispatcher();
		m_compList.Add(m_compEventDispatcherBase);
		m_compActivityBase = CreateCompActivity();
		m_compList.Add(m_compActivityBase);
		m_compMailBase = CreateCompMail();
		m_compList.Add(m_compMailBase);
		m_compGMCmdBase = CreateCompGMCmd();
		m_compList.Add(m_compGMCmdBase);
		m_compOperationalActivityBase = CreateCompOperationalActivity();
		m_compList.Add(m_compOperationalActivityBase);
		m_compTalentBase = CreateCompTalent();
		m_compList.Add(m_compTalentBase);
		m_compExpeditionTeamBase = CreateCompExpeditionTeam();
		m_compList.Add(m_compExpeditionTeamBase);
		m_compGuildBattleBase = CreateCompGuildBattle();
		m_compList.Add(m_compGuildBattleBase);
		m_compBattlePveBase = CreateCompBattlePve();
		m_compList.Add(m_compBattlePveBase);
	}

	protected virtual void AfterCreateComps()
	{
	}

	protected virtual bool _0024FcC()
	{
		foreach (IGuildCompBase comp in m_compList)
		{
			if (!comp.Init())
			{
				return false;
			}
		}
		return true;
	}

	protected virtual bool _0024gcC()
	{
		foreach (IGuildCompBase comp in m_compList)
		{
			if (!comp.PostInit())
			{
				return false;
			}
		}
		return true;
	}

	protected virtual bool _0024GcC()
	{
		return true;
	}

	public virtual int Tick()
	{
		foreach (IGuildCompBase comp in m_compList)
		{
			comp.Tick();
		}
		return 0;
	}

	public IGuildCompBasicBase _0024hcC()
	{
		return m_compBasicBase;
	}

	public IGuildCompMembersBase _0024HcC()
	{
		return m_compMembersBase;
	}

	public IGuildCompSummaryBase _0024icC()
	{
		return m_compSummaryBase;
	}

	public IGuildCompMomentBase _0024IcC()
	{
		return m_compMomentBase;
	}

	public IGuildCompMissionBase _0024jcC()
	{
		return m_compMissionBase;
	}

	public IGuildCompEventPipeBase _0024JcC()
	{
		return m_compEventPipeBase;
	}

	public IGuildCompEventDispatcherBase _0024kcC()
	{
		return m_compEventDispatcherBase;
	}

	public IGuildCompActivityBase _0024KcC()
	{
		return m_compActivityBase;
	}

	public IGuildCompGMCmdBase _0024lcC()
	{
		return m_compGMCmdBase;
	}

	public IGuildCompOperationalActivityBase _0024LcC()
	{
		return m_compOperationalActivityBase;
	}

	public IGuildCompTalentBase _0024mcC()
	{
		return m_compTalentBase;
	}

	public IGuildCompExpeditionTeamBase _0024McC()
	{
		return m_compExpeditionTeamBase;
	}

	public IGuildCompBattlePveBase _0024ncC()
	{
		return m_compBattlePveBase;
	}

	public IGuildCompGuildBattleBase _0024NcC()
	{
		return m_compGuildBattleBase;
	}

	protected abstract IGuildCompBasicBase CreateCompBasic();

	protected abstract IGuildCompMembersBase CreateCompMembers();

	protected abstract IGuildCompSummaryBase CreateCompSummary();

	protected abstract IGuildCompMomentBase CreateCompMoment();

	protected abstract IGuildCompMissionBase CreateCompMission();

	protected abstract IGuildCompLogBase CreateCompLog();

	protected abstract IGuildCompEventPipeBase CreateCompEventPipe();

	protected abstract IGuildCompEventDispatcherBase CreateCompEventDispatcher();

	protected abstract IGuildCompActivityBase CreateCompActivity();

	protected abstract IGuildCompMailBase CreateCompMail();

	protected abstract IGuildCompGMCmdBase CreateCompGMCmd();

	protected abstract IGuildCompOperationalActivityBase CreateCompOperationalActivity();

	protected abstract IGuildCompTalentBase CreateCompTalent();

	protected abstract IGuildCompExpeditionTeamBase CreateCompExpeditionTeam();

	protected abstract IGuildCompGuildBattleBase CreateCompGuildBattle();

	protected abstract IGuildCompBattlePveBase CreateCompBattlePve();

	public ulong _0024wAC()
	{
		return m_compBasicBase._0024wAC();
	}

	public string _0024WAC()
	{
		return m_compBasicBase._0024WAC();
	}

	public string _0024xAC()
	{
		return m_compBasicBase._0024xAC();
	}

	public string _0024XAC()
	{
		return m_compBasicBase._0024XAC();
	}

	public bool _0024yAC()
	{
		return m_compBasicBase._0024yAC();
	}

	public bool _0024YAC()
	{
		return m_compBasicBase._0024YAC();
	}

	public bool _0024zAC(string _1, string _1, string _1, out int _1)
	{
		return m_compBasicBase._0024zAC(_1, _1, _1, out _1);
	}

	public bool _0024ZAC(string _1, string _1, string _1, out int _1)
	{
		return m_compBasicBase._0024ZAC(_1, _1, _1, out _1);
	}

	public void _0024abC(string _1, bool _1, out int _1)
	{
		m_compBasicBase._0024abC(_1, _1, out _1);
	}

	public bool _0024AbC(string _1, string _1, out int _1)
	{
		return m_compBasicBase._0024AbC(_1, _1, out _1);
	}

	public bool _0024bbC(string _1, out int _1)
	{
		return m_compBasicBase._0024bbC(_1, out _1);
	}

	public bool _0024BbC(string _1)
	{
		return m_compBasicBase._0024BbC(_1);
	}

	public void _0024EbC(DateTime _1)
	{
		m_compBasicBase._0024EbC(_1);
	}

	public DateTime _0024fbC()
	{
		return m_compBasicBase._0024fbC();
	}

	public void _0024FbC(DateTime _1)
	{
		m_compBasicBase._0024FbC(_1);
	}

	public void _0024gbC()
	{
		m_compBasicBase._0024gbC();
	}

	public void _0024GbC()
	{
		m_compBasicBase._0024GbC();
	}

	public bool _0024hbC(string _1, out int _1)
	{
		return m_compBasicBase._0024hbC(_1, out _1);
	}

	public bool _0024HbC(string _1, out int _1)
	{
		return m_compBasicBase._0024HbC(_1, out _1);
	}

	public void _0024ibC(string _1)
	{
		m_compBasicBase._0024ibC(_1);
	}

	public int _0024IbC()
	{
		return m_compBasicBase._0024IbC();
	}

	public DateTime _0024jbC()
	{
		return m_compBasicBase._0024jbC();
	}

	public void _0024JbC(DateTime _1)
	{
		m_compBasicBase._0024JbC(_1);
	}

	public void OnGuildNameModify(string _1)
	{
		m_compBasicBase.OnGuildNameModify(_1);
	}

	public long _0024kbC()
	{
		return m_compBasicBase._0024kbC();
	}

	public DateTime _0024KbC()
	{
		return m_compBasicBase._0024KbC();
	}

	public IEnumerable<GuildMemberInfo> _0024BBC()
	{
		return m_compMembersBase._0024BBC();
	}

	public bool _0024cBC()
	{
		return m_compMembersBase._0024cBC();
	}

	public IEnumerable<string> _0024CBC()
	{
		return m_compMembersBase._0024CBC();
	}

	public bool _0024dBC()
	{
		return m_compMembersBase._0024dBC();
	}

	public GuildMemberInfo _0024DBC()
	{
		return m_compMembersBase._0024DBC();
	}

	public List<GuildMemberInfo> _0024eBC()
	{
		return m_compMembersBase._0024eBC();
	}

	public GuildMemberInfo _0024FBC(string _1)
	{
		return m_compMembersBase._0024FBC(_1);
	}

	public bool _0024gBC(string _1)
	{
		return m_compMembersBase._0024gBC(_1);
	}

	public void _0024GBC(string _1)
	{
		m_compMembersBase._0024GBC(_1);
	}

	public void _0024hBC()
	{
		m_compMembersBase._0024hBC();
	}

	public List<GuildMemberInfo> _0024EBC()
	{
		return m_compMembersBase._0024EBC();
	}

	public List<GuildMemberInfo> _0024fBC()
	{
		return m_compMembersBase._0024fBC();
	}

	public bool _0024HBC(string _1, string _1, out int _1)
	{
		return m_compMembersBase._0024HBC(_1, _1, out _1);
	}

	public bool _0024iBC(string _1, string _1, out int _1)
	{
		return m_compMembersBase._0024iBC(_1, _1, out _1);
	}

	public bool _0024IBC(string _1, string _1, out int _1)
	{
		return m_compMembersBase._0024IBC(_1, _1, out _1);
	}

	public void _0024jBC(string _1, UserSummary _1)
	{
		m_compMembersBase._0024jBC(_1, _1);
	}

	public int _0024JBC()
	{
		return m_compMembersBase._0024JBC();
	}

	public int _0024kBC()
	{
		return m_compMembersBase._0024kBC();
	}

	public bool _0024KBC(string _1)
	{
		return m_compMembersBase._0024KBC(_1);
	}

	public void _0024lBC(GuildMemberInfo _1)
	{
		m_compMembersBase._0024lBC(_1);
	}

	public void _0024LBC(string _1, GuildMemberQuitReasonType _1)
	{
		m_compMembersBase._0024LBC(_1, _1);
	}

	public bool _0024mBC(string _1, string _1, out int _1)
	{
		return m_compMembersBase._0024mBC(_1, _1, out _1);
	}

	public void _0024MBC(string _1, int _1)
	{
		m_compMembersBase._0024MBC(_1, _1);
	}

	public void _0024pBC(int _1)
	{
		m_compMembersBase._0024pBC(_1);
	}

	public GuildSummaryInfo _0024EcC()
	{
		return m_compSummaryBase._0024EcC();
	}

	public IEnumerable<GuildMomentInfo> _0024zBC()
	{
		return m_compMomentBase._0024zBC();
	}

	public GuildMomentInfo _0024ZBC(ulong _1)
	{
		return m_compMomentBase._0024ZBC(_1);
	}

	public MomentOfAssistDelegateMission _0024acC(string _1, int _1)
	{
		return m_compMomentBase._0024acC(_1, _1);
	}

	public MomentOfCooperateDelegateMission _0024AcC(string _1, int _1)
	{
		return m_compMomentBase._0024AcC(_1, _1);
	}

	public int _0024bcC()
	{
		return m_compMomentBase._0024bcC();
	}

	public bool _0024BcC(MomentOfAssistDelegateMission _1)
	{
		return m_compMomentBase._0024BcC(_1);
	}

	public bool _0024ccC(string _1, ulong _1, out int _1)
	{
		return m_compMomentBase._0024ccC(_1, _1, out _1);
	}

	public bool _0024CcC(string _1, ulong _1, int _1, out int _1)
	{
		return m_compMomentBase._0024CcC(_1, _1, _1, out _1);
	}

	public bool _0024dcC(GuildMomentInfo _1)
	{
		return m_compMomentBase._0024dcC(_1);
	}

	public List<ILBGuildProcessingMissionBase> _0024PBC()
	{
		return m_compMissionBase._0024PBC();
	}

	public bool _0024qBC(string _1, int _1, bool _1, out int _1)
	{
		return m_compMissionBase._0024qBC(_1, _1, _1, out _1);
	}

	public void _0024QBC(int _1, string _1)
	{
		m_compMissionBase._0024QBC(_1, _1);
	}

	public bool _0024rBC(int _1, DateTime _1, int _1, int _1, out int _1, out ILBGuildProcessingMissionBase _1)
	{
		return m_compMissionBase._0024rBC(_1, _1, _1, _1, out _1, out _1);
	}

	public bool _0024RBC(int _1, out int _1)
	{
		return m_compMissionBase._0024RBC(_1, out _1);
	}

	public void _0024rbC(GameEvent _1)
	{
		m_compEventPipeBase._0024rbC(_1);
	}

	public void _0024lbC(Action _1)
	{
		m_compEventDispatcherBase._0024lbC(_1);
	}

	public void _0024LbC(Action _1)
	{
		m_compEventDispatcherBase._0024LbC(_1);
	}

	public void _0024mbC(Action<GuildMemberInfo> _1)
	{
		m_compEventDispatcherBase._0024mbC(_1);
	}

	public void _0024MbC(Action<GuildMemberInfo, GuildMemberQuitReasonType> _1)
	{
		m_compEventDispatcherBase._0024MbC(_1);
	}

	public void _0024nbC(Action _1)
	{
		m_compEventDispatcherBase._0024nbC(_1);
	}

	public void _0024NbC(Action _1)
	{
		m_compEventDispatcherBase._0024NbC(_1);
	}

	public void _0024obC(Action<string, MomentOfAssistDelegateMission> _1)
	{
		m_compEventDispatcherBase._0024obC(_1);
	}

	public void _0024ObC(Action<string, MomentOfCooperateDelegateMission> _1)
	{
		m_compEventDispatcherBase._0024ObC(_1);
	}

	public void _0024pbC(Action<GuildMemberInfo> _1)
	{
		m_compEventDispatcherBase._0024pbC(_1);
	}

	public void _0024PbC(Action<string> _1)
	{
		m_compEventDispatcherBase._0024PbC(_1);
	}

	public IEnumerable<GuildLogInfo> _0024bBC()
	{
		return m_compLogBase._0024bBC();
	}

	public ILBGuildActivityBase _0024QAC(GuildActivityType _1)
	{
		return m_compActivityBase._0024QAC(_1);
	}

	public ILBGuildExpeditionActivityBase _0024rAC()
	{
		return m_compActivityBase._0024rAC();
	}

	public bool _0024RAC(GuildActivityType _1)
	{
		return m_compActivityBase._0024RAC(_1);
	}

	public bool _0024sAC(ulong _1)
	{
		return m_compActivityBase._0024sAC(_1);
	}

	public ILBGuildActivityBase _0024SAC(ulong _1)
	{
		return m_compActivityBase._0024SAC(_1);
	}

	public bool _0024tAC(string _1, ulong _1, int _1, out int _1)
	{
		return m_compActivityBase._0024tAC(_1, _1, _1, out _1);
	}

	public bool _0024oAC(string _1, ulong _1, int _1, int _1, IEnumerable<int> _1, out int _1)
	{
		return m_compActivityBase._0024oAC(_1, _1, _1, _1, _1, out _1);
	}

	public bool _0024OAC(string _1, ulong _1, int _1, out int _1)
	{
		return m_compActivityBase._0024OAC(_1, _1, _1, out _1);
	}

	public bool _0024pAC(string _1, ulong _1, int _1)
	{
		return m_compActivityBase._0024pAC(_1, _1, _1);
	}

	public void _0024PAC(int _1)
	{
		m_compActivityBase._0024PAC(_1);
	}

	public int _0024qAC()
	{
		return m_compActivityBase._0024qAC();
	}

	public int _0024ecC(ulong _1)
	{
		return m_compOperationalActivityBase._0024ecC(_1);
	}

	public bool _0024SbC(string _1, string _1, List<string> _1, Dictionary<string, string> _1, out int _1)
	{
		return m_compGMCmdBase._0024SbC(_1, _1, _1, _1, out _1);
	}

	public bool CanGuildBattleApply(string _1, bool _1, out int _1)
	{
		return m_compGuildBattleBase.CanGuildBattleApply(_1, _1, out _1);
	}

	public bool CanGuildBattleSetAutoApply(string _1, bool _1, out int _1)
	{
		return m_compGuildBattleBase.CanGuildBattleSetAutoApply(_1, _1, out _1);
	}

	public bool _0024ubC(string _1, out int _1)
	{
		return m_compGuildBattleBase._0024ubC(_1, out _1);
	}

	public bool _0024UbC(string _1, string _1, out int _1)
	{
		return m_compGuildBattleBase._0024UbC(_1, _1, out _1);
	}

	public bool _0024vbC(string _1, out int _1)
	{
		return m_compGuildBattleBase._0024vbC(_1, out _1);
	}

	public bool _0024VbC(string _1, ulong _1, int _1, out int _1)
	{
		return m_compGuildBattleBase._0024VbC(_1, _1, _1, out _1);
	}

	public GuildTalentStatusInfo _0024WbC(int _1)
	{
		return m_compTalentBase._0024WbC(_1);
	}

	public bool _0024xbC(string _1, int _1, bool _1, out int _1)
	{
		return m_compTalentBase._0024xbC(_1, _1, _1, out _1);
	}

	public int _0024XbC()
	{
		return m_compTalentBase._0024XbC();
	}

	public bool _0024ybC(string _1, int _1, out int _1)
	{
		return m_compTalentBase._0024ybC(_1, _1, out _1);
	}

	public void _0024zbC(int _1)
	{
		m_compTalentBase._0024zbC(_1);
	}

	public bool _0024YbC(string _1, out int _1)
	{
		return m_compTalentBase._0024YbC(_1, out _1);
	}

	public void _0024ZbC()
	{
		m_compTalentBase._0024ZbC();
	}

	public int _0024aBC(GuildTalentTreeEffectType _1)
	{
		return m_compTalentBase._0024aBC(_1);
	}

	public int _0024RbC()
	{
		return m_compExpeditionTeamBase._0024RbC();
	}

	public int _0024sbC()
	{
		return m_compExpeditionTeamBase._0024sbC();
	}
}
