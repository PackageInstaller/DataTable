public class ModuleGachaBgMoreRole : ModuleGachaBg
{
	protected const string GO_BG_8001 = "go_Bg_8001";

	protected const string GO_BG_9001 = "go_Bg_9001";

	protected const string GO_ROLE_8001 = "go_Role_8001";

	protected const string GO_ROLE_9001 = "go_Role_9001";

	protected GameObjectBinderWrapBool m_goBg8001;

	protected GameObjectBinderWrapBool m_goBg9001;

	protected GameObjectBinderWrapBool m_goRole8001;

	protected GameObjectBinderWrapBool m_goRole9001;

	public override void BindComponent()
	{
		base.BindComponent();
		m_goBg8001 = new GameObjectBinderWrapBool("go_Bg_8001", bind);
		m_goBg9001 = new GameObjectBinderWrapBool("go_Bg_9001", bind);
		m_goRole8001 = new GameObjectBinderWrapBool("go_Role_8001", bind);
		m_goRole9001 = new GameObjectBinderWrapBool("go_Role_9001", bind);
	}

	public override void SetData(int poolId)
	{
		base.SetData(poolId);
		if (poolId == 8001 || poolId == 9001)
		{
			m_goBg8001.Value = poolId == 8001;
			m_goBg9001.Value = poolId == 9001;
			m_goRole8001.Value = poolId == 8001;
			m_goRole9001.Value = poolId == 9001;
		}
	}
}
