namespace VGame.Battle.Model.UniScript.Serialization.FullSerializer.Internal.DirectConverters
{
	public sealed class TSQuaternion_DirectConverter : fsDirectConverter<TSQuaternion>
	{
		protected unsafe override fsResult DoSerialize(TSQuaternion model, Dictionary<string, fsData> serialized)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_002f;
			IL_002f:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				fsResult success = fsResult.Success;
				TSQuaternion tSQuaternion = default;
				((fsResult*)((nint)(&success)))->AddMessages((((TSQuaternion_DirectConverter)(this)).SerializeIfNotDefault<FP>((Dictionary<string, fsData>)(serialized), (string)("x"), (model.x), (tSQuaternion.x))));
				((fsResult*)((nint)(&success)))->AddMessages((((TSQuaternion_DirectConverter)(this)).SerializeIfNotDefault<FP>((Dictionary<string, fsData>)(serialized), (string)("y"), (model.y), (tSQuaternion.y))));
				((fsResult*)((nint)(&success)))->AddMessages((((TSQuaternion_DirectConverter)(this)).SerializeIfNotDefault<FP>((Dictionary<string, fsData>)(serialized), (string)("z"), (model.z), (tSQuaternion.z))));
				((fsResult*)((nint)(&success)))->AddMessages((((TSQuaternion_DirectConverter)(this)).SerializeIfNotDefault<FP>((Dictionary<string, fsData>)(serialized), (string)("w"), (model.w), (tSQuaternion.w))));
				return success;
			}
			}
			TraceRt.E0((119652650));
			goto IL_002f;
		}

		private fsResult SerializeIfNotDefault<T>(Dictionary<string, fsData> data, string name, T value, T defaultValue)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((309042506));
			}
			if (!fsGlobalConfig.SerializeDefaultValues && object.Equals(value, defaultValue))
			{
				return fsResult.Success;
			}
			return SerializeMember(data, null, name, value);
		}

		protected unsafe override fsResult DoDeserialize(Dictionary<string, fsData> data, ref TSQuaternion model)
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
				((TSQuaternion_DirectConverter)(this)).TryDeserializeMember((Dictionary<string, fsData>)(data), (string)("x"), ref model.x, ref success);
				((TSQuaternion_DirectConverter)(this)).TryDeserializeMember((Dictionary<string, fsData>)(data), (string)("y"), ref model.y, ref success);
				((TSQuaternion_DirectConverter)(this)).TryDeserializeMember((Dictionary<string, fsData>)(data), (string)("z"), ref model.z, ref success);
				((TSQuaternion_DirectConverter)(this)).TryDeserializeMember((Dictionary<string, fsData>)(data), (string)("w"), ref model.w, ref success);
				return success;
			}
			}
			TraceRt.E0((ExprUtility.Xor((1414920000), (1379739207))));
			goto IL_0020;
		}

		public override object CreateInstance(fsData data, System.Type storageType)
		{
			return default(TSQuaternion);
		}

		private unsafe void TryDeserializeMember(Dictionary<string, fsData> data, string name, ref FP target, ref fsResult result)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0086;
			IL_0086:
			num = 0;
			goto IL_0008;
			IL_0008:
			object obj = default;
			fsData value = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					obj = null;
					fsResult fsResult2 = ((fsSerializer)(Serializer)).TryDeserialize((fsData)(value), (System.Type)(typeof(FP)), ref obj, (System.Type)(null));
					((fsResult*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref result)))->AddMessages((fsResult2));
					if (((fsResult*)((nint)(&fsResult2)))->Succeeded)
					{
						num = 3;
						continue;
					}
					return;
				}
				case 3:
					target = (FP)obj;
					return;
				case 0:
					if (!data.TryGetValue(name, out value))
					{
						return;
					}
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((218450931));
			goto IL_0086;
		}
	}
}
