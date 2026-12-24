namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[DoNotList]
	public abstract class SimplexNodeWrapper : FlowNode, INodeIndex
	{
		[fsSerializeAs("NodeIndex")]
		[Name("节点编号", 0)]
		[Game.Base.UniScript.CanvasCore.Design.ShowIf("NodeIndexVisible", 1)]
		[MemoryPackOrder(98)]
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
				num = 3;
				goto IL_0008;
				IL_0008:
				int num2 = default;
				SimplexNodeWrapper simplexNodeWrapper = default;
				while (true)
				{
					SimplexNodeWrapper simplexNodeWrapper2;
					int num3;
					switch (num)
					{
					case 3:
						simplexNodeWrapper2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							simplexNodeWrapper = simplexNodeWrapper2;
							num = 1;
							continue;
						}
						goto IL_007a;
					case 1:
						simplexNodeWrapper2 = simplexNodeWrapper;
						num3 = TraceRt.WI((num2), (0x2F8B47DE ^ 682074763));
						goto IL_007a;
					case 2:
						{
							simplexNodeWrapper.nodeIndex = num2;
							return;
						}
						IL_007a:
						num2 = num3;
						simplexNodeWrapper = simplexNodeWrapper2;
						num = 2;
						continue;
					}
					break;
				}
				TraceRt.E1((487491175), (value));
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
			goto IL_0018;
			IL_0018:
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
			TraceRt.E0((308990851));
			goto IL_0018;
		}

		public static bool IsEnumTypeInferenceConnection(Port source, Port target)
		{
			int num;
			if (source != null && target != null)
			{
				num = 7;
				goto IL_0008;
			}
			goto IL_0034;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					if (SimplexNodeWrapper.IsEnumInferencePort((Port)(source)))
					{
						num = 5;
						continue;
					}
					goto IL_00d8;
				case 5:
					if (SimplexNodeWrapper.IsConcreteEnum((Type)(((Port)(target)).type)))
					{
						num = 3;
						continue;
					}
					goto IL_00d8;
				default:
					if (((Port)(source)).IsValuePort())
					{
						num = 8;
						continue;
					}
					break;
				case 4:
					num = (SimplexNodeWrapper.IsEnumInferencePort((Port)(target)) ? 1 : 0);
					continue;
				case 6:
					return (byte)(0) != 0;
				case 8:
					if (((Port)(target)).IsValuePort())
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					return (byte)(0) != 0;
				case 1:
					return SimplexNodeWrapper.IsConcreteEnum((Type)(((Port)(source)).type));
				case 3:
					{
						return (byte)(1) != 0;
					}
					IL_00d8:
					num = 4;
					continue;
				}
				break;
			}
			goto IL_0034;
			IL_0034:
			num = 6;
			goto IL_0008;
		}

		public static bool IsEnumInferencePort(Port port)
		{
			int num;
			if (port != null)
			{
				num = 9;
				goto IL_0009;
			}
			goto IL_0220;
			IL_0220:
			num = 12;
			goto IL_0009;
			IL_0009:
			Type type3 = default;
			Type type = default;
			Type genericTypeDefinition = default;
			Type type2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				case 14:
					type3 = ((Port)(port)).parent.GetType();
					if (type3.IsGenericType)
					{
						num = 11;
						continue;
					}
					goto IL_00b6;
				case 10:
					type = type3.GetGenericArguments()[0];
					if (type.IsGenericType)
					{
						num = 5;
						continue;
					}
					goto IL_00c2;
				case 13:
					return (byte)(0) != 0;
				case 8:
					if (genericTypeDefinition != typeof(IntToEnum<>))
					{
						num = 4;
						continue;
					}
					goto IL_00e6;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 12:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((type2 == typeof(EnumGenericPlaceholder)) ? 15 : 0);
					continue;
				case 15:
					return (byte)(1) != 0;
				case 11:
					if (type3.GetGenericTypeDefinition() != typeof(SimplexNodeWrapper<>))
					{
						goto IL_00b6;
					}
					num = 10;
					continue;
				case 0:
					return SimplexNodeWrapper.IsConcreteEnum((Type)(type2));
				case 6:
					type2 = type.GetGenericArguments()[0];
					num = ((((Port)(port)).type == type2) ? 3 : 7);
					continue;
				case 1:
					genericTypeDefinition = type.GetGenericTypeDefinition();
					if (genericTypeDefinition != typeof(EnumToInt<>))
					{
						num = 8;
						continue;
					}
					goto IL_00e6;
				case 5:
					if (type.GetGenericArguments().Length == ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 1;
						continue;
					}
					goto IL_00c2;
				case 7:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_00e6:
					num = 6;
					continue;
					IL_00b6:
					num = 2;
					continue;
					IL_00c2:
					num = 13;
					continue;
				}
				if (!(((Port)(port)).parent is SimplexNodeWrapper))
				{
					break;
				}
				num = 14;
			}
			goto IL_0220;
		}

		protected static bool IsConcreteEnum(Type type)
		{
						goto __obf_state_181_default;
			__obf_state_181_default:
				if (type != null)
				{
					goto __obf_state_181_1;
				}
				goto IL_0041;
			__obf_state_181_2:
				return type != typeof(EnumGenericPlaceholder);
			__obf_state_181_1:
				if (type.IsEnum)
				{
					goto __obf_state_181_2;
				}
				goto IL_0041;
			__obf_state_181_0:
				{
					return (byte)(0) != 0;
				}
			IL_0041:
				goto __obf_state_181_0;


		}
	}
}
