namespace VGame.UniScript.Impl
{
	[Name("CD", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/条件")]
	[MemoryPackable(GenerateType.Object)]
	public class CT_CheckCD : ConditionTask, IMemoryPackable<CT_CheckCD>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_CheckCDFormatter : MemoryPackFormatter<CT_CheckCD>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckCD value)
			{
				CT_CheckCD.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CheckCD value)
			{
				CT_CheckCD.Deserialize(ref reader, ref value);
			}
		}

		[RequiredField]
		[fsSerializeAs("CD")]
		[MemoryPackOrder(0)]
		public BBParameter<FP> CD;

		[RequiredField]
		[BlackboardOnly]
		[fsSerializeAs("RefTime")]
		[MemoryPackOrder(1)]
		public BBParameter<FP> RefTime;

		protected override string info
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0031;
				IL_0031:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return ZString.Concat((string)(RefTime.ToString()), (string)(ZString.Format((string)(" 没在 CD({0})"), (string)(CD.ToString()))));
				}
				TraceRt.E0((379671919));
				goto IL_0031;
			}
		}

		static CT_CheckCD()
		{
			CT_CheckCD.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CT_CheckCD[]>)(new ArrayFormatter<CT_CheckCD>()));
					return;
				case 3:
					if (!MemoryPackFormatterProvider.IsRegistered<CT_CheckCD[]>())
					{
						num = 0;
						continue;
					}
					return;
				case 2:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CT_CheckCD>)(new CT_CheckCDFormatter()));
					break;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<CT_CheckCD>())
					{
						num = 2;
						continue;
					}
					break;
				}
				num = 3;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckCD? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (4) : (4));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert);
			writer.WritePackable(in value.CD);
			writer.WritePackable(in value.RefTime);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CheckCD? value)
		{
			int num = 0;
			byte b2 = default;
			bool invert = default;
			BBParameter<FP> refTime = default;
			bool isUserDisabled = default;
			BBParameter<FP> cD = default;
			byte b = default;
			CT_CheckCD cT_CheckCD = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 9:
					if (3 <= b2)
					{
						num = 8;
						break;
					}
					goto IL_03fd;
				case 29:
					if (4 <= b2)
					{
						num = 16;
						break;
					}
					goto IL_0241;
				case 17:
					value.Invert = invert;
					goto IL_012c;
				case 33:
					value.Invert = invert;
					goto IL_0309;
				case 37:
					value.RefTime = refTime;
					goto IL_0241;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b2 != (1))
					{
						num = 4;
						break;
					}
					goto IL_0114;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref cD);
					if (b2 != 3)
					{
						num = 6;
						break;
					}
					goto IL_0114;
				case 22:
					if (3 <= b2)
					{
						num = 14;
						break;
					}
					goto IL_0341;
				case 15:
					value = null;
					goto IL_0241;
				case 23:
					if (2 <= b2)
					{
						num = 17;
						break;
					}
					goto IL_012c;
				case 18:
					if (value == null)
					{
						goto IL_0196;
					}
					goto IL_03d4;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b2 != 2)
					{
						num = 39;
						break;
					}
					goto IL_0114;
				case 11:
					num = ((b2 <= b) ? 5 : 34);
					break;
				case 36:
					value = new CT_CheckCD();
					num = ((!MemoryPackSerializer.release) ? 19 : 28);
					break;
				case 8:
					value.CD = cD;
					goto IL_03fd;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b2))
					{
						num = ((!MemoryPackSerializer.release) ? 42 : 38);
					}
					else
					{
						num = 15;
					}
					break;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref refTime);
					_ = 4;
					goto IL_0114;
				case 16:
					value.RefTime = refTime;
					goto IL_0241;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref refTime);
					if (b2 != ExprUtility.Add((2018297415), (-2018297411)))
					{
					}
					goto IL_0114;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b2 != 2)
					{
						num = 21;
						break;
					}
					goto IL_0114;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out isUserDisabled, out invert);
					cD = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<FP>>();
					refTime = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<FP>>();
					goto IL_0196;
				case 26:
					return;
				case 32:
					value._isUserDisabled = isUserDisabled;
					goto IL_0409;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref cD);
					if (b2 != 3)
					{
						num = 24;
						break;
					}
					goto IL_0114;
				case 2:
					if (2 <= b2)
					{
						num = 33;
						break;
					}
					goto IL_0309;
				case 38:
					num3 = 4;
					goto IL_067a;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b2 != (1))
					{
						num = 7;
						break;
					}
					goto IL_0114;
				case 34:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CheckCD)), ((b)), ((b2)));
					goto IL_0241;
				case 41:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					cD = null;
					refTime = null;
					goto IL_0382;
				case 10:
				{
					CT_CheckCD? obj = value;
					if (obj == null)
					{
						cT_CheckCD = obj;
						num = 26;
					}
					else
					{
						cT_CheckCD = obj;
						num = 13;
					}
					break;
				}
				case 30:
					if (4 <= b2)
					{
						num = 37;
						break;
					}
					goto IL_0241;
				case 42:
					num3 = 4;
					goto IL_067a;
				case 20:
					num = ((value != null) ? 12 : 27);
					break;
				case 28:
					if ((1) <= b2)
					{
						num = 40;
						break;
					}
					goto IL_04ce;
				case 3:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					cD = value.CD;
					refTime = value.RefTime;
					goto IL_0382;
				case 40:
					value._isUserDisabled = isUserDisabled;
					goto IL_04ce;
				case 31:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.CD = cD;
					value.RefTime = refTime;
					goto IL_0241;
				case 14:
					value.CD = cD;
					goto IL_0341;
				case 19:
					if ((1) <= b2)
					{
						num = 32;
						break;
					}
					goto IL_0409;
				case 1:
					b = (byte)num2;
					num = ((b2 != b) ? 11 : 20);
					break;
				case 12:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					cD = value.CD;
					refTime = value.RefTime;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref cD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref refTime);
					goto IL_03d4;
				case 5:
					num = ((value != null) ? 3 : 41);
					break;
				case 13:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CheckCD)).OnAfterDeserialize();
						return;
					}
					IL_0309:
					num = 9;
					break;
					IL_04ce:
					num = 23;
					break;
					IL_012c:
					num = 22;
					break;
					IL_03d4:
					num = 31;
					break;
					IL_0196:
					num = 36;
					break;
					IL_0382:
					if (b2 != 0)
					{
						num = (MemoryPackSerializer.release ? 35 : 25);
						break;
					}
					goto IL_0114;
					IL_067a:
					num2 = num3;
					num = 1;
					break;
					IL_03fd:
					num = 30;
					break;
					IL_0341:
					num = 29;
					break;
					IL_0409:
					num = 2;
					break;
					IL_0241:
					num = 10;
					break;
					IL_0114:
					num = 18;
					break;
				}
			}
		}
	}
}
