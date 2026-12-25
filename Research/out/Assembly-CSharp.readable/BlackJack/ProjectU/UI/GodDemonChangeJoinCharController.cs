using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GodDemonChangeJoinCharController : ScrollItemBaseUIController
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./SelectState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectCtrl;

	[AutoBind("./SoulEquipedState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_equipCtrl;

	[AutoBind("./PropertyRoot/PropertyIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_propertyImage;

	[AutoBind("./PropertyRoot/PropertyIcon", AutoBindAttribute.InitState.NotInit, false)]
	public ColorWeaknessComp m_propertyWeak;

	[AutoBind("./QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qualityImg;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroImg;

	[AutoBind("./StarGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_starGroup;

	[AutoBind("./HeroIcon/QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_slotToCharQuality;

	[AutoBind("./HeroIcon/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_slotToCharImage;

	public StaticActor Actor { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
	}

	public void UpdateView(StaticActor p1, CharacterDetailDataType p2)
	{
		Actor = p1;
		string p3 = "Normal";
		m_stateCtrl.SetToUIStateExtra(p3);
		m_propertyImage.sprite = AssetUtility.GetSprite(CommonUtility.GetPropertySignPath(p1._0024XgC()));
		m_propertyWeak.ChangeSprite();
		int p4 = p1._0024JJC();
		m_heroImg.sprite = AssetUtility.GetSprite(p1._0024Qmd().GetCharacterCircleHeadIconPath(p4));
		UIUtility.SetCircleRarityImgByCharId(p1._0024IJC(), p1._0024aGC(), m_qualityImg);
		GameObjectUtility.SetGameObjectChildrenActiveCount(m_starGroup, p1._0024xgC());
		int charJoinedToGodDemonId = CustomizedCharacterUIUtility.GetCharJoinedToGodDemonId(p2, p1._0024IJC());
		IStaticActor staticActorPreview = CustomizedCharacterUIUtility.GetStaticActorPreview(p2, charJoinedToGodDemonId);
		m_equipCtrl.SetToUIStateExtra((staticActorPreview != null) ? "SoulEquiped" : "Normal");
		if (staticActorPreview != null)
		{
			p4 = staticActorPreview._0024JJC();
			m_slotToCharImage.sprite = AssetUtility.GetSprite(staticActorPreview._0024Qmd().GetCharacterCircleHeadIconPath(p4));
			UIUtility.SetCircleRarityImgByCharId(staticActorPreview._0024IJC(), staticActorPreview._0024aGC(), m_slotToCharQuality);
		}
	}

	public void Select(bool p1)
	{
		m_selectCtrl.SetToUIStateExtra(p1 ? "Select" : "Normal");
	}
}
