using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using BlackJack.UtilityTools;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class PeakArenaBuildTeamConfirmGodDemonTipUIController : UIControllerBase
{
	private GameObjectPool<PeakArenaBuildTeamLinkItemUIController> m_soulLinkItemPool = new GameObjectPool<PeakArenaBuildTeamLinkItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./Detail/ButtonGroup/ChangeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_confirmBtn;

	[AutoBind("./Detail/ButtonGroup/CancelButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_cancelBtn;

	[AutoBind("./Detail/ScrollView/Viewport/Content/HunLianItem", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_soulLinkProto;

	[AutoBind("./Detail/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_soulLinkRoot;

	public Action<bool> ActionConfirmOrCancelClick { get; set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_soulLinkItemPool.Setup(m_soulLinkProto, m_soulLinkRoot);
		m_confirmBtn.AddClickListener(() =>
		{
			OnConfirmOrCancelClick(p1: true);
		});
		m_cancelBtn.AddClickListener(() =>
		{
			OnConfirmOrCancelClick(p1: false);
		});
	}

	public void ShowUI(Dictionary<int, UTuple<List<int>, List<int>>> p1)
	{
		m_soulLinkItemPool.Deactive();
		foreach (KeyValuePair<int, UTuple<List<int>, List<int>>> item in p1)
		{
			m_soulLinkItemPool.Allocate().FillInfos(item.Key, item.Value.Item1, item.Value.Item2);
		}
		m_mainState.SetToUIStateExtra("Show");
	}

	public void CloseUI(Action p1 = null)
	{
		m_mainState.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (flag && p1 != null)
			{
				p1();
			}
		});
	}

	private void OnConfirmOrCancelClick(bool p1)
	{
		if (ActionConfirmOrCancelClick != null)
		{
			ActionConfirmOrCancelClick(p1);
		}
	}
}
