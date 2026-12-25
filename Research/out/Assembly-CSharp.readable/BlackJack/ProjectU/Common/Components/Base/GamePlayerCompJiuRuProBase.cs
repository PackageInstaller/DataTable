using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common.Components.Base;

public class GamePlayerCompJiuRuProBase : GamePlayerCompBase, IGamePlayerCompJiuRuProBase, IGamePlayerComp, IGamePlayerJiuRuProBase, ICustomizedProviderForBattle
{
	[CompilerGenerated]
	private int _0024UMb;

	[CompilerGenerated]
	private int _0024vMb;

	private IJiuRuProDataContainerBase _0024VMb;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	protected IGamePlayerConditionBase m_compConditionBase;

	protected IGamePlayerCompMissionBase m_compMissionBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IGamePlayerCompEquipSeparatorBase m_compEquipSeparatorBase;

	protected IGamePlayerCompBagBase m_compBagBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	protected IOperateLog m_operateLog;

	protected int GMTurnRound
	{
		[CompilerGenerated]
		get
		{
			return _0024UMb;
		}
		[CompilerGenerated]
		set
		{
			_0024UMb = value;
		}
	}

	protected int GMCharDied
	{
		[CompilerGenerated]
		get
		{
			return _0024vMb;
		}
		[CompilerGenerated]
		set
		{
			_0024vMb = value;
		}
	}

	protected GamePlayerCompJiuRuProBase(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override string GetName()
	{
		return "JiuRuPro";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024VMb = _0024NrB()._0024uRd();
		m_compOperationalActivityBase = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compBasicCtxBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compBattleBase = _0024NrB()._0024aQD<IGamePlayerCompBattleBase>("Battle");
		m_compConditionBase = _0024NrB()._0024aQD<IGamePlayerCompConditionBase>("Condition");
		m_compMissionBase = _0024NrB()._0024aQD<IGamePlayerCompMissionBase>("Mission");
		m_compEventPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compCharacterBase = _0024NrB()._0024aQD<IGamePlayerCompCharacterBase>("Character");
		m_compEquipSeparatorBase = _0024NrB()._0024aQD<IGamePlayerCompEquipSeparatorBase>("EquipSeparator");
		m_compFuncOpenBase = _0024NrB()._0024aQD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compBagBase = _0024NrB()._0024aQD<IGamePlayerCompBagBase>("Bag");
		m_operateLog = _0024NrB()._0024bQD().GetOperateLog();
		return true;
	}

	public override void _0024Bxd()
	{
		base._0024Bxd();
		if (m_compOperationalActivityBase == null)
		{
			return;
		}
		m_compOperationalActivityBase.EventOnOperationalActivityStarted -= (ILBOperationalActivityBase p1) =>
		{
			if (p1._0024fke() == OperationalActivityType.OperationalActivityType_JiuRuPro)
			{
				JiuRuProEntryInfo jiuRuProEntryInfo = _0024WzB();
				if (jiuRuProEntryInfo != null)
				{
					_0024OrB("JiuRuPro:{0} activited", jiuRuProEntryInfo.EntryId);
				}
				else
				{
					_0024OrB("JiuRuPro activity:{0} activited", p1._0024eke());
				}
			}
		};
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		m_compBattleBase._0024Kld(this);
		m_compOperationalActivityBase.EventOnOperationalActivityStarted += (ILBOperationalActivityBase p1) =>
		{
			if (p1._0024fke() == OperationalActivityType.OperationalActivityType_JiuRuPro)
			{
				JiuRuProEntryInfo jiuRuProEntryInfo = _0024WzB();
				if (jiuRuProEntryInfo != null)
				{
					_0024OrB("JiuRuPro:{0} activited", jiuRuProEntryInfo.EntryId);
				}
				else
				{
					_0024OrB("JiuRuPro activity:{0} activited", p1._0024eke());
				}
			}
		};
		return true;
	}

	public override void _0024FVd(uint p1)
	{
		base._0024FVd(p1);
		_0024MHe();
	}

	protected void _0024wzB(ILBOperationalActivityBase p1)
	{
		if (p1._0024fke() == OperationalActivityType.OperationalActivityType_JiuRuPro)
		{
			JiuRuProEntryInfo jiuRuProEntryInfo = _0024WzB();
			if (jiuRuProEntryInfo != null)
			{
				_0024OrB("JiuRuPro:{0} activited", jiuRuProEntryInfo.EntryId);
			}
			else
			{
				_0024OrB("JiuRuPro activity:{0} activited", p1._0024eke());
			}
		}
	}

	protected virtual void _0024MHe()
	{
		foreach (JiuRuProEntryInfo item in _0024VMb._0024GCE(m_compBasicCtxBase._0024PUd()))
		{
			_0024VMb._0024hCE(item.EntryId);
		}
	}

	public ConfigDataJiuRuProEntryInfo _0024cDe()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024wZD(OperationalActivityType.OperationalActivityType_JiuRuPro, ActivtyOpenLimitFlag.InOperation).FirstOrDefault();
		if (iLBOperationalActivityBase == null)
		{
			return null;
		}
		if (iLBOperationalActivityBase._0024Fke().OperationalActivityParms.Count == 0)
		{
			return null;
		}
		int p = iLBOperationalActivityBase._0024Fke().OperationalActivityParms.get_Item(0).P1;
		return ConfigDataLoader.Instance.GetConfigDataJiuRuProEntryInfo(p);
	}

	public JiuRuProEntryInfo _0024ude()
	{
		return _0024WzB();
	}

	public int _0024Ude()
	{
		return _0024zzB();
	}

	protected JiuRuProEntryInfo _0024WzB()
	{
		ConfigDataJiuRuProEntryInfo configDataJiuRuProEntryInfo = _0024cDe();
		if (configDataJiuRuProEntryInfo == null)
		{
			return null;
		}
		JiuRuProEntryInfo jiuRuProEntryInfo = _0024VMb._0024ECE(configDataJiuRuProEntryInfo.ID);
		if (jiuRuProEntryInfo == null)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024wZD(OperationalActivityType.OperationalActivityType_JiuRuPro, ActivtyOpenLimitFlag.InOperation).FirstOrDefault();
			jiuRuProEntryInfo = _0024VMb._0024fCE(configDataJiuRuProEntryInfo.ID, iLBOperationalActivityBase._0024Gke(), iLBOperationalActivityBase._0024hke());
		}
		if (m_compBasicCtxBase._0024PUd() > jiuRuProEntryInfo.EndTime)
		{
			return null;
		}
		return jiuRuProEntryInfo;
	}

	public bool _0024CDe(int p1, int p2, List<int> p3, out int p4)
	{
		p4 = 0;
		if (p3 == null)
		{
			p3 = new List<int>();
		}
		JiuRuProEntryInfo jiuRuProEntryInfo = _0024WzB();
		if (jiuRuProEntryInfo == null)
		{
			p4 = 15501;
			return false;
		}
		ConfigDataJiuRuProEntryInfo config = jiuRuProEntryInfo.Config;
		if (config == null)
		{
			p4 = -111;
			return false;
		}
		if (jiuRuProEntryInfo.TopLevel <= 0)
		{
			if (p2 != 1)
			{
				p4 = 15502;
				return false;
			}
		}
		else if (p2 > jiuRuProEntryInfo.TopLevel)
		{
			p4 = 15502;
			return false;
		}
		ConfigDataJiuRuProLevelInfo levelInfo = config.GetLevelInfo(p2);
		if (levelInfo == null)
		{
			p4 = -111;
			return false;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int item in p3)
		{
			hashSet.Add(item);
			if (config.OptionalAffixGroup == null || !config.OptionalAffixGroup.AffixIds.Contains(item))
			{
				p4 = 15503;
				return false;
			}
		}
		if (hashSet.Count > levelInfo.AffixNum)
		{
			p4 = 15504;
			return false;
		}
		if (hashSet.Count != p3.Count)
		{
			p4 = -33;
			return false;
		}
		return true;
	}

	protected void _0024xzB(int p1, int p2, List<int> p3, int p4)
	{
		JiuRuProEntryInfo jiuRuProEntryInfo = _0024WzB();
		if (jiuRuProEntryInfo != null && jiuRuProEntryInfo.Config != null)
		{
			m_compBattleBase._0024LKd(BattleType.BattleType_JiuRuPro, jiuRuProEntryInfo.EntryId, p2, p4);
			_0024VMb._0024FCE(jiuRuProEntryInfo.EntryId, p3);
			m_operateLog.OutputFightOperateLog(p4, BattleType.BattleType_JiuRuPro, BattleControlType.BattleControlType_Mone, BattleResult.Start);
		}
	}

	protected void _0024XzB(int p1, int p2, int p3, int p4, int p5, BattleRecord p6, BattleResultStatInfo p7)
	{
		JiuRuProEntryInfo jiuRuProEntryInfo = _0024VMb._0024ECE(p1);
		if (jiuRuProEntryInfo == null || jiuRuProEntryInfo.Config == null)
		{
			return;
		}
		int num = 0;
		List<JRProJumpRoundInfo> list = jiuRuProEntryInfo.Config.JumpRoundInfos;
		List<JRProJumpDiedInfo> list2 = jiuRuProEntryInfo.Config.JumpDiedInfos;
		if (p2 >= jiuRuProEntryInfo.Config.NormalLevelMax)
		{
			list = jiuRuProEntryInfo.Config.JumpRoundHardInfos;
			list2 = jiuRuProEntryInfo.Config.JumpDiedHardInfos;
		}
		JRProJumpRoundInfo jRProJumpRoundInfo = list.Find((JRProJumpRoundInfo jRProJumpRoundInfo2) => jRProJumpRoundInfo2.Round == p3);
		if (jRProJumpRoundInfo != null)
		{
			num = jRProJumpRoundInfo.LevelInc;
		}
		if (p4 > 0)
		{
			JRProJumpDiedInfo jRProJumpDiedInfo = list2.Find((JRProJumpDiedInfo jRProJumpDiedInfo2) => jRProJumpDiedInfo2.DiedNum == p4);
			if (jRProJumpDiedInfo != null && num > jRProJumpDiedInfo.LevelIncMax)
			{
				num = jRProJumpDiedInfo.LevelIncMax;
			}
		}
		int num2 = p2 + num;
		if (p2 < jiuRuProEntryInfo.Config.NormalLevelMax && num2 > jiuRuProEntryInfo.Config.NormalLevelMax)
		{
			num2 = jiuRuProEntryInfo.Config.NormalLevelMax;
		}
		_0024VMb._0024gCE(jiuRuProEntryInfo.EntryId, p2, p3, num2);
		m_compBattleBase._0024Eld(BattleType.BattleType_JiuRuPro, p6, p7._0024Sfb());
		m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.JiuRuProBattleFinished, p1, p2));
		Dictionary<string, object> dictionary = p6._0024jfb();
		if (dictionary == null)
		{
			dictionary = new Dictionary<string, object>();
		}
		string p8 = JsonConvert.SerializeObject(dictionary);
		m_operateLog.OutputFightOperateLog(p5, BattleType.BattleType_JiuRuPro, p6.m_controlTypes.get_Item(0), BattleResult.Win, p6, p7._0024Sfb(), null, null, p8);
		m_compBattleBase._0024rKd();
	}

	public void _0024nHe(int p1, int p2)
	{
		GMTurnRound = p1;
		GMCharDied = p2;
	}

	public void _0024NHe(int p1)
	{
		_0024VMb._0024DCE(p1);
	}

	public void _0024oHe(int p1, int p2)
	{
		_0024VMb._0024eCE(p1, p2);
	}

	protected IStaticActor _0024yzB(EquipSeparatorType p1, int p2)
	{
		return m_compEquipSeparatorBase._0024ItD(p1, p2);
	}

	protected int _0024YzB()
	{
		return m_compBattleBase._0024KKd(0);
	}

	protected int _0024zzB()
	{
		return m_compBattleBase._0024KKd(1);
	}

	protected ConfigDataBattleSceneInfo _0024ZzB()
	{
		int p = m_compBattleBase._0024KKd(2);
		return ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p);
	}

	public IEnumerable<BattleType> _0024Rld()
	{
		yield return BattleType.BattleType_JiuRuPro;
	}

	private bool _0024OHe(BattleType p1, out int p2)
	{
		p2 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024sld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $OHe
		return this._0024OHe(p1, out p2);
	}

	private IEnumerable<int> _0024pHe(BattleType p1)
	{
		if (p1 != BattleType.BattleType_JiuRuPro)
		{
			yield break;
		}
		JiuRuProEntryInfo jiuRuProEntryInfo = _0024VMb._0024ECE(_0024YzB());
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = _0024ZzB();
		if (jiuRuProEntryInfo == null || jiuRuProEntryInfo.Config == null || configDataBattleSceneInfo == null || (jiuRuProEntryInfo.Config.LimitedCareers.Count == 0 && jiuRuProEntryInfo.Config.LimitedSigns.Count == 0))
		{
			yield break;
		}
		int p2 = m_compBattleBase._0024Ild(configDataBattleSceneInfo.ID);
		IStaticActorPool staticActorPool = m_compCharacterBase._0024GND(configDataBattleSceneInfo.AttackStaticActorPoolId, p2);
		if (staticActorPool == null)
		{
			yield break;
		}
		foreach (IStaticActor item in staticActorPool._0024QQd())
		{
			if (jiuRuProEntryInfo.Config.LimitedCareers.Contains(item._0024ZgC()) || jiuRuProEntryInfo.Config.LimitedSigns.Contains(item._0024XgC()))
			{
				yield return item._0024IJC();
			}
		}
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024Sld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $pHe
		return this._0024pHe(p1);
	}

	private BattleBase _0024PHe(BattleType p1, IPropertiesCalculaterPool p2)
	{
		return new Battle4JiuRuPro(p2);
	}

	BattleBase ICustomizedProviderForBattle._0024tld(BattleType p1, IPropertiesCalculaterPool p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $PHe
		return this._0024PHe(p1, p2);
	}

	private void _0024qHe(BattleType p1)
	{
	}

	void ICustomizedProviderForBattle._0024Tld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $qHe
		this._0024qHe(p1);
	}

	private void _0024QHe(BattleType p1, out int p2)
	{
		p2 = 0;
	}

	void ICustomizedProviderForBattle._0024uld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $QHe
		this._0024QHe(p1, out p2);
	}

	private BattleCamp _0024rHe(BattleType p1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024Uld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $rHe
		return this._0024rHe(p1);
	}

	private bool _0024RHe(BattleType p1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024vld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $RHe
		return this._0024RHe(p1);
	}

	private bool _0024sHe(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024Vld(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $sHe
		return this._0024sHe(p1, p2, out p3);
	}

	public bool _0024ykd(BattleType p1)
	{
		return false;
	}

	public bool _0024Ykd(BattleType p1, int p2, out int p3)
	{
		throw new NotImplementedException();
	}

	private void _0024SHe(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
	}

	void ICustomizedProviderForBattle._0024wld(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $SHe
		this._0024SHe(p1, ref p2, ref p3, ref p4, ref p5);
	}

	private void _0024tHe(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
		if (p1 == BattleType.BattleType_JiuRuPro)
		{
			p2.ExtParams.set_Item(PlayerEnvExtType.JiuRuPro_Level, _0024zzB());
		}
	}

	void ICustomizedProviderForBattle._0024Wld(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $tHe
		this._0024tHe(p1, ref p2, ref p3, p4);
	}

	private void _0024THe(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
	}

	void ICustomizedProviderForBattle._0024xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $THe
		this._0024THe(p1, p2, ref p3, ref p4);
	}

	private void _0024uHe(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
		if (p1 != BattleType.BattleType_JiuRuPro)
		{
			return;
		}
		JiuRuProEntryInfo jiuRuProEntryInfo = _0024VMb._0024ECE(_0024YzB());
		if (jiuRuProEntryInfo == null || jiuRuProEntryInfo.Config == null)
		{
			return;
		}
		foreach (ConfigDataJiuRuProAffixInfo item in _0024aZB(jiuRuProEntryInfo))
		{
			if (item.AffixType == JiuRuProAffixType.JiuRuProAffixType_Assist)
			{
				if (item.AffixTarget == JiuRuProAffixTarget.JiuRuProAffixTarget_Both)
				{
					p3.AddRange(item.AffixIds);
					p4.AddRange(item.AffixIds);
				}
				else if (item.AffixTarget == JiuRuProAffixTarget.JiuRuProAffixTarget_Side)
				{
					p3.AddRange(item.AffixIds);
				}
				if (item.AffixTarget == JiuRuProAffixTarget.JiuRuProAffixTarget_Enemy)
				{
					p4.AddRange(item.AffixIds);
				}
			}
		}
	}

	void ICustomizedProviderForBattle._0024Xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $uHe
		this._0024uHe(p1, p2, ref p3, ref p4);
	}

	private IEnumerable<int> _0024UHe(BattleType p1)
	{
		if (p1 != BattleType.BattleType_JiuRuPro)
		{
			yield break;
		}
		JiuRuProEntryInfo jiuRuProEntryInfo = _0024VMb._0024ECE(_0024YzB());
		if (jiuRuProEntryInfo == null || jiuRuProEntryInfo.Config == null)
		{
			yield break;
		}
		List<ConfigDataJiuRuProAffixInfo> list = _0024aZB(jiuRuProEntryInfo);
		foreach (ConfigDataJiuRuProAffixInfo item in list)
		{
			if (item.AffixType != JiuRuProAffixType.JiuRuProAffixType_Trigger)
			{
				continue;
			}
			foreach (int affixId in item.AffixIds)
			{
				yield return affixId;
			}
		}
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024yld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $UHe
		return this._0024UHe(p1);
	}

	private List<ConfigDataJiuRuProAffixInfo> _0024aZB(JiuRuProEntryInfo p1)
	{
		List<ConfigDataJiuRuProAffixInfo> list = new List<ConfigDataJiuRuProAffixInfo>();
		if (p1.Config.GlobalAffixGroup != null)
		{
			list.AddRange(p1.Config.GlobalAffixGroup.AffixInfos);
		}
		ConfigDataJiuRuProLevelInfo levelInfo = p1.Config.GetLevelInfo(_0024zzB());
		if (levelInfo != null && levelInfo.LevelAffixGroup != null)
		{
			list.AddRange(levelInfo.LevelAffixGroup.AffixInfos);
		}
		foreach (int selectAffixId in p1.SelectAffixIds)
		{
			ConfigDataJiuRuProAffixInfo configDataJiuRuProAffixInfo = ConfigDataLoader.Instance.GetConfigDataJiuRuProAffixInfo(selectAffixId);
			if (configDataJiuRuProAffixInfo != null)
			{
				list.Add(configDataJiuRuProAffixInfo);
			}
		}
		return list;
	}
}
