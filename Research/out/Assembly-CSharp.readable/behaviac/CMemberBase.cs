using System;

namespace behaviac;

public class CMemberBase
{
	protected string m_name;

	private float _0024qe = 1f;

	private CStringID _0024Qe;

	private string _0024re;

	public virtual Type MemberType => null;

	public string Name => m_name;

	public string InstanceName
	{
		get
		{
			return _0024re;
		}
		set
		{
			_0024re = value;
		}
	}

	public CMemberBase(string p1, MemberMetaInfoAttribute p2)
	{
		m_name = p1;
		_0024Qe._0024wc(p1);
		if (p2 != null)
		{
			_0024qe = p2.Range;
		}
		else
		{
			_0024qe = 1f;
		}
	}

	public virtual bool _0024CZc()
	{
		return false;
	}

	public float _0024zc()
	{
		return _0024qe;
	}

	public CStringID _0024Zc()
	{
		return _0024Qe;
	}

	public virtual string _0024dZc()
	{
		return null;
	}

	public virtual int _0024DZc()
	{
		return 0;
	}

	public virtual void _0024eZc(Agent p1, ISerializableNode p2)
	{
	}

	public virtual void _0024EZc(Agent p1, ISerializableNode p2)
	{
	}

	public virtual object _0024fZc(object p1)
	{
		return null;
	}

	public virtual void _0024FZc(object p1, object p2)
	{
	}
}
