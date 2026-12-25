using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BlackJack.ProjectU.UI;

public class BotGameMainSceneTaskItemUIController : UIControllerBase, IPointerClickHandler, IEventSystemHandler
{
	private int m_taskId;

	public Action<int> EventOnClick;

	[AutoBind("./Lingqu", AutoBindAttribute.InitState.Inactive, false)]
	public Transform m_Lingqu;

	[AutoBind("./HongDian", AutoBindAttribute.InitState.Inactive, false)]
	public Transform m_HongDian;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void UpdateView(int p1, BotGameSeasonStage p2)
	{
		m_taskId = p1;
		BotGameGSEntryInfo botGameGSEntryInfo = GameStaticVar.gamePlayer._0024WlD();
		bool flag = false;
		bool value = false;
		int p3;
		if (p2 < BotGameSeasonStage.BattleStage)
		{
			flag = GameStaticVar.gamePlayer._0024zlD(p1, out p3);
			botGameGSEntryInfo?.MissionRewardGet.TryGetValue(p1, out value);
		}
		else
		{
			flag = GameStaticVar.gamePlayer._0024ALD(p1, out p3);
			botGameGSEntryInfo?.BattleMissionRewardGet.TryGetValue(p1, out value);
		}
		m_HongDian.SetActiveSafely(flag);
		m_Lingqu.SetActiveSafely(value);
	}

	public void OnPointerClick(PointerEventData p1)
	{
		Debug.Log("OnPointerClick " + transform.name);
		if (EventOnClick != null)
		{
			EventOnClick(m_taskId);
		}
	}
}
