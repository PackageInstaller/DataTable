namespace BlackJack.ProjectU.Common.Components.Base;

public class UserSimpleInfoDataContainerBase : IUserSimpleInfoDataContainerBase
{
	private UserSimpleInfoDataSectionBase _0024spb;

	public void _0024Cpc(UserSimpleInfoDataSectionBase _1)
	{
		_0024spb = _1;
	}

	public UserSimpleInfo _0024lTe()
	{
		return _0024spb.m_userSimpleInfo;
	}

	public void _0024LTe(int _1)
	{
		_0024spb.m_userSimpleInfo.PlayerLevel = _1;
		_0024spb._0024scd();
	}

	public void _0024mTe(string _1)
	{
		_0024spb.m_userSimpleInfo.PlayerName = _1;
		_0024spb._0024scd();
	}

	public void _0024MTe(int _1)
	{
		if (_0024spb.m_userSimpleInfo.VipLevel < _1)
		{
			_0024spb.m_userSimpleInfo.VipLevel = _1;
			_0024spb._0024scd();
		}
	}
}
