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

	protected void OnTaskClick(int _1)
	{
		if (EventOnMissionClick != null)
		{
			EventOnMissionClick(_1);
		}
	}

	public override void Clear()
	{
		EventOnMissionClick = null;
		base.Clear();
	}

	public void UpdateMainView(int _1, bool _1, BotGameSeasonStage _1)
	{
		if ((null != m_virtualCamera) & _1)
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
		ConfigDataBotGameEntryInfo configDataBotGameEntryInfo = ConfigDataLoader.Instance.GetConfigDataBotGameEntryInfo(_1);
		for (int num2 = 0; num2 < m_taskCtrls.Count; num2++)
		{
			BotGameMainSceneTaskItemUIController botGameMainSceneTaskItemUIController = m_taskCtrls.get_Item(num2);
			RepeatedField<int> repeatedField = ((_1 < BotGameSeasonStage.BattleStage) ? configDataBotGameEntryInfo.MissionIds : configDataBotGameEntryInfo.BattleMissionIds);
			if (num2 >= configDataBotGameEntryInfo.MissionIds.Count)
			{
				botGameMainSceneTaskItemUIController.gameObject.SetActiveSafely(_1: false);
			}
			else
			{
				botGameMainSceneTaskItemUIController.UpdateView(repeatedField.get_Item(num2), _1);
			}
		}
		m_weaponGo.SetActiveSafely(_1 <= BotGameSeasonStage.BattleStage);
		m_cakesGo.SetActiveSafely(_1 > BotGameSeasonStage.BattleStage);
	}

	public void UpdatePoolView(bool _1)
	{
		if (!((null != m_virtualCamera) & _1))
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

	private void ResetTweener(Tweener _1, bool _1 = false)
	{
		if (_1 != null && _1.active && _1.IsPlaying())
		{
			_1.Kill(_1);
		}
	}
}
