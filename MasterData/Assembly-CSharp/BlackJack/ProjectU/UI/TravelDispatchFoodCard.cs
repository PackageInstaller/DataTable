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

	public void SetActive(bool _1)
	{
		gameObject.SetActiveSafely(_1);
	}

	public void SetCardClickListener(Action<UIControllerBase> _1)
	{
		SetButtonClickListener("m_btnCard", _1);
	}

	public void SetFoodInfo(ConfigDataItemInfo _1, ConfigDataHomeTravelFoodFixInfo _1, int _1, int _1)
	{
		m_foodId = _1.ID;
		m_foodCount = _1;
		m_foodCountOriginal = _1;
		m_foodIcon.sprite = AssetUtility.GetSprite(_1.ItemIcon);
		m_txtName.SetTextSafely(ConfigDataUtils._0024MGb(_1.ItemNameStrKey));
		m_txtNum.SetTextSafely(m_foodCount);
		m_txtDesc.SetTextSafely(_1.GetLocDesc());
		m_stateCtrl.SetToUIStateExtra((m_foodCountOriginal > 0) ? "Normal" : "Gray");
	}

	public bool ModifyFoodCount(int _1)
	{
		bool result = false;
		int num = m_foodCount + _1;
		if (num >= 0)
		{
			result = true;
			m_foodCount = num;
			TravelUITask.Log("modified " + _1);
		}
		m_txtNum.SetTextSafely(m_foodCount);
		m_stateCtrl.SetToUIStateExtra((m_foodCountOriginal > 0) ? "Normal" : "Gray");
		return result;
	}
}
