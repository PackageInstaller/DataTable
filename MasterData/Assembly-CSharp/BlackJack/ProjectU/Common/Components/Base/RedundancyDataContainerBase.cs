namespace BlackJack.ProjectU.Common.Components.Base;

public class RedundancyDataContainerBase : IRedundancyDataContainerBase
{
	private UserSimpleInfoDataSectionBase _0024fPb;

	public void _0024Wpc(UserSimpleInfoDataSectionBase _1)
	{
		_0024fPb = _1;
	}

	public UserSimpleInfo _0024Fye()
	{
		return _0024fPb.m_userSimpleInfo;
	}

	public void _0024gye(int _1)
	{
		_0024fPb.m_userSimpleInfo.PlayerLevel = _1;
		_0024fPb._0024scd();
	}

	public void _0024Gye(string _1)
	{
		_0024fPb.m_userSimpleInfo.PlayerName = _1;
		_0024fPb._0024scd();
	}
}
