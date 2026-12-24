namespace VGame.Battle.Model.UniScript.Serialization.FullSerializer.Internal.DirectConverters
{
	public sealed class TSVector2_DirectConverter : fsDirectConverter<TSVector2>
	{
		protected unsafe override fsResult DoSerialize(TSVector2 model, Dictionary<string, fsData> serialized)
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
				TSVector2 tSVector = default;
				((fsResult*)((nint)(&success)))->AddMessages((((TSVector2_DirectConverter)(this)).SerializeIfNotDefault<FP>((Dictionary<string, fsData>)(serialized), (string)("x"), (model.x), (tSVector.x))));
				((fsResult*)((nint)(&success)))->AddMessages((((TSVector2_DirectConverter)(this)).SerializeIfNotDefault<FP>((Dictionary<string, fsData>)(serialized), (string)("y"), (model.y), (tSVector.y))));
				return success;
			}
			}
			TraceRt.E0((418072348));
			goto IL_0021;
		}

		private fsResult SerializeIfNotDefault<T>(Dictionary<string, fsData> data, string name, T value, T defaultValue)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((82211385));
			}
			if (!fsGlobalConfig.SerializeDefaultValues && object.Equals(value, defaultValue))
			{
				return fsResult.Success;
			}
			return SerializeMember(data, null, name, value);
		}

		protected unsafe override fsResult DoDeserialize(Dictionary<string, fsData> data, ref TSVector2 model)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003a;
			IL_003a:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				fsResult success = fsResult.Success;
				((TSVector2_DirectConverter)(this)).TryDeserializeMember((Dictionary<string, fsData>)(data), (string)("x"), ref model.x, ref success);
				((TSVector2_DirectConverter)(this)).TryDeserializeMember((Dictionary<string, fsData>)(data), (string)("y"), ref model.y, ref success);
				return success;
			}
			}
			TraceRt.E0((240861403));
			goto IL_003a;
		}

		public override object CreateInstance(fsData data, System.Type storageType)
		{
			return default(TSVector2);
		}

		private unsafe void TryDeserializeMember(Dictionary<string, fsData> data, string name, ref FP target, ref fsResult result)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_004f;
			IL_004f:
			num = 2;
			goto IL_0008;
			IL_0008:
			fsData value = default;
			object obj = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (data.TryGetValue(name, out value))
					{
						num = 1;
						continue;
					}
					return;
				case 1:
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
			TraceRt.E0((144974326));
			goto IL_004f;
		}
	}
}
