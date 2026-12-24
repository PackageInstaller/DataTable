namespace RedSaw.CommandLineInterface
{
	public static class CommandCreator
	{
		[CompilerGenerated]
		private sealed class <CollectCommands>d__0<T> : IEnumerable<Command>, IEnumerable, IEnumerator<Command>, IEnumerator, IDisposable where T : CommandAttribute
		{
			private int <>1__state;

			private Command <>2__current;

			private int <>l__initialThreadId;

			private System.Type[] types;

			public System.Type[] <>3__types;

			private System.Type[] <>7__wrap1;

			private int <>7__wrap2;

			private MethodInfo[] <>7__wrap3;

			private int <>7__wrap4;

			Command IEnumerator<Command>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <CollectCommands>d__0(int <>1__state)
			{
				this.<>1__state = <>1__state;
				<>l__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = <>1__state;
				if (num != 0)
				{
					if (num != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						return (byte)(0) != 0;
					}
					<>1__state = -1;
					goto IL_0131;
				}
				<>1__state = -1;
				<>7__wrap1 = types;
				<>7__wrap2 = 0;
				goto IL_0184;
				IL_0149:
				if (<>7__wrap4 < <>7__wrap3.Length)
				{
					MethodInfo methodInfo = <>7__wrap3[<>7__wrap4];
					T customAttribute = methodInfo.GetCustomAttribute<T>();
					if (customAttribute != null)
					{
						Command command = new Command(methodInfo.Name, ((CommandAttribute)(customAttribute)).Desc, ((CommandAttribute)(customAttribute)).Tag, methodInfo, customAttribute.ConfigGroup, ((CommandAttribute)(customAttribute)).Privoty);
						<>2__current = command;
						<>1__state = 1;
						return (byte)(1) != 0;
					}
					goto IL_0131;
				}
				<>7__wrap3 = null;
				<>7__wrap2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0184;
				IL_0131:
				<>7__wrap4 += 1;
				goto IL_0149;
				IL_0184:
				if (<>7__wrap2 < <>7__wrap1.Length)
				{
					System.Type type2 = <>7__wrap1[<>7__wrap2];
					<>7__wrap3 = type2.GetMethods((BindingFlags)56);
					<>7__wrap4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0149;
				}
				<>7__wrap1 = null;
				return (byte)(0) != 0;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<Command> IEnumerable<Command>.GetEnumerator()
			{
				<CollectCommands>d__0<T> obj;
				if (<>1__state == -2 && <>l__initialThreadId == Environment.CurrentManagedThreadId)
				{
					<>1__state = ExprUtility.Multiply((-1691519837), (0));
					obj = this;
				}
				else
				{
					obj = new <CollectCommands>d__0<T>(0);
				}
				obj.types = <>3__types;
				return obj;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<Command>)this).GetEnumerator();
			}
		}

		[CompilerGenerated]
		private sealed class <CollectProperties>d__1<T> : IEnumerable<StackProperty>, IEnumerable, IEnumerator<StackProperty>, IEnumerator, IDisposable where T : CommandPropertyAttribute
		{
			private int <>1__state;

			private StackProperty <>2__current;

			private int <>l__initialThreadId;

			private System.Type[] <>7__wrap1;

			private int <>7__wrap2;

			private System.Type <type>5__4;

			private PropertyInfo[] <>7__wrap4;

			private int <>7__wrap5;

			private FieldInfo[] <>7__wrap6;

			StackProperty IEnumerator<StackProperty>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <CollectProperties>d__1(int <>1__state)
			{
				this.<>1__state = <>1__state;
				<>l__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				switch (<>1__state)
				{
				default:
					return (byte)(0) != 0;
				case 0:
					<>1__state = -1;
					<>7__wrap1 = Assembly.GetExecutingAssembly().GetTypes();
					<>7__wrap2 = 0;
					goto IL_0271;
				case 1:
					<>1__state = -1;
					goto IL_011b;
				case 2:
					{
						<>1__state = -1;
						goto IL_0217;
					}
					IL_0271:
					if (<>7__wrap2 < <>7__wrap1.Length)
					{
						<type>5__4 = <>7__wrap1[<>7__wrap2];
						<>7__wrap4 = <type>5__4.GetProperties((BindingFlags)56);
						<>7__wrap5 = 0;
						goto IL_013c;
					}
					<>7__wrap1 = null;
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					IL_011b:
					<>7__wrap5 = ExprUtility.Add((<>7__wrap5), (1));
					goto IL_013c;
					IL_0217:
					<>7__wrap5 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0238;
					IL_013c:
					if (<>7__wrap5 < <>7__wrap4.Length)
					{
						PropertyInfo propertyInfo = <>7__wrap4[<>7__wrap5];
						T customAttribute = propertyInfo.GetCustomAttribute<T>();
						if (customAttribute != null)
						{
							StackProperty stackProperty = ((PropertyInfo)(propertyInfo)).CreateStackProperty((string)(customAttribute.Name ?? propertyInfo.Name), (string)(customAttribute.Desc), (string)(customAttribute.Tag));
							if (stackProperty != null)
							{
								<>2__current = stackProperty;
								<>1__state = 1;
								return (byte)(1) != 0;
							}
						}
						goto IL_011b;
					}
					<>7__wrap4 = null;
					<>7__wrap6 = <type>5__4.GetFields((BindingFlags)56);
					<>7__wrap5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0238;
					IL_0238:
					if (<>7__wrap5 < <>7__wrap6.Length)
					{
						FieldInfo fieldInfo = <>7__wrap6[<>7__wrap5];
						T customAttribute2 = fieldInfo.GetCustomAttribute<T>();
						if (customAttribute2 != null)
						{
							StackProperty stackProperty2 = ((FieldInfo)(fieldInfo)).CreateStackProperty((string)(customAttribute2.Name ?? fieldInfo.Name), (string)(customAttribute2.Desc), (string)(customAttribute2.Tag));
							if (stackProperty2 != null)
							{
								<>2__current = stackProperty2;
								<>1__state = 2;
								return (byte)(1) != 0;
							}
						}
						goto IL_0217;
					}
					<>7__wrap6 = null;
					<type>5__4 = null;
					<>7__wrap2 += 1;
					goto IL_0271;
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<StackProperty> IEnumerable<StackProperty>.GetEnumerator()
			{
				if (<>1__state == -2 && <>l__initialThreadId == Environment.CurrentManagedThreadId)
				{
					<>1__state = 0;
					return this;
				}
				return new <CollectProperties>d__1<T>(0);
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<StackProperty>)this).GetEnumerator();
			}
		}

		[CompilerGenerated]
		private sealed class <CollectValueParsers>d__2<T> : IEnumerable<(ValueParser, System.Type, string)>, IEnumerable, IEnumerator<(ValueParser, System.Type, string)>, IEnumerator, IDisposable where T : CommandValueParserAttribute
		{
			private int <>1__state;

			private (ValueParser, System.Type, string) <>2__current;

			private int <>l__initialThreadId;

			private System.Type[] <>7__wrap1;

			private int <>7__wrap2;

			private MethodInfo[] <>7__wrap3;

			private int <>7__wrap4;

			(ValueParser, System.Type, string) IEnumerator<(ValueParser, System.Type, string)>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <CollectValueParsers>d__2(int <>1__state)
			{
				this.<>1__state = <>1__state;
				<>l__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private unsafe bool MoveNext()
			{
				int num = <>1__state;
				if (num != 0)
				{
					if (num != (1))
					{
						return (byte)(0) != 0;
					}
					<>1__state = -1;
					goto IL_0112;
				}
				<>1__state = -1;
				<>7__wrap1 = Assembly.GetExecutingAssembly().GetTypes();
				<>7__wrap2 = 0;
				goto IL_015c;
				IL_012a:
				if (<>7__wrap4 < <>7__wrap3.Length)
				{
					MethodInfo methodInfo = <>7__wrap3[<>7__wrap4];
					T customAttribute = methodInfo.GetCustomAttribute<T>();
					ValueParser item = default;
					if (customAttribute != null && CommandCreator.TryConvertDelegate<ValueParser>((MethodInfo)(methodInfo), out *(ValueParser*)((UIntPtr)(&item))))
					{
						<>2__current = (item, customAttribute.type, ((CommandValueParserAttribute)(customAttribute)).Alias);
						<>1__state = 1;
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					goto IL_0112;
				}
				<>7__wrap3 = null;
				<>7__wrap2 += 1;
				goto IL_015c;
				IL_0112:
				<>7__wrap4 += 1;
				goto IL_012a;
				IL_015c:
				if (<>7__wrap2 < <>7__wrap1.Length)
				{
					System.Type type2 = <>7__wrap1[<>7__wrap2];
					<>7__wrap3 = type2.GetMethods((BindingFlags)56);
					<>7__wrap4 = 0;
					goto IL_012a;
				}
				<>7__wrap1 = null;
				return (byte)(0) != 0;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<(ValueParser, System.Type, string)> IEnumerable<(ValueParser, System.Type, string)>.GetEnumerator()
			{
				if (<>1__state == -2 && <>l__initialThreadId == Environment.CurrentManagedThreadId)
				{
					<>1__state = 0;
					return this;
				}
				return new <CollectValueParsers>d__2<T>(0);
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<(ValueParser, System.Type, string)>)this).GetEnumerator();
			}
		}

		[IteratorStateMachine(typeof(<CollectCommands>d__0<>))]
		public static IEnumerable<Command> CollectCommands<T>(System.Type[] types) where T : CommandAttribute
		{
			return new <CollectCommands>d__0<T>(-2)
			{
				<>3__types = types
			};
		}

		[IteratorStateMachine(typeof(<CollectProperties>d__1<>))]
		public static IEnumerable<StackProperty> CollectProperties<T>() where T : CommandPropertyAttribute
		{
			return new <CollectProperties>d__1<T>(-2);
		}

		[IteratorStateMachine(typeof(<CollectValueParsers>d__2<>))]
		public static IEnumerable<(ValueParser, System.Type, string)> CollectValueParsers<T>() where T : CommandValueParserAttribute
		{
			return new <CollectValueParsers>d__2<T>(ExprUtility.Multiply((-996003215), (1729716958)));
		}

		private static bool TryConvertDelegate<T>(MethodInfo methodInfo, out T result) where T : Delegate
		{
			result = null;
			MethodInfo method = typeof(T).GetMethod("Invoke");
			if (methodInfo.ReturnType != method.ReturnType)
			{
				return (byte)(0) != 0;
			}
			ParameterInfo[] parameters = methodInfo.GetParameters();
			ParameterInfo[] parameters2 = method.GetParameters();
			if (parameters.Length != parameters2.Length)
			{
				return (byte)(0) != 0;
			}
			for (int i = 0; i < parameters.Length; i += ExprUtility.Xor((-2097817526), (-2097817525)))
			{
				if (parameters[i].ParameterType != parameters2[i].ParameterType)
				{
					return (byte)(0) != 0;
				}
			}
			result = Delegate.CreateDelegate(typeof(T), null, methodInfo) as T;
			return (byte)(1) != 0;
		}
	}
}
