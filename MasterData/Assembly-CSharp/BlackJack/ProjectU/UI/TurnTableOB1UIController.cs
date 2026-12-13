using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TurnTableOB1UIController : UIControllerBase
{
	[AutoBind("./Detail/RT/WishRewardGroup/HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroImage;

	public void UpdateHeadImage(ulong _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = projectUPlayerContext.GamePlayer._0024vYD(_1);
		ActivityParam activityParam = ((iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024QIe() != null && iLBOperationalActivityBase._0024QIe().OperationalActivityParms != null && iLBOperationalActivityBase._0024QIe().OperationalActivityParms.Count > 0) ? iLBOperationalActivityBase._0024QIe().OperationalActivityParms.get_Item(0) : null);
		if (activityParam != null && activityParam.P3 > 0)
		{
			ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(activityParam.P3);
			if (configDataCharacterShowInfo != null)
			{
				m_heroImage.sprite = AssetUtility.GetSprite(configDataCharacterShowInfo.Head);
			}
		}
		else
		{
			m_heroImage.sprite = AssetUtility.GetSprite(UIUtility.GetHeadIconNameByHeadIcon(projectUPlayerContext.GamePlayer._0024wiD(), 0L));
		}
	}
}
