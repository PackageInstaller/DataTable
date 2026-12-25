using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class Buf
{
	[CompilerGenerated]
	private int _0024lcb;

	[CompilerGenerated]
	private int _0024Lcb;

	[CompilerGenerated]
	private int _0024mcb;

	[CompilerGenerated]
	private int _0024Mcb;

	[CompilerGenerated]
	private BuffStoreValue _0024ncb;

	public int BufInstanceId
	{
		[CompilerGenerated]
		get
		{
			return _0024lcb;
		}
		[CompilerGenerated]
		set
		{
			_0024lcb = value;
		}
	}

	public int BufId
	{
		[CompilerGenerated]
		get
		{
			return _0024Lcb;
		}
		[CompilerGenerated]
		set
		{
			_0024Lcb = value;
		}
	}

	public int Level
	{
		[CompilerGenerated]
		get
		{
			return _0024mcb;
		}
		[CompilerGenerated]
		set
		{
			_0024mcb = value;
		}
	}

	public int LifeTime
	{
		[CompilerGenerated]
		get
		{
			return _0024Mcb;
		}
		[CompilerGenerated]
		set
		{
			_0024Mcb = value;
		}
	}

	public BuffStoreValue StoreValue
	{
		[CompilerGenerated]
		get
		{
			return _0024ncb;
		}
		[CompilerGenerated]
		set
		{
			_0024ncb = value;
		}
	}

	public Buf(int p1, int p2)
	{
		BufInstanceId = p1;
		BufId = p2;
	}
}
