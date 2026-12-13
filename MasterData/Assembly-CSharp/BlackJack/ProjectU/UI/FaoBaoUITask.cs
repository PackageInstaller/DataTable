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

public class FaoBaoUITask(string _1) : UITask(typeof(FaoBaoUITask).Name)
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

	public static FaoBaoUITask StartUITask(int _1, FaBaoUIType _1 = FaBaoUIType.Soul, UIIntent _1 = null, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(FaoBaoUITask).Name);
		uIIntentReturnable.SetParam("FaBaoId", _1);
		uIIntentReturnable.SetParam("FaBaoUIType", _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) as FaoBaoUITask;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_JinYu");
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_JinYu");
		return base.OnResume(_1, _1);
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
		Singleton<EventManager>.Instance._0024qNb(EventID.Bag_ItemChange, OnItemChangeCb);
		Singleton<EventManager>.Instance._0024rNb<int, int>(EventID.FaBao_SlotUnLock, OnSoulSlotOpen);
		Singleton<EventManager>.Instance._0024rNb<int, int>(EventID.FaBao_SlotLinBaoChg, SlotLinBaoChg);
	}

	protected override void ClearAllContextAndRes()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnToggleCb -= MainCtrlOnEventOnToggleCb;
			m_mainCtrl.EventOnFaBaoJuHua -= OnEventFaBaoJuHua;
			m_mainCtrl.EventOnFaBaoLingJiClick -= OnEventOpenLingJiTip;
		}
		Singleton<EventManager>.Instance._0024TNb<int, int>(EventID.FaBao_SlotUnLock, OnSoulSlotOpen);
		Singleton<EventManager>.Instance._0024TNb<int, int>(EventID.FaBao_SlotLinBaoChg, SlotLinBaoChg);
		Singleton<EventManager>.Instance._0024SNb(EventID.Bag_ItemChange, OnItemChangeCb);
		base.ClearAllContextAndRes();
	}

	protected void SlotLinBaoChg(int _1, int _1)
	{
		if (State == TaskState.Running && m_uiType == FaBaoUIType.Soul)
		{
			StartUpdatePipeLine();
		}
	}

	private void OnSoulSlotOpen(int _1, int _1)
	{
		if (State != TaskState.Running || m_uiType != FaBaoUIType.Soul)
		{
			return;
		}
		FaBaoSlotBaseUIController slotCtrBySlotId = m_mainCtrl.m_soulCtrl.GetSlotCtrBySlotId(_1);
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

	private void MainCtrlOnEventOnToggleCb(FaBaoUIType _1)
	{
		m_uiType = _1;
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
			m_mainCtrl.ShowInAni(null);
		}
		FaBaoUtility.UpdateRedPoint();
		m_mainCtrl.UpdateView(m_faBaoId, m_uiType);
		if (m_layerArray[1].State == SceneLayerBase.LayerState.InStack)
		{
			m_lingJiTipCtrl.RefreshView(m_lingJiTipCtrl.fabaoActor, m_lingJiTipCtrl.forgeSlotCfg);
		}
	}

	private void OnCoveredButtonClick(UIControllerBase _1)
	{
		m_mainCtrl.CleanCache();
		Pause();
		ReturnPrevUITask();
		FaBaoUtility.m_originFaBao.Clear();
	}

	protected void OnBagCb(UIControllerBase _1)
	{
		FaBaoBagUITask.StartUITask(m_currIntent);
	}

	private void OnExplainCb(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_FaBao);
	}

	protected void OnSelectCb(UIControllerBase _1)
	{
		int times = m_playerContext.GamePlayer._0024aSD();
		if (times > 0)
		{
			int configDataFaBaoLinbaoPerExtractNum = ConfigDataLoader.Instance.GetConfigDataFaBaoLinbaoPerExtractNum();
			int num = times * configDataFaBaoLinbaoPerExtractNum;
			MessageBox.Show(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_FaBaoLingBaoExtractConfirm), num, times), () =>
			{
				FaBaoUtility.m_originFaBao.Clear();
				foreach (FaBaoLinbaoHandBookInfo item in GameStaticVar.gamePlayer._0024BSD())
				{
					FaBaoUtility.m_originFaBao.Add(item.LinbaoId);
				}
				new FaBaoLingBaoExtractNetTask(times).Send(OnFaBaoLingBaoExtractNetAck);
			}, null);
		}
		else
		{
			KeyValuePair<int, ConfigDataCliqueChallengeLinBaoMatCollectInfo> keyValuePair = ConfigDataLoader.Instance.GetAllConfigDataCliqueChallengeLinBaoMatCollectInfo().First();
			int _2 = 0;
			bool flag = GameStaticVar.gamePlayer._0024aPD(keyValuePair.Value.Conditions, out _2);
			if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_FaBaoLinbaoFragmentExchange, _1: false) & flag)
			{
				FaBaoExchangeUITask.StartUITask(m_currIntent);
			}
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024nGb(StringTableId.StringTableId_FaBaoLingBaoExtractMaterialNotEnough));
		}
	}

	private void OnFaBaoLingBaoExtractNetAck(FaBaoLingBaoExtractNetTask _1)
	{
		if (_1.Result != 0)
		{
			return;
		}
		FaBaoUtility.RecordNewLinBaoIds(_1.rewards);
		if (_1.decomposeGetMaterial == null)
		{
			FaBaoLingBaoRewardUITask.StartTask(null, _1.rewards, UpdateView);
			return;
		}
		FaBaoLingBaoRewardUITask.StartTask(null, _1.rewards, () =>
		{
			UpdateView();
			FaBaoLingBaoReclaimUITask.StartTask(_1.decomposeItems, new List<BagItem> { _1.decomposeGetMaterial });
		});
	}

	private void OnEventFaBaoJuHua(FaBaoActor _1)
	{
		int _2 = 0;
		if (_1 != null && !_1._0024ARb())
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024nGb(StringTableId.StringTableId_FaBaoJuHuaNeedMaterial));
		}
		else if (_1 != null && _1._0024kpd(out _2))
		{
			int prevLevel = _1._0024sNC();
			new FaBaoLevelUpNetTask(_1._0024RNC()).Send((FaBaoLevelUpNetTask faBaoLevelUpNetTask) =>
			{
				if (faBaoLevelUpNetTask.Result == 0)
				{
					PlayFaBaoJuHuaAnim(() =>
					{
						OpenShowFabaoLevelUp(_1._0024RNC(), prevLevel, _1._0024sNC());
						UpdateView();
					});
				}
			});
		}
		else if (_2 != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
		}
	}

	private void PlayFaBaoJuHuaAnim(Action _1)
	{
		_1?.Invoke();
	}

	private void OnEventOpenLingJiTip(FaBaoActor _1, ConfigDataFaBaoForgeSlotInfo _1)
	{
		SceneManager.Instance.PushLayer(m_layerArray[1]);
		m_lingJiTipCtrl.RefreshView(_1, _1);
		PlayUIProcess(m_lingJiTipCtrl.GetUIProcess(_1: true));
	}

	private void OnEventCloseLingJiTip(UIControllerBase _1)
	{
		PlayUIProcess(m_lingJiTipCtrl.GetUIProcess(_1: false), _1: true, delegate
		{
			SceneManager.Instance.PopLayer(m_layerArray[1]);
		});
	}

	private void OnEventFaBaoLingJiEquip(FaBaoActor _1, ConfigDataFaBaoForgeSlotInfo _1)
	{
		if (_1 == null || _1 == null || _1._0024tNC(_1.ID))
		{
			return;
		}
		if (FaBaoUtility.IsMaterialsEnough(_1.ActiveNeedItems))
		{
			new FaBaoForgeActiveNetTask(_1._0024RNC(), _1.ID).Send((FaBaoForgeActiveNetTask faBaoForgeActiveNetTask) =>
			{
				if (faBaoForgeActiveNetTask.Result == 0)
				{
					OnEventCloseLingJiTip(null);
					UpdateView();
					if (m_mainCtrl != null && m_mainCtrl.m_juHuaCtrl != null)
					{
						m_mainCtrl.m_juHuaCtrl.PlayLingJiActiveAnim(_1._0024RNC(), _1.ID);
					}
				}
			});
		}
		else
		{
			OnEventFaBaoLingJiGetWay(_1.ActiveNeedItems);
		}
	}

	private void OnEventFaBaoLingJiGetWay(List<ItemInfo> _1)
	{
		if (_1 == null || _1.Count < 1)
		{
			return;
		}
		for (int i = 0; i < _1.Count; i++)
		{
			if (BagUtilty.GetItemNum(_1.get_Item(i).ItemId) < _1.get_Item(i).Count)
			{
				ItemGetApproachUITask.StartUITask(_1.get_Item(i).ItemType, _1.get_Item(i).ItemId, CurrentIntent, _1.get_Item(i).Count);
				return;
			}
		}
		ItemGetApproachUITask.StartUITask(_1.get_Item(0).ItemType, _1.get_Item(0).ItemId, CurrentIntent, _1.get_Item(0).Count);
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_faBaoId = uIIntentCustom.GetStructParam<int>("FaBaoId");
			m_uiType = uIIntentCustom.GetStructParam<FaBaoUIType>("FaBaoUIType");
		}
	}

	private void OpenShowFabaoLevelUp(int _1, int _1, int _1)
	{
		FaBaoLevelUpUITask.StartTask(null, _1, _1, _1);
	}

	private void OnItemChangeCb()
	{
		if (State == TaskState.Running)
		{
			StartUpdatePipeLine();
		}
	}
}
