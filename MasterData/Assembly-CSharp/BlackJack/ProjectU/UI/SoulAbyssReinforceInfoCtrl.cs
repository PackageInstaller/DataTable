using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class SoulAbyssReinforceInfoCtrl : UIControllerBase
{
	private List<SoulAbyssReinforceItemCtrl> m_itemCtrls;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainState;

	[AutoBind("./BlackImage", AutoBindAttribute.InitState.NotInit, true)]
	private ButtonEx m_closeBtn;

	[AutoBind("./RectRoll/ViewPort/Content/ItemDummy", AutoBindAttribute.InitState.Inactive, false)]
	private GameObject m_itemPrefab;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemCtrls = new List<SoulAbyssReinforceItemCtrl>(ConstDefine.ReinforceHeroNum);
		for (int i = 0; i < ConstDefine.ReinforceHeroNum; i++)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_itemPrefab, m_itemPrefab.transform.parent);
			m_itemCtrls.Add(gameObject.AddPrefabController<SoulAbyssReinforceItemCtrl>());
		}
		if (m_closeBtn != null)
		{
			m_closeBtn.OnClick.AddListener(Hide);
		}
	}

	public void Show(List<PlayerTeamBattleFormationInfo.ReInforceItem> _1)
	{
		m_mainState.SetToUIStateExtra("Show", false, false);
		int i = 0;
		foreach (PlayerTeamBattleFormationInfo.ReInforceItem item in _1)
		{
			if (i >= ConstDefine.ReinforceHeroNum)
			{
				break;
			}
			m_itemCtrls.get_Item(i).UpdateInfo(item);
			m_itemCtrls.get_Item(i).SetActiveSafely(_1: true);
			i++;
		}
		for (; i < ConstDefine.ReinforceHeroNum; i++)
		{
			m_itemCtrls.get_Item(i).SetActiveSafely(_1: false);
		}
	}

	public void Show()
	{
		m_mainState.SetToUIStateExtra("Show", false, false);
	}

	public void Hide()
	{
		m_mainState.SetToUIStateExtra("Close", true, false);
	}
}
