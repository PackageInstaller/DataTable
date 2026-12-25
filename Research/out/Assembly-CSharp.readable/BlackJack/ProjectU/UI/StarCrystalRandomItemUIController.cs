using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class StarCrystalRandomItemUIController : UIControllerBase
{
	public ConfigDataStarCrystalInfo mCfg;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgBkIcon;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgIcon;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_state;

	public float Width
	{
		get
		{
			LayoutElement component = GetComponent<LayoutElement>();
			if (component != null && component.preferredWidth > 0f)
			{
				return component.preferredWidth;
			}
			return (transform as RectTransform).rect.width;
		}
	}

	public void ShowCrystal(int p1)
	{
		mCfg = ConfigDataLoader.Instance.GetConfigDataStarCrystalInfo(p1);
		m_imgIcon.SetSpriteSafely(AssetUtility.GetSprite(mCfg.Icon));
		m_imgBkIcon.SetSpriteSafely(AssetUtility.GetSprite(mCfg.RarityBg));
	}

	public void SetRes(bool p1)
	{
		if (p1)
		{
			m_state.SetToUIStateExtra("Result");
		}
		else
		{
			m_state.SetToUIStateExtra("Normal");
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}
}
