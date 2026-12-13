using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PeakArenaSideCharInfo
{
	[CompilerGenerated]
	private int _0024hmA;

	[CompilerGenerated]
	private int _0024HmA;

	[CompilerGenerated]
	private int _0024imA;

	[CompilerGenerated]
	private int _0024ImA;

	[CompilerGenerated]
	private int _0024jmA;

	[CompilerGenerated]
	private int _0024JmA;

	[CompilerGenerated]
	private int _0024kmA;

	[CompilerGenerated]
	private int _0024KmA;

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024hmA;
		}
		[CompilerGenerated]
		set
		{
			_0024hmA = value;
		}
	}

	public int SkinId
	{
		[CompilerGenerated]
		get
		{
			return _0024HmA;
		}
		[CompilerGenerated]
		set
		{
			_0024HmA = value;
		}
	}

	public int Level
	{
		[CompilerGenerated]
		get
		{
			return _0024imA;
		}
		[CompilerGenerated]
		set
		{
			_0024imA = value;
		}
	}

	public int Star
	{
		[CompilerGenerated]
		get
		{
			return _0024ImA;
		}
		[CompilerGenerated]
		set
		{
			_0024ImA = value;
		}
	}

	public int Damage
	{
		[CompilerGenerated]
		get
		{
			return _0024jmA;
		}
		[CompilerGenerated]
		set
		{
			_0024jmA = value;
		}
	}

	public int Heal
	{
		[CompilerGenerated]
		get
		{
			return _0024JmA;
		}
		[CompilerGenerated]
		set
		{
			_0024JmA = value;
		}
	}

	public int DefendDamage
	{
		[CompilerGenerated]
		get
		{
			return _0024kmA;
		}
		[CompilerGenerated]
		set
		{
			_0024kmA = value;
		}
	}

	public int KillNum
	{
		[CompilerGenerated]
		get
		{
			return _0024KmA;
		}
		[CompilerGenerated]
		set
		{
			_0024KmA = value;
		}
	}

	public override string ToString()
	{
		return $"SideChar: CharId={CharId}, SkinId={SkinId}, Lv={Level}, Star={Star}, Damage={Damage}, Heal={Heal}, Defend={DefendDamage}, KillNum={KillNum}";
	}
}
