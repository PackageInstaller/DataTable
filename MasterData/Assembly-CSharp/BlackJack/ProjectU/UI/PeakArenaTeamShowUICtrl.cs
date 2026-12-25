using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PeakArenaTeamShowUICtrl : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainState;

	[AutoBind("./Detail/ItemHub/Item", AutoBindAttribute.InitState.Inactive, false)]
	private GameObject m_itemTemplate;

	[AutoBind("./Detail/RankGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_rankGroup;

	[AutoBind("./Detail/RankGroup/ArenaLvGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_levelRoot;

	[AutoBind("./Detail/RankGroup/ArenaLvGroup/LevelGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_scrollRoot;

	[AutoBind("./Detail/RankGroup/ArenaLvGroup/DeclineFx", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_levelDownState;

	[AutoBind("./Detail/RankGroup/ArenaLvGroup/TextGroup/PortectText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_portectText;

	[AutoBind("./Detail/RankGroup/ArenaLvGroup/TextGroup/PortectText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_extraScoreText;

	[AutoBind("./Detail/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_returnButton;

	[AutoBind("./Detail/DetailedBuuton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_detailButton;

	[AutoBind("./Detail/RoundGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_roundGroup;

	[AutoBind("./Detail/RoundGroup/Round1", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_round1State;

	[AutoBind("./Detail/RoundGroup/Round2", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_round2State;

	[AutoBind("./Detail/CountdownGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_countdownGroup;

	[AutoBind("./Detail/CountdownGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_countDownText;

	private const int MaxItemCount = 5;

	private const float HubTopPadding = 40f;

	private BattleResultDataCollection m_collection;

	private readonly List<PeakArenaTeamMemberUICtrl> m_itemList = new List<PeakArenaTeamMemberUICtrl>();

	private BattleResultPeakArenaHotScrollUIController m_scrollCtrl;

	private BattleResultPeakArenaLevelUIController m_levelCtrl;

	private bool m_isScrolling;

	private List<Transform> m_hubTransforms;

	private Canvas m_canvas;

	private Camera m_sceneCamera;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		for (int i = 0; i < 5; i++)
		{
			GameObject p = GameObjectInstanteUtil.Instantiate(m_itemTemplate, m_itemTemplate.transform.parent);
			p.SetActiveSafely(p2: false);
			PeakArenaTeamMemberUICtrl item = p.AddPrefabController<PeakArenaTeamMemberUICtrl>();
			m_itemList.Add(item);
		}
		m_levelCtrl = GameObjectUtility.AddControllerToGameObject<BattleResultPeakArenaLevelUIController>(m_levelRoot);
		m_levelCtrl.actionOnEnd = OnLevelCtrlEnd;
		m_levelCtrl.actionOnGradeChange = OnGradeChange;
		m_scrollCtrl = GameObjectUtility.AddControllerToGameObject<BattleResultPeakArenaHotScrollUIController>(m_scrollRoot);
		m_scrollCtrl.actionOnLevelUp = OnScrollCtrlLevelUp;
		m_scrollCtrl.actionOnEnd = OnScrollCtrlEnd;
	}

	public UIProcess CreateUIProcess(bool p1, bool p2)
	{
		CommonUIStateController mainState = m_mainState;
		string p3;
		if (p1)
		{
			p3 = (p2 ? "Win" : "Lose");
		}
		else
		{
			p3 = (p2 ? "WinClose" : "LoseClose");
		}
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(mainState, p3);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void ShowEnd()
	{
		Debug.Log($"peakArenaWinData {m_collection.peakArenaResultFeatureData.peakArenaWinGrade}, {m_collection.peakArenaResultFeatureData.peakArenaWinStar}, {m_collection.peakArenaResultFeatureData.curPeakArenaScore}");
		m_levelCtrl.Play(m_collection.peakArenaResultFeatureData.peakArenaWinGrade, m_collection.peakArenaResultFeatureData.peakArenaWinStar, m_collection.peakArenaResultFeatureData.curPeakArenaScore);
		SetHubItemsActive();
		UpdateHubPositions();
	}

	public void UpdateView(BattleResultDataCollection p1)
	{
		m_collection = p1;
		if (p1 != null)
		{
			BattleResultDataCollection.PeakArenaResultFeatureData peakArenaResultFeatureData = p1.peakArenaResultFeatureData;
			List<PeakArenaTeamCharInfo> peakArenaTeamDisplayActors = peakArenaResultFeatureData.peakArenaTeamDisplayActors;
			PeakArenaMvpInfo peakArenaMvpInfo = peakArenaResultFeatureData.peakArenaMvpInfo;
			for (int i = 0; i < m_itemList.Count; i++)
			{
				PeakArenaTeamCharInfo p2 = ((i < peakArenaTeamDisplayActors.Count) ? peakArenaTeamDisplayActors.get_Item(i) : null);
				m_itemList.get_Item(i).UpdateView(p2, peakArenaMvpInfo);
			}
			RefreshRankInfo(p1);
			RefreshBo3Info(p1);
		}
	}

	public void SetReturnButtonInteractable(bool p1)
	{
		m_returnButton.interactable = p1;
	}

	public void SetHubTransforms(List<Transform> p1, Camera p2)
	{
		m_hubTransforms = p1;
		m_sceneCamera = p2;
	}

	public void StartBo3CountDown(int p1)
	{
		m_countdownGroup.SetActiveSafely(p2: true);
		UpdateBo3CountDown(p1);
	}

	public void UpdateBo3CountDown(int p1)
	{
		p1 = Mathf.Max(0, p1);
		string arg = $"{p1}{StringTableId.StringTableId_Time_Second.GetString()}";
		arg = string.Format(StringTableId.StringTableId_OperationalActivityRemainTime.GetString(), arg);
		m_countDownText.SetTextSafely(arg);
		if (p1 <= 0)
		{
			m_countdownGroup.SetActiveSafely(p2: false);
			SetReturnButtonInteractable(p1: true);
		}
	}

	private void SetHubItemsActive()
	{
		foreach (PeakArenaTeamMemberUICtrl item in m_itemList)
		{
			if (item != null)
			{
				item.SetState();
			}
		}
	}

	public void UpdateHubPositions()
	{
		if (m_hubTransforms.IsNullOrEmpty())
		{
			return;
		}
		if (m_sceneCamera == null)
		{
			m_sceneCamera = Camera.main;
		}
		if (m_sceneCamera == null)
		{
			return;
		}
		if (m_canvas == null)
		{
			m_canvas = GetComponentInParent<Canvas>();
		}
		if (m_canvas == null)
		{
			return;
		}
		RectTransform component = m_canvas.GetComponent<RectTransform>();
		for (int i = 0; i < m_itemList.Count; i++)
		{
			PeakArenaTeamMemberUICtrl peakArenaTeamMemberUICtrl = m_itemList.get_Item(i);
			if (i >= m_hubTransforms.Count || m_hubTransforms.get_Item(i) == null)
			{
				continue;
			}
			Vector3 vector = m_sceneCamera.WorldToScreenPoint(m_hubTransforms.get_Item(i).position);
			float hubTopScreenY = GetHubTopScreenY(m_hubTransforms.get_Item(i));
			bool flag = !float.IsNegativeInfinity(hubTopScreenY);
			if (flag)
			{
				vector.y = hubTopScreenY;
			}
			if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(component, vector, m_canvas.worldCamera, out var localPoint))
			{
				continue;
			}
			if (flag)
			{
				localPoint.y += 40f;
			}
			else if (i == 3 || i == 4)
			{
				float num = 180f;
				if (peakArenaTeamMemberUICtrl.CharInfo != null && peakArenaTeamMemberUICtrl.CharInfo.Career == CareerType.CareerType_Rider)
				{
					num = 280f;
				}
				localPoint.y -= num;
			}
			peakArenaTeamMemberUICtrl.SetAnchoredPosition(localPoint);
		}
	}

	private float GetHubTopScreenY(Transform p1)
	{
		PeakArenaResultRoleCtrl componentInParent = p1.GetComponentInParent<PeakArenaResultRoleCtrl>();
		GameObject gameObject = ((componentInParent != null) ? GameObjectUtility.FindChildGameObject_R(componentInParent.gameObject, "Skin") : null);
		if (gameObject == null)
		{
			return float.NegativeInfinity;
		}
		float num = float.NegativeInfinity;
		Mesh mesh = new Mesh();
		try
		{
			SkinnedMeshRenderer[] componentsInChildren = gameObject.GetComponentsInChildren<SkinnedMeshRenderer>();
			foreach (SkinnedMeshRenderer skinnedMeshRenderer in componentsInChildren)
			{
				if (!skinnedMeshRenderer.enabled || skinnedMeshRenderer.sharedMesh == null || skinnedMeshRenderer.name.IndexOf("_FX", StringComparison.OrdinalIgnoreCase) >= 0 || (skinnedMeshRenderer.name.IndexOf("_Body", StringComparison.OrdinalIgnoreCase) < 0 && skinnedMeshRenderer.name.IndexOf("_Hair", StringComparison.OrdinalIgnoreCase) < 0))
				{
					continue;
				}
				skinnedMeshRenderer.BakeMesh(mesh, useScale: false);
				Vector3[] vertices = mesh.vertices;
				foreach (Vector3 position in vertices)
				{
					Vector3 vector = m_sceneCamera.WorldToScreenPoint(skinnedMeshRenderer.transform.TransformPoint(position));
					if (vector.z > 0f)
					{
						num = Mathf.Max(num, vector.y);
					}
				}
			}
			return num;
		}
		finally
		{
			UnityEngine.Object.Destroy(mesh);
		}
	}

	private void RefreshRankInfo(BattleResultDataCollection p1)
	{
		if (p1.peakArenaResultFeatureData.isPeakArenaBo3)
		{
			SetReturnButtonInteractable(p1: true);
			return;
		}
		SetReturnButtonInteractable(p1: false);
		m_isScrolling = false;
		ReadyRankInfo(p1);
		RefreshRankProtectUI(m_collection);
		m_extraScoreText.SetActiveSafely(p2: false);
		if (m_collection.GetIntParam("extraScore", out var p2) && p2 > 0)
		{
			m_extraScoreText.SetActiveSafely(p2: true);
			string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_TopArenaExtraScoreContent);
			format = string.Format(format, p2);
			m_extraScoreText.SetTextSafely(format);
		}
	}

	private void ReadyRankInfo(BattleResultDataCollection p1)
	{
		BattleResultDataCollection.PeakArenaResultFeatureData peakArenaResultFeatureData = p1.peakArenaResultFeatureData;
		Debug.Log($"ReadyRankInfo peakArenaWinData {peakArenaResultFeatureData.prePeakArenaGrade}, {peakArenaResultFeatureData.prePeakArenaStar}, {peakArenaResultFeatureData.prePeakArenaScore}");
		Debug.Log($"ReadyRankInfo peakArenaWinData2 {peakArenaResultFeatureData.prePeakArenaHotExp}, {peakArenaResultFeatureData.curPeakArenaHotExp}, {peakArenaResultFeatureData.deltaPeakArenaHotExp}, {peakArenaResultFeatureData.peakArenaHotExpLevelUp}");
		m_levelCtrl.Ready(peakArenaResultFeatureData.prePeakArenaGrade, peakArenaResultFeatureData.prePeakArenaStar, peakArenaResultFeatureData.prePeakArenaScore);
		m_scrollCtrl.Ready(peakArenaResultFeatureData.prePeakArenaGrade, peakArenaResultFeatureData.prePeakArenaHotExp, peakArenaResultFeatureData.curPeakArenaHotExp, peakArenaResultFeatureData.deltaPeakArenaHotExp, peakArenaResultFeatureData.peakArenaHotExpLevelUp);
	}

	private void RefreshBo3Info(BattleResultDataCollection p1)
	{
		if (!p1.peakArenaResultFeatureData.isPeakArenaBo3)
		{
			m_roundGroup.SetActiveSafely(p2: false);
			m_countdownGroup.SetActiveSafely(p2: false);
			m_rankGroup.SetActiveSafely(p2: true);
			return;
		}
		m_rankGroup.SetActiveSafely(p2: false);
		m_roundGroup.SetActiveSafely(p2: true);
		m_countdownGroup.SetActiveSafely(p2: false);
		BattleResultPlayerInfo selfPlayerInfo = GetSelfPlayerInfo(p1);
		if (selfPlayerInfo != null)
		{
			int num = Mathf.Min(2, selfPlayerInfo.winCount);
			m_round1State?.SetToUIStateExtra((num >= 1) ? "Active" : "Inactive", p2: true);
			m_round2State?.SetToUIStateExtra((num >= 2) ? "Active" : "Inactive", p2: true);
		}
	}

	private BattleResultPlayerInfo GetSelfPlayerInfo(BattleResultDataCollection p1)
	{
		if (p1?.playerInfoList == null)
		{
			return null;
		}
		string text = GameStaticVar.gamePlayer._0024qkD();
		foreach (BattleResultPlayerInfo playerInfo in p1.playerInfoList)
		{
			if (playerInfo != null && playerInfo.userId == text)
			{
				return playerInfo;
			}
		}
		return null;
	}

	private void OnLevelCtrlEnd(bool p1)
	{
		if (m_isScrolling & p1)
		{
			m_scrollCtrl.Resume();
		}
		else if (p1)
		{
			m_isScrolling = true;
			m_scrollCtrl.Play();
		}
		else
		{
			SetReturnButtonInteractable(p1: true);
		}
	}

	private void OnGradeChange(int p1, int p2)
	{
		if (p2 > p1)
		{
			PeakArenaGradeUpUITask.StartTask(p2, () =>
			{
				m_levelCtrl.Continue();
			});
		}
		else
		{
			m_levelDownState.SetToUIStateExtra("Show");
			m_levelCtrl.Continue();
		}
	}

	private void OnScrollCtrlLevelUp()
	{
		m_levelCtrl.Play(m_collection.peakArenaResultFeatureData.curPeakArenaGrade, m_collection.peakArenaResultFeatureData.curPeakArenaStar, m_collection.peakArenaResultFeatureData.curPeakArenaScore);
	}

	private void OnScrollCtrlEnd()
	{
		SetReturnButtonInteractable(p1: true);
	}

	private void RefreshRankProtectUI(BattleResultDataCollection p1)
	{
		if (p1.isWin || GameStaticVar.gamePlayer._0024dYD() == 0)
		{
			m_portectText.SetActiveSafely(p2: false);
			return;
		}
		m_portectText.text = StringTableId.StringTableId_CourseArenaCardProtected.GetString();
		m_portectText.SetActiveSafely(p2: true);
	}
}
