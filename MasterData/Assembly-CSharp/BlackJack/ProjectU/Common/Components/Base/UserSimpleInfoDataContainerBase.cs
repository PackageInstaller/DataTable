namespace BlackJack.ProjectU.Common.Components.Base;

public class UserSimpleInfoDataContainerBase : IUserSimpleInfoDataContainerBase
{
	private UserSimpleInfoDataSectionBase _0024Osb;

	public void _0024USc(UserSimpleInfoDataSectionBase _1)
	{
		_0024Osb = _1;
	}

	public UserSimpleInfo _0024faE()
	{
		return _0024Osb.m_userSimpleInfo;
	}

	public void _0024FaE(int _1)
	{
		_0024Osb.m_userSimpleInfo.PlayerLevel = _1;
		_0024Osb._0024uGd();
	}

	public void _0024gaE(string _1)
	{
		_0024Osb.m_userSimpleInfo.PlayerName = _1;
		_0024Osb._0024uGd();
	}

	public void _0024GaE(int _1)
	{
		if (_0024Osb.m_userSimpleInfo.VipLevel < _1)
		{
			_0024Osb.m_userSimpleInfo.VipLevel = _1;
			_0024Osb._0024uGd();
		}
	}
}
