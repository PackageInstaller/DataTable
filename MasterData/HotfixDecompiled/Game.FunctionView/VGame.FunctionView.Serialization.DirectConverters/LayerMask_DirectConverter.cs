namespace VGame.FunctionView.Serialization.DirectConverters
{
	public class LayerMask_DirectConverter : fsDirectConverter<LayerMask>
	{
		protected unsafe override fsResult DoSerialize(LayerMask model, Dictionary<string, fsData> serialized)
		{
			fsResult success = fsResult.Success;
			int num = ((LayerMask*)((nint)(&model)))->value;
			TraceRt.ViewEnter((21413125));
			fsResult fsResult2 = ((fsBaseConverter)(this)).SerializeMember<int>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("value"), (num));
			TraceRt.ViewExit();
			return (success) + (fsResult2);
		}

		protected unsafe override fsResult DoDeserialize(Dictionary<string, fsData> data, ref LayerMask model)
		{
			fsResult success = fsResult.Success;
			int num = ((LayerMask*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref model)))->value;
			fsResult result = (success) + (((fsBaseConverter)(this)).DeserializeMember<int>((Dictionary<string, fsData>)(data), (System.Type)(null), (string)("value"), out *(int*)((UIntPtr)(&num))));
			((LayerMask*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref model)))->value = (num);
			return result;
		}

		public override object CreateInstance(fsData data, System.Type storageType)
		{
			return default(LayerMask);
		}
	}
}
