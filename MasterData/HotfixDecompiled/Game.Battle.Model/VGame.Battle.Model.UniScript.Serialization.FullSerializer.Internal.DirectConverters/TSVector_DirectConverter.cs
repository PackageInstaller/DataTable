namespace VGame.Battle.Model.UniScript.Serialization.FullSerializer.Internal.DirectConverters
{
	public sealed class TSVector_DirectConverter : fsDirectConverter<TSVector>
	{
		protected unsafe override fsResult DoSerialize(TSVector model, Dictionary<string, fsData> serialized)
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
			{
				fsResult success = fsResult.Success;
				TSVector tSVector = default;
				((fsResult*)((nint)(&success)))->AddMessages((((TSVector_DirectConverter)(this)).SerializeIfNotDefault<FP>((Dictionary<string, fsData>)(serialized), (string)("x"), (model.x), (tSVector.x))));
				((fsResult*)((nint)(&success)))->AddMessages((((TSVector_DirectConverter)(this)).SerializeIfNotDefault<FP>((Dictionary<string, fsData>)(serialized), (string)("y"), (model.y), (tSVector.y))));
				((fsResult*)((nint)(&success)))->AddMessages((((TSVector_DirectConverter)(this)).SerializeIfNotDefault<FP>((Dictionary<string, fsData>)(serialized), (string)("z"), (model.z), (tSVector.z))));
				return success;
			}
			}
			TraceRt.E0((467073556));
			goto IL_0021;
		}

		private fsResult SerializeIfNotDefault<T>(Dictionary<string, fsData> data, string name, T value, T defaultValue)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((216867345));
			}
			if (!fsGlobalConfig.SerializeDefaultValues && object.Equals(value, defaultValue))
			{
				return fsResult.Success;
			}
			return SerializeMember(data, null, name, value);
		}

		protected unsafe override fsResult DoDeserialize(Dictionary<string, fsData> data, ref TSVector model)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				fsResult success = fsResult.Success;
				((TSVector_DirectConverter)(this)).TryDeserializeMember((Dictionary<string, fsData>)(data), (string)("x"), ref model.x, ref success);
				((TSVector_DirectConverter)(this)).TryDeserializeMember((Dictionary<string, fsData>)(data), (string)("y"), ref model.y, ref success);
				((TSVector_DirectConverter)(this)).TryDeserializeMember((Dictionary<string, fsData>)(data), (string)("z"), ref model.z, ref success);
				return success;
			}
			}
			TraceRt.E0((124516073));
			goto IL_0020;
		}

		public override object CreateInstance(fsData data, System.Type storageType)
		{
			return default(TSVector);
		}

		private unsafe void TryDeserializeMember(Dictionary<string, fsData> data, string name, ref FP target, ref fsResult result)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0068;
			IL_0068:
			num = 1;
			goto IL_0008;
			IL_0008:
			object obj = default;
			fsData value = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					target = (FP)obj;
					return;
				case 3:
				{
					obj = null;
					fsResult fsResult2 = ((fsSerializer)(Serializer)).TryDeserialize((fsData)(value), (System.Type)(typeof(FP)), ref obj, (System.Type)(null));
					((fsResult*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref result)))->AddMessages((fsResult2));
					if (((fsResult*)((nint)(&fsResult2)))->Succeeded)
					{
						num = 0;
						continue;
					}
					return;
				}
				case 1:
					if (data.TryGetValue(name, out value))
					{
						num = 3;
						continue;
					}
					return;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((-176654333), (-26669725))));
			goto IL_0068;
		}
	}
}
