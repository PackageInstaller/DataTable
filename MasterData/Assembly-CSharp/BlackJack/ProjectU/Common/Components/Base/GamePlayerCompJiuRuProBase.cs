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
	private int _0024xmb;

	[CompilerGenerated]
	private int _0024Xmb;

	private IJiuRuProDataContainerBase _0024ymb;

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
			return _0024xmb;
		}
		[CompilerGenerated]
		set
		{
			_0024xmb = value;
		}
	}

	protected int GMCharDied
	{
		[CompilerGenerated]
		get
		{
			return _0024Xmb;
		}
		[CompilerGenerated]
		set
		{
			_0024Xmb = value;
		}
	}

	protected GamePlayerCompJiuRuProBase(IGamePlayerCompOwner _1)
		: base(_1)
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
		_0024ymb = _0024fQB()._0024sQd();
		m_compOperationalActivityBase = _0024fQB()._0024ypD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compBasicCtxBase = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compBattleBase = _0024fQB()._0024ypD<IGamePlayerCompBattleBase>("Battle");
		m_compConditionBase = _0024fQB()._0024ypD<IGamePlayerCompConditionBase>("Condition");
		m_compMissionBase = _0024fQB()._0024ypD<IGamePlayerCompMissionBase>("Mission");
		m_compEventPipeBase = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compCharacterBase = _0024fQB()._0024ypD<IGamePlayerCompCharacterBase>("Character");
		m_compEquipSeparatorBase = _0024fQB()._0024ypD<IGamePlayerCompEquipSeparatorBase>("EquipSeparator");
		m_compFuncOpenBase = _0024fQB()._0024ypD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compBagBase = _0024fQB()._0024ypD<IGamePlayerCompBagBase>("Bag");
		m_operateLog = _0024fQB()._0024zpD().GetOperateLog();
		return true;
	}

	public override void _0024ZVd()
	{
		base._0024ZVd();
		if (m_compOperationalActivityBase == null)
		{
			return;
		}
		m_compOperationalActivityBase.EventOnOperationalActivityStarted -= (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024qIe() == OperationalActivityType.OperationalActivityType_JiuRuPro)
			{
				JiuRuProEntryInfo jiuRuProEntryInfo = _0024lYB();
				if (jiuRuProEntryInfo != null)
				{
					_0024gQB("JiuRuPro:{0} activited", jiuRuProEntryInfo.EntryId);
				}
				else
				{
					_0024gQB("JiuRuPro activity:{0} activited", iLBOperationalActivityBase._0024pIe());
				}
			}
		};
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		m_compBattleBase._0024Ikd(this);
		m_compOperationalActivityBase.EventOnOperationalActivityStarted += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024qIe() == OperationalActivityType.OperationalActivityType_JiuRuPro)
			{
				JiuRuProEntryInfo jiuRuProEntryInfo = _0024lYB();
				if (jiuRuProEntryInfo != null)
				{
					_0024gQB("JiuRuPro:{0} activited", jiuRuProEntryInfo.EntryId);
				}
				else
				{
					_0024gQB("JiuRuPro activity:{0} activited", iLBOperationalActivityBase._0024pIe());
				}
			}
		};
		return true;
	}

	public override void _0024DUd(uint _1)
	{
		base._0024DUd(_1);
		_0024cGe();
	}

	protected void _0024KYB(ILBOperationalActivityBase _1)
	{
		if (_1._0024qIe() == OperationalActivityType.OperationalActivityType_JiuRuPro)
		{
			JiuRuProEntryInfo jiuRuProEntryInfo = _0024lYB();
			if (jiuRuProEntryInfo != null)
			{
				_0024gQB("JiuRuPro:{0} activited", jiuRuProEntryInfo.EntryId);
			}
			else
			{
				_0024gQB("JiuRuPro activity:{0} activited", _1._0024pIe());
			}
		}
	}

	protected virtual void _0024cGe()
	{
		foreach (JiuRuProEntryInfo item in _0024ymb._0024RbE(m_compBasicCtxBase._0024NTd()))
		{
			_0024ymb._0024sbE(item.EntryId);
		}
	}

	public ConfigDataJiuRuProEntryInfo _0024aCe()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024uYD(OperationalActivityType.OperationalActivityType_JiuRuPro, ActivtyOpenLimitFlag.InOperation).FirstOrDefault();
		if (iLBOperationalActivityBase == null)
		{
			return null;
		}
		if (iLBOperationalActivityBase._0024QIe().OperationalActivityParms.Count == 0)
		{
			return null;
		}
		int p = iLBOperationalActivityBase._0024QIe().OperationalActivityParms.get_Item(0).P1;
		return ConfigDataLoader.Instance.GetConfigDataJiuRuProEntryInfo(p);
	}

	public JiuRuProEntryInfo _0024sce()
	{
		return _0024lYB();
	}

	public int _0024Sce()
	{
		return _0024NYB();
	}

	protected JiuRuProEntryInfo _0024lYB()
	{
		ConfigDataJiuRuProEntryInfo configDataJiuRuProEntryInfo = _0024aCe();
		if (configDataJiuRuProEntryInfo == null)
		{
			return null;
		}
		JiuRuProEntryInfo jiuRuProEntryInfo = _0024ymb._0024PbE(configDataJiuRuProEntryInfo.ID);
		if (jiuRuProEntryInfo == null)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024uYD(OperationalActivityType.OperationalActivityType_JiuRuPro, ActivtyOpenLimitFlag.InOperation).FirstOrDefault();
			jiuRuProEntryInfo = _0024ymb._0024qbE(configDataJiuRuProEntryInfo.ID, iLBOperationalActivityBase._0024RIe(), iLBOperationalActivityBase._0024sIe());
		}
		if (m_compBasicCtxBase._0024NTd() > jiuRuProEntryInfo.EndTime)
		{
			return null;
		}
		return jiuRuProEntryInfo;
	}

	public bool _0024ACe(int _1, int _1, List<int> _1, out int _1)
	{
		_1 = 0;
		if (_1 == null)
		{
			_1 = new List<int>();
		}
		JiuRuProEntryInfo jiuRuProEntryInfo = _0024lYB();
		if (jiuRuProEntryInfo == null)
		{
			_1 = 15501;
			return false;
		}
		ConfigDataJiuRuProEntryInfo config = jiuRuProEntryInfo.Config;
		if (config == null)
		{
			_1 = -111;
			return false;
		}
		if (jiuRuProEntryInfo.TopLevel <= 0)
		{
			if (_1 != 1)
			{
				_1 = 15502;
				return false;
			}
		}
		else if (_1 > jiuRuProEntryInfo.TopLevel)
		{
			_1 = 15502;
			return false;
		}
		ConfigDataJiuRuProLevelInfo levelInfo = config.GetLevelInfo(_1);
		if (levelInfo == null)
		{
			_1 = -111;
			return false;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int item in _1)
		{
			hashSet.Add(item);
			if (config.OptionalAffixGroup == null || !config.OptionalAffixGroup.AffixIds.Contains(item))
			{
				_1 = 15503;
				return false;
			}
		}
		if (hashSet.Count > levelInfo.AffixNum)
		{
			_1 = 15504;
			return false;
		}
		if (hashSet.Count != _1.Count)
		{
			_1 = -33;
			return false;
		}
		return true;
	}

	protected void _0024LYB(int _1, int _1, List<int> _1, int _1)
	{
		JiuRuProEntryInfo jiuRuProEntryInfo = _0024lYB();
		if (jiuRuProEntryInfo != null && jiuRuProEntryInfo.Config != null)
		{
			m_compBattleBase._0024JJd(BattleType.BattleType_JiuRuPro, jiuRuProEntryInfo.EntryId, _1, _1);
			_0024ymb._0024QbE(jiuRuProEntryInfo.EntryId, _1);
			m_operateLog.OutputFightOperateLog(_1, BattleType.BattleType_JiuRuPro, BattleControlType.BattleControlType_Mone, BattleResult.Start);
		}
	}

	protected void _0024mYB(int _1, int _1, int _1, int _1, int _1, BattleRecord _1, BattleResultStatInfo _1)
	{
		JiuRuProEntryInfo jiuRuProEntryInfo = _0024ymb._0024PbE(_1);
		if (jiuRuProEntryInfo == null || jiuRuProEntryInfo.Config == null)
		{
			return;
		}
		int num = 0;
		List<JRProJumpRoundInfo> list = jiuRuProEntryInfo.Config.JumpRoundInfos;
		List<JRProJumpDiedInfo> list2 = jiuRuProEntryInfo.Config.JumpDiedInfos;
		if (_1 >= jiuRuProEntryInfo.Config.NormalLevelMax)
		{
			list = jiuRuProEntryInfo.Config.JumpRoundHardInfos;
			list2 = jiuRuProEntryInfo.Config.JumpDiedHardInfos;
		}
		JRProJumpRoundInfo jRProJumpRoundInfo = list.Find((JRProJumpRoundInfo jRProJumpRoundInfo2) => jRProJumpRoundInfo2.Round == _1);
		if (jRProJumpRoundInfo != null)
		{
			num = jRProJumpRoundInfo.LevelInc;
		}
		if (_1 > 0)
		{
			JRProJumpDiedInfo jRProJumpDiedInfo = list2.Find((JRProJumpDiedInfo jRProJumpDiedInfo2) => jRProJumpDiedInfo2.DiedNum == _1);
			if (jRProJumpDiedInfo != null && num > jRProJumpDiedInfo.LevelIncMax)
			{
				num = jRProJumpDiedInfo.LevelIncMax;
			}
		}
		int num2 = _1 + num;
		if (_1 < jiuRuProEntryInfo.Config.NormalLevelMax && num2 > jiuRuProEntryInfo.Config.NormalLevelMax)
		{
			num2 = jiuRuProEntryInfo.Config.NormalLevelMax;
		}
		_0024ymb._0024rbE(jiuRuProEntryInfo.EntryId, _1, _1, num2);
		m_compBattleBase._0024Ckd(BattleType.BattleType_JiuRuPro, _1, _1._0024MEb());
		m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.JiuRuProBattleFinished, _1, _1));
		Dictionary<string, object> dictionary = _1._0024dEb();
		if (dictionary == null)
		{
			dictionary = new Dictionary<string, object>();
		}
		string text = JsonConvert.SerializeObject(dictionary);
		m_operateLog.OutputFightOperateLog(_1, BattleType.BattleType_JiuRuPro, _1.m_controlTypes.get_Item(0), BattleResult.Win, _1, _1._0024MEb(), null, null, text);
		m_compBattleBase._0024pJd();
	}

	public void _0024CGe(int _1, int _1)
	{
		GMTurnRound = _1;
		GMCharDied = _1;
	}

	public void _0024dGe(int _1)
	{
		_0024ymb._0024ObE(_1);
	}

	public void _0024DGe(int _1, int _1)
	{
		_0024ymb._0024pbE(_1, _1);
	}

	protected IStaticActor _0024MYB(EquipSeparatorType _1, int _1)
	{
		return m_compEquipSeparatorBase._0024GsD(_1, _1);
	}

	protected int _0024nYB()
	{
		return m_compBattleBase._0024IJd(0);
	}

	protected int _0024NYB()
	{
		return m_compBattleBase._0024IJd(1);
	}

	protected ConfigDataBattleSceneInfo _0024oYB()
	{
		int num = m_compBattleBase._0024IJd(2);
		return ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(num);
	}

	public IEnumerable<BattleType> _0024Pkd()
	{
		yield return BattleType.BattleType_JiuRuPro;
	}

	private bool _0024eGe(BattleType _1, out int _1)
	{
		_1 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024qkd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $eGe
		return this._0024eGe(_1, out _1);
	}

	private IEnumerable<int> _0024EGe(BattleType _1)
	{
		if (_1 != BattleType.BattleType_JiuRuPro)
		{
			yield break;
		}
		JiuRuProEntryInfo jiuRuProEntryInfo = _0024ymb._0024PbE(_0024nYB());
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = _0024oYB();
		if (jiuRuProEntryInfo == null || jiuRuProEntryInfo.Config == null || configDataBattleSceneInfo == null || (jiuRuProEntryInfo.Config.LimitedCareers.Count == 0 && jiuRuProEntryInfo.Config.LimitedSigns.Count == 0))
		{
			yield break;
		}
		int num = m_compBattleBase._0024Gkd(configDataBattleSceneInfo.ID);
		IStaticActorPool staticActorPool = m_compCharacterBase._0024EMD(configDataBattleSceneInfo.AttackStaticActorPoolId, num);
		if (staticActorPool == null)
		{
			yield break;
		}
		foreach (IStaticActor item in staticActorPool._0024OPd())
		{
			if (jiuRuProEntryInfo.Config.LimitedCareers.Contains(item._0024eFC()) || jiuRuProEntryInfo.Config.LimitedSigns.Contains(item._0024cFC()))
			{
				yield return item._0024MIC();
			}
		}
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024Qkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $EGe
		return this._0024EGe(_1);
	}

	private BattleBase _0024fGe(BattleType _1, IPropertiesCalculaterPool _1)
	{
		return new Battle4JiuRuPro(_1);
	}

	BattleBase ICustomizedProviderForBattle._0024rkd(BattleType _1, IPropertiesCalculaterPool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $fGe
		return this._0024fGe(_1, _1);
	}

	private void _0024FGe(BattleType _1)
	{
	}

	void ICustomizedProviderForBattle._0024Rkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $FGe
		this._0024FGe(_1);
	}

	private void _0024gGe(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	void ICustomizedProviderForBattle._0024skd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $gGe
		this._0024gGe(_1, out _1);
	}

	private BattleCamp _0024GGe(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024Skd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $GGe
		return this._0024GGe(_1);
	}

	private bool _0024hGe(BattleType _1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024tkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $hGe
		return this._0024hGe(_1);
	}

	private bool _0024HGe(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024Tkd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $HGe
		return this._0024HGe(_1, _1, out _1);
	}

	public bool _0024wjd(BattleType _1)
	{
		return false;
	}

	public bool _0024Wjd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	private void _0024iGe(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024ukd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $iGe
		this._0024iGe(_1, ref _1, ref _1, ref _1, ref _1);
	}

	private void _0024IGe(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		if (_1 == BattleType.BattleType_JiuRuPro)
		{
			_1.ExtParams.set_Item(PlayerEnvExtType.JiuRuPro_Level, _0024NYB());
		}
	}

	void ICustomizedProviderForBattle._0024Ukd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $IGe
		this._0024IGe(_1, ref _1, ref _1, _1);
	}

	private void _0024jGe(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
	}

	void ICustomizedProviderForBattle._0024vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $jGe
		this._0024jGe(_1, _1, ref _1, ref _1);
	}

	private void _0024JGe(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		if (_1 != BattleType.BattleType_JiuRuPro)
		{
			return;
		}
		JiuRuProEntryInfo jiuRuProEntryInfo = _0024ymb._0024PbE(_0024nYB());
		if (jiuRuProEntryInfo == null || jiuRuProEntryInfo.Config == null)
		{
			return;
		}
		foreach (ConfigDataJiuRuProAffixInfo item in _0024OYB(jiuRuProEntryInfo))
		{
			if (item.AffixType == JiuRuProAffixType.JiuRuProAffixType_Assist)
			{
				if (item.AffixTarget == JiuRuProAffixTarget.JiuRuProAffixTarget_Both)
				{
					_1.AddRange(item.AffixIds);
					_1.AddRange(item.AffixIds);
				}
				else if (item.AffixTarget == JiuRuProAffixTarget.JiuRuProAffixTarget_Side)
				{
					_1.AddRange(item.AffixIds);
				}
				if (item.AffixTarget == JiuRuProAffixTarget.JiuRuProAffixTarget_Enemy)
				{
					_1.AddRange(item.AffixIds);
				}
			}
		}
	}

	void ICustomizedProviderForBattle._0024Vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $JGe
		this._0024JGe(_1, _1, ref _1, ref _1);
	}

	private IEnumerable<int> _0024kGe(BattleType _1)
	{
		if (_1 != BattleType.BattleType_JiuRuPro)
		{
			yield break;
		}
		JiuRuProEntryInfo jiuRuProEntryInfo = _0024ymb._0024PbE(_0024nYB());
		if (jiuRuProEntryInfo == null || jiuRuProEntryInfo.Config == null)
		{
			yield break;
		}
		List<ConfigDataJiuRuProAffixInfo> list = _0024OYB(jiuRuProEntryInfo);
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

	IEnumerable<int> ICustomizedProviderForBattle._0024wkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $kGe
		return this._0024kGe(_1);
	}

	private List<ConfigDataJiuRuProAffixInfo> _0024OYB(JiuRuProEntryInfo _1)
	{
		List<ConfigDataJiuRuProAffixInfo> list = new List<ConfigDataJiuRuProAffixInfo>();
		if (_1.Config.GlobalAffixGroup != null)
		{
			list.AddRange(_1.Config.GlobalAffixGroup.AffixInfos);
		}
		ConfigDataJiuRuProLevelInfo levelInfo = _1.Config.GetLevelInfo(_0024NYB());
		if (levelInfo != null && levelInfo.LevelAffixGroup != null)
		{
			list.AddRange(levelInfo.LevelAffixGroup.AffixInfos);
		}
		foreach (int selectAffixId in _1.SelectAffixIds)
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
