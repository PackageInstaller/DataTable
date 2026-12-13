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

	public void Init(int _1)
	{
		Index = _1;
		SetSelected(_1: false);
	}

	public void UpdateView(int _1, bool _1)
	{
		m_iconImage.SetActiveSafely(_1 != 0);
		m_emptyImage.SetActiveSafely(_1 == 0);
		m_emptyContainImage.SetActiveSafely((_1 == 0) & _1);
		if (_1 != 0)
		{
			UIUtility.SetPlayerBadge(m_iconImage, _1);
		}
	}

	public void SetSelected(bool _1)
	{
		m_selectImage.SetActiveSafely(_1);
	}
}
