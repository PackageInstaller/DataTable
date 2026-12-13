using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompAppointBase : GamePlayerCompBase, IGamePlayerCompAppointBase, IGamePlayerComp, IGamePlayerAppointBase
{
	private IAppointDataContainerBase _0024HHb;

	protected IGamePlayerCompBagBase m_compBagBase;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IGamePlayerCompSecretsDailyCopyBase m_compSecretsDailyCopyBase;

	protected IGamePlayerCompRiftBase m_compRiftBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected IGamePlayerCompConditionBase m_compConditionBase;

	[CompilerGenerated]
	private Action<AppointCompleteInfo> _0024iHb;

	public event Action<AppointCompleteInfo> EventOnAppointCompleted
	{
		[CompilerGenerated]
		add
		{
			Action<AppointCompleteInfo> action = _0024iHb;
			Action<AppointCompleteInfo> action2;
			do
			{
				action2 = action;
				Action<AppointCompleteInfo> value2 = (Action<AppointCompleteInfo>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024iHb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<AppointCompleteInfo> action = _0024iHb;
			Action<AppointCompleteInfo> action2;
			do
			{
				action2 = action;
				Action<AppointCompleteInfo> value2 = (Action<AppointCompleteInfo>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024iHb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	protected GamePlayerCompAppointBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override string GetName()
	{
		return "Appoint";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		IGamePlayerCompOwner gamePlayerCompOwner = _0024fQB();
		_0024HHb = gamePlayerCompOwner._0024iQd();
		m_compBagBase = gamePlayerCompOwner._0024ypD<IGamePlayerCompBagBase>("Bag");
		m_compCharacterBase = gamePlayerCompOwner._0024ypD<IGamePlayerCompCharacterBase>("Character");
		m_compSecretsDailyCopyBase = gamePlayerCompOwner._0024ypD<IGamePlayerCompSecretsDailyCopyBase>("SecretsDailyCopy");
		m_compRiftBase = gamePlayerCompOwner._0024ypD<IGamePlayerCompRiftBase>("Rift");
		m_compBasicCtxBase = gamePlayerCompOwner._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compEventPipeBase = gamePlayerCompOwner._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compConditionBase = gamePlayerCompOwner._0024ypD<IGamePlayerCompConditionBase>("Condition");
		return true;
	}

	public bool _0024RgD(int _1, int _1, List<int> _1, out int _1)
	{
		ConfigDataAppointInfo configDataAppointInfo = ConfigDataLoader.Instance.GetConfigDataAppointInfo(_1);
		if (configDataAppointInfo == null)
		{
			_1 = -111;
			return false;
		}
		if (_0024HHb._0024Ise().State != AppointState.NotRunning)
		{
			_1 = 14206;
			return false;
		}
		if (configDataAppointInfo.RelatedLevelIdList.Count > 0)
		{
			bool flag = false;
			switch (configDataAppointInfo.FunctionType)
			{
			case GameFunctionType.GameFunctionType_ExpInstance:
				flag = configDataAppointInfo.RelatedLevelIdList.Exists((int num) => m_compSecretsDailyCopyBase._0024YXD(SecretsCopyType.SecretsCopyType_ExpInstance, num));
				break;
			case GameFunctionType.GameFunctionType_CreateLife:
				flag = configDataAppointInfo.RelatedLevelIdList.Exists((int num) => m_compSecretsDailyCopyBase._0024YXD(SecretsCopyType.SecretsCopyType_CreateLife, num));
				break;
			case GameFunctionType.GameFunctionType_SpiritLight:
				flag = configDataAppointInfo.RelatedLevelIdList.Exists((int num) => m_compSecretsDailyCopyBase._0024YXD(SecretsCopyType.SecretsCopyType_SpiritLight, num));
				break;
			case GameFunctionType.GameFunctionType_Rift:
				flag = configDataAppointInfo.RelatedLevelIdList.Exists((int num) => m_compRiftBase._0024RWD(num));
				break;
			default:
				_1 = -33;
				return false;
			}
			if (!flag)
			{
				_1 = 14207;
				return false;
			}
		}
		if (!m_compConditionBase._0024aPD(configDataAppointInfo.UnlockCond, out _1))
		{
			return false;
		}
		if (_1 > ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_AppointMaxRound))
		{
			_1 = 14201;
			return false;
		}
		if (_1 < 1)
		{
			_1 = -33;
			return false;
		}
		if (!m_compBasicCtxBase._0024ZiD(configDataAppointInfo.EnergyCost))
		{
			_1 = 2005;
			return false;
		}
		if (_1.Count != configDataAppointInfo.CharCount)
		{
			_1 = 14209;
			return false;
		}
		if (m_compBagBase._0024RhD())
		{
			_1 = 3001;
			return false;
		}
		if (configDataAppointInfo.AppointType == AppointType.AppointType_Soul && m_compBagBase._0024QhD(BagType.BagType_Soul))
		{
			_1 = 3015;
			return false;
		}
		foreach (int item in _1)
		{
			IStaticActor actor = m_compCharacterBase._0024qmD(item);
			if (actor == null)
			{
				_1 = 1026;
				return false;
			}
			if (!configDataAppointInfo.HeroRarity.Exists((int num) => num == (int)actor._0024EFC()))
			{
				_1 = 14202;
				return false;
			}
		}
		if (_1.Distinct().Count() != Enumerable.Count(_1))
		{
			_1 = 14208;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024sgD(out int _1)
	{
		if (_0024HHb._0024Ise().State != AppointState.Running)
		{
			_1 = 14203;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024SgD(GameFunctionType _1, bool _1, out int _1)
	{
		ConfigDataAppointRelatedFunctionInfo appointFunctionInfoByFunctionType = ConfigDataLoader.Instance.GetAppointFunctionInfoByFunctionType(_1);
		if (appointFunctionInfoByFunctionType == null)
		{
			_1 = 14204;
			return false;
		}
		if (!appointFunctionInfoByFunctionType.CanUseDailyRewardTimes)
		{
			_1 = 14205;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024tgD(GameFunctionType _1, out int _1)
	{
		if (_1 != GameFunctionType.GameFunctionType_None)
		{
			ConfigDataAppointRelatedFunctionInfo appointFunctionInfoByFunctionType = ConfigDataLoader.Instance.GetAppointFunctionInfoByFunctionType(_1);
			if (appointFunctionInfoByFunctionType == null)
			{
				_1 = 14204;
				return false;
			}
			if (!appointFunctionInfoByFunctionType.CanUseDailyRewardTimes)
			{
				_1 = 14205;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	public bool _0024TgD(int _1, out int _1)
	{
		if (_1 > 0)
		{
			BagItem bagItem = m_compBagBase._0024jhD<BagItem>(ItemType.ItemType_Item, ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_EngeryFishItemId));
			if (bagItem == null || bagItem.m_count < _1)
			{
				_1 = 3002;
				return false;
			}
		}
		else
		{
			if (_1 >= 0)
			{
				_1 = -33;
				return false;
			}
			if (-_1 > _0024HHb._0024Jse())
			{
				_1 = 3002;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	public bool _0024ugD(int _1, out int _1)
	{
		_1 = 0;
		if (_1 <= 0)
		{
			_1 = -33;
			return false;
		}
		if (m_compBasicCtxBase._0024ziD() < _1)
		{
			_1 = 2025;
			return false;
		}
		int num = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_AppointEnergyBoxMax) - _0024HHb._0024Kse();
		if (_1 > num)
		{
			_1 = 2027;
			return false;
		}
		return true;
	}

	protected void _0024ClB(int _1)
	{
		if (_1 > 0)
		{
			m_compBasicCtxBase._0024cjD(-1 * _1, GameFunctionType.GameFunctionType_Appoint, _1: false, "2");
			_0024HHb._0024kse(_1 + _0024HHb._0024Kse());
		}
	}

	public bool _0024dlB(out int _1)
	{
		_1 = 0;
		if (_0024HHb._0024Ise().State != AppointState.Complete)
		{
			_1 = 14206;
			return false;
		}
		return true;
	}

	public GameFunctionType _0024UgD(GameFunctionType _1)
	{
		foreach (GameFunctionType item in _0024GlB(_1))
		{
			if (_0024VgD(item) > 0)
			{
				return item;
			}
		}
		return GameFunctionType.GameFunctionType_None;
	}

	public int _0024vgD(GameFunctionType _1)
	{
		return _1 switch
		{
			GameFunctionType.GameFunctionType_ExpInstance => m_compSecretsDailyCopyBase._0024zXD(SecretsCopyType.SecretsCopyType_ExpInstance), 
			GameFunctionType.GameFunctionType_CreateLife => m_compSecretsDailyCopyBase._0024zXD(SecretsCopyType.SecretsCopyType_CreateLife), 
			GameFunctionType.GameFunctionType_SpiritLight => m_compSecretsDailyCopyBase._0024zXD(SecretsCopyType.SecretsCopyType_SpiritLight), 
			_ => 0, 
		};
	}

	public int _0024VgD(GameFunctionType _1)
	{
		return _1 switch
		{
			GameFunctionType.GameFunctionType_ExpInstance => m_compSecretsDailyCopyBase._0024ZXD(SecretsCopyType.SecretsCopyType_ExpInstance), 
			GameFunctionType.GameFunctionType_CreateLife => m_compSecretsDailyCopyBase._0024ZXD(SecretsCopyType.SecretsCopyType_CreateLife), 
			GameFunctionType.GameFunctionType_SpiritLight => m_compSecretsDailyCopyBase._0024ZXD(SecretsCopyType.SecretsCopyType_SpiritLight), 
			_ => 0, 
		};
	}

	public int _0024wgD(int _1)
	{
		ConfigDataAppointInfo configDataAppointInfo = ConfigDataLoader.Instance.GetConfigDataAppointInfo(_1);
		if (configDataAppointInfo == null)
		{
			return int.MaxValue;
		}
		int num = configDataAppointInfo.DefaultTime;
		int num2 = int.MaxValue;
		foreach (int relatedLevelId in configDataAppointInfo.RelatedLevelIdList)
		{
			num2 = Math.Min(num2, _0024HHb._0024Nse(configDataAppointInfo.FunctionType, relatedLevelId));
		}
		if (num2 != int.MaxValue)
		{
			num = Math.Min(num, num2 * configDataAppointInfo.BattleTurnTime);
		}
		return num;
	}

	public void _0024WgD(GameFunctionType _1, int _1, int _1)
	{
		if (ConfigDataLoader.Instance.IsLevelIdNeedSavePassRoundForAppoint(_1, _1))
		{
			if (_1 <= 0)
			{
				_0024hQB("SaveLevelPassRoundForAppoint Invalid round = {0}", _1);
			}
			else
			{
				_0024HHb._0024nse(_1, _1, _1);
			}
		}
	}

	public void _0024xgD()
	{
		AppointInfo appointInfo = _0024HHb._0024Ise();
		if (appointInfo.State == AppointState.Running)
		{
			appointInfo.LeftCompleteTimeSec = 0;
			appointInfo.CompleteTimeSecPerRound = 0;
		}
	}

	protected void _0024DlB(int _1, int _1, List<int> _1, DateTime _1, int _1)
	{
		AppointInfo appointInfo = new AppointInfo
		{
			AppointInfoId = _1,
			State = AppointState.Running,
			StartTime = _1,
			LeftCompleteTimeSec = _1,
			CompleteTimeSecPerRound = _1,
			LeftRound = _1 - 1,
			TotalRound = _1,
			OriginPlayerLevel = m_compBasicCtxBase._0024uiD(),
			OriginPlayerExp = m_compBasicCtxBase._0024viD()
		};
		appointInfo.CharIds.AddRange(_1);
		_0024HHb._0024ise(appointInfo);
	}

	protected void _0024elB()
	{
		AppointInfo appointInfo = _0024HHb._0024Ise();
		int num = ConfigDataLoader.Instance.GetConfigDataAppointInfo(appointInfo.AppointInfoId).PlayerExp * appointInfo.CompleteRound;
		if (num > 0)
		{
			m_compBasicCtxBase._0024bjD(num, GameFunctionType.GameFunctionType_Appoint);
		}
		_0024HHb._0024ise(new AppointInfo());
	}

	protected void _0024ElB(GameFunctionType _1, bool _1)
	{
		_0024HHb._0024lse(_1, _1);
	}

	protected void _0024flB(GameFunctionType _1)
	{
		_0024HHb._0024mse(_1);
	}

	protected void _0024FlB(int _1)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_EngeryFishItemId));
		if (_1 > 0)
		{
			m_compBagBase._0024MhD(configDataItemInfo.ItemType, configDataItemInfo.ID, _1, GameFunctionType.GameFunctionType_Appoint);
		}
		else
		{
			m_compBagBase._0024mhD(configDataItemInfo.ItemType, configDataItemInfo.ID, -_1, GameFunctionType.GameFunctionType_Appoint);
		}
		_0024HHb._0024jse(_0024HHb._0024Jse() + _1);
	}

	protected void _0024glB()
	{
		AppointInfo appointInfo = _0024HHb._0024Ise();
		int num = ConfigDataLoader.Instance.GetConfigDataAppointInfo(appointInfo.AppointInfoId).PlayerExp * appointInfo.CompleteRound;
		m_compBasicCtxBase._0024bjD(num, GameFunctionType.GameFunctionType_Appoint);
		_0024HHb._0024ise(new AppointInfo());
	}

	protected IEnumerable<GameFunctionType> _0024GlB(GameFunctionType _1)
	{
		List<GameFunctionType> list = new List<GameFunctionType>(_0024HHb._0024Lse());
		GameFunctionType gameFunctionType = _0024HHb._0024Mse();
		if (gameFunctionType != GameFunctionType.GameFunctionType_None && list.Contains(gameFunctionType))
		{
			yield return gameFunctionType;
		}
		if (list.Count > 1)
		{
			list.Sort((GameFunctionType gameFunctionType2, GameFunctionType gameFunctionType3) =>
			{
				int num = _0024VgD(gameFunctionType2);
				int num2 = _0024VgD(gameFunctionType3);
				num = ((gameFunctionType2 == _1) ? int.MaxValue : num);
				num2 = ((gameFunctionType3 == _1) ? int.MaxValue : num2);
				return (num == num2) ? ConfigDataLoader.Instance.GetAppointFunctionInfoByFunctionType(gameFunctionType2).UseDailyRewardTimesPriority.CompareTo(ConfigDataLoader.Instance.GetAppointFunctionInfoByFunctionType(gameFunctionType3).UseDailyRewardTimesPriority) : num2.CompareTo(num);
			});
		}
		foreach (GameFunctionType item in list)
		{
			yield return item;
		}
	}

	protected void _0024hlB(AppointCompleteInfo _1)
	{
		if (_0024iHb != null)
		{
			_0024iHb(_1);
		}
	}

	protected void _0024HlB(AppointCompleteInfo _1)
	{
		AppointInfo appointInfo = _0024HHb._0024Ise();
		ConfigDataAppointInfo configDataAppointInfo = ConfigDataLoader.Instance.GetConfigDataAppointInfo(appointInfo.AppointInfoId);
		if (_1.AutoUseBoxEnergyCount > 0)
		{
			_0024HHb._0024kse(_0024HHb._0024Kse() - _1.AutoUseBoxEnergyCount);
			m_compBasicCtxBase._0024BjD(_1.AutoUseBoxEnergyCount, GameFunctionType.GameFunctionType_Appoint, _1: true, "2");
		}
		if (_1.AutoUseEnergyFishCount > 0)
		{
			_0024HHb._0024jse(_0024HHb._0024Jse() - _1.AutoUseEnergyFishCount);
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_EngeryFishItemId));
			int num = _1.AutoUseEnergyFishCount * configDataItemInfo.FunParams.get_Item(0);
			m_compBasicCtxBase._0024BjD(num, GameFunctionType.GameFunctionType_Appoint, _1: true, "3");
		}
		m_compBasicCtxBase._0024BjD(-configDataAppointInfo.EnergyCost, GameFunctionType.GameFunctionType_Appoint, _1: true, "1");
		_0024XgD(_1);
		AppointRewardInfo item = new AppointRewardInfo
		{
			Rewards = _1.Rewards,
			IsDailyReward = (_1.UseDailyRewardFunctionType != GameFunctionType.GameFunctionType_None)
		};
		appointInfo.RewardList.Add(item);
		appointInfo.LeftCompleteTimeSec = appointInfo.CompleteTimeSecPerRound;
		appointInfo.StartTime = _1.NextStartTime;
		appointInfo.CompleteRound++;
		if (appointInfo.LeftRound > 0)
		{
			appointInfo.LeftRound--;
		}
		if (_1.NextStartTime != DateTime.MinValue)
		{
			_0024HHb._0024ise(appointInfo);
		}
		else
		{
			appointInfo.State = AppointState.Complete;
			_0024HHb._0024ise(appointInfo);
		}
		m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.AppointCompleted, _1.AppointInfoId));
	}

	protected virtual void _0024XgD(AppointCompleteInfo _1)
	{
	}

	protected void _0024ilB(GameFunctionType _1)
	{
		switch (_1)
		{
		case GameFunctionType.GameFunctionType_ExpInstance:
			m_compSecretsDailyCopyBase._0024DyD(SecretsCopyType.SecretsCopyType_ExpInstance);
			break;
		case GameFunctionType.GameFunctionType_SpiritLight:
			m_compSecretsDailyCopyBase._0024DyD(SecretsCopyType.SecretsCopyType_SpiritLight);
			break;
		case GameFunctionType.GameFunctionType_CreateLife:
			m_compSecretsDailyCopyBase._0024DyD(SecretsCopyType.SecretsCopyType_CreateLife);
			break;
		default:
			_0024HQB("ReduceDailyRewardTimes invalid function type {0}", _1);
			break;
		}
	}
}
