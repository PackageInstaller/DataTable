using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PlayerCardBadgeUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_button;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	private RectTransform m_iconImage;

	[AutoBind("./EmptyImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_emptyImage;

	[AutoBind("./EmptyImage/Image", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_emptyContainImage;

	[AutoBind("./SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_selectImage;

	public int Index { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void Init(int p1)
	{
		Index = p1;
		SetSelected(p1: false);
	}

	public void UpdateView(int p1, bool p2)
	{
		m_iconImage.SetActiveSafely(p1 != 0);
		m_emptyImage.SetActiveSafely(p1 == 0);
		m_emptyContainImage.SetActiveSafely((p1 == 0) & p2);
		if (p1 != 0)
		{
			UIUtility.SetPlayerBadge(m_iconImage, p1);
		}
	}

	public void SetSelected(bool p1)
	{
		m_selectImage.SetActiveSafely(p1);
	}
}
