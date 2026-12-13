using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ShareBookPictureAlbumInfo
{
	[CompilerGenerated]
	private Dictionary<int, bool> _0024tqA;

	public Dictionary<int, bool> UnlockedActivitys
	{
		[CompilerGenerated]
		get
		{
			return _0024tqA;
		}
		[CompilerGenerated]
		private set
		{
			_0024tqA = value;
		}
	}

	public ShareBookPictureAlbumInfo()
	{
		UnlockedActivitys = new Dictionary<int, bool>();
	}
}
