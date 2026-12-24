namespace VGame.Battle.Model.UniScript.Serialization.FullSerializer.Internal.DirectConverters
{
	public sealed class TSVector4_DirectConverter : fsDirectConverter<TSVector4>
	{
		protected unsafe override fsResult DoSerialize(TSVector4 model, Dictionary<string, fsData> serialized)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				fsResult success = fsResult.Success;
				TSVector4 tSVector = default;
				((fsResult*)((nint)(&success)))->AddMessages((((TSVector4_DirectConverter)(this)).SerializeIfNotDefault<FP>((Dictionary<string, fsData>)(serialized), (string)("x"), (model.x), (tSVector.x))));
				((fsResult*)((nint)(&success)))->AddMessages((((TSVector4_DirectConverter)(this)).SerializeIfNotDefault<FP>((Dictionary<string, fsData>)(serialized), (string)("y"), (model.y), (tSVector.y))));
				((fsResult*)((nint)(&success)))->AddMessages((((TSVector4_DirectConverter)(this)).SerializeIfNotDefault<FP>((Dictionary<string, fsData>)(serialized), (string)("z"), (model.z), (tSVector.z))));
				((fsResult*)((nint)(&success)))->AddMessages((((TSVector4_DirectConverter)(this)).SerializeIfNotDefault<FP>((Dictionary<string, fsData>)(serialized), (string)("w"), (model.w), (tSVector.w))));
				return success;
			}
			}
			TraceRt.E0((4115152));
			goto IL_0040;
		}

		private fsResult SerializeIfNotDefault<T>(Dictionary<string, fsData> data, string name, T value, T defaultValue)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((188400043));
			}
			if (!fsGlobalConfig.SerializeDefaultValues && object.Equals(value, defaultValue))
			{
				return fsResult.Success;
			}
			return SerializeMember(data, null, name, value);
		}

		protected unsafe override fsResult DoDeserialize(Dictionary<string, fsData> data, ref TSVector4 model)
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
				fsResult success = fsResult.Success;
				((TSVector4_DirectConverter)(this)).TryDeserializeMember((Dictionary<string, fsData>)(data), (string)("x"), ref model.x, ref success);
				((TSVector4_DirectConverter)(this)).TryDeserializeMember((Dictionary<string, fsData>)(data), (string)("y"), ref model.y, ref success);
				((TSVector4_DirectConverter)(this)).TryDeserializeMember((Dictionary<string, fsData>)(data), (string)("z"), ref model.z, ref success);
				((TSVector4_DirectConverter)(this)).TryDeserializeMember((Dictionary<string, fsData>)(data), (string)("w"), ref model.w, ref success);
				return success;
			}
			}
			TraceRt.E0((466854731));
			goto IL_0038;
		}

		public override object CreateInstance(fsData data, System.Type storageType)
		{
			return default(TSVector4);
		}

		private unsafe void TryDeserializeMember(Dictionary<string, fsData> data, string name, ref FP target, ref fsResult result)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_009f;
			IL_009f:
			num = 1;
			goto IL_0008;
			IL_0008:
			fsData value = default;
			object obj = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!data.TryGetValue(name, out value))
					{
						return;
					}
					num = 3;
					continue;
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
				case 0:
					target = (FP)obj;
					return;
				}
				break;
			}
			TraceRt.E0((124581488));
			goto IL_009f;
		}
	}
}
