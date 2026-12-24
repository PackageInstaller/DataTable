namespace Game.Base.UniScript.CanvasCore
{
	public abstract class AsyncNode : AGlobalScriptBase
	{
		public class Flag
		{
			private bool _cancel;

			public Action<AsyncNode, Flow> OnCancel;

			public ETCancellationToken GraphCancellationToken { get; }

			public bool Cancel => _cancel;

			public bool IsCanceled
			{
				get
				{
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 2:
							return ((ETCancellationToken)(((AsyncNode.Flag)(this)).GraphCancellationToken)).IsCancel();
						case 1:
							return (byte)(1) != 0;
						}
						num = ((!((AsyncNode.Flag)(this)).Cancel) ? 2 : 1);
					}
				}
			}

			public Flag(ETCancellationToken graphCancellationToken)
			{
				GraphCancellationToken = graphCancellationToken;
			}

			public void SetCancel(AsyncNode node, Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 3;
					goto IL_0008;
				}
				goto IL_002c;
				IL_002c:
				num = 4;
				goto IL_0008;
				IL_0008:
				Action<AsyncNode, Flow> action = default;
				Flag flag = default;
				int num2 = default;
				while (true)
				{
					Flag flag2;
					int num3;
					switch (num)
					{
					case 4:
					{
						Action<AsyncNode, Flow> onCancel = OnCancel;
						if (onCancel == null)
						{
							action = onCancel;
							num = 6;
						}
						else
						{
							action = onCancel;
							num = 1;
						}
						continue;
					}
					case 2:
						flag2 = flag;
						num3 = TraceRt.WI((num2), (371230843));
						goto IL_00ce;
					case 0:
						flag2 = this;
						num3 = 1;
						if (TraceRt.On)
						{
							num2 = num3;
							flag = flag2;
							num = 2;
							continue;
						}
						goto IL_00ce;
					case 6:
						num = 0;
						continue;
					case 1:
						action(node, f);
						goto case 6;
					case 5:
						{
							flag._cancel = (byte)num2 != 0;
							return;
						}
						IL_00ce:
						num2 = num3;
						flag = flag2;
						num = 5;
						continue;
					}
					break;
				}
				TraceRt.E0((44125464));
				goto IL_002c;
			}
		}

		[NonSerialized]
		[fsHideInInspector]
		public Flag Cancel;

		public FlowOutput End;

		public override bool blockOnPrepare => (byte)(1) != 0;

		public override void OnGraphStoped()
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_0033;
			IL_0033:
			num = 4;
			goto IL_0008;
			IL_0008:
			AsyncNode asyncNode2 = default;
			object obj2 = default;
			while (true)
			{
				AsyncNode asyncNode;
				object obj;
				switch (num)
				{
				case 4:
					if (Cancel != null)
					{
						num = 2;
						continue;
					}
					goto IL_009f;
				case 3:
					asyncNode2.Cancel = (Flag)obj2;
					goto IL_009f;
				case 2:
					asyncNode = this;
					obj = null;
					if (TraceRt.On)
					{
						obj2 = obj;
						asyncNode2 = asyncNode;
						num = 0;
						continue;
					}
					goto IL_00b7;
				case 0:
					asyncNode = asyncNode2;
					obj = obj2;
					TraceRt.WO((obj), (336261632));
					goto IL_00b7;
				case 1:
					{
						((FlowNode)(this)).OnGraphStoped();
						return;
					}
					IL_009f:
					num = 1;
					continue;
					IL_00b7:
					obj2 = obj;
					asyncNode2 = asyncNode;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((-1896821695), (-1651567569))));
			goto IL_0033;
		}
	}
}
