using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class Buf
{
	[CompilerGenerated]
	private int _0024sZA;

	[CompilerGenerated]
	private int _0024SZA;

	[CompilerGenerated]
	private int _0024tZA;

	[CompilerGenerated]
	private int _0024TZA;

	[CompilerGenerated]
	private BuffStoreValue _0024uZA;

	public int BufInstanceId
	{
		[CompilerGenerated]
		get
		{
			return _0024sZA;
		}
		[CompilerGenerated]
		set
		{
			_0024sZA = value;
		}
	}

	public int BufId
	{
		[CompilerGenerated]
		get
		{
			return _0024SZA;
		}
		[CompilerGenerated]
		set
		{
			_0024SZA = value;
		}
	}

	public int Level
	{
		[CompilerGenerated]
		get
		{
			return _0024tZA;
		}
		[CompilerGenerated]
		set
		{
			_0024tZA = value;
		}
	}

	public int LifeTime
	{
		[CompilerGenerated]
		get
		{
			return _0024TZA;
		}
		[CompilerGenerated]
		set
		{
			_0024TZA = value;
		}
	}

	public BuffStoreValue StoreValue
	{
		[CompilerGenerated]
		get
		{
			return _0024uZA;
		}
		[CompilerGenerated]
		set
		{
			_0024uZA = value;
		}
	}

	public Buf(int _1, int _1)
	{
		BufInstanceId = _1;
		BufId = _1;
	}
}
