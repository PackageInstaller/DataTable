using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellBasicRewards : UIModule
{
	protected const string ACTIVE_BIG = "active_big";

	protected const string ACTIVE_SMALL = "active_small";

	protected const string MODULE_BIG = "module_big";

	protected const string MODULE_SMALL = "module_small";

	protected const string ACTIVE_HERO_BIG = "active_heroBig";

	protected const string ACTIVE_HERO_SMALL = "active_heroSmall";

	protected const string MODULE_HERO_BIG = "module_heroBig";

	protected const string MODULE_HERO_SMALL = "module_heroSmall";

	protected GameObjectBinderWrapBool m_activeBig;

	protected GameObjectBinderWrapBool m_activeSmall;

	protected UIBindingBinderWrap<ModuleBasicRewardsIcon> m_moduleBig;

	protected UIBindingBinderWrap<ModuleBasicRewardsIcon> m_moduleSmall;

	protected GameObjectBinderWrapBool m_activeHeroBig;

	protected GameObjectBinderWrapBool m_activeHeroSmall;

	protected UIBindingBinderWrap<ModuleBasicRewardsIcon> m_moduleHeroBig;

	protected UIBindingBinderWrap<ModuleBasicRewardsIcon> m_moduleHeroSmall;

	public override void BindComponent()
	{
		base.BindComponent();
		m_activeBig = new GameObjectBinderWrapBool("active_big", bind);
		m_activeSmall = new GameObjectBinderWrapBool("active_small", bind);
		m_moduleBig = new UIBindingBinderWrap<ModuleBasicRewardsIcon>("module_big", bind, this);
		m_moduleSmall = new UIBindingBinderWrap<ModuleBasicRewardsIcon>("module_small", bind, this);
		m_activeHeroBig = new GameObjectBinderWrapBool("active_heroBig", bind);
		m_activeHeroSmall = new GameObjectBinderWrapBool("active_heroSmall", bind);
		m_moduleHeroBig = new UIBindingBinderWrap<ModuleBasicRewardsIcon>("module_heroBig", bind, this);
		m_moduleHeroSmall = new UIBindingBinderWrap<ModuleBasicRewardsIcon>("module_heroSmall", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleBig.Dispose();
		m_moduleSmall.Dispose();
		m_moduleHeroBig.Dispose();
		m_moduleHeroSmall.Dispose();
	}

	public override void Created()
	{
	}

	public void SetRewardData(int itemType, int itemId, int itemNum, ERewardsCellStyle style = ERewardsCellStyle.Big, ulong guid = 0uL)
	{
		bool flag = style == ERewardsCellStyle.Big;
		bool flag2 = itemType == 1;
		m_activeBig.Value = !flag2 & flag;
		m_activeSmall.Value = !flag2 && !flag;
		m_activeHeroBig.Value = flag2 & flag;
		m_activeHeroSmall.Value = flag2 && !flag;
		((!flag2) ? (flag ? m_moduleBig : m_moduleSmall) : (flag ? m_moduleHeroBig : m_moduleHeroSmall)).Value?.SetData(itemType, itemId, itemNum, guid);
	}
}
