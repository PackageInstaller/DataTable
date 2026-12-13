using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildBattleBuildMissionUIController : UIControllerBase
{
	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Detail/MissionScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_itemPool;

	[AutoBind("./Detail/MissionScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_scroll;

	public event Action<int> EventOnMissionItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemPool.CreatePools();
		GameObjectUtility.AddControllerToGameObject<GuildBattleBuildMissionItemController>(m_itemPool.poolInfo[0].prefab);
		m_itemPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
	}

	public void UpdateView()
	{
		m_scroll.totalCount = 5;
		m_scroll.RefillCells();
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		GuildBattleBuildMissionItemController component = _1.GetComponent<GuildBattleBuildMissionItemController>();
		component.Init(component);
		component.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(component.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnUIItemNeedFill));
		component.EventOnGotoClick += OnItemGotoBtnClick;
	}

	private void OnUIItemNeedFill(UIControllerBase _1)
	{
		GuildBattleBuildMissionItemController obj = _1 as GuildBattleBuildMissionItemController;
		obj.UpdateInfo(obj.ItemIndex);
	}

	private void OnItemGotoBtnClick(int _1)
	{
		Debug.Log("!!!!!!!!missionId=" + _1);
		if (EventOnMissionItemClick != null)
		{
			EventOnMissionItemClick(_1);
		}
	}
}
