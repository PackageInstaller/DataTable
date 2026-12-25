namespace BlackJack.ProjectU.Common.Components.Base;

public class VoteDataContainerBase : IVoteDataContainerBase
{
	private VoteDataSectionBase _0024qtb;

	public virtual void _0024SgD(VoteDataSectionBase p1)
	{
		_0024qtb = p1;
	}

	public VoteEntryInfo _0024dmE(int p1, bool p2 = true)
	{
		VoteEntryInfo value = null;
		if (!_0024qtb.m_entryInfos.TryGetValue(p1, out value) && p2)
		{
			value = new VoteEntryInfo
			{
				Id = p1
			};
			_0024qtb.m_entryInfos.set_Item(p1, value);
			_0024qtb._0024wHd();
		}
		return value;
	}

	public void _0024DmE(int p1)
	{
		_0024dmE(p1).HasVotePoint = true;
		_0024qtb._0024wHd();
	}

	public void _0024emE(int p1)
	{
		_0024dmE(p1).VoteTime++;
		_0024qtb._0024wHd();
	}
}
