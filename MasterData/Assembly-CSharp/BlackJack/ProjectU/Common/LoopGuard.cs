using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class LoopGuard : IDisposable
{
	[CompilerGenerated]
	private string _0024Wx;

	[CompilerGenerated]
	private string _0024xx;

	[CompilerGenerated]
	private int _0024Xx;

	[CompilerGenerated]
	private int _0024yx;

	private readonly Action<string, object[]> _0024Yx;

	private object[] _0024zx;

	private int _0024Zx;

	private int _0024aX;

	private bool _0024AX;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return _0024Wx;
		}
		[CompilerGenerated]
		private set
		{
			_0024Wx = value;
		}
	}

	public string Info
	{
		[CompilerGenerated]
		get
		{
			return _0024xx;
		}
		[CompilerGenerated]
		private set
		{
			_0024xx = value;
		}
	}

	public int Frequency
	{
		[CompilerGenerated]
		get
		{
			return _0024Xx;
		}
		[CompilerGenerated]
		private set
		{
			_0024Xx = value;
		}
	}

	public int LoopCount
	{
		[CompilerGenerated]
		get
		{
			return _0024yx;
		}
		[CompilerGenerated]
		private set
		{
			_0024yx = value;
		}
	}

	public LoopGuard(string _1, string _1, int _1, int _1, Action<string, object[]> _1, params object[] _1)
	{
		Name = _1;
		Frequency = _1;
		Info = _1;
		_0024Yx = _1;
		_0024Zx = _1;
		_0024aX = _1;
		_0024zx = _1;
	}

	public void Dispose()
	{
		if (_0024Zx > Frequency)
		{
			_0024Yx($"LoopGuard End name:{Name} loopCount: {LoopCount} isForceBreak:{_0024AX} info:{Info}", _0024zx);
		}
	}

	public void _0024Rdb()
	{
		LoopCount++;
		if (LoopCount >= _0024Zx)
		{
			_0024Sdb();
			_0024Zx += Frequency;
		}
	}

	public bool _0024sdb()
	{
		if (_0024aX == 0)
		{
			return false;
		}
		if (_0024AX)
		{
			return _0024AX;
		}
		_0024AX = LoopCount > _0024aX;
		return _0024AX;
	}

	private void _0024Sdb()
	{
		if (_0024Yx != null)
		{
			_0024Yx($"LoopGuard name:{Name} loopCount:{LoopCount}, Info {Info}", _0024zx);
		}
	}
}
