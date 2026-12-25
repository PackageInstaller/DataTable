using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class RiftReviewHeroItemCtrl : UIControllerBase
{
	private int m_charId;

	public Action<int> EventOnClick;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_clickBtn;

	[AutoBind("./RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rarityImage;

	[AutoBind("./CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_charImage;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_clickBtn.onClick.AddListener(OnClick);
	}

	public void ShowInfo(int p1)
	{
		m_charId = p1;
		if (p1 == 0)
		{
			m_mainStateCtrl.SetToUIStateExtra("Empty", p2: true);
			return;
		}
		m_mainStateCtrl.SetToUIStateExtra("Normal");
		UIUtility.SetHeadIcon(m_charImage, p1);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
		UIUtility.SetCircleRarityImgByCharId(p1, configDataCharacterInfo.Rarity, m_rarityImage);
	}

	private void OnClick()
	{
		if (EventOnClick != null)
		{
			EventOnClick(m_charId);
		}
	}
}
