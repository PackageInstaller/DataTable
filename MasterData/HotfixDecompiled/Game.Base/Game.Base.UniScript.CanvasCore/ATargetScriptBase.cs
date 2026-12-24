namespace Game.Base.UniScript.CanvasCore
{
	public abstract class ATargetScriptBase : AScriptBase
	{
		public ValueInput<IUniAgent> owner;

		public T Owner<T>() where T : class
		{
			if (TraceRt.On)
			{
				TraceRt.E0((29167892));
			}
			return ((ValueInput<IUniAgent>)(owner)).value as T;
		}

		protected override void RegisterPorts()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0053;
			IL_0053:
			num = 2;
			goto IL_0008;
			IL_0008:
			ValueInput<IUniAgent> valueInput = default;
			ATargetScriptBase aTargetScriptBase = default;
			while (true)
			{
				ATargetScriptBase aTargetScriptBase2;
				ValueInput<IUniAgent> valueInput2;
				switch (num)
				{
				case 2:
					((FlowNode)(this)).RegisterPorts();
					aTargetScriptBase2 = this;
					valueInput2 = ((FlowNode)(this)).AddValueInput<IUniAgent>((string)("Owner"), (string)(""));
					if (TraceRt.On)
					{
						valueInput = valueInput2;
						aTargetScriptBase = aTargetScriptBase2;
						num = 1;
						continue;
					}
					goto IL_00a2;
				case 1:
					aTargetScriptBase2 = aTargetScriptBase;
					valueInput2 = valueInput;
					TraceRt.WO((valueInput2), (116429003));
					goto IL_00a2;
				case 3:
					{
						aTargetScriptBase.owner = valueInput;
						((ValueInput<IUniAgent>)(owner)).SetDefaultAndSerializedValue((IUniAgent)(((Node)(this)).graphAgent));
						return;
					}
					IL_00a2:
					valueInput = valueInput2;
					aTargetScriptBase = aTargetScriptBase2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((166876751));
			goto IL_0053;
		}

		public override void OnGraphStarted()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_002f;
			IL_002f:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((Node)(this)).OnGraphStarted();
				((ValueInput<IUniAgent>)(owner)).SetDefaultAndSerializedValue((IUniAgent)(((Node)(this)).graphAgent));
				return;
			}
			TraceRt.E0((160549442));
			goto IL_002f;
		}
	}
}
