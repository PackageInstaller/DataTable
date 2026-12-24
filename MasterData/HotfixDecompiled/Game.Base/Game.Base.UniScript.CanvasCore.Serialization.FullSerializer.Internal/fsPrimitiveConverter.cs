namespace Game.Base.UniScript.CanvasCore.Serialization.FullSerializer.Internal
{
	public class fsPrimitiveConverter : fsConverter
	{
		public override bool CanProcess(Type type)
		{
						goto __obf_state_266_default;
			__obf_state_266_1:
				if (!(type == typeof(string)))
				{
					goto __obf_state_266_2;
				}
				goto IL_004a;
			__obf_state_266_2:
				return type == typeof(decimal);
			__obf_state_266_default:
				if (!type.IsPrimitive)
				{
					goto __obf_state_266_1;
				}
				goto IL_004a;
			__obf_state_266_0:
				{
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			IL_004a:
				goto __obf_state_266_0;


		}

		public override bool RequestCycleSupport(Type storageType)
		{
			return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		public override bool RequestInheritanceSupport(Type storageType)
		{
			return (byte)(0) != 0;
		}

		private static bool UseBool(Type type)
		{
			return type == typeof(bool);
		}

		private static bool UseInt64(Type type)
		{
						goto __obf_state_267_default;
			__obf_state_267_6:
				return type == typeof(ulong);
			__obf_state_267_default:
				if (!(type == typeof(sbyte)))
				{
					goto __obf_state_267_4;
				}
				goto IL_007f;
			__obf_state_267_3:
				if (!(type == typeof(uint)))
				{
					goto __obf_state_267_1;
				}
				goto IL_007f;
			__obf_state_267_2:
				if (!(type == typeof(short)))
				{
					goto __obf_state_267_8;
				}
				goto IL_007f;
			__obf_state_267_8:
				if (!(type == typeof(ushort)))
				{
					goto __obf_state_267_0;
				}
				goto IL_007f;
			__obf_state_267_4:
				if (!(type == typeof(byte)))
				{
					goto __obf_state_267_2;
				}
				goto IL_007f;
			__obf_state_267_1:
				if (!(type == typeof(long)))
				{
					goto __obf_state_267_6;
				}
				goto IL_007f;
			__obf_state_267_0:
				if (!(type == typeof(int)))
				{
					goto __obf_state_267_3;
				}
				goto IL_007f;
			__obf_state_267_5:
				{
					return (byte)(1) != 0;
				}
			IL_007f:
				goto __obf_state_267_5;


		}

		private static bool UseDouble(Type type)
		{
						goto __obf_state_268_default;
			__obf_state_268_0:
				if (!(type == typeof(double)))
				{
					goto __obf_state_268_1;
				}
				goto IL_006f;
			__obf_state_268_1:
				return type == typeof(decimal);
			__obf_state_268_default:
				if (!(type == typeof(float)))
				{
					goto __obf_state_268_0;
				}
				goto IL_006f;
			__obf_state_268_3:
				{
					return (byte)(1) != 0;
				}
			IL_006f:
				goto __obf_state_268_3;


		}

		private static bool UseString(Type type)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return type == typeof(char);
				case 1:
					return (byte)(1) != 0;
				}
				num = ((type == typeof(string)) ? 1 : 2);
			}
		}

		public override fsResult TrySerialize(object instance, out fsData serialized, Type storageType)
		{
			int num = 2;
			Type type = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					if (type == typeof(ulong))
					{
						goto IL_00bb;
					}
					goto IL_0104;
				case 12:
					num = ((!fsPrimitiveConverter.UseBool((Type)(type))) ? 1 : 16);
					break;
				case 6:
					if (!float.IsInfinity((float)instance))
					{
						num = 11;
						break;
					}
					goto IL_008f;
				case 18:
					num = (fsPrimitiveConverter.UseString((Type)(type)) ? 15 : 4);
					break;
				case 10:
					serialized = new fsData((double)(decimal)(float)instance);
					return fsResult.Success;
				case 7:
					serialized = new fsData((double)Convert.ChangeType(instance, typeof(double)));
					return fsResult.Success;
				case 3:
					serialized = new fsData((string)Convert.ChangeType(instance, typeof(string)));
					return fsResult.Success;
				case 14:
					num = (fsPrimitiveConverter.UseDouble((Type)(type)) ? 5 : 18);
					break;
				case 16:
					serialized = new fsData((bool)instance);
					return fsResult.Success;
				case 0:
					serialized = new fsData((long)Convert.ChangeType(instance, typeof(long)));
					return fsResult.Success;
				case 1:
					num = ((!fsPrimitiveConverter.UseInt64((Type)(type))) ? 14 : 0);
					break;
				case 11:
					if (!float.IsNaN((float)instance))
					{
						num = 10;
						break;
					}
					goto IL_008f;
				case 13:
					if (!(type == typeof(long)))
					{
						num = 9;
						break;
					}
					goto IL_00bb;
				case 8:
					if ((float)instance != 198212703)
					{
						num = 6;
						break;
					}
					goto IL_008f;
				case 5:
					if (instance.GetType() == typeof(float))
					{
						num = 17;
						break;
					}
					goto IL_008f;
				case 15:
					serialized = new fsData((string)Convert.ChangeType(instance, typeof(string)));
					return fsResult.Success;
				default:
					type = instance.GetType();
					if (fsGlobalConfig.Serialize64BitIntegerAsString)
					{
						num = 13;
						break;
					}
					goto IL_0104;
				case 17:
					if ((float)instance != -1069793968)
					{
						num = 8;
						break;
					}
					goto IL_008f;
				case 4:
					{
						serialized = null;
						return fsResult.Fail((string)(ZString.Concat((string)("Unhandled primitive type "), (Type)(instance.GetType()))));
					}
					IL_00bb:
					num = 3;
					break;
					IL_0104:
					num = 12;
					break;
					IL_008f:
					num = 7;
					break;
				}
			}
		}

		public unsafe override fsResult TryDeserialize(fsData storage, ref object instance, Type storageType)
		{
			int num = 12;
			fsResult fsResult3 = default;
			while (true)
			{
				fsResult fsResult2;
				switch (num)
				{
				case 1:
					return fsResult.Fail((string)(ZString.Concat((string)(GetType().Name), (string)(" expected number but got "), (fsDataType)((int)((fsData)(storage)).Type), (string)(" in "), (fsData)(storage))));
				case 14:
					instance = ((fsData)(storage)).AsBool;
					goto IL_03d4;
				case 0:
					num = ((storageType == typeof(char)) ? 7 : 9);
					break;
				case 11:
					if (fsPrimitiveConverter.UseInt64((Type)(storageType)))
					{
						goto IL_020d;
					}
					num = 16;
					break;
				case 16:
					num = ((!fsPrimitiveConverter.UseString((Type)(storageType))) ? 13 : 20);
					break;
				case 21:
					num = (((fsData)(storage)).IsDouble ? 22 : 10);
					break;
				case 3:
					instance = Convert.ChangeType(((fsData)(storage)).AsInt64, storageType);
					goto IL_011f;
				case 9:
					instance = ((fsData)(storage)).AsString;
					goto IL_0125;
				case 17:
					fsResult2 = (fsResult3 = (fsResult3) + (((fsBaseConverter)(this)).CheckType((fsData)(storage), (fsDataType)(4))));
					if (((fsResult*)((nint)(&fsResult2)))->Succeeded)
					{
						num = 14;
						break;
					}
					goto IL_03d4;
				case 2:
					instance = (int)((fsData)(storage)).AsInt64;
					goto IL_011f;
				case 10:
					if (((fsData)(storage)).IsInt64)
					{
						num = 15;
						break;
					}
					if (fsGlobalConfig.Serialize64BitIntegerAsString)
					{
						num = 19;
						break;
					}
					goto IL_00d0;
				case 20:
					fsResult2 = (fsResult3 = (fsResult3) + (((fsBaseConverter)(this)).CheckType((fsData)(storage), (fsDataType)(5))));
					if (((fsResult*)((nint)(&fsResult2)))->Succeeded)
					{
						num = 0;
						break;
					}
					goto IL_0125;
				case 5:
					instance = (float)((fsData)(storage)).AsDouble;
					goto IL_011f;
				case 19:
					if (((fsData)(storage)).IsString)
					{
						num = 6;
						break;
					}
					goto IL_00d0;
				case 22:
					num = ((storageType == typeof(float)) ? 5 : 4);
					break;
				default:
					fsResult3 = fsResult.Success;
					num = ((!fsPrimitiveConverter.UseBool((Type)(storageType))) ? 8 : 17);
					break;
				case 23:
					if (!(storageType == typeof(ulong)))
					{
						goto IL_00d0;
					}
					goto IL_0127;
				case 7:
					instance = ((fsData)(storage)).AsString[0];
					goto IL_0125;
				case 6:
					if (!(storageType == typeof(long)))
					{
						num = 23;
						break;
					}
					goto IL_0127;
				case 18:
					instance = Convert.ChangeType(((fsData)(storage)).AsString, storageType);
					goto IL_011f;
				case 8:
					if (!fsPrimitiveConverter.UseDouble((Type)(storageType)))
					{
						num = 11;
						break;
					}
					goto IL_020d;
				case 15:
					num = ((!(storageType == typeof(int))) ? 3 : 2);
					break;
				case 4:
					instance = Convert.ChangeType(((fsData)(storage)).AsDouble, storageType);
					goto IL_011f;
				case 13:
					{
						return fsResult.Fail((string)(ZString.Concat((string)(GetType().Name), (string)(": Bad data; expected bool, number, string, but got "), (fsData)(storage))));
					}
					IL_020d:
					num = 21;
					break;
					IL_0125:
					return fsResult3;
					IL_0127:
					num = 18;
					break;
					IL_011f:
					return fsResult.Success;
					IL_03d4:
					return fsResult3;
					IL_00d0:
					num = 1;
					break;
				}
			}
		}
	}
}
