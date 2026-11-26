using Azur.Gameplay.Table;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class ModuleProductInfoDescEgg : UIModule
{
	protected const string TXT_SHORT_DESC = "txt_shortDesc";

	protected const string TXT_LONG_DESC = "txt_longDesc";

	protected const string ACTIVE_DESC_LAYOUT = "active_descLayout";

	protected const string PET_EGG_TIP_ELE = "pet_egg_tip_ele";

	protected LTextMeshProUGUIBinderWrap<string> m_txtShortDesc;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLongDesc;

	protected GameObjectBinderWrapBool m_activeDescLayout;

	protected UIBindingBinderWrap<ModulePetEggTipEle> m_petEggTipEle;

	private uint m_eggGuid;

	private int m_buildingGuid;

	private PetEggData m_petEggData;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtShortDesc = new LTextMeshProUGUIBinderWrap<string>("txt_shortDesc", bind);
		m_txtLongDesc = new LTextMeshProUGUIBinderWrap<string>("txt_longDesc", bind);
		m_activeDescLayout = new GameObjectBinderWrapBool("active_descLayout", bind);
		m_petEggTipEle = new UIBindingBinderWrap<ModulePetEggTipEle>("pet_egg_tip_ele", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_petEggTipEle.Dispose();
	}

	public override void Created()
	{
	}

	public void SetData(uint eggGuid, int buildingGuid)
	{
		m_eggGuid = eggGuid;
		m_buildingGuid = buildingGuid;
		m_petEggData = StoreManager.GetStore<PetStore>().GetEggData(eggGuid);
	}

	public void RefreshUI()
	{
		if (m_petEggData != null)
		{
			TDPetEgg data = TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetData((int)m_petEggData.configId);
			m_txtShortDesc.Value = data.desc.value;
			m_txtLongDesc.Value = data.specialDesc.value;
			m_petEggTipEle.Value.InitModule((int)m_eggGuid);
		}
	}
}
