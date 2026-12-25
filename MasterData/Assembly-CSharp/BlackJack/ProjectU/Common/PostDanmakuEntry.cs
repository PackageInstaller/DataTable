using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PostDanmakuEntry
{
	[CompilerGenerated]
	private int _0024eEA;

	[CompilerGenerated]
	private string _0024EEA;

	public int Turn
	{
		[CompilerGenerated]
		get
		{
			return _0024eEA;
		}
		[CompilerGenerated]
		set
		{
			_0024eEA = value;
		}
	}

	public string Content
	{
		[CompilerGenerated]
		get
		{
			return _0024EEA;
		}
		[CompilerGenerated]
		set
		{
			_0024EEA = value;
		}
	}

	public void _0024Zhb(int p1)
	{
		if (Content.Length > p1)
		{
			Content = Content.Substring(0, p1);
		}
	}
}
