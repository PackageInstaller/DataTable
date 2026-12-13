using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SBSectPVPMatchUIController : UIControllerBase
{
	public Action<bool> ActionOnConfirm;

	public Action ActionOnTimeOut;

	private int matchConfirmTotalSec;

	private DateTime m_matchEndTime;

	private DefenderUICtrl m_defenderUICtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./Root/CloudGroup/RightBottomGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_enterBtn;

	[AutoBind("./Root/CloudGroup/LeftBottomGroup/GiveUpButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_exitBtn;

	[AutoBind("./Root/CenterProgressGroup/ProgressBarGroup/FillImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_timeOutProgressImg;

	[AutoBind("./Root/CenterProgressGroup/CountDownText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeOutText;

	[AutoBind("./Root/CloudGroup/RightTopGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_userInfoObj;

	[AutoBind("./Root/HeroSpineDummy", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActorWrap m_heroSpineWrap;

	private string TimeOutText
	{
		get
		{
			DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
			string arg = UIUtility.TimeSpanToStringMS(m_matchEndTime - currServerTime);
			return string.Format(StringTableId.StringTableId_SBSectBattleInvalidTimeTip.GetString(), arg);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_defenderUICtrl = GameObjectUtility.AddControllerToGameObject<DefenderUICtrl>(m_userInfoObj);
		m_enterBtn.AddClickListener(OnEnterBtnClick);
		m_exitBtn.AddClickListener(OnExitBtnClick);
		ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_SBSectMatchConfirmSec;
		matchConfirmTotalSec = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
		if (m_heroSpineWrap != null)
		{
			FlatActor componentInChildren = m_heroSpineWrap.transform.GetComponentInChildren<FlatActor>();
			if (componentInChildren != null)
			{
				m_heroSpineWrap.Init(componentInChildren);
			}
		}
	}

	public void ShowUI(long _1, SBSectMatchUserSummary _1)
	{
		if (_1 == null)
		{
			Debug.LogError("defensePlayer == null");
			return;
		}
		if (m_heroSpineWrap != null)
		{
			if (_1.DefencePlayerInfo.ChiefSkinId != 0)
			{
				m_heroSpineWrap.SetCharacterActor(_1.DefencePlayerInfo.ChiefId, _1.DefencePlayerInfo.ChiefSkinId, EFlatActorRootType.ActorSkin);
			}
			else if (_1.DefencePlayerInfo.ChiefId != 0)
			{
				m_heroSpineWrap.SetActor(_1.DefencePlayerInfo.ChiefId, EFlatActorRootType.ActorSkin);
			}
			else
			{
				ConfigDataCharacterShowInfo characterShowInfoByHeadIcon = UIUtility.GetCharacterShowInfoByHeadIcon(_1.DefencePlayerSummaryInfo.HeadIcon, _1.DefencePlayerSummaryInfo.BattleShowIcon);
				m_heroSpineWrap.SetActor(characterShowInfoByHeadIcon.OwnerCharId, EFlatActorRootType.ActorSkin);
			}
		}
		m_matchEndTime = new DateTime(_1);
		m_defenderUICtrl.UpdateDefenderUI(_1);
		m_mainState.SetToUIStateExtra("Show");
	}

	public void CloseUI(Action _1 = null)
	{
		m_mainState.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			if (_1 != null)
			{
				_1();
			}
		});
	}

	private void OnEnterBtnClick()
	{
		if (ActionOnConfirm != null)
		{
			ActionOnConfirm(obj: true);
		}
	}

	private void OnExitBtnClick()
	{
		if (ActionOnConfirm != null)
		{
			ActionOnConfirm(obj: false);
		}
	}

	private void Update()
	{
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		if (currServerTime <= m_matchEndTime)
		{
			m_timeOutProgressImg.fillAmount = (float)(m_matchEndTime - currServerTime).TotalSeconds / (float)matchConfirmTotalSec;
			m_timeOutText.SetTextSafely(TimeOutText);
		}
		else if (ActionOnTimeOut != null)
		{
			Action actionOnTimeOut = ActionOnTimeOut;
			ActionOnTimeOut = null;
			actionOnTimeOut();
		}
	}
}
