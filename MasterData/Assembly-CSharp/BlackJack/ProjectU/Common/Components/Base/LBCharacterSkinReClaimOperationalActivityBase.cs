namespace BlackJack.ProjectU.Common.Components.Base;

public class LBCharacterSkinReClaimOperationalActivityBase : LBOperationalActivityBase, ILBCharacterSkinReClaimOperationalActivityBase, ILBOperationalActivityBase
{
	protected readonly CharacterSkinReClaimActivityInfo m_readOnly;

	public LBCharacterSkinReClaimOperationalActivityBase(CharacterSkinReClaimActivityInfo _1, ILBOperationalActivityEnv _1)
		: base(_1, _1)
	{
		m_readOnly = _1;
	}

	public bool _0024PCe()
	{
		return m_readOnly.Claimed;
	}

	public void _0024qCe()
	{
		m_env._0024aDe(this);
	}
}
