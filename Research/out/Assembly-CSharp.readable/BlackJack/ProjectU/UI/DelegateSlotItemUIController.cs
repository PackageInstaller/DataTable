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

	public void Init(int p1)
	{
		int p2 = p1 + 1;
		ConfigDataDelegateMissionSlotInfo configDataDelegateMissionSlotInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionSlotInfo(p2);
		if (configDataDelegateMissionSlotInfo != null)
		{
			string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_Delegate_SlotUnlockLevel);
			m_unlockLevelText.text = string.Format(format, configDataDelegateMissionSlotInfo.Level);
		}
	}

	public void UpdateView(bool p1, ILBProcessingDelegateMissionBase p2, bool p3 = false)
	{
		m_mission = p2;
		EState p4 = AnalyzeState(p1, p2);
		SetState(p4, p3);
		UpdateViewInternal(p2);
	}

	public void UpdateView(bool p1, WaitCooperateDelegateMissionInfo p2, bool p3 = false)
	{
		EState p4 = ((p2 != null) ? EState.Wait : EState.Normal);
		SetState(p4, p3);
		UpdateViewInternal(p2);
	}

	private void UpdateViewInternal(ILBProcessingDelegateMissionBase p1)
	{
		if (m_state == EState.Dispatching)
		{
			if (p1 != null)
			{
				m_completeTime = p1._0024XrD();
				ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(p1._0024wrD());
				m_nameText.text = ((configDataDelegateMissionInfo != null) ? ConfigDataUtils._0024Shb(configDataDelegateMissionInfo.NameStrKey) : string.Empty);
				UIUtility.SetHeadIcon(m_heroImage, p1._0024aRD());
				UpdateLeftTime();
			}
			else
			{
				m_completeTime = default;
				m_heroImage.sprite = null;
			}
		}
	}

	private void UpdateViewInternal(WaitCooperateDelegateMissionInfo p1)
	{
		if (m_state == EState.Wait)
		{
			if (p1 != null)
			{
				m_completeTime = default;
				ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(p1.m_id);
				m_nameText.text = ((configDataDelegateMissionInfo != null) ? ConfigDataUtils._0024Shb(configDataDelegateMissionInfo.NameStrKey) : string.Empty);
				UIUtility.SetHeadIcon(m_heroImage, p1.m_characters.GetValueSafely(0, 0));
				UpdateLeftTime();
			}
			else
			{
				m_completeTime = default;
				m_heroImage.sprite = null;
			}
		}
	}

	private void SetState(EState p1, bool p2 = false)
	{
		m_state = p1;
		m_isClickable = false;
		string stateName = GetStateName(p1);
		if (!string.IsNullOrEmpty(stateName))
		{
			m_mainStateCtrl.SetToUIStateExtra(stateName, p2, p3: false, OnAnimFinished);
		}
	}

	private void OnAnimFinished(bool p1)
	{
		if (!p1)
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

	private EState AnalyzeState(bool p1, ILBProcessingDelegateMissionBase p2)
	{
		if (p1)
		{
			return EState.Lock;
		}
		if (p2 == null)
		{
			return EState.Normal;
		}
		if (p2._0024ZrD())
		{
			return EState.Complete;
		}
		return EState.Dispatching;
	}

	private string GetStateName(EState p1)
	{
		return p1 switch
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
