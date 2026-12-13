using System.Collections.Generic;

namespace behaviac;

public abstract class BranchTask : BehaviorTask
{
	private BehaviorTask _0024AE;

	public override void _0024tYc()
	{
		base._0024tYc();
		_0024AE = null;
	}

	protected override bool _0024YYc(Agent _1)
	{
		return true;
	}

	protected override void _0024zYc(Agent _1, EBTStatus _1)
	{
	}

	public override void _0024WYc(Agent _1)
	{
	}

	private bool _0024XD(Agent _1, string _1, Dictionary<uint, IInstantiatedVariable> _1)
	{
		if (_0024AE != null)
		{
			_0024AE._0024qD();
			bool flag = _0024AE._0024xYc(_1, _1, _1);
			if (flag && _0024AE != null)
			{
				BranchTask branchTask = _0024AE._0024sD();
				while (branchTask != null && branchTask != this)
				{
					flag = branchTask._0024xYc(_1, _1, _1);
					if (!flag)
					{
						return false;
					}
					branchTask = branchTask._0024sD();
				}
			}
			return flag;
		}
		return false;
	}

	public override bool _0024xYc(Agent _1, string _1, Dictionary<uint, IInstantiatedVariable> _1)
	{
		if (m_node._0024Pd())
		{
			bool flag = true;
			if (_0024AE != null)
			{
				flag = _0024XD(_1, _1, _1);
			}
			if (flag)
			{
				flag = base._0024xYc(_1, _1, _1);
			}
			return flag;
		}
		return true;
	}

	private EBTStatus _0024yD(Agent _1, EBTStatus _1)
	{
		EBTStatus eBTStatus = _0024AE._0024lD(_1, _1);
		if (eBTStatus != EBTStatus.BT_RUNNING)
		{
			BranchTask branchTask = _0024AE._0024sD();
			_0024AE = null;
			while (branchTask != null)
			{
				eBTStatus = ((branchTask != this) ? branchTask._0024lD(_1, eBTStatus) : branchTask._0024yYc(_1, eBTStatus));
				if (eBTStatus == EBTStatus.BT_RUNNING)
				{
					return EBTStatus.BT_RUNNING;
				}
				if (branchTask == this)
				{
					break;
				}
				branchTask = branchTask._0024sD();
			}
		}
		return eBTStatus;
	}

	protected override EBTStatus _0024XYc(Agent _1, EBTStatus _1)
	{
		EBTStatus eBTStatus = EBTStatus.BT_INVALID;
		if (_0024AE != null)
		{
			return _0024yD(_1, _1);
		}
		return _0024yYc(_1, _1);
	}

	protected EBTStatus _0024YD(Agent _1, EBTStatus _1)
	{
		BranchTask branchTask = null;
		branchTask = ((!_0024AE._0024rD()._0024oYc()) ? _0024AE._0024sD() : ((BranchTask)_0024AE));
		_0024AE = null;
		return branchTask?._0024lD(_1, _1) ?? EBTStatus.BT_INVALID;
	}

	protected abstract void _0024Azc(BehaviorTask _1);

	public override BehaviorTask _0024VYc()
	{
		return _0024AE;
	}

	public override void _0024azc(BehaviorTask _1)
	{
		if (_1 != null)
		{
			if (_0024AE == null)
			{
				_0024AE = _1;
				_1._0024xD(_1: true);
			}
		}
		else if (m_status != EBTStatus.BT_RUNNING)
		{
			_0024AE = _1;
		}
	}
}
