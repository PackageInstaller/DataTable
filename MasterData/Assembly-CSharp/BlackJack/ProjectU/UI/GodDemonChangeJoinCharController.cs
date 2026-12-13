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

	public void UpdateView(StaticActor _1, CharacterDetailDataType _1)
	{
		Actor = _1;
		string text = "Normal";
		m_stateCtrl.SetToUIStateExtra(text);
		m_propertyImage.sprite = AssetUtility.GetSprite(CommonUtility.GetPropertySignPath(_1._0024cFC()));
		m_propertyWeak.ChangeSprite();
		int num = _1._0024NIC();
		m_heroImg.sprite = AssetUtility.GetSprite(_1._0024Old().GetCharacterCircleHeadIconPath(num));
		UIUtility.SetCircleRarityImgByCharId(_1._0024MIC(), _1._0024EFC(), m_qualityImg);
		GameObjectUtility.SetGameObjectChildrenActiveCount(m_starGroup, _1._0024BFC());
		int charJoinedToGodDemonId = CustomizedCharacterUIUtility.GetCharJoinedToGodDemonId(_1, _1._0024MIC());
		IStaticActor staticActorPreview = CustomizedCharacterUIUtility.GetStaticActorPreview(_1, charJoinedToGodDemonId);
		m_equipCtrl.SetToUIStateExtra((staticActorPreview != null) ? "SoulEquiped" : "Normal");
		if (staticActorPreview != null)
		{
			num = staticActorPreview._0024NIC();
			m_slotToCharImage.sprite = AssetUtility.GetSprite(staticActorPreview._0024Old().GetCharacterCircleHeadIconPath(num));
			UIUtility.SetCircleRarityImgByCharId(staticActorPreview._0024MIC(), staticActorPreview._0024EFC(), m_slotToCharQuality);
		}
	}

	public void Select(bool _1)
	{
		m_selectCtrl.SetToUIStateExtra(_1 ? "Select" : "Normal");
	}
}
