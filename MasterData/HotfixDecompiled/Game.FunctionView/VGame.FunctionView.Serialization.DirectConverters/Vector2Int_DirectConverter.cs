namespace VGame.FunctionView.Serialization.DirectConverters
{
	public class Vector2Int_DirectConverter : fsDirectConverter<UnityEngine.Vector2Int>
	{
		protected unsafe override fsResult DoSerialize(UnityEngine.Vector2Int model, Dictionary<string, fsData> serialized)
		{
			int num = ((UnityEngine.Vector2Int*)((nint)(&model)))->x;
			TraceRt.ViewEnter((60045189));
			((fsBaseConverter)(this)).SerializeMember<int>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("x"), (num));
			TraceRt.ViewExit();
			int num2 = ((UnityEngine.Vector2Int*)((nint)(&model)))->y;
			TraceRt.ViewEnter((ExprUtility.Add((-953488653), (1069309885))));
			((fsBaseConverter)(this)).SerializeMember<int>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("y"), (num2));
			TraceRt.ViewExit();
			return fsResult.Success;
		}

		protected unsafe override fsResult DoDeserialize(Dictionary<string, fsData> data, ref UnityEngine.Vector2Int model)
		{
			int num = ((UnityEngine.Vector2Int*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref model)))->x;
			((fsBaseConverter)(this)).DeserializeMember<int>((Dictionary<string, fsData>)(data), (System.Type)(null), (string)("x"), out *(int*)((UIntPtr)(&num)));
			((UnityEngine.Vector2Int*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref model)))->x = (num);
			int num2 = ((UnityEngine.Vector2Int*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref model)))->y;
			((fsBaseConverter)(this)).DeserializeMember<int>((Dictionary<string, fsData>)(data), (System.Type)(null), (string)("y"), out *(int*)((UIntPtr)(&num2)));
			((UnityEngine.Vector2Int*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref model)))->y = (num2);
			return fsResult.Success;
		}

		public override object CreateInstance(fsData data, System.Type storageType)
		{
			return default(UnityEngine.Vector2Int);
		}
	}
}
