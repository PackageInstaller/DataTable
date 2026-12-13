using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TravelHeroItem : UIControllerBase
{
	[AutoBind("./QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgQualityBg;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgIcon;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_imgIcon.sprite = null;
		m_imgQualityBg.sprite = null;
	}

	public virtual void SetActive(bool _1)
	{
		gameObject.SetActiveSafely(_1);
		if (!_1)
		{
			m_imgIcon.sprite = null;
			m_imgQualityBg.sprite = null;
		}
	}
}
