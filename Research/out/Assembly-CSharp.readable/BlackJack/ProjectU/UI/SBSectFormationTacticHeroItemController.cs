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

	public void UpdateView(SBSectFormationUITask.FormationActorTacticInfo p1)
	{
		TacticInfo = p1;
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024GEe(TacticInfo.CharId);
		if (staticActor != null)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(TacticInfo.CharId);
			m_heroIcon.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterCircleHeadIconPath(staticActor._0024JJC()));
			m_propertyIcon.sprite = AssetUtility.GetSprite(CommonUtility.GetPropertyPath(staticActor._0024XgC(), staticActor._0024IJC()));
			ConfigDataCareerInfo configDataCareerInfo = ConfigDataLoader.Instance.GetConfigDataCareerInfo((int)staticActor._0024ZgC());
			m_jobIcon.sprite = ((configDataCareerInfo != null) ? AssetUtility.GetSprite(configDataCareerInfo.BattleIconPath) : null);
			UIUtility.SetCircleRarityImgByCharId(staticActor.GetCharacterId(), staticActor._0024aGC(), m_rarityImage);
			ColorWeaknessComp component = m_propertyIcon.GetComponent<ColorWeaknessComp>();
			if (component != null)
			{
				component.ChangeSprite();
			}
		}
	}

	public void SetSelect(bool p1)
	{
		m_selectStateCtrl.SetToUIStateExtra(p1 ? "Select" : "Unselect", p2: false, p3: false);
	}
}
