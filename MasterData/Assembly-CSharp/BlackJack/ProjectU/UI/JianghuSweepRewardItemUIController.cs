using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JianghuSweepRewardItemUIController : UIControllerBase
{
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	public Text m_nameText;

	[AutoBind("./OwnText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_ownCountText;

	public int Index { get; set; }

	public int ItemId { get; set; }

	public int ItemCount { get; set; }

	public event Action<UIControllerBase> EventOnButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_stateCtrl = base.gameObject.GetComponent<CommonUIStateController>();
		GameObject gameObject = base.gameObject.FindChild("BorderImage/Text");
		if (gameObject != null)
		{
			m_nameText = gameObject.GetComponent<Text>();
		}
	}

	public void Init(Action<UIControllerBase> _1)
	{
		m_button.OnClick.AddListener(OnButtonClick);
		EventOnButtonClick = _1;
	}

	public void UpdateItem(int _1, int _1, int _1)
	{
		ItemId = _1;
		ItemCount = _1;
		Index = _1;
		if (m_stateCtrl != null)
		{
			m_stateCtrl.SetToUIStateExtra((_1 > 0) ? "Normal" : "Gray");
		}
		m_text.text = ((_1 > 0) ? _1.ToString() : string.Empty);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		m_image.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
		if (m_nameText != null)
		{
			m_nameText.text = ConfigDataUtils._0024kGb(configDataItemInfo.ItemNameStrKey);
		}
		if (m_ownCountText != null)
		{
			m_ownCountText.SetTextSafely(GameStaticVar.gamePlayer._0024MOd(configDataItemInfo.ID, configDataItemInfo.ItemType));
		}
		RefreshItem();
	}

	public void RefreshItem()
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(ItemId);
		if (m_ownCountText != null && configDataItemInfo != null)
		{
			m_ownCountText.SetTextSafely(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_OwnTextTip), GameStaticVar.gamePlayer._0024MOd(configDataItemInfo.ID, configDataItemInfo.ItemType)));
		}
	}

	public void SetItemSelected(int _1)
	{
		if (_1 == Index && m_stateCtrl != null && ItemCount > 0)
		{
			m_stateCtrl.SetToUIStateExtra("Selected");
		}
		else if (m_stateCtrl != null)
		{
			m_stateCtrl.SetToUIStateExtra((ItemCount > 0) ? "Normal" : "Gray");
		}
	}

	private void OnButtonClick()
	{
		if (EventOnButtonClick != null)
		{
			EventOnButtonClick(this);
		}
	}
}
