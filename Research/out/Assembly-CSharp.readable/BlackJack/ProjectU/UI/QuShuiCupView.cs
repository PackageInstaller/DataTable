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

	public QuShuiCupView SetActive(bool p1)
	{
		if (!p1)
		{
			StopFloatAnim();
		}
		gameObject.SetActiveSafely(p1);
		return this;
	}

	public QuShuiCupView SetInnerPosY(float p1)
	{
		m_innerY = p1;
		m_innerRectTrans.SetAnchoredPositionY(p1);
		return this;
	}

	public void RecoverInnerPosY()
	{
		m_innerRectTrans.SetAnchoredPositionY(m_innerY);
	}

	public QuShuiCupView SetFloatAnimIndex(int p1)
	{
		m_floatAnimIndex = p1;
		return this;
	}

	public QuShuiCupView SetClickListener(Action<UIControllerBase> p1)
	{
		SetButtonClickListener("m_btnCup", p1);
		if ((bool)m_itemCtrl && (bool)m_itemCtrl.ScrollItemCtrl)
		{
			if (p1 == null)
			{
				m_itemCtrl.RegisterItemClickEvent(null);
			}
			else
			{
				m_itemCtrl.RegisterItemClickEvent((UIControllerBase uIControllerBase) =>
				{
					p1(this);
				});
			}
		}
		return this;
	}

	public void Refresh(int p1, ConfigDataMissionInfo p2)
	{
		m_dataIndex = p1;
		m_missionCfg = p2;
		m_missionId = p2.ID;
		int p3 = (p2.CompleteCondList.IsIndexValid(0) ? p2.CompleteCondList.get_Item(0).P2 : 0);
		m_txtNum.SetTextSafely(p3);
		CommonLogicUtil.ConvertDropIdToBagItemBase(p2.DropReward, out var p4);
		if (p4.IsIndexValid(0))
		{
			m_itemCtrl.SetItemInfo(p4.get_Item(0));
			m_itemCtrl.SetActiveSafely(p2: true);
		}
		else
		{
			m_itemCtrl.SetActiveSafely(p2: false);
		}
		GetRewardState getRewardStyle = GetRewardState.DisableGet;
		ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = GameStaticVar.gamePlayer._0024oyD(m_missionId);
		if (iLBGamePlayerProcessingMissionBase != null && iLBGamePlayerProcessingMissionBase._0024ije())
		{
			getRewardStyle = GetRewardState.EnableGet;
		}
		else if (GameStaticVar.gamePlayer._0024tyD(m_missionId))
		{
			getRewardStyle = GetRewardState.AlreadyGot;
		}
		SetGetRewardStyle(getRewardStyle);
	}

	public void SetGetRewardStyle(GetRewardState p1)
	{
		m_rewardState = p1;
		switch (p1)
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
				MonoExtension.SetAnchoredPositionY(p2: (!(p < 1f)) ? Mathf.Lerp(higherY, lowerY, p - 1f) : Mathf.Lerp(lowerY, higherY, p), p1: m_innerRectTrans);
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
