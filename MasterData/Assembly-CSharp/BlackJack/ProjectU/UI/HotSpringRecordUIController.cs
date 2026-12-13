using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HotSpringRecordUIController : UIControllerBase
{
	private HotSpringRoleInfo m_roleInfo;

	private GameObject m_spineGO;

	private List<GameObject> m_spineList = new List<GameObject>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIStateController;

	[AutoBind("./Root/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	[AutoBind("./Root/BGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeBGButton;

	[AutoBind("./Root/ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeBGButton1;

	[AutoBind("./Root/HeroDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroDummy;

	[AutoBind("./Root/RightRecordPanel/DetailGroup/Group1/TimesGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_meetTimesText;

	[AutoBind("./Root/RightRecordPanel/DetailGroup/Group2/TimesGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_wishCompleteTimesText;

	[FormerlySerializedAs("m_heardCollectCountText")]
	[AutoBind("./Root/RightRecordPanel/DetailGroup/Group3/TimesGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_heartCollectCountText;

	[AutoBind("./Root/RightRecordPanel/DetailGroup/Group4/TimesGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_limitWishCompleteTimesText;

	[AutoBind("./Root/RightRecordPanel/ProgressGroup/Progressbar/Bar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_progressBarImage;

	[AutoBind("./Root/RightRecordPanel/ProgressGroup/Heart/ProgressImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_progressHeartImage;

	[AutoBind("./Root/RightRecordPanel/ProgressGroup/Heart/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_progressText;

	[AutoBind("./Root/RightRecordPanel/ProgressGroup/Box1", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_box1Button;

	[AutoBind("./Root/RightRecordPanel/ProgressGroup/Box1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_box1UIStateCtrl;

	[AutoBind("./Root/RightRecordPanel/ProgressGroup/Box1/AmountGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_box1Text;

	[AutoBind("./Root/RightRecordPanel/ProgressGroup/Box1/RedPoint", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_box1RedMarkGO;

	[AutoBind("./Root/RightRecordPanel/ProgressGroup/Box2", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_box2Button;

	[AutoBind("./Root/RightRecordPanel/ProgressGroup/Box2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_box2UIStateCtrl;

	[AutoBind("./Root/RightRecordPanel/ProgressGroup/Box2/AmountGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_box2Text;

	[AutoBind("./Root/RightRecordPanel/ProgressGroup/Box2/RedPoint", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_box2RedMarkGO;

	[AutoBind("./Root/RightRecordPanel/ProgressGroup/Box3", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_box3Button;

	[AutoBind("./Root/RightRecordPanel/ProgressGroup/Box3", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_box3UIStateCtrl;

	[AutoBind("./Root/RightRecordPanel/ProgressGroup/Box3/AmountGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_box3Text;

	[AutoBind("./Root/RightRecordPanel/ProgressGroup/Box3/RedPoint", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_box3RedMarkGO;

	[AutoBind("./Root/HeroDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_spineRoot;

	public event Action<int, int> EventOnRewardBoxClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_box1UIStateCtrl.SetToUIStateExtra("Empty", true);
		m_box2UIStateCtrl.SetToUIStateExtra("Empty", true);
		SetButtonClickListener("m_box1Button", OnRewardBox1Click);
		SetButtonClickListener("m_box2Button", OnRewardBox2Click);
		SetButtonClickListener("m_box3Button", OnRewardBox3Click);
	}

	public override void Clear()
	{
		base.Clear();
		foreach (GameObject spine in m_spineList)
		{
			UnityEngine.Object.Destroy(spine);
		}
		m_spineList.Clear();
	}

	public UIProcess CreateUIProcess(bool _1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainUIStateController, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(HotSpringRoleInfo _1)
	{
		if (_1 == null)
		{
			Debug.LogError("HotSpringRecordUIController.UpdateView HotSpringRoleInfo is null");
			return;
		}
		m_roleInfo = _1;
		UpdateInfo();
		UpdateRoleSpine();
		UpdateBox();
	}

	public void UpdateRedPoint()
	{
		UpdateBox();
	}

	private void UpdateInfo()
	{
		m_meetTimesText.text = m_roleInfo.MeetCount.ToString();
		m_wishCompleteTimesText.text = m_roleInfo.FinishWishCount.ToString();
		m_heartCollectCountText.text = m_roleInfo.HeartCount.ToString();
		m_limitWishCompleteTimesText.text = m_roleInfo.FinishTimeLimitWishCount.ToString();
		ConfigDataHotSpringGameInfo configDataHotSpringGameInfo = GameStaticVar.gamePlayer._0024BxD();
		if (configDataHotSpringGameInfo != null)
		{
			int maxFeeling = configDataHotSpringGameInfo.MaxFeeling;
			int num = Math.Min(m_roleInfo.Feeling, maxFeeling);
			m_progressText.text = num.ToString();
			float fillAmount = (float)num / (float)maxFeeling;
			m_progressHeartImage.fillAmount = fillAmount;
		}
	}

	private void UpdateBox()
	{
		int roleId = m_roleInfo.RoleId;
		RepeatedField<IntPair> feelingRewards = ConfigDataLoader.Instance.GetConfigDataHotSpringRoleInfo(roleId).FeelingRewards;
		if (!feelingRewards.IsNullOrEmpty())
		{
			m_box1Text.text = feelingRewards.get_Item(0).Key.ToString();
			m_box2Text.text = feelingRewards.get_Item(1).Key.ToString();
			m_box3Text.text = feelingRewards.get_Item(2).Key.ToString();
			int key = feelingRewards.get_Item(2).Key;
			float fillAmount = (float)m_roleInfo.Feeling / (float)key;
			m_progressBarImage.fillAmount = fillAmount;
		}
		m_box1UIStateCtrl.SetToUIStateExtra("Normal", true);
		m_box2UIStateCtrl.SetToUIStateExtra("Normal", true);
		if ((bool)m_box3UIStateCtrl)
		{
			m_box3UIStateCtrl.SetToUIStateExtra("Normal", true);
		}
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer._0024DxD(roleId, 0, out var ))
		{
			m_box1RedMarkGO.SetActiveSafely(_1: true);
		}
		else
		{
			if ( == 15061)
			{
				m_box1UIStateCtrl.SetToUIStateExtra("IsGet", true);
			}
			m_box1RedMarkGO.SetActiveSafely(_1: false);
		}
		if (gamePlayer._0024DxD(roleId, 1, out ))
		{
			m_box2RedMarkGO.SetActiveSafely(_1: true);
		}
		else
		{
			if ( == 15061)
			{
				m_box2UIStateCtrl.SetToUIStateExtra("IsGet", true);
			}
			m_box2RedMarkGO.SetActiveSafely(_1: false);
		}
		if (gamePlayer._0024DxD(roleId, 2, out ))
		{
			m_box3RedMarkGO.SetActiveSafely(_1: true);
			return;
		}
		if ( == 15061 && (bool)m_box3UIStateCtrl)
		{
			m_box3UIStateCtrl.SetToUIStateExtra("IsGet", true);
		}
		m_box3RedMarkGO.SetActiveSafely(_1: false);
	}

	private void UpdateRoleSpine()
	{
		ConfigDataHotSpringRoleInfo configDataHotSpringRoleInfo = ConfigDataLoader.Instance.GetConfigDataHotSpringRoleInfo(m_roleInfo.RoleId);
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataHotSpringRoleInfo.RoleShowInfoID).Spine);
		if (asset != null)
		{
			if ((bool)m_spineGO)
			{
				m_spineGO.SetActiveSafely(_1: false);
			}
			GameObject gameObject = UnityEngine.Object.Instantiate(asset, m_spineRoot.transform);
			gameObject.SetActiveSafely(_1: true);
			Vector3 displayPivot = gameObject.GetComponent<SpineActor>().displayPivot;
			gameObject.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f - displayPivot.x, 0f - displayPivot.y);
			m_spineGO = gameObject;
			m_spineList.Add(gameObject);
		}
	}

	private bool CanGetReward(int _1)
	{
		bool result = GameStaticVar.gamePlayer._0024DxD(m_roleInfo.RoleId, _1, out var _2);
		if (_2 == 15050)
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
		}
		return result;
	}

	private void OnRewardBox1Click(UIControllerBase _1)
	{
		if (CanGetReward(0) && EventOnRewardBoxClick != null)
		{
			EventOnRewardBoxClick(m_roleInfo.RoleId, 0);
		}
	}

	private void OnRewardBox2Click(UIControllerBase _1)
	{
		if (CanGetReward(1) && EventOnRewardBoxClick != null)
		{
			EventOnRewardBoxClick(m_roleInfo.RoleId, 1);
		}
	}

	private void OnRewardBox3Click(UIControllerBase _1)
	{
		if (CanGetReward(2) && EventOnRewardBoxClick != null)
		{
			EventOnRewardBoxClick(m_roleInfo.RoleId, 2);
		}
	}
}
