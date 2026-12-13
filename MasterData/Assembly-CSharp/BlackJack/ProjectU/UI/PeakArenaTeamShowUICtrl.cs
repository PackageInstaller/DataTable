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
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_itemTemplate, m_itemTemplate.transform.parent);
			gameObject.SetActiveSafely(_1: false);
			PeakArenaTeamMemberUICtrl item = gameObject.AddPrefabController<PeakArenaTeamMemberUICtrl>();
			m_itemList.Add(item);
		}
		m_levelCtrl = GameObjectUtility.AddControllerToGameObject<BattleResultPeakArenaLevelUIController>(m_levelRoot);
		m_levelCtrl.actionOnEnd = OnLevelCtrlEnd;
		m_levelCtrl.actionOnGradeChange = OnGradeChange;
		m_scrollCtrl = GameObjectUtility.AddControllerToGameObject<BattleResultPeakArenaHotScrollUIController>(m_scrollRoot);
		m_scrollCtrl.actionOnLevelUp = OnScrollCtrlLevelUp;
		m_scrollCtrl.actionOnEnd = OnScrollCtrlEnd;
	}

	public UIProcess CreateUIProcess(bool _1, bool _1)
	{
		CommonUIStateController mainState = m_mainState;
		string text;
		if (_1)
		{
			text = (_1 ? "Win" : "Lose");
		}
		else
		{
			text = (_1 ? "WinClose" : "LoseClose");
		}
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(mainState, text);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void ShowEnd()
	{
		Debug.Log($"peakArenaWinData {m_collection.peakArenaResultFeatureData.peakArenaWinGrade}, {m_collection.peakArenaResultFeatureData.peakArenaWinStar}, {m_collection.peakArenaResultFeatureData.curPeakArenaScore}");
		m_levelCtrl.Play(m_collection.peakArenaResultFeatureData.peakArenaWinGrade, m_collection.peakArenaResultFeatureData.peakArenaWinStar, m_collection.peakArenaResultFeatureData.curPeakArenaScore);
		SetHubItemsActive();
		UpdateHubPositions();
	}

	public void UpdateView(BattleResultDataCollection _1)
	{
		m_collection = _1;
		if (_1 != null)
		{
			BattleResultDataCollection.PeakArenaResultFeatureData peakArenaResultFeatureData = _1.peakArenaResultFeatureData;
			List<PeakArenaTeamCharInfo> peakArenaTeamDisplayActors = peakArenaResultFeatureData.peakArenaTeamDisplayActors;
			PeakArenaMvpInfo peakArenaMvpInfo = peakArenaResultFeatureData.peakArenaMvpInfo;
			for (int i = 0; i < m_itemList.Count; i++)
			{
				PeakArenaTeamCharInfo peakArenaTeamCharInfo = ((i < peakArenaTeamDisplayActors.Count) ? peakArenaTeamDisplayActors.get_Item(i) : null);
				m_itemList.get_Item(i).UpdateView(peakArenaTeamCharInfo, peakArenaMvpInfo);
			}
			RefreshRankInfo(_1);
			RefreshBo3Info(_1);
		}
	}

	public void SetReturnButtonInteractable(bool _1)
	{
		m_returnButton.interactable = _1;
	}

	public void SetHubTransforms(List<Transform> _1, Camera _1)
	{
		m_hubTransforms = _1;
		m_sceneCamera = _1;
	}

	public void StartBo3CountDown(int _1)
	{
		m_countdownGroup.SetActiveSafely(_1: true);
		UpdateBo3CountDown(_1);
	}

	public void UpdateBo3CountDown(int _1)
	{
		_1 = Mathf.Max(0, _1);
		string arg = $"{_1}{StringTableId.StringTableId_Time_Second.GetString()}";
		arg = string.Format(StringTableId.StringTableId_OperationalActivityRemainTime.GetString(), arg);
		m_countDownText.SetTextSafely(arg);
		if (_1 <= 0)
		{
			m_countdownGroup.SetActiveSafely(_1: false);
			SetReturnButtonInteractable(_1: true);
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

	private float GetHubTopScreenY(Transform _1)
	{
		PeakArenaResultRoleCtrl componentInParent = _1.GetComponentInParent<PeakArenaResultRoleCtrl>();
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

	private void RefreshRankInfo(BattleResultDataCollection _1)
	{
		if (_1.peakArenaResultFeatureData.isPeakArenaBo3)
		{
			SetReturnButtonInteractable(_1: true);
			return;
		}
		SetReturnButtonInteractable(_1: false);
		m_isScrolling = false;
		ReadyRankInfo(_1);
		RefreshRankProtectUI(m_collection);
		m_extraScoreText.SetActiveSafely(_1: false);
		if (m_collection.GetIntParam("extraScore", out var _2) && _2 > 0)
		{
			m_extraScoreText.SetActiveSafely(_1: true);
			string format = ConfigDataUtils._0024KGb(StringTableId.StringTableId_TopArenaExtraScoreContent);
			format = string.Format(format, _2);
			m_extraScoreText.SetTextSafely(format);
		}
	}

	private void ReadyRankInfo(BattleResultDataCollection _1)
	{
		BattleResultDataCollection.PeakArenaResultFeatureData peakArenaResultFeatureData = _1.peakArenaResultFeatureData;
		Debug.Log($"ReadyRankInfo peakArenaWinData {peakArenaResultFeatureData.prePeakArenaGrade}, {peakArenaResultFeatureData.prePeakArenaStar}, {peakArenaResultFeatureData.prePeakArenaScore}");
		Debug.Log($"ReadyRankInfo peakArenaWinData2 {peakArenaResultFeatureData.prePeakArenaHotExp}, {peakArenaResultFeatureData.curPeakArenaHotExp}, {peakArenaResultFeatureData.deltaPeakArenaHotExp}, {peakArenaResultFeatureData.peakArenaHotExpLevelUp}");
		m_levelCtrl.Ready(peakArenaResultFeatureData.prePeakArenaGrade, peakArenaResultFeatureData.prePeakArenaStar, peakArenaResultFeatureData.prePeakArenaScore);
		m_scrollCtrl.Ready(peakArenaResultFeatureData.prePeakArenaGrade, peakArenaResultFeatureData.prePeakArenaHotExp, peakArenaResultFeatureData.curPeakArenaHotExp, peakArenaResultFeatureData.deltaPeakArenaHotExp, peakArenaResultFeatureData.peakArenaHotExpLevelUp);
	}

	private void RefreshBo3Info(BattleResultDataCollection _1)
	{
		if (!_1.peakArenaResultFeatureData.isPeakArenaBo3)
		{
			m_roundGroup.SetActiveSafely(_1: false);
			m_countdownGroup.SetActiveSafely(_1: false);
			m_rankGroup.SetActiveSafely(_1: true);
			return;
		}
		m_rankGroup.SetActiveSafely(_1: false);
		m_roundGroup.SetActiveSafely(_1: true);
		m_countdownGroup.SetActiveSafely(_1: false);
		BattleResultPlayerInfo selfPlayerInfo = GetSelfPlayerInfo(_1);
		if (selfPlayerInfo != null)
		{
			int num = Mathf.Min(2, selfPlayerInfo.winCount);
			m_round1State?.SetToUIStateExtra((num >= 1) ? "Active" : "Inactive", true);
			m_round2State?.SetToUIStateExtra((num >= 2) ? "Active" : "Inactive", true);
		}
	}

	private BattleResultPlayerInfo GetSelfPlayerInfo(BattleResultDataCollection _1)
	{
		if (_1?.playerInfoList == null)
		{
			return null;
		}
		string text = GameStaticVar.gamePlayer._0024PeD();
		foreach (BattleResultPlayerInfo playerInfo in _1.playerInfoList)
		{
			if (playerInfo != null && playerInfo.userId == text)
			{
				return playerInfo;
			}
		}
		return null;
	}

	private void OnLevelCtrlEnd(bool _1)
	{
		if (m_isScrolling & _1)
		{
			m_scrollCtrl.Resume();
		}
		else if (_1)
		{
			m_isScrolling = true;
			m_scrollCtrl.Play();
		}
		else
		{
			SetReturnButtonInteractable(_1: true);
		}
	}

	private void OnGradeChange(int _1, int _1)
	{
		if (_1 > _1)
		{
			PeakArenaGradeUpUITask.StartTask(_1, () =>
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
		SetReturnButtonInteractable(_1: true);
	}

	private void RefreshRankProtectUI(BattleResultDataCollection _1)
	{
		if (_1.isWin || GameStaticVar.gamePlayer._0024JsD() == 0)
		{
			m_portectText.SetActiveSafely(_1: false);
			return;
		}
		m_portectText.text = StringTableId.StringTableId_CourseArenaCardProtected.GetString();
		m_portectText.SetActiveSafely(_1: true);
	}
}
