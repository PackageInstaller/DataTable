using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class NewBossChallengeRewardItemController : UIControllerBase
{
	public int m_rank;

	public BagItem m_bagItem;

	public CommonItemIconUIController m_iconCtrl;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./RankText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rankText;

	[AutoBind("./RankNumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rankNumText;

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy;

	public void ShowView(int _1, BagItem _1)
	{
		m_rank = _1;
		m_bagItem = _1;
		ShowInternal();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_iconCtrl = CommonItemIconUIController.CreateItemIcon(m_itemDummy.transform, null);
	}

	private void ShowInternal()
	{
		m_rankNumText.text = m_rank.ToString();
		m_iconCtrl.SetItemInfo(m_bagItem);
	}
}
