using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PlayerCardBadgeChangeItemUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_button;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	private RectTransform m_iconImage;

	[AutoBind("./EmptyImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_emptyImage;

	[AutoBind("./SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_selectImage;

	[AutoBind("./EquipingTag", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_equipingTag;

	public ConfigDataBadgeInfo BadgeInfo { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void UpdateView(ConfigDataBadgeInfo p1, bool p2)
	{
		m_emptyImage.SetActiveSafely(p2: false);
		BadgeInfo = p1;
		GameObject gameObject = UIUtility.SetPlayerBadge(m_iconImage, p1.ID);
		if (gameObject != null)
		{
			CommonUIStateController componentInChildren = gameObject.GetComponentInChildren<CommonUIStateController>();
			if (componentInChildren != null)
			{
				componentInChildren.SetToUIStateExtra(p2 ? "Normal" : "Unavailable", p2: true);
			}
		}
	}

	public void SetSelected(bool p1)
	{
		m_selectImage.SetActiveSafely(p1);
	}

	public void SetEquiped(bool p1)
	{
		m_equipingTag.SetActiveSafely(p1);
	}
}
