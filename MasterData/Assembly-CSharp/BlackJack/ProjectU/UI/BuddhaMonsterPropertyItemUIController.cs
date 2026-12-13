using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BuddhaMonsterPropertyItemUIController : UIControllerBase
{
	[AutoBind("./IconImage1", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_propertyIcon;

	[AutoBind("./IconImage2", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_jobIcon;

	public void UpdateMonsterProperty(CharActorList _1)
	{
		ConfigDataCareerInfo configDataCareerInfo = ConfigDataLoader.Instance.GetConfigDataCareerInfo((int)_1.CareerId);
		m_propertyIcon.sprite = AssetUtility.GetSprite(CommonUtility.GetPropertyPath(_1.SignId));
		if (configDataCareerInfo != null && !string.IsNullOrEmpty(configDataCareerInfo.BattleIconPath))
		{
			m_jobIcon.sprite = AssetUtility.GetSprite(configDataCareerInfo.BattleIconPath);
		}
	}
}
