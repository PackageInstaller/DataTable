using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PlayerCardHeroIconUICntroller : UIControllerBase
{
	private CharSimplestInfo m_charSimplestInfo;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_button;

	[AutoBind("./NoHeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_noHeroImage;

	[AutoBind("./HeroBgImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroBgImage;

	[AutoBind("./HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroImage;

	public event Action<CharSimplestInfo, bool> EventOnShowSimpleInfo;

	public void UpdateView(CharSimplestInfo _1, bool _1 = true)
	{
		m_charSimplestInfo = _1;
		if (_1 != null)
		{
			m_panelState.SetToUIStateExtra("Normal");
			string playerSmallHeadIconImageName = UIUtility.GetPlayerSmallHeadIconImageName(_1.CharId, _1.SkinId);
			m_heroImage.sprite = AssetUtility.GetSprite(playerSmallHeadIconImageName);
			m_heroImage.SetActiveSafely(_1: true);
			UIUtility.SetCircleRarityImgByCharId(_1.CharId, _1._0024cgb(), m_heroBgImage);
		}
		else
		{
			m_panelState.SetToUIStateExtra("NoHero");
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_button.onClick.AddListener(OnHeroClick);
	}

	private void OnHeroClick()
	{
		if (m_charSimplestInfo != null && EventOnShowSimpleInfo != null)
		{
			EventOnShowSimpleInfo(m_charSimplestInfo, arg2: false);
		}
	}
}
