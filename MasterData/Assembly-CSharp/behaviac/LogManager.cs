using System;
using System.IO;

namespace behaviac;

public class LogManager : IDisposable
{
	private static LogManager _0024ib;

	public static LogManager Instance
	{
		get
		{
			if (_0024ib == null)
			{
				new LogManager();
			}
			return _0024ib;
		}
	}

	public LogManager()
	{
		_0024ib = this;
	}

	public void Dispose()
	{
		_0024ib = null;
	}

	public void _0024ub(string _1)
	{
	}

	public void _0024Ub(Agent _1, string _1, EActionResult _1, LogMode _1)
	{
	}

	public void _0024vb()
	{
	}

	public void _0024Vb(Agent _1, string _1, string _1, string _1)
	{
	}

	public void _0024wb(Agent _1, string _1, long _1)
	{
	}

	public void _0024Wb(LogMode _1, string _1, string _1, params object[] _1)
	{
	}

	public void _0024xb(string _1, params object[] _1)
	{
	}

	public void _0024Xb(string _1, params object[] _1)
	{
	}

	public void _0024yb(Agent _1, string _1, object _1)
	{
	}

	public void _0024Yb(string _1, params object[] _1)
	{
		_0024Wb(LogMode.ELM_log, "warning", _1, _1);
	}

	public void _0024zb(string _1, params object[] _1)
	{
		_0024Wb(LogMode.ELM_log, "error", _1, _1);
	}

	public void _0024Zb(Agent _1)
	{
	}

	public void _0024aB()
	{
	}

	protected virtual StreamWriter _0024PTc(Agent _1)
	{
		return null;
	}

	private void _0024AB(Agent _1, string _1)
	{
	}
}
