using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class Buf
{
	[CompilerGenerated]
	private int _0024NBb;

	[CompilerGenerated]
	private int _0024oBb;

	[CompilerGenerated]
	private int _0024OBb;

	[CompilerGenerated]
	private int _0024pBb;

	[CompilerGenerated]
	private BuffStoreValue _0024PBb;

	public int BufInstanceId
	{
		[CompilerGenerated]
		get
		{
			return _0024NBb;
		}
		[CompilerGenerated]
		set
		{
			_0024NBb = value;
		}
	}

	public int BufId
	{
		[CompilerGenerated]
		get
		{
			return _0024oBb;
		}
		[CompilerGenerated]
		set
		{
			_0024oBb = value;
		}
	}

	public int Level
	{
		[CompilerGenerated]
		get
		{
			return _0024OBb;
		}
		[CompilerGenerated]
		set
		{
			_0024OBb = value;
		}
	}

	public int LifeTime
	{
		[CompilerGenerated]
		get
		{
			return _0024pBb;
		}
		[CompilerGenerated]
		set
		{
			_0024pBb = value;
		}
	}

	public BuffStoreValue StoreValue
	{
		[CompilerGenerated]
		get
		{
			return _0024PBb;
		}
		[CompilerGenerated]
		set
		{
			_0024PBb = value;
		}
	}

	public Buf(int _1, int _1)
	{
		BufInstanceId = _1;
		BufId = _1;
	}
}
