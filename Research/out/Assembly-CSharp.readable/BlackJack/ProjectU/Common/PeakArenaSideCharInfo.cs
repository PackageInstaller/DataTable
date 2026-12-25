using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PeakArenaSideCharInfo
{
	[CompilerGenerated]
	private int _0024KnA;

	[CompilerGenerated]
	private int _0024lnA;

	[CompilerGenerated]
	private int _0024LnA;

	[CompilerGenerated]
	private int _0024mnA;

	[CompilerGenerated]
	private int _0024MnA;

	[CompilerGenerated]
	private int _0024nnA;

	[CompilerGenerated]
	private int _0024NnA;

	[CompilerGenerated]
	private int _0024onA;

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024KnA;
		}
		[CompilerGenerated]
		set
		{
			_0024KnA = value;
		}
	}

	public int SkinId
	{
		[CompilerGenerated]
		get
		{
			return _0024lnA;
		}
		[CompilerGenerated]
		set
		{
			_0024lnA = value;
		}
	}

	public int Level
	{
		[CompilerGenerated]
		get
		{
			return _0024LnA;
		}
		[CompilerGenerated]
		set
		{
			_0024LnA = value;
		}
	}

	public int Star
	{
		[CompilerGenerated]
		get
		{
			return _0024mnA;
		}
		[CompilerGenerated]
		set
		{
			_0024mnA = value;
		}
	}

	public int Damage
	{
		[CompilerGenerated]
		get
		{
			return _0024MnA;
		}
		[CompilerGenerated]
		set
		{
			_0024MnA = value;
		}
	}

	public int Heal
	{
		[CompilerGenerated]
		get
		{
			return _0024nnA;
		}
		[CompilerGenerated]
		set
		{
			_0024nnA = value;
		}
	}

	public int DefendDamage
	{
		[CompilerGenerated]
		get
		{
			return _0024NnA;
		}
		[CompilerGenerated]
		set
		{
			_0024NnA = value;
		}
	}

	public int KillNum
	{
		[CompilerGenerated]
		get
		{
			return _0024onA;
		}
		[CompilerGenerated]
		set
		{
			_0024onA = value;
		}
	}

	public override string ToString()
	{
		return $"SideChar: CharId={CharId}, SkinId={SkinId}, Lv={Level}, Star={Star}, Damage={Damage}, Heal={Heal}, Defend={DefendDamage}, KillNum={KillNum}";
	}
}
