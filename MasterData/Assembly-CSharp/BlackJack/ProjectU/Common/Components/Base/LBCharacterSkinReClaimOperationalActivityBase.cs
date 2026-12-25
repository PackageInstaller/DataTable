namespace BlackJack.ProjectU.Common.Components.Base;

public class LBCharacterSkinReClaimOperationalActivityBase : LBOperationalActivityBase, ILBCharacterSkinReClaimOperationalActivityBase, ILBOperationalActivityBase
{
	protected readonly CharacterSkinReClaimActivityInfo m_readOnly;

	public LBCharacterSkinReClaimOperationalActivityBase(CharacterSkinReClaimActivityInfo p1, ILBOperationalActivityEnv p2)
		: base(p1, p2)
	{
		m_readOnly = p1;
	}

	public bool _0024Qke()
	{
		return m_readOnly.Claimed;
	}

	public void _0024rke()
	{
		m_env._0024ble(this);
	}
}
