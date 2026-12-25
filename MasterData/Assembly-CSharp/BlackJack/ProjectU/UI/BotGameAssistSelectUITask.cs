using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class BotGameAssistSelectUITask(string p1) : UITask(typeof(BotGameAssistSelectUITask).Name)
{
	protected enum PipeLineStateMaskType
	{
		InitList
	}

	private int m_entryId;

	private BotGameAssistSelectUIController m_mainCtrl;

	private List<BotGameAssistCharInfo> m_charList = new List<BotGameAssistCharInfo>();

	private Dictionary<string, BotGameAssistUserInfo> m_userDic = new Dictionary<string, BotGameAssistUserInfo>();

	private List<BotGameAidBattleInfo> m_aidList;

	private const int m_maxAssistCount = 2;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "BotGameAssistSelectUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiaZhuPrefab_ABS/XiaZhuKuiXingUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BotGameAssistSelectUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BotGameAssistSelectUIController"),
			m_ctrlName = "BotGameAssistSelectUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public event Action EventOnBotGameAssistSelect;

	public event Action EventOnClose;

	public event Action EventOnSwitchButtonClick;

	public static BotGameAssistSelectUITask StartUITask()
	{
		UIIntentCustom p = new UIIntentCustom(typeof(BotGameAssistSelectUITask).Name);
		BotGameAssistSelectUITask obj = UIManager.Instance.StartUITask(p) as BotGameAssistSelectUITask;
		if (obj == null)
		{
			Debug.LogError("start BotGameAssistSelectUITask failed.");
		}
		return obj;
	}

	public static void StopTask()
	{
		string name = typeof(BotGameAssistSelectUITask).Name;
		UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(name, p2: false);
		if (uITaskBase != null)
		{
			Debug.Log($"StopUITask task={name}");
			uITaskBase.Stop();
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as BotGameAssistSelectUIController;
		if (!(m_mainCtrl == null))
		{
			m_mainCtrl.SetButtonClickListener("m_batchChangeBtn", OnBatchChangeBtnClick);
			m_mainCtrl.SetButtonClickListener("m_closeBtn", OnCloseBtnClick);
			m_mainCtrl.SetButtonClickListener("m_confirmBtn", OnCloseBtnClick);
			m_mainCtrl.SetButtonClickListener("m_changeToFriendBtn", OnSwitchBtnClick);
			m_mainCtrl.EventOnActorDetailShow += OnActorDetailShow;
			m_mainCtrl.EventOnHelperSelect += OnFriendHelperSelect;
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		EventOnBotGameAssistSelect = null;
		EventOnSwitchButtonClick = null;
		EventOnClose = null;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 150);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_entryId = ConfigDataBotGameBattleHelperSetupInfo.Setup.EntryId;
			if (m_currPipeLineCtx.m_isInitPipeLine)
			{
				m_charList.Clear();
				m_userDic.Clear();
			}
			EnablePipelineStateMask(PipeLineStateMaskType.InitList);
		}
		m_aidList = GameStaticVar.gamePlayer._0024Old(p1: false);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine)
		{
			m_mainCtrl.UpdateHelperSelectPanel(m_entryId, m_charList, m_userDic, m_aidList, IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.InitList));
			UpdateSelectableCharList();
		}
		else
		{
			m_mainCtrl.UpdateHelperSelectPanel(m_entryId, m_charList, m_userDic, m_aidList, IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.InitList));
		}
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: true));
	}

	private void OnSwitchBtnClick(UIControllerBase p1)
	{
		if (EventOnBotGameAssistSelect != null)
		{
			EventOnBotGameAssistSelect();
		}
		if (EventOnSwitchButtonClick != null)
		{
			EventOnSwitchButtonClick();
		}
	}

	private void OnCloseBtnClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
			if (EventOnBotGameAssistSelect != null)
			{
				EventOnBotGameAssistSelect();
			}
			if (EventOnClose != null)
			{
				EventOnClose();
			}
		});
	}

	private void OnActorDetailShow(BotGameAssistCharInfo p1)
	{
		Debug.Log($"[BotGameAssistSelectUITask] OnActorDetailShow, {p1 != null}, {p1 != null}");
		BotGameAssistUserInfo botGameAssistUserInfo = m_userDic.get_Item(p1.UserId);
		if (p1 != null && botGameAssistUserInfo != null)
		{
			BotGameAssistCharacterInfoUITask.StartUITask(m_entryId, botGameAssistUserInfo, p1._0024Fgb());
		}
	}

	private void OnBatchChangeBtnClick(UIControllerBase p1)
	{
		UpdateSelectableCharList();
	}

	private void OnFriendHelperSelect(string p1, string p2, int p3)
	{
		if (m_charList.Find((BotGameAssistCharInfo botGameAssistCharInfo) => botGameAssistCharInfo._0024Fgb() == p3 && botGameAssistCharInfo.UserId == p1) == null)
		{
			return;
		}
		if (m_aidList.Find((BotGameAidBattleInfo botGameAidBattleInfo) => botGameAidBattleInfo.UserId == p1 && botGameAidBattleInfo._0024hgb() == p3) == null)
		{
			if (m_aidList.Count >= 2)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_BotGameAssistNumLimitTip);
			}
			else
			{
				SelectChar(p1, p3);
			}
		}
		else
		{
			RemoveChar(p1, p3);
		}
	}

	private void SelectChar(string p1, int p2)
	{
		BotGameAssistSelectCharNetTask botGameAssistSelectCharNetTask = new BotGameAssistSelectCharNetTask(p2, p1);
		botGameAssistSelectCharNetTask.EventOnStop += (Task task) =>
		{
			if (task is BotGameAssistSelectCharNetTask botGameAssistSelectCharNetTask2)
			{
				if (botGameAssistSelectCharNetTask2.Result == 0)
				{
					StartUpdatePipeLine();
				}
				else
				{
					TipWindowUITask.ShowTipWindow(botGameAssistSelectCharNetTask2.Result, TipWindowUITask.TipType.Normal);
				}
			}
		};
		botGameAssistSelectCharNetTask.Start();
	}

	private void RemoveChar(string p1, int p2)
	{
		BotGameAssistRemoveCharNetTask botGameAssistRemoveCharNetTask = new BotGameAssistRemoveCharNetTask(p2, p1);
		botGameAssistRemoveCharNetTask.EventOnStop += (Task task) =>
		{
			if (task is BotGameAssistRemoveCharNetTask botGameAssistRemoveCharNetTask2)
			{
				if (botGameAssistRemoveCharNetTask2.Result == 0)
				{
					StartUpdatePipeLine();
				}
				else
				{
					TipWindowUITask.ShowTipWindow(botGameAssistRemoveCharNetTask2.Result, TipWindowUITask.TipType.Normal);
				}
			}
		};
		botGameAssistRemoveCharNetTask.Start();
	}

	private void UpdateSelectableCharList()
	{
		m_charList.Clear();
		m_userDic.Clear();
		BotGameAssistGetGetCharsNetTask botGameAssistGetGetCharsNetTask = new BotGameAssistGetGetCharsNetTask();
		botGameAssistGetGetCharsNetTask.EventOnStop += (Task p1) =>
		{
			if (p1 is BotGameAssistGetGetCharsNetTask botGameAssistGetGetCharsNetTask2)
			{
				if (botGameAssistGetGetCharsNetTask2.Result == 0)
				{
					m_charList.AddRange(botGameAssistGetGetCharsNetTask2.CharList);
					foreach (BotGameAssistUserInfo user in botGameAssistGetGetCharsNetTask2.UserList)
					{
						m_userDic.set_Item(user._0024egb(), user);
					}
					if (m_currPipeLineCtx.m_isRuning)
					{
						m_aidList = GameStaticVar.gamePlayer._0024Old(p1: false);
						m_mainCtrl.UpdateHelperSelectPanel(m_entryId, m_charList, m_userDic, m_aidList, p5: true);
					}
					else
					{
						EnablePipelineStateMask(PipeLineStateMaskType.InitList);
						StartUpdatePipeLine();
					}
				}
				else
				{
					TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024Thb(botGameAssistGetGetCharsNetTask2.Result));
				}
			}
		};
		botGameAssistGetGetCharsNetTask.Start();
	}

	protected bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType p1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)p1);
	}

	protected void EnablePipelineStateMask(PipeLineStateMaskType p1)
	{
		GetPipeLineCtx().AddUpdateMask((int)p1);
	}
}
