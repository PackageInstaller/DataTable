using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JiuRuProBossCollectionItemUICtrl : UIControllerBase
{
	[AutoBind("./HeroItem1", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_bossBtn1;

	[AutoBind("./HeroItem2", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_bossBtn2;

	[AutoBind("./ChapterInfoButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_bossDescBtn;

	[AutoBind("./HeroItem1/QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bossQualityImage1;

	[AutoBind("./HeroItem2/QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bossQualityImage2;

	[AutoBind("./HeroItem1/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bossIconImage1;

	[AutoBind("./HeroItem2/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bossIconImage2;

	[AutoBind("./HeroItem1/PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_bossPropertyDummy1;

	[AutoBind("./HeroItem2/PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_bossPropertyDummy2;

	private int m_charId1 = -1;

	private int m_charId2 = -1;

	private int m_affixId;

	public event Action<int> EventOnBossBtnClick;

	public event Action<int> EventOnBossDescBtnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void UpdateCharInfo(int _1, int _1, int _1)
	{
		m_charId1 = _1;
		m_charId2 = _1;
		m_affixId = _1;
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(m_charId1);
		ConfigDataCharacterInfo configDataCharacterInfo2 = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(m_charId2);
		m_bossBtn1.onClick.AddListener(() =>
		{
			OnBossBtnClick(m_charId1);
		});
		m_bossBtn2.onClick.AddListener(() =>
		{
			OnBossBtnClick(m_charId2);
		});
		m_bossDescBtn.onClick.AddListener(OnBossDescBtnClick);
		if (configDataCharacterInfo == null || configDataCharacterInfo2 == null)
		{
			Debug.LogError("GetConfigDataCharacterInfo error! charId1:" + m_charId1 + " charId2:" + m_charId2);
		}
		UIUtility.SetSmallHeadIcon(m_bossIconImage1, m_bossQualityImage1, configDataCharacterInfo.ID);
		ActorSignCareerCtrl.SetInfo(configDataCharacterInfo.ID, m_bossPropertyDummy1);
		UIUtility.SetSmallHeadIcon(m_bossIconImage2, m_bossQualityImage2, configDataCharacterInfo2.ID);
		ActorSignCareerCtrl.SetInfo(configDataCharacterInfo2.ID, m_bossPropertyDummy2);
	}

	private void OnBossBtnClick(int _1)
	{
		if (EventOnBossBtnClick != null)
		{
			EventOnBossBtnClick(_1);
		}
	}

	private void OnBossDescBtnClick()
	{
		if (EventOnBossDescBtnClick != null)
		{
			EventOnBossDescBtnClick(m_affixId);
		}
	}
}
