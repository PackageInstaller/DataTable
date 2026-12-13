namespace BlackJack.ProjectU.Common.Components.Base;

public class VoteDataContainerBase : IVoteDataContainerBase
{
	private VoteDataSectionBase _0024TSb;

	public virtual void _0024QfD(VoteDataSectionBase _1)
	{
		_0024TSb = _1;
	}

	public VoteEntryInfo _0024LKE(int _1, bool _1 = true)
	{
		VoteEntryInfo value = null;
		if (!_0024TSb.m_entryInfos.TryGetValue(_1, out value) && _1)
		{
			value = new VoteEntryInfo
			{
				Id = _1
			};
			_0024TSb.m_entryInfos.set_Item(_1, value);
			_0024TSb._0024uGd();
		}
		return value;
	}

	public void _0024mKE(int _1)
	{
		_0024LKE(_1).HasVotePoint = true;
		_0024TSb._0024uGd();
	}

	public void _0024MKE(int _1)
	{
		_0024LKE(_1).VoteTime++;
		_0024TSb._0024uGd();
	}
}
