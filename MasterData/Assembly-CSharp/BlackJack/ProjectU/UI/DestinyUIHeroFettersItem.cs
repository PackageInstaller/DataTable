using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DestinyUIHeroFettersItem : UIControllerBase
{
	private int m_chrID;

	[AutoBind("./HeadDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgHeroIcon;

	[AutoBind("./GrayHeadDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgGrayHeroIcon;

	[AutoBind("./QualityImg", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgQuality;

	[AutoBind("./GrayHeadDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgGreyHeroIcon;

	[AutoBind("./StarGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_starRoot;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiState;

	public void Show(int _1, IStaticActor _1)
	{
		if (_1 == null)
		{
			m_uiState.SetToUIStateExtra("Gray");
		}
		else
		{
			m_uiState.SetToUIStateExtra("Normal");
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		if (configDataCharacterInfo != null && ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataCharacterInfo.CharacterShowId) != null)
		{
			UIUtility.SetSmallHeadIcon(m_imgHeroIcon, m_imgQuality, _1);
			m_imgGrayHeroIcon.SetSpriteSafely(m_imgHeroIcon.sprite);
			if (_1 != null)
			{
				ShowStarGroup(_1._0024FbC());
			}
			else
			{
				ShowStarGroup(0);
			}
			GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
			m_chrID = _1;
		}
	}

	private void ShowStarGroup(int _1)
	{
		m_starRoot.SetActiveSafely(_1: true);
		int childCount = m_starRoot.transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			CommonUIStateController componentInChildren = m_starRoot.transform.GetChild(i).gameObject.GetComponentInChildren<CommonUIStateController>();
			if (componentInChildren != null)
			{
				if (i < _1)
				{
					componentInChildren.SetToUIStateExtra("Light");
				}
				else
				{
					componentInChildren.SetToUIStateExtra("Grey");
				}
			}
		}
	}

	public void UpdateView()
	{
		if (GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>().GamePlayer._0024ahD(m_chrID) != null)
		{
			m_uiState.SetToUIStateExtra("Normal");
		}
		else
		{
			m_uiState.SetToUIStateExtra("Gray");
		}
	}
}
