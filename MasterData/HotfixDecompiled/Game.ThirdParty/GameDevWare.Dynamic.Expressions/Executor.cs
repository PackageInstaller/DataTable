namespace GameDevWare.Dynamic.Expressions
{
	internal static class Executor
	{
		private sealed class Closure
		{
			public readonly object[] Constants;

			public readonly object[] Locals;

			public Closure(object[] constants, object[] locals)
			{
				if (constants == null)
				{
					throw new ArgumentNullException("constants");
				}
				if (locals == null)
				{
					throw new ArgumentNullException("locals");
				}
				Constants = constants;
				Locals = locals;
			}

			public object Box<T>(T value)
			{
				return value;
			}

			public T Unbox<T>(object boxed)
			{
				if (boxed is T)
				{
					return (T)boxed;
				}
				return (T)System.Convert.ChangeType(boxed, typeof(T));
			}

			public bool Is<T>(object boxed)
			{
				return boxed is T;
			}
		}

		private sealed class ConstantsCollector : ExpressionVisitor
		{
			public readonly List<ConstantExpression> Constants = new List<ConstantExpression>();

			protected override Expression VisitConstant(ConstantExpression constantExpression)
			{
				Constants.Add(constantExpression);
				return constantExpression;
			}
		}

		private delegate object ExecuteFunc(Closure closure);

		private delegate object BinaryOperation(Closure closure, object left, object right);

		private delegate object UnaryOperation(Closure closure, object operand);

		private static class Intrinsic
		{
			private static readonly Dictionary<Type, Dictionary<int, Delegate>> Operations;

			private static readonly Dictionary<Type, Dictionary<Type, Delegate>> Convertions;

			static Intrinsic()
			{
				if (typeof(Intrinsic).Name == string.Empty)
				{
					op_Boolean.Not(null, null);
					op_Byte.Negate(null, null);
					op_SByte.Negate(null, null);
					op_Int16.Negate(null, null);
					op_UInt16.Negate(null, null);
					op_Int32.Negate(null, null);
					op_UInt32.Negate(null, null);
					op_Int64.Negate(null, null);
					op_UInt64.UnaryPlus(null, null);
					op_Single.Negate(null, null);
					op_Double.Negate(null, null);
					op_Decimal.Negate(null, null);
					op_Object.Equal(null, null, null);
					BinaryOperation(null, null, null, ExpressionType.Add, null);
					UnaryOperation(null, null, ExpressionType.Add, null);
					Convert(null, null, null, ExpressionType.Add, null);
				}
				string[] names = Enum.GetNames(typeof(ExpressionType));
				Array.Sort(names, StringComparer.Ordinal);
				Operations = new Dictionary<Type, Dictionary<int, Delegate>>();
				Type[] nestedTypes = typeof(Executor).GetNestedTypes(BindingFlags.NonPublic);
				foreach (Type type in nestedTypes)
				{
					if (!type.Name.StartsWith("op_", StringComparison.Ordinal))
					{
						continue;
					}
					Type type2 = Type.GetType("System." + type.Name.Substring(3), throwOnError: false);
					if (type2 == null)
					{
						continue;
					}
					Dictionary<int, Delegate> value = null;
					if (!Operations.TryGetValue(type2, out value))
					{
						value = (Operations[type2] = new Dictionary<int, Delegate>());
					}
					MethodInfo[] methods = type.GetMethods(BindingFlags.Static | BindingFlags.Public);
					foreach (MethodInfo methodInfo in methods)
					{
						if (Array.BinarySearch(names, methodInfo.Name) >= 0)
						{
							ExpressionType key = (ExpressionType)Enum.Parse(typeof(ExpressionType), methodInfo.Name);
							ParameterInfo[] parameters = methodInfo.GetParameters();
							Delegate value2 = ((parameters.Length == 3) ? ((MulticastDelegate)CreateBinaryOperationFn(methodInfo)) : ((MulticastDelegate)((parameters.Length == 2) ? CreateUnaryOperationFn(methodInfo) : null)));
							value[(int)key] = value2;
						}
					}
				}
				Convertions = new Dictionary<Type, Dictionary<Type, Delegate>>();
				nestedTypes = typeof(Executor).GetNestedTypes(BindingFlags.NonPublic);
				foreach (Type type3 in nestedTypes)
				{
					if (!type3.Name.StartsWith("op_", StringComparison.Ordinal))
					{
						continue;
					}
					Type type4 = Type.GetType("System." + type3.Name.Substring(3), throwOnError: false);
					if (type4 == null)
					{
						continue;
					}
					Dictionary<Type, Delegate> value3 = null;
					if (!Convertions.TryGetValue(type4, out value3))
					{
						value3 = (Convertions[type4] = new Dictionary<Type, Delegate>());
					}
					MethodInfo[] methods = type3.GetMethods(BindingFlags.Static | BindingFlags.Public);
					foreach (MethodInfo methodInfo2 in methods)
					{
						if (methodInfo2.Name.StartsWith("To", StringComparison.Ordinal))
						{
							Delegate value4 = CreateBinaryOperationFn(methodInfo2);
							Type type5 = Type.GetType("System." + methodInfo2.Name.Substring(2), throwOnError: false);
							if (!(type5 == null))
							{
								value3[type5] = value4;
							}
						}
					}
				}
			}

			public static object BinaryOperation(Closure closure, object left, object right, ExpressionType binaryOperationType, BinaryOperation userDefinedBinaryOperation)
			{
				if (closure == null)
				{
					throw new ArgumentNullException("closure");
				}
				Type type;
				if (left != null)
				{
					type = left.GetType();
				}
				else
				{
					type = ((right != null) ? right.GetType() : typeof(object));
				}
				Dictionary<int, Delegate> value = null;
				Delegate value2 = null;
				if (Operations.TryGetValue(type, out value) && value.TryGetValue((int)binaryOperationType, out value2))
				{
					return ((BinaryOperation)value2)(closure, left, right);
				}
				switch (binaryOperationType)
				{
				case ExpressionType.Equal:
					userDefinedBinaryOperation = (BinaryOperation)Operations[typeof(object)][13];
					break;
				case ExpressionType.NotEqual:
					userDefinedBinaryOperation = (BinaryOperation)Operations[typeof(object)][35];
					break;
				}
				if (userDefinedBinaryOperation == null)
				{
					throw new InvalidOperationException(string.Format(Resources.EXCEPTION_COMPIL_NOBINARYOPONTYPE, binaryOperationType, type));
				}
				return userDefinedBinaryOperation(closure, left, right);
			}

			public static object UnaryOperation(Closure closure, object operand, ExpressionType unaryOperationType, UnaryOperation userDefinedUnaryOperation)
			{
				if (closure == null)
				{
					throw new ArgumentNullException("closure");
				}
				Type type = ((operand != null) ? operand.GetType() : typeof(object));
				Dictionary<int, Delegate> value = null;
				Delegate value2 = null;
				if (Operations.TryGetValue(type, out value) && value.TryGetValue((int)unaryOperationType, out value2))
				{
					return ((UnaryOperation)value2)(closure, operand);
				}
				if (userDefinedUnaryOperation == null)
				{
					throw new InvalidOperationException(string.Format(Resources.EXCEPTION_COMPIL_NOUNARYOPONTYPE, unaryOperationType, type));
				}
				return userDefinedUnaryOperation(closure, operand);
			}

			public static object Convert(Closure closure, object value, Type toType, ExpressionType convertType, UnaryOperation userDefinedConvertOperation)
			{
				if (closure == null)
				{
					throw new ArgumentNullException("closure");
				}
				if (toType == null)
				{
					throw new ArgumentNullException("toType");
				}
				Type type = ((value != null) ? value.GetType() : typeof(object));
				Dictionary<Type, Delegate> value2 = null;
				Delegate value3 = null;
				if (Convertions.TryGetValue(type, out value2) && value2.TryGetValue(toType, out value3))
				{
					return ((BinaryOperation)value3)(closure, value, (convertType == ExpressionType.Convert) ? bool.FalseString : bool.TrueString);
				}
				if (userDefinedConvertOperation == null)
				{
					throw new InvalidOperationException(string.Format(Resources.EXCEPTION_COMPIL_NOCONVERTIONBETWEENTYPES, type, toType));
				}
				return userDefinedConvertOperation(closure, value);
			}
		}

		private static class op_Object
		{
			static op_Object()
			{
				if (typeof(op_Object).Name == string.Empty)
				{
					Default(null);
					Equal(null, null, null);
					NotEqual(null, null, null);
					ToObject(null, null, null);
					ToBoolean(null, null, null);
					ToSByte(null, null, null);
					ToByte(null, null, null);
					ToInt16(null, null, null);
					ToUInt16(null, null, null);
					ToInt32(null, null, null);
					ToUInt32(null, null, null);
					ToInt64(null, null, null);
					ToUInt64(null, null, null);
					ToSingle(null, null, null);
					ToDouble(null, null, null);
					ToDecimal(null, null, null);
				}
			}

			public static object Default(Closure closure)
			{
				return closure.Box<object>(null);
			}

			public static object Equal(Closure closure, object left, object right)
			{
				return closure.Box(object.Equals(closure.Unbox<object>(left), closure.Unbox<object>(right)));
			}

			public static object NotEqual(Closure closure, object left, object right)
			{
				return closure.Box(!object.Equals(closure.Unbox<object>(left), closure.Unbox<object>(right)));
			}

			public static object ToObject(Closure closure, object left, object isChecked)
			{
				return closure.Box(left);
			}

			public static object ToBoolean(Closure closure, object left, object isChecked)
			{
				return closure.Box(closure.Unbox<bool>(left));
			}

			public static object ToSByte(Closure closure, object left, object isChecked)
			{
				return closure.Box(closure.Unbox<sbyte>(left));
			}

			public static object ToByte(Closure closure, object left, object isChecked)
			{
				return closure.Box(closure.Unbox<byte>(left));
			}

			public static object ToInt16(Closure closure, object left, object isChecked)
			{
				return closure.Box(closure.Unbox<short>(left));
			}

			public static object ToUInt16(Closure closure, object left, object isChecked)
			{
				return closure.Box(closure.Unbox<ushort>(left));
			}

			public static object ToInt32(Closure closure, object left, object isChecked)
			{
				return closure.Box(closure.Unbox<int>(left));
			}

			public static object ToUInt32(Closure closure, object left, object isChecked)
			{
				return closure.Box(closure.Unbox<uint>(left));
			}

			public static object ToInt64(Closure closure, object left, object isChecked)
			{
				return closure.Box(closure.Unbox<long>(left));
			}

			public static object ToUInt64(Closure closure, object left, object isChecked)
			{
				return closure.Box(closure.Unbox<ulong>(left));
			}

			public static object ToSingle(Closure closure, object left, object isChecked)
			{
				return closure.Box(closure.Unbox<float>(left));
			}

			public static object ToDouble(Closure closure, object left, object isChecked)
			{
				return closure.Box(closure.Unbox<double>(left));
			}

			public static object ToDecimal(Closure closure, object left, object isChecked)
			{
				return closure.Box(closure.Unbox<decimal>(left));
			}
		}

		private static class op_Boolean
		{
			static op_Boolean()
			{
				if (typeof(op_Boolean).Name == string.Empty)
				{
					Default(null);
					Not(null, false);
					Equal(null, null, null);
					NotEqual(null, null, null);
					ToObject(null, null, null);
					ToBoolean(null, null, null);
				}
			}

			public static object Default(Closure closure)
			{
				return closure.Box(value: false);
			}

			public static object Not(Closure closure, object operand)
			{
				return closure.Box(!closure.Unbox<bool>(operand));
			}

			public static object Equal(Closure closure, object left, object right)
			{
				return closure.Box(object.Equals(closure.Unbox<bool>(left), closure.Unbox<bool>(right)));
			}

			public static object NotEqual(Closure closure, object left, object right)
			{
				return closure.Box(!object.Equals(closure.Unbox<bool>(left), closure.Unbox<bool>(right)));
			}

			public static object Or(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<bool>(left) | closure.Unbox<bool>(right));
			}

			public static object And(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<bool>(left) & closure.Unbox<bool>(right));
			}

			public static object ExclusiveOr(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<bool>(left) ^ closure.Unbox<bool>(right));
			}

			public static object AndAlso(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<bool>(left) && closure.Unbox<bool>(right));
			}

			public static object OrElse(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<bool>(left) || closure.Unbox<bool>(right));
			}

			public static object ToObject(Closure closure, object left, object _)
			{
				return closure.Box(left);
			}

			public static object ToBoolean(Closure closure, object left, object _)
			{
				return closure.Box(closure.Unbox<bool>(left));
			}
		}

		private static class op_Byte
		{
			static op_Byte()
			{
				if (typeof(op_Byte).Name == string.Empty)
				{
					Default(null);
					Negate(null, (byte)0);
					NegateChecked(null, null);
					UnaryPlus(null, null);
					Not(null, null);
					Add(null, null, null);
					AddChecked(null, null, null);
					And(null, null, null);
					Divide(null, null, null);
					Equal(null, null, null);
					ExclusiveOr(null, null, null);
					GreaterThan(null, null, null);
					GreaterThanOrEqual(null, null, null);
					LeftShift(null, null, null);
					Power(null, null, null);
					RightShift(null, null, null);
					LessThan(null, null, null);
					LessThanOrEqual(null, null, null);
					Modulo(null, null, null);
					Multiply(null, null, null);
					MultiplyChecked(null, null, null);
					NotEqual(null, null, null);
					Or(null, null, null);
					Subtract(null, null, null);
					SubtractChecked(null, null, null);
					ToObject(null, null, null);
					ToSByte(null, null, null);
					ToByte(null, null, null);
					ToInt16(null, null, null);
					ToUInt16(null, null, null);
					ToInt32(null, null, null);
					ToUInt32(null, null, null);
					ToInt64(null, null, null);
					ToUInt64(null, null, null);
					ToSingle(null, null, null);
					ToDouble(null, null, null);
					ToDecimal(null, null, null);
				}
			}

			public static object Default(Closure closure)
			{
				return closure.Box((byte)0);
			}

			public static object Negate(Closure closure, object operand)
			{
				return closure.Box((byte)(-closure.Unbox<byte>(operand)));
			}

			public static object NegateChecked(Closure closure, object operand)
			{
				return closure.Box((byte)checked(-closure.Unbox<byte>(operand)));
			}

			public static object UnaryPlus(Closure closure, object operand)
			{
				return closure.Box(closure.Unbox<byte>(operand));
			}

			public static object Not(Closure closure, object operand)
			{
				return closure.Box((byte)(~closure.Unbox<byte>(operand)));
			}

			public static object Add(Closure closure, object left, object right)
			{
				return closure.Box((byte)(closure.Unbox<byte>(left) + closure.Unbox<byte>(right)));
			}

			public static object AddChecked(Closure closure, object left, object right)
			{
				return closure.Box((byte)checked(closure.Unbox<byte>(left) + closure.Unbox<byte>(right)));
			}

			public static object And(Closure closure, object left, object right)
			{
				return closure.Box((byte)(closure.Unbox<byte>(left) & closure.Unbox<byte>(right)));
			}

			public static object Divide(Closure closure, object left, object right)
			{
				return closure.Box((byte)(closure.Unbox<byte>(left) / closure.Unbox<byte>(right)));
			}

			public static object Equal(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<byte>(left) == closure.Unbox<byte>(right));
			}

			public static object ExclusiveOr(Closure closure, object left, object right)
			{
				return closure.Box((byte)(closure.Unbox<byte>(left) ^ closure.Unbox<byte>(right)));
			}

			public static object GreaterThan(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<byte>(left) > closure.Unbox<byte>(right));
			}

			public static object GreaterThanOrEqual(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<byte>(left) >= closure.Unbox<byte>(right));
			}

			public static object LeftShift(Closure closure, object left, object right)
			{
				return closure.Box((byte)(closure.Unbox<byte>(left) << closure.Unbox<int>(right)));
			}

			public static object Power(Closure closure, object left, object right)
			{
				return closure.Box((byte)Math.Pow((int)closure.Unbox<byte>(left), closure.Unbox<double>(right)));
			}

			public static object RightShift(Closure closure, object left, object right)
			{
				return closure.Box((byte)(closure.Unbox<byte>(left) >> closure.Unbox<int>(right)));
			}

			public static object LessThan(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<byte>(left) < closure.Unbox<byte>(right));
			}

			public static object LessThanOrEqual(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<byte>(left) <= closure.Unbox<byte>(right));
			}

			public static object Modulo(Closure closure, object left, object right)
			{
				return closure.Box((byte)(closure.Unbox<byte>(left) % closure.Unbox<byte>(right)));
			}

			public static object Multiply(Closure closure, object left, object right)
			{
				return closure.Box((byte)(closure.Unbox<byte>(left) * closure.Unbox<byte>(right)));
			}

			public static object MultiplyChecked(Closure closure, object left, object right)
			{
				return closure.Box((byte)checked(closure.Unbox<byte>(left) * closure.Unbox<byte>(right)));
			}

			public static object NotEqual(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<byte>(left) != closure.Unbox<byte>(right));
			}

			public static object Or(Closure closure, object left, object right)
			{
				return closure.Box((byte)(closure.Unbox<byte>(left) | closure.Unbox<byte>(right)));
			}

			public static object Subtract(Closure closure, object left, object right)
			{
				return closure.Box((byte)(closure.Unbox<byte>(left) - closure.Unbox<byte>(right)));
			}

			public static object SubtractChecked(Closure closure, object left, object right)
			{
				return closure.Box((byte)checked(closure.Unbox<byte>(left) - closure.Unbox<byte>(right)));
			}

			public static object ToObject(Closure closure, object left, object isChecked)
			{
				return closure.Box(left);
			}

			public static object ToSByte(Closure closure, object left, object isChecked)
			{
				if (isChecked == bool.TrueString)
				{
					return closure.Box(checked((sbyte)closure.Unbox<byte>(left)));
				}
				return closure.Box((sbyte)closure.Unbox<byte>(left));
			}

			public static object ToByte(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box(closure.Unbox<byte>(left));
			}

			public static object ToInt16(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box((short)closure.Unbox<byte>(left));
			}

			public static object ToUInt16(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box((ushort)closure.Unbox<byte>(left));
			}

			public static object ToInt32(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box((int)closure.Unbox<byte>(left));
			}

			public static object ToUInt32(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box((uint)closure.Unbox<byte>(left));
			}

			public static object ToInt64(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box((long)closure.Unbox<byte>(left));
			}

			public static object ToUInt64(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box((ulong)closure.Unbox<byte>(left));
			}

			public static object ToSingle(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box((float)(int)closure.Unbox<byte>(left));
			}

			public static object ToDouble(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box((double)(int)closure.Unbox<byte>(left));
			}

			public static object ToDecimal(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box((decimal)closure.Unbox<byte>(left));
			}
		}

		private static class op_SByte
		{
			static op_SByte()
			{
				if (typeof(op_SByte).Name == string.Empty)
				{
					Default(null);
					Negate(null, (byte)0);
					NegateChecked(null, null);
					UnaryPlus(null, null);
					Not(null, null);
					Add(null, null, null);
					AddChecked(null, null, null);
					And(null, null, null);
					Divide(null, null, null);
					Equal(null, null, null);
					ExclusiveOr(null, null, null);
					GreaterThan(null, null, null);
					GreaterThanOrEqual(null, null, null);
					LeftShift(null, null, null);
					Power(null, null, null);
					RightShift(null, null, null);
					LessThan(null, null, null);
					LessThanOrEqual(null, null, null);
					Modulo(null, null, null);
					Multiply(null, null, null);
					MultiplyChecked(null, null, null);
					NotEqual(null, null, null);
					Or(null, null, null);
					Subtract(null, null, null);
					SubtractChecked(null, null, null);
					ToObject(null, null, null);
					ToSByte(null, null, null);
					ToByte(null, null, null);
					ToInt16(null, null, null);
					ToUInt16(null, null, null);
					ToInt32(null, null, null);
					ToUInt32(null, null, null);
					ToInt64(null, null, null);
					ToUInt64(null, null, null);
					ToSingle(null, null, null);
					ToDouble(null, null, null);
					ToDecimal(null, null, null);
				}
			}

			public static object Default(Closure closure)
			{
				return closure.Box((sbyte)0);
			}

			public static object Negate(Closure closure, object operand)
			{
				return closure.Box((sbyte)(-closure.Unbox<sbyte>(operand)));
			}

			public static object NegateChecked(Closure closure, object operand)
			{
				return closure.Box((sbyte)checked(-closure.Unbox<sbyte>(operand)));
			}

			public static object UnaryPlus(Closure closure, object operand)
			{
				return closure.Box(closure.Unbox<sbyte>(operand));
			}

			public static object Not(Closure closure, object operand)
			{
				return closure.Box((sbyte)(~closure.Unbox<sbyte>(operand)));
			}

			public static object Add(Closure closure, object left, object right)
			{
				return closure.Box((sbyte)(closure.Unbox<sbyte>(left) + closure.Unbox<sbyte>(right)));
			}

			public static object AddChecked(Closure closure, object left, object right)
			{
				return closure.Box((sbyte)checked(closure.Unbox<sbyte>(left) + closure.Unbox<sbyte>(right)));
			}

			public static object And(Closure closure, object left, object right)
			{
				return closure.Box((sbyte)(closure.Unbox<sbyte>(left) & closure.Unbox<sbyte>(right)));
			}

			public static object Divide(Closure closure, object left, object right)
			{
				return closure.Box((sbyte)(closure.Unbox<sbyte>(left) / closure.Unbox<sbyte>(right)));
			}

			public static object Equal(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<sbyte>(left) == closure.Unbox<sbyte>(right));
			}

			public static object ExclusiveOr(Closure closure, object left, object right)
			{
				return closure.Box((sbyte)(closure.Unbox<sbyte>(left) ^ closure.Unbox<sbyte>(right)));
			}

			public static object GreaterThan(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<sbyte>(left) > closure.Unbox<sbyte>(right));
			}

			public static object GreaterThanOrEqual(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<sbyte>(left) >= closure.Unbox<sbyte>(right));
			}

			public static object LeftShift(Closure closure, object left, object right)
			{
				return closure.Box((sbyte)(closure.Unbox<sbyte>(left) << closure.Unbox<int>(right)));
			}

			public static object Power(Closure closure, object left, object right)
			{
				return closure.Box((sbyte)Math.Pow(closure.Unbox<sbyte>(left), closure.Unbox<double>(right)));
			}

			public static object RightShift(Closure closure, object left, object right)
			{
				return closure.Box((sbyte)(closure.Unbox<sbyte>(left) >> closure.Unbox<int>(right)));
			}

			public static object LessThan(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<sbyte>(left) < closure.Unbox<sbyte>(right));
			}

			public static object LessThanOrEqual(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<sbyte>(left) <= closure.Unbox<sbyte>(right));
			}

			public static object Modulo(Closure closure, object left, object right)
			{
				return closure.Box((sbyte)(closure.Unbox<sbyte>(left) % closure.Unbox<sbyte>(right)));
			}

			public static object Multiply(Closure closure, object left, object right)
			{
				return closure.Box((sbyte)(closure.Unbox<sbyte>(left) * closure.Unbox<sbyte>(right)));
			}

			public static object MultiplyChecked(Closure closure, object left, object right)
			{
				return closure.Box((sbyte)checked(closure.Unbox<sbyte>(left) * closure.Unbox<sbyte>(right)));
			}

			public static object NotEqual(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<sbyte>(left) != closure.Unbox<sbyte>(right));
			}

			public static object Or(Closure closure, object left, object right)
			{
				return closure.Box((sbyte)(closure.Unbox<sbyte>(left) | closure.Unbox<sbyte>(right)));
			}

			public static object Subtract(Closure closure, object left, object right)
			{
				return closure.Box((sbyte)(closure.Unbox<sbyte>(left) - closure.Unbox<sbyte>(right)));
			}

			public static object SubtractChecked(Closure closure, object left, object right)
			{
				return closure.Box((sbyte)checked(closure.Unbox<sbyte>(left) - closure.Unbox<sbyte>(right)));
			}

			public static object ToObject(Closure closure, object left, object isChecked)
			{
				return closure.Box(left);
			}

			public static object ToSByte(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box(closure.Unbox<sbyte>(left));
			}

			public static object ToByte(Closure closure, object left, object isChecked)
			{
				if (isChecked == bool.TrueString)
				{
					return closure.Box(checked((byte)closure.Unbox<sbyte>(left)));
				}
				return closure.Box((byte)closure.Unbox<sbyte>(left));
			}

			public static object ToInt16(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box((short)closure.Unbox<sbyte>(left));
			}

			public static object ToUInt16(Closure closure, object left, object isChecked)
			{
				if (isChecked == bool.TrueString)
				{
					return closure.Box(checked((ushort)closure.Unbox<sbyte>(left)));
				}
				return closure.Box((ushort)closure.Unbox<sbyte>(left));
			}

			public static object ToInt32(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box((int)closure.Unbox<sbyte>(left));
			}

			public static object ToUInt32(Closure closure, object left, object isChecked)
			{
				if (isChecked == bool.TrueString)
				{
					return closure.Box(checked((uint)closure.Unbox<sbyte>(left)));
				}
				return closure.Box((uint)closure.Unbox<sbyte>(left));
			}

			public static object ToInt64(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box((long)closure.Unbox<sbyte>(left));
			}

			public static object ToUInt64(Closure closure, object left, object isChecked)
			{
				if (isChecked == bool.TrueString)
				{
					return closure.Box(checked((ulong)closure.Unbox<sbyte>(left)));
				}
				return closure.Box((ulong)closure.Unbox<sbyte>(left));
			}

			public static object ToSingle(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box((float)closure.Unbox<sbyte>(left));
			}

			public static object ToDouble(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box((double)closure.Unbox<sbyte>(left));
			}

			public static object ToDecimal(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box((decimal)closure.Unbox<sbyte>(left));
			}
		}

		private static class op_Int16
		{
			static op_Int16()
			{
				if (typeof(op_Int16).Name == string.Empty)
				{
					Default(null);
					Negate(null, (short)0);
					NegateChecked(null, null);
					UnaryPlus(null, null);
					Not(null, null);
					Add(null, null, null);
					AddChecked(null, null, null);
					And(null, null, null);
					Divide(null, null, null);
					Equal(null, null, null);
					ExclusiveOr(null, null, null);
					GreaterThan(null, null, null);
					GreaterThanOrEqual(null, null, null);
					LeftShift(null, null, null);
					Power(null, null, null);
					RightShift(null, null, null);
					LessThan(null, null, null);
					LessThanOrEqual(null, null, null);
					Modulo(null, null, null);
					Multiply(null, null, null);
					MultiplyChecked(null, null, null);
					NotEqual(null, null, null);
					Or(null, null, null);
					Subtract(null, null, null);
					SubtractChecked(null, null, null);
					ToObject(null, null, null);
					ToSByte(null, null, null);
					ToByte(null, null, null);
					ToInt16(null, null, null);
					ToUInt16(null, null, null);
					ToInt32(null, null, null);
					ToUInt32(null, null, null);
					ToInt64(null, null, null);
					ToUInt64(null, null, null);
					ToSingle(null, null, null);
					ToDouble(null, null, null);
					ToDecimal(null, null, null);
				}
			}

			public static object Default(Closure closure)
			{
				return closure.Box((short)0);
			}

			public static object Negate(Closure closure, object operand)
			{
				return closure.Box((short)(-closure.Unbox<short>(operand)));
			}

			public static object NegateChecked(Closure closure, object operand)
			{
				return closure.Box((short)checked(-closure.Unbox<short>(operand)));
			}

			public static object UnaryPlus(Closure closure, object operand)
			{
				return closure.Box(closure.Unbox<short>(operand));
			}

			public static object Not(Closure closure, object operand)
			{
				return closure.Box((short)(~closure.Unbox<short>(operand)));
			}

			public static object Add(Closure closure, object left, object right)
			{
				return closure.Box((short)(closure.Unbox<short>(left) + closure.Unbox<short>(right)));
			}

			public static object AddChecked(Closure closure, object left, object right)
			{
				return closure.Box((short)checked(closure.Unbox<short>(left) + closure.Unbox<short>(right)));
			}

			public static object And(Closure closure, object left, object right)
			{
				return closure.Box((short)(closure.Unbox<short>(left) & closure.Unbox<short>(right)));
			}

			public static object Divide(Closure closure, object left, object right)
			{
				return closure.Box((short)(closure.Unbox<short>(left) / closure.Unbox<short>(right)));
			}

			public static object Equal(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<short>(left) == closure.Unbox<short>(right));
			}

			public static object ExclusiveOr(Closure closure, object left, object right)
			{
				return closure.Box((short)(closure.Unbox<short>(left) ^ closure.Unbox<short>(right)));
			}

			public static object GreaterThan(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<short>(left) > closure.Unbox<short>(right));
			}

			public static object GreaterThanOrEqual(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<short>(left) >= closure.Unbox<short>(right));
			}

			public static object LeftShift(Closure closure, object left, object right)
			{
				return closure.Box((short)(closure.Unbox<short>(left) << closure.Unbox<int>(right)));
			}

			public static object Power(Closure closure, object left, object right)
			{
				return closure.Box((short)Math.Pow(closure.Unbox<short>(left), closure.Unbox<double>(right)));
			}

			public static object RightShift(Closure closure, object left, object right)
			{
				return closure.Box((short)(closure.Unbox<short>(left) >> closure.Unbox<int>(right)));
			}

			public static object LessThan(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<short>(left) < closure.Unbox<short>(right));
			}

			public static object LessThanOrEqual(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<short>(left) <= closure.Unbox<short>(right));
			}

			public static object Modulo(Closure closure, object left, object right)
			{
				return closure.Box((short)(closure.Unbox<short>(left) % closure.Unbox<short>(right)));
			}

			public static object Multiply(Closure closure, object left, object right)
			{
				return closure.Box((short)(closure.Unbox<short>(left) * closure.Unbox<short>(right)));
			}

			public static object MultiplyChecked(Closure closure, object left, object right)
			{
				return closure.Box((short)checked(closure.Unbox<short>(left) * closure.Unbox<short>(right)));
			}

			public static object NotEqual(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<short>(left) != closure.Unbox<short>(right));
			}

			public static object Or(Closure closure, object left, object right)
			{
				return closure.Box((short)(closure.Unbox<short>(left) | closure.Unbox<short>(right)));
			}

			public static object Subtract(Closure closure, object left, object right)
			{
				return closure.Box((short)(closure.Unbox<short>(left) - closure.Unbox<short>(right)));
			}

			public static object SubtractChecked(Closure closure, object left, object right)
			{
				return closure.Box((short)checked(closure.Unbox<short>(left) - closure.Unbox<short>(right)));
			}

			public static object ToObject(Closure closure, object left, object _)
			{
				return closure.Box(left);
			}

			public static object ToSByte(Closure closure, object left, object isChecked)
			{
				if (isChecked == bool.TrueString)
				{
					return closure.Box(checked((sbyte)closure.Unbox<short>(left)));
				}
				return closure.Box((sbyte)closure.Unbox<short>(left));
			}

			public static object ToByte(Closure closure, object left, object isChecked)
			{
				if (isChecked == bool.TrueString)
				{
					return closure.Box(checked((byte)closure.Unbox<short>(left)));
				}
				return closure.Box((byte)closure.Unbox<short>(left));
			}

			public static object ToInt16(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box(closure.Unbox<short>(left));
			}

			public static object ToUInt16(Closure closure, object left, object isChecked)
			{
				if (isChecked == bool.TrueString)
				{
					return closure.Box(checked((ushort)closure.Unbox<short>(left)));
				}
				return closure.Box((ushort)closure.Unbox<short>(left));
			}

			public static object ToInt32(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box((int)closure.Unbox<short>(left));
			}

			public static object ToUInt32(Closure closure, object left, object isChecked)
			{
				if (isChecked == bool.TrueString)
				{
					return closure.Box(checked((uint)closure.Unbox<short>(left)));
				}
				return closure.Box((uint)closure.Unbox<short>(left));
			}

			public static object ToInt64(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box((long)closure.Unbox<short>(left));
			}

			public static object ToUInt64(Closure closure, object left, object isChecked)
			{
				if (isChecked == bool.TrueString)
				{
					return closure.Box(checked((ulong)closure.Unbox<short>(left)));
				}
				return closure.Box((ulong)closure.Unbox<short>(left));
			}

			public static object ToSingle(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box((float)closure.Unbox<short>(left));
			}

			public static object ToDouble(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box((double)closure.Unbox<short>(left));
			}

			public static object ToDecimal(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box((decimal)closure.Unbox<short>(left));
			}
		}

		private static class op_UInt16
		{
			static op_UInt16()
			{
				if (typeof(op_UInt16).Name == string.Empty)
				{
					Default(null);
					Negate(null, (ushort)0);
					NegateChecked(null, null);
					UnaryPlus(null, null);
					Not(null, null);
					Add(null, null, null);
					AddChecked(null, null, null);
					And(null, null, null);
					Divide(null, null, null);
					Equal(null, null, null);
					ExclusiveOr(null, null, null);
					GreaterThan(null, null, null);
					GreaterThanOrEqual(null, null, null);
					LeftShift(null, null, null);
					Power(null, null, null);
					RightShift(null, null, null);
					LessThan(null, null, null);
					LessThanOrEqual(null, null, null);
					Modulo(null, null, null);
					Multiply(null, null, null);
					MultiplyChecked(null, null, null);
					NotEqual(null, null, null);
					Or(null, null, null);
					Subtract(null, null, null);
					SubtractChecked(null, null, null);
					ToObject(null, null, null);
					ToSByte(null, null, null);
					ToByte(null, null, null);
					ToInt16(null, null, null);
					ToUInt16(null, null, null);
					ToInt32(null, null, null);
					ToUInt32(null, null, null);
					ToInt64(null, null, null);
					ToUInt64(null, null, null);
					ToSingle(null, null, null);
					ToDouble(null, null, null);
					ToDecimal(null, null, null);
				}
			}

			public static object Default(Closure closure)
			{
				return closure.Box((ushort)0);
			}

			public static object Negate(Closure closure, object operand)
			{
				return closure.Box((ushort)(-closure.Unbox<ushort>(operand)));
			}

			public static object NegateChecked(Closure closure, object operand)
			{
				return closure.Box((ushort)checked(-closure.Unbox<ushort>(operand)));
			}

			public static object UnaryPlus(Closure closure, object operand)
			{
				return closure.Box(closure.Unbox<ushort>(operand));
			}

			public static object Not(Closure closure, object operand)
			{
				return closure.Box((ushort)(~closure.Unbox<ushort>(operand)));
			}

			public static object Add(Closure closure, object left, object right)
			{
				return closure.Box((ushort)(closure.Unbox<ushort>(left) + closure.Unbox<ushort>(right)));
			}

			public static object AddChecked(Closure closure, object left, object right)
			{
				return closure.Box((ushort)checked(closure.Unbox<ushort>(left) + closure.Unbox<ushort>(right)));
			}

			public static object And(Closure closure, object left, object right)
			{
				return closure.Box((ushort)(closure.Unbox<ushort>(left) & closure.Unbox<ushort>(right)));
			}

			public static object Divide(Closure closure, object left, object right)
			{
				return closure.Box((ushort)(closure.Unbox<ushort>(left) / closure.Unbox<ushort>(right)));
			}

			public static object Equal(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<ushort>(left) == closure.Unbox<ushort>(right));
			}

			public static object ExclusiveOr(Closure closure, object left, object right)
			{
				return closure.Box((ushort)(closure.Unbox<ushort>(left) ^ closure.Unbox<ushort>(right)));
			}

			public static object GreaterThan(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<ushort>(left) > closure.Unbox<ushort>(right));
			}

			public static object GreaterThanOrEqual(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<ushort>(left) >= closure.Unbox<ushort>(right));
			}

			public static object LeftShift(Closure closure, object left, object right)
			{
				return closure.Box((ushort)(closure.Unbox<ushort>(left) << closure.Unbox<int>(right)));
			}

			public static object Power(Closure closure, object left, object right)
			{
				return closure.Box((ushort)Math.Pow((int)closure.Unbox<ushort>(left), closure.Unbox<double>(right)));
			}

			public static object RightShift(Closure closure, object left, object right)
			{
				return closure.Box((ushort)(closure.Unbox<ushort>(left) >> closure.Unbox<int>(right)));
			}

			public static object LessThan(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<ushort>(left) < closure.Unbox<ushort>(right));
			}

			public static object LessThanOrEqual(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<ushort>(left) <= closure.Unbox<ushort>(right));
			}

			public static object Modulo(Closure closure, object left, object right)
			{
				return closure.Box((ushort)(closure.Unbox<ushort>(left) % closure.Unbox<ushort>(right)));
			}

			public static object Multiply(Closure closure, object left, object right)
			{
				return closure.Box((ushort)(closure.Unbox<ushort>(left) * closure.Unbox<ushort>(right)));
			}

			public static object MultiplyChecked(Closure closure, object left, object right)
			{
				return closure.Box((ushort)checked(closure.Unbox<ushort>(left) * closure.Unbox<ushort>(right)));
			}

			public static object NotEqual(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<ushort>(left) != closure.Unbox<ushort>(right));
			}

			public static object Or(Closure closure, object left, object right)
			{
				return closure.Box((ushort)(closure.Unbox<ushort>(left) | closure.Unbox<ushort>(right)));
			}

			public static object Subtract(Closure closure, object left, object right)
			{
				return closure.Box((ushort)(closure.Unbox<ushort>(left) - closure.Unbox<ushort>(right)));
			}

			public static object SubtractChecked(Closure closure, object left, object right)
			{
				return closure.Box((ushort)checked(closure.Unbox<ushort>(left) - closure.Unbox<ushort>(right)));
			}

			public static object ToObject(Closure closure, object left, object _)
			{
				return closure.Box(left);
			}

			public static object ToSByte(Closure closure, object left, object isChecked)
			{
				if (isChecked == bool.TrueString)
				{
					return closure.Box(checked((sbyte)closure.Unbox<ushort>(left)));
				}
				return closure.Box((sbyte)closure.Unbox<ushort>(left));
			}

			public static object ToByte(Closure closure, object left, object isChecked)
			{
				if (isChecked == bool.TrueString)
				{
					return closure.Box(checked((byte)closure.Unbox<ushort>(left)));
				}
				return closure.Box((byte)closure.Unbox<ushort>(left));
			}

			public static object ToInt16(Closure closure, object left, object isChecked)
			{
				if (isChecked == bool.TrueString)
				{
					return closure.Box(checked((short)closure.Unbox<ushort>(left)));
				}
				return closure.Box((short)closure.Unbox<ushort>(left));
			}

			public static object ToUInt16(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box(closure.Unbox<ushort>(left));
			}

			public static object ToInt32(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box((int)closure.Unbox<ushort>(left));
			}

			public static object ToUInt32(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box((uint)closure.Unbox<ushort>(left));
			}

			public static object ToInt64(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box((long)closure.Unbox<ushort>(left));
			}

			public static object ToUInt64(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box((ulong)closure.Unbox<ushort>(left));
			}

			public static object ToSingle(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box((float)(int)closure.Unbox<ushort>(left));
			}

			public static object ToDouble(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box((double)(int)closure.Unbox<ushort>(left));
			}

			public static object ToDecimal(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box((decimal)closure.Unbox<ushort>(left));
			}
		}

		private static class op_Int32
		{
			static op_Int32()
			{
				if (typeof(op_Int32).Name == string.Empty)
				{
					Default(null);
					Negate(null, 0);
					NegateChecked(null, null);
					UnaryPlus(null, null);
					Not(null, null);
					Add(null, null, null);
					AddChecked(null, null, null);
					And(null, null, null);
					Divide(null, null, null);
					Equal(null, null, null);
					ExclusiveOr(null, null, null);
					GreaterThan(null, null, null);
					GreaterThanOrEqual(null, null, null);
					LeftShift(null, null, null);
					Power(null, null, null);
					RightShift(null, null, null);
					LessThan(null, null, null);
					LessThanOrEqual(null, null, null);
					Modulo(null, null, null);
					Multiply(null, null, null);
					MultiplyChecked(null, null, null);
					NotEqual(null, null, null);
					Or(null, null, null);
					Subtract(null, null, null);
					SubtractChecked(null, null, null);
					ToObject(null, null, null);
					ToSByte(null, null, null);
					ToByte(null, null, null);
					ToInt16(null, null, null);
					ToUInt16(null, null, null);
					ToInt32(null, null, null);
					ToUInt32(null, null, null);
					ToInt64(null, null, null);
					ToUInt64(null, null, null);
					ToSingle(null, null, null);
					ToDouble(null, null, null);
					ToDecimal(null, null, null);
				}
			}

			public static object Default(Closure closure)
			{
				return closure.Box(0);
			}

			public static object Negate(Closure closure, object operand)
			{
				return closure.Box(-closure.Unbox<int>(operand));
			}

			public static object NegateChecked(Closure closure, object operand)
			{
				return closure.Box(checked(-closure.Unbox<int>(operand)));
			}

			public static object UnaryPlus(Closure closure, object operand)
			{
				return closure.Box(closure.Unbox<int>(operand));
			}

			public static object Not(Closure closure, object operand)
			{
				return closure.Box(~closure.Unbox<int>(operand));
			}

			public static object Add(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<int>(left) + closure.Unbox<int>(right));
			}

			public static object AddChecked(Closure closure, object left, object right)
			{
				return closure.Box(checked(closure.Unbox<int>(left) + closure.Unbox<int>(right)));
			}

			public static object And(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<int>(left) & closure.Unbox<int>(right));
			}

			public static object Divide(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<int>(left) / closure.Unbox<int>(right));
			}

			public static object Equal(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<int>(left) == closure.Unbox<int>(right));
			}

			public static object ExclusiveOr(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<int>(left) ^ closure.Unbox<int>(right));
			}

			public static object GreaterThan(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<int>(left) > closure.Unbox<int>(right));
			}

			public static object GreaterThanOrEqual(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<int>(left) >= closure.Unbox<int>(right));
			}

			public static object LeftShift(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<int>(left) << closure.Unbox<int>(right));
			}

			public static object Power(Closure closure, object left, object right)
			{
				return closure.Box((int)Math.Pow(closure.Unbox<int>(left), closure.Unbox<double>(right)));
			}

			public static object RightShift(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<int>(left) >> closure.Unbox<int>(right));
			}

			public static object LessThan(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<int>(left) < closure.Unbox<int>(right));
			}

			public static object LessThanOrEqual(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<int>(left) <= closure.Unbox<int>(right));
			}

			public static object Modulo(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<int>(left) % closure.Unbox<int>(right));
			}

			public static object Multiply(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<int>(left) * closure.Unbox<int>(right));
			}

			public static object MultiplyChecked(Closure closure, object left, object right)
			{
				return closure.Box(checked(closure.Unbox<int>(left) * closure.Unbox<int>(right)));
			}

			public static object NotEqual(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<int>(left) != closure.Unbox<int>(right));
			}

			public static object Or(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<int>(left) | closure.Unbox<int>(right));
			}

			public static object Subtract(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<int>(left) - closure.Unbox<int>(right));
			}

			public static object SubtractChecked(Closure closure, object left, object right)
			{
				return closure.Box(checked(closure.Unbox<int>(left) - closure.Unbox<int>(right)));
			}

			public static object ToObject(Closure closure, object left, object _)
			{
				return closure.Box(left);
			}

			public static object ToSByte(Closure closure, object left, object isChecked)
			{
				if (isChecked == bool.TrueString)
				{
					return closure.Box(checked((sbyte)closure.Unbox<int>(left)));
				}
				return closure.Box((sbyte)closure.Unbox<int>(left));
			}

			public static object ToByte(Closure closure, object left, object isChecked)
			{
				if (isChecked == bool.TrueString)
				{
					return closure.Box(checked((byte)closure.Unbox<int>(left)));
				}
				return closure.Box((byte)closure.Unbox<int>(left));
			}

			public static object ToInt16(Closure closure, object left, object isChecked)
			{
				if (isChecked == bool.TrueString)
				{
					return closure.Box(checked((short)closure.Unbox<int>(left)));
				}
				return closure.Box((short)closure.Unbox<int>(left));
			}

			public static object ToUInt16(Closure closure, object left, object isChecked)
			{
				if (isChecked == bool.TrueString)
				{
					return closure.Box(checked((ushort)closure.Unbox<int>(left)));
				}
				return closure.Box((ushort)closure.Unbox<int>(left));
			}

			public static object ToInt32(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box(closure.Unbox<int>(left));
			}

			public static object ToUInt32(Closure closure, object left, object isChecked)
			{
				if (isChecked == bool.TrueString)
				{
					return closure.Box(checked((uint)closure.Unbox<int>(left)));
				}
				return closure.Box((uint)closure.Unbox<int>(left));
			}

			public static object ToInt64(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box((long)closure.Unbox<int>(left));
			}

			public static object ToUInt64(Closure closure, object left, object isChecked)
			{
				if (isChecked == bool.TrueString)
				{
					return closure.Box(checked((ulong)closure.Unbox<int>(left)));
				}
				return closure.Box((ulong)closure.Unbox<int>(left));
			}

			public static object ToSingle(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box((float)closure.Unbox<int>(left));
			}

			public static object ToDouble(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box((double)closure.Unbox<int>(left));
			}

			public static object ToDecimal(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box((decimal)closure.Unbox<int>(left));
			}
		}

		private static class op_UInt32
		{
			static op_UInt32()
			{
				if (typeof(op_UInt32).Name == string.Empty)
				{
					Default(null);
					Negate(null, 0u);
					NegateChecked(null, null);
					UnaryPlus(null, null);
					Not(null, null);
					Add(null, null, null);
					AddChecked(null, null, null);
					And(null, null, null);
					Divide(null, null, null);
					Equal(null, null, null);
					ExclusiveOr(null, null, null);
					GreaterThan(null, null, null);
					GreaterThanOrEqual(null, null, null);
					LeftShift(null, null, null);
					Power(null, null, null);
					RightShift(null, null, null);
					LessThan(null, null, null);
					LessThanOrEqual(null, null, null);
					Modulo(null, null, null);
					Multiply(null, null, null);
					MultiplyChecked(null, null, null);
					NotEqual(null, null, null);
					Or(null, null, null);
					Subtract(null, null, null);
					SubtractChecked(null, null, null);
					ToObject(null, null, null);
					ToSByte(null, null, null);
					ToByte(null, null, null);
					ToInt16(null, null, null);
					ToUInt16(null, null, null);
					ToInt32(null, null, null);
					ToUInt32(null, null, null);
					ToInt64(null, null, null);
					ToUInt64(null, null, null);
					ToSingle(null, null, null);
					ToDouble(null, null, null);
					ToDecimal(null, null, null);
				}
			}

			public static object Default(Closure closure)
			{
				return closure.Box(0u);
			}

			public static object Negate(Closure closure, object operand)
			{
				return closure.Box((uint)(0uL - (ulong)closure.Unbox<uint>(operand)));
			}

			public static object NegateChecked(Closure closure, object operand)
			{
				return closure.Box((uint)checked(0L - unchecked((long)closure.Unbox<uint>(operand))));
			}

			public static object UnaryPlus(Closure closure, object operand)
			{
				return closure.Box(closure.Unbox<uint>(operand));
			}

			public static object Not(Closure closure, object operand)
			{
				return closure.Box(~closure.Unbox<uint>(operand));
			}

			public static object Add(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<uint>(left) + closure.Unbox<uint>(right));
			}

			public static object AddChecked(Closure closure, object left, object right)
			{
				return closure.Box(checked(closure.Unbox<uint>(left) + closure.Unbox<uint>(right)));
			}

			public static object And(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<uint>(left) & closure.Unbox<uint>(right));
			}

			public static object Divide(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<uint>(left) / closure.Unbox<uint>(right));
			}

			public static object Equal(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<uint>(left) == closure.Unbox<uint>(right));
			}

			public static object ExclusiveOr(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<uint>(left) ^ closure.Unbox<uint>(right));
			}

			public static object GreaterThan(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<uint>(left) > closure.Unbox<uint>(right));
			}

			public static object GreaterThanOrEqual(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<uint>(left) >= closure.Unbox<uint>(right));
			}

			public static object LeftShift(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<uint>(left) << closure.Unbox<int>(right));
			}

			public static object Power(Closure closure, object left, object right)
			{
				return closure.Box((uint)Math.Pow(closure.Unbox<uint>(left), closure.Unbox<double>(right)));
			}

			public static object RightShift(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<uint>(left) >> closure.Unbox<int>(right));
			}

			public static object LessThan(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<uint>(left) < closure.Unbox<uint>(right));
			}

			public static object LessThanOrEqual(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<uint>(left) <= closure.Unbox<uint>(right));
			}

			public static object Modulo(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<uint>(left) % closure.Unbox<uint>(right));
			}

			public static object Multiply(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<uint>(left) * closure.Unbox<uint>(right));
			}

			public static object MultiplyChecked(Closure closure, object left, object right)
			{
				return closure.Box(checked(closure.Unbox<uint>(left) * closure.Unbox<uint>(right)));
			}

			public static object NotEqual(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<uint>(left) != closure.Unbox<uint>(right));
			}

			public static object Or(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<uint>(left) | closure.Unbox<uint>(right));
			}

			public static object Subtract(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<uint>(left) - closure.Unbox<uint>(right));
			}

			public static object SubtractChecked(Closure closure, object left, object right)
			{
				return closure.Box(checked(closure.Unbox<uint>(left) - closure.Unbox<uint>(right)));
			}

			public static object ToObject(Closure closure, object left, object _)
			{
				return closure.Box(left);
			}

			public static object ToSByte(Closure closure, object left, object isChecked)
			{
				if (isChecked == bool.TrueString)
				{
					return closure.Box(checked((sbyte)closure.Unbox<uint>(left)));
				}
				return closure.Box((sbyte)closure.Unbox<uint>(left));
			}

			public static object ToByte(Closure closure, object left, object isChecked)
			{
				if (isChecked == bool.TrueString)
				{
					return closure.Box(checked((byte)closure.Unbox<uint>(left)));
				}
				return closure.Box((byte)closure.Unbox<uint>(left));
			}

			public static object ToInt16(Closure closure, object left, object isChecked)
			{
				if (isChecked == bool.TrueString)
				{
					return closure.Box(checked((short)closure.Unbox<uint>(left)));
				}
				return closure.Box((short)closure.Unbox<uint>(left));
			}

			public static object ToUInt16(Closure closure, object left, object isChecked)
			{
				if (isChecked == bool.TrueString)
				{
					return closure.Box(checked((ushort)closure.Unbox<uint>(left)));
				}
				return closure.Box((ushort)closure.Unbox<uint>(left));
			}

			public static object ToInt32(Closure closure, object left, object isChecked)
			{
				if (isChecked == bool.TrueString)
				{
					return closure.Box(checked((int)closure.Unbox<uint>(left)));
				}
				return closure.Box((int)closure.Unbox<uint>(left));
			}

			public static object ToUInt32(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box(closure.Unbox<uint>(left));
			}

			public static object ToInt64(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box((long)closure.Unbox<uint>(left));
			}

			public static object ToUInt64(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box((ulong)closure.Unbox<uint>(left));
			}

			public static object ToSingle(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box((float)closure.Unbox<uint>(left));
			}

			public static object ToDouble(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box((double)closure.Unbox<uint>(left));
			}

			public static object ToDecimal(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box((decimal)closure.Unbox<uint>(left));
			}
		}

		private static class op_Int64
		{
			static op_Int64()
			{
				if (typeof(op_Int64).Name == string.Empty)
				{
					Default(null);
					Negate(null, 0L);
					NegateChecked(null, null);
					UnaryPlus(null, null);
					Not(null, null);
					Add(null, null, null);
					AddChecked(null, null, null);
					And(null, null, null);
					Divide(null, null, null);
					Equal(null, null, null);
					ExclusiveOr(null, null, null);
					GreaterThan(null, null, null);
					GreaterThanOrEqual(null, null, null);
					LeftShift(null, null, null);
					Power(null, null, null);
					RightShift(null, null, null);
					LessThan(null, null, null);
					LessThanOrEqual(null, null, null);
					Modulo(null, null, null);
					Multiply(null, null, null);
					MultiplyChecked(null, null, null);
					NotEqual(null, null, null);
					Or(null, null, null);
					Subtract(null, null, null);
					SubtractChecked(null, null, null);
					ToObject(null, null, null);
					ToSByte(null, null, null);
					ToByte(null, null, null);
					ToInt16(null, null, null);
					ToUInt16(null, null, null);
					ToInt32(null, null, null);
					ToUInt32(null, null, null);
					ToInt64(null, null, null);
					ToUInt64(null, null, null);
					ToSingle(null, null, null);
					ToDouble(null, null, null);
					ToDecimal(null, null, null);
				}
			}

			public static object Default(Closure closure)
			{
				return closure.Box(0L);
			}

			public static object Negate(Closure closure, object operand)
			{
				return closure.Box(-closure.Unbox<long>(operand));
			}

			public static object NegateChecked(Closure closure, object operand)
			{
				return closure.Box(checked(-closure.Unbox<long>(operand)));
			}

			public static object UnaryPlus(Closure closure, object operand)
			{
				return closure.Box(closure.Unbox<long>(operand));
			}

			public static object Not(Closure closure, object operand)
			{
				return closure.Box(~closure.Unbox<long>(operand));
			}

			public static object Add(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<long>(left) + closure.Unbox<long>(right));
			}

			public static object AddChecked(Closure closure, object left, object right)
			{
				return closure.Box(checked(closure.Unbox<long>(left) + closure.Unbox<long>(right)));
			}

			public static object And(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<long>(left) & closure.Unbox<long>(right));
			}

			public static object Divide(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<long>(left) / closure.Unbox<long>(right));
			}

			public static object Equal(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<long>(left) == closure.Unbox<long>(right));
			}

			public static object ExclusiveOr(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<long>(left) ^ closure.Unbox<long>(right));
			}

			public static object GreaterThan(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<long>(left) > closure.Unbox<long>(right));
			}

			public static object GreaterThanOrEqual(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<long>(left) >= closure.Unbox<long>(right));
			}

			public static object LeftShift(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<long>(left) << closure.Unbox<int>(right));
			}

			public static object Power(Closure closure, object left, object right)
			{
				return closure.Box((long)Math.Pow(closure.Unbox<long>(left), closure.Unbox<double>(right)));
			}

			public static object RightShift(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<long>(left) >> closure.Unbox<int>(right));
			}

			public static object LessThan(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<long>(left) < closure.Unbox<long>(right));
			}

			public static object LessThanOrEqual(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<long>(left) <= closure.Unbox<long>(right));
			}

			public static object Modulo(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<long>(left) % closure.Unbox<long>(right));
			}

			public static object Multiply(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<long>(left) * closure.Unbox<long>(right));
			}

			public static object MultiplyChecked(Closure closure, object left, object right)
			{
				return closure.Box(checked(closure.Unbox<long>(left) * closure.Unbox<long>(right)));
			}

			public static object NotEqual(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<long>(left) != closure.Unbox<long>(right));
			}

			public static object Or(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<long>(left) | closure.Unbox<long>(right));
			}

			public static object Subtract(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<long>(left) - closure.Unbox<long>(right));
			}

			public static object SubtractChecked(Closure closure, object left, object right)
			{
				return closure.Box(checked(closure.Unbox<long>(left) - closure.Unbox<long>(right)));
			}

			public static object ToObject(Closure closure, object left, object _)
			{
				return closure.Box(left);
			}

			public static object ToSByte(Closure closure, object left, object isChecked)
			{
				if (isChecked == bool.TrueString)
				{
					return closure.Box(checked((sbyte)closure.Unbox<long>(left)));
				}
				return closure.Box((sbyte)closure.Unbox<long>(left));
			}

			public static object ToByte(Closure closure, object left, object isChecked)
			{
				if (isChecked == bool.TrueString)
				{
					return closure.Box(checked((byte)closure.Unbox<long>(left)));
				}
				return closure.Box((byte)closure.Unbox<long>(left));
			}

			public static object ToInt16(Closure closure, object left, object isChecked)
			{
				if (isChecked == bool.TrueString)
				{
					return closure.Box(checked((short)closure.Unbox<long>(left)));
				}
				return closure.Box((short)closure.Unbox<long>(left));
			}

			public static object ToUInt16(Closure closure, object left, object isChecked)
			{
				if (isChecked == bool.TrueString)
				{
					return closure.Box(checked((ushort)closure.Unbox<long>(left)));
				}
				return closure.Box((ushort)closure.Unbox<long>(left));
			}

			public static object ToInt32(Closure closure, object left, object isChecked)
			{
				if (isChecked == bool.TrueString)
				{
					return closure.Box(checked((int)closure.Unbox<long>(left)));
				}
				return closure.Box((int)closure.Unbox<long>(left));
			}

			public static object ToUInt32(Closure closure, object left, object isChecked)
			{
				if (isChecked == bool.TrueString)
				{
					return closure.Box(checked((uint)closure.Unbox<long>(left)));
				}
				return closure.Box((uint)closure.Unbox<long>(left));
			}

			public static object ToInt64(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box(closure.Unbox<long>(left));
			}

			public static object ToUInt64(Closure closure, object left, object isChecked)
			{
				if (isChecked == bool.TrueString)
				{
					return closure.Box(checked((ulong)closure.Unbox<long>(left)));
				}
				return closure.Box((ulong)closure.Unbox<long>(left));
			}

			public static object ToSingle(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box((float)closure.Unbox<long>(left));
			}

			public static object ToDouble(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box((double)closure.Unbox<long>(left));
			}

			public static object ToDecimal(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box((decimal)closure.Unbox<long>(left));
			}
		}

		private static class op_UInt64
		{
			static op_UInt64()
			{
				if (typeof(op_UInt64).Name == string.Empty)
				{
					Default(null);
					UnaryPlus(null, 0uL);
					Not(null, null);
					Add(null, null, null);
					AddChecked(null, null, null);
					And(null, null, null);
					Divide(null, null, null);
					Equal(null, null, null);
					ExclusiveOr(null, null, null);
					GreaterThan(null, null, null);
					GreaterThanOrEqual(null, null, null);
					LeftShift(null, null, null);
					Power(null, null, null);
					RightShift(null, null, null);
					LessThan(null, null, null);
					LessThanOrEqual(null, null, null);
					Modulo(null, null, null);
					Multiply(null, null, null);
					MultiplyChecked(null, null, null);
					NotEqual(null, null, null);
					Or(null, null, null);
					Subtract(null, null, null);
					SubtractChecked(null, null, null);
					ToObject(null, null, null);
					ToSByte(null, null, null);
					ToByte(null, null, null);
					ToInt16(null, null, null);
					ToUInt16(null, null, null);
					ToInt32(null, null, null);
					ToUInt32(null, null, null);
					ToInt64(null, null, null);
					ToUInt64(null, null, null);
					ToSingle(null, null, null);
					ToDouble(null, null, null);
					ToDecimal(null, null, null);
				}
			}

			public static object Default(Closure closure)
			{
				return closure.Box(0uL);
			}

			public static object UnaryPlus(Closure closure, object operand)
			{
				return closure.Box(closure.Unbox<ulong>(operand));
			}

			public static object Not(Closure closure, object operand)
			{
				return closure.Box(~closure.Unbox<ulong>(operand));
			}

			public static object Add(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<ulong>(left) + closure.Unbox<ulong>(right));
			}

			public static object AddChecked(Closure closure, object left, object right)
			{
				return closure.Box(checked(closure.Unbox<ulong>(left) + closure.Unbox<ulong>(right)));
			}

			public static object And(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<ulong>(left) & closure.Unbox<ulong>(right));
			}

			public static object Divide(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<ulong>(left) / closure.Unbox<ulong>(right));
			}

			public static object Equal(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<ulong>(left) == closure.Unbox<ulong>(right));
			}

			public static object ExclusiveOr(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<ulong>(left) ^ closure.Unbox<ulong>(right));
			}

			public static object GreaterThan(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<ulong>(left) > closure.Unbox<ulong>(right));
			}

			public static object GreaterThanOrEqual(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<ulong>(left) >= closure.Unbox<ulong>(right));
			}

			public static object LeftShift(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<ulong>(left) << closure.Unbox<int>(right));
			}

			public static object Power(Closure closure, object left, object right)
			{
				return closure.Box((ulong)Math.Pow(closure.Unbox<ulong>(left), closure.Unbox<double>(right)));
			}

			public static object RightShift(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<ulong>(left) >> closure.Unbox<int>(right));
			}

			public static object LessThan(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<ulong>(left) < closure.Unbox<ulong>(right));
			}

			public static object LessThanOrEqual(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<ulong>(left) <= closure.Unbox<ulong>(right));
			}

			public static object Modulo(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<ulong>(left) % closure.Unbox<ulong>(right));
			}

			public static object Multiply(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<ulong>(left) * closure.Unbox<ulong>(right));
			}

			public static object MultiplyChecked(Closure closure, object left, object right)
			{
				return closure.Box(checked(closure.Unbox<ulong>(left) * closure.Unbox<ulong>(right)));
			}

			public static object NotEqual(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<ulong>(left) != closure.Unbox<ulong>(right));
			}

			public static object Or(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<ulong>(left) | closure.Unbox<ulong>(right));
			}

			public static object Subtract(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<ulong>(left) - closure.Unbox<ulong>(right));
			}

			public static object SubtractChecked(Closure closure, object left, object right)
			{
				return closure.Box(checked(closure.Unbox<ulong>(left) - closure.Unbox<ulong>(right)));
			}

			public static object ToObject(Closure closure, object left, object _)
			{
				return closure.Box(left);
			}

			public static object ToSByte(Closure closure, object left, object isChecked)
			{
				if (isChecked == bool.TrueString)
				{
					return closure.Box(checked((sbyte)closure.Unbox<ulong>(left)));
				}
				return closure.Box((sbyte)closure.Unbox<ulong>(left));
			}

			public static object ToByte(Closure closure, object left, object isChecked)
			{
				if (isChecked == bool.TrueString)
				{
					return closure.Box(checked((byte)closure.Unbox<ulong>(left)));
				}
				return closure.Box((byte)closure.Unbox<ulong>(left));
			}

			public static object ToInt16(Closure closure, object left, object isChecked)
			{
				if (isChecked == bool.TrueString)
				{
					return closure.Box(checked((short)closure.Unbox<ulong>(left)));
				}
				return closure.Box((short)closure.Unbox<ulong>(left));
			}

			public static object ToUInt16(Closure closure, object left, object isChecked)
			{
				if (isChecked == bool.TrueString)
				{
					return closure.Box(checked((ushort)closure.Unbox<ulong>(left)));
				}
				return closure.Box((ushort)closure.Unbox<ulong>(left));
			}

			public static object ToInt32(Closure closure, object left, object isChecked)
			{
				if (isChecked == bool.TrueString)
				{
					return closure.Box(checked((int)closure.Unbox<ulong>(left)));
				}
				return closure.Box((int)closure.Unbox<ulong>(left));
			}

			public static object ToUInt32(Closure closure, object left, object isChecked)
			{
				if (isChecked == bool.TrueString)
				{
					return closure.Box(checked((uint)closure.Unbox<ulong>(left)));
				}
				return closure.Box((uint)closure.Unbox<ulong>(left));
			}

			public static object ToInt64(Closure closure, object left, object isChecked)
			{
				if (isChecked == bool.TrueString)
				{
					return closure.Box(checked((long)closure.Unbox<ulong>(left)));
				}
				return closure.Box((long)closure.Unbox<ulong>(left));
			}

			public static object ToUInt64(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box(closure.Unbox<ulong>(left));
			}

			public static object ToSingle(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box((float)closure.Unbox<ulong>(left));
			}

			public static object ToDouble(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box((double)closure.Unbox<ulong>(left));
			}

			public static object ToDecimal(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box((decimal)closure.Unbox<ulong>(left));
			}
		}

		private static class op_Single
		{
			static op_Single()
			{
				if (typeof(op_Single).Name == string.Empty)
				{
					Default(null);
					Negate(null, 0f);
					NegateChecked(null, null);
					UnaryPlus(null, null);
					Add(null, null, null);
					AddChecked(null, null, null);
					Divide(null, null, null);
					Equal(null, null, null);
					GreaterThan(null, null, null);
					GreaterThanOrEqual(null, null, null);
					Power(null, null, null);
					LessThan(null, null, null);
					LessThanOrEqual(null, null, null);
					Modulo(null, null, null);
					Multiply(null, null, null);
					MultiplyChecked(null, null, null);
					NotEqual(null, null, null);
					Subtract(null, null, null);
					SubtractChecked(null, null, null);
					ToObject(null, null, null);
					ToSByte(null, null, null);
					ToByte(null, null, null);
					ToInt16(null, null, null);
					ToUInt16(null, null, null);
					ToInt32(null, null, null);
					ToUInt32(null, null, null);
					ToInt64(null, null, null);
					ToUInt64(null, null, null);
					ToSingle(null, null, null);
					ToDouble(null, null, null);
					ToDecimal(null, null, null);
				}
			}

			public static object Default(Closure closure)
			{
				return closure.Box(0f);
			}

			public static object Negate(Closure closure, object operand)
			{
				return closure.Box(0f - closure.Unbox<float>(operand));
			}

			public static object NegateChecked(Closure closure, object operand)
			{
				return closure.Box(0f - closure.Unbox<float>(operand));
			}

			public static object UnaryPlus(Closure closure, object operand)
			{
				return closure.Box(closure.Unbox<float>(operand));
			}

			public static object Add(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<float>(left) + closure.Unbox<float>(right));
			}

			public static object AddChecked(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<float>(left) + closure.Unbox<float>(right));
			}

			public static object Divide(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<float>(left) / closure.Unbox<float>(right));
			}

			public static object Equal(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<float>(left) == closure.Unbox<float>(right));
			}

			public static object GreaterThan(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<float>(left) > closure.Unbox<float>(right));
			}

			public static object GreaterThanOrEqual(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<float>(left) >= closure.Unbox<float>(right));
			}

			public static object Power(Closure closure, object left, object right)
			{
				return closure.Box((float)Math.Pow(closure.Unbox<float>(left), closure.Unbox<double>(right)));
			}

			public static object LessThan(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<float>(left) < closure.Unbox<float>(right));
			}

			public static object LessThanOrEqual(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<float>(left) <= closure.Unbox<float>(right));
			}

			public static object Modulo(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<float>(left) % closure.Unbox<float>(right));
			}

			public static object Multiply(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<float>(left) * closure.Unbox<float>(right));
			}

			public static object MultiplyChecked(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<float>(left) * closure.Unbox<float>(right));
			}

			public static object NotEqual(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<float>(left) != closure.Unbox<float>(right));
			}

			public static object Subtract(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<float>(left) - closure.Unbox<float>(right));
			}

			public static object SubtractChecked(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<float>(left) - closure.Unbox<float>(right));
			}

			public static object ToObject(Closure closure, object left, object isChecked)
			{
				return closure.Box(left);
			}

			public static object ToSByte(Closure closure, object left, object isChecked)
			{
				if (isChecked == bool.TrueString)
				{
					return closure.Box(checked((sbyte)closure.Unbox<float>(left)));
				}
				return closure.Box((sbyte)closure.Unbox<float>(left));
			}

			public static object ToByte(Closure closure, object left, object isChecked)
			{
				if (isChecked == bool.TrueString)
				{
					return closure.Box(checked((byte)closure.Unbox<float>(left)));
				}
				return closure.Box((byte)closure.Unbox<float>(left));
			}

			public static object ToInt16(Closure closure, object left, object isChecked)
			{
				if (isChecked == bool.TrueString)
				{
					return closure.Box(checked((short)closure.Unbox<float>(left)));
				}
				return closure.Box((short)closure.Unbox<float>(left));
			}

			public static object ToUInt16(Closure closure, object left, object isChecked)
			{
				if (isChecked == bool.TrueString)
				{
					return closure.Box(checked((ushort)closure.Unbox<float>(left)));
				}
				return closure.Box((ushort)closure.Unbox<float>(left));
			}

			public static object ToInt32(Closure closure, object left, object isChecked)
			{
				if (isChecked == bool.TrueString)
				{
					return closure.Box(checked((int)closure.Unbox<float>(left)));
				}
				return closure.Box((int)closure.Unbox<float>(left));
			}

			public static object ToUInt32(Closure closure, object left, object isChecked)
			{
				if (isChecked == bool.TrueString)
				{
					return closure.Box(checked((uint)closure.Unbox<float>(left)));
				}
				return closure.Box((uint)closure.Unbox<float>(left));
			}

			public static object ToInt64(Closure closure, object left, object isChecked)
			{
				if (isChecked == bool.TrueString)
				{
					return closure.Box(checked((long)closure.Unbox<float>(left)));
				}
				return closure.Box((long)closure.Unbox<float>(left));
			}

			public static object ToUInt64(Closure closure, object left, object isChecked)
			{
				if (isChecked == bool.TrueString)
				{
					return closure.Box(checked((ulong)closure.Unbox<float>(left)));
				}
				return closure.Box((ulong)closure.Unbox<float>(left));
			}

			public static object ToSingle(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box(closure.Unbox<float>(left));
			}

			public static object ToDouble(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box((double)closure.Unbox<float>(left));
			}

			public static object ToDecimal(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box((decimal)closure.Unbox<float>(left));
			}
		}

		private static class op_Double
		{
			static op_Double()
			{
				if (typeof(op_Double).Name == string.Empty)
				{
					Default(null);
					Negate(null, 0.0);
					NegateChecked(null, null);
					UnaryPlus(null, null);
					Add(null, null, null);
					AddChecked(null, null, null);
					Divide(null, null, null);
					Equal(null, null, null);
					GreaterThan(null, null, null);
					GreaterThanOrEqual(null, null, null);
					Power(null, null, null);
					LessThan(null, null, null);
					LessThanOrEqual(null, null, null);
					Modulo(null, null, null);
					Multiply(null, null, null);
					MultiplyChecked(null, null, null);
					NotEqual(null, null, null);
					Subtract(null, null, null);
					SubtractChecked(null, null, null);
					ToObject(null, null, null);
					ToSByte(null, null, null);
					ToByte(null, null, null);
					ToInt16(null, null, null);
					ToUInt16(null, null, null);
					ToInt32(null, null, null);
					ToUInt32(null, null, null);
					ToInt64(null, null, null);
					ToUInt64(null, null, null);
					ToSingle(null, null, null);
					ToDouble(null, null, null);
					ToDecimal(null, null, null);
				}
			}

			public static object Default(Closure closure)
			{
				return closure.Box(0.0);
			}

			public static object Negate(Closure closure, object operand)
			{
				return closure.Box(0.0 - closure.Unbox<double>(operand));
			}

			public static object NegateChecked(Closure closure, object operand)
			{
				return closure.Box(0.0 - closure.Unbox<double>(operand));
			}

			public static object UnaryPlus(Closure closure, object operand)
			{
				return closure.Box(closure.Unbox<double>(operand));
			}

			public static object Add(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<double>(left) + closure.Unbox<double>(right));
			}

			public static object AddChecked(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<double>(left) + closure.Unbox<double>(right));
			}

			public static object Divide(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<double>(left) / closure.Unbox<double>(right));
			}

			public static object Equal(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<double>(left) == closure.Unbox<double>(right));
			}

			public static object GreaterThan(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<double>(left) > closure.Unbox<double>(right));
			}

			public static object GreaterThanOrEqual(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<double>(left) >= closure.Unbox<double>(right));
			}

			public static object Power(Closure closure, object left, object right)
			{
				return closure.Box(Math.Pow(closure.Unbox<double>(left), closure.Unbox<double>(right)));
			}

			public static object LessThan(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<double>(left) < closure.Unbox<double>(right));
			}

			public static object LessThanOrEqual(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<double>(left) <= closure.Unbox<double>(right));
			}

			public static object Modulo(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<double>(left) % closure.Unbox<double>(right));
			}

			public static object Multiply(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<double>(left) * closure.Unbox<double>(right));
			}

			public static object MultiplyChecked(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<double>(left) * closure.Unbox<double>(right));
			}

			public static object NotEqual(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<double>(left) != closure.Unbox<double>(right));
			}

			public static object Subtract(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<double>(left) - closure.Unbox<double>(right));
			}

			public static object SubtractChecked(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<double>(left) - closure.Unbox<double>(right));
			}

			public static object ToObject(Closure closure, object left, object _)
			{
				return closure.Box(left);
			}

			public static object ToSByte(Closure closure, object left, object isChecked)
			{
				if (isChecked == bool.TrueString)
				{
					return closure.Box(checked((sbyte)closure.Unbox<double>(left)));
				}
				return closure.Box((sbyte)closure.Unbox<double>(left));
			}

			public static object ToByte(Closure closure, object left, object isChecked)
			{
				if (isChecked == bool.TrueString)
				{
					return closure.Box(checked((byte)closure.Unbox<double>(left)));
				}
				return closure.Box((byte)closure.Unbox<double>(left));
			}

			public static object ToInt16(Closure closure, object left, object isChecked)
			{
				if (isChecked == bool.TrueString)
				{
					return closure.Box(checked((short)closure.Unbox<double>(left)));
				}
				return closure.Box((short)closure.Unbox<double>(left));
			}

			public static object ToUInt16(Closure closure, object left, object isChecked)
			{
				if (isChecked == bool.TrueString)
				{
					return closure.Box(checked((ushort)closure.Unbox<double>(left)));
				}
				return closure.Box((ushort)closure.Unbox<double>(left));
			}

			public static object ToInt32(Closure closure, object left, object isChecked)
			{
				if (isChecked == bool.TrueString)
				{
					return closure.Box(checked((int)closure.Unbox<double>(left)));
				}
				return closure.Box((int)closure.Unbox<double>(left));
			}

			public static object ToUInt32(Closure closure, object left, object isChecked)
			{
				if (isChecked == bool.TrueString)
				{
					return closure.Box(checked((uint)closure.Unbox<double>(left)));
				}
				return closure.Box((uint)closure.Unbox<double>(left));
			}

			public static object ToInt64(Closure closure, object left, object isChecked)
			{
				if (isChecked == bool.TrueString)
				{
					return closure.Box(checked((long)closure.Unbox<double>(left)));
				}
				return closure.Box((long)closure.Unbox<double>(left));
			}

			public static object ToUInt64(Closure closure, object left, object isChecked)
			{
				if (isChecked == bool.TrueString)
				{
					return closure.Box(checked((ulong)closure.Unbox<double>(left)));
				}
				return closure.Box((ulong)closure.Unbox<double>(left));
			}

			public static object ToSingle(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box((float)closure.Unbox<double>(left));
			}

			public static object ToDouble(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box(closure.Unbox<double>(left));
			}

			public static object ToDecimal(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box((decimal)closure.Unbox<double>(left));
			}
		}

		private static class op_Decimal
		{
			static op_Decimal()
			{
				if (typeof(op_Decimal).Name == string.Empty)
				{
					Default(null);
					Negate(null, 0m);
					NegateChecked(null, null);
					UnaryPlus(null, null);
					Add(null, null, null);
					AddChecked(null, null, null);
					Divide(null, null, null);
					Equal(null, null, null);
					GreaterThan(null, null, null);
					GreaterThanOrEqual(null, null, null);
					Power(null, null, null);
					LessThan(null, null, null);
					LessThanOrEqual(null, null, null);
					Modulo(null, null, null);
					Multiply(null, null, null);
					MultiplyChecked(null, null, null);
					NotEqual(null, null, null);
					Subtract(null, null, null);
					SubtractChecked(null, null, null);
					ToObject(null, null, null);
					ToSByte(null, null, null);
					ToByte(null, null, null);
					ToInt16(null, null, null);
					ToUInt16(null, null, null);
					ToInt32(null, null, null);
					ToUInt32(null, null, null);
					ToInt64(null, null, null);
					ToUInt64(null, null, null);
					ToSingle(null, null, null);
					ToDouble(null, null, null);
					ToDecimal(null, null, null);
				}
			}

			public static object Default(Closure closure)
			{
				return closure.Box(0m);
			}

			public static object Negate(Closure closure, object operand)
			{
				return closure.Box(-closure.Unbox<decimal>(operand));
			}

			public static object NegateChecked(Closure closure, object operand)
			{
				return closure.Box(-closure.Unbox<decimal>(operand));
			}

			public static object UnaryPlus(Closure closure, object operand)
			{
				return closure.Box(closure.Unbox<decimal>(operand));
			}

			public static object Add(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<decimal>(left) + closure.Unbox<decimal>(right));
			}

			public static object AddChecked(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<decimal>(left) + closure.Unbox<decimal>(right));
			}

			public static object Divide(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<decimal>(left) / closure.Unbox<decimal>(right));
			}

			public static object Equal(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<decimal>(left) == closure.Unbox<decimal>(right));
			}

			public static object GreaterThan(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<decimal>(left) > closure.Unbox<decimal>(right));
			}

			public static object GreaterThanOrEqual(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<decimal>(left) >= closure.Unbox<decimal>(right));
			}

			public static object Power(Closure closure, object left, object right)
			{
				return closure.Box((decimal)Math.Pow((double)closure.Unbox<decimal>(left), closure.Unbox<double>(right)));
			}

			public static object LessThan(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<decimal>(left) < closure.Unbox<decimal>(right));
			}

			public static object LessThanOrEqual(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<decimal>(left) <= closure.Unbox<decimal>(right));
			}

			public static object Modulo(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<decimal>(left) % closure.Unbox<decimal>(right));
			}

			public static object Multiply(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<decimal>(left) * closure.Unbox<decimal>(right));
			}

			public static object MultiplyChecked(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<decimal>(left) * closure.Unbox<decimal>(right));
			}

			public static object NotEqual(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<decimal>(left) != closure.Unbox<decimal>(right));
			}

			public static object Subtract(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<decimal>(left) - closure.Unbox<decimal>(right));
			}

			public static object SubtractChecked(Closure closure, object left, object right)
			{
				return closure.Box(closure.Unbox<decimal>(left) - closure.Unbox<decimal>(right));
			}

			public static object ToObject(Closure closure, object left, object isChecked)
			{
				return closure.Box(left);
			}

			public static object ToSByte(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box((sbyte)closure.Unbox<decimal>(left));
			}

			public static object ToByte(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box((byte)closure.Unbox<decimal>(left));
			}

			public static object ToInt16(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box((short)closure.Unbox<decimal>(left));
			}

			public static object ToUInt16(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box((ushort)closure.Unbox<decimal>(left));
			}

			public static object ToInt32(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box((int)closure.Unbox<decimal>(left));
			}

			public static object ToUInt32(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box((uint)closure.Unbox<decimal>(left));
			}

			public static object ToInt64(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box((long)closure.Unbox<decimal>(left));
			}

			public static object ToUInt64(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box((ulong)closure.Unbox<decimal>(left));
			}

			public static object ToSingle(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box((float)closure.Unbox<decimal>(left));
			}

			public static object ToDouble(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box((double)closure.Unbox<decimal>(left));
			}

			public static object ToDecimal(Closure closure, object left, object isChecked)
			{
				_ = bool.TrueString;
				return closure.Box(closure.Unbox<decimal>(left));
			}
		}

		private delegate object InvokeOperation(Closure closure, ExecuteFunc[] argumentFns);

		private delegate InvokeOperation InvokeOperationCreator(MethodInfo method, ParameterInfo[] parameters);

		private class MethodCall
		{
			private static readonly Dictionary<MethodInfo, InvokeOperation> StaticMethods = new Dictionary<MethodInfo, InvokeOperation>();

			private static readonly Dictionary<MethodInfo, InvokeOperation> InstanceMethods = new Dictionary<MethodInfo, InvokeOperation>();

			private static readonly Dictionary<Type, Dictionary<MethodCallSignature, InvokeOperationCreator>[]> InstanceMethodCreators = new Dictionary<Type, Dictionary<MethodCallSignature, InvokeOperationCreator>[]>();

			private readonly Delegate fn;

			private MethodCall(Type delegateType, MethodInfo method)
			{
				if (delegateType == null)
				{
					throw new ArgumentNullException("method");
				}
				if (method == null)
				{
					throw new ArgumentNullException("method");
				}
				fn = Delegate.CreateDelegate(delegateType, method, throwOnBindFailure: true);
			}

			private object FuncInvoker<ResultT>(Closure closure, ExecuteFunc[] argumentFns)
			{
				return ((Func<ResultT>)fn)();
			}

			private object FuncInvoker<Arg1T, ResultT>(Closure closure, ExecuteFunc[] argumentFns)
			{
				Arg1T arg = closure.Unbox<Arg1T>(argumentFns[0](closure));
				return ((Func<Arg1T, ResultT>)fn)(arg);
			}

			private object FuncInvoker<Arg1T, Arg2T, ResultT>(Closure closure, ExecuteFunc[] argumentFns)
			{
				Arg1T arg = closure.Unbox<Arg1T>(argumentFns[0](closure));
				Arg2T arg2 = closure.Unbox<Arg2T>(argumentFns[1](closure));
				return ((Func<Arg1T, Arg2T, ResultT>)fn)(arg, arg2);
			}

			private object FuncInvoker<Arg1T, Arg2T, Arg3T, ResultT>(Closure closure, ExecuteFunc[] argumentFns)
			{
				Arg1T arg = closure.Unbox<Arg1T>(argumentFns[0](closure));
				Arg2T arg2 = closure.Unbox<Arg2T>(argumentFns[1](closure));
				Arg3T arg3 = closure.Unbox<Arg3T>(argumentFns[2](closure));
				return ((Func<Arg1T, Arg2T, Arg3T, ResultT>)fn)(arg, arg2, arg3);
			}

			private object FuncInvoker<Arg1T, Arg2T, Arg3T, Arg4T, ResultT>(Closure closure, ExecuteFunc[] argumentFns)
			{
				Arg1T arg = closure.Unbox<Arg1T>(argumentFns[0](closure));
				Arg2T arg2 = closure.Unbox<Arg2T>(argumentFns[1](closure));
				Arg3T arg3 = closure.Unbox<Arg3T>(argumentFns[2](closure));
				Arg4T arg4 = closure.Unbox<Arg4T>(argumentFns[3](closure));
				return ((Func<Arg1T, Arg2T, Arg3T, Arg4T, ResultT>)fn)(arg, arg2, arg3, arg4);
			}

			public static InvokeOperation TryCreate(MethodInfo method)
			{
				if (method == null)
				{
					throw new ArgumentNullException("method");
				}
				if (method.IsStatic)
				{
					return TryCreateStaticMethod(method);
				}
				return TryCreateInstanceMethod(method);
			}

			private static InvokeOperation TryCreateStaticMethod(MethodInfo method)
			{
				InvokeOperation value = null;
				lock (StaticMethods)
				{
					if (StaticMethods.TryGetValue(method, out value))
					{
						return value;
					}
				}
				ParameterInfo[] parameters = method.GetParameters();
				switch (parameters.Length)
				{
				case 0:
					value = TryCreate<bool>(method, parameters) ?? TryCreate<byte>(method, parameters) ?? TryCreate<sbyte>(method, parameters) ?? TryCreate<short>(method, parameters) ?? TryCreate<ushort>(method, parameters) ?? TryCreate<int>(method, parameters) ?? TryCreate<uint>(method, parameters) ?? TryCreate<long>(method, parameters) ?? TryCreate<ulong>(method, parameters) ?? TryCreate<float>(method, parameters) ?? TryCreate<double>(method, parameters) ?? TryCreate<decimal>(method, parameters) ?? TryCreate<string>(method, parameters) ?? TryCreate<object>(method, parameters) ?? TryCreate<TimeSpan>(method, parameters) ?? TryCreate<DateTime>(method, parameters);
					break;
				case 1:
					value = TryCreate<bool, bool>(method, parameters) ?? TryCreate<byte, byte>(method, parameters) ?? TryCreate<sbyte, sbyte>(method, parameters) ?? TryCreate<short, short>(method, parameters) ?? TryCreate<ushort, ushort>(method, parameters) ?? TryCreate<int, int>(method, parameters) ?? TryCreate<uint, long>(method, parameters) ?? TryCreate<long, long>(method, parameters) ?? TryCreate<ulong, ulong>(method, parameters) ?? TryCreate<float, float>(method, parameters) ?? TryCreate<double, double>(method, parameters) ?? TryCreate<decimal, decimal>(method, parameters) ?? TryCreate<string, string>(method, parameters) ?? TryCreate<object, object>(method, parameters) ?? TryCreate<TimeSpan, TimeSpan>(method, parameters) ?? TryCreate<DateTime, DateTime>(method, parameters) ?? TryCreate<DateTime, TimeSpan>(method, parameters) ?? TryCreate<byte, bool>(method, parameters) ?? TryCreate<sbyte, bool>(method, parameters) ?? TryCreate<short, bool>(method, parameters) ?? TryCreate<ushort, bool>(method, parameters) ?? TryCreate<int, bool>(method, parameters) ?? TryCreate<uint, bool>(method, parameters) ?? TryCreate<long, bool>(method, parameters) ?? TryCreate<ulong, bool>(method, parameters) ?? TryCreate<float, bool>(method, parameters) ?? TryCreate<double, bool>(method, parameters) ?? TryCreate<decimal, bool>(method, parameters) ?? TryCreate<string, bool>(method, parameters) ?? TryCreate<object, bool>(method, parameters) ?? TryCreate<object, string>(method, parameters) ?? TryCreate<TimeSpan, bool>(method, parameters) ?? TryCreate<DateTime, bool>(method, parameters);
					break;
				case 2:
					value = TryCreate<bool, bool, bool>(method, parameters) ?? TryCreate<byte, byte, byte>(method, parameters) ?? TryCreate<sbyte, sbyte, sbyte>(method, parameters) ?? TryCreate<short, short, short>(method, parameters) ?? TryCreate<ushort, ushort, ushort>(method, parameters) ?? TryCreate<int, int, int>(method, parameters) ?? TryCreate<uint, uint, long>(method, parameters) ?? TryCreate<long, long, long>(method, parameters) ?? TryCreate<ulong, ulong, ulong>(method, parameters) ?? TryCreate<float, float, float>(method, parameters) ?? TryCreate<double, double, double>(method, parameters) ?? TryCreate<decimal, decimal, decimal>(method, parameters) ?? TryCreate<string, string, string>(method, parameters) ?? TryCreate<object, object, object>(method, parameters) ?? TryCreate<TimeSpan, TimeSpan, TimeSpan>(method, parameters) ?? TryCreate<DateTime, DateTime, DateTime>(method, parameters) ?? TryCreate<DateTime, DateTime, TimeSpan>(method, parameters) ?? TryCreate<DateTime, TimeSpan, DateTime>(method, parameters) ?? TryCreate<byte, byte, bool>(method, parameters) ?? TryCreate<sbyte, sbyte, bool>(method, parameters) ?? TryCreate<short, short, bool>(method, parameters) ?? TryCreate<ushort, ushort, bool>(method, parameters) ?? TryCreate<int, int, bool>(method, parameters) ?? TryCreate<uint, uint, bool>(method, parameters) ?? TryCreate<long, long, bool>(method, parameters) ?? TryCreate<ulong, ulong, bool>(method, parameters) ?? TryCreate<float, float, bool>(method, parameters) ?? TryCreate<double, double, bool>(method, parameters) ?? TryCreate<decimal, decimal, bool>(method, parameters) ?? TryCreate<string, string, bool>(method, parameters) ?? TryCreate<object, object, bool>(method, parameters) ?? TryCreate<object, object, string>(method, parameters) ?? TryCreate<TimeSpan, TimeSpan, bool>(method, parameters) ?? TryCreate<DateTime, DateTime, bool>(method, parameters);
					break;
				case 3:
					value = TryCreate<bool, bool, bool, bool>(method, parameters) ?? TryCreate<byte, byte, byte, byte>(method, parameters) ?? TryCreate<sbyte, sbyte, sbyte, sbyte>(method, parameters) ?? TryCreate<short, short, short, short>(method, parameters) ?? TryCreate<ushort, ushort, ushort, ushort>(method, parameters) ?? TryCreate<int, int, int, int>(method, parameters) ?? TryCreate<uint, uint, uint, long>(method, parameters) ?? TryCreate<long, long, long, long>(method, parameters) ?? TryCreate<ulong, ulong, ulong, ulong>(method, parameters) ?? TryCreate<float, float, float, float>(method, parameters) ?? TryCreate<double, double, double, double>(method, parameters) ?? TryCreate<decimal, decimal, decimal, decimal>(method, parameters) ?? TryCreate<string, string, string, string>(method, parameters) ?? TryCreate<object, object, object, object>(method, parameters) ?? TryCreate<byte, byte, byte, bool>(method, parameters) ?? TryCreate<sbyte, sbyte, sbyte, bool>(method, parameters) ?? TryCreate<short, short, short, bool>(method, parameters) ?? TryCreate<ushort, ushort, ushort, bool>(method, parameters) ?? TryCreate<int, int, int, bool>(method, parameters) ?? TryCreate<uint, uint, uint, bool>(method, parameters) ?? TryCreate<long, long, long, bool>(method, parameters) ?? TryCreate<ulong, ulong, ulong, bool>(method, parameters) ?? TryCreate<float, float, float, bool>(method, parameters) ?? TryCreate<double, double, double, bool>(method, parameters) ?? TryCreate<decimal, decimal, decimal, bool>(method, parameters) ?? TryCreate<string, string, string, bool>(method, parameters) ?? TryCreate<object, object, object, bool>(method, parameters) ?? TryCreate<object, object, object, string>(method, parameters);
					break;
				case 4:
					value = TryCreate<bool, bool, bool, bool, bool>(method, parameters) ?? TryCreate<byte, byte, byte, byte, byte>(method, parameters) ?? TryCreate<sbyte, sbyte, sbyte, sbyte, sbyte>(method, parameters) ?? TryCreate<sbyte, short, short, short, short>(method, parameters) ?? TryCreate<ushort, ushort, ushort, ushort, ushort>(method, parameters) ?? TryCreate<int, int, int, int, int>(method, parameters) ?? TryCreate<uint, uint, uint, uint, long>(method, parameters) ?? TryCreate<long, long, long, long, long>(method, parameters) ?? TryCreate<ulong, ulong, ulong, ulong, ulong>(method, parameters) ?? TryCreate<float, float, float, float, float>(method, parameters) ?? TryCreate<double, double, double, double, double>(method, parameters) ?? TryCreate<decimal, decimal, decimal, decimal, decimal>(method, parameters) ?? TryCreate<string, string, string, string, string>(method, parameters) ?? TryCreate<object, object, object, object, object>(method, parameters) ?? TryCreate<byte, byte, byte, byte, bool>(method, parameters) ?? TryCreate<sbyte, sbyte, sbyte, sbyte, bool>(method, parameters) ?? TryCreate<short, short, short, short, bool>(method, parameters) ?? TryCreate<ushort, ushort, ushort, ushort, bool>(method, parameters) ?? TryCreate<int, int, int, int, bool>(method, parameters) ?? TryCreate<uint, uint, uint, uint, bool>(method, parameters) ?? TryCreate<long, long, long, long, bool>(method, parameters) ?? TryCreate<ulong, ulong, ulong, ulong, bool>(method, parameters) ?? TryCreate<float, float, float, float, bool>(method, parameters) ?? TryCreate<double, double, double, double, bool>(method, parameters) ?? TryCreate<decimal, decimal, decimal, decimal, bool>(method, parameters) ?? TryCreate<string, string, string, string, bool>(method, parameters) ?? TryCreate<object, object, object, object, bool>(method, parameters) ?? TryCreate<object, object, object, object, string>(method, parameters);
					break;
				}
				lock (StaticMethods)
				{
					StaticMethods[method] = value;
					return value;
				}
			}

			private static InvokeOperation TryCreateInstanceMethod(MethodInfo method)
			{
				if (method.DeclaringType == null)
				{
					return null;
				}
				InvokeOperation value = null;
				lock (InstanceMethods)
				{
					if (InstanceMethods.TryGetValue(method, out value))
					{
						return value;
					}
				}
				Dictionary<MethodCallSignature, InvokeOperationCreator>[] value2 = null;
				lock (InstanceMethodCreators)
				{
					if (InstanceMethodCreators.TryGetValue(method.DeclaringType, out value2) && value2 != null)
					{
						goto IL_0086;
					}
				}
				goto IL_00ec;
				IL_00ec:
				lock (InstanceMethods)
				{
					InstanceMethods[method] = value;
					return value;
				}
				IL_00dd:
				InvokeOperationCreator value3;
				value = value3(method, method.GetParameters());
				goto IL_00ec;
				IL_0086:
				MethodCallSignature methodCallSignature = new MethodCallSignature(method);
				if (value2.Length >= methodCallSignature.Count && value2[methodCallSignature.Count] != null)
				{
					Dictionary<MethodCallSignature, InvokeOperationCreator> dictionary = value2[methodCallSignature.Count];
					value3 = null;
					lock (dictionary)
					{
						if (dictionary.TryGetValue(methodCallSignature, out value3) && value3 != null)
						{
							goto IL_00dd;
						}
					}
				}
				goto IL_00ec;
			}

			public static void RegisterInstanceMethod<InstanceT, Arg1T, Arg2T, Arg3T, ResultT>()
			{
				Dictionary<MethodCallSignature, InvokeOperationCreator>[] value = null;
				lock (InstanceMethodCreators)
				{
					if (!InstanceMethodCreators.TryGetValue(typeof(InstanceT), out value))
					{
						value = (InstanceMethodCreators[typeof(InstanceT)] = new Dictionary<MethodCallSignature, InvokeOperationCreator>[4]);
					}
				}
				Dictionary<MethodCallSignature, InvokeOperationCreator> dictionary = value[3];
				if (dictionary == null)
				{
					dictionary = (value[3] = new Dictionary<MethodCallSignature, InvokeOperationCreator>());
				}
				MethodCallSignature key = new MethodCallSignature(typeof(Arg1T), "", typeof(Arg2T), "", typeof(Arg3T), "", typeof(ResultT));
				lock (dictionary)
				{
					dictionary[key] = TryCreate<InstanceT, Arg1T, Arg2T, Arg3T, ResultT>;
				}
			}

			public static void RegisterInstanceMethod<InstanceT, Arg1T, Arg2T, ResultT>()
			{
				Dictionary<MethodCallSignature, InvokeOperationCreator>[] value = null;
				lock (InstanceMethodCreators)
				{
					if (!InstanceMethodCreators.TryGetValue(typeof(InstanceT), out value))
					{
						value = (InstanceMethodCreators[typeof(InstanceT)] = new Dictionary<MethodCallSignature, InvokeOperationCreator>[4]);
					}
				}
				Dictionary<MethodCallSignature, InvokeOperationCreator> dictionary = value[2];
				if (dictionary == null)
				{
					dictionary = (value[2] = new Dictionary<MethodCallSignature, InvokeOperationCreator>());
				}
				MethodCallSignature key = new MethodCallSignature(typeof(Arg1T), "", typeof(Arg2T), "", typeof(ResultT));
				lock (dictionary)
				{
					dictionary[key] = TryCreate<InstanceT, Arg1T, Arg2T, ResultT>;
				}
			}

			public static void RegisterInstanceMethod<InstanceT, Arg1T, ResultT>()
			{
				Dictionary<MethodCallSignature, InvokeOperationCreator>[] value = null;
				lock (InstanceMethodCreators)
				{
					if (!InstanceMethodCreators.TryGetValue(typeof(InstanceT), out value))
					{
						value = (InstanceMethodCreators[typeof(InstanceT)] = new Dictionary<MethodCallSignature, InvokeOperationCreator>[4]);
					}
				}
				Dictionary<MethodCallSignature, InvokeOperationCreator> dictionary = value[1];
				if (dictionary == null)
				{
					dictionary = (value[1] = new Dictionary<MethodCallSignature, InvokeOperationCreator>());
				}
				MethodCallSignature key = new MethodCallSignature(typeof(Arg1T), "", typeof(ResultT));
				lock (dictionary)
				{
					dictionary[key] = TryCreate<InstanceT, Arg1T, ResultT>;
				}
			}

			public static void RegisterInstanceMethod<InstanceT, ResultT>()
			{
				Dictionary<MethodCallSignature, InvokeOperationCreator>[] value = null;
				lock (InstanceMethodCreators)
				{
					if (!InstanceMethodCreators.TryGetValue(typeof(InstanceT), out value))
					{
						value = (InstanceMethodCreators[typeof(InstanceT)] = new Dictionary<MethodCallSignature, InvokeOperationCreator>[4]);
					}
				}
				Dictionary<MethodCallSignature, InvokeOperationCreator> dictionary = value[0];
				if (dictionary == null)
				{
					dictionary = (value[0] = new Dictionary<MethodCallSignature, InvokeOperationCreator>());
				}
				MethodCallSignature key = new MethodCallSignature(typeof(ResultT));
				lock (dictionary)
				{
					dictionary[key] = TryCreate<InstanceT, ResultT>;
				}
			}

			private static InvokeOperation TryCreate<ResultT>(MethodInfo method, ParameterInfo[] parameters)
			{
				if (method == null)
				{
					throw new ArgumentNullException("method");
				}
				if (parameters == null)
				{
					throw new ArgumentNullException("parameters");
				}
				if (parameters.Length != 0 || method.ReturnType != typeof(ResultT))
				{
					return null;
				}
				MethodCall methodCall = new MethodCall(typeof(Func<ResultT>), method);
				if (parameters.Length == int.MaxValue)
				{
					methodCall.FuncInvoker<ResultT>(null, null);
					null();
				}
				return methodCall.FuncInvoker<ResultT>;
			}

			private static InvokeOperation TryCreate<Arg1T, ResultT>(MethodInfo method, ParameterInfo[] parameters)
			{
				if (method == null)
				{
					throw new ArgumentNullException("method");
				}
				if (parameters == null)
				{
					throw new ArgumentNullException("parameters");
				}
				if (parameters.Length != 1 || method.ReturnType != typeof(ResultT) || parameters[0].ParameterType != typeof(Arg1T))
				{
					return null;
				}
				MethodCall methodCall = new MethodCall(typeof(Func<Arg1T, ResultT>), method);
				if (parameters.Length == int.MaxValue)
				{
					methodCall.FuncInvoker<Arg1T, ResultT>(null, null);
					null(default);
				}
				return methodCall.FuncInvoker<Arg1T, ResultT>;
			}

			private static InvokeOperation TryCreate<Arg1T, Arg2T, ResultT>(MethodInfo method, ParameterInfo[] parameters)
			{
				if (method == null)
				{
					throw new ArgumentNullException("method");
				}
				if (parameters == null)
				{
					throw new ArgumentNullException("parameters");
				}
				if (parameters.Length != 2 || method.ReturnType != typeof(ResultT) || parameters[0].ParameterType != typeof(Arg1T) || parameters[1].ParameterType != typeof(Arg2T))
				{
					return null;
				}
				MethodCall methodCall = new MethodCall(typeof(Func<Arg1T, Arg2T, ResultT>), method);
				if (parameters.Length == int.MaxValue)
				{
					methodCall.FuncInvoker<Arg1T, Arg2T, ResultT>(null, null);
					null(default, default);
				}
				return methodCall.FuncInvoker<Arg1T, Arg2T, ResultT>;
			}

			private static InvokeOperation TryCreate<Arg1T, Arg2T, Arg3T, ResultT>(MethodInfo method, ParameterInfo[] parameters)
			{
				if (method == null)
				{
					throw new ArgumentNullException("method");
				}
				if (parameters == null)
				{
					throw new ArgumentNullException("parameters");
				}
				if (parameters.Length != 3 || method.ReturnType != typeof(ResultT) || parameters[0].ParameterType != typeof(Arg1T) || parameters[1].ParameterType != typeof(Arg2T) || parameters[2].ParameterType != typeof(Arg3T))
				{
					return null;
				}
				MethodCall methodCall = new MethodCall(typeof(Func<Arg1T, Arg2T, Arg3T, ResultT>), method);
				if (parameters.Length == int.MaxValue)
				{
					methodCall.FuncInvoker<Arg1T, Arg2T, Arg3T, ResultT>(null, null);
					null(default, default, default);
				}
				return methodCall.FuncInvoker<Arg1T, Arg2T, Arg3T, ResultT>;
			}

			private static InvokeOperation TryCreate<Arg1T, Arg2T, Arg3T, Arg4T, ResultT>(MethodInfo method, ParameterInfo[] parameters)
			{
				if (method == null)
				{
					throw new ArgumentNullException("method");
				}
				if (parameters == null)
				{
					throw new ArgumentNullException("parameters");
				}
				if (parameters.Length != 4 || method.ReturnType != typeof(ResultT) || parameters[0].ParameterType != typeof(Arg1T) || parameters[1].ParameterType != typeof(Arg2T) || parameters[2].ParameterType != typeof(Arg3T) || parameters[3].ParameterType != typeof(Arg4T))
				{
					return null;
				}
				MethodCall methodCall = new MethodCall(typeof(Func<Arg1T, Arg2T, Arg3T, Arg4T, ResultT>), method);
				if (parameters.Length == int.MaxValue)
				{
					methodCall.FuncInvoker<Arg1T, Arg2T, Arg3T, Arg4T, ResultT>(null, null);
					null(default, default, default, default);
				}
				return methodCall.FuncInvoker<Arg1T, Arg2T, Arg3T, Arg4T, ResultT>;
			}
		}

		private static readonly object TrueObject;

		private static readonly object FalseObject;

		private const int LOCAL_OPERAND1 = 0;

		private const int LOCAL_OPERAND2 = 1;

		private const int LOCAL_SLOT1 = 2;

		private const int LOCAL_FIRST_PARAMETER = 3;

		static Executor()
		{
			TrueObject = true;
			FalseObject = false;
			if (typeof(Executor).Name == string.Empty)
			{
				Expression(null, null, null);
				Conditional(null, null, null);
				Constant(null, null, null);
				Invocation(null, null, null);
				Lambda(null, null, null);
				ListInit(null, null, null);
				MemberAccess(null, null, null);
				MemberInit(null, null, null);
				MemberAssignments(null, null, null);
				MemberListBindings(null, null, null);
				MemberMemberBindings(null, null, null);
				Call(null, null, null);
				New(null, null, null);
				NewArray(null, null, null);
				Parameter(null, null, null);
				TypeIs(null, null, null);
				TypeAs(null, null, null);
				Convert(null, null, null);
				Unary(null, null, null);
				Binary(null, null, null);
				CreateUnaryOperationFn(null);
				CreateBinaryOperationFn(null);
				WrapUnaryOperation(null, null);
				WrapUnaryOperation(null);
				WrapBinaryOperation(null, null);
				WrapBinaryOperation(null);
			}
		}

		public static Func<ResultT> Prepare<ResultT>(Expression body, ReadOnlyCollection<ParameterExpression> parameters = null)
		{
			if (body == null)
			{
				throw new ArgumentNullException("body");
			}
			ConstantsCollector constantsCollector = new ConstantsCollector();
			constantsCollector.Visit(body);
			ConstantExpression[] array = constantsCollector.Constants.ToArray();
			ParameterExpression[] emptyParameters = Constants.EmptyParameters;
			ExecuteFunc compiledFn = Expression(body, array, emptyParameters);
			object[] constants = Array.ConvertAll(array, (ConstantExpression c) => c.Value);
			return () =>
			{
				object[] array2 = new object[3];
				Closure closure = new Closure(constants, array2);
				ResultT result = (ResultT)compiledFn(closure);
				Array.Clear(array2, 0, array2.Length);
				return result;
			};
		}

		public static Func<Arg1T, ResultT> Prepare<Arg1T, ResultT>(Expression body, ReadOnlyCollection<ParameterExpression> parameters)
		{
			if (body == null)
			{
				throw new ArgumentNullException("body");
			}
			if (parameters == null)
			{
				throw new ArgumentNullException("parameters");
			}
			ConstantsCollector constantsCollector = new ConstantsCollector();
			constantsCollector.Visit(body);
			ConstantExpression[] array = constantsCollector.Constants.ToArray();
			ParameterExpression[] paramExprs = parameters.ToArray();
			ExecuteFunc compiledFn = Expression(body, array, paramExprs);
			object[] constants = Array.ConvertAll(array, (ConstantExpression c) => c.Value);
			return (Arg1T arg1) =>
			{
				object[] array2 = new object[4] { null, null, null, arg1 };
				Closure closure = new Closure(constants, array2);
				ResultT result = (ResultT)compiledFn(closure);
				Array.Clear(array2, 0, array2.Length);
				return result;
			};
		}

		public static Func<Arg1T, Arg2T, ResultT> Prepare<Arg1T, Arg2T, ResultT>(Expression body, ReadOnlyCollection<ParameterExpression> parameters)
		{
			if (body == null)
			{
				throw new ArgumentNullException("body");
			}
			if (parameters == null)
			{
				throw new ArgumentNullException("parameters");
			}
			ConstantsCollector constantsCollector = new ConstantsCollector();
			constantsCollector.Visit(body);
			ConstantExpression[] array = constantsCollector.Constants.ToArray();
			ParameterExpression[] paramExprs = parameters.ToArray();
			ExecuteFunc compiledFn = Expression(body, array, paramExprs);
			object[] constants = Array.ConvertAll(array, (ConstantExpression c) => c.Value);
			return (Arg1T arg1, Arg2T arg2) =>
			{
				object[] array2 = new object[5] { null, null, null, arg1, arg2 };
				Closure closure = new Closure(constants, array2);
				ResultT result = (ResultT)compiledFn(closure);
				Array.Clear(array2, 0, array2.Length);
				return result;
			};
		}

		public static Func<Arg1T, Arg2T, Arg3T, ResultT> Prepare<Arg1T, Arg2T, Arg3T, ResultT>(Expression body, ReadOnlyCollection<ParameterExpression> parameters)
		{
			if (body == null)
			{
				throw new ArgumentNullException("body");
			}
			if (parameters == null)
			{
				throw new ArgumentNullException("parameters");
			}
			ConstantsCollector constantsCollector = new ConstantsCollector();
			constantsCollector.Visit(body);
			ConstantExpression[] array = constantsCollector.Constants.ToArray();
			ParameterExpression[] paramExprs = parameters.ToArray();
			ExecuteFunc compiledFn = Expression(body, array, paramExprs);
			object[] constants = Array.ConvertAll(array, (ConstantExpression c) => c.Value);
			return (Arg1T arg1, Arg2T arg2, Arg3T arg3) =>
			{
				object[] array2 = new object[6] { null, null, null, arg1, arg2, arg3 };
				Closure closure = new Closure(constants, array2);
				ResultT result = (ResultT)compiledFn(closure);
				Array.Clear(array2, 0, array2.Length);
				return result;
			};
		}

		public static Func<Arg1T, Arg2T, Arg3T, Arg4T, ResultT> Prepare<Arg1T, Arg2T, Arg3T, Arg4T, ResultT>(Expression body, ReadOnlyCollection<ParameterExpression> parameters)
		{
			if (body == null)
			{
				throw new ArgumentNullException("body");
			}
			if (parameters == null)
			{
				throw new ArgumentNullException("parameters");
			}
			ConstantsCollector constantsCollector = new ConstantsCollector();
			constantsCollector.Visit(body);
			ConstantExpression[] array = constantsCollector.Constants.ToArray();
			ParameterExpression[] paramExprs = parameters.ToArray();
			ExecuteFunc compiledFn = Expression(body, array, paramExprs);
			object[] constants = Array.ConvertAll(array, (ConstantExpression c) => c.Value);
			return (Arg1T arg1, Arg2T arg2, Arg3T arg3, Arg4T arg4) =>
			{
				object[] array2 = new object[7] { null, null, null, arg1, arg2, arg3, arg4 };
				Closure closure = new Closure(constants, array2);
				ResultT result = (ResultT)compiledFn(closure);
				Array.Clear(array2, 0, array2.Length);
				return result;
			};
		}

		public static void RegisterForFastCall<InstanceT, Arg1T, Arg2T, Arg3T, ResultT>()
		{
			MethodCall.RegisterInstanceMethod<InstanceT, Arg1T, Arg2T, Arg3T, ResultT>();
		}

		public static void RegisterForFastCall<InstanceT, Arg1T, Arg2T, ResultT>()
		{
			MethodCall.RegisterInstanceMethod<InstanceT, Arg1T, Arg2T, ResultT>();
		}

		public static void RegisterForFastCall<InstanceT, Arg1T, ResultT>()
		{
			MethodCall.RegisterInstanceMethod<InstanceT, Arg1T, ResultT>();
		}

		public static void RegisterForFastCall<InstanceT, ResultT>()
		{
			MethodCall.RegisterInstanceMethod<InstanceT, ResultT>();
		}

		private static ExecuteFunc Expression(Expression expression, ConstantExpression[] constExprs, ParameterExpression[] paramExprs)
		{
			if (expression == null)
			{
				return (Closure closure) => (object)null;
			}
			switch (expression.NodeType)
			{
			case ExpressionType.ArrayIndex:
				return ArrayIndex(expression, constExprs, paramExprs);
			case ExpressionType.Add:
			case ExpressionType.AddChecked:
			case ExpressionType.And:
			case ExpressionType.AndAlso:
			case ExpressionType.Coalesce:
			case ExpressionType.Divide:
			case ExpressionType.Equal:
			case ExpressionType.ExclusiveOr:
			case ExpressionType.GreaterThan:
			case ExpressionType.GreaterThanOrEqual:
			case ExpressionType.LeftShift:
			case ExpressionType.LessThan:
			case ExpressionType.LessThanOrEqual:
			case ExpressionType.Modulo:
			case ExpressionType.Multiply:
			case ExpressionType.MultiplyChecked:
			case ExpressionType.NotEqual:
			case ExpressionType.Or:
			case ExpressionType.OrElse:
			case ExpressionType.Power:
			case ExpressionType.RightShift:
			case ExpressionType.Subtract:
			case ExpressionType.SubtractChecked:
				return Binary((BinaryExpression)expression, constExprs, paramExprs);
			case ExpressionType.ArrayLength:
			case ExpressionType.Negate:
			case ExpressionType.UnaryPlus:
			case ExpressionType.NegateChecked:
			case ExpressionType.Not:
				return Unary((UnaryExpression)expression, constExprs, paramExprs);
			case ExpressionType.Quote:
				return (Closure closure) => ((UnaryExpression)expression).Operand;
			case ExpressionType.Call:
				return Call((MethodCallExpression)expression, constExprs, paramExprs);
			case ExpressionType.Conditional:
				return Conditional((ConditionalExpression)expression, constExprs, paramExprs);
			case ExpressionType.Constant:
				return Constant((ConstantExpression)expression, constExprs, paramExprs);
			case ExpressionType.Invoke:
				return Invocation((InvocationExpression)expression, constExprs, paramExprs);
			case ExpressionType.Lambda:
				return Lambda((LambdaExpression)expression, constExprs, paramExprs);
			case ExpressionType.ListInit:
				return ListInit((ListInitExpression)expression, constExprs, paramExprs);
			case ExpressionType.MemberAccess:
				return MemberAccess((MemberExpression)expression, constExprs, paramExprs);
			case ExpressionType.MemberInit:
				return MemberInit((MemberInitExpression)expression, constExprs, paramExprs);
			case ExpressionType.New:
				return New((NewExpression)expression, constExprs, paramExprs);
			case ExpressionType.NewArrayInit:
			case ExpressionType.NewArrayBounds:
				return NewArray((NewArrayExpression)expression, constExprs, paramExprs);
			case ExpressionType.Parameter:
				return Parameter((ParameterExpression)expression, constExprs, paramExprs);
			case ExpressionType.Convert:
			case ExpressionType.ConvertChecked:
				return Convert((UnaryExpression)expression, constExprs, paramExprs);
			case ExpressionType.TypeAs:
				return TypeAs((UnaryExpression)expression, constExprs, paramExprs);
			case ExpressionType.TypeIs:
				return TypeIs((TypeBinaryExpression)expression, constExprs, paramExprs);
			default:
				throw new InvalidOperationException(string.Format(Resources.EXCEPTION_COMPIL_UNKNOWNEXPRTYPE, expression.Type));
			}
		}

		private static ExecuteFunc Conditional(ConditionalExpression conditionalExpression, ConstantExpression[] constExprs, ParameterExpression[] paramExprs)
		{
			ExecuteFunc trueFn = Expression(conditionalExpression.IfTrue, constExprs, paramExprs);
			ExecuteFunc falseFn = Expression(conditionalExpression.IfFalse, constExprs, paramExprs);
			ExecuteFunc testFn = Expression(conditionalExpression.Test, constExprs, paramExprs);
			return (Closure closure) => (!closure.Unbox<bool>(testFn(closure))) ? falseFn(closure) : trueFn(closure);
		}

		private static ExecuteFunc Constant(ConstantExpression constantExpression, ConstantExpression[] constExprs, ParameterExpression[] paramExprs)
		{
			return (Closure closure) => closure.Constants[Array.IndexOf(constExprs, constantExpression)];
		}

		private static ExecuteFunc Invocation(InvocationExpression invocationExpression, ConstantExpression[] constExprs, ParameterExpression[] paramExprs)
		{
			ExecuteFunc target = Expression(invocationExpression.Expression, constExprs, paramExprs);
			ExecuteFunc[] argsFns = invocationExpression.Arguments.Select((Expression e) => Expression(e, constExprs, paramExprs)).ToArray();
			return (Closure closure) =>
			{
				Delegate obj = (Delegate)target(closure);
				object[] array = new object[argsFns.Length];
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = argsFns[i](closure);
				}
				return obj.DynamicInvoke(array);
			};
		}

		private static ExecuteFunc Lambda(LambdaExpression lambdaExpression, ConstantExpression[] constExprs, ParameterExpression[] paramExprs)
		{
			if (!lambdaExpression.Type.IsGenericType)
			{
				throw new NotSupportedException(Resources.EXCEPTION_COMPIL_ONLYFUNCLAMBDASISSUPPORTED);
			}
			Type genericTypeDefinition = lambdaExpression.Type.GetGenericTypeDefinition();
			if (genericTypeDefinition != typeof(Func<>) && genericTypeDefinition != typeof(Func<, >) && genericTypeDefinition != typeof(Func<, , >) && genericTypeDefinition != typeof(Func<, , , >) && genericTypeDefinition != typeof(Func<, , , , >))
			{
				throw new NotSupportedException(Resources.EXCEPTION_COMPIL_ONLYFUNCLAMBDASISSUPPORTED);
			}
			Type[] funcArguments = lambdaExpression.Type.GetGenericArguments();
			MethodInfo methodInfo = typeof(Executor).GetMethods(BindingFlags.Static | BindingFlags.Public).Single((MethodInfo m) => m.Name == "Prepare" && m.GetGenericArguments().Length == funcArguments.Length);
			MethodInfo prepareMethod = methodInfo.MakeGenericMethod(funcArguments);
			return (Closure closure) =>
			{
				Expression expression = lambdaExpression.Body;
				ReadOnlyCollection<ParameterExpression> parameters = lambdaExpression.Parameters;
				if (paramExprs.Length != 0)
				{
					Dictionary<Expression, Expression> dictionary = new Dictionary<Expression, Expression>(paramExprs.Length);
					ParameterExpression[] array = paramExprs;
					foreach (ParameterExpression parameterExpression in array)
					{
						object value = closure.Locals[3 + Array.IndexOf(paramExprs, parameterExpression)];
						dictionary.Add(parameterExpression, System.Linq.Expressions.Expression.Constant(value, parameterExpression.Type));
					}
					expression = ExpressionSubstitutor.Visit(expression, dictionary);
				}
				return prepareMethod.Invoke(null, new object[2] { expression, parameters });
			};
		}

		private static ExecuteFunc ListInit(ListInitExpression listInitExpression, ConstantExpression[] constExprs, ParameterExpression[] paramExprs)
		{
			ExecuteFunc newFn = New(listInitExpression.NewExpression, constExprs, paramExprs);
			var listInits = (from elemInit in listInitExpression.Initializers
				let argsFns = elemInit.Arguments.Select((Expression e) => Expression(e, constExprs, paramExprs)).ToArray()
				select new
				{
					addMethod = elemInit.AddMethod,
					argsFns = argsFns
				}).ToArray();
			return (Closure closure) =>
			{
				object obj = newFn(closure);
				if (listInits.Length == 0)
				{
					return obj;
				}
				var array = listInits;
				foreach (var anon in array)
				{
					MethodInfo addMethod = anon.addMethod;
					object[] array2 = new object[anon.argsFns.Length];
					for (int j = 0; j < anon.argsFns.Length; j++)
					{
						array2[j] = anon.argsFns[j](closure);
					}
					addMethod.Invoke(obj, array2);
				}
				return obj;
			};
		}

		private static ExecuteFunc MemberAccess(MemberExpression memberExpression, ConstantExpression[] constExprs, ParameterExpression[] paramExprs)
		{
			ExecuteFunc valueFn = Expression(memberExpression.Expression, constExprs, paramExprs);
			return (Closure closure) =>
			{
				object obj = valueFn(closure);
				MemberInfo member = memberExpression.Member;
				return (member is FieldInfo) ? ((FieldInfo)member).GetValue(obj) : ((PropertyInfo)member).GetValue(obj, null);
			};
		}

		private static ExecuteFunc MemberInit(MemberInitExpression memberInitExpression, ConstantExpression[] constExprs, ParameterExpression[] paramExprs)
		{
			ExecuteFunc newFn = New(memberInitExpression.NewExpression, constExprs, paramExprs);
			ExecuteFunc memberAssignments = MemberAssignments(memberInitExpression.Bindings, constExprs, paramExprs);
			ExecuteFunc listBindings = MemberListBindings(memberInitExpression.Bindings, constExprs, paramExprs);
			ExecuteFunc memberMemberBindings = MemberMemberBindings(memberInitExpression.Bindings, constExprs, paramExprs);
			return (Closure closure) =>
			{
				object obj = newFn(closure);
				closure.Locals[0] = obj;
				memberAssignments(closure);
				closure.Locals[0] = obj;
				listBindings(closure);
				closure.Locals[0] = obj;
				memberMemberBindings(closure);
				closure.Locals[0] = null;
				return obj;
			};
		}

		private static ExecuteFunc MemberAssignments(IEnumerable<MemberBinding> bindings, ConstantExpression[] constExprs, ParameterExpression[] paramExprs)
		{
			var assignFns = (from bind in bindings
				let assign = bind as MemberAssignment
				where assign != null
				select new
				{
					member = bind.Member,
					valueFn = Expression(assign.Expression, constExprs, paramExprs)
				}).ToArray();
			return (Closure closure) =>
			{
				object obj = closure.Locals[0];
				if (assignFns.Length == 0)
				{
					return obj;
				}
				var array = assignFns;
				foreach (var obj2 in array)
				{
					MemberInfo member = obj2.member;
					ExecuteFunc valueFn = obj2.valueFn;
					if (member is FieldInfo)
					{
						((FieldInfo)member).SetValue(obj, valueFn(closure));
					}
					else
					{
						((PropertyInfo)member).SetValue(obj, valueFn(closure), null);
					}
				}
				return obj;
			};
		}

		private static ExecuteFunc MemberListBindings(IEnumerable<MemberBinding> bindings, ConstantExpression[] constExprs, ParameterExpression[] paramExprs)
		{
			var listBindGroups = (from bind in bindings
				let listBind = bind as MemberListBinding
				where listBind != null
				from elemInit in listBind.Initializers
				let argsFns = elemInit.Arguments.Select((Expression e) => Expression(e, constExprs, paramExprs)).ToArray()
				select new
				{
					member = bind.Member,
					addMethod = elemInit.AddMethod,
					argsFns = argsFns
				}).ToLookup(m => m.member);
			return (Closure closure) =>
			{
				object obj = closure.Locals[0];
				if (listBindGroups.Count == 0)
				{
					return obj;
				}
				foreach (var item in listBindGroups)
				{
					MemberInfo key = item.Key;
					object obj2 = null;
					obj2 = ((!(key is FieldInfo)) ? ((PropertyInfo)key).GetValue(obj, null) : ((FieldInfo)key).GetValue(obj));
					if (obj2 == null)
					{
						throw new NullReferenceException();
					}
					foreach (var item2 in item)
					{
						MethodInfo addMethod = item2.addMethod;
						object[] array = new object[item2.argsFns.Length];
						for (int i = 0; i < item2.argsFns.Length; i++)
						{
							array[i] = item2.argsFns[i](closure);
						}
						addMethod.Invoke(obj2, array);
					}
				}
				return obj;
			};
		}

		private static ExecuteFunc MemberMemberBindings(IEnumerable<MemberBinding> bindings, ConstantExpression[] constExprs, ParameterExpression[] paramExprs)
		{
			var bindGroups = (from bind in bindings
				let memberBinding = bind as MemberMemberBinding
				where memberBinding != null
				let memberAssignments = MemberAssignments(memberBinding.Bindings, constExprs, paramExprs)
				let listBindings = MemberListBindings(memberBinding.Bindings, constExprs, paramExprs)
				let memberMemberBindings = MemberMemberBindings(memberBinding.Bindings, constExprs, paramExprs)
				select new
				{
					member = memberBinding.Member,
					memberAssignments = memberAssignments,
					listBindings = listBindings,
					memberMemberBindings = memberMemberBindings
				}).ToLookup(m => m.member);
			return (Closure closure) =>
			{
				object obj = closure.Locals[0];
				if (bindGroups.Count == 0)
				{
					return obj;
				}
				foreach (var item in bindGroups)
				{
					MemberInfo key = item.Key;
					object obj2 = null;
					obj2 = ((!(key is FieldInfo)) ? ((PropertyInfo)key).GetValue(obj, null) : ((FieldInfo)key).GetValue(obj));
					if (obj2 == null)
					{
						throw new NullReferenceException();
					}
					foreach (var item2 in item)
					{
						closure.Locals[0] = obj2;
						item2.memberAssignments(closure);
						closure.Locals[0] = obj2;
						item2.listBindings(closure);
						closure.Locals[0] = obj2;
						item2.memberMemberBindings(closure);
					}
				}
				return obj;
			};
		}

		private static ExecuteFunc Call(MethodCallExpression methodCallExpression, ConstantExpression[] constExprs, ParameterExpression[] paramExprs)
		{
			ExecuteFunc targetFn = Expression(methodCallExpression.Object, constExprs, paramExprs);
			ExecuteFunc[] argsFns = methodCallExpression.Arguments.Select((Expression e) => Expression(e, constExprs, paramExprs)).ToArray();
			InvokeOperation invokeFn = MethodCall.TryCreate(methodCallExpression.Method);
			if (invokeFn != null)
			{
				return (Closure closure) => invokeFn(closure, argsFns);
			}
			return (Closure closure) =>
			{
				object obj = targetFn(closure);
				object[] array = new object[argsFns.Length];
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = argsFns[i](closure);
				}
				return methodCallExpression.Method.Invoke(obj, array);
			};
		}

		private static ExecuteFunc New(NewExpression newExpression, ConstantExpression[] constExprs, ParameterExpression[] paramExprs)
		{
			ExecuteFunc[] valuesFns = newExpression.Arguments.Select((Expression e) => Expression(e, constExprs, paramExprs)).ToArray();
			return (Closure closure) =>
			{
				object[] array = new object[valuesFns.Length];
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = valuesFns[i](closure);
				}
				object[] array2 = array.Take(newExpression.Constructor.GetParameters().Length).ToArray();
				object obj = (IsNullable(newExpression.Type) ? null : Activator.CreateInstance(newExpression.Type, array2));
				if (newExpression.Members != null)
				{
					for (int j = 0; j < newExpression.Members.Count; j++)
					{
						MemberInfo memberInfo = newExpression.Members[j];
						if (memberInfo is FieldInfo)
						{
							((FieldInfo)memberInfo).SetValue(obj, array[array2.Length + j]);
						}
						else
						{
							((PropertyInfo)memberInfo).SetValue(obj, array[array2.Length + j], null);
						}
					}
				}
				return obj;
			};
		}

		private static ExecuteFunc NewArray(NewArrayExpression newArrayExpression, ConstantExpression[] constExprs, ParameterExpression[] paramExprs)
		{
			if (newArrayExpression.NodeType == ExpressionType.NewArrayBounds)
			{
				ExecuteFunc[] lengthFns = newArrayExpression.Expressions.Select((Expression e) => Expression(e, constExprs, paramExprs)).ToArray();
				return (Closure closure) =>
				{
					int[] array = new int[lengthFns.Length];
					for (int i = 0; i < lengthFns.Length; i++)
					{
						array[i] = closure.Unbox<int>(lengthFns[i](closure));
					}
					return Array.CreateInstance(newArrayExpression.Type.GetElementType(), array);
				};
			}
			ExecuteFunc[] valuesFns = newArrayExpression.Expressions.Select((Expression e) => Expression(e, constExprs, paramExprs)).ToArray();
			return (Closure closure) =>
			{
				Array array = Array.CreateInstance(newArrayExpression.Type.GetElementType(), valuesFns.Length);
				for (int i = 0; i < valuesFns.Length; i++)
				{
					array.SetValue(valuesFns[i](closure), i);
				}
				return array;
			};
		}

		private static ExecuteFunc Parameter(ParameterExpression parameterExpression, ConstantExpression[] constExprs, ParameterExpression[] paramExprs)
		{
			return (Closure closure) => closure.Locals[3 + Array.IndexOf(paramExprs, parameterExpression)];
		}

		private static ExecuteFunc TypeIs(TypeBinaryExpression typeBinaryExpression, ConstantExpression[] constExprs, ParameterExpression[] paramExprs)
		{
			ExecuteFunc valueFn = Expression(typeBinaryExpression.Expression, constExprs, paramExprs);
			return (Closure closure) =>
			{
				object obj = valueFn(closure);
				return (obj == null) ? ((object)false) : ((object)typeBinaryExpression.TypeOperand.IsAssignableFrom(obj.GetType()));
			};
		}

		private static ExecuteFunc TypeAs(UnaryExpression typeAsExpression, ConstantExpression[] constExprs, ParameterExpression[] paramExprs)
		{
			if (typeAsExpression.Type.IsValueType)
			{
				return Convert(typeAsExpression, constExprs, paramExprs);
			}
			ExecuteFunc valueFn = Expression(typeAsExpression.Operand, constExprs, paramExprs);
			return (Closure closure) =>
			{
				object obj = valueFn(closure);
				if (obj == null)
				{
					return (object)null;
				}
				return (!typeAsExpression.Type.IsAssignableFrom(obj.GetType())) ? null : obj;
			};
		}

		private static ExecuteFunc Convert(UnaryExpression convertExpression, ConstantExpression[] constExprs, ParameterExpression[] paramExprs)
		{
			ExecuteFunc valueFn = Expression(convertExpression.Operand, constExprs, paramExprs);
			UnaryOperation convertOperator = WrapUnaryOperation(convertExpression.Method) ?? WrapUnaryOperation(convertExpression.Type.GetMethods(BindingFlags.Static | BindingFlags.Public).FirstOrDefault((MethodInfo m) => (string.Equals(m.Name, "op_Explicit", StringComparison.Ordinal) || string.Equals(m.Name, "op_Implicit", StringComparison.Ordinal)) && m.ReturnType == convertExpression.Type && m.GetParameters().Length == 1 && m.GetParameters()[0].ParameterType == convertExpression.Operand.Type));
			Type toType = Nullable.GetUnderlyingType(convertExpression.Type) ?? convertExpression.Type;
			bool isToTypeNullable = IsNullable(convertExpression.Type);
			Type fromType = Nullable.GetUnderlyingType(convertExpression.Operand.Type) ?? convertExpression.Operand.Type;
			bool isFromTypeNullable = IsNullable(convertExpression.Operand);
			return (Closure closure) =>
			{
				object obj = closure.Unbox<object>(valueFn(closure));
				if (obj == null && (!convertExpression.Type.IsValueType | isToTypeNullable))
				{
					return (object)null;
				}
				ExpressionType expressionType = convertExpression.NodeType;
				if (expressionType != ExpressionType.Convert)
				{
					expressionType = ExpressionType.ConvertChecked;
				}
				if ((fromType == typeof(object) || fromType == typeof(ValueType) || fromType.IsInterface) && toType.IsValueType)
				{
					if (obj == null)
					{
						throw new NullReferenceException("Attempt to unbox a null value.");
					}
					if (obj.GetType() == toType)
					{
						return obj;
					}
					throw new InvalidCastException();
				}
				if (fromType.IsValueType && (toType == typeof(object) || toType == typeof(ValueType) || toType.IsInterface))
				{
					if (!toType.IsInstanceOfType(obj))
					{
						return (object)null;
					}
					return obj;
				}
				if (toType.IsEnum && (fromType == typeof(byte) || fromType == typeof(sbyte) || fromType == typeof(short) || fromType == typeof(ushort) || fromType == typeof(int) || fromType == typeof(uint) || fromType == typeof(long) || fromType == typeof(ulong)))
				{
					if (obj == null)
					{
						throw new NullReferenceException("Attempt to unbox a null value.");
					}
					obj = Intrinsic.Convert(closure, obj, Enum.GetUnderlyingType(toType), convertExpression.NodeType, null);
					return Enum.ToObject(toType, closure.Unbox<object>(obj));
				}
				if (fromType.IsEnum && (toType == typeof(byte) || toType == typeof(sbyte) || toType == typeof(short) || toType == typeof(ushort) || toType == typeof(int) || toType == typeof(uint) || toType == typeof(long) || toType == typeof(ulong)))
				{
					if (obj == null)
					{
						throw new NullReferenceException("Attempt to unbox a null value.");
					}
					obj = System.Convert.ChangeType(obj, Enum.GetUnderlyingType(fromType));
					return Intrinsic.Convert(closure, obj, toType, convertExpression.NodeType, null);
				}
				if (toType.IsValueType & isFromTypeNullable)
				{
					if (obj == null)
					{
						throw new NullReferenceException("Attempt to unbox a null value.");
					}
					obj = Intrinsic.Convert(closure, obj, toType, convertExpression.NodeType, null);
				}
				else if (toType.IsInstanceOfType(obj))
				{
					return obj;
				}
				return Intrinsic.Convert(closure, obj, toType, expressionType, convertOperator);
			};
		}

		private static ExecuteFunc Unary(UnaryExpression unaryExpression, ConstantExpression[] constExprs, ParameterExpression[] paramExprs)
		{
			ExecuteFunc valueFn = Expression(unaryExpression.Operand, constExprs, paramExprs);
			UnaryOperation opUnaryNegation = WrapUnaryOperation(unaryExpression.Method) ?? WrapUnaryOperation(unaryExpression.Operand.Type, "op_UnaryNegation");
			UnaryOperation opUnaryPlus = WrapUnaryOperation(unaryExpression.Method) ?? WrapUnaryOperation(unaryExpression.Operand.Type, "op_UnaryPlus");
			UnaryOperation opOnesComplement = WrapUnaryOperation(unaryExpression.Method) ?? WrapUnaryOperation(unaryExpression.Operand.Type, "op_OnesComplement");
			bool isNullable = IsNullable(unaryExpression.Operand);
			return (Closure closure) =>
			{
				object obj = valueFn(closure);
				if (isNullable && obj == null && unaryExpression.NodeType != ExpressionType.ArrayLength)
				{
					return (object)null;
				}
				switch (unaryExpression.NodeType)
				{
				case ExpressionType.Negate:
				case ExpressionType.NegateChecked:
					return Intrinsic.UnaryOperation(closure, obj, unaryExpression.NodeType, opUnaryNegation);
				case ExpressionType.UnaryPlus:
					return Intrinsic.UnaryOperation(closure, obj, unaryExpression.NodeType, opUnaryPlus);
				case ExpressionType.Not:
					return Intrinsic.UnaryOperation(closure, obj, unaryExpression.NodeType, opOnesComplement);
				case ExpressionType.ArrayLength:
					return closure.Unbox<Array>(obj).Length;
				default:
					throw new InvalidOperationException(string.Format(Resources.EXCEPTION_COMPIL_UNKNOWNUNARYEXPRTYPE, unaryExpression.Type));
				}
			};
		}

		private static ExecuteFunc ArrayIndex(Expression expression, ConstantExpression[] constExprs, ParameterExpression[] paramExprs)
		{
			BinaryExpression binaryExpression = expression as BinaryExpression;
			ExecuteFunc leftFn = ((binaryExpression != null) ? Expression(binaryExpression.Left, constExprs, paramExprs) : null);
			ExecuteFunc rightFn = ((binaryExpression != null) ? Expression(binaryExpression.Right, constExprs, paramExprs) : null);
			MethodCallExpression methodCallExpression = expression as MethodCallExpression;
			if (binaryExpression != null)
			{
				return (Closure closure) =>
				{
					object boxed = leftFn(closure);
					object boxed2 = rightFn(closure);
					return (!closure.Is<int[]>(boxed2)) ? closure.Unbox<Array>(boxed).GetValue(closure.Unbox<int>(boxed2)) : closure.Unbox<Array>(boxed).GetValue(closure.Unbox<int[]>(boxed2));
				};
			}
			return Call(methodCallExpression, constExprs, paramExprs);
		}

		private static ExecuteFunc Binary(BinaryExpression binaryExpression, ConstantExpression[] constExprs, ParameterExpression[] paramExprs)
		{
			ExecuteFunc leftFn = Expression(binaryExpression.Left, constExprs, paramExprs);
			ExecuteFunc rightFn = Expression(binaryExpression.Right, constExprs, paramExprs);
			BinaryOperation opAddition = WrapBinaryOperation(binaryExpression.Method) ?? WrapBinaryOperation(binaryExpression.Left.Type, "op_Addition");
			BinaryOperation opBitwiseAnd = WrapBinaryOperation(binaryExpression.Method) ?? WrapBinaryOperation(binaryExpression.Left.Type, "op_BitwiseAnd");
			BinaryOperation opDivision = WrapBinaryOperation(binaryExpression.Method) ?? WrapBinaryOperation(binaryExpression.Left.Type, "op_Division");
			BinaryOperation opEquality = WrapBinaryOperation(binaryExpression.Method) ?? WrapBinaryOperation(binaryExpression.Left.Type, "op_Equality");
			BinaryOperation opInequality = WrapBinaryOperation(binaryExpression.Method) ?? WrapBinaryOperation(binaryExpression.Left.Type, "op_Inequality");
			BinaryOperation opExclusiveOr = WrapBinaryOperation(binaryExpression.Method) ?? WrapBinaryOperation(binaryExpression.Left.Type, "op_ExclusiveOr");
			BinaryOperation opGreaterThan = WrapBinaryOperation(binaryExpression.Method) ?? WrapBinaryOperation(binaryExpression.Left.Type, "op_GreaterThan");
			BinaryOperation opGreaterThanOrEqual = WrapBinaryOperation(binaryExpression.Method) ?? WrapBinaryOperation(binaryExpression.Left.Type, "op_GreaterThanOrEqual");
			BinaryOperation opLessThan = WrapBinaryOperation(binaryExpression.Method) ?? WrapBinaryOperation(binaryExpression.Left.Type, "op_LessThan");
			BinaryOperation opLessThanOrEqual = WrapBinaryOperation(binaryExpression.Method) ?? WrapBinaryOperation(binaryExpression.Left.Type, "op_LessThanOrEqual");
			BinaryOperation opModulus = WrapBinaryOperation(binaryExpression.Method) ?? WrapBinaryOperation(binaryExpression.Left.Type, "op_Modulus");
			BinaryOperation opMultiply = WrapBinaryOperation(binaryExpression.Method) ?? WrapBinaryOperation(binaryExpression.Left.Type, "op_Multiply");
			BinaryOperation opBitwiseOr = WrapBinaryOperation(binaryExpression.Method) ?? WrapBinaryOperation(binaryExpression.Left.Type, "op_BitwiseOr");
			BinaryOperation opSubtraction = WrapBinaryOperation(binaryExpression.Method) ?? WrapBinaryOperation(binaryExpression.Left.Type, "op_Subtraction");
			bool isNullable = IsNullable(binaryExpression.Left) || IsNullable(binaryExpression.Right);
			return (Closure closure) =>
			{
				object obj = leftFn(closure);
				object obj2 = rightFn(closure);
				if (isNullable && (obj == null || obj2 == null) && binaryExpression.NodeType != ExpressionType.Coalesce && binaryExpression.NodeType != ExpressionType.ArrayIndex)
				{
					switch (binaryExpression.NodeType)
					{
					case ExpressionType.Equal:
						if (obj != obj2)
						{
							return FalseObject;
						}
						return TrueObject;
					case ExpressionType.NotEqual:
						if (obj != obj2)
						{
							return TrueObject;
						}
						return FalseObject;
					case ExpressionType.GreaterThan:
					case ExpressionType.GreaterThanOrEqual:
					case ExpressionType.LessThan:
					case ExpressionType.LessThanOrEqual:
						return FalseObject;
					case ExpressionType.And:
						if (object.Equals(obj, FalseObject) || object.Equals(obj2, FalseObject))
						{
							return FalseObject;
						}
						break;
					case ExpressionType.Or:
						if (object.Equals(obj, TrueObject) || object.Equals(obj2, TrueObject))
						{
							return TrueObject;
						}
						break;
					}
					return (object)null;
				}
				switch (binaryExpression.NodeType)
				{
				case ExpressionType.Add:
				case ExpressionType.AddChecked:
					return Intrinsic.BinaryOperation(closure, obj, obj2, binaryExpression.NodeType, opAddition);
				case ExpressionType.And:
					return Intrinsic.BinaryOperation(closure, obj, obj2, binaryExpression.NodeType, opBitwiseAnd);
				case ExpressionType.Coalesce:
					return obj ?? obj2;
				case ExpressionType.Divide:
					return Intrinsic.BinaryOperation(closure, obj, obj2, binaryExpression.NodeType, opDivision);
				case ExpressionType.Equal:
					return Intrinsic.BinaryOperation(closure, obj, obj2, binaryExpression.NodeType, opEquality);
				case ExpressionType.NotEqual:
					return Intrinsic.BinaryOperation(closure, obj, obj2, binaryExpression.NodeType, opInequality);
				case ExpressionType.ExclusiveOr:
					return Intrinsic.BinaryOperation(closure, obj, obj2, binaryExpression.NodeType, opExclusiveOr);
				case ExpressionType.GreaterThan:
					return Intrinsic.BinaryOperation(closure, obj, obj2, binaryExpression.NodeType, opGreaterThan);
				case ExpressionType.GreaterThanOrEqual:
					return Intrinsic.BinaryOperation(closure, obj, obj2, binaryExpression.NodeType, opGreaterThanOrEqual);
				case ExpressionType.AndAlso:
				case ExpressionType.LeftShift:
				case ExpressionType.OrElse:
				case ExpressionType.Power:
				case ExpressionType.RightShift:
					return Intrinsic.BinaryOperation(closure, obj, obj2, binaryExpression.NodeType, null);
				case ExpressionType.LessThan:
					return Intrinsic.BinaryOperation(closure, obj, obj2, binaryExpression.NodeType, opLessThan);
				case ExpressionType.LessThanOrEqual:
					return Intrinsic.BinaryOperation(closure, obj, obj2, binaryExpression.NodeType, opLessThanOrEqual);
				case ExpressionType.Modulo:
					return Intrinsic.BinaryOperation(closure, obj, obj2, binaryExpression.NodeType, opModulus);
				case ExpressionType.Multiply:
				case ExpressionType.MultiplyChecked:
					return Intrinsic.BinaryOperation(closure, obj, obj2, binaryExpression.NodeType, opMultiply);
				case ExpressionType.Or:
					return Intrinsic.BinaryOperation(closure, obj, obj2, binaryExpression.NodeType, opBitwiseOr);
				case ExpressionType.Subtract:
				case ExpressionType.SubtractChecked:
					return Intrinsic.BinaryOperation(closure, obj, obj2, binaryExpression.NodeType, opSubtraction);
				default:
					throw new InvalidOperationException(string.Format(Resources.EXCEPTION_COMPIL_UNKNOWNBINARYEXPRTYPE, binaryExpression.NodeType));
				}
			};
		}

		private static bool IsNullable(Expression expression)
		{
			if (expression == null)
			{
				throw new ArgumentException("expression");
			}
			if (expression is ConstantExpression constantExpression && constantExpression.Type == typeof(object) && constantExpression.Value == null)
			{
				return true;
			}
			return IsNullable(expression.Type);
		}

		private static bool IsNullable(Type type)
		{
			if (type == null)
			{
				throw new ArgumentException("type");
			}
			return Nullable.GetUnderlyingType(type) != null;
		}

		private static UnaryOperation CreateUnaryOperationFn(MethodInfo method)
		{
			if (method == null)
			{
				throw new ArgumentNullException("method");
			}
			return (UnaryOperation)Delegate.CreateDelegate(typeof(UnaryOperation), method, throwOnBindFailure: true);
		}

		private static BinaryOperation CreateBinaryOperationFn(MethodInfo method)
		{
			if (method == null)
			{
				throw new ArgumentNullException("method");
			}
			return (BinaryOperation)Delegate.CreateDelegate(typeof(BinaryOperation), method, throwOnBindFailure: true);
		}

		private static UnaryOperation WrapUnaryOperation(Type type, string methodName)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			if (methodName == null)
			{
				throw new ArgumentNullException("methodName");
			}
			return WrapUnaryOperation(type.GetMethod(methodName, BindingFlags.Static | BindingFlags.Public));
		}

		private static UnaryOperation WrapUnaryOperation(MethodInfo method)
		{
			if (method == null)
			{
				return null;
			}
			InvokeOperation invoker = MethodCall.TryCreate(method);
			if (invoker != null)
			{
				ExecuteFunc[] argFns = new ExecuteFunc[1]
				{
					(Closure closure) => closure.Locals[0]
				};
				return (Closure closure, object operand) =>
				{
					closure.Locals[0] = operand;
					object result = invoker(closure, argFns);
					closure.Locals[0] = null;
					return result;
				};
			}
			return (Closure closure, object operand) => method.Invoke(null, new object[1] { operand });
		}

		private static BinaryOperation WrapBinaryOperation(Type type, string methodName)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			if (methodName == null)
			{
				throw new ArgumentNullException("methodName");
			}
			MethodInfo method = type.GetMethod(methodName, BindingFlags.Static | BindingFlags.Public);
			if (method == null)
			{
				return null;
			}
			return WrapBinaryOperation(method);
		}

		private static BinaryOperation WrapBinaryOperation(MethodInfo method)
		{
			if (method == null)
			{
				return null;
			}
			InvokeOperation invoker = MethodCall.TryCreate(method);
			if (invoker != null)
			{
				ExecuteFunc[] argFns = new ExecuteFunc[2]
				{
					(Closure closure) => closure.Locals[0],
					(Closure closure) => closure.Locals[1]
				};
				return (Closure closure, object left, object right) =>
				{
					closure.Locals[0] = left;
					closure.Locals[1] = right;
					object result = invoker(closure, argFns);
					closure.Locals[0] = null;
					closure.Locals[1] = null;
					return result;
				};
			}
			return (Closure closure, object left, object right) => method.Invoke(null, new object[2] { left, right });
		}
	}
}
