using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class ModuleAccessoryTipEle : UIModule
{
	private const string MODULE_ACCESORY_ATT = "module_accesoryAtt";

	private const string MODULE_ACCESORY_SUIT = "module_accesorySuit";

	private UIBindingBinderWrap<ModuleAccessoryAttGroup> m_moduleAccesoryAtt;

	private UIBindingBinderWrap<ModuleAccessorySuit> m_moduleAccesorySuit;

	public override void BindComponent()
	{
		base.BindComponent();
		m_moduleAccesoryAtt = new UIBindingBinderWrap<ModuleAccessoryAttGroup>("module_accesoryAtt", bind, this);
		m_moduleAccesorySuit = new UIBindingBinderWrap<ModuleAccessorySuit>("module_accesorySuit", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleAccesoryAtt.Dispose();
		m_moduleAccesorySuit.Dispose();
	}

	public override void Created()
	{
	}

	public void InitModule(int itemType, int itemId, int guid, bool isMatch = false, ulong heroGuid = 0uL)
	{
		m_moduleAccesoryAtt.Value.InitModule(itemType, itemId, guid, isMatch);
		m_moduleAccesorySuit.Value.InitModule(itemType, itemId, guid, heroGuid);
	}
}
