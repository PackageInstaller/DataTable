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

		public List<string> __Gen_Wrap_0(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<List<string>>();
		}

		public int __Gen_Wrap_1(object P0)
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

		public string __Gen_Wrap_2(object P0, object P1)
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

		public void __Gen_Wrap_3(object P0, object P1)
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

		public bool __Gen_Wrap_5(object P0, object P1)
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

		public string __Gen_Wrap_6(object P0, object P1, bool P2)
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
			return call.GetAsType<string>();
		}

		public bool __Gen_Wrap_7(object P0, object P1, object P2, int P3, int P4)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			call.PushInt32(P3);
			call.PushInt32(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
			return call.GetBoolean();
		}

		public string __Gen_Wrap_8(object P0)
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

		public bool __Gen_Wrap_9(object P0, object P1, long P2)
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
			return call.GetBoolean();
		}

		public bool __Gen_Wrap_10(object P0, object P1, out string P2)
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
			P2 = call.GetAsType<string>();
			return call.GetBoolean(1);
		}

		public bool __Gen_Wrap_11(object P0, object P1, object P2, long P3)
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
			return call.GetBoolean();
		}

		public IEnumerator __Gen_Wrap_12(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<IEnumerator>();
		}

		public PufferDownloadManager __Gen_Wrap_13()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<PufferDownloadManager>();
		}

		public bool __Gen_Wrap_14(object P0)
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

		public PufferDownloadItem __Gen_Wrap_15(object P0, object P1, object P2, int P3, object P4)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			call.PushInt32(P3);
			call.PushObject(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
			return call.GetAsType<PufferDownloadItem>();
		}

		public List<PufferDownloadItem> __Gen_Wrap_16(object P0, object P1, object P2, int P3, object P4)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			call.PushInt32(P3);
			call.PushObject(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
			return call.GetAsType<List<PufferDownloadItem>>();
		}

		public void __Gen_Wrap_17()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
		}

		public DownloadStatistics __Gen_Wrap_18(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<DownloadStatistics>();
		}

		public string __Gen_Wrap_19()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<string>();
		}

		public IList<IResourceLocation> __Gen_Wrap_20(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<IList<IResourceLocation>>();
		}

		public void __Gen_Wrap_21(object P0, object P1, object P2, object P3)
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

		public IEnumerator __Gen_Wrap_22(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<IEnumerator>();
		}

		public void __Gen_Wrap_23(object P0, float P1, float P2, object P3, bool P4, bool P5)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushSingle(P1);
			call.PushSingle(P2);
			call.PushObject(P3);
			call.PushBoolean(P4);
			call.PushBoolean(P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6);
		}

		public void __Gen_Wrap_24(object P0, object P1, bool P2)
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

		public Transform __Gen_Wrap_25(object P0, object P1, object P2)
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
			return call.GetAsType<Transform>();
		}

		public long __Gen_Wrap_26(object P0)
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

		public long __Gen_Wrap_27()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetInt64();
		}

		public uint __Gen_Wrap_28(object P0, ref int P1)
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
			return call.GetUInt32(1);
		}

		public ushort __Gen_Wrap_29(object P0, ref int P1)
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
			return call.GetUInt16(1);
		}

		public byte[] __Gen_Wrap_30(object P0)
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

		public byte[] __Gen_Wrap_31()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<byte[]>();
		}

		public void __Gen_Wrap_32(object P0, int P1, int P2)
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

		public uint __Gen_Wrap_33(object P0, int P1, int P2)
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
			return call.GetUInt32();
		}

		public bool __Gen_Wrap_34()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetBoolean();
		}

		public DllPack.Archive __Gen_Wrap_35(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<DllPack.Archive>();
		}

		public int __Gen_Wrap_36(KeyValuePair<string, byte[]> P0, KeyValuePair<string, byte[]> P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetInt32();
		}

		public void __Gen_Wrap_37(object P0, ref int P1, ushort P2)
		{
			Call call = Call.Begin();
			call.PushInt32(P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			call.PushUInt16(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P1 = call.GetInt32();
		}

		public void __Gen_Wrap_38(object P0, ref int P1, uint P2)
		{
			Call call = Call.Begin();
			call.PushInt32(P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			call.PushUInt32(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P1 = call.GetInt32();
		}

		public void __Gen_Wrap_39(object P0, object P1, int P2, int P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushInt32(P2);
			call.PushInt32(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public byte[] __Gen_Wrap_40(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<byte[]>();
		}

		public IEnumerable<string> __Gen_Wrap_41(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<IEnumerable<string>>();
		}

		public byte[] __Gen_Wrap_42(object P0, object P1, bool P2)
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
			return call.GetAsType<byte[]>();
		}

		public uint[] __Gen_Wrap_43()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<uint[]>();
		}

		public int __Gen_Wrap_44(char P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushChar(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetInt32();
		}

		public AndroidJavaObject __Gen_Wrap_45()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<AndroidJavaObject>();
		}

		public List<byte[]> __Gen_Wrap_46(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<List<byte[]>>();
		}

		public int __Gen_Wrap_47()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetInt32();
		}

		public byte[] __Gen_Wrap_48(ulong P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushUInt64(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<byte[]>();
		}

		public ulong __Gen_Wrap_49(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetUInt64();
		}

		public GameCfgCrypto.VerifyResult __Gen_Wrap_50(object P0, object P1, out byte[] P2)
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
			P2 = call.GetAsType<byte[]>();
			return (GameCfgCrypto.VerifyResult)call.GetInt32(1);
		}

		public bool __Gen_Wrap_51(object P0, object P1, object P2)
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
			return call.GetBoolean();
		}

		public HDiffPatchNative.PatchResult __Gen_Wrap_52(object P0, object P1, object P2, long P3, int P4, int P5)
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
			call.PushInt32(P4);
			call.PushInt32(P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6);
			return call.GetAsType<HDiffPatchNative.PatchResult>();
		}

		public byte[] __Gen_Wrap_53(object P0, object P1, object P2)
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
			return call.GetAsType<byte[]>();
		}

		public bool __Gen_Wrap_54(object P0, out string P1)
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

		public string[] __Gen_Wrap_55()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<string[]>();
		}

		public bool __Gen_Wrap_56(object P0, out byte[] P1)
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
			P1 = call.GetAsType<byte[]>();
			return call.GetBoolean(1);
		}

		public Assembly __Gen_Wrap_57(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Assembly>();
		}

		public string __Gen_Wrap_58(ref IFixCdnPatch P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<IFixCdnPatch>();
			return call.GetAsType<string>(1);
		}

		public IFixManager __Gen_Wrap_59()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<IFixManager>();
		}

		public List<IFixCdnPatch> __Gen_Wrap_60(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<List<IFixCdnPatch>>();
		}

		public void __Gen_Wrap_61(int P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
		}

		public IEnumerator __Gen_Wrap_62(object P0, IFixCdnPatch P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<IEnumerator>();
		}

		public void __Gen_Wrap_63(object P0, object P1, object P2)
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

		public int __Gen_Wrap_64(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetInt32();
		}

		public void __Gen_Wrap_65(object P0, object P1, object P2, object P3, object P4)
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
		}

		public void __Gen_Wrap_66(PatchDeviceIntercept.Kind P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32((int)P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
		}

		public PatchDeviceIntercept.PrePatchGradeReader.LubanReader __Gen_Wrap_67(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<PatchDeviceIntercept.PrePatchGradeReader.LubanReader>();
		}

		public uint __Gen_Wrap_68(object P0)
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

		public float __Gen_Wrap_69(object P0)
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

		public List<PatchDeviceIntercept.PrePatchGradeReader.CpuAlias> __Gen_Wrap_70()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<List<PatchDeviceIntercept.PrePatchGradeReader.CpuAlias>>();
		}

		public int __Gen_Wrap_71(int P0)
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

		public string __Gen_Wrap_72(object P0, object P1, int P2)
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
			return call.GetAsType<string>();
		}

		public string __Gen_Wrap_73(object P0, int P1)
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

		public int __Gen_Wrap_74(PatchDeviceIntercept.PrePatchGradeReader.CpuGrade P0)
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

		public List<PatchDeviceIntercept.PrePatchGradeReader.CpuGrade> __Gen_Wrap_75()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<List<PatchDeviceIntercept.PrePatchGradeReader.CpuGrade>>();
		}

		public List<PatchDeviceIntercept.PrePatchGradeReader.SpecialRule> __Gen_Wrap_76()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<List<PatchDeviceIntercept.PrePatchGradeReader.SpecialRule>>();
		}

		public string[] __Gen_Wrap_77(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<string[]>();
		}

		public int __Gen_Wrap_78(PatchDeviceIntercept.PrePatchGradeReader.ProfileRule P0)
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

		public List<PatchDeviceIntercept.PrePatchGradeReader.ProfileRule> __Gen_Wrap_79()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<List<PatchDeviceIntercept.PrePatchGradeReader.ProfileRule>>();
		}

		public string __Gen_Wrap_80(int P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<string>();
		}

		public string __Gen_Wrap_81(int P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<string>();
		}

		public PatchDeviceIntercept.Decision __Gen_Wrap_82()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<PatchDeviceIntercept.Decision>();
		}

		public bool __Gen_Wrap_83(bool P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushBoolean(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetBoolean();
		}

		public PatchDeviceIntercept.Decision __Gen_Wrap_84(bool P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushBoolean(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<PatchDeviceIntercept.Decision>();
		}

		public PatchUI __Gen_Wrap_85(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<PatchUI>();
		}

		public ButtonInfo[] __Gen_Wrap_86(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<ButtonInfo[]>();
		}

		public void __Gen_Wrap_87(object P0, HorizontalAlignmentOptions P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
		}

		public bool __Gen_Wrap_88(object P0, object P1, object P2, object P3, object P4, object P5, object P6, object P7)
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
			call.PushObject(P5);
			call.PushObject(P6);
			call.PushObject(P7);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 9 : 8);
			return call.GetBoolean();
		}

		public void __Gen_Wrap_89(object P0, bool P1, object P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushBoolean(P1);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
		}

		public Dictionary<string, object> __Gen_Wrap_90(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Dictionary<string, object>>();
		}

		public bool __Gen_Wrap_91(object P0, object P1, out bool P2)
		{
			Call call = Call.Begin();
			call.PushInt32(0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P2 = call.GetBoolean();
			return call.GetBoolean(1);
		}

		public bool __Gen_Wrap_92(object P0, GCloud.Dolphin.UpdateType P1, object P2, object P3, object P4)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			call.PushObject(P2);
			call.PushObject(P3);
			call.PushObject(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
			return call.GetBoolean();
		}

		public List<PatchDeviceIntercept.PrePatchGradeReader.IosDeviceRule> __Gen_Wrap_93()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<List<PatchDeviceIntercept.PrePatchGradeReader.IosDeviceRule>>();
		}

		public void __Gen_Wrap_94(LogLevel P0, bool P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32((int)P0);
			call.PushBoolean(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
		}

		public void __Gen_Wrap_95(object P0, NewVersionInfo P1)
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

		public void __Gen_Wrap_96(object P0, ref UpdateInitInfo P1)
		{
			Call call = Call.Begin();
			call.PushObject(P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P1 = call.GetAsType<UpdateInitInfo>();
		}

		public void __Gen_Wrap_97(object P0, object P1, object P2, object P3, object P4, object P5, object P6)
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
			call.PushObject(P5);
			call.PushObject(P6);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 8 : 7);
		}

		public void __Gen_Wrap_98(object P0, int P1, float P2, float P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushSingle(P2);
			call.PushSingle(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public string __Gen_Wrap_99(object P0, bool P1, bool P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushBoolean(P1);
			call.PushBoolean(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<string>();
		}

		public string __Gen_Wrap_100(object P0, bool P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushBoolean(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<string>();
		}

		public int __Gen_Wrap_101(string P0, string P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetInt32();
		}

		public void __Gen_Wrap_102(string P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
		}

		public void __Gen_Wrap_103(object P0, bool P1)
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

		public void __Gen_Wrap_104(bool P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushBoolean(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
		}

		public void __Gen_Wrap_105(object P0, float P1, bool P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushSingle(P1);
			call.PushBoolean(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
		}

		public void __Gen_Wrap_106(object P0, PatchProgressStage P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
		}

		public bool __Gen_Wrap_107(object P0, float P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushSingle(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetBoolean();
		}

		public void __Gen_Wrap_108(object P0, int P1)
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

		public void __Gen_Wrap_109(object P0, int P1, float P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushSingle(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
		}

		public void __Gen_Wrap_110(int P0, int P1, string P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			call.PushInt32(P1);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
		}

		public void __Gen_Wrap_111(string P0, bool P1, string P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushBoolean(P1);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
		}

		public IEnumerator __Gen_Wrap_112(object P0, bool P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushBoolean(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<IEnumerator>();
		}

		public void __Gen_Wrap_113(object P0, float P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushSingle(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
		}

		public PatchProgressStage __Gen_Wrap_114(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (PatchProgressStage)call.GetInt32();
		}

		public bool __Gen_Wrap_115(GCloud.Dolphin.UpdateType P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32((int)P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetBoolean();
		}

		public void __Gen_Wrap_116(object P0, PufferInitStage P1, ulong P2, ulong P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			call.PushUInt64(P2);
			call.PushUInt64(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public void __Gen_Wrap_117(object P0, PufferRestoreStage P1, ulong P2, ulong P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			call.PushUInt64(P2);
			call.PushUInt64(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public void __Gen_Wrap_118(object P0, object P1, PufferFileListStatus P2)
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

		public float __Gen_Wrap_119(ref DownloadStatistics P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<DownloadStatistics>();
			return call.GetSingle(1);
		}

		public double __Gen_Wrap_120(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetDouble();
		}

		public string __Gen_Wrap_121(double P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushDouble(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<string>();
		}

		public List<PufferDownloadItem> __Gen_Wrap_122(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<List<PufferDownloadItem>>();
		}

		public void __Gen_Wrap_123(object P0, PufferVersionInfo P1)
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

		public string __Gen_Wrap_124(object P0, Patch.PatchManager.StorageCheckScene P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<string>();
		}

		public float __Gen_Wrap_125(Patch.PatchManager.StorageCheckScene P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32((int)P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetSingle();
		}

		public bool __Gen_Wrap_126(object P0, long P1, Patch.PatchManager.StorageCheckScene P2, object P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt64(P1);
			call.PushInt32((int)P2);
			call.PushObject(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetBoolean();
		}

		public void __Gen_Wrap_127(object P0, NoticeDefineType P1, object P2, bool P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			call.PushObject(P2);
			call.PushBoolean(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public void __Gen_Wrap_128(object P0, bool P1, uint P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushBoolean(P1);
			call.PushUInt32(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
		}

		public void __Gen_Wrap_129(object P0, object P1, object P2, int P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			call.PushInt32(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public bool __Gen_Wrap_130(object P0, NewVersionInfo P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetBoolean();
		}

		public void __Gen_Wrap_131(object P0, object P1, bool P2, bool P3, MSDKWebViewOrientation P4)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushBoolean(P2);
			call.PushBoolean(P3);
			call.PushInt32((int)P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
		}

		public PatchProgressStage __Gen_Wrap_132(IIPSMobileVersionCallBack.VERSIONSTAGE P0, ulong P1, bool P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32((int)P0);
			call.PushUInt64(P1);
			call.PushBoolean(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return (PatchProgressStage)call.GetInt32();
		}

		public string __Gen_Wrap_133(PatchProgressStage P0)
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

		public void __Gen_Wrap_134(object P0, IIPSMobileVersionCallBack.VERSIONSTAGE P1, object P2, ulong P3, ulong P4, bool P5)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			call.PushObject(P2);
			call.PushUInt64(P3);
			call.PushUInt64(P4);
			call.PushBoolean(P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6);
		}

		public void __Gen_Wrap_135(object P0, object P1, uint P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushUInt32(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
		}

		public void __Gen_Wrap_136(object P0, object P1, MessageBoxType P2, bool P3, uint P4)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushInt32((int)P2);
			call.PushBoolean(P3);
			call.PushUInt32(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
		}

		public BundleVerifyManifest __Gen_Wrap_137(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<BundleVerifyManifest>();
		}

		public IEnumerator __Gen_Wrap_138(object P0, object P1, object P2)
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
			return call.GetAsType<IEnumerator>();
		}

		public byte __Gen_Wrap_139(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetByte();
		}

		public byte __Gen_Wrap_140(object P0, IIPSMobileVersionCallBack.NOTICEACTIONTYPE P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetByte();
		}

		public byte[] __Gen_Wrap_141(object P0, out string P1)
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
			return call.GetAsType<byte[]>(1);
		}

		public int __Gen_Wrap_142(DirectoryInfo P0, DirectoryInfo P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetInt32();
		}

		public void __Gen_Wrap_143(object P0, long P1, long P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt64(P1);
			call.PushInt64(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
		}

		public IPufferMgrInterface __Gen_Wrap_144(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<IPufferMgrInterface>();
		}

		public int __Gen_Wrap_145(PufferDownloadItem P0, PufferDownloadItem P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetInt32();
		}

		public string __Gen_Wrap_146(object P0, uint P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushUInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<string>();
		}

		public void __Gen_Wrap_147(object P0, object P1, uint P2, object P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushUInt32(P2);
			call.PushObject(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public bool __Gen_Wrap_148(object P0, ulong P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushUInt64(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetBoolean();
		}

		public PufferDownloadItem __Gen_Wrap_149(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<PufferDownloadItem>();
		}

		public ulong __Gen_Wrap_150(object P0, object P1, bool P2, bool P3, uint P4)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushBoolean(P2);
			call.PushBoolean(P3);
			call.PushUInt32(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
			return call.GetUInt64();
		}

		public ulong __Gen_Wrap_151(object P0, object P1, bool P2, uint P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushBoolean(P2);
			call.PushUInt32(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetUInt64();
		}

		public ulong __Gen_Wrap_152(object P0, uint P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushUInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetUInt64();
		}

		public bool __Gen_Wrap_153(object P0, uint P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushUInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetBoolean();
		}

		public bool __Gen_Wrap_154(object P0, object P1, uint P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushUInt32(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetBoolean();
		}

		public PufferDownloadItem __Gen_Wrap_155(object P0, ulong P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushUInt64(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<PufferDownloadItem>();
		}

		public List<PufferDownloadItem> __Gen_Wrap_156(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<List<PufferDownloadItem>>();
		}

		public bool __Gen_Wrap_157(object P0, object P1, bool P2, out uint P3, out uint P4, out uint P5)
		{
			Call call = Call.Begin();
			call.PushInt32(0);
			call.PushInt32(0);
			call.PushInt32(0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushBoolean(P2);
			call.PushRef(0);
			call.PushRef(1);
			call.PushRef(2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6, 3);
			P3 = call.GetUInt32();
			P4 = call.GetUInt32(1);
			P5 = call.GetUInt32(2);
			return call.GetBoolean(3);
		}

		public void __Gen_Wrap_158(object P0, ulong P1, ulong P2, bool P3, uint P4)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushUInt64(P1);
			call.PushUInt64(P2);
			call.PushBoolean(P3);
			call.PushUInt32(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
		}

		public void __Gen_Wrap_159(object P0, ulong P1, ulong P2, ulong P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushUInt64(P1);
			call.PushUInt64(P2);
			call.PushUInt64(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public void __Gen_Wrap_160(object P0, ulong P1, ulong P2, bool P3, uint P4, PufferBatchDownloadType P5, object P6)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushUInt64(P1);
			call.PushUInt64(P2);
			call.PushBoolean(P3);
			call.PushUInt32(P4);
			call.PushInt32((int)P5);
			call.PushObject(P6);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 8 : 7);
		}

		public string __Gen_Wrap_161(ref DownloadStatistics P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<DownloadStatistics>();
			return call.GetAsType<string>(1);
		}

		public void __Gen_Wrap_162(object P0, ulong P1, object P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushUInt64(P1);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
		}

		public IEnumerator __Gen_Wrap_163(object P0, float P1, object P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushSingle(P1);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<IEnumerator>();
		}

		public IEnumerator __Gen_Wrap_164(object P0, float P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushSingle(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<IEnumerator>();
		}

		public IEnumerator __Gen_Wrap_165(object P0, object P1, long P2, float P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushInt64(P2);
			call.PushSingle(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetAsType<IEnumerator>();
		}

		public IEnumerator __Gen_Wrap_166(object P0, object P1, ulong P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushUInt64(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<IEnumerator>();
		}

		public IEnumerator __Gen_Wrap_167(object P0, object P1, float P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushSingle(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<IEnumerator>();
		}

		public void __Gen_Wrap_168(object P0, long P1, long P2, long P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt64(P1);
			call.PushInt64(P2);
			call.PushInt64(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public IReadOnlyCollection<string> __Gen_Wrap_169()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<IReadOnlyCollection<string>>();
		}

		public VideoPeriodConfig __Gen_Wrap_170(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<VideoPeriodConfig>();
		}

		public bool __Gen_Wrap_171(object P0, object P1, out string P2, out string P3)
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
			P2 = call.GetAsType<string>();
			P3 = call.GetAsType<string>(1);
			return call.GetBoolean(2);
		}

		static ILFixDynamicMethodWrapper()
		{
			wrapperArray = new ILFixDynamicMethodWrapper[0];
		}
	}
}
