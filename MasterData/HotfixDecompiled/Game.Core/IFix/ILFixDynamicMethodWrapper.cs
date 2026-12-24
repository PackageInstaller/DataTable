namespace IFix
{
	public class ILFixDynamicMethodWrapper
	{
		private VirtualMachine virtualMachine;

		private int methodId;

		private object anonObj;

		public static ILFixDynamicMethodWrapper[] wrapperArray;

		public ILFixDynamicMethodWrapper(VirtualMachine virtualMachine, int methodId, object anonObj)
		{
			this.virtualMachine = virtualMachine;
			this.methodId = methodId;
			this.anonObj = anonObj;
		}

		public ZLoggerExceptionlessLoggerProvider __Gen_Wrap_0(IServiceProvider P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<ZLoggerExceptionlessLoggerProvider>();
		}

		public ILoggingBuilder __Gen_Wrap_1(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<ILoggingBuilder>();
		}

		public ILoggingBuilder __Gen_Wrap_2(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<ILoggingBuilder>();
		}

		public Microsoft.Extensions.Logging.ILogger __Gen_Wrap_3(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<Microsoft.Extensions.Logging.ILogger>();
		}

		public void __Gen_Wrap_4(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
		}

		public string __Gen_Wrap_5(MessageLogState<object> P0, Exception P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<string>();
		}

		public void __Gen_Wrap_6(LogLevel P0, EventId P1, object P2, object P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32((int)P0);
			call.PushValueType(P1);
			call.PushObject(P2);
			call.PushObject(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public string __Gen_Wrap_7(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<string>();
		}

		public byte[] __Gen_Wrap_8(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<byte[]>();
		}

		public string __Gen_Wrap_9()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<string>();
		}

		public void __Gen_Wrap_10(object P0, ref int P1, byte P2)
		{
			Call call = Call.Begin();
			call.PushInt32(P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			call.PushByte(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P1 = call.GetInt32();
		}

		public int __Gen_Wrap_11(object P0, ref int P1)
		{
			Call call = Call.Begin();
			call.PushInt32(P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P1 = call.GetInt32();
			return call.GetInt32(1);
		}

		public byte[] __Gen_Wrap_12(object P0, ref int P1)
		{
			Call call = Call.Begin();
			call.PushInt32(P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P1 = call.GetInt32();
			return call.GetAsType<byte[]>(1);
		}

		public RSAParameters __Gen_Wrap_13(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<RSAParameters>();
		}

		public bool __Gen_Wrap_14(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetBoolean();
		}

		public long __Gen_Wrap_15(object P0, object P1, long P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushInt64(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetInt64();
		}

		public string __Gen_Wrap_16(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<string>();
		}

		public bool __Gen_Wrap_17(object P0, object P1, int P2, long P3, out Dictionary<string, object> P4, out string P5)
		{
			Call call = Call.Begin();
			call.PushObject(null);
			call.PushObject(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushInt32(P2);
			call.PushInt64(P3);
			call.PushRef(0);
			call.PushRef(1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6, 2);
			P4 = call.GetAsType<Dictionary<string, object>>();
			P5 = call.GetAsType<string>(1);
			return call.GetBoolean(2);
		}

		public bool __Gen_Wrap_18(object P0, long P1, out string P2, out string P3)
		{
			Call call = Call.Begin();
			call.PushObject(null);
			call.PushObject(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt64(P1);
			call.PushRef(0);
			call.PushRef(1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 2);
			P2 = call.GetAsType<string>();
			P3 = call.GetAsType<string>(1);
			return call.GetBoolean(2);
		}

		public void __Gen_Wrap_19(object P0, object P1, object P2, bool P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			call.PushBoolean(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public LaunchToken.Result __Gen_Wrap_20(object P0, object P1, long P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushInt64(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<LaunchToken.Result>();
		}

		public void __Gen_Wrap_21(BattleLogTag P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32((int)P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
		}

		public bool __Gen_Wrap_22(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetBoolean();
		}

		public void __Gen_Wrap_23(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
		}

		public bool __Gen_Wrap_24(object P0, out string P1)
		{
			Call call = Call.Begin();
			call.PushObject(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P1 = call.GetAsType<string>();
			return call.GetBoolean(1);
		}

		public bool __Gen_Wrap_25(object P0, out LogLevel P1)
		{
			Call call = Call.Begin();
			call.PushInt32(0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P1 = (LogLevel)call.GetInt32();
			return call.GetBoolean(1);
		}

		public FieldInfo __Gen_Wrap_26(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<FieldInfo>();
		}

		public void __Gen_Wrap_27(LogLevel P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32((int)P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
		}

		public void __Gen_Wrap_28()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
		}

		public bool __Gen_Wrap_29(object P0, out bool P1)
		{
			Call call = Call.Begin();
			call.PushInt32(0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P1 = call.GetBoolean();
			return call.GetBoolean(1);
		}

		public bool __Gen_Wrap_30(object P0, out uint P1)
		{
			Call call = Call.Begin();
			call.PushInt32(0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P1 = call.GetUInt32();
			return call.GetBoolean(1);
		}

		public Dictionary<string, string> __Gen_Wrap_31()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<Dictionary<string, string>>();
		}

		public bool __Gen_Wrap_32()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetBoolean();
		}

		public void __Gen_Wrap_33(object P0, object P1, object P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
		}

		public string __Gen_Wrap_34(SystemLanguage P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32((int)P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<string>();
		}

		public void __Gen_Wrap_35(bool P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushBoolean(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
		}

		public FP __Gen_Wrap_36()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<FP>();
		}

		public DateTime __Gen_Wrap_37()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<DateTime>();
		}

		public TimeSpan __Gen_Wrap_38()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<TimeSpan>();
		}

		public bool __Gen_Wrap_39(object P0, out TimeSpan P1)
		{
			Call call = Call.Begin();
			call.PushValueType(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P1 = call.GetAsType<TimeSpan>();
			return call.GetBoolean(1);
		}

		public bool __Gen_Wrap_40(TimeSpan P0, object P1, object P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetBoolean();
		}

		public IObjectPool __Gen_Wrap_41(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<IObjectPool>();
		}

		public object __Gen_Wrap_42(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<object>();
		}

		public void __Gen_Wrap_43(int P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
		}

		public Type[] __Gen_Wrap_44(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Type[]>();
		}

		public List<Type> __Gen_Wrap_45()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<List<Type>>();
		}

		public Type __Gen_Wrap_46(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Type>();
		}

		public bool __Gen_Wrap_47(object P0, object P1, out FieldInfo P2, out PropertyInfo P3)
		{
			Call call = Call.Begin();
			call.PushObject(null);
			call.PushObject(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushRef(0);
			call.PushRef(1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 2);
			P2 = call.GetAsType<FieldInfo>();
			P3 = call.GetAsType<PropertyInfo>(1);
			return call.GetBoolean(2);
		}

		public object __Gen_Wrap_48(object P0, object P1, object P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<object>();
		}

		public void __Gen_Wrap_49(object P0, object P1, object P2, object P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			call.PushObject(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public bool __Gen_Wrap_50(object P0, object P1, out MethodInfo P2)
		{
			Call call = Call.Begin();
			call.PushObject(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P2 = call.GetAsType<MethodInfo>();
			return call.GetBoolean(1);
		}

		public object __Gen_Wrap_51(object P0, object P1, object P2, object P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			call.PushObject(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetAsType<object>();
		}

		public bool __Gen_Wrap_52(object P0, object P1, object P2, out MethodInfo P3)
		{
			Call call = Call.Begin();
			call.PushObject(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 1);
			P3 = call.GetAsType<MethodInfo>();
			return call.GetBoolean(1);
		}

		public object __Gen_Wrap_53(object P0, object P1, object P2, object P3, object P4)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			call.PushObject(P3);
			call.PushObject(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
			return call.GetAsType<object>();
		}

		public FieldInfo __Gen_Wrap_54(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<FieldInfo>();
		}

		public PropertyInfo __Gen_Wrap_55(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<PropertyInfo>();
		}

		public Array __Gen_Wrap_56(object P0, int P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<Array>();
		}

		public object __Gen_Wrap_57(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<object>();
		}

		public void __Gen_Wrap_58(IBufferWriter<byte> P0, LogInfo P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
		}

		public string __Gen_Wrap_59(DateTimeOffset P0, int P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<string>();
		}

		public DateTimeOffset __Gen_Wrap_60(DateTimeOffset P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<DateTimeOffset>();
		}

		public void __Gen_Wrap_61(ZLoggerOptions P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
		}

		public void __Gen_Wrap_62(ILoggingBuilder P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
		}

		public Microsoft.Extensions.Logging.ILogger __Gen_Wrap_63()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<Microsoft.Extensions.Logging.ILogger>();
		}

		public void __Gen_Wrap_64(IntPtr P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushIntPtr(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
		}

		public void __Gen_Wrap_65(ref BitHelper P0, int P1)
		{
			Call call = Call.Begin();
			call.PushValueType((object)P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P0 = call.GetAsType<BitHelper>(0);
		}

		public bool __Gen_Wrap_66(ref BitHelper P0, int P1)
		{
			Call call = Call.Begin();
			call.PushValueType((object)P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P0 = call.GetAsType<BitHelper>(0);
			return call.GetBoolean(1);
		}

		public int __Gen_Wrap_67(int P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetInt32();
		}

		public CoroutineLock __Gen_Wrap_68(int P0, long P1, int P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			call.PushInt64(P1);
			call.PushInt32(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<CoroutineLock>();
		}

		public void __Gen_Wrap_69(object P0, int P1, long P2, int P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushInt64(P2);
			call.PushInt32(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public CoroutineLockQueue __Gen_Wrap_70(object P0, long P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt64(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<CoroutineLockQueue>();
		}

		public int __Gen_Wrap_71(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetInt32();
		}

		public long __Gen_Wrap_72(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetInt64();
		}

		public long __Gen_Wrap_73()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetInt64();
		}

		public void __Gen_Wrap_74(object P0, object P1, int P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushInt32(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
		}

		public bool __Gen_Wrap_75(object P0, int P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetBoolean();
		}

		public void __Gen_Wrap_76(object P0, long P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt64(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
		}

		public void __Gen_Wrap_77(object P0, long P1, int P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt64(P1);
			call.PushInt32(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
		}

		public CoroutineLockQueue __Gen_Wrap_78(int P0, long P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			call.PushInt64(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<CoroutineLockQueue>();
		}

		public WaitCoroutineLock __Gen_Wrap_79(int P0, long P1, object P2, int P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			call.PushInt64(P1);
			call.PushObject(P2);
			call.PushInt32(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetAsType<WaitCoroutineLock>();
		}

		public TimerAction __Gen_Wrap_80()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<TimerAction>();
		}

		public TimerAction __Gen_Wrap_81(long P0, TimerClass P1, long P2, long P3, int P4, object P5)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt64(P0);
			call.PushInt32((int)P1);
			call.PushInt64(P2);
			call.PushInt64(P3);
			call.PushInt32(P4);
			call.PushObject(P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6);
			return call.GetAsType<TimerAction>();
		}

		public long __Gen_Wrap_82(object P0, long P1, int P2, object P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt64(P1);
			call.PushInt32(P2);
			call.PushObject(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetInt64();
		}

		public bool __Gen_Wrap_83(object P0, long P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt64(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetBoolean();
		}

		public bool __Gen_Wrap_84(object P0, ref long P1)
		{
			Call call = Call.Begin();
			call.PushInt64(P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P1 = call.GetInt64();
			return call.GetBoolean(1);
		}

		public ETTask<CoroutineLock> __Gen_Wrap_85(object P0, int P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<ETTask<CoroutineLock>>();
		}

		public ETTask<CoroutineLock> __Gen_Wrap_86(object P0, int P1, object P2, int P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushObject(P2);
			call.PushInt32(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetAsType<ETTask<CoroutineLock>>();
		}

		public ETTask<CoroutineLock> __Gen_Wrap_87(object P0, long P1, int P2, object P3, int P4)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt64(P1);
			call.PushInt32(P2);
			call.PushObject(P3);
			call.PushInt32(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
			return call.GetAsType<ETTask<CoroutineLock>>();
		}

		public ETTask<CoroutineLock> __Gen_Wrap_88(object P0, int P1, long P2, int P3, object P4, int P5)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushInt64(P2);
			call.PushInt32(P3);
			call.PushObject(P4);
			call.PushInt32(P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6);
			return call.GetAsType<ETTask<CoroutineLock>>();
		}

		public string __Gen_Wrap_89(object P0, long P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt64(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<string>();
		}

		public string __Gen_Wrap_90(object P0, int P1, long P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushInt64(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<string>();
		}

		public void __Gen_Wrap_91(object P0, bool P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushBoolean(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
		}

		public EventSystem.OneTypeSystems __Gen_Wrap_92(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<EventSystem.OneTypeSystems>();
		}

		public void __Gen_Wrap_93(object P0, object P1, bool P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushBoolean(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
		}

		public Entity __Gen_Wrap_94(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Entity>();
		}

		public Dictionary<long, Entity> __Gen_Wrap_95(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Dictionary<long, Entity>>();
		}

		public uint __Gen_Wrap_96(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetUInt32();
		}

		public long __Gen_Wrap_97(ref InstanceIdStruct P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<InstanceIdStruct>();
			return call.GetInt64(1);
		}

		public List<object> __Gen_Wrap_98(object P0, object P1, object P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<List<object>>();
		}

		public Dictionary<Type, Entity> __Gen_Wrap_99(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Dictionary<Type, Entity>>();
		}

		public Scene __Gen_Wrap_100(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Scene>();
		}

		public Entity __Gen_Wrap_101(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<Entity>();
		}

		public Entity __Gen_Wrap_102(object P0, bool P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushBoolean(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<Entity>();
		}

		public Entity __Gen_Wrap_103(object P0, object P1, bool P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushBoolean(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<Entity>();
		}

		public Entity __Gen_Wrap_104(object P0, object P1, long P2, bool P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushInt64(P2);
			call.PushBoolean(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetAsType<Entity>();
		}

		public Scene __Gen_Wrap_105(long P0, long P1, int P2, SceneType P3, object P4, object P5)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt64(P0);
			call.PushInt64(P1);
			call.PushInt32(P2);
			call.PushInt32((int)P3);
			call.PushObject(P4);
			call.PushObject(P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6);
			return call.GetAsType<Scene>();
		}

		public Scene __Gen_Wrap_106(int P0, SceneType P1, object P2, object P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			call.PushInt32((int)P1);
			call.PushObject(P2);
			call.PushObject(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetAsType<Scene>();
		}

		public Scene __Gen_Wrap_107(object P0, long P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt64(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<Scene>();
		}

		public bool __Gen_Wrap_108(SceneType P0, SceneType P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32((int)P0);
			call.PushInt32((int)P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetBoolean();
		}

		public void __Gen_Wrap_109(object P0, int P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
		}

		public int? __Gen_Wrap_110(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<int?>();
		}

		public DateTime __Gen_Wrap_111(object P0, long P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt64(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<DateTime>();
		}

		public long __Gen_Wrap_112(object P0, DateTime P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetInt64();
		}

		public float __Gen_Wrap_113(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetSingle();
		}

		public ETTask __Gen_Wrap_114()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<ETTask>();
		}

		public ETTask __Gen_Wrap_115(bool P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushBoolean(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<ETTask>();
		}

		public ETTask __Gen_Wrap_116(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<ETTask>();
		}

		public void __Gen_Wrap_117(ref ETAsyncTaskMethodBuilder P0, object P1)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P0 = call.GetAsType<ETAsyncTaskMethodBuilder>();
		}

		public void __Gen_Wrap_118(ref ETAsyncTaskMethodBuilder P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<ETAsyncTaskMethodBuilder>();
		}

		public ETAsyncTaskMethodBuilder __Gen_Wrap_119()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<ETAsyncTaskMethodBuilder>();
		}

		public ETTask __Gen_Wrap_120(ref ETAsyncTaskMethodBuilder P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<ETAsyncTaskMethodBuilder>();
			return call.GetAsType<ETTask>(1);
		}

		public ETTask __Gen_Wrap_121(object P0, long P1, long P2, object P3, int? P4)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt64(P1);
			call.PushInt64(P2);
			call.PushObject(P3);
			call.PushValueType(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
			return call.GetAsType<ETTask>();
		}

		public ETTask __Gen_Wrap_122(object P0, long P1, object P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt64(P1);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<ETTask>();
		}

		public ETTask __Gen_Wrap_123(object P0, long P1, object P2, bool P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt64(P1);
			call.PushObject(P2);
			call.PushBoolean(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetAsType<ETTask>();
		}

		public ETTask __Gen_Wrap_124(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<ETTask>();
		}

		public ETTask __Gen_Wrap_125(object P0, int P1, object P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<ETTask>();
		}

		public long __Gen_Wrap_126(object P0, int P1, object P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetInt64();
		}

		public AsyncETTaskCompletedMethodBuilder __Gen_Wrap_127()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<AsyncETTaskCompletedMethodBuilder>();
		}

		public ETTaskCompleted __Gen_Wrap_128(ref AsyncETTaskCompletedMethodBuilder P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<AsyncETTaskCompletedMethodBuilder>();
			return call.GetAsType<ETTaskCompleted>(1);
		}

		public void __Gen_Wrap_129(ref AsyncETTaskCompletedMethodBuilder P0, object P1)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P0 = call.GetAsType<AsyncETTaskCompletedMethodBuilder>();
		}

		public void __Gen_Wrap_130(ref AsyncETTaskCompletedMethodBuilder P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<AsyncETTaskCompletedMethodBuilder>();
		}

		public AsyncETVoidMethodBuilder __Gen_Wrap_131()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<AsyncETVoidMethodBuilder>();
		}

		public ETVoid __Gen_Wrap_132(ref AsyncETVoidMethodBuilder P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<AsyncETVoidMethodBuilder>();
			return call.GetAsType<ETVoid>(1);
		}

		public void __Gen_Wrap_133(ref AsyncETVoidMethodBuilder P0, object P1)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P0 = call.GetAsType<AsyncETVoidMethodBuilder>();
		}

		public void __Gen_Wrap_134(ref AsyncETVoidMethodBuilder P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<AsyncETVoidMethodBuilder>();
		}

		public ETVoid __Gen_Wrap_135(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<ETVoid>();
		}

		public void __Gen_Wrap_136(ref ETVoid P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<ETVoid>();
		}

		public ETTaskCompleted __Gen_Wrap_137(ref ETTaskCompleted P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<ETTaskCompleted>();
			return call.GetAsType<ETTaskCompleted>(1);
		}

		public bool __Gen_Wrap_138(ref ETTaskCompleted P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<ETTaskCompleted>();
			return call.GetBoolean(1);
		}

		public void __Gen_Wrap_139(ref ETTaskCompleted P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<ETTaskCompleted>();
		}

		public void __Gen_Wrap_140(ref ETTaskCompleted P0, object P1)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P0 = call.GetAsType<ETTaskCompleted>();
		}

		public bool __Gen_Wrap_141(ref ETVoid P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<ETVoid>();
			return call.GetBoolean(1);
		}

		public void __Gen_Wrap_142(ref ETVoid P0, object P1)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P0 = call.GetAsType<ETVoid>();
		}

		public int __Gen_Wrap_143()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetInt32();
		}

		public List<Type> __Gen_Wrap_144(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<List<Type>>();
		}

		public HashSet<Type> __Gen_Wrap_145(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<HashSet<Type>>();
		}

		public void __Gen_Wrap_146(object P0, object P1, SceneType P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushInt32((int)P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
		}

		public Dictionary<string, Type> __Gen_Wrap_147(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Dictionary<string, Type>>();
		}

		public Type __Gen_Wrap_148(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<Type>();
		}

		public Entity __Gen_Wrap_149(object P0, long P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt64(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<Entity>();
		}

		public int __Gen_Wrap_150(KeyValuePair<Type, int> P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetInt32();
		}

		public string __Gen_Wrap_151(byte P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushByte(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<string>();
		}

		public string __Gen_Wrap_152(object P0, int P1, int P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushInt32(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<string>();
		}

		public void __Gen_Wrap_153(object P0, int P1, uint P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushUInt32(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
		}

		public void __Gen_Wrap_154(object P0, int P1, int P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushInt32(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
		}

		public void __Gen_Wrap_155(object P0, int P1, byte P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushByte(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
		}

		public void __Gen_Wrap_156(object P0, int P1, short P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushInt16(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
		}

		public void __Gen_Wrap_157(object P0, int P1, ushort P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushUInt16(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
		}

		public void __Gen_Wrap_158(object P0, int P1, long P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushInt64(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
		}

		public string __Gen_Wrap_159(object P0, int P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<string>();
		}

		public byte __Gen_Wrap_160(char P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushChar(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetByte();
		}

		public int __Gen_Wrap_161(object P0, int P1, int P2, object P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushInt32(P2);
			call.PushObject(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetInt32();
		}

		public int __Gen_Wrap_162(object P0, object P1, object P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetInt32();
		}

		public ushort __Gen_Wrap_163(object P0, int P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetUInt16();
		}

		public IEnumerable<byte> __Gen_Wrap_164(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<IEnumerable<byte>>();
		}

		public long __Gen_Wrap_165(ref IdStruct P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<IdStruct>();
			return call.GetInt64(1);
		}

		public string __Gen_Wrap_166(ref IdStruct P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<IdStruct>();
			return call.GetAsType<string>(1);
		}

		public string __Gen_Wrap_167(ref InstanceIdStruct P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<InstanceIdStruct>();
			return call.GetAsType<string>(1);
		}

		public long __Gen_Wrap_168(ref UnitIdStruct P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<UnitIdStruct>();
			return call.GetInt64(1);
		}

		public string __Gen_Wrap_169(ref UnitIdStruct P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<UnitIdStruct>();
			return call.GetAsType<string>(1);
		}

		public int __Gen_Wrap_170(long P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt64(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetInt32();
		}

		public long __Gen_Wrap_171(object P0, int P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetInt64();
		}

		public void __Gen_Wrap_172(bool P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushBoolean(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
		}

		public void __Gen_Wrap_173(EventId P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
		}

		public void __Gen_Wrap_174(EventId P0, object P1, object P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
		}

		public string __Gen_Wrap_175(ref LogKey P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<LogKey>();
			return call.GetAsType<string>(1);
		}

		public void __Gen_Wrap_176(LogKey P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
		}

		public string __Gen_Wrap_177(LogKey P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<string>();
		}

		public string __Gen_Wrap_178(string P0, string P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<string>();
		}

		public void __Gen_Wrap_179(LogKey P0, object P1, bool P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushObject(P1);
			call.PushBoolean(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
		}

		public bool __Gen_Wrap_180(KeyValuePair<LogFilterType, List<string>> P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetBoolean();
		}

		public bool __Gen_Wrap_181(LogFilterType P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32((int)P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetBoolean();
		}

		public LogKey __Gen_Wrap_182(long P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt64(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<LogKey>();
		}

		public LogKey __Gen_Wrap_183(long P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt64(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<LogKey>();
		}

		public int __Gen_Wrap_184(ref LogKey P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<LogKey>();
			return call.GetInt32(1);
		}

		public bool __Gen_Wrap_185(ref LogKey P0, object P1)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P0 = call.GetAsType<LogKey>();
			return call.GetBoolean(1);
		}

		public LogKey __Gen_Wrap_186(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<LogKey>();
		}

		public VProfiler.DeepSampleScope __Gen_Wrap_187(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<VProfiler.DeepSampleScope>();
		}

		public void __Gen_Wrap_188(ref VProfiler.DeepSampleScope P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<VProfiler.DeepSampleScope>();
		}

		public void __Gen_Wrap_189(float P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushSingle(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
		}

		public void __Gen_Wrap_190(float P0, float P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushSingle(P0);
			call.PushSingle(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
		}

		public void __Gen_Wrap_191(FP P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
		}

		public bool __Gen_Wrap_192(ref PresentationCommand P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<PresentationCommand>();
			return call.GetBoolean(1);
		}

		public PresentationCommand __Gen_Wrap_193(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<PresentationCommand>();
		}

		public PresentationCommand __Gen_Wrap_194(object P0, object P1, object P2, long P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			call.PushInt64(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetAsType<PresentationCommand>();
		}

		public void __Gen_Wrap_195(ref PresentationCommand P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<PresentationCommand>();
		}

		public IThreadBoundary __Gen_Wrap_196()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<IThreadBoundary>();
		}

		public bool __Gen_Wrap_197(object P0, bool P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushBoolean(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetBoolean();
		}

		public bool __Gen_Wrap_198([In] ref PresentationCommand P0, bool P1)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushBoolean(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			return call.GetBoolean(1);
		}

		public System.Random __Gen_Wrap_199()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<System.Random>();
		}

		public ulong __Gen_Wrap_200()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetUInt64();
		}

		public uint __Gen_Wrap_201()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetUInt32();
		}

		public int __Gen_Wrap_202(int P0, int P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			call.PushInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetInt32();
		}

		public float __Gen_Wrap_203()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetSingle();
		}

		static ILFixDynamicMethodWrapper()
		{
			wrapperArray = new ILFixDynamicMethodWrapper[0];
		}
	}
}
