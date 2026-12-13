using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DelegateSoulScrollQuickUseItemUIController : UIControllerBase
{
	public Action<int> actionOnUseButtonClicked;

	private int m_itemId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateController;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_countText;

	[AutoBind("./Image1", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imageBg;

	[AutoBind("./Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_icon;

	[AutoBind("./Button", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_button;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_button.onClick.AddListener(OnUseButtonClicked);
	}

	public void UpdateView(int _1)
	{
		m_itemId = _1;
		DelegateSoulScrollQuickUseUtility.TryGetMissionIdByItemId(_1, out var _2);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		bool flag = DelegateSoulScrollQuickUseUtility.IsMissionOpened(_2);
		int num = ((configDataItemInfo != null) ? GameStaticVar.gamePlayer._0024Qtd(_1, configDataItemInfo.ItemType) : 0);
		m_nameText.text = DelegateSoulScrollQuickUseUtility.GetItemName(_1);
		m_countText.text = num.ToString();
		m_stateController.SetToUIStateExtra(flag ? "Used" : "Use");
		m_imageBg.SetActiveSafely(transform.GetSiblingIndex() % 2 != 0);
		m_icon.SetSpriteSafely(AssetUtility.GetSprite(configDataItemInfo.ItemIcon));
	}

	private void OnUseButtonClicked()
	{
		if (actionOnUseButtonClicked != null)
		{
			actionOnUseButtonClicked(m_itemId);
		}
	}
}
