using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class FriendHelperSelectUITask(string p1) : UITask(p1)
{
	private FriendHelperSelectUIController m_mainCtrl;

	private readonly List<FriendAidCharSimpleInfo> m_friendHelperActorList = new List<FriendAidCharSimpleInfo>();

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "FriendHelperSelectUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab01_ABS/FriendAssistTipUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FriendHelperSelectUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FriendHelperSelectUIController"),
			m_ctrlName = "FriendHelperSelectUIController"
		}
	};

	private const string ParamKeyActorInfoCtrl = "ParamKeyActorInfoCtrl";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public event Action<CharInstanceInfo, string, int, string, bool> EventOnFriendHelperSelect;

	public event Action EventOnClose;

	public event Action EventOnSwitchButtonClick;

	public static FriendHelperSelectUITask StartTask()
	{
		UIIntentCustom p = new UIIntentCustom(typeof(FriendHelperSelectUITask).Name);
		return UIManager.Instance.StartUITask(p) as FriendHelperSelectUITask;
	}

	public static void StopTask()
	{
		string name = typeof(FriendHelperSelectUITask).Name;
		UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(name, p2: false);
		if (uITaskBase != null)
		{
			Debug.Log($"StopUITask task={name}");
			uITaskBase.Stop();
		}
	}

	public static void PauseTask()
	{
		string name = typeof(FriendHelperSelectUITask).Name;
		UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(name, p2: false);
		if (uITaskBase != null && (uITaskBase.State == TaskState.Init || uITaskBase.State == TaskState.Running))
		{
			Debug.Log($"PauseUITask task={name}");
			uITaskBase.Pause();
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as FriendHelperSelectUIController;
		if (!(m_mainCtrl == null))
		{
			m_mainCtrl.SetButtonClickListener("m_batchChangeBtn", OnBatchChangeBtnClick);
			m_mainCtrl.SetButtonClickListener("m_closeBtn", OnCloseBtnClick);
			m_mainCtrl.SetButtonClickListener("m_changeToFriendBtn", OnSwitchBtnClick);
			m_mainCtrl.EventOnActorDetailShow += OnActorDetailShow;
			m_mainCtrl.EventOnFriendHelperSelect += OnFriendHelperSelect;
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		EventOnFriendHelperSelect = null;
		EventOnClose = null;
		EventOnSwitchButtonClick = null;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 150);
	}

	protected override void OnLoadAllResCompleted()
	{
		base.OnLoadAllResCompleted();
		UpdateSelectableCharList(p1: true);
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdateFriendHelperSelectPanel(m_friendHelperActorList);
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: true));
	}

	private void OnCloseBtnClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
			if (EventOnClose != null)
			{
				EventOnClose();
			}
		});
	}

	private void OnActorDetailShow(FriendAidCharSimpleInfo p1)
	{
		Debug.Log($"[FriendHelpSel] OnActorDetailShow, {p1 != null}, {p1 != null && p1.CharSimpleInfo != null}");
		if (p1 != null && p1.CharSimpleInfo != null)
		{
			CharacterSinlgeDetailUITask.StartUITask(p1.CharSimpleInfo, null, p3: false);
		}
	}

	private void OnBatchChangeBtnClick(UIControllerBase p1)
	{
		UpdateSelectableCharList(p1: true);
	}

	private void OnFriendHelperSelect(string p1, string p2, bool p3, int p4)
	{
		FriendAidSelectCharacterNetTask friendAidSelectCharacterNetTask = new FriendAidSelectCharacterNetTask(p1, p2, p3, p4);
		friendAidSelectCharacterNetTask.EventOnStop += (Task task) =>
		{
			if (task is FriendAidSelectCharacterNetTask friendAidSelectCharacterNetTask2)
			{
				if (friendAidSelectCharacterNetTask2.Result == 0)
				{
					CharInstanceInfo charInsInfo = friendAidSelectCharacterNetTask2.CharInsInfo;
					if (EventOnFriendHelperSelect != null)
					{
						Action<CharInstanceInfo, string, int, string, bool> action = EventOnFriendHelperSelect;
						EventOnFriendHelperSelect = null;
						action(charInsInfo, p1, p4, p2, p3);
						OnCloseBtnClick(null);
					}
				}
				else
				{
					TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024Thb(friendAidSelectCharacterNetTask2.Result));
				}
			}
		};
		friendAidSelectCharacterNetTask.Start();
	}

	private void UpdateSelectableCharList(bool p1)
	{
		m_friendHelperActorList.Clear();
		FriendAidGetCharacterListNetTask friendAidGetCharacterListNetTask = new FriendAidGetCharacterListNetTask(p1);
		friendAidGetCharacterListNetTask.EventOnStop += (Task task) =>
		{
			if (task is FriendAidGetCharacterListNetTask friendAidGetCharacterListNetTask2)
			{
				if (friendAidGetCharacterListNetTask2.Result == 0)
				{
					m_friendHelperActorList.AddRange(m_playerContext.GamePlayer._0024MXd());
					m_mainCtrl.UpdateFriendHelperSelectPanel(m_friendHelperActorList);
				}
				else
				{
					TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024Thb(friendAidGetCharacterListNetTask2.Result));
				}
			}
		};
		friendAidGetCharacterListNetTask.Start();
	}

	private void OnSwitchBtnClick(UIControllerBase p1)
	{
		if (EventOnSwitchButtonClick != null)
		{
			EventOnSwitchButtonClick();
		}
	}
}
