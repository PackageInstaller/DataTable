namespace VGame.Battle.Model.UniScript.Serialization.FullSerializer.Internal.DirectConverters
{
	public sealed class FP_DirectConverter : fsDirectConverter
	{
		public override System.Type ModelType => typeof(FP);

		public override bool RequestCycleSupport(System.Type storageType)
		{
			return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		public override bool RequestInheritanceSupport(System.Type storageType)
		{
			return (byte)(0) != 0;
		}

		public unsafe override fsResult TrySerialize(object instance, out fsData serialized, System.Type storageType)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_008e;
			IL_008e:
			num = 4;
			goto IL_0008;
			IL_0008:
			ref fsData reference3 = default;
			FP fP = default;
			ref fsData reference = default;
			fsData fsData2 = default;
			while (true)
			{
				ref fsData reference2;
				fsData fsData3;
				switch (num)
				{
				case 1:
					reference2 = ref reference3;
					fsData3 = new fsData(((FP*)((nint)(&fP)))->ToString((string)("0.#####")));
					goto IL_00b1;
				case 4:
					fP = (FP)instance;
					if (!fsGlobalConfig.LubanMode)
					{
						reference3 = ref serialized;
						num = 3;
					}
					else
					{
						reference3 = ref serialized;
						num = 1;
					}
					continue;
				case 3:
					reference2 = ref reference3;
					fsData3 = new fsData(((FP*)((nint)(&fP)))->RawValue);
					goto IL_00b1;
				case 0:
					{
						reference = fsData2;
						return fsResult.Success;
					}
					IL_00b1:
					fsData2 = fsData3;
					reference = ref reference2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((398833289));
			goto IL_008e;
		}

		public override fsResult TryDeserialize(fsData data, ref object instance, System.Type storageType)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				FP fP = default;
				fP._serializedValue = ((fsData)(data)).AsInt64;
				instance = fP;
				return fsResult.Success;
			}
			}
			TraceRt.E0((0x4AEEC179 ^ 1489297599));
			goto IL_0038;
		}

		public override object CreateInstance(fsData data, System.Type storageType)
		{
			return default(FP);
		}
	}
}
