namespace BlackJack.ProjectU.Common.Components.Base;

public class RedundancyDataContainerBase : IRedundancyDataContainerBase
{
	private UserSimpleInfoDataSectionBase _0024BSb;

	public void _0024Qtc(UserSimpleInfoDataSectionBase _1)
	{
		_0024BSb = _1;
	}

	public UserSimpleInfo _0024oEE()
	{
		return _0024BSb.m_userSimpleInfo;
	}

	public void _0024OEE(int _1)
	{
		_0024BSb.m_userSimpleInfo.PlayerLevel = _1;
		_0024BSb._0024uGd();
	}

	public void _0024pEE(string _1)
	{
		_0024BSb.m_userSimpleInfo.PlayerName = _1;
		_0024BSb._0024uGd();
	}
}
