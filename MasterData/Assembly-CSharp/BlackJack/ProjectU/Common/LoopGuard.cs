using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class LoopGuard : IDisposable
{
	[CompilerGenerated]
	private string _0024nX;

	[CompilerGenerated]
	private string _0024NX;

	[CompilerGenerated]
	private int _0024oX;

	[CompilerGenerated]
	private int _0024OX;

	private readonly Action<string, object[]> _0024pX;

	private object[] _0024PX;

	private int _0024qX;

	private int _0024QX;

	private bool _0024rX;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return _0024nX;
		}
		[CompilerGenerated]
		private set
		{
			_0024nX = value;
		}
	}

	public string Info
	{
		[CompilerGenerated]
		get
		{
			return _0024NX;
		}
		[CompilerGenerated]
		private set
		{
			_0024NX = value;
		}
	}

	public int Frequency
	{
		[CompilerGenerated]
		get
		{
			return _0024oX;
		}
		[CompilerGenerated]
		private set
		{
			_0024oX = value;
		}
	}

	public int LoopCount
	{
		[CompilerGenerated]
		get
		{
			return _0024OX;
		}
		[CompilerGenerated]
		private set
		{
			_0024OX = value;
		}
	}

	public LoopGuard(string p1, string p2, int p3, int p4, Action<string, object[]> p5, params object[] p6)
	{
		Name = p1;
		Frequency = p3;
		Info = p2;
		_0024pX = p5;
		_0024qX = p3;
		_0024QX = p4;
		_0024PX = p6;
	}

	public void Dispose()
	{
		if (_0024qX > Frequency)
		{
			_0024pX($"LoopGuard End name:{Name} loopCount: {LoopCount} isForceBreak:{_0024rX} info:{Info}", _0024PX);
		}
	}

	public void _0024xDb()
	{
		LoopCount++;
		if (LoopCount >= _0024qX)
		{
			_0024yDb();
			_0024qX += Frequency;
		}
	}

	public bool _0024XDb()
	{
		if (_0024QX == 0)
		{
			return false;
		}
		if (_0024rX)
		{
			return _0024rX;
		}
		_0024rX = LoopCount > _0024QX;
		return _0024rX;
	}

	private void _0024yDb()
	{
		if (_0024pX != null)
		{
			_0024pX($"LoopGuard name:{Name} loopCount:{LoopCount}, Info {Info}", _0024PX);
		}
	}
}
