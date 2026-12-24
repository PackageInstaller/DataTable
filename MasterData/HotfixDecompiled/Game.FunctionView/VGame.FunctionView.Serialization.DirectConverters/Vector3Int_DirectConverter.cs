namespace VGame.FunctionView.Serialization.DirectConverters
{
	public class Vector3Int_DirectConverter : fsDirectConverter<Vector3Int>
	{
		protected unsafe override fsResult DoSerialize(Vector3Int model, Dictionary<string, fsData> serialized)
		{
			int num = ((Vector3Int*)((nint)(&model)))->x;
			TraceRt.ViewEnter((505083065));
			((fsBaseConverter)(this)).SerializeMember<int>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("x"), (num));
			TraceRt.ViewExit();
			int num2 = ((Vector3Int*)((nint)(&model)))->y;
			TraceRt.ViewEnter((190828868));
			((fsBaseConverter)(this)).SerializeMember<int>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("y"), (num2));
			TraceRt.ViewExit();
			int num3 = ((Vector3Int*)((nint)(&model)))->z;
			TraceRt.ViewEnter((150476891));
			((fsBaseConverter)(this)).SerializeMember<int>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("z"), (num3));
			TraceRt.ViewExit();
			return fsResult.Success;
		}

		protected unsafe override fsResult DoDeserialize(Dictionary<string, fsData> data, ref Vector3Int model)
		{
			int num = ((Vector3Int*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref model)))->x;
			((fsBaseConverter)(this)).DeserializeMember<int>((Dictionary<string, fsData>)(data), (System.Type)(null), (string)("x"), out *(int*)((UIntPtr)(&num)));
			((Vector3Int*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref model)))->x = (num);
			int num2 = ((Vector3Int*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref model)))->y;
			((fsBaseConverter)(this)).DeserializeMember<int>((Dictionary<string, fsData>)(data), (System.Type)(null), (string)("y"), out *(int*)((UIntPtr)(&num2)));
			((Vector3Int*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref model)))->y = (num2);
			int num3 = ((Vector3Int*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref model)))->z;
			((fsBaseConverter)(this)).DeserializeMember<int>((Dictionary<string, fsData>)(data), (System.Type)(null), (string)("z"), out *(int*)((UIntPtr)(&num3)));
			((Vector3Int*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref model)))->z = (num3);
			return fsResult.Success;
		}

		public override object CreateInstance(fsData data, System.Type storageType)
		{
			return default(Vector3Int);
		}
	}
}
