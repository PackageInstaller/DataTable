namespace VGame.FunctionView.Serialization.DirectConverters
{
	public class Vector4_DirectConverter : fsDirectConverter<Vector4>
	{
		protected override fsResult DoSerialize(Vector4 model, Dictionary<string, fsData> serialized)
		{
			float x = model.x;
			TraceRt.ViewEnter((300953271));
			((fsBaseConverter)(this)).SerializeMember<float>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("x"), (x));
			TraceRt.ViewExit();
			float y = model.y;
			TraceRt.ViewEnter((450779962));
			((fsBaseConverter)(this)).SerializeMember<float>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("y"), (y));
			TraceRt.ViewExit();
			float z = model.z;
			TraceRt.ViewEnter((413013005));
			((fsBaseConverter)(this)).SerializeMember<float>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("z"), (z));
			TraceRt.ViewExit();
			float w = model.w;
			TraceRt.ViewEnter((204993944));
			((fsBaseConverter)(this)).SerializeMember<float>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("w"), (w));
			TraceRt.ViewExit();
			return fsResult.Success;
		}

		protected unsafe override fsResult DoDeserialize(Dictionary<string, fsData> data, ref Vector4 model)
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
			float w = model.w;
			((fsBaseConverter)(this)).DeserializeMember<float>((Dictionary<string, fsData>)(data), (System.Type)(null), (string)("w"), out *(float*)((UIntPtr)(&w)));
			model.w = w;
			return fsResult.Success;
		}

		public override object CreateInstance(fsData data, System.Type storageType)
		{
			return default(Vector4);
		}
	}
}
