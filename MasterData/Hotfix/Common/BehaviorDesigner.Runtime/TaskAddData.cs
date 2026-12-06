using System.Collections.Generic;
using BehaviorDesigner.Runtime.Tasks;

namespace BehaviorDesigner.Runtime;

public class TaskAddData
{
	public class OverrideFieldValue
	{
		private object value;

		private int depth;

		public object Value => value;

		public int Depth => depth;

		public void Initialize(object v, int d)
		{
			value = v;
			depth = d;
		}

		public OverrideFieldValue()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xAA*/;
		}
	}

	public int parentIndex = -1;

	public int compositeParentIndex = -1;

	public HashSet<object> overiddenFields = new HashSet<object>();

	public int errorTask = -1;

	public string errorTaskName = string.Empty;

	public bool fromExternalTask;

	public ParentTask parentTask;

	public int depth;

	public Vector2 offset;

	public Dictionary<string, OverrideFieldValue> overrideFields;

	public void Initialize()
	{
		if (overrideFields != null)
		{
			foreach (KeyValuePair<string, OverrideFieldValue> overrideField in overrideFields)
			{
				ObjectPool.Return(overrideField);
			}
		}
		ObjectPool.Return(overrideFields);
		fromExternalTask = false;
		parentTask = null;
		parentIndex = -1;
		depth = 0;
		compositeParentIndex = -1;
		overrideFields = null;
	}
}
