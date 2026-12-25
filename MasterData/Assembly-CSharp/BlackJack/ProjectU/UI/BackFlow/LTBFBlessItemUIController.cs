using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI.BackFlow;

public class LTBFBlessItemUIController : UIControllerBase
{
	[AutoBind("./BGGroup/BannerDummy/BannerDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_bannerDummy;

	public void FillInfo(ConfigDataBackFlowBlessItemInfo p1)
	{
		if (m_bannerDummy.transform.childCount > 0)
		{
			Transform child = m_bannerDummy.transform.GetChild(0);
			if (child != null)
			{
				Object.Destroy(child.gameObject);
			}
		}
		GameObject asset = AssetUtility.GetAsset<GameObject>(p1.BG);
		if ((bool)asset)
		{
			GameObjectUtility.CreateObject(asset, m_bannerDummy.transform);
		}
	}
}
