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
	private int _0024Vkb;

	[CompilerGenerated]
	private int _0024wkb;

	private IJiuRuProDataContainerBase _0024Wkb;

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
			return _0024Vkb;
		}
		[CompilerGenerated]
		set
		{
			_0024Vkb = value;
		}
	}

	protected int GMCharDied
	{
		[CompilerGenerated]
		get
		{
			return _0024wkb;
		}
		[CompilerGenerated]
		set
		{
			_0024wkb = value;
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
		_0024Wkb = _0024kPB()._0024pmd();
		m_compOperationalActivityBase = _0024kPB()._0024ikD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compBasicCtxBase = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compBattleBase = _0024kPB()._0024ikD<IGamePlayerCompBattleBase>("Battle");
		m_compConditionBase = _0024kPB()._0024ikD<IGamePlayerCompConditionBase>("Condition");
		m_compMissionBase = _0024kPB()._0024ikD<IGamePlayerCompMissionBase>("Mission");
		m_compEventPipeBase = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compCharacterBase = _0024kPB()._0024ikD<IGamePlayerCompCharacterBase>("Character");
		m_compEquipSeparatorBase = _0024kPB()._0024ikD<IGamePlayerCompEquipSeparatorBase>("EquipSeparator");
		m_compFuncOpenBase = _0024kPB()._0024ikD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compBagBase = _0024kPB()._0024ikD<IGamePlayerCompBagBase>("Bag");
		m_operateLog = _0024kPB()._0024jkD().GetOperateLog();
		return true;
	}

	public override void _0024Vrd()
	{
		base._0024Vrd();
		if (m_compOperationalActivityBase == null)
		{
			return;
		}
		m_compOperationalActivityBase.EventOnOperationalActivityStarted -= (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024eCe() == OperationalActivityType.OperationalActivityType_JiuRuPro)
			{
				JiuRuProEntryInfo jiuRuProEntryInfo = _0024lXB();
				if (jiuRuProEntryInfo != null)
				{
					_0024lPB("JiuRuPro:{0} activited", jiuRuProEntryInfo.EntryId);
				}
				else
				{
					_0024lPB("JiuRuPro activity:{0} activited", iLBOperationalActivityBase._0024dCe());
				}
			}
		};
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		m_compBattleBase._0024gFd(this);
		m_compOperationalActivityBase.EventOnOperationalActivityStarted += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024eCe() == OperationalActivityType.OperationalActivityType_JiuRuPro)
			{
				JiuRuProEntryInfo jiuRuProEntryInfo = _0024lXB();
				if (jiuRuProEntryInfo != null)
				{
					_0024lPB("JiuRuPro:{0} activited", jiuRuProEntryInfo.EntryId);
				}
				else
				{
					_0024lPB("JiuRuPro activity:{0} activited", iLBOperationalActivityBase._0024dCe());
				}
			}
		};
		return true;
	}

	public override void _0024ZPd(uint _1)
	{
		base._0024ZPd(_1);
		_0024EAe();
	}

	protected void _0024KXB(ILBOperationalActivityBase _1)
	{
		if (_1._0024eCe() == OperationalActivityType.OperationalActivityType_JiuRuPro)
		{
			JiuRuProEntryInfo jiuRuProEntryInfo = _0024lXB();
			if (jiuRuProEntryInfo != null)
			{
				_0024lPB("JiuRuPro:{0} activited", jiuRuProEntryInfo.EntryId);
			}
			else
			{
				_0024lPB("JiuRuPro activity:{0} activited", _1._0024dCe());
			}
		}
	}

	protected virtual void _0024EAe()
	{
		foreach (JiuRuProEntryInfo item in _0024Wkb._0024XUe(m_compBasicCtxBase._0024Jpd()))
		{
			_0024Wkb._0024yUe(item.EntryId);
		}
	}

	public ConfigDataJiuRuProEntryInfo _0024IxD()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024CTD(OperationalActivityType.OperationalActivityType_JiuRuPro, ActivtyOpenLimitFlag.InOperation).FirstOrDefault();
		if (iLBOperationalActivityBase == null)
		{
			return null;
		}
		if (iLBOperationalActivityBase._0024ECe().OperationalActivityParms.Count == 0)
		{
			return null;
		}
		int p = iLBOperationalActivityBase._0024ECe().OperationalActivityParms.get_Item(0).P1;
		return ConfigDataLoader.Instance.GetConfigDataJiuRuProEntryInfo(p);
	}

	public JiuRuProEntryInfo _0024AxD()
	{
		return _0024lXB();
	}

	public int _0024bxD()
	{
		return _0024NXB();
	}

	protected JiuRuProEntryInfo _0024lXB()
	{
		ConfigDataJiuRuProEntryInfo configDataJiuRuProEntryInfo = _0024IxD();
		if (configDataJiuRuProEntryInfo == null)
		{
			return null;
		}
		JiuRuProEntryInfo jiuRuProEntryInfo = _0024Wkb._0024VUe(configDataJiuRuProEntryInfo.ID);
		if (jiuRuProEntryInfo == null)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024CTD(OperationalActivityType.OperationalActivityType_JiuRuPro, ActivtyOpenLimitFlag.InOperation).FirstOrDefault();
			jiuRuProEntryInfo = _0024Wkb._0024wUe(configDataJiuRuProEntryInfo.ID, iLBOperationalActivityBase._0024FCe(), iLBOperationalActivityBase._0024gCe());
		}
		if (m_compBasicCtxBase._0024Jpd() > jiuRuProEntryInfo.EndTime)
		{
			return null;
		}
		return jiuRuProEntryInfo;
	}

	public bool _0024jxD(int _1, int _1, List<int> _1, out int _1)
	{
		_1 = 0;
		if (_1 == null)
		{
			_1 = new List<int>();
		}
		JiuRuProEntryInfo jiuRuProEntryInfo = _0024lXB();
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

	protected void _0024LXB(int _1, int _1, List<int> _1, int _1)
	{
		JiuRuProEntryInfo jiuRuProEntryInfo = _0024lXB();
		if (jiuRuProEntryInfo != null && jiuRuProEntryInfo.Config != null)
		{
			m_compBattleBase._0024Hfd(BattleType.BattleType_JiuRuPro, jiuRuProEntryInfo.EntryId, _1, _1);
			_0024Wkb._0024WUe(jiuRuProEntryInfo.EntryId, _1);
			m_operateLog.OutputFightOperateLog(_1, BattleType.BattleType_JiuRuPro, BattleControlType.BattleControlType_Mone, BattleResult.Start);
		}
	}

	protected void _0024mXB(int _1, int _1, int _1, int _1, int _1, BattleRecord _1, BattleResultStatInfo _1)
	{
		JiuRuProEntryInfo jiuRuProEntryInfo = _0024Wkb._0024VUe(_1);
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
		_0024Wkb._0024xUe(jiuRuProEntryInfo.EntryId, _1, _1, num2);
		m_compBattleBase._0024aFd(BattleType.BattleType_JiuRuPro, _1, _1._0024lEb());
		m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.JiuRuProBattleFinished, _1, _1));
		Dictionary<string, object> dictionary = _1._0024BEb();
		if (dictionary == null)
		{
			dictionary = new Dictionary<string, object>();
		}
		string text = JsonConvert.SerializeObject(dictionary);
		m_operateLog.OutputFightOperateLog(_1, BattleType.BattleType_JiuRuPro, _1.m_controlTypes.get_Item(0), BattleResult.Win, _1, _1._0024lEb(), null, null, text);
		m_compBattleBase._0024nfd();
	}

	public void _0024fAe(int _1, int _1)
	{
		GMTurnRound = _1;
		GMCharDied = _1;
	}

	public void _0024FAe(int _1)
	{
		_0024Wkb._0024UUe(_1);
	}

	public void _0024gAe(int _1, int _1)
	{
		_0024Wkb._0024vUe(_1, _1);
	}

	protected IStaticActor _0024MXB(EquipSeparatorType _1, int _1)
	{
		return m_compEquipSeparatorBase._0024QMD(_1, _1);
	}

	protected int _0024nXB()
	{
		return m_compBattleBase._0024Gfd(0);
	}

	protected int _0024NXB()
	{
		return m_compBattleBase._0024Gfd(1);
	}

	protected ConfigDataBattleSceneInfo _0024oXB()
	{
		int num = m_compBattleBase._0024Gfd(2);
		return ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(num);
	}

	public IEnumerable<BattleType> _0024nFd()
	{
		yield return BattleType.BattleType_JiuRuPro;
	}

	private bool _0024GAe(BattleType _1, out int _1)
	{
		_1 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024NFd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $GAe
		return this._0024GAe(_1, out _1);
	}

	private IEnumerable<int> _0024hAe(BattleType _1)
	{
		if (_1 != BattleType.BattleType_JiuRuPro)
		{
			yield break;
		}
		JiuRuProEntryInfo jiuRuProEntryInfo = _0024Wkb._0024VUe(_0024nXB());
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = _0024oXB();
		if (jiuRuProEntryInfo == null || jiuRuProEntryInfo.Config == null || configDataBattleSceneInfo == null || (jiuRuProEntryInfo.Config.LimitedCareers.Count == 0 && jiuRuProEntryInfo.Config.LimitedSigns.Count == 0))
		{
			yield break;
		}
		int num = m_compBattleBase._0024eFd(configDataBattleSceneInfo.ID);
		IStaticActorPool staticActorPool = m_compCharacterBase._0024OhD(configDataBattleSceneInfo.AttackStaticActorPoolId, num);
		if (staticActorPool == null)
		{
			yield break;
		}
		foreach (IStaticActor item in staticActorPool._0024Lld())
		{
			if (jiuRuProEntryInfo.Config.LimitedCareers.Contains(item._0024ibC()) || jiuRuProEntryInfo.Config.LimitedSigns.Contains(item._0024gbC()))
			{
				yield return item._0024QeC();
			}
		}
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024oFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $hAe
		return this._0024hAe(_1);
	}

	private BattleBase _0024HAe(BattleType _1, IPropertiesCalculaterPool _1)
	{
		return new Battle4JiuRuPro(_1);
	}

	BattleBase ICustomizedProviderForBattle._0024OFd(BattleType _1, IPropertiesCalculaterPool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $HAe
		return this._0024HAe(_1, _1);
	}

	private void _0024iAe(BattleType _1)
	{
	}

	void ICustomizedProviderForBattle._0024pFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $iAe
		this._0024iAe(_1);
	}

	private void _0024IAe(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	void ICustomizedProviderForBattle._0024PFd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $IAe
		this._0024IAe(_1, out _1);
	}

	private BattleCamp _0024jAe(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024qFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $jAe
		return this._0024jAe(_1);
	}

	private bool _0024JAe(BattleType _1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024QFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $JAe
		return this._0024JAe(_1);
	}

	private bool _0024kAe(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024rFd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $kAe
		return this._0024kAe(_1, _1, out _1);
	}

	public bool _0024uEd(BattleType _1)
	{
		return false;
	}

	public bool _0024UEd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	private void _0024KAe(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024RFd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $KAe
		this._0024KAe(_1, ref _1, ref _1, ref _1, ref _1);
	}

	private void _0024lAe(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		if (_1 == BattleType.BattleType_JiuRuPro)
		{
			_1.ExtParams.set_Item(PlayerEnvExtType.JiuRuPro_Level, _0024NXB());
		}
	}

	void ICustomizedProviderForBattle._0024sFd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $lAe
		this._0024lAe(_1, ref _1, ref _1, _1);
	}

	private void _0024LAe(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
	}

	void ICustomizedProviderForBattle._0024SFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $LAe
		this._0024LAe(_1, _1, ref _1, ref _1);
	}

	private void _0024mAe(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		if (_1 != BattleType.BattleType_JiuRuPro)
		{
			return;
		}
		JiuRuProEntryInfo jiuRuProEntryInfo = _0024Wkb._0024VUe(_0024nXB());
		if (jiuRuProEntryInfo == null || jiuRuProEntryInfo.Config == null)
		{
			return;
		}
		foreach (ConfigDataJiuRuProAffixInfo item in _0024OXB(jiuRuProEntryInfo))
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

	void ICustomizedProviderForBattle._0024tFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $mAe
		this._0024mAe(_1, _1, ref _1, ref _1);
	}

	private IEnumerable<int> _0024MAe(BattleType _1)
	{
		if (_1 != BattleType.BattleType_JiuRuPro)
		{
			yield break;
		}
		JiuRuProEntryInfo jiuRuProEntryInfo = _0024Wkb._0024VUe(_0024nXB());
		if (jiuRuProEntryInfo == null || jiuRuProEntryInfo.Config == null)
		{
			yield break;
		}
		List<ConfigDataJiuRuProAffixInfo> list = _0024OXB(jiuRuProEntryInfo);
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

	IEnumerable<int> ICustomizedProviderForBattle._0024TFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $MAe
		return this._0024MAe(_1);
	}

	private List<ConfigDataJiuRuProAffixInfo> _0024OXB(JiuRuProEntryInfo _1)
	{
		List<ConfigDataJiuRuProAffixInfo> list = new List<ConfigDataJiuRuProAffixInfo>();
		if (_1.Config.GlobalAffixGroup != null)
		{
			list.AddRange(_1.Config.GlobalAffixGroup.AffixInfos);
		}
		ConfigDataJiuRuProLevelInfo levelInfo = _1.Config.GetLevelInfo(_0024NXB());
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
