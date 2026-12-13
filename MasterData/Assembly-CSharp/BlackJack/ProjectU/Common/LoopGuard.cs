using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class LoopGuard : IDisposable
{
	[CompilerGenerated]
	private string _0024Tx;

	[CompilerGenerated]
	private string _0024ux;

	[CompilerGenerated]
	private int _0024Ux;

	[CompilerGenerated]
	private int _0024vx;

	private readonly Action<string, object[]> _0024Vx;

	private object[] _0024wx;

	private int _0024Wx;

	private int _0024xx;

	private bool _0024Xx;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return _0024Tx;
		}
		[CompilerGenerated]
		private set
		{
			_0024Tx = value;
		}
	}

	public string Info
	{
		[CompilerGenerated]
		get
		{
			return _0024ux;
		}
		[CompilerGenerated]
		private set
		{
			_0024ux = value;
		}
	}

	public int Frequency
	{
		[CompilerGenerated]
		get
		{
			return _0024Ux;
		}
		[CompilerGenerated]
		private set
		{
			_0024Ux = value;
		}
	}

	public int LoopCount
	{
		[CompilerGenerated]
		get
		{
			return _0024vx;
		}
		[CompilerGenerated]
		private set
		{
			_0024vx = value;
		}
	}

	public LoopGuard(string _1, string _1, int _1, int _1, Action<string, object[]> _1, params object[] _1)
	{
		Name = _1;
		Frequency = _1;
		Info = _1;
		_0024Vx = _1;
		_0024Wx = _1;
		_0024xx = _1;
		_0024wx = _1;
	}

	public void Dispose()
	{
		if (_0024Wx > Frequency)
		{
			_0024Vx($"LoopGuard End name:{Name} loopCount: {LoopCount} isForceBreak:{_0024Xx} info:{Info}", _0024wx);
		}
	}

	public void _0024qdb()
	{
		LoopCount++;
		if (LoopCount >= _0024Wx)
		{
			_0024rdb();
			_0024Wx += Frequency;
		}
	}

	public bool _0024Qdb()
	{
		if (_0024xx == 0)
		{
			return false;
		}
		if (_0024Xx)
		{
			return _0024Xx;
		}
		_0024Xx = LoopCount > _0024xx;
		return _0024Xx;
	}

	private void _0024rdb()
	{
		if (_0024Vx != null)
		{
			_0024Vx($"LoopGuard name:{Name} loopCount:{LoopCount}, Info {Info}", _0024wx);
		}
	}
}
