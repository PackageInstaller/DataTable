using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ShareBookPictureAlbumInfo
{
	[CompilerGenerated]
	private Dictionary<int, bool> _0024WrA;

	public Dictionary<int, bool> UnlockedActivitys
	{
		[CompilerGenerated]
		get
		{
			return _0024WrA;
		}
		[CompilerGenerated]
		private set
		{
			_0024WrA = value;
		}
	}

	public ShareBookPictureAlbumInfo()
	{
		UnlockedActivitys = new Dictionary<int, bool>();
	}
}
