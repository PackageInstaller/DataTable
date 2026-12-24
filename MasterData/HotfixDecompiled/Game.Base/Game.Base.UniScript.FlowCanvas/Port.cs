namespace Game.Base.UniScript.FlowCanvas
{
	[SpoofAOT]
	public abstract class Port
	{
		public enum BindStatus
		{
			Valid,
			Missing,
			InvalidCast
		}

		public FlowNode parent
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 1;
				Port port = default;
				FlowNode flowNode = default;
				while (true)
				{
					Port port2;
					FlowNode flowNode2;
					switch (num)
					{
					case 2:
						port2 = port;
						flowNode2 = flowNode;
						TraceRt.WO((flowNode2), (204104878));
						goto IL_004b;
					default:
						port2 = this;
						flowNode2 = value;
						if (TraceRt.On)
						{
							flowNode = flowNode2;
							port = port2;
							num = 2;
							break;
						}
						goto IL_004b;
					case 0:
						{
							port.<parent>k__BackingField = flowNode;
							return;
						}
						IL_004b:
						flowNode = flowNode2;
						port = port2;
						num = 0;
						break;
					}
				}
			}
		}

		public string ID
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 0;
				Port port = default;
				object obj = default;
				while (true)
				{
					Port port2;
					object obj2;
					switch (num)
					{
					case 2:
						port2 = port;
						obj2 = obj;
						TraceRt.WO((obj2), (306910415));
						goto IL_0051;
					default:
						port2 = this;
						obj2 = value;
						if (TraceRt.On)
						{
							obj = obj2;
							port = port2;
							num = 2;
							break;
						}
						goto IL_0051;
					case 1:
						{
							port.<ID>k__BackingField = (string)obj;
							return;
						}
						IL_0051:
						obj = obj2;
						port = port2;
						num = 1;
						break;
					}
				}
			}
		}

		public string name
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				Port port = default;
				object obj = default;
				while (true)
				{
					Port port2;
					object obj2;
					switch (num)
					{
					case 1:
						port2 = port;
						obj2 = obj;
						TraceRt.WO((obj2), (99975596));
						goto IL_004b;
					default:
						port2 = this;
						obj2 = value;
						if (TraceRt.On)
						{
							obj = obj2;
							port = port2;
							num = 1;
							break;
						}
						goto IL_004b;
					case 2:
						{
							port.<name>k__BackingField = (string)obj;
							return;
						}
						IL_004b:
						obj = obj2;
						port = port2;
						num = 2;
						break;
					}
				}
			}
		}

		public int connections
		{
			get;
			[CompilerGenerated]
			internal set
			{
				int num = 1;
				Port port = default;
				int num2 = default;
				while (true)
				{
					Port port2;
					int num3;
					switch (num)
					{
					case 2:
						port2 = port;
						num3 = TraceRt.WI((num2), (ExprUtility.Add((-1197794906), (1518350167))));
						goto IL_0059;
					default:
						port2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							port = port2;
							num = 2;
							break;
						}
						goto IL_0059;
					case 0:
						{
							port.<connections>k__BackingField = num2;
							return;
						}
						IL_0059:
						num2 = num3;
						port = port2;
						num = 0;
						break;
					}
				}
			}
		}

		public bool isConnected => ((Port)(this)).connections > 0;

		internal BindStatus bindStatus
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 2;
				int num2 = default;
				Port port = default;
				while (true)
				{
					Port port2;
					int num3;
					switch (num)
					{
					default:
						port2 = this;
						num3 = (int)value;
						if (TraceRt.On)
						{
							num2 = num3;
							port = port2;
							num = 1;
							break;
						}
						goto IL_004a;
					case 1:
						port2 = port;
						num3 = TraceRt.WI((num2), (72057573));
						goto IL_004a;
					case 0:
						{
							port.<bindStatus>k__BackingField = (BindStatus)num2;
							return;
						}
						IL_004a:
						num2 = num3;
						port = port2;
						num = 0;
						break;
					}
				}
			}
		}

		public abstract Type type { get; }

		public Port()
		{
		}

		public Port(FlowNode parent, string name, string ID)
		{
			((Port)(this)).parent = (FlowNode)(parent);
			((Port)(this)).name = (string)(name);
			((Port)(this)).ID = (string)(ID);
		}

		internal Port FlagMissing()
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
				((Port)(this)).bindStatus = (Port.BindStatus)(1);
				return this;
			}
			TraceRt.E0((78090044));
			goto IL_0040;
		}

		internal Port FlagInvalidCast()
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
				((Port)(this)).bindStatus = (Port.BindStatus)(2);
				return this;
			}
			TraceRt.E0((122870484));
			goto IL_0040;
		}

		internal Port FlagValid()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0021;
			IL_0021:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((Port)(this)).bindStatus = (Port.BindStatus)(0);
				return this;
			}
			TraceRt.E0((1995596873 ^ 0x62A7197F));
			goto IL_0021;
		}

		public bool CanAcceptConnections()
		{
						goto __obf_state_72_default;
			__obf_state_72_5:
				if (this is ValueInput)
				{
					goto __obf_state_72_7;
				}
				goto IL_007a;
			__obf_state_72_2:
				return (byte)(1) != 0;
			__obf_state_72_3:
				if (!(this is FlowInput))
				{
					goto __obf_state_72_5;
				}
				goto IL_0058;
			__obf_state_72_0:
				if (((Port)(this)).isConnected)
				{
					goto IL_0060;
				}
				goto IL_00b1;
			__obf_state_72_6:
				return (byte)(1) != 0;
			__obf_state_72_default:
				if (!(this is ValueOutput))
				{
					goto __obf_state_72_4;
				}
				goto IL_00b1;
			__obf_state_72_4:
				if (this is FlowOutput)
				{
					goto __obf_state_72_0;
				}
				goto IL_0060;
			__obf_state_72_7:
				if (!((Port)(this)).isConnected)
				{
					goto IL_0058;
				}
				goto IL_007a;
			__obf_state_72_8:
				{
					return (byte)(0) != 0;
				}
			IL_00b1:
				goto __obf_state_72_2;
			IL_0060:
				goto __obf_state_72_3;
			IL_007a:
				goto __obf_state_72_8;
			IL_0058:
				goto __obf_state_72_6;


		}

		public IEnumerable<BinderConnection> GetPortConnections()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((IEnumerable<BinderConnection>)(((IEnumerable)(((Node)(((Port)(this)).parent)).inConnections)).OfType<BinderConnection>())).Where((Func<BinderConnection, bool>)((Func<BinderConnection, bool>)((BinderConnection c) =>
					{
						int num2;
						if (TraceRt.On)
						{
							num2 = 0;
							goto IL_0008;
						}
						goto IL_0032;
						IL_0032:
						num2 = 1;
						goto IL_0008;
						IL_0008:
						switch (num2)
						{
						case 1:
							return ((BinderConnection)(c)).targetPort == this;
						}
						TraceRt.E0((381187366));
						goto IL_0032;
					})));
				default:
					num = (((Port)(this)).IsInputPort() ? 0 : 2);
					break;
				case 2:
					return ((IEnumerable<BinderConnection>)(((IEnumerable)(((Node)(((Port)(this)).parent)).outConnections)).OfType<BinderConnection>())).Where((Func<BinderConnection, bool>)((Func<BinderConnection, bool>)((BinderConnection c) =>
					{
						int num2;
						if (TraceRt.On)
						{
							num2 = 1;
							goto IL_0008;
						}
						goto IL_0020;
						IL_0020:
						num2 = 0;
						goto IL_0008;
						IL_0008:
						switch (num2)
						{
						case 0:
							return ((BinderConnection)(c)).sourcePort == this;
						}
						TraceRt.E0((536071080));
						goto IL_0020;
					})));
				}
			}
		}

		public BinderConnection GetFirstInputConnection()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_00b4;
			IL_00b4:
			num = 4;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			BinderConnection binderConnection = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00a9;
				case 2:
					binderConnection = ((Node)(((Port)(this)).parent)).inConnections[num2] as BinderConnection;
					if (binderConnection != null)
					{
						num = 3;
						continue;
					}
					goto IL_007d;
				case 3:
					if (((BinderConnection)(binderConnection)).targetPort == this)
					{
						return binderConnection;
					}
					goto IL_007d;
				case 5:
					if (num2 < ((Node)(((Port)(this)).parent)).inConnections.Count)
					{
						num = 2;
						continue;
					}
					return null;
				case 4:
					{
						num2 = 0;
						goto IL_00a9;
					}
					IL_00a9:
					num = 5;
					continue;
					IL_007d:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((523496005));
			goto IL_00b4;
		}

		public BinderConnection GetFirstOutputConnection()
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_0059;
			IL_0059:
			num = 1;
			goto IL_000b;
			IL_000b:
			BinderConnection binderConnection = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					binderConnection = ((Node)(((Port)(this)).parent)).outConnections[num2] as BinderConnection;
					if (binderConnection != null)
					{
						num = 2;
						continue;
					}
					goto IL_002b;
				case 2:
					if (((BinderConnection)(binderConnection)).sourcePort == this)
					{
						return binderConnection;
					}
					goto IL_002b;
				case 1:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0061;
				case 5:
					num2 += 1;
					goto IL_0061;
				case 0:
					{
						if (num2 < ((Node)(((Port)(this)).parent)).outConnections.Count)
						{
							num = 4;
							continue;
						}
						return null;
					}
					IL_002b:
					num = 5;
					continue;
					IL_0061:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((13802312));
			goto IL_0059;
		}

		public bool IsFlowPort()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return this is FlowOutput;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				num = ((this is FlowInput) ? 2 : 1);
			}
		}

		public bool IsValuePort()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return this is ValueOutput;
				case 2:
					return (byte)(1) != 0;
				}
				num = ((this is ValueInput) ? 2 : 0);
			}
		}

		public bool IsInputPort()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return this is ValueInput;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				num = ((this is FlowInput) ? 0 : 1);
			}
		}

		public bool IsOutputPort()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return this is ValueOutput;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				num = ((!(this is FlowOutput)) ? 2 : 0);
			}
		}

		public bool IsDelegate()
		{
			return ((Type)(typeof(Delegate))).RTIsAssignableFrom((Type)(((Port)(this)).type));
		}

		public bool IsEnumerableCollection()
		{
			return ((Type)(((Port)(this)).type)).IsEnumerableCollection();
		}

		public bool IsWild()
		{
			return ((Port)(this)).type == typeof(Wild);
		}

		public override string ToString()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return ((string)(((Port)(this)).name)).SplitCamelCase();
			}
			TraceRt.E0((ExprUtility.Multiply((315577843), (-330003245))));
			goto IL_0038;
		}
	}
}
