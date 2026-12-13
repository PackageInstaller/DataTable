using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DelegateSlotItemUIController : UIControllerBase
{
	public enum EState
	{
		None = -1,
		Normal,
		Lock,
		Dispatching,
		Complete,
		Wait
	}

	public Action<ILBProcessingDelegateMissionBase> actionOnHandleBackBtnClick;

	public Action<ILBProcessingDelegateMissionBase> actionOnHandleReceiveBtnClick;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./RecallGroup/HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_heroImage;

	[AutoBind("./RecallGroup/TimeValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_leftTimeText;

	[AutoBind("./LockGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_unlockLevelText;

	[AutoBind("./RecallGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_nameText;

	[AutoBind("./RecallGroup", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_backBtn;

	[AutoBind("./HarvestGroup", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_receiveBtn;

	private bool m_isClickable;

	private EState m_state = EState.None;

	private int m_curSec;

	private DateTime m_completeTime;

	private ILBProcessingDelegateMissionBase m_mission;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_backBtn.onClick.AddListener(OnBackBtnClicked);
		m_receiveBtn.onClick.AddListener(OnReceiveBtnClicked);
	}

	public void Init(int _1)
	{
		int num = _1 + 1;
		ConfigDataDelegateMissionSlotInfo configDataDelegateMissionSlotInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionSlotInfo(num);
		if (configDataDelegateMissionSlotInfo != null)
		{
			string format = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Delegate_SlotUnlockLevel);
			m_unlockLevelText.text = string.Format(format, configDataDelegateMissionSlotInfo.Level);
		}
	}

	public void UpdateView(bool _1, ILBProcessingDelegateMissionBase _1, bool _1 = false)
	{
		m_mission = _1;
		EState eState = AnalyzeState(_1, _1);
		SetState(eState, _1);
		UpdateViewInternal(_1);
	}

	public void UpdateView(bool _1, WaitCooperateDelegateMissionInfo _1, bool _1 = false)
	{
		EState eState = ((_1 != null) ? EState.Wait : EState.Normal);
		SetState(eState, _1);
		UpdateViewInternal(_1);
	}

	private void UpdateViewInternal(ILBProcessingDelegateMissionBase _1)
	{
		if (m_state == EState.Dispatching)
		{
			if (_1 != null)
			{
				m_completeTime = _1._0024FlD();
				ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1._0024elD());
				m_nameText.text = ((configDataDelegateMissionInfo != null) ? ConfigDataUtils._0024kGb(configDataDelegateMissionInfo.NameStrKey) : string.Empty);
				UIUtility.SetHeadIcon(m_heroImage, _1._0024ilD());
				UpdateLeftTime();
			}
			else
			{
				m_completeTime = default;
				m_heroImage.sprite = null;
			}
		}
	}

	private void UpdateViewInternal(WaitCooperateDelegateMissionInfo _1)
	{
		if (m_state == EState.Wait)
		{
			if (_1 != null)
			{
				m_completeTime = default;
				ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1.m_id);
				m_nameText.text = ((configDataDelegateMissionInfo != null) ? ConfigDataUtils._0024kGb(configDataDelegateMissionInfo.NameStrKey) : string.Empty);
				UIUtility.SetHeadIcon(m_heroImage, _1.m_characters.GetValueSafely(0, 0));
				UpdateLeftTime();
			}
			else
			{
				m_completeTime = default;
				m_heroImage.sprite = null;
			}
		}
	}

	private void SetState(EState _1, bool _1 = false)
	{
		m_state = _1;
		m_isClickable = false;
		string stateName = GetStateName(_1);
		if (!string.IsNullOrEmpty(stateName))
		{
			m_mainStateCtrl.SetToUIStateExtra(stateName, _1, _1: false, OnAnimFinished);
		}
	}

	private void OnAnimFinished(bool _1)
	{
		if (!_1)
		{
			m_isClickable = true;
		}
	}

	private void OnBackBtnClicked()
	{
		if (actionOnHandleBackBtnClick != null)
		{
			actionOnHandleBackBtnClick(m_mission);
		}
	}

	private void OnReceiveBtnClicked()
	{
		if (actionOnHandleReceiveBtnClick != null)
		{
			actionOnHandleReceiveBtnClick(m_mission);
		}
	}

	private EState AnalyzeState(bool _1, ILBProcessingDelegateMissionBase _1)
	{
		if (_1)
		{
			return EState.Lock;
		}
		if (_1 == null)
		{
			return EState.Normal;
		}
		if (_1._0024HlD())
		{
			return EState.Complete;
		}
		return EState.Dispatching;
	}

	private string GetStateName(EState _1)
	{
		return _1 switch
		{
			EState.Normal => "Dispatch", 
			EState.Lock => "Lock", 
			EState.Dispatching => "Recall", 
			EState.Complete => "Harvest", 
			EState.Wait => "ZhuzhenWaiting", 
			_ => string.Empty, 
		};
	}

	private void Update()
	{
		if (m_state == EState.Dispatching)
		{
			UpdateLeftTime();
		}
	}

	private void UpdateLeftTime()
	{
		if (m_state == EState.Wait)
		{
			m_leftTimeText.text = string.Empty;
		}
		else
		{
			DelegateUIUtility.RefreshMissionLeftTimeText(m_leftTimeText, m_completeTime, ref m_curSec);
		}
	}
}
