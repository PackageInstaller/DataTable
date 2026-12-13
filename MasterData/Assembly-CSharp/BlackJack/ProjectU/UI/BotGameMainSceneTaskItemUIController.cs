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

	public void UpdateView(int _1, BotGameSeasonStage _1)
	{
		m_taskId = _1;
		BotGameGSEntryInfo botGameGSEntryInfo = GameStaticVar.gamePlayer._0024wfD();
		bool flag = false;
		bool value = false;
		int _2;
		if (_1 < BotGameSeasonStage.BattleStage)
		{
			flag = GameStaticVar.gamePlayer._0024YfD(_1, out _2);
			botGameGSEntryInfo?.MissionRewardGet.TryGetValue(_1, out value);
		}
		else
		{
			flag = GameStaticVar.gamePlayer._0024aFD(_1, out _2);
			botGameGSEntryInfo?.BattleMissionRewardGet.TryGetValue(_1, out value);
		}
		m_HongDian.SetActiveSafely(flag);
		m_Lingqu.SetActiveSafely(value);
	}

	public void OnPointerClick(PointerEventData _1)
	{
		Debug.Log("OnPointerClick " + transform.name);
		if (EventOnClick != null)
		{
			EventOnClick(m_taskId);
		}
	}
}
