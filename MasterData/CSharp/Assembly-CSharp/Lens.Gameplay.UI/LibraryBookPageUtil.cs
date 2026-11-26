using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;

namespace Lens.Gameplay.UI;

public static class LibraryBookPageUtil
{
	public const int NewsTypeLibraryBookReadingId = 20015;

	public static void ShowLibraryReadingPage(int seriesId)
	{
		TDLibrarySeries data = TDBaseTable<TDLibrarySeriesTable, TDLibrarySeries, int>.GetData(seriesId);
		if (!(data == null))
		{
			List<int> subId = data.subId;
			if (subId != null && subId.Count == 1 && subId.get_Item(0) == 20015)
			{
				UIManager.Open("pageLibraryBookNews");
				return;
			}
			PageLibraryBookBrowseOptions pageLibraryBookBrowseOptions = ClassManager.Get<PageLibraryBookBrowseOptions>();
			pageLibraryBookBrowseOptions.SeriesId = seriesId;
			pageLibraryBookBrowseOptions.BookBrowseId = 0;
			pageLibraryBookBrowseOptions.ForceShow = false;
			pageLibraryBookBrowseOptions.ForceShowBookId = 0;
			pageLibraryBookBrowseOptions.CloseCB = null;
			UIManager.Open("pageLibraryBookBrowse", pageLibraryBookBrowseOptions);
		}
	}

	public static void ShowLibraryReadingPageByReadingId(int readingId)
	{
		if (readingId == 20015)
		{
			UIManager.Open("pageLibraryBookNews");
			return;
		}
		PageLibraryBookBrowseOptions pageLibraryBookBrowseOptions = ClassManager.Get<PageLibraryBookBrowseOptions>();
		pageLibraryBookBrowseOptions.SeriesId = 0;
		pageLibraryBookBrowseOptions.BookBrowseId = readingId;
		pageLibraryBookBrowseOptions.ForceShow = false;
		pageLibraryBookBrowseOptions.ForceShowBookId = 0;
		pageLibraryBookBrowseOptions.CloseCB = null;
		UIManager.Open("pageLibraryBookBrowse", pageLibraryBookBrowseOptions);
	}
}
