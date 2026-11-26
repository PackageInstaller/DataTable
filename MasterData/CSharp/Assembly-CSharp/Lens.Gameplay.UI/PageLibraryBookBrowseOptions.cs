using System;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageLibraryBookBrowseOptions : UIOptions
{
	public int SeriesId { get; set; }

	public int BookBrowseId { get; set; }

	public bool ForceShow { get; set; }

	public int ForceShowBookId { get; set; }

	public Action CloseCB { get; set; }
}
