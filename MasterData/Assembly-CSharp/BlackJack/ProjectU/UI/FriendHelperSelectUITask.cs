using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class FriendHelperSelectUITask(string _1) : UITask(_1)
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
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(FriendHelperSelectUITask).Name);
		return UIManager.Instance.StartUITask(uIIntentCustom) as FriendHelperSelectUITask;
	}

	public static void StopTask()
	{
		string name = typeof(FriendHelperSelectUITask).Name;
		UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(name, _1: false);
		if (uITaskBase != null)
		{
			Debug.Log($"StopUITask task={name}");
			uITaskBase.Stop();
		}
	}

	public static void PauseTask()
	{
		string name = typeof(FriendHelperSelectUITask).Name;
		UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(name, _1: false);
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
		UpdateSelectableCharList(_1: true);
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdateFriendHelperSelectPanel(m_friendHelperActorList);
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: true));
	}

	private void OnCloseBtnClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: false), _1: true, delegate
		{
			Pause();
			if (EventOnClose != null)
			{
				EventOnClose();
			}
		});
	}

	private void OnActorDetailShow(FriendAidCharSimpleInfo _1)
	{
		Debug.Log($"[FriendHelpSel] OnActorDetailShow, {_1 != null}, {_1 != null && _1.CharSimpleInfo != null}");
		if (_1 != null && _1.CharSimpleInfo != null)
		{
			CharacterSinlgeDetailUITask.StartUITask(_1.CharSimpleInfo, null, false);
		}
	}

	private void OnBatchChangeBtnClick(UIControllerBase _1)
	{
		UpdateSelectableCharList(_1: true);
	}

	private void OnFriendHelperSelect(string _1, string _1, bool _1, int _1)
	{
		FriendAidSelectCharacterNetTask friendAidSelectCharacterNetTask = new FriendAidSelectCharacterNetTask(_1, _1, _1, _1);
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
						action(charInsInfo, _1, _1, _1, _1);
						OnCloseBtnClick(null);
					}
				}
				else
				{
					TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024NGb(friendAidSelectCharacterNetTask2.Result));
				}
			}
		};
		friendAidSelectCharacterNetTask.Start();
	}

	private void UpdateSelectableCharList(bool _1)
	{
		m_friendHelperActorList.Clear();
		FriendAidGetCharacterListNetTask friendAidGetCharacterListNetTask = new FriendAidGetCharacterListNetTask(_1);
		friendAidGetCharacterListNetTask.EventOnStop += (Task task) =>
		{
			if (task is FriendAidGetCharacterListNetTask friendAidGetCharacterListNetTask2)
			{
				if (friendAidGetCharacterListNetTask2.Result == 0)
				{
					m_friendHelperActorList.AddRange(m_playerContext.GamePlayer._0024KWd());
					m_mainCtrl.UpdateFriendHelperSelectPanel(m_friendHelperActorList);
				}
				else
				{
					TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024NGb(friendAidGetCharacterListNetTask2.Result));
				}
			}
		};
		friendAidGetCharacterListNetTask.Start();
	}

	private void OnSwitchBtnClick(UIControllerBase _1)
	{
		if (EventOnSwitchButtonClick != null)
		{
			EventOnSwitchButtonClick();
		}
	}
}
