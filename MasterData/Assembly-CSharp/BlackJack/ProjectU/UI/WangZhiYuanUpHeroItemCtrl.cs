using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class WangZhiYuanUpHeroItemCtrl : UIControllerBase
{
	public Action<int> ActionOnHeroBtnClick;

	private ConfigDataAbyssReappearUpCharacterInfo m_upCharConf;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_heroBtn;

	[AutoBind("./CharImage/RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroRareImg;

	[AutoBind("./CharImage/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroImg;

	[AutoBind("./CharImage/Image", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_selectState;

	[AutoBind("./CharImage/HeadFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_headFrameDummy;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_heroBtn.AddClickListener(OnHeroBtnClick);
	}

	public void FillInfo(int p1)
	{
		m_upCharConf = ConfigDataLoader.Instance.GetConfigDataAbyssReappearUpCharacterInfo(p1);
		if (m_upCharConf != null)
		{
			UIUtility.SetSmallHeadIcon(m_heroImg, m_heroRareImg, m_upCharConf.CharId);
		}
		m_mainState.SetToUIStateExtra("CharImage", p2: true);
	}

	public void SetSelect(bool p1)
	{
		m_selectState.SetActiveSafely(p1);
	}

	private void OnHeroBtnClick()
	{
		if (ActionOnHeroBtnClick != null && m_upCharConf != null)
		{
			ActionOnHeroBtnClick(m_upCharConf.CharId);
			SetSelect(p1: true);
		}
	}
}
