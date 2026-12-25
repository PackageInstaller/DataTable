using System.Collections.Generic;

namespace behaviac;

public abstract class BranchTask : BehaviorTask
{
	private BehaviorTask _0024AE;

	public override void _0024oZc()
	{
		base._0024oZc();
		_0024AE = null;
	}

	protected override bool _0024TZc(Agent p1)
	{
		return true;
	}

	protected override void _0024uZc(Agent p1, EBTStatus p2)
	{
	}

	public override void _0024RZc(Agent p1)
	{
	}

	private bool _0024XD(Agent p1, string p2, Dictionary<uint, IInstantiatedVariable> p3)
	{
		if (_0024AE != null)
		{
			_0024AE._0024qD();
			bool flag = _0024AE._0024sZc(p1, p2, p3);
			if (flag && _0024AE != null)
			{
				BranchTask branchTask = _0024AE._0024sD();
				while (branchTask != null && branchTask != this)
				{
					flag = branchTask._0024sZc(p1, p2, p3);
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

	public override bool _0024sZc(Agent p1, string p2, Dictionary<uint, IInstantiatedVariable> p3)
	{
		if (m_node._0024Pd())
		{
			bool flag = true;
			if (_0024AE != null)
			{
				flag = _0024XD(p1, p2, p3);
			}
			if (flag)
			{
				flag = base._0024sZc(p1, p2, p3);
			}
			return flag;
		}
		return true;
	}

	private EBTStatus _0024yD(Agent p1, EBTStatus p2)
	{
		EBTStatus eBTStatus = _0024AE._0024lD(p1, p2);
		if (eBTStatus != EBTStatus.BT_RUNNING)
		{
			BranchTask branchTask = _0024AE._0024sD();
			_0024AE = null;
			while (branchTask != null)
			{
				eBTStatus = ((branchTask != this) ? branchTask._0024lD(p1, eBTStatus) : branchTask._0024tZc(p1, eBTStatus));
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

	protected override EBTStatus _0024SZc(Agent p1, EBTStatus p2)
	{
		EBTStatus eBTStatus = EBTStatus.BT_INVALID;
		if (_0024AE != null)
		{
			return _0024yD(p1, p2);
		}
		return _0024tZc(p1, p2);
	}

	protected EBTStatus _0024YD(Agent p1, EBTStatus p2)
	{
		BranchTask branchTask = null;
		branchTask = ((!_0024AE._0024rD()._0024jZc()) ? _0024AE._0024sD() : ((BranchTask)_0024AE));
		_0024AE = null;
		return branchTask?._0024lD(p1, p2) ?? EBTStatus.BT_INVALID;
	}

	protected abstract void _0024VZc(BehaviorTask p1);

	public override BehaviorTask _0024QZc()
	{
		return _0024AE;
	}

	public override void _0024vZc(BehaviorTask p1)
	{
		if (p1 != null)
		{
			if (_0024AE == null)
			{
				_0024AE = p1;
				p1._0024xD(p1: true);
			}
		}
		else if (m_status != EBTStatus.BT_RUNNING)
		{
			_0024AE = p1;
		}
	}
}
