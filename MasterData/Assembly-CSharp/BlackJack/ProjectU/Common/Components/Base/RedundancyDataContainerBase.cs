namespace BlackJack.ProjectU.Common.Components.Base;

public class RedundancyDataContainerBase : IRedundancyDataContainerBase
{
	private UserSimpleInfoDataSectionBase _0024ySb;

	public void _0024luc(UserSimpleInfoDataSectionBase p1)
	{
		_0024ySb = p1;
	}

	public UserSimpleInfo _0024EgE()
	{
		return _0024ySb.m_userSimpleInfo;
	}

	public void _0024fgE(int p1)
	{
		_0024ySb.m_userSimpleInfo.PlayerLevel = p1;
		_0024ySb._0024wHd();
	}

	public void _0024FgE(string p1)
	{
		_0024ySb.m_userSimpleInfo.PlayerName = p1;
		_0024ySb._0024wHd();
	}
}
