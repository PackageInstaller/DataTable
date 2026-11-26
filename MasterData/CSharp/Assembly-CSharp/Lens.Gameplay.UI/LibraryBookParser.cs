using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class LibraryBookParser : IServerParser
{
	private LibraryBookStore mStore => StoreManager.GetStore<LibraryBookStore>();

	public void OnSyncBookInfo(int errorCode, SCReadHandbookInfoSync msgData)
	{
		mStore.OnSyncBookInfo(errorCode, msgData);
	}

	public void OnSyncBookReddotInfo(int errorCode, ReadHandbookId msgData)
	{
		mStore.OnSyncBookReddotInfo(errorCode, msgData);
	}

	public void Dispose()
	{
	}
}
