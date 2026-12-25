using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TravelDispatchFoodCard : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Button", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnCard;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtName;

	[AutoBind("./Text2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtDesc;

	[AutoBind("./TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtNum;

	[AutoBind("./Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_foodIcon;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public int m_foodCountOriginal { get; private set; }

	public int m_foodCount { get; private set; }

	public int m_foodId { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void SetActive(bool p1)
	{
		gameObject.SetActiveSafely(p1);
	}

	public void SetCardClickListener(Action<UIControllerBase> p1)
	{
		SetButtonClickListener("m_btnCard", p1);
	}

	public void SetFoodInfo(ConfigDataItemInfo p1, ConfigDataHomeTravelFoodFixInfo p2, int p3, int p4)
	{
		m_foodId = p1.ID;
		m_foodCount = p3;
		m_foodCountOriginal = p4;
		m_foodIcon.sprite = AssetUtility.GetSprite(p1.ItemIcon);
		m_txtName.SetTextSafely(ConfigDataUtils._0024Shb(p1.ItemNameStrKey));
		m_txtNum.SetTextSafely(m_foodCount);
		m_txtDesc.SetTextSafely(p2.GetLocDesc());
		m_stateCtrl.SetToUIStateExtra((m_foodCountOriginal > 0) ? "Normal" : "Gray");
	}

	public bool ModifyFoodCount(int p1)
	{
		bool result = false;
		int num = m_foodCount + p1;
		if (num >= 0)
		{
			result = true;
			m_foodCount = num;
			TravelUITask.Log("modified " + p1);
		}
		m_txtNum.SetTextSafely(m_foodCount);
		m_stateCtrl.SetToUIStateExtra((m_foodCountOriginal > 0) ? "Normal" : "Gray");
		return result;
	}
}
