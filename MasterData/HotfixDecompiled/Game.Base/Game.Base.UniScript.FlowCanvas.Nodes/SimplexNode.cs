namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[SpoofAOT]
	[GraphType(EGraphType.Graph)]
	public abstract class SimplexNode
	{
		[NonSerialized]
		private string _name;

		[NonSerialized]
		private string _description;

		private ParameterInfo[] _parameters;

		protected FlowNode parentNode
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 1;
				FlowNode flowNode = default;
				SimplexNode simplexNode = default;
				while (true)
				{
					SimplexNode simplexNode2;
					FlowNode flowNode2;
					switch (num)
					{
					default:
						simplexNode2 = this;
						flowNode2 = value;
						if (TraceRt.On)
						{
							flowNode = flowNode2;
							simplexNode = simplexNode2;
							num = 0;
							break;
						}
						goto IL_0051;
					case 0:
						simplexNode2 = simplexNode;
						flowNode2 = flowNode;
						TraceRt.WO((flowNode2), (130362589));
						goto IL_0051;
					case 2:
						{
							simplexNode.<parentNode>k__BackingField = flowNode;
							return;
						}
						IL_0051:
						flowNode = flowNode2;
						simplexNode = simplexNode2;
						num = 2;
						break;
					}
				}
			}
		}

		public virtual string name
		{
			get
			{
				int num = 0;
				SimplexNode simplexNode5 = default;
				object obj3 = default;
				object obj = default;
				SimplexNode simplexNode = default;
				SimplexNode simplexNode4 = default;
				NameAttribute nameAttribute = default;
				while (true)
				{
					SimplexNode simplexNode2;
					object obj2;
					SimplexNode simplexNode3;
					string text;
					switch (num)
					{
					case 6:
						simplexNode2 = simplexNode5;
						obj2 = obj3;
						if (TraceRt.On)
						{
							obj = obj2;
							simplexNode = simplexNode2;
							num = 7;
							break;
						}
						goto IL_0125;
					case 2:
						simplexNode3 = simplexNode4;
						text = ((string)(((Type)(GetType())).FriendlyName((((byte)(0))) != 0))).SplitCamelCase();
						goto IL_0108;
					case 4:
						nameAttribute = ((Type)(GetType())).RTGetAttribute<NameAttribute>((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						if (nameAttribute == null)
						{
							simplexNode4 = this;
							num = 2;
						}
						else
						{
							simplexNode4 = this;
							num = 1;
						}
						break;
					default:
						if (string.IsNullOrEmpty(_name))
						{
							num = 4;
							break;
						}
						goto IL_0040;
					case 1:
						simplexNode3 = simplexNode4;
						text = nameAttribute.name;
						goto IL_0108;
					case 7:
						simplexNode2 = simplexNode;
						obj2 = obj;
						TraceRt.WO((obj2), (154850263));
						goto IL_0125;
					case 5:
						simplexNode._name = (string)obj;
						goto IL_0040;
					case 3:
						{
							return _name;
						}
						IL_0108:
						obj3 = text;
						simplexNode5 = simplexNode3;
						num = 6;
						break;
						IL_0040:
						num = 3;
						break;
						IL_0125:
						obj = obj2;
						simplexNode = simplexNode2;
						num = 5;
						break;
					}
				}
			}
		}

		public virtual string description
		{
			get
			{
				int num = 4;
				Game.Base.UniScript.CanvasCore.Design.DescriptionAttribute descriptionAttribute = default;
				SimplexNode simplexNode3 = default;
				SimplexNode simplexNode = default;
				object obj = default;
				object obj2 = default;
				SimplexNode simplexNode4 = default;
				while (true)
				{
					SimplexNode simplexNode2;
					string text;
					SimplexNode simplexNode5;
					object obj3;
					switch (num)
					{
					case 2:
						descriptionAttribute = ((Type)(GetType())).RTGetAttribute<Game.Base.UniScript.CanvasCore.Design.DescriptionAttribute>((((byte)(0))) != 0);
						if (descriptionAttribute == null)
						{
							simplexNode3 = this;
							num = 0;
						}
						else
						{
							simplexNode3 = this;
							num = 5;
						}
						break;
					case 0:
						simplexNode2 = simplexNode3;
						text = "No Description";
						goto IL_00e8;
					case 7:
						simplexNode5 = simplexNode;
						obj3 = obj;
						if (TraceRt.On)
						{
							obj2 = obj3;
							simplexNode4 = simplexNode5;
							num = 1;
							break;
						}
						goto IL_0105;
					case 1:
						simplexNode5 = simplexNode4;
						obj3 = obj2;
						TraceRt.WO((obj3), (279893167));
						goto IL_0105;
					case 6:
						simplexNode4._description = (string)obj2;
						goto IL_00b6;
					case 5:
						simplexNode2 = simplexNode3;
						text = descriptionAttribute.description;
						goto IL_00e8;
					default:
						if (string.IsNullOrEmpty(_description))
						{
							num = 2;
							break;
						}
						goto IL_00b6;
					case 3:
						{
							return _description;
						}
						IL_00e8:
						obj = text;
						simplexNode = simplexNode2;
						num = 7;
						break;
						IL_00b6:
						num = 3;
						break;
						IL_0105:
						obj2 = obj3;
						simplexNode4 = simplexNode5;
						num = 6;
						break;
					}
				}
			}
		}

		public ParameterInfo[] parameters
		{
			get
			{
				int num = 6;
				SimplexNode simplexNode = default;
				ParameterInfo[] array = default;
				SimplexNode simplexNode3 = default;
				SimplexNode simplexNode5 = default;
				ParameterInfo[] result = default;
				ParameterInfo[] array4 = default;
				MethodInfo method = default;
				while (true)
				{
					SimplexNode simplexNode4;
					ParameterInfo[] array3;
					SimplexNode simplexNode2;
					ParameterInfo[] array2;
					switch (num)
					{
					case 7:
						simplexNode4 = simplexNode;
						array3 = array;
						TraceRt.WO((array3), (ExprUtility.Add((-713549615), (888802701))));
						goto IL_0117;
					case 5:
						simplexNode2 = simplexNode3;
						array2 = new ParameterInfo[0];
						goto IL_00f9;
					default:
						num = ((_parameters != null) ? 4 : 3);
						break;
					case 0:
						simplexNode4 = simplexNode5;
						array3 = (result = array4);
						if (TraceRt.On)
						{
							array = array3;
							simplexNode = simplexNode4;
							num = 7;
							break;
						}
						goto IL_0117;
					case 4:
						return _parameters;
					case 3:
						method = GetType().GetMethod("Invoke", (BindingFlags)ExprUtility.Multiply((-1705688535), (-2088206810)));
						if (!(method != null))
						{
							simplexNode3 = this;
							num = 5;
						}
						else
						{
							simplexNode3 = this;
							num = 2;
						}
						break;
					case 2:
						simplexNode2 = simplexNode3;
						array2 = method.GetParameters();
						goto IL_00f9;
					case 1:
						{
							simplexNode._parameters = array;
							return result;
						}
						IL_0117:
						array = array3;
						simplexNode = simplexNode4;
						num = 1;
						break;
						IL_00f9:
						array4 = array2;
						simplexNode5 = simplexNode2;
						num = 0;
						break;
					}
				}
			}
		}

		public void RegisterPorts(FlowNode node)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_00f4;
			IL_00f4:
			num = 7;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			PropertyInfo propertyInfo = default;
			PropertyInfo[] properties = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0036;
				case 0:
					propertyInfo = properties[num2];
					if (propertyInfo.CanRead)
					{
						num = 1;
						continue;
					}
					goto IL_006d;
				case 7:
					((SimplexNode)(this)).parentNode = (FlowNode)(node);
					((SimplexNode)(this)).OnRegisterPorts((FlowNode)(node));
					properties = GetType().GetProperties((BindingFlags)(22));
					num2 = 0;
					goto IL_0036;
				case 1:
					if (!propertyInfo.GetGetMethod().IsVirtual)
					{
						num = 3;
						continue;
					}
					goto IL_006d;
				case 5:
					num = ((num2 < properties.Length) ? 0 : 4);
					continue;
				case 3:
					((FlowNode)(node)).TryAddPropertyValueOutput((PropertyInfo)(propertyInfo), (this));
					goto IL_006d;
				case 4:
					{
						((SimplexNode)(this)).OnRegisterExtraPorts((FlowNode)(node));
						return;
					}
					IL_0036:
					num = 5;
					continue;
					IL_006d:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((188992719));
			goto IL_00f4;
		}

		public void SetDefaultParameters(FlowNode node)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_0145;
			IL_0145:
			num = 4;
			goto IL_0008;
			IL_0008:
			ParameterInfo parameterInfo = default;
			ValueInput valueInput = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (parameterInfo.DefaultValue != null)
					{
						num = 6;
						continue;
					}
					goto IL_00cc;
				case 6:
					valueInput = ((FlowNode)(node)).GetInputPort((string)(parameterInfo.Name)) as ValueInput;
					if (valueInput != null)
					{
						num = 3;
						continue;
					}
					goto IL_00cc;
				case 2:
					parameterInfo = ((SimplexNode)(this)).parameters[num2];
					if (parameterInfo.IsOptional)
					{
						num = 0;
						continue;
					}
					goto IL_00cc;
				case 7:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0037;
				case 3:
					((ValueInput)(valueInput)).serializedValue = (parameterInfo.DefaultValue);
					goto IL_00cc;
				case 8:
					num2 = 0;
					goto IL_0037;
				case 4:
					if (((SimplexNode)(this)).parameters == null)
					{
						return;
					}
					num = 8;
					continue;
				case 1:
					{
						if (num2 < ((SimplexNode)(this)).parameters.Length)
						{
							num = 2;
							continue;
						}
						return;
					}
					IL_00cc:
					num = 7;
					continue;
					IL_0037:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((1525307420 ^ 0x5852777F));
			goto IL_0145;
		}

		protected abstract void OnRegisterPorts(FlowNode node);

		protected virtual void OnRegisterExtraPorts(FlowNode node)
		{
		}

		public virtual void OnGraphStarted()
		{
		}

		public virtual void OnGraphPaused()
		{
		}

		public virtual void OnGraphUnpaused()
		{
		}

		public virtual void OnGraphStoped()
		{
		}
	}
}
