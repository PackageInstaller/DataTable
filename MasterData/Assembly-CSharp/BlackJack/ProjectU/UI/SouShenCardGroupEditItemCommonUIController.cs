using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SouShenCardGroupEditItemCommonUIController : UIControllerBase
{
	public Action<int, int> EventOnDetailButtonClick;

	private int m_cardId;

	private int m_groupId;

	[AutoBind("./Root", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_selectStateCtrl;

	[AutoBind("./Root/IconGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_iconGroup;

	[AutoBind("./Root/IconGroup/MaterialState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_iconMaterialCtrl;

	[AutoBind("./Root/IconGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_iconNumTxt;

	[AutoBind("./Root/TipsButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_detailBtn;

	[AutoBind("./Root/TipsButton/MaterialState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_detailMaterialCtrl;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_detailBtn.OnClick.AddListener(OnDetailBtnClick);
	}

	public void EnableRootButton(bool p1)
	{
		Button component = transform.GetComponent<Button>();
		if (component != null)
		{
			component.enabled = p1;
		}
	}

	public void UpdateView(int p1, int p2, ENSouShenCardGroupCardType p3)
	{
		m_cardId = p1;
		m_groupId = p2;
		ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(p1);
		bool flag = SouShenCardGroupEditUtil.HaveCard(p1, p3);
		m_iconMaterialCtrl.SetToUIStateExtra(flag ? "Normal" : "Gray");
		m_detailMaterialCtrl.SetToUIStateExtra(flag ? "Normal" : "Gray");
		m_iconNumTxt.text = SouShenCardGroupEditUtil.GetCardCost(p1, p3, p2).ToString();
	}

	private void OnDetailBtnClick()
	{
		if (EventOnDetailButtonClick != null)
		{
			EventOnDetailButtonClick(m_cardId, m_groupId);
		}
	}
}
