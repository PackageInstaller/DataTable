using System.Collections.Generic;
using _0024a;

namespace behaviac;

public class Task : BehaviorNode
{
	public const string LOCAL_TASK_PARAM_PRE = "_$local_task_param_$_";

	protected IMethod m_task;

	protected bool m_bHTN;

	public bool IsHTN => m_bHTN;

	public int _0024aE(Method p1)
	{
		for (int i = 0; i < _0024Qd(); i++)
		{
			if (_0024rd(i) == p1)
			{
				return i;
			}
		}
		return -1;
	}

	public override bool _0024IZc(Agent p1, BehaviorTask p2)
	{
		if (!(p2._0024rD() is Task))
		{
			return false;
		}
		return base._0024IZc(p1, p2);
	}

	protected override BehaviorTask _0024HZc()
	{
		return new _0024e();
	}

	protected override void _0024gZc(int p1, string p2, List<property_t> p3)
	{
		base._0024gZc(p1, p2, p3);
		for (int i = 0; i < p3.Count; i++)
		{
			property_t property_t2 = p3.get_Item(i);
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
