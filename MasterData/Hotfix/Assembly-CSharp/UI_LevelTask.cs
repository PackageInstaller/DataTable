using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.GameModules.PlayerModule.DataCache;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UI_LevelTask : UIBase
{
	public static readonly int ADVANCE_TASK_STEP = 100;

	public UIGrid trans_grid;

	public Transform trans_taskItem;

	public UILabel label_activityTime;

	public UILabel lable_activityDes;

	public UI2DSprite slider;

	public GameObject obj_highLock;

	public GameObject obj_highLockBtn;

	public int ActivityId = 1004;

	public float SliderOffset = 40f;

	private Ctrl_LevelTask ctrl;

	private bool show_anim;

	private static Ctrl_Shop ctrl_Shop => MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Shop>();

	public override void Init()
	{
		base.Init();
		show_anim = true;
		Singleton<SignalManager>.Get().Subscribe<Signal_LevelTask_TaskDataChanged>(OnTaskListChanged);
		Singleton<SignalManager>.Get().Subscribe<Signal_Shop__RefreshInfoAfterBuy>(sig_Shop__RefreshInfoAfterBuy);
		GLMisc.SetActive(uiObj_UIContent, in_enable: false);
		obj_highLockBtn.SetActive(value: false);
		GameData_Activity data = Singleton<DataHub>.Get().GetData<GameData_Activity>(ActivityId);
		lable_activityDes.text = data.des;
		ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_LevelTask>();
		ctrl.RP_RefreshTaskList();
	}

	private void OnTaskListChanged()
	{
		GLMisc.HideAllChild(trans_grid.transform);
		GLMisc.SetActive(uiObj_UIContent, in_enable: true);
		List<TaskData> taskDataList = ctrl.GetTaskDataList();
		float num = 0f;
		trans_taskItem.name = "0";
		for (int i = 0; i < taskDataList.Count; i++)
		{
			TaskData taskData = taskDataList.get_Item(i);
			if (taskData == null)
			{
				continue;
			}
			TaskData taskData2 = null;
			for (int j = 0; j < taskDataList.Count; j++)
			{
				if (taskDataList.get_Item(j) != null && taskDataList.get_Item(j).TaskId == taskData.TaskId + ADVANCE_TASK_STEP)
				{
					taskData2 = taskDataList.get_Item(j);
					break;
				}
			}
			if (taskData2 != null)
			{
				Transform childWithClone = GLMisc.GetChildWithClone(trans_grid.transform, i.ToString(), trans_taskItem);
				childWithClone.gameObject.SafeAddComponent<LevelTaskItem>().Refresh(taskDataList.get_Item(i), taskData2);
				if (taskData.ShowStatus == 1 || taskData.ShowStatus == 3)
				{
					num = i + 1;
				}
				if (show_anim)
				{
					PlayItemShowAnim(childWithClone, 0.1f + 0.05f * (float)i);
				}
			}
		}
		show_anim = false;
		trans_grid.Reposition();
		int num2 = (int)(NGUIMath.CalculateRelativeWidgetBounds(trans_grid.transform).size.y + SliderOffset);
		trans_grid.transform.parent.GetComponent<UIScrollView>().panel.UpdateAnchors();
		slider.height = (int)((float)num2 * num / (float)taskDataList.Count);
		obj_highLock.SetActive(!IsAdvanceOpen());
		obj_highLockBtn.SetActive(!IsAdvanceOpen());
	}

	private void sig_Shop__RefreshInfoAfterBuy()
	{
		Singleton<RedManager>.Get().DelayUpdateCompleteTaskRed();
		OnTaskListChanged();
	}

	private void PlayItemShowAnim(Transform trans, float delayTime)
	{
		if (trans == null)
		{
			return;
		}
		Animation component = trans.gameObject.GetComponent<Animation>();
		string GENERAL_TABULATION = "UI_General_Tabulation";
		if (component == null)
		{
			trans.gameObject.AddComponent<Animation>().AddClip(GLMisc.LoadUIAnimation(GENERAL_TABULATION), GENERAL_TABULATION);
		}
		UIWidget component2 = trans.GetComponent<UIWidget>();
		if (component2 == null)
		{
			return;
		}
		component2.alpha = 0f;
		Animation anim = trans.GetComponent<Animation>();
		if (anim == null)
		{
			return;
		}
		GameTimer.Create(gameObject.GetInstanceID().ToString(), delayTime, null, () =>
		{
			if (!(anim == null))
			{
				anim.Play(GENERAL_TABULATION);
			}
		});
	}

	public void CB_OpenMainMenu()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_Menu_CN });
	}

	public void CB_GotoShop()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Shop });
	}

	public void CB_UnlockAdvance()
	{
		if (IsAdvanceOpen())
		{
			return;
		}
		CSV_shop csv = getCsv();
		if (csv != null)
		{
			CSV_shopPay cSV_shopPay = ClientCsvCacheSystem.Get_shopPayByShopId(csv.id);
			if (cSV_shopPay != null && csv.is_pay == 1)
			{
				Singleton<PayManager>.Get().CreatePayOrder(cSV_shopPay.id);
			}
		}
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_LevelTask_TaskDataChanged>(OnTaskListChanged);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Shop__RefreshInfoAfterBuy>(sig_Shop__RefreshInfoAfterBuy);
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_LevelTask", PrefabName);
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	protected override void setupDelegateCmd()
	{
	}

	private static CSV_shop getCsv()
	{
		ctrl_Shop.RP_RequestShopData();
		List<CSV_shopType> shopTypeList = ctrl_Shop.GetShopTypeList(ShopType.LevelTask, all: true);
		if (shopTypeList.Count > 0 && shopTypeList.get_Item(0) != null)
		{
			int id = shopTypeList.get_Item(0).id;
			List<CSV_shop> shopData = ctrl_Shop.GetShopData(id, getAll: true);
			if (shopData.Count > 0 && shopData.get_Item(0) != null)
			{
				return shopData.get_Item(0);
			}
		}
		return null;
	}

	public static bool IsAdvanceOpen()
	{
		CSV_shop csv = getCsv();
		if (csv != null)
		{
			Dictionary<int, int> shopHistoryBought = ctrl_Shop.GetShopHistoryBought(csv.shop_id);
			if (shopHistoryBought != null && shopHistoryBought.ContainsKey(csv.id))
			{
				return shopHistoryBought.get_Item(csv.id) > 0;
			}
		}
		return false;
	}
}
