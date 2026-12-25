using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using Cinemachine;
using DG.Tweening;
using Google.Protobuf.Collections;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BotGameMainSceneBattleUIController : UIControllerBase
{
	public Action<int> EventOnMissionClick;

	private Tweener m_defaultTweener;

	private List<BotGameMainSceneTaskItemUIController> m_taskCtrls = new List<BotGameMainSceneTaskItemUIController>();

	[AutoBind("./Icon", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_taskIconGroup;

	[AutoBind("./CutScene_XiaZhu/Root/CMRoot/CM1", AutoBindAttribute.InitState.NotInit, false)]
	public CinemachineVirtualCamera m_virtualCamera;

	[AutoBind("./Weapon", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_weaponGo;

	[AutoBind("./Cakes", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_cakesGo;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		for (int i = 0; i < m_taskIconGroup.childCount; i++)
		{
			Transform child = m_taskIconGroup.GetChild(i);
			if (child.name.StartsWith("Icon"))
			{
				BotGameMainSceneTaskItemUIController botGameMainSceneTaskItemUIController = GameObjectUtility.AddControllerToGameObject<BotGameMainSceneTaskItemUIController>(child.gameObject);
				botGameMainSceneTaskItemUIController.EventOnClick = OnTaskClick;
				m_taskCtrls.Add(botGameMainSceneTaskItemUIController);
			}
		}
	}

	protected void OnTaskClick(int p1)
	{
		if (EventOnMissionClick != null)
		{
			EventOnMissionClick(p1);
		}
	}

	public override void Clear()
	{
		EventOnMissionClick = null;
		base.Clear();
	}

	public void UpdateMainView(int p1, bool p2, BotGameSeasonStage p3)
	{
		if ((null != m_virtualCamera) & p2)
		{
			CinemachineTrackedDolly track = m_virtualCamera.GetCinemachineComponent<CinemachineTrackedDolly>();
			float pathPosition = track.m_PathPosition;
			int num = 2;
			if (Mathf.Abs(pathPosition - (float)num) > float.Epsilon)
			{
				ResetTweener(m_defaultTweener);
				m_defaultTweener = DOTween.To(() => track.m_PathPosition, (float pathPosition2) =>
				{
					track.m_PathPosition = pathPosition2;
				}, num, 0.5f);
			}
		}
		ConfigDataBotGameEntryInfo configDataBotGameEntryInfo = ConfigDataLoader.Instance.GetConfigDataBotGameEntryInfo(p1);
		for (int num2 = 0; num2 < m_taskCtrls.Count; num2++)
		{
			BotGameMainSceneTaskItemUIController botGameMainSceneTaskItemUIController = m_taskCtrls.get_Item(num2);
			RepeatedField<int> repeatedField = ((p3 < BotGameSeasonStage.BattleStage) ? configDataBotGameEntryInfo.MissionIds : configDataBotGameEntryInfo.BattleMissionIds);
			if (num2 >= configDataBotGameEntryInfo.MissionIds.Count)
			{
				botGameMainSceneTaskItemUIController.gameObject.SetActiveSafely(p2: false);
			}
			else
			{
				botGameMainSceneTaskItemUIController.UpdateView(repeatedField.get_Item(num2), p3);
			}
		}
		m_weaponGo.SetActiveSafely(p3 <= BotGameSeasonStage.BattleStage);
		m_cakesGo.SetActiveSafely(p3 > BotGameSeasonStage.BattleStage);
	}

	public void UpdatePoolView(bool p1)
	{
		if (!((null != m_virtualCamera) & p1))
		{
			return;
		}
		CinemachineTrackedDolly track = m_virtualCamera.GetCinemachineComponent<CinemachineTrackedDolly>();
		float pathPosition = track.m_PathPosition;
		int num = 0;
		if (Mathf.Abs(pathPosition - (float)num) > float.Epsilon)
		{
			ResetTweener(m_defaultTweener);
			m_defaultTweener = DOTween.To(() => track.m_PathPosition, (float pathPosition2) =>
			{
				track.m_PathPosition = pathPosition2;
			}, num, 0.5f);
		}
	}

	private void ResetTweener(Tweener p1, bool p2 = false)
	{
		if (p1 != null && p1.active && p1.IsPlaying())
		{
			p1.Kill(p2);
		}
	}
}
