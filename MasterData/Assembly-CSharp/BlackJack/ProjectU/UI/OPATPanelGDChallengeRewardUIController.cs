using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OPATPanelGDChallengeRewardUIController : UIControllerBase
{
	private CommonItemIconUIController m_itemCtrl;

	private BagItem m_bagItem;

	private GDCRewardState m_gotState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_stateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_clickBtn;

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_itemDummy;

	[AutoBind("./NumberText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_rewardNumTxt;

	[AutoBind("./Text1/ValuText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_progressTxt;

	public Action ActionOnGetRewardClick { get; set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemCtrl = UIUtility.AttachCommonItemIconCtrl(m_itemDummy, p2: false, p3: false);
		m_clickBtn.AddClickListener(OnItemClick);
	}

	public void UpdateInfo(GDCRewardItem p1, GDCRewardState p2)
	{
		m_gotState = p2;
		CommonLogicUtil.ConvertDropIdToBagItemBase(p1.DropId, out var p3);
		m_bagItem = p3.get_Item(0);
		m_itemCtrl.SetItemInfo(m_bagItem, p2: false);
		m_rewardNumTxt.text = m_bagItem.m_count.ToString();
		m_progressTxt.text = p1.UserNum.ToString();
		m_stateCtrl.SetToUIStateExtra(p2.ToString());
	}

	private void OnItemClick()
	{
		if (m_gotState == GDCRewardState.HighLight)
		{
			ActionOnGetRewardClick?.Invoke();
		}
		else
		{
			CommonItemIconUIController.ShowDefaultItemClickDesc(m_bagItem.m_type, m_bagItem.m_itemId, m_itemDummy.gameObject);
		}
	}
}
