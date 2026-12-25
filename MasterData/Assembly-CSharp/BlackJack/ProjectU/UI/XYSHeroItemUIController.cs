using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XYSHeroItemUIController : BaseHeroItemUIController
{
	[AutoBind("./QualityImage/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroIconImage;

	[AutoBind("./StarGroup/Star1", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_star1;

	[AutoBind("./StarGroup/Star2", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_star2;

	[AutoBind("./StarGroup/Star3", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_star3;

	[AutoBind("./StarGroup/Star4", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_star4;

	[AutoBind("./StarGroup/Star5", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_star5;

	[AutoBind("./StarGroup/Star6", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_star6;

	[AutoBind("./PropertyRoot/PropertyIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_propertyIconImage;

	[AutoBind("./PropertyRoot/JobIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_jobIconImage;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_heroNameTxt;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_heroItemBtn;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_heroStateUIStateController;

	[AutoBind("./SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_selectImage;

	[AutoBind("./FrontSelectImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_frontSelectImage;

	[AutoBind("./WatchButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_watchButton;

	protected override Text HeroNameTxt => m_heroNameTxt;

	protected override Image HeroIconImage => m_heroIconImage;

	protected override Image JobIconImage => m_jobIconImage;

	protected override Image PropertyIconImage => m_propertyIconImage;

	protected override ButtonEx HeroItemBtn => m_heroItemBtn;

	protected override CommonUIStateController HeroStateUIStateController => m_heroStateUIStateController;

	public event Action<XYSHeroItemUIController> EventOnHeroItemDetailBtnClick;

	public override void InitByHeroInfo(IHeroItemInfo p1)
	{
		base.InitByHeroInfo(p1);
		SetStar(m_heroItemInfo.HeroStar);
		m_watchButton.OnClick.RemoveAllListeners();
		EventOnHeroItemDetailBtnClick = null;
		m_watchButton.OnClick.AddListener(() =>
		{
			if (EventOnHeroItemDetailBtnClick != null)
			{
				EventOnHeroItemDetailBtnClick(this);
			}
		});
	}

	public override void SetSelect(bool p1)
	{
		m_isSelect = p1;
		m_frontSelectImage.SetActiveSafely(p1);
	}

	protected override void SetStar(int p1)
	{
		m_star6.SetActiveSafely(p1 > 5);
		m_star5.SetActiveSafely(p1 > 4);
		m_star4.SetActiveSafely(p1 > 3);
		m_star3.SetActiveSafely(p1 > 2);
		m_star2.SetActiveSafely(p1 > 1);
		m_star1.SetActiveSafely(p1 > 0);
		Debug.Log("设置星级:" + p1);
	}
}
