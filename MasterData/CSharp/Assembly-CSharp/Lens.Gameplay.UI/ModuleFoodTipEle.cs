using Azur.Gameplay.Table;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class ModuleFoodTipEle : UIModule
{
	protected const string ACTIVE_FOOD_DESC_PET = "active_foodDesc_pet";

	protected const string TXT_FOOD_DESC_PET = "txt_foodDesc_pet";

	protected const string ACTIVE_FOOD_DESC_HERO_HUNGRY = "active_foodDesc_heroHungry";

	protected const string TXT_FOOD_DESC_HERO_HUNGRY = "txt_foodDesc_heroHungry";

	protected const string ACTIVE_FOOD_DESC_HERO = "active_foodDesc_hero";

	protected const string TXT_FOOD_DESC_HERO = "txt_foodDesc_hero";

	protected GameObjectBinderWrapBool m_activeFoodDescPet;

	protected LTextMeshProUGUIBinderWrap<string> m_txtFoodDescPet;

	protected GameObjectBinderWrapBool m_activeFoodDescHeroHungry;

	protected LTextMeshProUGUIBinderWrap<string> m_txtFoodDescHeroHungry;

	protected GameObjectBinderWrapBool m_activeFoodDescHero;

	protected LTextMeshProUGUIBinderWrap<string> m_txtFoodDescHero;

	private int m_itemType;

	private int m_itemId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_activeFoodDescPet = new GameObjectBinderWrapBool("active_foodDesc_pet", bind);
		m_txtFoodDescPet = new LTextMeshProUGUIBinderWrap<string>("txt_foodDesc_pet", bind);
		m_activeFoodDescHeroHungry = new GameObjectBinderWrapBool("active_foodDesc_heroHungry", bind);
		m_txtFoodDescHeroHungry = new LTextMeshProUGUIBinderWrap<string>("txt_foodDesc_heroHungry", bind);
		m_activeFoodDescHero = new GameObjectBinderWrapBool("active_foodDesc_hero", bind);
		m_txtFoodDescHero = new LTextMeshProUGUIBinderWrap<string>("txt_foodDesc_hero", bind);
	}

	public override void Created()
	{
	}

	public void InitModule(int itemType, int itemId)
	{
		m_itemType = itemType;
		m_itemId = itemId;
		int satietyScore = TDBaseTable<TDFoodTable, TDFood, int>.GetData(itemId).satietyScore;
		bool value = satietyScore != 0;
		m_activeFoodDescPet.Value = value;
		m_txtFoodDescPet.Value = TDWordsTable.GetValue("ui_pet_food_desc") + satietyScore;
		TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(itemId);
		string value2 = ((data.id != 0) ? data.desc.value : string.Empty);
		m_activeFoodDescHero.Value = !string.IsNullOrEmpty(value2);
		m_txtFoodDescHero.Value = value2;
	}
}
