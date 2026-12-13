using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GiftStoreFilterBtn : UIControllerBase
{
	public Action ActionOnFilterBtnClick;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_filterBtn;

	[AutoBind("./IconGroup/Item", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_filterIcon;

	[AutoBind("./TextGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_filterText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_filterBtn.AddClickListener(() =>
		{
			if (ActionOnFilterBtnClick != null)
			{
				ActionOnFilterBtnClick();
			}
		});
	}

	public void FillInfo(ConfigDataGiftItemFilter _1, bool _1)
	{
		m_filterIcon.SetSpriteSafely(AssetUtility.GetSprite(_1.FilterIcon));
		string desc = _1.Desc;
		m_filterText.SetTextSafely(desc.Trim());
		m_mainState.SetToUIStateExtra(_1 ? "Selected" : "Normal");
	}
}
