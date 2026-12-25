namespace BlackJack.ProjectU.Common.Components.Base;

public class UserSimpleInfoDataContainerBase : IUserSimpleInfoDataContainerBase
{
	private UserSimpleInfoDataSectionBase _0024lSb;

	public void _0024OTc(UserSimpleInfoDataSectionBase p1)
	{
		_0024lSb = p1;
	}

	public UserSimpleInfo _0024ubE()
	{
		return _0024lSb.m_userSimpleInfo;
	}

	public void _0024UbE(int p1)
	{
		_0024lSb.m_userSimpleInfo.PlayerLevel = p1;
		_0024lSb._0024wHd();
	}

	public void _0024vbE(string p1)
	{
		_0024lSb.m_userSimpleInfo.PlayerName = p1;
		_0024lSb._0024wHd();
	}

	public void _0024VbE(int p1)
	{
		if (_0024lSb.m_userSimpleInfo.VipLevel < p1)
		{
			_0024lSb.m_userSimpleInfo.VipLevel = p1;
			_0024lSb._0024wHd();
		}
	}
}
