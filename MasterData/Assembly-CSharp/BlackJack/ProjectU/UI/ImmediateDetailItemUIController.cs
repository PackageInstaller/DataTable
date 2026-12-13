using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ImmediateDetailItemUIController : UIControllerBase
{
	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_icon;

	[AutoBind("./OriginalConsumeGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_preText;

	[AutoBind("./OriginalConsumeGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_image;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_curText;

	public void ShowItem(ItemInfo _1, int _1 = 0)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1.ItemId);
		m_icon.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
		m_preText.text = _1.Count.ToString();
		m_curText.text = _1.ToString();
		int num = _1.Count.ToString().Length * 16;
		m_image.offsetMin = new Vector2(-num, m_image.offsetMin.y);
		m_image.offsetMax = new Vector2(num, m_image.offsetMax.y);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}
}
