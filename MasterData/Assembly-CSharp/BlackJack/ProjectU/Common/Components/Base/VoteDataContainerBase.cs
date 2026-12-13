namespace BlackJack.ProjectU.Common.Components.Base;

public class VoteDataContainerBase : IVoteDataContainerBase
{
	private VoteDataSectionBase _0024xPb;

	public virtual void _0024saD(VoteDataSectionBase _1)
	{
		_0024xPb = _1;
	}

	public VoteEntryInfo _0024vdE(int _1, bool _1 = true)
	{
		VoteEntryInfo value = null;
		if (!_0024xPb.m_entryInfos.TryGetValue(_1, out value) && _1)
		{
			value = new VoteEntryInfo
			{
				Id = _1
			};
			_0024xPb.m_entryInfos.set_Item(_1, value);
			_0024xPb._0024scd();
		}
		return value;
	}

	public void _0024VdE(int _1)
	{
		_0024vdE(_1).HasVotePoint = true;
		_0024xPb._0024scd();
	}

	public void _0024wdE(int _1)
	{
		_0024vdE(_1).VoteTime++;
		_0024xPb._0024scd();
	}
}
