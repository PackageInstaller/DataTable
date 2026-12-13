using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SBSectFormationTacticHeroItemController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectStateCtrl;

	[AutoBind("./HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroIcon;

	[AutoBind("./RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rarityImage;

	[AutoBind("./PropertyIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_propertyIcon;

	[AutoBind("./JobImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_jobIcon;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_button;

	public SBSectFormationUITask.FormationActorTacticInfo TacticInfo { get; private set; }

	public void UpdateView(SBSectFormationUITask.FormationActorTacticInfo _1)
	{
		TacticInfo = _1;
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024yde(TacticInfo.CharId);
		if (staticActor != null)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(TacticInfo.CharId);
			m_heroIcon.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterCircleHeadIconPath(staticActor._0024NIC()));
			m_propertyIcon.sprite = AssetUtility.GetSprite(CommonUtility.GetPropertyPath(staticActor._0024cFC(), staticActor._0024MIC()));
			ConfigDataCareerInfo configDataCareerInfo = ConfigDataLoader.Instance.GetConfigDataCareerInfo((int)staticActor._0024eFC());
			m_jobIcon.sprite = ((configDataCareerInfo != null) ? AssetUtility.GetSprite(configDataCareerInfo.BattleIconPath) : null);
			UIUtility.SetCircleRarityImgByCharId(staticActor.GetCharacterId(), staticActor._0024EFC(), m_rarityImage);
			ColorWeaknessComp component = m_propertyIcon.GetComponent<ColorWeaknessComp>();
			if (component != null)
			{
				component.ChangeSprite();
			}
		}
	}

	public void SetSelect(bool _1)
	{
		m_selectStateCtrl.SetToUIStateExtra(_1 ? "Select" : "Unselect", false, false);
	}
}
