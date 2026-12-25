using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class FaoBaoUITask(string p1) : UITask(typeof(FaoBaoUITask).Name)
{
	public enum FaBaoUIType
	{
		Soul,
		Hua,
		Magic
	}

	private FaoBaoUIController m_mainCtrl;

	private FaBaoJuHuaLingJiTipUIController m_lingJiTipCtrl;

	private int m_faBaoId;

	private FaBaoUIType m_uiType;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "FaBaoUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/MagicWeaponPrefab_ABS/MagicTogglePrefab.Prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "FaBaoJuHuaLingJiUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/MagicWeaponPrefab_ABS/MainUIPanel.Prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FaBaoUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FaoBaoUIController"),
			m_ctrlName = "FaoBaoUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "FaBaoJuHuaLingJiUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FaBaoJuHuaLingJiTipUIController"),
			m_ctrlName = "FaBaoJuHuaLingJiTipUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static FaoBaoUITask StartUITask(int p1, FaBaoUIType p2 = FaBaoUIType.Soul, UIIntent p3 = null, Action p4 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p3, typeof(FaoBaoUITask).Name);
		uIIntentReturnable.SetParam("FaBaoId", p1);
		uIIntentReturnable.SetParam("FaBaoUIType", p2);
		return UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p4) as FaoBaoUITask;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_JinYu");
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_JinYu");
		return base.OnResume(p1, p2);
	}

	protected override void OnReconnectInitEnd()
	{
		if (State == TaskState.Running)
		{
			StartUpdatePipeLine();
		}
	}

	protected override void OnStop()
	{
		m_mainCtrl.m_belongTask = this;
		if (m_lingJiTipCtrl != null)
		{
			FaBaoJuHuaLingJiTipUIController lingJiTipCtrl = m_lingJiTipCtrl;
			lingJiTipCtrl.EventOnEquip = (Action<FaBaoActor, ConfigDataFaBaoForgeSlotInfo>)Delegate.Remove(lingJiTipCtrl.EventOnEquip, new Action<FaBaoActor, ConfigDataFaBaoForgeSlotInfo>(OnEventFaBaoLingJiEquip));
			FaBaoJuHuaLingJiTipUIController lingJiTipCtrl2 = m_lingJiTipCtrl;
			lingJiTipCtrl2.EventOnOpenGetWay = (Action<List<ItemInfo>>)Delegate.Remove(lingJiTipCtrl2.EventOnOpenGetWay, new Action<List<ItemInfo>>(OnEventFaBaoLingJiGetWay));
		}
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as FaoBaoUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnCoveredButtonClick);
			m_mainCtrl.SetButtonClickListener("m_button1", OnSelectCb);
			m_mainCtrl.SetButtonClickListener("m_buttonBag", OnBagCb);
			m_mainCtrl.SetButtonClickListener("m_explainButton", OnExplainCb);
			m_mainCtrl.EventOnToggleCb += MainCtrlOnEventOnToggleCb;
			m_mainCtrl.EventOnFaBaoJuHua += OnEventFaBaoJuHua;
			m_mainCtrl.EventOnFaBaoLingJiClick += OnEventOpenLingJiTip;
			m_mainCtrl.m_belongTask = this;
		}
		m_lingJiTipCtrl = m_uiCtrlArray[1] as FaBaoJuHuaLingJiTipUIController;
		if (m_lingJiTipCtrl != null)
		{
			m_lingJiTipCtrl.SetButtonClickListener("m_bgBtn", OnEventCloseLingJiTip);
			FaBaoJuHuaLingJiTipUIController lingJiTipCtrl = m_lingJiTipCtrl;
			lingJiTipCtrl.EventOnEquip = (Action<FaBaoActor, ConfigDataFaBaoForgeSlotInfo>)Delegate.Combine(lingJiTipCtrl.EventOnEquip, new Action<FaBaoActor, ConfigDataFaBaoForgeSlotInfo>(OnEventFaBaoLingJiEquip));
			FaBaoJuHuaLingJiTipUIController lingJiTipCtrl2 = m_lingJiTipCtrl;
			lingJiTipCtrl2.EventOnOpenGetWay = (Action<List<ItemInfo>>)Delegate.Combine(lingJiTipCtrl2.EventOnOpenGetWay, new Action<List<ItemInfo>>(OnEventFaBaoLingJiGetWay));
		}
		Singleton<EventManager>.Instance._0024wob(EventID.Bag_ItemChange, OnItemChangeCb);
		Singleton<EventManager>.Instance._0024xob<int, int>(EventID.FaBao_SlotUnLock, OnSoulSlotOpen);
		Singleton<EventManager>.Instance._0024xob<int, int>(EventID.FaBao_SlotLinBaoChg, SlotLinBaoChg);
	}

	protected override void ClearAllContextAndRes()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnToggleCb -= MainCtrlOnEventOnToggleCb;
			m_mainCtrl.EventOnFaBaoJuHua -= OnEventFaBaoJuHua;
			m_mainCtrl.EventOnFaBaoLingJiClick -= OnEventOpenLingJiTip;
		}
		Singleton<EventManager>.Instance._0024Zob<int, int>(EventID.FaBao_SlotUnLock, OnSoulSlotOpen);
		Singleton<EventManager>.Instance._0024Zob<int, int>(EventID.FaBao_SlotLinBaoChg, SlotLinBaoChg);
		Singleton<EventManager>.Instance._0024Yob(EventID.Bag_ItemChange, OnItemChangeCb);
		base.ClearAllContextAndRes();
	}

	protected void SlotLinBaoChg(int p1, int p2)
	{
		if (State == TaskState.Running && m_uiType == FaBaoUIType.Soul)
		{
			StartUpdatePipeLine();
		}
	}

	private void OnSoulSlotOpen(int p1, int p2)
	{
		if (State != TaskState.Running || m_uiType != FaBaoUIType.Soul)
		{
			return;
		}
		FaBaoSlotBaseUIController slotCtrBySlotId = m_mainCtrl.m_soulCtrl.GetSlotCtrBySlotId(p2);
		if (slotCtrBySlotId != null)
		{
			slotCtrBySlotId.ShowOpenEff(() =>
			{
				StartUpdatePipeLine();
			});
		}
		else
		{
			StartUpdatePipeLine();
		}
	}

	private void MainCtrlOnEventOnToggleCb(FaBaoUIType p1)
	{
		m_uiType = p1;
		StartUpdatePipeLine();
		m_mainCtrl.ShowInAni(null);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
			m_mainCtrl.ShowInAni(null);
		}
		FaBaoUtility.UpdateRedPoint();
		m_mainCtrl.UpdateView(m_faBaoId, m_uiType);
		if (m_layerArray[1].State == SceneLayerBase.LayerState.InStack)
		{
			m_lingJiTipCtrl.RefreshView(m_lingJiTipCtrl.fabaoActor, m_lingJiTipCtrl.forgeSlotCfg);
		}
	}

	private void OnCoveredButtonClick(UIControllerBase p1)
	{
		m_mainCtrl.CleanCache();
		Pause();
		ReturnPrevUITask();
		FaBaoUtility.m_originFaBao.Clear();
	}

	protected void OnBagCb(UIControllerBase p1)
	{
		FaBaoBagUITask.StartUITask(m_currIntent);
	}

	private void OnExplainCb(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_FaBao);
	}

	protected void OnSelectCb(UIControllerBase p1)
	{
		int times = m_playerContext.GamePlayer._0024cTD();
		if (times > 0)
		{
			int configDataFaBaoLinbaoPerExtractNum = ConfigDataLoader.Instance.GetConfigDataFaBaoLinbaoPerExtractNum();
			int num = times * configDataFaBaoLinbaoPerExtractNum;
			MessageBox.Show(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_FaBaoLingBaoExtractConfirm), num, times), () =>
			{
				FaBaoUtility.m_originFaBao.Clear();
				foreach (FaBaoLinbaoHandBookInfo item in GameStaticVar.gamePlayer._0024DTD())
				{
					FaBaoUtility.m_originFaBao.Add(item.LinbaoId);
				}
				new FaBaoLingBaoExtractNetTask(times).Send(OnFaBaoLingBaoExtractNetAck);
			}, null);
		}
		else
		{
			KeyValuePair<int, ConfigDataCliqueChallengeLinBaoMatCollectInfo> keyValuePair = ConfigDataLoader.Instance.GetAllConfigDataCliqueChallengeLinBaoMatCollectInfo().First();
			int p2 = 0;
			bool flag = GameStaticVar.gamePlayer._0024cQD(keyValuePair.Value.Conditions, out p2);
			if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_FaBaoLinbaoFragmentExchange, p2: false) & flag)
			{
				FaBaoExchangeUITask.StartUITask(m_currIntent);
			}
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_FaBaoLingBaoExtractMaterialNotEnough));
		}
	}

	private void OnFaBaoLingBaoExtractNetAck(FaBaoLingBaoExtractNetTask p1)
	{
		if (p1.Result != 0)
		{
			return;
		}
		FaBaoUtility.RecordNewLinBaoIds(p1.rewards);
		if (p1.decomposeGetMaterial == null)
		{
			FaBaoLingBaoRewardUITask.StartTask(null, p1.rewards, UpdateView);
			return;
		}
		FaBaoLingBaoRewardUITask.StartTask(null, p1.rewards, () =>
		{
			UpdateView();
			FaBaoLingBaoReclaimUITask.StartTask(p1.decomposeItems, new List<BagItem> { p1.decomposeGetMaterial });
		});
	}

	private void OnEventFaBaoJuHua(FaBaoActor p1)
	{
		int p2 = 0;
		if (p1 != null && !p1._0024isb())
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_FaBaoJuHuaNeedMaterial));
		}
		else if (p1 != null && p1._0024mqd(out p2))
		{
			int prevLevel = p1._0024QOC();
			new FaBaoLevelUpNetTask(p1._0024qOC()).Send((FaBaoLevelUpNetTask faBaoLevelUpNetTask) =>
			{
				if (faBaoLevelUpNetTask.Result == 0)
				{
					PlayFaBaoJuHuaAnim(() =>
					{
						OpenShowFabaoLevelUp(p1._0024qOC(), prevLevel, p1._0024QOC());
						UpdateView();
					});
				}
			});
		}
		else if (p2 != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(p2);
		}
	}

	private void PlayFaBaoJuHuaAnim(Action p1)
	{
		p1?.Invoke();
	}

	private void OnEventOpenLingJiTip(FaBaoActor p1, ConfigDataFaBaoForgeSlotInfo p2)
	{
		SceneManager.Instance.PushLayer(m_layerArray[1]);
		m_lingJiTipCtrl.RefreshView(p1, p2);
		PlayUIProcess(m_lingJiTipCtrl.GetUIProcess(p1: true));
	}

	private void OnEventCloseLingJiTip(UIControllerBase p1)
	{
		PlayUIProcess(m_lingJiTipCtrl.GetUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			SceneManager.Instance.PopLayer(m_layerArray[1]);
		});
	}

	private void OnEventFaBaoLingJiEquip(FaBaoActor p1, ConfigDataFaBaoForgeSlotInfo p2)
	{
		if (p1 == null || p2 == null || p1._0024ROC(p2.ID))
		{
			return;
		}
		if (FaBaoUtility.IsMaterialsEnough(p2.ActiveNeedItems))
		{
			new FaBaoForgeActiveNetTask(p1._0024qOC(), p2.ID).Send((FaBaoForgeActiveNetTask faBaoForgeActiveNetTask) =>
			{
				if (faBaoForgeActiveNetTask.Result == 0)
				{
					OnEventCloseLingJiTip(null);
					UpdateView();
					if (m_mainCtrl != null && m_mainCtrl.m_juHuaCtrl != null)
					{
						m_mainCtrl.m_juHuaCtrl.PlayLingJiActiveAnim(p1._0024qOC(), p2.ID);
					}
				}
			});
		}
		else
		{
			OnEventFaBaoLingJiGetWay(p2.ActiveNeedItems);
		}
	}

	private void OnEventFaBaoLingJiGetWay(List<ItemInfo> p1)
	{
		if (p1 == null || p1.Count < 1)
		{
			return;
		}
		for (int i = 0; i < p1.Count; i++)
		{
			if (BagUtilty.GetItemNum(p1.get_Item(i).ItemId) < p1.get_Item(i).Count)
			{
				ItemGetApproachUITask.StartUITask(p1.get_Item(i).ItemType, p1.get_Item(i).ItemId, CurrentIntent, p1.get_Item(i).Count);
				return;
			}
		}
		ItemGetApproachUITask.StartUITask(p1.get_Item(0).ItemType, p1.get_Item(0).ItemId, CurrentIntent, p1.get_Item(0).Count);
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_faBaoId = uIIntentCustom.GetStructParam<int>("FaBaoId");
			m_uiType = uIIntentCustom.GetStructParam<FaBaoUIType>("FaBaoUIType");
		}
	}

	private void OpenShowFabaoLevelUp(int p1, int p2, int p3)
	{
		FaBaoLevelUpUITask.StartTask(null, p1, p2, p3);
	}

	private void OnItemChangeCb()
	{
		if (State == TaskState.Running)
		{
			StartUpdatePipeLine();
		}
	}
}
