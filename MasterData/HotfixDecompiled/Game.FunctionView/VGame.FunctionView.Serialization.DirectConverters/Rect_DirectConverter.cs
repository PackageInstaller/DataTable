namespace VGame.FunctionView.Serialization.DirectConverters
{
	public class Rect_DirectConverter : fsDirectConverter<Rect>
	{
		protected unsafe override fsResult DoSerialize(Rect model, Dictionary<string, fsData> serialized)
		{
			fsResult success = fsResult.Success;
			float num = ((Rect*)((nint)(&model)))->xMin;
			TraceRt.ViewEnter((51497299));
			fsResult fsResult2 = ((fsBaseConverter)(this)).SerializeMember<float>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("xMin"), (num));
			TraceRt.ViewExit();
			fsResult fsResult3 = (success) + (fsResult2);
			float num2 = ((Rect*)((nint)(&model)))->yMin;
			TraceRt.ViewEnter((71611894));
			fsResult fsResult4 = ((fsBaseConverter)(this)).SerializeMember<float>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("yMin"), (num2));
			TraceRt.ViewExit();
			fsResult fsResult5 = (fsResult3) + (fsResult4);
			float num3 = ((Rect*)((nint)(&model)))->xMax;
			TraceRt.ViewEnter((414024829));
			fsResult fsResult6 = ((fsBaseConverter)(this)).SerializeMember<float>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("xMax"), (num3));
			TraceRt.ViewExit();
			fsResult fsResult7 = (fsResult5) + (fsResult6);
			float num4 = ((Rect*)((nint)(&model)))->yMax;
			TraceRt.ViewEnter((388372168));
			fsResult fsResult8 = ((fsBaseConverter)(this)).SerializeMember<float>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("yMax"), (num4));
			TraceRt.ViewExit();
			return (fsResult7) + (fsResult8);
		}

		protected unsafe override fsResult DoDeserialize(Dictionary<string, fsData> data, ref Rect model)
		{
			fsResult success = fsResult.Success;
			float num = ((Rect*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref model)))->xMin;
			fsResult fsResult2 = (success) + (((fsBaseConverter)(this)).DeserializeMember<float>((Dictionary<string, fsData>)(data), (System.Type)(null), (string)("xMin"), out *(float*)((UIntPtr)(&num))));
			((Rect*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref model)))->xMin = (num);
			float num2 = ((Rect*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref model)))->yMin;
			fsResult fsResult3 = (fsResult2) + (((fsBaseConverter)(this)).DeserializeMember<float>((Dictionary<string, fsData>)(data), (System.Type)(null), (string)("yMin"), out *(float*)((UIntPtr)(&num2))));
			((Rect*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref model)))->yMin = (num2);
			float num3 = ((Rect*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref model)))->xMax;
			fsResult fsResult4 = (fsResult3) + (((fsBaseConverter)(this)).DeserializeMember<float>((Dictionary<string, fsData>)(data), (System.Type)(null), (string)("xMax"), out *(float*)((UIntPtr)(&num3))));
			((Rect*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref model)))->xMax = (num3);
			float num4 = ((Rect*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref model)))->yMax;
			fsResult result = (fsResult4) + (((fsBaseConverter)(this)).DeserializeMember<float>((Dictionary<string, fsData>)(data), (System.Type)(null), (string)("yMax"), out *(float*)((UIntPtr)(&num4))));
			((Rect*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref model)))->yMax = (num4);
			return result;
		}

		public override object CreateInstance(fsData data, System.Type storageType)
		{
			return default(Rect);
		}
	}
}
