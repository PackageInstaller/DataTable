namespace VGame.FunctionView.Serialization.DirectConverters
{
	public class Keyframe_DirectConverter : fsDirectConverter<Keyframe>
	{
		protected unsafe override fsResult DoSerialize(Keyframe model, Dictionary<string, fsData> serialized)
		{
			return (((((fsResult.Success) + (((Keyframe_DirectConverter)(this)).SerializeMemberIfNotDefault<float>((Dictionary<string, fsData>)(serialized), (string)("time"), (((Keyframe*)((nint)(&model)))->time)))) + (((Keyframe_DirectConverter)(this)).SerializeMemberIfNotDefault<float>((Dictionary<string, fsData>)(serialized), (string)("value"), (((Keyframe*)((nint)(&model)))->value)))) + (((Keyframe_DirectConverter)(this)).SerializeMemberIfNotDefault<int>((Dictionary<string, fsData>)(serialized), (string)("tangentMode"), (((Keyframe*)((nint)(&model)))->tangentMode)))) + (((Keyframe_DirectConverter)(this)).SerializeMemberIfNotDefault<float>((Dictionary<string, fsData>)(serialized), (string)("inTangent"), (((Keyframe*)((nint)(&model)))->inTangent)))) + (((Keyframe_DirectConverter)(this)).SerializeMemberIfNotDefault<float>((Dictionary<string, fsData>)(serialized), (string)("outTangent"), (((Keyframe*)((nint)(&model)))->outTangent)));
		}

		protected unsafe override fsResult DoDeserialize(Dictionary<string, fsData> data, ref Keyframe model)
		{
			fsResult success = fsResult.Success;
			float num = ((Keyframe*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref model)))->time;
			fsResult fsResult2 = (success) + (((Keyframe_DirectConverter)(this)).DeserializeOptionalMember<float>((Dictionary<string, fsData>)(data), (string)("time"), (((Keyframe*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref model)))->time), out *(float*)((UIntPtr)(&num))));
			((Keyframe*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref model)))->time = (num);
			float num2 = ((Keyframe*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref model)))->value;
			fsResult fsResult3 = (fsResult2) + (((Keyframe_DirectConverter)(this)).DeserializeOptionalMember<float>((Dictionary<string, fsData>)(data), (string)("value"), (((Keyframe*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref model)))->value), out *(float*)((UIntPtr)(&num2))));
			((Keyframe*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref model)))->value = (num2);
			int num3 = ((Keyframe*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref model)))->tangentMode;
			fsResult fsResult4 = (fsResult3) + (((Keyframe_DirectConverter)(this)).DeserializeOptionalMember<int>((Dictionary<string, fsData>)(data), (string)("tangentMode"), (((Keyframe*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref model)))->tangentMode), out *(int*)((UIntPtr)(&num3))));
			((Keyframe*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref model)))->tangentMode = (num3);
			float num4 = ((Keyframe*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref model)))->inTangent;
			fsResult fsResult5 = (fsResult4) + (((Keyframe_DirectConverter)(this)).DeserializeOptionalMember<float>((Dictionary<string, fsData>)(data), (string)("inTangent"), (((Keyframe*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref model)))->inTangent), out *(float*)((UIntPtr)(&num4))));
			((Keyframe*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref model)))->inTangent = (num4);
			float num5 = ((Keyframe*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref model)))->outTangent;
			fsResult result = (fsResult5) + (((Keyframe_DirectConverter)(this)).DeserializeOptionalMember<float>((Dictionary<string, fsData>)(data), (string)("outTangent"), (((Keyframe*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref model)))->outTangent), out *(float*)((UIntPtr)(&num5))));
			((Keyframe*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref model)))->outTangent = (num5);
			return result;
		}

		private fsResult SerializeMemberIfNotDefault<T>(Dictionary<string, fsData> serialized, string name, T value)
		{
			if (EqualityComparer<T>.Default.Equals(value, default))
			{
				return fsResult.Success;
			}
			TraceRt.ViewEnter((ExprUtility.Xor((-1158594007), (-1389018561))));
			fsResult result = SerializeMember(serialized, null, name, value);
			TraceRt.ViewExit();
			return result;
		}

		private fsResult DeserializeOptionalMember<T>(Dictionary<string, fsData> data, string name, T defaultValue, out T value)
		{
			if (!data.ContainsKey(name))
			{
				value = defaultValue;
				return fsResult.Success;
			}
			return DeserializeMember<T>(data, null, name, out value);
		}

		public override object CreateInstance(fsData data, System.Type storageType)
		{
			return default(Keyframe);
		}
	}
}
