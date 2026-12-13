using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PostDanmakuEntry
{
	[CompilerGenerated]
	private int _0024jeA;

	[CompilerGenerated]
	private string _0024JeA;

	public int Turn
	{
		[CompilerGenerated]
		get
		{
			return _0024jeA;
		}
		[CompilerGenerated]
		set
		{
			_0024jeA = value;
		}
	}

	public string Content
	{
		[CompilerGenerated]
		get
		{
			return _0024JeA;
		}
		[CompilerGenerated]
		set
		{
			_0024JeA = value;
		}
	}

	public void _0024rGb(int _1)
	{
		if (Content.Length > _1)
		{
			Content = Content.Substring(0, _1);
		}
	}
}
