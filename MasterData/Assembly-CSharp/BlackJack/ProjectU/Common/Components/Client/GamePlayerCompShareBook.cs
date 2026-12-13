using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompShareBook : GamePlayerCompShareBookBase, IGamePlayerCompShareBook, IGamePlayerCompShareBookBase, IGamePlayerComp, IGamePlayerShareBookBase, IGamePlayerShareBook
{
	private IShareBookDataContainer _0024KEb;

	private IGamePlayerCompEventPipeBase _0024lEb;

	public GamePlayerCompShareBook(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024KEb = m_dcBase as IShareBookDataContainer;
		_0024lEb = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		return true;
	}

	public void _0024qAD(int _1)
	{
		if (_0024KEb._0024KGE(_1))
		{
			_0024KEb._0024LGE(_1);
			m_compBasicCtxBase._0024ijD();
		}
	}

	public PictureAlbumState _0024QAD(int _1)
	{
		if (!_0024KEb._0024KGE(_1))
		{
			return PictureAlbumState.Lock;
		}
		int _2 = 0;
		if (_0024KEb._0024MGE(_1, out _2) > 0)
		{
			if (_2 > 0)
			{
				return PictureAlbumState.ShareAgain;
			}
			return PictureAlbumState.UnLock;
		}
		return PictureAlbumState.Share;
	}
}
