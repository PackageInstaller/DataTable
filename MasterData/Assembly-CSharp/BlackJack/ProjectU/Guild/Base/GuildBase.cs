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

	public virtual bool _0024jXc()
	{
		if (!m_isCompCreated)
		{
			_0024pG();
			AfterCreateComps();
			m_isCompCreated = true;
		}
		if (!_0024JXc())
		{
			DebugUtility._0024Pdb("GuildBase::Initialize InitComps Failed");
			return false;
		}
		if (!_0024kXc())
		{
			DebugUtility._0024Pdb("GuildBase::Initialize PostInitComps Failed");
			return false;
		}
		_0024KXc();
		return true;
	}

	protected void _0024pG()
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

	protected virtual bool _0024JXc()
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

	protected virtual bool _0024kXc()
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

	protected virtual bool _0024KXc()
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

	public IGuildCompBasicBase _0024lXc()
	{
		return m_compBasicBase;
	}

	public IGuildCompMembersBase _0024LXc()
	{
		return m_compMembersBase;
	}

	public IGuildCompSummaryBase _0024mXc()
	{
		return m_compSummaryBase;
	}

	public IGuildCompMomentBase _0024MXc()
	{
		return m_compMomentBase;
	}

	public IGuildCompMissionBase _0024nXc()
	{
		return m_compMissionBase;
	}

	public IGuildCompEventPipeBase _0024NXc()
	{
		return m_compEventPipeBase;
	}

	public IGuildCompEventDispatcherBase _0024oXc()
	{
		return m_compEventDispatcherBase;
	}

	public IGuildCompActivityBase _0024OXc()
	{
		return m_compActivityBase;
	}

	public IGuildCompGMCmdBase _0024pXc()
	{
		return m_compGMCmdBase;
	}

	public IGuildCompOperationalActivityBase _0024PXc()
	{
		return m_compOperationalActivityBase;
	}

	public IGuildCompTalentBase _0024qXc()
	{
		return m_compTalentBase;
	}

	public IGuildCompExpeditionTeamBase _0024QXc()
	{
		return m_compExpeditionTeamBase;
	}

	public IGuildCompBattlePveBase _0024rXc()
	{
		return m_compBattlePveBase;
	}

	public IGuildCompGuildBattleBase _0024RXc()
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

	public ulong _0024aWc()
	{
		return m_compBasicBase._0024aWc();
	}

	public string _0024AWc()
	{
		return m_compBasicBase._0024AWc();
	}

	public string _0024bWc()
	{
		return m_compBasicBase._0024bWc();
	}

	public string _0024BWc()
	{
		return m_compBasicBase._0024BWc();
	}

	public bool _0024cWc()
	{
		return m_compBasicBase._0024cWc();
	}

	public bool _0024CWc()
	{
		return m_compBasicBase._0024CWc();
	}

	public bool _0024dWc(string _1, string _1, string _1, out int _1)
	{
		return m_compBasicBase._0024dWc(_1, _1, _1, out _1);
	}

	public bool _0024DWc(string _1, string _1, string _1, out int _1)
	{
		return m_compBasicBase._0024DWc(_1, _1, _1, out _1);
	}

	public void _0024eWc(string _1, bool _1, out int _1)
	{
		m_compBasicBase._0024eWc(_1, _1, out _1);
	}

	public bool _0024EWc(string _1, string _1, out int _1)
	{
		return m_compBasicBase._0024EWc(_1, _1, out _1);
	}

	public bool _0024fWc(string _1, out int _1)
	{
		return m_compBasicBase._0024fWc(_1, out _1);
	}

	public bool _0024FWc(string _1)
	{
		return m_compBasicBase._0024FWc(_1);
	}

	public void _0024IWc(DateTime _1)
	{
		m_compBasicBase._0024IWc(_1);
	}

	public DateTime _0024jWc()
	{
		return m_compBasicBase._0024jWc();
	}

	public void _0024JWc(DateTime _1)
	{
		m_compBasicBase._0024JWc(_1);
	}

	public void _0024kWc()
	{
		m_compBasicBase._0024kWc();
	}

	public void _0024KWc()
	{
		m_compBasicBase._0024KWc();
	}

	public bool _0024lWc(string _1, out int _1)
	{
		return m_compBasicBase._0024lWc(_1, out _1);
	}

	public bool _0024LWc(string _1, out int _1)
	{
		return m_compBasicBase._0024LWc(_1, out _1);
	}

	public void _0024mWc(string _1)
	{
		m_compBasicBase._0024mWc(_1);
	}

	public int _0024MWc()
	{
		return m_compBasicBase._0024MWc();
	}

	public DateTime _0024nWc()
	{
		return m_compBasicBase._0024nWc();
	}

	public void _0024NWc(DateTime _1)
	{
		m_compBasicBase._0024NWc(_1);
	}

	public void OnGuildNameModify(string _1)
	{
		m_compBasicBase.OnGuildNameModify(_1);
	}

	public long _0024oWc()
	{
		return m_compBasicBase._0024oWc();
	}

	public DateTime _0024OWc()
	{
		return m_compBasicBase._0024OWc();
	}

	public IEnumerable<GuildMemberInfo> _0024Fxc()
	{
		return m_compMembersBase._0024Fxc();
	}

	public bool _0024gxc()
	{
		return m_compMembersBase._0024gxc();
	}

	public IEnumerable<string> _0024Gxc()
	{
		return m_compMembersBase._0024Gxc();
	}

	public bool _0024hxc()
	{
		return m_compMembersBase._0024hxc();
	}

	public GuildMemberInfo _0024Hxc()
	{
		return m_compMembersBase._0024Hxc();
	}

	public List<GuildMemberInfo> _0024ixc()
	{
		return m_compMembersBase._0024ixc();
	}

	public GuildMemberInfo _0024Jxc(string _1)
	{
		return m_compMembersBase._0024Jxc(_1);
	}

	public bool _0024kxc(string _1)
	{
		return m_compMembersBase._0024kxc(_1);
	}

	public void _0024Kxc(string _1)
	{
		m_compMembersBase._0024Kxc(_1);
	}

	public void _0024lxc()
	{
		m_compMembersBase._0024lxc();
	}

	public List<GuildMemberInfo> _0024Ixc()
	{
		return m_compMembersBase._0024Ixc();
	}

	public List<GuildMemberInfo> _0024jxc()
	{
		return m_compMembersBase._0024jxc();
	}

	public bool _0024Lxc(string _1, string _1, out int _1)
	{
		return m_compMembersBase._0024Lxc(_1, _1, out _1);
	}

	public bool _0024mxc(string _1, string _1, out int _1)
	{
		return m_compMembersBase._0024mxc(_1, _1, out _1);
	}

	public bool _0024Mxc(string _1, string _1, out int _1)
	{
		return m_compMembersBase._0024Mxc(_1, _1, out _1);
	}

	public void _0024nxc(string _1, UserSummary _1)
	{
		m_compMembersBase._0024nxc(_1, _1);
	}

	public int _0024Nxc()
	{
		return m_compMembersBase._0024Nxc();
	}

	public int _0024oxc()
	{
		return m_compMembersBase._0024oxc();
	}

	public bool _0024Oxc(string _1)
	{
		return m_compMembersBase._0024Oxc(_1);
	}

	public void _0024pxc(GuildMemberInfo _1)
	{
		m_compMembersBase._0024pxc(_1);
	}

	public void _0024Pxc(string _1, GuildMemberQuitReasonType _1)
	{
		m_compMembersBase._0024Pxc(_1, _1);
	}

	public bool _0024qxc(string _1, string _1, out int _1)
	{
		return m_compMembersBase._0024qxc(_1, _1, out _1);
	}

	public void _0024Qxc(string _1, int _1)
	{
		m_compMembersBase._0024Qxc(_1, _1);
	}

	public void _0024txc(int _1)
	{
		m_compMembersBase._0024txc(_1);
	}

	public GuildSummaryInfo _0024IXc()
	{
		return m_compSummaryBase._0024IXc();
	}

	public IEnumerable<GuildMomentInfo> _0024dXc()
	{
		return m_compMomentBase._0024dXc();
	}

	public GuildMomentInfo _0024DXc(ulong _1)
	{
		return m_compMomentBase._0024DXc(_1);
	}

	public MomentOfAssistDelegateMission _0024eXc(string _1, int _1)
	{
		return m_compMomentBase._0024eXc(_1, _1);
	}

	public MomentOfCooperateDelegateMission _0024EXc(string _1, int _1)
	{
		return m_compMomentBase._0024EXc(_1, _1);
	}

	public int _0024fXc()
	{
		return m_compMomentBase._0024fXc();
	}

	public bool _0024FXc(MomentOfAssistDelegateMission _1)
	{
		return m_compMomentBase._0024FXc(_1);
	}

	public bool _0024gXc(string _1, ulong _1, out int _1)
	{
		return m_compMomentBase._0024gXc(_1, _1, out _1);
	}

	public bool _0024GXc(string _1, ulong _1, int _1, out int _1)
	{
		return m_compMomentBase._0024GXc(_1, _1, _1, out _1);
	}

	public bool _0024hXc(GuildMomentInfo _1)
	{
		return m_compMomentBase._0024hXc(_1);
	}

	public List<ILBGuildProcessingMissionBase> _0024Txc()
	{
		return m_compMissionBase._0024Txc();
	}

	public bool _0024uxc(string _1, int _1, bool _1, out int _1)
	{
		return m_compMissionBase._0024uxc(_1, _1, _1, out _1);
	}

	public void _0024Uxc(int _1, string _1)
	{
		m_compMissionBase._0024Uxc(_1, _1);
	}

	public bool _0024vxc(int _1, DateTime _1, int _1, int _1, out int _1, out ILBGuildProcessingMissionBase _1)
	{
		return m_compMissionBase._0024vxc(_1, _1, _1, _1, out _1, out _1);
	}

	public bool _0024Vxc(int _1, out int _1)
	{
		return m_compMissionBase._0024Vxc(_1, out _1);
	}

	public void _0024vWc(GameEvent _1)
	{
		m_compEventPipeBase._0024vWc(_1);
	}

	public void _0024pWc(Action _1)
	{
		m_compEventDispatcherBase._0024pWc(_1);
	}

	public void _0024PWc(Action _1)
	{
		m_compEventDispatcherBase._0024PWc(_1);
	}

	public void _0024qWc(Action<GuildMemberInfo> _1)
	{
		m_compEventDispatcherBase._0024qWc(_1);
	}

	public void _0024QWc(Action<GuildMemberInfo, GuildMemberQuitReasonType> _1)
	{
		m_compEventDispatcherBase._0024QWc(_1);
	}

	public void _0024rWc(Action _1)
	{
		m_compEventDispatcherBase._0024rWc(_1);
	}

	public void _0024RWc(Action _1)
	{
		m_compEventDispatcherBase._0024RWc(_1);
	}

	public void _0024sWc(Action<string, MomentOfAssistDelegateMission> _1)
	{
		m_compEventDispatcherBase._0024sWc(_1);
	}

	public void _0024SWc(Action<string, MomentOfCooperateDelegateMission> _1)
	{
		m_compEventDispatcherBase._0024SWc(_1);
	}

	public void _0024tWc(Action<GuildMemberInfo> _1)
	{
		m_compEventDispatcherBase._0024tWc(_1);
	}

	public void _0024TWc(Action<string> _1)
	{
		m_compEventDispatcherBase._0024TWc(_1);
	}

	public IEnumerable<GuildLogInfo> _0024fxc()
	{
		return m_compLogBase._0024fxc();
	}

	public ILBGuildActivityBase _0024Uwc(GuildActivityType _1)
	{
		return m_compActivityBase._0024Uwc(_1);
	}

	public ILBGuildExpeditionActivityBase _0024vwc()
	{
		return m_compActivityBase._0024vwc();
	}

	public bool _0024Vwc(GuildActivityType _1)
	{
		return m_compActivityBase._0024Vwc(_1);
	}

	public bool _0024wwc(ulong _1)
	{
		return m_compActivityBase._0024wwc(_1);
	}

	public ILBGuildActivityBase _0024Wwc(ulong _1)
	{
		return m_compActivityBase._0024Wwc(_1);
	}

	public bool _0024xwc(string _1, ulong _1, int _1, out int _1)
	{
		return m_compActivityBase._0024xwc(_1, _1, _1, out _1);
	}

	public bool _0024swc(string _1, ulong _1, int _1, int _1, IEnumerable<int> _1, out int _1)
	{
		return m_compActivityBase._0024swc(_1, _1, _1, _1, _1, out _1);
	}

	public bool _0024Swc(string _1, ulong _1, int _1, out int _1)
	{
		return m_compActivityBase._0024Swc(_1, _1, _1, out _1);
	}

	public bool _0024twc(string _1, ulong _1, int _1)
	{
		return m_compActivityBase._0024twc(_1, _1, _1);
	}

	public void _0024Twc(int _1)
	{
		m_compActivityBase._0024Twc(_1);
	}

	public int _0024uwc()
	{
		return m_compActivityBase._0024uwc();
	}

	public int _0024iXc(ulong _1)
	{
		return m_compOperationalActivityBase._0024iXc(_1);
	}

	public bool _0024WWc(string _1, string _1, List<string> _1, Dictionary<string, string> _1, out int _1)
	{
		return m_compGMCmdBase._0024WWc(_1, _1, _1, _1, out _1);
	}

	public bool CanGuildBattleApply(string _1, bool _1, out int _1)
	{
		return m_compGuildBattleBase.CanGuildBattleApply(_1, _1, out _1);
	}

	public bool CanGuildBattleSetAutoApply(string _1, bool _1, out int _1)
	{
		return m_compGuildBattleBase.CanGuildBattleSetAutoApply(_1, _1, out _1);
	}

	public bool _0024yWc(string _1, out int _1)
	{
		return m_compGuildBattleBase._0024yWc(_1, out _1);
	}

	public bool _0024YWc(string _1, string _1, out int _1)
	{
		return m_compGuildBattleBase._0024YWc(_1, _1, out _1);
	}

	public bool _0024zWc(string _1, out int _1)
	{
		return m_compGuildBattleBase._0024zWc(_1, out _1);
	}

	public bool _0024ZWc(string _1, ulong _1, int _1, out int _1)
	{
		return m_compGuildBattleBase._0024ZWc(_1, _1, _1, out _1);
	}

	public GuildTalentStatusInfo _0024Axc(int _1)
	{
		return m_compTalentBase._0024Axc(_1);
	}

	public bool _0024bxc(string _1, int _1, bool _1, out int _1)
	{
		return m_compTalentBase._0024bxc(_1, _1, _1, out _1);
	}

	public int _0024Bxc()
	{
		return m_compTalentBase._0024Bxc();
	}

	public bool _0024cxc(string _1, int _1, out int _1)
	{
		return m_compTalentBase._0024cxc(_1, _1, out _1);
	}

	public void _0024dxc(int _1)
	{
		m_compTalentBase._0024dxc(_1);
	}

	public bool _0024Cxc(string _1, out int _1)
	{
		return m_compTalentBase._0024Cxc(_1, out _1);
	}

	public void _0024Dxc()
	{
		m_compTalentBase._0024Dxc();
	}

	public int _0024exc(GuildTalentTreeEffectType _1)
	{
		return m_compTalentBase._0024exc(_1);
	}

	public int _0024VWc()
	{
		return m_compExpeditionTeamBase._0024VWc();
	}

	public int _0024wWc()
	{
		return m_compExpeditionTeamBase._0024wWc();
	}
}
