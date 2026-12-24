namespace VGame.FunctionView.Serialization.DirectConverters
{
	public class Bounds_DirectConverter : fsDirectConverter<Bounds>
	{
		protected unsafe override fsResult DoSerialize(Bounds model, Dictionary<string, fsData> serialized)
		{
			fsResult success = fsResult.Success;
			Vector3 vector = ((Bounds*)((nint)(&model)))->center;
			TraceRt.ViewEnter((123054331));
			fsResult fsResult2 = ((fsBaseConverter)(this)).SerializeMember<Vector3>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("center"), (vector));
			TraceRt.ViewExit();
			fsResult fsResult3 = (success) + (fsResult2);
			Vector3 vector2 = ((Bounds*)((nint)(&model)))->size;
			TraceRt.ViewEnter((0x186B0211 ^ 420058255));
			fsResult fsResult4 = ((fsBaseConverter)(this)).SerializeMember<Vector3>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("size"), (vector2));
			TraceRt.ViewExit();
			return (fsResult3) + (fsResult4);
		}

		protected unsafe override fsResult DoDeserialize(Dictionary<string, fsData> data, ref Bounds model)
		{
			fsResult success = fsResult.Success;
			Vector3 vector = ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref model)))->center;
			fsResult fsResult2 = (success) + (((fsBaseConverter)(this)).DeserializeMember<Vector3>((Dictionary<string, fsData>)(data), (System.Type)(null), (string)("center"), out *(Vector3*)((UIntPtr)(&vector))));
			((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref model)))->center = (vector);
			Vector3 vector2 = ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref model)))->size;
			fsResult result = (fsResult2) + (((fsBaseConverter)(this)).DeserializeMember<Vector3>((Dictionary<string, fsData>)(data), (System.Type)(null), (string)("size"), out *(Vector3*)((UIntPtr)(&vector2))));
			((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref model)))->size = (vector2);
			return result;
		}

		public override object CreateInstance(fsData data, System.Type storageType)
		{
			return default(Bounds);
		}
	}
}
