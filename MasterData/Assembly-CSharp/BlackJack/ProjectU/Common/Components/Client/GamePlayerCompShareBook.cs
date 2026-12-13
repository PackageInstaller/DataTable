using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompShareBook : GamePlayerCompShareBookBase, IGamePlayerCompShareBook, IGamePlayerCompShareBookBase, IGamePlayerComp, IGamePlayerShareBookBase, IGamePlayerShareBook
{
	private IShareBookDataContainer _0024oCb;

	private IGamePlayerCompEventPipeBase _0024OCb;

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
		_0024oCb = m_dcBase as IShareBookDataContainer;
		_0024OCb = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		return true;
	}

	public void _0024gwd(int _1)
	{
		if (_0024oCb._0024caE(_1))
		{
			_0024oCb._0024daE(_1);
			m_compBasicCtxBase._0024JeD();
		}
	}

	public PictureAlbumState _0024Gwd(int _1)
	{
		if (!_0024oCb._0024caE(_1))
		{
			return PictureAlbumState.Lock;
		}
		int _2 = 0;
		if (_0024oCb._0024eaE(_1, out _2) > 0)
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
