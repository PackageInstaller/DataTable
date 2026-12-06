using System;

namespace GameLogic.UI;

public class ComicManager : IDisposable
{
	public static readonly string PATH_COMIC_PAGE_RESOURCE = "Comic/ComicPage/";

	public static readonly string PATH_COMIC_PAGE = "/GameData/Resources/" + PATH_COMIC_PAGE_RESOURCE;

	public static readonly string PATH_COMIC_FRAME_MASK_RESOURCE = "Comic/ImageFrameMask/";

	public static readonly string PATH_COMIC_FRAME_MASK = "/GameData/Resources/" + PATH_COMIC_FRAME_MASK_RESOURCE;

	public static readonly string PATH_COMIC_FRAME_RIM_RESOURCE = "Comic/ImageFrameRim/";

	public static readonly string PATH_COMIC_FRAME_RIM = "/GameData/Resources/" + PATH_COMIC_FRAME_RIM_RESOURCE;

	public static readonly string PATH_COMIC_FRAME_BG_RESOURCE = "Comic/ImageFrameBG/";

	public static readonly string PATH_COMIC_FRAME_BG = "/GameData/Resources/" + PATH_COMIC_FRAME_BG_RESOURCE;

	public static readonly string PATH_COMIC_DIALOG_BG_RESOURCE = "Comic/ImageFrameDialogBg/";

	public static readonly string PATH_COMIC_DIALOG_BG = "/GameData/Resources/" + PATH_COMIC_DIALOG_BG_RESOURCE;

	public static readonly string PATH_COMIC_FRAME_ADDON_RESOURCE = "Comic/ImageFrameAddOn/";

	public static readonly string PATH_COMIC_FRAME_ADDON = "/GameData/Resources/" + PATH_COMIC_FRAME_ADDON_RESOURCE;

	private ComicManager()
	{
	}

	public void Dispose()
	{
	}
}
