using System;
using System.Collections.Generic;
using System.Text;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Manager.UIManager;
using Lens.Framework;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Lens.Gameplay.UI.Home;

public class HomeStoreModule_CultivationLevel : HomeStoreModuleBase
{
	public class HomeLevelDisplayData : IClass
	{
		public uint OldLevel;

		public uint OldExp;

		public uint LatestLevel;

		public uint LatestExp;

		public uint DeltaExp;

		public bool ExpStarted;

		public bool ExpFinished;

		public bool LevelUpShown;

		public bool IsLevelUp => OldLevel < LatestLevel;

		public uint objIndex { get; set; }

		public int version { get; set; }

		public HomeLevelDisplayData Init(uint oldLevel, uint oldExp, uint latestLevel, uint latestExp, uint deltaExp)
		{
			OldLevel = oldLevel;
			OldExp = oldExp;
			LatestLevel = latestLevel;
			LatestExp = latestExp;
			DeltaExp = deltaExp;
			return this;
		}

		public void OnReset()
		{
			OldLevel = 0u;
			OldExp = 0u;
			LatestLevel = 0u;
			LatestExp = 0u;
			DeltaExp = 0u;
			ExpStarted = false;
			ExpFinished = false;
			LevelUpShown = false;
		}
	}

	private CultivationLevelData _data;

	private string homeName = string.Empty;

	private readonly Queue<HomeLevelDisplayData> _homeLevelDisplayQueue = new Queue<HomeLevelDisplayData>();

	private HomeLevelDisplayData _currentDisplayData;

	private bool _isHomeLevelExpPageShowing;

	private bool _isHomeLevelUpPageShowing;

	private bool _isWaitingBlockingPageClosed;

	public bool IsLevelChanged { get; set; }

	public IReadOnlyDictionary<EHomeLevelPropertyType, HomeLevelProperty> HomeLevelProperties { get; private set; }

	public event Action HomeLevelExpQueueChanged;

	public HomeStoreModule_CultivationLevel()
	{
		ParseHomeLevelConfig();
	}

	public override void OnSyncHomeStore(SCHomeSync data)
	{
		string b = homeName;
		if (data != null && data.homeName?.Length > 0)
		{
			homeName = Encoding.UTF8.GetString(data.homeName);
		}
		else
		{
			homeName = string.Empty;
		}
		if (!string.Equals(homeName, b, StringComparison.Ordinal))
		{
			EventAdapter<EHomeStoreEvent>.instance.Dispatch(EHomeStoreEvent.HomeNameChanged);
		}
		if (data?.homeLevelNewBase == null)
		{
			return;
		}
		if (_data == null)
		{
			_data = new CultivationLevelData();
			_data.Populate(data.homeLevelNewBase);
			return;
		}
		uint exp = _data.Exp;
		uint level = _data.Level;
		uint level2 = data.homeLevelNewBase.level;
		uint exp2 = data.homeLevelNewBase.exp;
		uint num = CalcDeltaExp(exp, level, exp2, level2);
		_data.Populate(data.homeLevelNewBase);
		if (level != level2)
		{
			IsLevelChanged = true;
			EventAdapter<EHomeStoreEvent>.instance.Dispatch(EHomeStoreEvent.HomeLevelBaseSync, VarList.Get().AddUint(level).AddUint(level2));
			EventAdapter<EHomeStoreEvent>.instance.Dispatch(EHomeStoreEvent.HomeLevelBaseExpSync, VarList.Get().AddUint(exp).AddUint(level)
				.AddUint(num));
		}
		else if (exp != exp2)
		{
			EventAdapter<EHomeStoreEvent>.instance.Dispatch(EHomeStoreEvent.HomeLevelBaseExpSync, VarList.Get().AddUint(exp).AddUint(level)
				.AddUint(num));
		}
		if (level != level2 || exp != exp2)
		{
			EnqueueHomeLevelDisplayData(level, exp, level2, exp2, num);
			TryConsumeHomeLevelDisplayQueue();
		}
	}

	public bool OnCheckOpenHomeLevelUp(bool isForce = false)
	{
		return TryConsumeHomeLevelDisplayQueue(isForce);
	}

	public bool CheckHasExpUp()
	{
		if (_currentDisplayData == null && _homeLevelDisplayQueue.Count == 0)
		{
			return false;
		}
		return true;
	}

	public bool OnCheckOpenHomeLevelExpUp(uint lastLevel, uint lastExp, uint deltaExp, bool isForce = false)
	{
		return TryConsumeHomeLevelDisplayQueue(isForce);
	}

	public bool TryGetNextHomeLevelExpData(out HomeLevelDisplayData data)
	{
		data = null;
		if (_isHomeLevelUpPageShowing)
		{
			return false;
		}
		if (_currentDisplayData != null)
		{
			if (_currentDisplayData.ExpStarted)
			{
				return false;
			}
			_currentDisplayData.ExpStarted = true;
			data = _currentDisplayData;
			return true;
		}
		if (_homeLevelDisplayQueue.Count == 0)
		{
			return false;
		}
		_currentDisplayData = _homeLevelDisplayQueue.Dequeue();
		_currentDisplayData.ExpStarted = true;
		data = _currentDisplayData;
		return true;
	}

	public bool OnHomeLevelExpShowFinished(HomeLevelDisplayData data)
	{
		if (_currentDisplayData != data)
		{
			return false;
		}
		_currentDisplayData.ExpFinished = true;
		if (_currentDisplayData.IsLevelUp && !_currentDisplayData.LevelUpShown)
		{
			return true;
		}
		ReleaseCurrentDisplayData();
		return false;
	}

	public void OnHomeLevelExpPageClosed()
	{
		_isHomeLevelExpPageShowing = false;
		if (_currentDisplayData != null && _currentDisplayData.ExpStarted && !_currentDisplayData.ExpFinished)
		{
			_currentDisplayData.ExpFinished = true;
		}
		if (_currentDisplayData != null && _currentDisplayData.IsLevelUp && _currentDisplayData.ExpFinished && !_currentDisplayData.LevelUpShown)
		{
			OpenHomeLevelUpPage(_currentDisplayData);
			return;
		}
		if (_currentDisplayData != null && _currentDisplayData.ExpFinished && !_currentDisplayData.IsLevelUp)
		{
			ReleaseCurrentDisplayData();
		}
		TryConsumeHomeLevelDisplayQueue();
	}

	public void OnHomeLevelUpPageClosed()
	{
		_isHomeLevelUpPageShowing = false;
		if (_currentDisplayData != null && _currentDisplayData.LevelUpShown)
		{
			ReleaseCurrentDisplayData();
		}
		TryConsumeHomeLevelDisplayQueue(isForce: true);
	}

	public bool OnHomeReapRewardsExpShown(uint oldLevel, uint oldExp, uint deltaExp)
	{
		if (deltaExp == 0)
		{
			return false;
		}
		uint num = 0u;
		HomeLevelDisplayData lastLevelUpEntry = null;
		bool result = false;
		if (_currentDisplayData != null)
		{
			if (_currentDisplayData.OldLevel != oldLevel || _currentDisplayData.OldExp != oldExp)
			{
				return false;
			}
			if (_currentDisplayData.DeltaExp > deltaExp)
			{
				return false;
			}
			HomeLevelDisplayData currentDisplayData = _currentDisplayData;
			_currentDisplayData = null;
			num = currentDisplayData.DeltaExp;
			ConsumeHomeReapRewardsExpData(currentDisplayData, ref lastLevelUpEntry);
			result = true;
		}
		else
		{
			if (_homeLevelDisplayQueue.Count == 0)
			{
				return false;
			}
			HomeLevelDisplayData homeLevelDisplayData = _homeLevelDisplayQueue.Peek();
			if (homeLevelDisplayData.OldLevel != oldLevel || homeLevelDisplayData.OldExp != oldExp)
			{
				return false;
			}
		}
		while (_homeLevelDisplayQueue.Count > 0 && num < deltaExp)
		{
			HomeLevelDisplayData homeLevelDisplayData2 = _homeLevelDisplayQueue.Peek();
			if (homeLevelDisplayData2.DeltaExp > deltaExp - num)
			{
				break;
			}
			_homeLevelDisplayQueue.Dequeue();
			num += homeLevelDisplayData2.DeltaExp;
			ConsumeHomeReapRewardsExpData(homeLevelDisplayData2, ref lastLevelUpEntry);
			result = true;
		}
		_currentDisplayData = lastLevelUpEntry;
		return result;
	}

	private static void ConsumeHomeReapRewardsExpData(HomeLevelDisplayData data, ref HomeLevelDisplayData lastLevelUpEntry)
	{
		data.ExpStarted = true;
		data.ExpFinished = true;
		if (data.IsLevelUp && !data.LevelUpShown)
		{
			if (lastLevelUpEntry != null)
			{
				ClassManager.Free(lastLevelUpEntry);
			}
			lastLevelUpEntry = data;
		}
		else
		{
			ClassManager.Free(data);
		}
	}

	private void EnqueueHomeLevelDisplayData(uint oldLevel, uint oldExp, uint latestLevel, uint latestExp, uint deltaExp)
	{
		if (oldLevel <= latestLevel)
		{
			_homeLevelDisplayQueue.Enqueue(ClassManager.Get<HomeLevelDisplayData>().Init(oldLevel, oldExp, latestLevel, latestExp, deltaExp));
		}
	}

	private bool TryConsumeHomeLevelDisplayQueue(bool isForce = false)
	{
		if (_data == null || _isHomeLevelUpPageShowing)
		{
			return false;
		}
		if (_currentDisplayData != null && _currentDisplayData.IsLevelUp && _currentDisplayData.ExpFinished && !_currentDisplayData.LevelUpShown)
		{
			if (_isHomeLevelExpPageShowing)
			{
				return false;
			}
			return OpenHomeLevelUpPage(_currentDisplayData, isForce);
		}
		if (_isHomeLevelExpPageShowing)
		{
			HomeLevelExpQueueChanged?.Invoke();
			return true;
		}
		if (_currentDisplayData == null && _homeLevelDisplayQueue.Count == 0)
		{
			return false;
		}
		if (!isForce && !CheckInMainUI())
		{
			RegisterBlockingPageClosedEvent();
			return false;
		}
		UnregisterBlockingPageClosedEvent();
		_isHomeLevelExpPageShowing = true;
		AzurWorld.FlymsgManager.Enqueue("homeLevelExpUp_flyMsg", null);
		return true;
	}

	private bool OpenHomeLevelUpPage(HomeLevelDisplayData data, bool isForce = false)
	{
		if (data == null || !data.IsLevelUp || data.LevelUpShown || _isHomeLevelUpPageShowing)
		{
			return false;
		}
		if (!isForce && !CheckInMainUI())
		{
			RegisterBlockingPageClosedEvent();
			return false;
		}
		UnregisterBlockingPageClosedEvent();
		data.LevelUpShown = true;
		_isHomeLevelUpPageShowing = true;
		UIManager.Open("PageHomeLevelUp", CreateHomeLevelOption(data), null, isForce);
		return true;
	}

	private HomeLevelUpOptions CreateHomeLevelOption(HomeLevelDisplayData data)
	{
		return new HomeLevelUpOptions
		{
			OldLevel = data.OldLevel,
			OldExp = data.OldExp,
			LatestLevel = data.LatestLevel,
			LatestExp = data.LatestExp,
			DeltaExp = data.DeltaExp,
			ShowLevelUp = data.IsLevelUp
		};
	}

	private bool CheckInMainUI()
	{
		if (UIManager.GetGroup(EUIGroup.Stack).top?.name != UIPageName.pageMainCity)
		{
			return false;
		}
		return true;
	}

	public override void OnClear()
	{
		_data = null;
		UnregisterBlockingPageClosedEvent();
		ClearHomeLevelDisplayQueue();
		ReleaseCurrentDisplayData();
		_isHomeLevelExpPageShowing = false;
		_isHomeLevelUpPageShowing = false;
		IsLevelChanged = false;
		HomeLevelExpQueueChanged = null;
	}

	private void RegisterBlockingPageClosedEvent()
	{
		if (!_isWaitingBlockingPageClosed)
		{
			_isWaitingBlockingPageClosed = true;
			UIManager.RegisterEvent(EUIStatus.Closed, OnBlockingPageClosed);
		}
	}

	private void UnregisterBlockingPageClosedEvent()
	{
		if (_isWaitingBlockingPageClosed)
		{
			_isWaitingBlockingPageClosed = false;
			UIManager.UnregisterEvent(EUIStatus.Closed, OnBlockingPageClosed);
		}
	}

	private void OnBlockingPageClosed(EUIStatus status, VarList varList)
	{
		if (status == EUIStatus.Closed && (_currentDisplayData != null || _homeLevelDisplayQueue.Count != 0) && CheckInMainUI())
		{
			if (!HasHomeLevelDisplayData())
			{
				UnregisterBlockingPageClosedEvent();
			}
			else
			{
				TryConsumeHomeLevelDisplayQueue();
			}
		}
	}

	private bool HasHomeLevelDisplayData()
	{
		if (_currentDisplayData == null)
		{
			return _homeLevelDisplayQueue.Count > 0;
		}
		return true;
	}

	private void ReleaseCurrentDisplayData()
	{
		if (_currentDisplayData != null)
		{
			ClassManager.Free(_currentDisplayData);
			_currentDisplayData = null;
		}
	}

	private void ClearHomeLevelDisplayQueue()
	{
		while (_homeLevelDisplayQueue.Count > 0)
		{
			ClassManager.Free(_homeLevelDisplayQueue.Dequeue());
		}
	}

	private void ParseHomeLevelConfig()
	{
		ParamReader paramReader = new ParamReader();
		string text = TDGameTable.QueryString(ConstType.HOME_LEVEL_PROPERTY_UP);
		Dictionary<EHomeLevelPropertyType, HomeLevelProperty> dictionary = new Dictionary<EHomeLevelPropertyType, HomeLevelProperty>();
		paramReader.SetStr(text);
		while (paramReader.HasData())
		{
			int weight = paramReader.ReadInt();
			string text2 = paramReader.ReadString();
			string icon = paramReader.ReadString();
			if (!HomeConst.HomeLevelUnlockTypeMapping.TryGetValue(text2, out var value))
			{
				MJLog.LogError("[HomeLevel] 错误的key：[{0}] 无法转换为 EHomeLevelUnlockType", text2, ELogModule.Home);
			}
			else
			{
				dictionary.Add(value, new HomeLevelProperty(weight, text2, icon));
			}
		}
		HomeLevelProperties = dictionary;
	}

	private uint CalcDeltaExp(uint lastExp, uint lastLevel, uint curExp, uint curLevel)
	{
		uint num = 0u;
		if (curLevel > lastLevel)
		{
			num = (uint)TDBaseTable<TDHomeLevelTable, TDHomeLevel, int>.GetData((int)lastLevel).exp - lastExp;
			for (uint num2 = lastLevel + 1; num2 <= curLevel - 1; num2++)
			{
				num += (uint)TDBaseTable<TDHomeLevelTable, TDHomeLevel, int>.GetData((int)num2).exp;
			}
			return num + curExp;
		}
		return curExp - lastExp;
	}

	public void RequestEditHomeName(string txt)
	{
		CSChangeName cSChangeName = ProtoFactory.Get<CSChangeName>();
		cSChangeName.name = Encoding.UTF8.GetBytes(txt);
		NetManager.SendMessage(CSProtoIDType.CSProtoSetHomeName, cSChangeName, OnResponse_EditHomeName);
		void OnResponse_EditHomeName(int errorCode, object msgData)
		{
			if (errorCode == 0)
			{
				homeName = txt;
				EventAdapter<EHomeStoreEvent>.instance.Dispatch(EHomeStoreEvent.HomeNameChanged);
				WorldAdapter.ShowFlyMsg(TDWordsTable.Get("ui_modulePetBoxName_05"));
			}
		}
	}

	public void RequestGetHomeCropReward(uint guid, Action callBack = null)
	{
		HomeUtil.ConfirmIfCurrencyExceed(HomeUtil.CheckCurrencyExceed(StoreManager.GetStore<HomeStore>().GetBuildData(guid)?.auto?.rewards), () =>
		{
			uint oldExp = GetCurHomeLevelExp();
			uint oldLevel = GetCurHomeLevel();
			CSUint32 cSUint = ProtoFactory.Get<CSUint32>();
			cSUint.u32 = guid;
			NetManager.SendMessage(CSProtoIDType.CSProtoGetAutoWorkCropReward, cSUint, (int errCode, object o) =>
			{
				HomeUtil.OnHandleShowReapRewardsPanel(oldLevel, oldExp, o, WorldMapBuildType.WmbtFieldHouse);
				callBack?.Invoke();
			});
		});
	}

	public uint GetCurHomeLevel()
	{
		return _data?.Level ?? 0;
	}

	public uint GetCurHomeLevelExp()
	{
		return _data?.Exp ?? 0;
	}

	public string GetHomeName()
	{
		if (!string.IsNullOrEmpty(homeName))
		{
			return homeName;
		}
		return TDWordsTable.Get("ui_home_default_name");
	}
}
