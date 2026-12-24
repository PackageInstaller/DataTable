namespace VGame.FunctionView.Serialization.DirectConverters
{
	public class Vector2_DirectConverter : fsDirectConverter<Vector2>
	{
		protected override fsResult DoSerialize(Vector2 model, Dictionary<string, fsData> serialized)
		{
			float x = model.x;
			TraceRt.ViewEnter((146883487));
			((fsBaseConverter)(this)).SerializeMember<float>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("x"), (x));
			TraceRt.ViewExit();
			float y = model.y;
			TraceRt.ViewEnter((474331426));
			((fsBaseConverter)(this)).SerializeMember<float>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("y"), (y));
			TraceRt.ViewExit();
			return fsResult.Success;
		}

		protected unsafe override fsResult DoDeserialize(Dictionary<string, fsData> data, ref Vector2 model)
		{
			float x = model.x;
			((fsBaseConverter)(this)).DeserializeMember<float>((Dictionary<string, fsData>)(data), (System.Type)(null), (string)("x"), out *(float*)((UIntPtr)(&x)));
			model.x = x;
			float y = model.y;
			((fsBaseConverter)(this)).DeserializeMember<float>((Dictionary<string, fsData>)(data), (System.Type)(null), (string)("y"), out *(float*)((UIntPtr)(&y)));
			model.y = y;
			return fsResult.Success;
		}

		public override object CreateInstance(fsData data, System.Type storageType)
		{
			return default(Vector2);
		}
	}
}
