using System.Collections.Generic;
using _0024a;

namespace behaviac;

public class Task : BehaviorNode
{
	public const string LOCAL_TASK_PARAM_PRE = "_$local_task_param_$_";

	protected IMethod m_task;

	protected bool m_bHTN;

	public bool IsHTN => m_bHTN;

	public int _0024aE(Method _1)
	{
		for (int i = 0; i < _0024Qd(); i++)
		{
			if (_0024rd(i) == _1)
			{
				return i;
			}
		}
		return -1;
	}

	public override bool _0024NYc(Agent _1, BehaviorTask _1)
	{
		if (!(_1._0024rD() is Task))
		{
			return false;
		}
		return base._0024NYc(_1, _1);
	}

	protected override BehaviorTask _0024MYc()
	{
		return new _0024e();
	}

	protected override void _0024lYc(int _1, string _1, List<property_t> _1)
	{
		base._0024lYc(_1, _1, _1);
		for (int i = 0; i < _1.Count; i++)
		{
			property_t property_t2 = _1.get_Item(i);
			if (property_t2.name == "Prototype")
			{
				m_task = AgentMeta._0024wB(property_t2.value);
			}
			else if (property_t2.name == "IsHTN")
			{
				m_bHTN = property_t2.value == "true";
			}
		}
	}
}
