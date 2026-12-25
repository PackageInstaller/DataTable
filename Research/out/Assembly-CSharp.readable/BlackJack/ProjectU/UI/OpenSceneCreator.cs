using System;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class OpenSceneCreator : Singleton<OpenSceneCreator>
{
	private TimelineSceneTask m_opScnTask;

	public void EnterOpenScene(int p1)
	{
		Action p2 = () =>
		{
			m_opScnTask = new TimelineSceneTask("OpSceneTask");
			m_opScnTask._0024yqb("Assets/GameProject/RuntimeAssets/Scenes/ShiLunSeries/Maps/OpenScene01_ABS/OpenScene01.unity");
			m_opScnTask._0024yqb("Assets/GameProject/RuntimeAssets/Scenes/ShiLunSeries/Maps/OpenScene02_ABS/OpenScene02.unity");
			m_opScnTask._0024yqb("Assets/GameProject/RuntimeAssets/Scenes/ShiLunSeries/Maps/OpenScene03_ABS/OpenScene03.unity");
			m_opScnTask._0024yqb("Assets/GameProject/RuntimeAssets/Scenes/ShiLunSeries/Maps/OpenScene04_ABS/OpenScene04.unity");
			m_opScnTask.NextSceneId = p1;
			m_opScnTask.mActionOnTimelineStart = ActionOnTimelineStart;
			m_opScnTask.Start();
			m_opScnTask.actionOnEnd = OnEnd;
		};
		LoadingUITask.StartLoadingUITask(LoadingType.Normal, p2);
	}

	private void ActionOnTimelineStart(int p1)
	{
		switch (p1)
		{
		case 0:
			Singleton<SDKProxy>.Instance.Event(26);
			break;
		case 1:
			Singleton<SDKProxy>.Instance.Event(27);
			break;
		case 2:
			Singleton<SDKProxy>.Instance.Event(28);
			break;
		case 3:
			Singleton<SDKProxy>.Instance.Event(29);
			Singleton<SDKProxy>.Instance.Event(30);
			break;
		}
	}

	public void StopOpScene()
	{
		if (m_opScnTask != null)
		{
			m_opScnTask.Stop();
		}
	}

	private void OnEnd()
	{
		if (Singleton<SDKProxy>.HasInstance)
		{
			Singleton<SDKProxy>.Instance.Event(31);
		}
		string arg = string.Empty;
		if (GameStaticVar.gamePlayer != null)
		{
			arg = GameStaticVar.gamePlayer._0024qkD();
		}
		PlayerPrefs.SetInt($"NeedPlayOpening_{arg}", 0);
		PlayerPrefs.Save();
	}
}
