using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompAppointBase : GamePlayerCompBase, IGamePlayerCompAppointBase, IGamePlayerComp, IGamePlayerAppointBase
{
	private IAppointDataContainerBase _0024fib;

	protected IGamePlayerCompBagBase m_compBagBase;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IGamePlayerCompSecretsDailyCopyBase m_compSecretsDailyCopyBase;

	protected IGamePlayerCompRiftBase m_compRiftBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected IGamePlayerCompConditionBase m_compConditionBase;

	[CompilerGenerated]
	private Action<AppointCompleteInfo> _0024Fib;

	public event Action<AppointCompleteInfo> EventOnAppointCompleted
	{
		[CompilerGenerated]
		add
		{
			Action<AppointCompleteInfo> action = _0024Fib;
			Action<AppointCompleteInfo> action2;
			do
			{
				action2 = action;
				Action<AppointCompleteInfo> value2 = (Action<AppointCompleteInfo>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Fib, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<AppointCompleteInfo> action = _0024Fib;
			Action<AppointCompleteInfo> action2;
			do
			{
				action2 = action;
				Action<AppointCompleteInfo> value2 = (Action<AppointCompleteInfo>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Fib, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	protected GamePlayerCompAppointBase(IGamePlayerCompOwner p1)
		: base(p1)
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
		IGamePlayerCompOwner gamePlayerCompOwner = _0024NrB();
		_0024fib = gamePlayerCompOwner._0024kRd();
		m_compBagBase = gamePlayerCompOwner._0024aQD<IGamePlayerCompBagBase>("Bag");
		m_compCharacterBase = gamePlayerCompOwner._0024aQD<IGamePlayerCompCharacterBase>("Character");
		m_compSecretsDailyCopyBase = gamePlayerCompOwner._0024aQD<IGamePlayerCompSecretsDailyCopyBase>("SecretsDailyCopy");
		m_compRiftBase = gamePlayerCompOwner._0024aQD<IGamePlayerCompRiftBase>("Rift");
		m_compBasicCtxBase = gamePlayerCompOwner._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compEventPipeBase = gamePlayerCompOwner._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compConditionBase = gamePlayerCompOwner._0024aQD<IGamePlayerCompConditionBase>("Condition");
		return true;
	}

	public bool _0024ThD(int p1, int p2, List<int> p3, out int p4)
	{
		ConfigDataAppointInfo configDataAppointInfo = ConfigDataLoader.Instance.GetConfigDataAppointInfo(p1);
		if (configDataAppointInfo == null)
		{
			p4 = -111;
			return false;
		}
		if (_0024fib._0024Xte().State != AppointState.NotRunning)
		{
			p4 = 14206;
			return false;
		}
		if (configDataAppointInfo.RelatedLevelIdList.Count > 0)
		{
			bool flag = false;
			switch (configDataAppointInfo.FunctionType)
			{
			case GameFunctionType.GameFunctionType_ExpInstance:
				flag = configDataAppointInfo.RelatedLevelIdList.Exists((int p5) => m_compSecretsDailyCopyBase._0024AzD(SecretsCopyType.SecretsCopyType_ExpInstance, p5));
				break;
			case GameFunctionType.GameFunctionType_CreateLife:
				flag = configDataAppointInfo.RelatedLevelIdList.Exists((int p5) => m_compSecretsDailyCopyBase._0024AzD(SecretsCopyType.SecretsCopyType_CreateLife, p5));
				break;
			case GameFunctionType.GameFunctionType_SpiritLight:
				flag = configDataAppointInfo.RelatedLevelIdList.Exists((int p5) => m_compSecretsDailyCopyBase._0024AzD(SecretsCopyType.SecretsCopyType_SpiritLight, p5));
				break;
			case GameFunctionType.GameFunctionType_Rift:
				flag = configDataAppointInfo.RelatedLevelIdList.Exists((int p5) => m_compRiftBase._0024TXD(p5));
				break;
			default:
				p4 = -33;
				return false;
			}
			if (!flag)
			{
				p4 = 14207;
				return false;
			}
		}
		if (!m_compConditionBase._0024cQD(configDataAppointInfo.UnlockCond, out p4))
		{
			return false;
		}
		if (p2 > ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_AppointMaxRound))
		{
			p4 = 14201;
			return false;
		}
		if (p2 < 1)
		{
			p4 = -33;
			return false;
		}
		if (!m_compBasicCtxBase._0024BJD(configDataAppointInfo.EnergyCost))
		{
			p4 = 2005;
			return false;
		}
		if (p3.Count != configDataAppointInfo.CharCount)
		{
			p4 = 14209;
			return false;
		}
		if (m_compBagBase._0024TiD())
		{
			p4 = 3001;
			return false;
		}
		if (configDataAppointInfo.AppointType == AppointType.AppointType_Soul && m_compBagBase._0024SiD(BagType.BagType_Soul))
		{
			p4 = 3015;
			return false;
		}
		foreach (int item in p3)
		{
			IStaticActor actor = m_compCharacterBase._0024snD(item);
			if (actor == null)
			{
				p4 = 1026;
				return false;
			}
			if (!configDataAppointInfo.HeroRarity.Exists((int num) => num == (int)actor._0024aGC()))
			{
				p4 = 14202;
				return false;
			}
		}
		if (p3.Distinct().Count() != Enumerable.Count(p3))
		{
			p4 = 14208;
			return false;
		}
		p4 = 0;
		return true;
	}

	public bool _0024uhD(out int p1)
	{
		if (_0024fib._0024Xte().State != AppointState.Running)
		{
			p1 = 14203;
			return false;
		}
		p1 = 0;
		return true;
	}

	public bool _0024UhD(GameFunctionType p1, bool p2, out int p3)
	{
		ConfigDataAppointRelatedFunctionInfo appointFunctionInfoByFunctionType = ConfigDataLoader.Instance.GetAppointFunctionInfoByFunctionType(p1);
		if (appointFunctionInfoByFunctionType == null)
		{
			p3 = 14204;
			return false;
		}
		if (!appointFunctionInfoByFunctionType.CanUseDailyRewardTimes)
		{
			p3 = 14205;
			return false;
		}
		p3 = 0;
		return true;
	}

	public bool _0024vhD(GameFunctionType p1, out int p2)
	{
		if (p1 != GameFunctionType.GameFunctionType_None)
		{
			ConfigDataAppointRelatedFunctionInfo appointFunctionInfoByFunctionType = ConfigDataLoader.Instance.GetAppointFunctionInfoByFunctionType(p1);
			if (appointFunctionInfoByFunctionType == null)
			{
				p2 = 14204;
				return false;
			}
			if (!appointFunctionInfoByFunctionType.CanUseDailyRewardTimes)
			{
				p2 = 14205;
				return false;
			}
		}
		p2 = 0;
		return true;
	}

	public bool _0024VhD(int p1, out int p2)
	{
		if (p1 > 0)
		{
			BagItem bagItem = m_compBagBase._0024liD<BagItem>(ItemType.ItemType_Item, ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_EngeryFishItemId));
			if (bagItem == null || bagItem.m_count < p1)
			{
				p2 = 3002;
				return false;
			}
		}
		else
		{
			if (p1 >= 0)
			{
				p2 = -33;
				return false;
			}
			if (-p1 > _0024fib._0024Yte())
			{
				p2 = 3002;
				return false;
			}
		}
		p2 = 0;
		return true;
	}

	public bool _0024whD(int p1, out int p2)
	{
		p2 = 0;
		if (p1 <= 0)
		{
			p2 = -33;
			return false;
		}
		if (m_compBasicCtxBase._0024bJD() < p1)
		{
			p2 = 2025;
			return false;
		}
		int num = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_AppointEnergyBoxMax) - _0024fib._0024Zte();
		if (p1 > num)
		{
			p2 = 2027;
			return false;
		}
		return true;
	}

	protected void _0024lLB(int p1)
	{
		if (p1 > 0)
		{
			m_compBasicCtxBase._0024ekD(-1 * p1, GameFunctionType.GameFunctionType_Appoint, p3: false, "2");
			_0024fib._0024zte(p1 + _0024fib._0024Zte());
		}
	}

	public bool _0024LLB(out int p1)
	{
		p1 = 0;
		if (_0024fib._0024Xte().State != AppointState.Complete)
		{
			p1 = 14206;
			return false;
		}
		return true;
	}

	public GameFunctionType _0024WhD(GameFunctionType p1)
	{
		foreach (GameFunctionType item in _0024pLB(p1))
		{
			if (_0024XhD(item) > 0)
			{
				return item;
			}
		}
		return GameFunctionType.GameFunctionType_None;
	}

	public int _0024xhD(GameFunctionType p1)
	{
		return p1 switch
		{
			GameFunctionType.GameFunctionType_ExpInstance => m_compSecretsDailyCopyBase._0024bzD(SecretsCopyType.SecretsCopyType_ExpInstance), 
			GameFunctionType.GameFunctionType_CreateLife => m_compSecretsDailyCopyBase._0024bzD(SecretsCopyType.SecretsCopyType_CreateLife), 
			GameFunctionType.GameFunctionType_SpiritLight => m_compSecretsDailyCopyBase._0024bzD(SecretsCopyType.SecretsCopyType_SpiritLight), 
			_ => 0, 
		};
	}

	public int _0024XhD(GameFunctionType p1)
	{
		return p1 switch
		{
			GameFunctionType.GameFunctionType_ExpInstance => m_compSecretsDailyCopyBase._0024BzD(SecretsCopyType.SecretsCopyType_ExpInstance), 
			GameFunctionType.GameFunctionType_CreateLife => m_compSecretsDailyCopyBase._0024BzD(SecretsCopyType.SecretsCopyType_CreateLife), 
			GameFunctionType.GameFunctionType_SpiritLight => m_compSecretsDailyCopyBase._0024BzD(SecretsCopyType.SecretsCopyType_SpiritLight), 
			_ => 0, 
		};
	}

	public int _0024yhD(int p1)
	{
		ConfigDataAppointInfo configDataAppointInfo = ConfigDataLoader.Instance.GetConfigDataAppointInfo(p1);
		if (configDataAppointInfo == null)
		{
			return int.MaxValue;
		}
		int num = configDataAppointInfo.DefaultTime;
		int num2 = int.MaxValue;
		foreach (int relatedLevelId in configDataAppointInfo.RelatedLevelIdList)
		{
			num2 = Math.Min(num2, _0024fib._0024CTe(configDataAppointInfo.FunctionType, relatedLevelId));
		}
		if (num2 != int.MaxValue)
		{
			num = Math.Min(num, num2 * configDataAppointInfo.BattleTurnTime);
		}
		return num;
	}

	public void _0024YhD(GameFunctionType p1, int p2, int p3)
	{
		if (ConfigDataLoader.Instance.IsLevelIdNeedSavePassRoundForAppoint(p1, p2))
		{
			if (p3 <= 0)
			{
				_0024PrB("SaveLevelPassRoundForAppoint Invalid round = {0}", p3);
			}
			else
			{
				_0024fib._0024cTe(p1, p2, p3);
			}
		}
	}

	public void _0024zhD()
	{
		AppointInfo appointInfo = _0024fib._0024Xte();
		if (appointInfo.State == AppointState.Running)
		{
			appointInfo.LeftCompleteTimeSec = 0;
			appointInfo.CompleteTimeSecPerRound = 0;
		}
	}

	protected void _0024mLB(int p1, int p2, List<int> p3, DateTime p4, int p5)
	{
		AppointInfo appointInfo = new AppointInfo
		{
			AppointInfoId = p1,
			State = AppointState.Running,
			StartTime = p4,
			LeftCompleteTimeSec = p5,
			CompleteTimeSecPerRound = p5,
			LeftRound = p2 - 1,
			TotalRound = p2,
			OriginPlayerLevel = m_compBasicCtxBase._0024wjD(),
			OriginPlayerExp = m_compBasicCtxBase._0024xjD()
		};
		appointInfo.CharIds.AddRange(p3);
		_0024fib._0024xte(appointInfo);
	}

	protected void _0024MLB()
	{
		AppointInfo appointInfo = _0024fib._0024Xte();
		int num = ConfigDataLoader.Instance.GetConfigDataAppointInfo(appointInfo.AppointInfoId).PlayerExp * appointInfo.CompleteRound;
		if (num > 0)
		{
			m_compBasicCtxBase._0024dkD(num, GameFunctionType.GameFunctionType_Appoint);
		}
		_0024fib._0024xte(new AppointInfo());
	}

	protected void _0024nLB(GameFunctionType p1, bool p2)
	{
		_0024fib._0024aTe(p1, p2);
	}

	protected void _0024NLB(GameFunctionType p1)
	{
		_0024fib._0024bTe(p1);
	}

	protected void _0024oLB(int p1)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_EngeryFishItemId));
		if (p1 > 0)
		{
			m_compBagBase._0024OiD(configDataItemInfo.ItemType, configDataItemInfo.ID, p1, GameFunctionType.GameFunctionType_Appoint);
		}
		else
		{
			m_compBagBase._0024oiD(configDataItemInfo.ItemType, configDataItemInfo.ID, -p1, GameFunctionType.GameFunctionType_Appoint);
		}
		_0024fib._0024yte(_0024fib._0024Yte() + p1);
	}

	protected void _0024OLB()
	{
		AppointInfo appointInfo = _0024fib._0024Xte();
		int p = ConfigDataLoader.Instance.GetConfigDataAppointInfo(appointInfo.AppointInfoId).PlayerExp * appointInfo.CompleteRound;
		m_compBasicCtxBase._0024dkD(p, GameFunctionType.GameFunctionType_Appoint);
		_0024fib._0024xte(new AppointInfo());
	}

	protected IEnumerable<GameFunctionType> _0024pLB(GameFunctionType p1)
	{
		List<GameFunctionType> list = new List<GameFunctionType>(_0024fib._0024ATe());
		GameFunctionType gameFunctionType = _0024fib._0024BTe();
		if (gameFunctionType != GameFunctionType.GameFunctionType_None && list.Contains(gameFunctionType))
		{
			yield return gameFunctionType;
		}
		if (list.Count > 1)
		{
			list.Sort((GameFunctionType gameFunctionType2, GameFunctionType gameFunctionType3) =>
			{
				int num = _0024XhD(gameFunctionType2);
				int num2 = _0024XhD(gameFunctionType3);
				num = ((gameFunctionType2 == p1) ? int.MaxValue : num);
				num2 = ((gameFunctionType3 == p1) ? int.MaxValue : num2);
				return (num == num2) ? ConfigDataLoader.Instance.GetAppointFunctionInfoByFunctionType(gameFunctionType2).UseDailyRewardTimesPriority.CompareTo(ConfigDataLoader.Instance.GetAppointFunctionInfoByFunctionType(gameFunctionType3).UseDailyRewardTimesPriority) : num2.CompareTo(num);
			});
		}
		foreach (GameFunctionType item in list)
		{
			yield return item;
		}
	}

	protected void _0024PLB(AppointCompleteInfo p1)
	{
		if (_0024Fib != null)
		{
			_0024Fib(p1);
		}
	}

	protected void _0024qLB(AppointCompleteInfo p1)
	{
		AppointInfo appointInfo = _0024fib._0024Xte();
		ConfigDataAppointInfo configDataAppointInfo = ConfigDataLoader.Instance.GetConfigDataAppointInfo(appointInfo.AppointInfoId);
		if (p1.AutoUseBoxEnergyCount > 0)
		{
			_0024fib._0024zte(_0024fib._0024Zte() - p1.AutoUseBoxEnergyCount);
			m_compBasicCtxBase._0024DkD(p1.AutoUseBoxEnergyCount, GameFunctionType.GameFunctionType_Appoint, p3: true, "2");
		}
		if (p1.AutoUseEnergyFishCount > 0)
		{
			_0024fib._0024yte(_0024fib._0024Yte() - p1.AutoUseEnergyFishCount);
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_EngeryFishItemId));
			int p2 = p1.AutoUseEnergyFishCount * configDataItemInfo.FunParams.get_Item(0);
			m_compBasicCtxBase._0024DkD(p2, GameFunctionType.GameFunctionType_Appoint, p3: true, "3");
		}
		m_compBasicCtxBase._0024DkD(-configDataAppointInfo.EnergyCost, GameFunctionType.GameFunctionType_Appoint, p3: true, "1");
		_0024ZhD(p1);
		AppointRewardInfo item = new AppointRewardInfo
		{
			Rewards = p1.Rewards,
			IsDailyReward = (p1.UseDailyRewardFunctionType != GameFunctionType.GameFunctionType_None)
		};
		appointInfo.RewardList.Add(item);
		appointInfo.LeftCompleteTimeSec = appointInfo.CompleteTimeSecPerRound;
		appointInfo.StartTime = p1.NextStartTime;
		appointInfo.CompleteRound++;
		if (appointInfo.LeftRound > 0)
		{
			appointInfo.LeftRound--;
		}
		if (p1.NextStartTime != DateTime.MinValue)
		{
			_0024fib._0024xte(appointInfo);
		}
		else
		{
			appointInfo.State = AppointState.Complete;
			_0024fib._0024xte(appointInfo);
		}
		m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.AppointCompleted, p1.AppointInfoId));
	}

	protected virtual void _0024ZhD(AppointCompleteInfo p1)
	{
	}

	protected void _0024QLB(GameFunctionType p1)
	{
		switch (p1)
		{
		case GameFunctionType.GameFunctionType_ExpInstance:
			m_compSecretsDailyCopyBase._0024FzD(SecretsCopyType.SecretsCopyType_ExpInstance);
			break;
		case GameFunctionType.GameFunctionType_SpiritLight:
			m_compSecretsDailyCopyBase._0024FzD(SecretsCopyType.SecretsCopyType_SpiritLight);
			break;
		case GameFunctionType.GameFunctionType_CreateLife:
			m_compSecretsDailyCopyBase._0024FzD(SecretsCopyType.SecretsCopyType_CreateLife);
			break;
		default:
			_0024qrB("ReduceDailyRewardTimes invalid function type {0}", p1);
			break;
		}
	}
}
