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

	public void _0024ub(string p1)
	{
	}

	public void _0024Ub(Agent p1, string p2, EActionResult p3, LogMode p4)
	{
	}

	public void _0024vb()
	{
	}

	public void _0024Vb(Agent p1, string p2, string p3, string p4)
	{
	}

	public void _0024wb(Agent p1, string p2, long p3)
	{
	}

	public void _0024Wb(LogMode p1, string p2, string p3, params object[] p4)
	{
	}

	public void _0024xb(string p1, params object[] p2)
	{
	}

	public void _0024Xb(string p1, params object[] p2)
	{
	}

	public void _0024yb(Agent p1, string p2, object p3)
	{
	}

	public void _0024Yb(string p1, params object[] p2)
	{
		_0024Wb(LogMode.ELM_log, "warning", p1, p2);
	}

	public void _0024zb(string p1, params object[] p2)
	{
		_0024Wb(LogMode.ELM_log, "error", p1, p2);
	}

	public void _0024Zb(Agent p1)
	{
	}

	public void _0024aB()
	{
	}

	protected virtual StreamWriter _0024Gzc(Agent p1)
	{
		return null;
	}

	private void _0024AB(Agent p1, string p2)
	{
	}
}
