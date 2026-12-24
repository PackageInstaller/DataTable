namespace Game.Base.UniScript.CanvasCore
{
	public abstract class AScriptBase : FlowNode, IAwake, IScript, INodeIndex
	{
		[fsSerializeAs("NodeIndex")]
		[MemoryPackOrder(98)]
		[Name("节点编号", 0)]
		[Game.Base.UniScript.CanvasCore.Design.ShowIf("NodeIndexVisible", 1)]
		public int nodeIndex = -1;

		[MemoryPackIgnore]
		[fsHideInInspector]
		public int NodeIndex
		{
			get
			{
				return nodeIndex;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0020;
				IL_0020:
				num = 1;
				goto IL_0008;
				IL_0008:
				int num2 = default;
				AScriptBase aScriptBase = default;
				while (true)
				{
					AScriptBase aScriptBase2;
					int num3;
					switch (num)
					{
					case 1:
						aScriptBase2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							aScriptBase = aScriptBase2;
							num = 2;
							continue;
						}
						goto IL_007a;
					case 2:
						aScriptBase2 = aScriptBase;
						num3 = TraceRt.WI((num2), (406756615));
						goto IL_007a;
					case 3:
						{
							aScriptBase.nodeIndex = num2;
							return;
						}
						IL_007a:
						num2 = num3;
						aScriptBase = aScriptBase2;
						num = 3;
						continue;
					}
					break;
				}
				TraceRt.E1((430934357), (value));
				goto IL_0020;
			}
		}

		public bool NodeIndexVisible => NodeIndexUtil.ShowNodeIndexInInspector;

		public override void OnCreate(Graph assignedGraph)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((Node)(this)).OnCreate((Graph)(assignedGraph));
				NodeIndexUtil.AssignOnCreate((INodeIndex)(this), (Graph)(assignedGraph));
				return;
			}
			TraceRt.E0((420919525));
			goto IL_0020;
		}

		public override string ToString()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return ((Node)(this)).name;
			}
			TraceRt.E0((490463766));
			goto IL_0040;
		}
	}
}
