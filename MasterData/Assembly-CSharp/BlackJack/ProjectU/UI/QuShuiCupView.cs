using System;
using System.Collections;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class QuShuiCupView : UIControllerBase
{
	public enum GetRewardState
	{
		DisableGet,
		EnableGet,
		AlreadyGot
	}

	public static int GlobalFloatAnimIndex;

	public IEnumerator m_doPlayFloatAnim;

	public GetRewardState m_rewardState;

	public CommonItemIconUIController m_itemCtrl;

	public float m_innerY;

	public ConfigDataMissionInfo m_missionCfg;

	public int m_missionId;

	public int m_dataIndex;

	public int m_floatAnimIndex;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnCup;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_innerRectTrans;

	[AutoBind("./Detail/Dummy", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_dummyPoint;

	[AutoBind("./Detail/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtNum;

	[Header("悬浮动画时长(秒)")]
	public float FloatAnimDuration = 2f;

	[Header("悬浮动画Y偏移量(>0)")]
	public float FloatAnimOffsetY = 10f;

	[Header("悬浮动画单个延迟(秒)")]
	public float FloatAnimSingleDelay = 0.7f;

	[Header("悬浮动画是否预计算进度而不等待")]
	public bool FloatAnimPreCalculateProgress = true;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitViews();
	}

	public void InitViews()
	{
		string n = "ItemCtrl";
		Transform transform = m_dummyPoint.Find(n);
		if ((bool)transform)
		{
			m_itemCtrl = transform.GetComponent<CommonItemIconUIController>();
		}
		if (!m_itemCtrl)
		{
			m_itemCtrl = CommonItemIconUIController.CreateItemIcon(m_dummyPoint, null);
			m_itemCtrl.name = n;
		}
		m_itemCtrl.Init();
		SetClickListener(null);
	}

	public QuShuiCupView SetActive(bool _1)
	{
		if (!_1)
		{
			StopFloatAnim();
		}
		gameObject.SetActiveSafely(_1);
		return this;
	}

	public QuShuiCupView SetInnerPosY(float _1)
	{
		m_innerY = _1;
		m_innerRectTrans.SetAnchoredPositionY(_1);
		return this;
	}

	public void RecoverInnerPosY()
	{
		m_innerRectTrans.SetAnchoredPositionY(m_innerY);
	}

	public QuShuiCupView SetFloatAnimIndex(int _1)
	{
		m_floatAnimIndex = _1;
		return this;
	}

	public QuShuiCupView SetClickListener(Action<UIControllerBase> _1)
	{
		SetButtonClickListener("m_btnCup", _1);
		if ((bool)m_itemCtrl && (bool)m_itemCtrl.ScrollItemCtrl)
		{
			if (_1 == null)
			{
				m_itemCtrl.RegisterItemClickEvent(null);
			}
			else
			{
				m_itemCtrl.RegisterItemClickEvent(delegate
				{
					_1(this);
				});
			}
		}
		return this;
	}

	public void Refresh(int _1, ConfigDataMissionInfo _1)
	{
		m_dataIndex = _1;
		m_missionCfg = _1;
		m_missionId = _1.ID;
		int num = (_1.CompleteCondList.IsIndexValid(0) ? _1.CompleteCondList.get_Item(0).P2 : 0);
		m_txtNum.SetTextSafely(num);
		CommonLogicUtil.ConvertDropIdToBagItemBase(_1.DropReward, out var _2);
		if (_2.IsIndexValid(0))
		{
			m_itemCtrl.SetItemInfo(_2.get_Item(0));
			m_itemCtrl.SetActiveSafely(_1: true);
		}
		else
		{
			m_itemCtrl.SetActiveSafely(_1: false);
		}
		GetRewardState getRewardStyle = GetRewardState.DisableGet;
		ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = GameStaticVar.gamePlayer._0024URD(m_missionId);
		if (iLBGamePlayerProcessingMissionBase != null && iLBGamePlayerProcessingMissionBase._0024hBe())
		{
			getRewardStyle = GetRewardState.EnableGet;
		}
		else if (GameStaticVar.gamePlayer._0024ZRD(m_missionId))
		{
			getRewardStyle = GetRewardState.AlreadyGot;
		}
		SetGetRewardStyle(getRewardStyle);
	}

	public void SetGetRewardStyle(GetRewardState _1)
	{
		m_rewardState = _1;
		switch (_1)
		{
		case GetRewardState.DisableGet:
			m_stateCtrl.SetToUIStateExtra("Lock");
			m_itemCtrl.ShowNorState();
			break;
		case GetRewardState.EnableGet:
			m_stateCtrl.SetToUIStateExtra("Available");
			m_itemCtrl.ShowNorState();
			break;
		case GetRewardState.AlreadyGot:
			m_stateCtrl.SetToUIStateExtra("Unlock");
			m_itemCtrl.ShowTakenState();
			break;
		}
		TryPlayFloatAnim();
	}

	public void TryPlayFloatAnim()
	{
		if (IsInFloatAnimCondition())
		{
			GlobalFloatAnimIndex++;
			SetFloatAnimIndex(GlobalFloatAnimIndex);
			PlayFloatAnim();
		}
		else
		{
			SetFloatAnimIndex(0);
			StopFloatAnim();
		}
	}

	public bool IsInFloatAnimCondition()
	{
		if (m_rewardState != GetRewardState.EnableGet)
		{
			return m_rewardState == GetRewardState.AlreadyGot;
		}
		return true;
	}

	public void StopFloatAnim()
	{
		if (m_doPlayFloatAnim != null)
		{
			StopCoroutine(m_doPlayFloatAnim);
		}
		m_doPlayFloatAnim = null;
		RecoverInnerPosY();
	}

	public void PlayFloatAnim()
	{
		StopFloatAnim();
		m_doPlayFloatAnim = DoPlayFloatAnim();
		StartCoroutine(m_doPlayFloatAnim);
	}

	public IEnumerator DoPlayFloatAnim()
	{
		float lowerY = m_innerRectTrans.anchoredPosition.y;
		float higherY = m_innerRectTrans.anchoredPosition.y + FloatAnimOffsetY;
		float p = 0f;
		float spd = 1f / FloatAnimDuration;
		float floatAnimDelay = GetFloatAnimDelay();
		if (floatAnimDelay > 0f)
		{
			if (FloatAnimPreCalculateProgress)
			{
				p += spd * floatAnimDelay;
				p %= 2f;
			}
			else
			{
				yield return new WaitForSeconds(floatAnimDelay);
			}
		}
		while (true)
		{
			if (p < 2f)
			{
				p += spd * Time.deltaTime;
				float num = ((!(p < 1f)) ? Mathf.Lerp(higherY, lowerY, p - 1f) : Mathf.Lerp(lowerY, higherY, p));
				m_innerRectTrans.SetAnchoredPositionY(num);
				yield return null;
			}
			else
			{
				p = 0f;
			}
		}
	}

	public float GetFloatAnimDelay()
	{
		return FloatAnimSingleDelay * (float)m_floatAnimIndex;
	}
}
