using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class SoulMergeUITask(string p1) : UITask(typeof(SoulMergeUITask).Name)
{
	public enum SoulMergeUIType
	{
		Merge,
		Su
	}

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SoulMergeUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HeroPrefab_ABS/ConSoulUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SoulMergeUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SoulMergeUICtrl"),
			m_ctrlName = "SoulMergeUICtrl"
		}
	};

	public SoulMergeUICtrl m_mainCtrl;

	private SoulMergeUIType m_mergeUIType;

	private int m_priority;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SoulMergeUITask StartTask(UIIntent p1, SoulMergeUIType p2 = SoulMergeUIType.Merge, Action<bool> p3 = null, int p4 = -1)
	{
		AudioPlayUtility.PlaySoundIndependently("UI_Character_BingRen_ZhuhunWin_Open");
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(SoulMergeUITask).Name);
		uIIntentReturnable.SetParam("type", p2);
		uIIntentReturnable.SetParam("p", p4);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, null, p3) is SoulMergeUITask result))
		{
			Debug.LogError("start SoulInsertUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitIntent(p1);
		RegisterEvent();
		HandleUIAudio();
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		UnRegisterEvent();
		base.OnStop();
	}

	protected override void OnPause()
	{
		UnRegisterEvent();
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitIntent(p1);
		RegisterEvent();
		HandleUIAudio();
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		InitIntent(p1);
		HandleUIAudio();
		return base.OnNewIntent(p1, p2);
	}

	private void RegisterEvent()
	{
		PlayerContext.EventOnPlayerInfoInitEnd -= PlayerContext_OnPlayerInfoInitEnd;
		PlayerContext.EventOnPlayerInfoInitEnd += PlayerContext_OnPlayerInfoInitEnd;
		Singleton<EventManager>.Instance._0024wob(EventID.Bag_ItemChange, OnItemChangeCb);
	}

	private void UnRegisterEvent()
	{
		m_mainCtrl.SaveSuhunLocalData(m_mergeUIType == SoulMergeUIType.Su, p2: true);
		PlayerContext.EventOnPlayerInfoInitEnd -= PlayerContext_OnPlayerInfoInitEnd;
		Singleton<EventManager>.Instance._0024Yob(EventID.Bag_ItemChange, OnItemChangeCb);
	}

	private void PlayerContext_OnPlayerInfoInitEnd()
	{
		if (State == TaskState.Running)
		{
			UpdateView();
		}
	}

	private void OnItemChangeCb()
	{
		if (State == TaskState.Running && m_mainCtrl != null)
		{
			m_mainCtrl.RefreshFilterContent();
		}
	}

	private void InitIntent(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_mergeUIType = uIIntentCustom.GetStructParam<SoulMergeUIType>("type");
			m_priority = uIIntentCustom.GetStructParam<int>("p");
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		List<string> list = new List<string>();
		foreach (BagItem item in m_playerContext.GamePlayer._0024Tud<BagItem>(ItemType.ItemType_Soul))
		{
			CollectSprite(list, UIUtility.GetItemIcon(item.m_itemId, item.m_type));
		}
		return list;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		if (m_priority > 0)
		{
			UIUtility.SetLayerProperty(MainLayer, m_priority);
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	protected override void ClearAllContextAndRes()
	{
		if (m_mainCtrl != null)
		{
			SoulMergeUICtrl mainCtrl = m_mainCtrl;
			mainCtrl.EventOnBackCb = (Action)Delegate.Remove(mainCtrl.EventOnBackCb, new Action(OnBack));
			SoulMergeUICtrl mainCtrl2 = m_mainCtrl;
			mainCtrl2.EventOnMerge = (Action<long, long, int>)Delegate.Remove(mainCtrl2.EventOnMerge, new Action<long, long, int>(OnMerge));
			SoulMergeUICtrl mainCtrl3 = m_mainCtrl;
			mainCtrl3.EventOnWatchSoulGetApproach = (Action<ConfigDataSoulSuitInfo, List<SoulItemInfo>>)Delegate.Remove(mainCtrl3.EventOnWatchSoulGetApproach, new Action<ConfigDataSoulSuitInfo, List<SoulItemInfo>>(OnWatchSoulGetApproach));
			Singleton<FunctionOpenManager>.Instance.DelTaskFromOpenManager(m_mainCtrl.gameObject);
		}
		base.ClearAllContextAndRes();
	}

	private void AutomationInitUIControllers()
	{
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as SoulMergeUICtrl;
			if (m_mainCtrl != null)
			{
				SoulMergeUICtrl mainCtrl = m_mainCtrl;
				mainCtrl.EventOnBackCb = (Action)Delegate.Combine(mainCtrl.EventOnBackCb, new Action(OnBack));
				SoulMergeUICtrl mainCtrl2 = m_mainCtrl;
				mainCtrl2.EventOnMerge = (Action<long, long, int>)Delegate.Combine(mainCtrl2.EventOnMerge, new Action<long, long, int>(OnMerge));
				SoulMergeUICtrl mainCtrl3 = m_mainCtrl;
				mainCtrl3.EventOnSuHunBtnClick = (Action<List<long>, List<int>, List<int>, string, bool>)Delegate.Combine(mainCtrl3.EventOnSuHunBtnClick, new Action<List<long>, List<int>, List<int>, string, bool>(OnSuHunClick));
				SoulMergeUICtrl mainCtrl4 = m_mainCtrl;
				mainCtrl4.EventOnToggleBtnClick = (Action<SoulMergeUIType>)Delegate.Combine(mainCtrl4.EventOnToggleBtnClick, new Action<SoulMergeUIType>(OnToggleBtnClick));
				SoulMergeUICtrl mainCtrl5 = m_mainCtrl;
				mainCtrl5.EventOnItemGetApproach = (Action<int, int>)Delegate.Combine(mainCtrl5.EventOnItemGetApproach, new Action<int, int>(OnItemGetApproach));
				SoulMergeUICtrl mainCtrl6 = m_mainCtrl;
				mainCtrl6.EventOnBuySoulItem = (Action<int>)Delegate.Combine(mainCtrl6.EventOnBuySoulItem, new Action<int>(OnBuySoulItem));
				SoulMergeUICtrl mainCtrl7 = m_mainCtrl;
				mainCtrl7.EventOnWatchSoulGetApproach = (Action<ConfigDataSoulSuitInfo, List<SoulItemInfo>>)Delegate.Combine(mainCtrl7.EventOnWatchSoulGetApproach, new Action<ConfigDataSoulSuitInfo, List<SoulItemInfo>>(OnWatchSoulGetApproach));
				m_mainCtrl.SetButtonClickListener("m_ExplainButton", OnExplain);
				m_mainCtrl.BelongTask = this;
				Singleton<FunctionOpenManager>.Instance.AddTaskToOpenManager(m_mainCtrl.gameObject);
			}
		}
	}

	protected override void UpdateView()
	{
		if (!(m_currIntent is UIIntentCustom))
		{
			return;
		}
		StoreUITask.StopMiscUITask(typeof(SoulStoneDesTask).Name);
		bool flag = m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine;
		if (flag)
		{
			PlayUIProcess(m_mainCtrl.CreateShowPanelState(), p2: true, (UIProcess p1, bool p2) =>
			{
				Singleton<FunctionOpenManager>.Instance.RefreshUI(m_mainCtrl.gameObject.name);
			});
			m_mainCtrl.m_resInstanceID = 0L;
		}
		if (m_mergeUIType == SoulMergeUIType.Merge)
		{
			m_mainCtrl.UpdateView(0L, p2: true);
			RefreshResUI();
		}
		else
		{
			m_mainCtrl.UpdateSuHun(flag, flag);
		}
	}

	private void OnBack()
	{
		m_mainCtrl.CleanCache();
		Pause();
		ReturnPrevUITask();
	}

	private void OnExplain(UIControllerBase p1)
	{
		if (m_mergeUIType == SoulMergeUIType.Merge)
		{
			FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_SoulRemakeFunc);
		}
		else
		{
			FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_Suhun);
		}
	}

	private void OnToggleBtnClick(SoulMergeUIType p1)
	{
		m_mergeUIType = p1;
		(m_currIntent as UIIntentCustom).SetParam("type", m_mergeUIType);
		if (m_mergeUIType == SoulMergeUIType.Merge)
		{
			StartUpdateView();
		}
		else
		{
			m_mainCtrl.UpdateSuHun(p1: true, p2: true);
		}
	}

	private void OnItemGetApproach(int p1, int p2)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1);
		if (configDataItemInfo != null)
		{
			int num = GameStaticVar.gamePlayer._0024liD<BagItem>(configDataItemInfo.ItemType, configDataItemInfo.ID)?.m_count ?? 0;
			int p3 = ((num < p2) ? (p2 - num) : (-1));
			ItemGetApproachUITask.StartUITask(configDataItemInfo.ItemType, configDataItemInfo.ID, CurrentIntent, p3);
		}
	}

	private void OnBuySoulItem(int p1)
	{
		StoreItemBuyUITask_Helper.BuySoulStoneItem(p1, m_currIntent, (bool flag) =>
		{
			if (flag)
			{
				m_mainCtrl.UpdateSuHun(p1: false, p2: true);
			}
		});
	}

	private void OnWatchSoulGetApproach(ConfigDataSoulSuitInfo p1, List<SoulItemInfo> p2)
	{
		TongHunGetApproachUITask.StartUITask(p1, CurrentIntent, p2);
	}

	private void OnSuHunClick(List<long> p1, List<int> p2, List<int> p3, string p4, bool p5 = false)
	{
		if (!GameStaticVar.gamePlayer._0024EjD(p1, p2, p5, out var p6, out var p7, out var _))
		{
			CommonUtility.ShowErrorCodeStringInfo(p6);
			if (p6 == 5235)
			{
				OnItemGetApproach(p7.get_Item(0).ItemId, p7.get_Item(0).Count);
			}
			return;
		}
		Action p9 = () =>
		{
			new SoulSuhunReqNetTask(p1, p2, p5).Send((SoulSuhunReqNetTask soulSuhunReqNetTask) =>
			{
				if (soulSuhunReqNetTask.Result == 0 && soulSuhunReqNetTask.NewSoulItem != null)
				{
					m_mainCtrl.UpdateSuHunResult(soulSuhunReqNetTask.NewSoulItem);
					PlayUIProcess(m_mainCtrl.SuHunSuccessCtrl.GetSuccessUIProcess(soulSuhunReqNetTask.NewSoulItem, soulSuhunReqNetTask.LockedProperties), p2: true, (UIProcess uIProcess, bool flag2) =>
					{
						List<BagItem> list = new List<BagItem>();
						list.Add(soulSuhunReqNetTask.NewSoulItem);
						list.AddRange(soulSuhunReqNetTask.OtherProduct);
						ShowRewardUITask.StartUITask(list);
					});
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(soulSuhunReqNetTask.Result);
				}
			});
		};
		bool flag = false;
		foreach (long item in p1)
		{
			SoulItemInfo soulItemInfo = GameStaticVar.gamePlayer._0024LiD<SoulItemInfo>(item);
			if (soulItemInfo != null && soulItemInfo.IsLocked)
			{
				flag = true;
				break;
			}
		}
		int num = p3?.Count ?? 0;
		StringBuilder stringBuilder = ((num > 0) ? new StringBuilder() : null);
		for (int num2 = 0; num2 < num; num2++)
		{
			ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo(p3.get_Item(num2));
			if (num2 > 0)
			{
				stringBuilder.Append("、");
			}
			stringBuilder.Append(configDataPropertiesInfo.Name);
		}
		StringBuilder stringBuilder2 = new StringBuilder();
		for (int num3 = 0; num3 < p2.Count; num3++)
		{
			ConfigDataPropertiesInfo configDataPropertiesInfo2 = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo(p2.get_Item(num3));
			if (num3 > 0)
			{
				stringBuilder2.Append("、");
			}
			stringBuilder2.Append(configDataPropertiesInfo2.Name);
		}
		string empty = string.Empty;
		empty = ((num > 0) ? string.Format((flag ? StringTableId.StringTableId_DuanHunConfirm3 : StringTableId.StringTableId_DuanHunConfirm4).GetString(), stringBuilder2, stringBuilder, p4) : string.Format((flag ? StringTableId.StringTableId_DuanHunConfirm2 : StringTableId.StringTableId_DuanHunConfirm1).GetString(), stringBuilder2, p4));
		MessageBox.Show(empty, p9, null, MessageBoxType.Normal, p5: true);
	}

	private void OnMerge(long p1, long p2, int p3)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_SoulRemakeFunc))
		{
			return;
		}
		KeyValuePair<int, ConfigDataSoulRemakeMaterialInfo> keyValuePair = ConfigDataHelper.ConfigDataLoader.GetAllConfigDataSoulRemakeMaterialInfo().FirstOrDefault();
		if (keyValuePair.Value != null || keyValuePair.Value.MaterialList.Count > 0)
		{
			int num = m_playerContext.GamePlayer._0024Sud(keyValuePair.Value.MaterialList.get_Item(0).ItemId, keyValuePair.Value.MaterialList.get_Item(0).ItemType);
			int count = keyValuePair.Value.MaterialList.get_Item(0).Count;
			if (count > num)
			{
				ItemGetApproachUITask.StartUITask(keyValuePair.Value.MaterialList.get_Item(0).ItemType, keyValuePair.Value.MaterialList.get_Item(0).ItemId, CurrentIntent, count - num);
				return;
			}
		}
		Debug.Log("SoulMerge:" + p1 + " " + p2 + " " + p3);
		List<SoulPlanInfo> list = m_playerContext.GamePlayer._0024Ube(p1);
		bool flag = false;
		if (list != null && list.Count > 0)
		{
			flag = true;
		}
		if (!flag)
		{
			list = m_playerContext.GamePlayer._0024Ube(p2);
			if (list != null && list.Count > 0)
			{
				flag = true;
			}
		}
		SoulItemInfo soulItemInfo = GameStaticVar.gamePlayer._0024LiD<SoulItemInfo>(p1);
		SoulItemInfo soulItemInfo2 = GameStaticVar.gamePlayer._0024LiD<SoulItemInfo>(p2);
		bool flag2 = soulItemInfo.IsLocked || soulItemInfo2.IsLocked;
		if (flag | flag2)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (flag)
			{
				stringBuilder.AppendLine(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_SoulSetTip8), list.get_Item(0).m_name));
			}
			if (flag2)
			{
				stringBuilder.AppendLine(StringTableId.StringTableId_SoulMergeLockTip.GetString());
			}
			MessageBox.Show(stringBuilder.ToString(), () =>
			{
				StartMergeProcess(p1, p2, p3);
			}, null);
		}
		else
		{
			StartMergeProcess(p1, p2, p3);
		}
	}

	public void StartMergeProcess(long p1, long p2, int p3)
	{
		PlayUIProcess(m_mainCtrl.CreateStartMergeShowProcess(), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			SoulStoneMergeMakeNetTask soulStoneMergeMakeNetTask = new SoulStoneMergeMakeNetTask(p1, p2, p3);
			soulStoneMergeMakeNetTask.EventOnStop += (Task task) =>
			{
				SoulStoneMergeMakeNetTask soulStoneMergeMakeNetTask2 = task as SoulStoneMergeMakeNetTask;
				if (soulStoneMergeMakeNetTask2.Result == 0)
				{
					if (State == TaskState.Running && !RefreshResUI())
					{
						m_mainCtrl.UpdateView(0L, p2: false);
					}
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(soulStoneMergeMakeNetTask2.Result);
					m_mainCtrl.UpdateView(0L, p2: false);
				}
			};
			soulStoneMergeMakeNetTask.Start();
		});
	}

	public bool RefreshResUI()
	{
		IEnumerable<SoulRemakeWaitSelectItemInfo> enumerable = m_playerContext.GamePlayer._0024RID();
		if (enumerable != null && enumerable.Count() > 0)
		{
			List<SoulItemInfo> list = new List<SoulItemInfo>(3);
			SoulItemInfo p = null;
			foreach (SoulRemakeWaitSelectItemInfo item in enumerable)
			{
				if (item.IsNew)
				{
					p = item.SoulItem;
				}
				else
				{
					list.Add(item.SoulItem);
				}
			}
			m_mainCtrl.ShowResSouls(list, p);
			return true;
		}
		return false;
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.PlayBackGroundMusic("BGM_Character_0");
	}
}
