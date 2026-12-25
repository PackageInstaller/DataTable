using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleCtriditionalStyleUICtrl : UIControllerBase
{
	private int m_lastLv = int.MinValue;

	private Action m_effectEndAction;

	private bool m_isUpgrade;

	private Queue<SplineEffectPlayer> m_effectPlayers = new Queue<SplineEffectPlayer>();

	private int m_curActionTotalScore;

	[AutoBind("./BoCi/ValueText1", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_waveTxt;

	[AutoBind("./BoCi/ValueText2", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_scoreTxt;

	[AutoBind("./DengJiButton/DengjiText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_lvTxt;

	[AutoBind("./DengJiButton/WaiQuanImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image lvProgress;

	[AutoBind("./DengJiButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_dengJiButton;

	[AutoBind("./DengJiButton", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_dengJiUIState;

	[AutoBind("./FXGroup/MovingGlowState", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_effectPrefab;

	[AutoBind("./FXGroup/MovingGlowState/ControlPoints", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_controlPoints;

	[AutoBind("./TextGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_textStateCtrl;

	[AutoBind("./TextGroup/Text", AutoBindAttribute.InitState.Inactive, false)]
	private Text m_deltaText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_dengJiButton.onClick.AddListener(OnCtriditionalBtnClick);
		m_curActionTotalScore = 0;
		m_scoreTxt.SetTextSafely(0);
		m_textStateCtrl.SetToUIStateExtra("Close", p2: true);
	}

	public void UpdateView(bool p1 = false)
	{
		BattleBase mainBattle = Singleton<BattleManager>.Instance.mainBattle;
		int num = mainBattle._0024gFd();
		ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleExploerLevelUpInfo(num);
		ConfigDataCTriditionalStyleExploerLevelUpInfo configDataCTriditionalStyleExploerLevelUpInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleExploerLevelUpInfo(num + 1);
		if (num != m_lastLv)
		{
			m_lastLv = num;
			m_lvTxt.text = num.ToString();
		}
		int num2 = mainBattle._0024GFd();
		int num3 = configDataCTriditionalStyleExploerLevelUpInfo?.Exp ?? 0;
		lvProgress.fillAmount = ((num3 == 0) ? 1f : ((float)num2 / (float)num3));
		m_waveTxt.SetTextSafely(mainBattle._0024HFd());
		if (p1)
		{
			m_scoreTxt.SetTextSafely(mainBattle._0024hFd());
			m_textStateCtrl.SetToUIStateExtra("Close");
			m_deltaText.SetActiveSafely(p2: false);
			m_curActionTotalScore = 0;
		}
	}

	public void PlayExpAni(ActionProcessGetKillExp p1, Action p2)
	{
		if (p1 != null && p1.m_exp != 0)
		{
			if (m_effectEndAction != null)
			{
				m_effectEndAction();
			}
			m_isUpgrade = p1.m_isUpgrade;
			m_effectEndAction = p2;
			AdjustEffectPos(p1.m_location);
			m_dengJiUIState.SetToUIStateExtra("LoopFX");
			SplineEffectPlayer component = GameObjectUtility.CloneGameObject(m_effectPrefab, m_effectPrefab.transform.parent).GetComponent<SplineEffectPlayer>();
			if (!(component == null))
			{
				component._0024Wqb(PlayEffectEnd, p2: true);
				m_effectPlayers.Enqueue(component);
			}
		}
	}

	private void PlayEffectEnd()
	{
		if (m_isUpgrade)
		{
			m_dengJiUIState.SetToUIStateExtra("Upgrade");
			if (m_effectEndAction != null)
			{
				m_effectEndAction();
			}
		}
		else
		{
			m_dengJiUIState.SetToUIStateExtra("Normal");
			if (m_effectEndAction != null)
			{
				m_effectEndAction();
			}
		}
		if (m_effectPlayers.Count > 0)
		{
			UnityEngine.Object.DestroyImmediate(m_effectPlayers.Dequeue().gameObject);
		}
	}

	private void AdjustEffectPos(Grid2D? p1)
	{
		if (!p1.HasValue)
		{
			return;
		}
		Vector3 posFollowGrid2D = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(p1.Value);
		Camera mainCamera = MonoSingleton<BattleSceneCameraManager>.Instance.MainCamera;
		if (mainCamera == null)
		{
			return;
		}
		Vector3 position = mainCamera.WorldToViewportPoint(posFollowGrid2D + new Vector3(0f, 0.5f, 0f));
		Canvas componentInParent = GetComponentInParent<Canvas>();
		if (componentInParent == null)
		{
			return;
		}
		position.z = componentInParent.GetComponent<RectTransform>().anchoredPosition3D.z;
		Vector3 position2 = gameObject.GetComponentInParent<Camera>().ViewportToWorldPoint(position);
		int childCount = m_controlPoints.childCount;
		if (childCount > 1)
		{
			m_controlPoints.GetChild(0).transform.position = position2;
			Vector2 anchoredPosition = (m_controlPoints.GetChild(0).transform as RectTransform).anchoredPosition;
			Vector2 anchoredPosition2 = (m_controlPoints.GetChild(childCount - 1).transform as RectTransform).anchoredPosition;
			float num = (anchoredPosition.x - anchoredPosition2.x) / (float)(childCount - 1);
			for (int i = 1; i < childCount - 1; i++)
			{
				RectTransform obj = m_controlPoints.GetChild(i) as RectTransform;
				Vector3 position3 = obj.position;
				position3.x = anchoredPosition.x - num;
				obj.anchoredPosition = position3;
			}
		}
	}

	public void PlayScoreAni(ActionProcessGetKillExp p1)
	{
		if (p1 != null && p1.m_score != 0)
		{
			m_curActionTotalScore += p1.m_score;
			m_textStateCtrl.SetToUIStateExtra("Show");
			m_deltaText.SetActiveSafely(p2: true);
			m_deltaText.SetTextSafely("+" + m_curActionTotalScore);
		}
	}

	private void OnCtriditionalBtnClick()
	{
		BattleCTriditionalStyleBufBagUITask.StartTask(null);
	}
}
