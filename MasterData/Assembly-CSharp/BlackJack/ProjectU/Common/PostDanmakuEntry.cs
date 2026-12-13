using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PostDanmakuEntry
{
	[CompilerGenerated]
	private int _0024meA;

	[CompilerGenerated]
	private string _0024MeA;

	public int Turn
	{
		[CompilerGenerated]
		get
		{
			return _0024meA;
		}
		[CompilerGenerated]
		set
		{
			_0024meA = value;
		}
	}

	public string Content
	{
		[CompilerGenerated]
		get
		{
			return _0024MeA;
		}
		[CompilerGenerated]
		set
		{
			_0024MeA = value;
		}
	}

	public void _0024TGb(int _1)
	{
		if (Content.Length > _1)
		{
			Content = Content.Substring(0, _1);
		}
	}
}
