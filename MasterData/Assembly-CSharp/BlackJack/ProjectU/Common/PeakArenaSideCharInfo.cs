using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PeakArenaSideCharInfo
{
	[CompilerGenerated]
	private int _0024RMA;

	[CompilerGenerated]
	private int _0024sMA;

	[CompilerGenerated]
	private int _0024SMA;

	[CompilerGenerated]
	private int _0024tMA;

	[CompilerGenerated]
	private int _0024TMA;

	[CompilerGenerated]
	private int _0024uMA;

	[CompilerGenerated]
	private int _0024UMA;

	[CompilerGenerated]
	private int _0024vMA;

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024RMA;
		}
		[CompilerGenerated]
		set
		{
			_0024RMA = value;
		}
	}

	public int SkinId
	{
		[CompilerGenerated]
		get
		{
			return _0024sMA;
		}
		[CompilerGenerated]
		set
		{
			_0024sMA = value;
		}
	}

	public int Level
	{
		[CompilerGenerated]
		get
		{
			return _0024SMA;
		}
		[CompilerGenerated]
		set
		{
			_0024SMA = value;
		}
	}

	public int Star
	{
		[CompilerGenerated]
		get
		{
			return _0024tMA;
		}
		[CompilerGenerated]
		set
		{
			_0024tMA = value;
		}
	}

	public int Damage
	{
		[CompilerGenerated]
		get
		{
			return _0024TMA;
		}
		[CompilerGenerated]
		set
		{
			_0024TMA = value;
		}
	}

	public int Heal
	{
		[CompilerGenerated]
		get
		{
			return _0024uMA;
		}
		[CompilerGenerated]
		set
		{
			_0024uMA = value;
		}
	}

	public int DefendDamage
	{
		[CompilerGenerated]
		get
		{
			return _0024UMA;
		}
		[CompilerGenerated]
		set
		{
			_0024UMA = value;
		}
	}

	public int KillNum
	{
		[CompilerGenerated]
		get
		{
			return _0024vMA;
		}
		[CompilerGenerated]
		set
		{
			_0024vMA = value;
		}
	}

	public override string ToString()
	{
		return $"SideChar: CharId={CharId}, SkinId={SkinId}, Lv={Level}, Star={Star}, Damage={Damage}, Heal={Heal}, Defend={DefendDamage}, KillNum={KillNum}";
	}
}
