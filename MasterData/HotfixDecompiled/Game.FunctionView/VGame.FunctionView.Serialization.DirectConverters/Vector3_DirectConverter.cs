namespace VGame.FunctionView.Serialization.DirectConverters
{
	public class Vector3_DirectConverter : fsDirectConverter<Vector3>
	{
		protected override fsResult DoSerialize(Vector3 model, Dictionary<string, fsData> serialized)
		{
			float x = model.x;
			TraceRt.ViewEnter((297027593));
			((fsBaseConverter)(this)).SerializeMember<float>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("x"), (x));
			TraceRt.ViewExit();
			float y = model.y;
			TraceRt.ViewEnter((ExprUtility.Xor((-2121815689), (-1966996509))));
			((fsBaseConverter)(this)).SerializeMember<float>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("y"), (y));
			TraceRt.ViewExit();
			float z = model.z;
			TraceRt.ViewEnter((35964203));
			((fsBaseConverter)(this)).SerializeMember<float>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("z"), (z));
			TraceRt.ViewExit();
			return fsResult.Success;
		}

		protected unsafe override fsResult DoDeserialize(Dictionary<string, fsData> data, ref Vector3 model)
		{
			float x = model.x;
			((fsBaseConverter)(this)).DeserializeMember<float>((Dictionary<string, fsData>)(data), (System.Type)(null), (string)("x"), out *(float*)((UIntPtr)(&x)));
			model.x = x;
			float y = model.y;
			((fsBaseConverter)(this)).DeserializeMember<float>((Dictionary<string, fsData>)(data), (System.Type)(null), (string)("y"), out *(float*)((UIntPtr)(&y)));
			model.y = y;
			float z = model.z;
			((fsBaseConverter)(this)).DeserializeMember<float>((Dictionary<string, fsData>)(data), (System.Type)(null), (string)("z"), out *(float*)((UIntPtr)(&z)));
			model.z = z;
			return fsResult.Success;
		}

		public override object CreateInstance(fsData data, System.Type storageType)
		{
			return default(Vector3);
		}
	}
}
