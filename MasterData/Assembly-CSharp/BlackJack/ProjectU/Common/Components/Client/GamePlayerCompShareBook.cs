using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompShareBook : GamePlayerCompShareBookBase, IGamePlayerCompShareBook, IGamePlayerCompShareBookBase, IGamePlayerComp, IGamePlayerShareBookBase, IGamePlayerShareBook
{
	private IShareBookDataContainer _0024ifb;

	private IGamePlayerCompEventPipeBase _0024Ifb;

	public GamePlayerCompShareBook(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024ifb = m_dcBase as IShareBookDataContainer;
		_0024Ifb = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		return true;
	}

	public void _0024sBD(int p1)
	{
		if (_0024ifb._0024biE(p1))
		{
			_0024ifb._0024ciE(p1);
			m_compBasicCtxBase._0024kkD();
		}
	}

	public PictureAlbumState _0024SBD(int p1)
	{
		if (!_0024ifb._0024biE(p1))
		{
			return PictureAlbumState.Lock;
		}
		int p2 = 0;
		if (_0024ifb._0024diE(p1, out p2) > 0)
		{
			if (p2 > 0)
			{
				return PictureAlbumState.ShareAgain;
			}
			return PictureAlbumState.UnLock;
		}
		return PictureAlbumState.Share;
	}
}
