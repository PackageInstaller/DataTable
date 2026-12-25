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

	public GuildBase(IGuildDataContainerProvider p1)
	{
		m_dcProvider = p1;
	}

	public virtual bool _0024adC()
	{
		if (!m_isCompCreated)
		{
			_0024PG();
			AfterCreateComps();
			m_isCompCreated = true;
		}
		if (!_0024AdC())
		{
			DebugUtility._0024WDb("GuildBase::Initialize InitComps Failed");
			return false;
		}
		if (!_0024bdC())
		{
			DebugUtility._0024WDb("GuildBase::Initialize PostInitComps Failed");
			return false;
		}
		_0024BdC();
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

	protected virtual bool _0024AdC()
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

	protected virtual bool _0024bdC()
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

	protected virtual bool _0024BdC()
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

	public IGuildCompBasicBase _0024cdC()
	{
		return m_compBasicBase;
	}

	public IGuildCompMembersBase _0024CdC()
	{
		return m_compMembersBase;
	}

	public IGuildCompSummaryBase _0024ddC()
	{
		return m_compSummaryBase;
	}

	public IGuildCompMomentBase _0024DdC()
	{
		return m_compMomentBase;
	}

	public IGuildCompMissionBase _0024edC()
	{
		return m_compMissionBase;
	}

	public IGuildCompEventPipeBase _0024EdC()
	{
		return m_compEventPipeBase;
	}

	public IGuildCompEventDispatcherBase _0024fdC()
	{
		return m_compEventDispatcherBase;
	}

	public IGuildCompActivityBase _0024FdC()
	{
		return m_compActivityBase;
	}

	public IGuildCompGMCmdBase _0024gdC()
	{
		return m_compGMCmdBase;
	}

	public IGuildCompOperationalActivityBase _0024GdC()
	{
		return m_compOperationalActivityBase;
	}

	public IGuildCompTalentBase _0024hdC()
	{
		return m_compTalentBase;
	}

	public IGuildCompExpeditionTeamBase _0024HdC()
	{
		return m_compExpeditionTeamBase;
	}

	public IGuildCompBattlePveBase _0024idC()
	{
		return m_compBattlePveBase;
	}

	public IGuildCompGuildBattleBase _0024IdC()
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

	public ulong _0024rBC()
	{
		return m_compBasicBase._0024rBC();
	}

	public string _0024RBC()
	{
		return m_compBasicBase._0024RBC();
	}

	public string _0024sBC()
	{
		return m_compBasicBase._0024sBC();
	}

	public string _0024SBC()
	{
		return m_compBasicBase._0024SBC();
	}

	public bool _0024tBC()
	{
		return m_compBasicBase._0024tBC();
	}

	public bool _0024TBC()
	{
		return m_compBasicBase._0024TBC();
	}

	public bool _0024uBC(string p1, string p2, string p3, out int p4)
	{
		return m_compBasicBase._0024uBC(p1, p2, p3, out p4);
	}

	public bool _0024UBC(string p1, string p2, string p3, out int p4)
	{
		return m_compBasicBase._0024UBC(p1, p2, p3, out p4);
	}

	public void _0024vBC(string p1, bool p2, out int p3)
	{
		m_compBasicBase._0024vBC(p1, p2, out p3);
	}

	public bool _0024VBC(string p1, string p2, out int p3)
	{
		return m_compBasicBase._0024VBC(p1, p2, out p3);
	}

	public bool _0024wBC(string p1, out int p2)
	{
		return m_compBasicBase._0024wBC(p1, out p2);
	}

	public bool _0024WBC(string p1)
	{
		return m_compBasicBase._0024WBC(p1);
	}

	public void _0024ZBC(DateTime p1)
	{
		m_compBasicBase._0024ZBC(p1);
	}

	public DateTime _0024acC()
	{
		return m_compBasicBase._0024acC();
	}

	public void _0024AcC(DateTime p1)
	{
		m_compBasicBase._0024AcC(p1);
	}

	public void _0024bcC()
	{
		m_compBasicBase._0024bcC();
	}

	public void _0024BcC()
	{
		m_compBasicBase._0024BcC();
	}

	public bool _0024ccC(string p1, out int p2)
	{
		return m_compBasicBase._0024ccC(p1, out p2);
	}

	public bool _0024CcC(string p1, out int p2)
	{
		return m_compBasicBase._0024CcC(p1, out p2);
	}

	public void _0024dcC(string p1)
	{
		m_compBasicBase._0024dcC(p1);
	}

	public int _0024DcC()
	{
		return m_compBasicBase._0024DcC();
	}

	public DateTime _0024ecC()
	{
		return m_compBasicBase._0024ecC();
	}

	public void _0024EcC(DateTime p1)
	{
		m_compBasicBase._0024EcC(p1);
	}

	public void OnGuildNameModify(string p1)
	{
		m_compBasicBase.OnGuildNameModify(p1);
	}

	public long _0024fcC()
	{
		return m_compBasicBase._0024fcC();
	}

	public DateTime _0024FcC()
	{
		return m_compBasicBase._0024FcC();
	}

	public IEnumerable<GuildMemberInfo> _0024WcC()
	{
		return m_compMembersBase._0024WcC();
	}

	public bool _0024xcC()
	{
		return m_compMembersBase._0024xcC();
	}

	public IEnumerable<string> _0024XcC()
	{
		return m_compMembersBase._0024XcC();
	}

	public bool _0024ycC()
	{
		return m_compMembersBase._0024ycC();
	}

	public GuildMemberInfo _0024YcC()
	{
		return m_compMembersBase._0024YcC();
	}

	public List<GuildMemberInfo> _0024zcC()
	{
		return m_compMembersBase._0024zcC();
	}

	public GuildMemberInfo _0024ACC(string p1)
	{
		return m_compMembersBase._0024ACC(p1);
	}

	public bool _0024bCC(string p1)
	{
		return m_compMembersBase._0024bCC(p1);
	}

	public void _0024BCC(string p1)
	{
		m_compMembersBase._0024BCC(p1);
	}

	public void _0024cCC()
	{
		m_compMembersBase._0024cCC();
	}

	public List<GuildMemberInfo> _0024ZcC()
	{
		return m_compMembersBase._0024ZcC();
	}

	public List<GuildMemberInfo> _0024aCC()
	{
		return m_compMembersBase._0024aCC();
	}

	public bool _0024CCC(string p1, string p2, out int p3)
	{
		return m_compMembersBase._0024CCC(p1, p2, out p3);
	}

	public bool _0024dCC(string p1, string p2, out int p3)
	{
		return m_compMembersBase._0024dCC(p1, p2, out p3);
	}

	public bool _0024DCC(string p1, string p2, out int p3)
	{
		return m_compMembersBase._0024DCC(p1, p2, out p3);
	}

	public void _0024eCC(string p1, UserSummary p2)
	{
		m_compMembersBase._0024eCC(p1, p2);
	}

	public int _0024ECC()
	{
		return m_compMembersBase._0024ECC();
	}

	public int _0024fCC()
	{
		return m_compMembersBase._0024fCC();
	}

	public bool _0024FCC(string p1)
	{
		return m_compMembersBase._0024FCC(p1);
	}

	public void _0024gCC(GuildMemberInfo p1)
	{
		m_compMembersBase._0024gCC(p1);
	}

	public void _0024GCC(string p1, GuildMemberQuitReasonType p2)
	{
		m_compMembersBase._0024GCC(p1, p2);
	}

	public bool _0024hCC(string p1, string p2, out int p3)
	{
		return m_compMembersBase._0024hCC(p1, p2, out p3);
	}

	public void _0024HCC(string p1, int p2)
	{
		m_compMembersBase._0024HCC(p1, p2);
	}

	public void _0024kCC(int p1)
	{
		m_compMembersBase._0024kCC(p1);
	}

	public GuildSummaryInfo _0024ZCC()
	{
		return m_compSummaryBase._0024ZCC();
	}

	public IEnumerable<GuildMomentInfo> _0024uCC()
	{
		return m_compMomentBase._0024uCC();
	}

	public GuildMomentInfo _0024UCC(ulong p1)
	{
		return m_compMomentBase._0024UCC(p1);
	}

	public MomentOfAssistDelegateMission _0024vCC(string p1, int p2)
	{
		return m_compMomentBase._0024vCC(p1, p2);
	}

	public MomentOfCooperateDelegateMission _0024VCC(string p1, int p2)
	{
		return m_compMomentBase._0024VCC(p1, p2);
	}

	public int _0024wCC()
	{
		return m_compMomentBase._0024wCC();
	}

	public bool _0024WCC(MomentOfAssistDelegateMission p1)
	{
		return m_compMomentBase._0024WCC(p1);
	}

	public bool _0024xCC(string p1, ulong p2, out int p3)
	{
		return m_compMomentBase._0024xCC(p1, p2, out p3);
	}

	public bool _0024XCC(string p1, ulong p2, int p3, out int p4)
	{
		return m_compMomentBase._0024XCC(p1, p2, p3, out p4);
	}

	public bool _0024yCC(GuildMomentInfo p1)
	{
		return m_compMomentBase._0024yCC(p1);
	}

	public List<ILBGuildProcessingMissionBase> _0024KCC()
	{
		return m_compMissionBase._0024KCC();
	}

	public bool _0024lCC(string p1, int p2, bool p3, out int p4)
	{
		return m_compMissionBase._0024lCC(p1, p2, p3, out p4);
	}

	public void _0024LCC(int p1, string p2)
	{
		m_compMissionBase._0024LCC(p1, p2);
	}

	public bool _0024mCC(int p1, DateTime p2, int p3, int p4, out int p5, out ILBGuildProcessingMissionBase p6)
	{
		return m_compMissionBase._0024mCC(p1, p2, p3, p4, out p5, out p6);
	}

	public bool _0024MCC(int p1, out int p2)
	{
		return m_compMissionBase._0024MCC(p1, out p2);
	}

	public void _0024mcC(GameEvent p1)
	{
		m_compEventPipeBase._0024mcC(p1);
	}

	public void _0024gcC(Action p1)
	{
		m_compEventDispatcherBase._0024gcC(p1);
	}

	public void _0024GcC(Action p1)
	{
		m_compEventDispatcherBase._0024GcC(p1);
	}

	public void _0024hcC(Action<GuildMemberInfo> p1)
	{
		m_compEventDispatcherBase._0024hcC(p1);
	}

	public void _0024HcC(Action<GuildMemberInfo, GuildMemberQuitReasonType> p1)
	{
		m_compEventDispatcherBase._0024HcC(p1);
	}

	public void _0024icC(Action p1)
	{
		m_compEventDispatcherBase._0024icC(p1);
	}

	public void _0024IcC(Action p1)
	{
		m_compEventDispatcherBase._0024IcC(p1);
	}

	public void _0024jcC(Action<string, MomentOfAssistDelegateMission> p1)
	{
		m_compEventDispatcherBase._0024jcC(p1);
	}

	public void _0024JcC(Action<string, MomentOfCooperateDelegateMission> p1)
	{
		m_compEventDispatcherBase._0024JcC(p1);
	}

	public void _0024kcC(Action<GuildMemberInfo> p1)
	{
		m_compEventDispatcherBase._0024kcC(p1);
	}

	public void _0024KcC(Action<string> p1)
	{
		m_compEventDispatcherBase._0024KcC(p1);
	}

	public IEnumerable<GuildLogInfo> _0024wcC()
	{
		return m_compLogBase._0024wcC();
	}

	public ILBGuildActivityBase _0024LBC(GuildActivityType p1)
	{
		return m_compActivityBase._0024LBC(p1);
	}

	public ILBGuildExpeditionActivityBase _0024mBC()
	{
		return m_compActivityBase._0024mBC();
	}

	public bool _0024MBC(GuildActivityType p1)
	{
		return m_compActivityBase._0024MBC(p1);
	}

	public bool _0024nBC(ulong p1)
	{
		return m_compActivityBase._0024nBC(p1);
	}

	public ILBGuildActivityBase _0024NBC(ulong p1)
	{
		return m_compActivityBase._0024NBC(p1);
	}

	public bool _0024oBC(string p1, ulong p2, int p3, out int p4)
	{
		return m_compActivityBase._0024oBC(p1, p2, p3, out p4);
	}

	public bool _0024jBC(string p1, ulong p2, int p3, int p4, IEnumerable<int> p5, out int p6)
	{
		return m_compActivityBase._0024jBC(p1, p2, p3, p4, p5, out p6);
	}

	public bool _0024JBC(string p1, ulong p2, int p3, out int p4)
	{
		return m_compActivityBase._0024JBC(p1, p2, p3, out p4);
	}

	public bool _0024kBC(string p1, ulong p2, int p3)
	{
		return m_compActivityBase._0024kBC(p1, p2, p3);
	}

	public void _0024KBC(int p1)
	{
		m_compActivityBase._0024KBC(p1);
	}

	public int _0024lBC()
	{
		return m_compActivityBase._0024lBC();
	}

	public int _0024zCC(ulong p1)
	{
		return m_compOperationalActivityBase._0024zCC(p1);
	}

	public bool _0024NcC(string p1, string p2, List<string> p3, Dictionary<string, string> p4, out int p5)
	{
		return m_compGMCmdBase._0024NcC(p1, p2, p3, p4, out p5);
	}

	public bool CanGuildBattleApply(string p1, bool p2, out int p3)
	{
		return m_compGuildBattleBase.CanGuildBattleApply(p1, p2, out p3);
	}

	public bool CanGuildBattleSetAutoApply(string p1, bool p2, out int p3)
	{
		return m_compGuildBattleBase.CanGuildBattleSetAutoApply(p1, p2, out p3);
	}

	public bool _0024pcC(string p1, out int p2)
	{
		return m_compGuildBattleBase._0024pcC(p1, out p2);
	}

	public bool _0024PcC(string p1, string p2, out int p3)
	{
		return m_compGuildBattleBase._0024PcC(p1, p2, out p3);
	}

	public bool _0024qcC(string p1, out int p2)
	{
		return m_compGuildBattleBase._0024qcC(p1, out p2);
	}

	public bool _0024QcC(string p1, ulong p2, int p3, out int p4)
	{
		return m_compGuildBattleBase._0024QcC(p1, p2, p3, out p4);
	}

	public GuildTalentStatusInfo _0024RcC(int p1)
	{
		return m_compTalentBase._0024RcC(p1);
	}

	public bool _0024scC(string p1, int p2, bool p3, out int p4)
	{
		return m_compTalentBase._0024scC(p1, p2, p3, out p4);
	}

	public int _0024ScC()
	{
		return m_compTalentBase._0024ScC();
	}

	public bool _0024tcC(string p1, int p2, out int p3)
	{
		return m_compTalentBase._0024tcC(p1, p2, out p3);
	}

	public void _0024ucC(int p1)
	{
		m_compTalentBase._0024ucC(p1);
	}

	public bool _0024TcC(string p1, out int p2)
	{
		return m_compTalentBase._0024TcC(p1, out p2);
	}

	public void _0024UcC()
	{
		m_compTalentBase._0024UcC();
	}

	public int _0024vcC(GuildTalentTreeEffectType p1)
	{
		return m_compTalentBase._0024vcC(p1);
	}

	public int _0024McC()
	{
		return m_compExpeditionTeamBase._0024McC();
	}

	public int _0024ncC()
	{
		return m_compExpeditionTeamBase._0024ncC();
	}
}
