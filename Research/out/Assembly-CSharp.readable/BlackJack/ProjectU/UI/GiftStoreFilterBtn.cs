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

	public void FillInfo(ConfigDataGiftItemFilter p1, bool p2)
	{
		m_filterIcon.SetSpriteSafely(AssetUtility.GetSprite(p1.FilterIcon));
		string desc = p1.Desc;
		m_filterText.SetTextSafely(desc.Trim());
		m_mainState.SetToUIStateExtra(p2 ? "Selected" : "Normal");
	}
}
