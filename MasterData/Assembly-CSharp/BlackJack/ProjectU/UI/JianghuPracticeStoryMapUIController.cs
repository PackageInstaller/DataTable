using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class JianghuPracticeStoryMapUIController : UIControllerBase
{
	private List<JianghuStoryMapPathPointUIController> m_pathPointCtrlList = new List<JianghuStoryMapPathPointUIController>();

	private List<GameObject> m_pathPointDummyList = new List<GameObject>();

	private JianghuStoryMapPlayerUIController m_playerCtrl;

	private JianghuPathPointDescUIController m_pathPointDescCtrl;

	[AutoBind("./PathPointDummyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_pathPointRoot;

	[AutoBind("./Prefab/PathPoint", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_pathPointObj;

	[AutoBind("./Prefab/Sign", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_signObj;

	[AutoBind("./Prefab/Player1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_playerObj;

	[AutoBind("./Prefab/RewardDetailPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_pathPointDescObj;

	[AutoBind("./RuntimeDummyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mapElementRoot;

	[AutoBind("./Prefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_prefabRoot;

	[AutoBind("./MapImage1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mapStateCtrl;

	[AutoBind("./PanelTitle/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_descButton;

	public string ResPath { get; set; }

	public event Action<int> EventOnPathPointClick;

	public event Action EventOnAchievementButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_pathPointCtrlList.Clear();
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_pathPointObj, m_mapElementRoot.transform);
		GameObjectUtility.AddControllerToGameObject<JianghuStoryMapPathPointUIController>(gameObject);
		foreach (GameObject child in m_pathPointRoot.GetChildren())
		{
			if (child.name.Contains("Dummy"))
			{
				JianghuStoryMapPathPointUIController jianghuStoryMapPathPointUIController = GameObjectUtility.AddControllerToGameObject<JianghuStoryMapPathPointUIController>(GameObjectInstanteUtil.Instantiate(gameObject, m_mapElementRoot.transform));
				jianghuStoryMapPathPointUIController.Init(child.GetComponent<JianghuStoryMapPathPointParam>());
				jianghuStoryMapPathPointUIController.gameObject.transform.localPosition = child.gameObject.transform.localPosition;
				jianghuStoryMapPathPointUIController.EventOnButtonClick += OnPathPointClick;
				m_pathPointCtrlList.Add(jianghuStoryMapPathPointUIController);
			}
		}
		UnityEngine.Object.Destroy(gameObject);
		GameObject gameObject2 = GameObjectInstanteUtil.Instantiate(m_signObj, m_mapElementRoot.transform);
		foreach (JianghuStoryMapPathPointUIController pathPointCtrl in m_pathPointCtrlList)
		{
			GameObject p = GameObjectInstanteUtil.Instantiate(gameObject2, m_mapElementRoot.transform);
			pathPointCtrl.InitSign(p);
		}
		UnityEngine.Object.Destroy(gameObject2);
		GameObject p2 = GameObjectInstanteUtil.Instantiate(m_playerObj, m_mapElementRoot.transform);
		m_playerCtrl = GameObjectUtility.AddControllerToGameObject<JianghuStoryMapPlayerUIController>(p2);
		m_playerCtrl.Init(this);
		m_playerCtrl.SetActiveSafely(p2: true);
		GameObject p3 = GameObjectInstanteUtil.Instantiate(m_pathPointDescObj, m_mapElementRoot.transform);
		m_pathPointDescCtrl = GameObjectUtility.AddControllerToGameObject<JianghuPathPointDescUIController>(p3);
		m_pathPointDescCtrl.SetButtonClickListener("m_achievementButton", OnAchievementButtonClick);
		p3.SetActiveSafely(p2: false);
		m_prefabRoot.SetActiveSafely(p2: false);
	}

	public void ClearMoveState()
	{
		if (m_playerCtrl != null)
		{
			m_playerCtrl.StopMove();
		}
	}

	public void UpdateMap(int p1, int p2, CliqueChallengeMode p3)
	{
		m_mapStateCtrl.SetToUIStateExtra((p3 == CliqueChallengeMode.CliqueChallengeMode_Normal) ? "Normal" : "Grey", p2: false, p3: false);
		m_playerCtrl.StandIndex = 0;
		foreach (JianghuStoryMapPathPointUIController pathPointCtrl in m_pathPointCtrlList)
		{
			pathPointCtrl.UpdateItem(p3, p2);
			if (!pathPointCtrl.IsEmptyPoint && pathPointCtrl.IsContainLevel(p1))
			{
				m_playerCtrl.StandIndex = m_pathPointCtrlList.IndexOf(pathPointCtrl);
			}
		}
		m_playerCtrl.SetPosition(m_pathPointCtrlList.get_Item(m_playerCtrl.StandIndex).GetPlayerDummyPos());
	}

	public void PlayActorMove(int p1, Action p2 = null)
	{
		int num = -1;
		foreach (JianghuStoryMapPathPointUIController pathPointCtrl in m_pathPointCtrlList)
		{
			if (pathPointCtrl.IsContainLevel(p1))
			{
				num = m_pathPointCtrlList.IndexOf(pathPointCtrl);
			}
		}
		if (num < 0)
		{
			p2?.Invoke();
			return;
		}
		List<Vector3> list = new List<Vector3>();
		if (m_playerCtrl.StandIndex < num)
		{
			for (int i = m_playerCtrl.StandIndex; i <= num; i++)
			{
				list.Add(m_pathPointCtrlList.get_Item(i).GetPlayerDummyPos());
			}
		}
		else
		{
			for (int num2 = m_playerCtrl.StandIndex; num2 >= num; num2--)
			{
				list.Add(m_pathPointCtrlList.get_Item(num2).GetPlayerDummyPos());
			}
		}
		m_playerCtrl.PlayMove(list, p2);
	}

	public void ShowOrHidePathPointDesc(bool p1, int p2)
	{
		if (p1)
		{
			int num = -1;
			foreach (JianghuStoryMapPathPointUIController pathPointCtrl in m_pathPointCtrlList)
			{
				if (pathPointCtrl.ConfigId == p2)
				{
					num = m_pathPointCtrlList.IndexOf(pathPointCtrl);
				}
			}
			if (num >= 0)
			{
				m_pathPointDescCtrl.ShowItem(p2, m_pathPointCtrlList.get_Item(num).GetPlayerDummyPos());
			}
		}
		else
		{
			m_pathPointDescCtrl.HideItem();
		}
	}

	public void SwitchPathPointDescState(int p1)
	{
		m_pathPointDescCtrl.SwitchItemState(p1);
	}

	public int GetPathIndexByPathPos(Vector3 p1)
	{
		for (int i = 0; i <= m_pathPointCtrlList.Count; i++)
		{
			if (p1 == m_pathPointCtrlList.get_Item(i).GetPlayerDummyPos())
			{
				return i;
			}
		}
		return 0;
	}

	public JianghuStoryMapPathPointParam.MoveType GetMoveTypeByPathPos(Vector3 p1, Vector3 p2)
	{
		int pathIndexByPathPos = GetPathIndexByPathPos(p1);
		int pathIndexByPathPos2 = GetPathIndexByPathPos(p2);
		int index = Mathf.Min(pathIndexByPathPos, pathIndexByPathPos2);
		return m_pathPointCtrlList.get_Item(index).NextPointMoveType;
	}

	public RectTransform GetPathPoint(int p1)
	{
		foreach (JianghuStoryMapPathPointUIController pathPointCtrl in m_pathPointCtrlList)
		{
			if (pathPointCtrl.ConfigId == p1)
			{
				return pathPointCtrl.GetComponent<RectTransform>();
			}
		}
		return null;
	}

	private void OnPathPointClick(int p1)
	{
		if (EventOnPathPointClick != null)
		{
			EventOnPathPointClick(p1);
		}
	}

	private void OnAchievementButtonClick(UIControllerBase p1)
	{
		if (EventOnAchievementButtonClick != null)
		{
			EventOnAchievementButtonClick();
		}
	}
}
