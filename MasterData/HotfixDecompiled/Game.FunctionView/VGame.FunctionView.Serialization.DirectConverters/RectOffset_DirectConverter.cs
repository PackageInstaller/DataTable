namespace VGame.FunctionView.Serialization.DirectConverters
{
	public class RectOffset_DirectConverter : fsDirectConverter<RectOffset>
	{
		protected override fsResult DoSerialize(RectOffset model, Dictionary<string, fsData> serialized)
		{
			fsResult success = fsResult.Success;
			int num = ((RectOffset)(model)).bottom;
			TraceRt.ViewEnter((104593847));
			fsResult fsResult2 = ((fsBaseConverter)(this)).SerializeMember<int>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("bottom"), (num));
			TraceRt.ViewExit();
			fsResult fsResult3 = (success) + (fsResult2);
			int num2 = ((RectOffset)(model)).left;
			TraceRt.ViewEnter((254420538));
			fsResult fsResult4 = ((fsBaseConverter)(this)).SerializeMember<int>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("left"), (num2));
			TraceRt.ViewExit();
			fsResult fsResult5 = (fsResult3) + (fsResult4);
			int num3 = ((RectOffset)(model)).right;
			TraceRt.ViewEnter((ExprUtility.Multiply((280650699), (2086004579))));
			fsResult fsResult6 = ((fsBaseConverter)(this)).SerializeMember<int>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("right"), (num3));
			TraceRt.ViewExit();
			fsResult fsResult7 = (fsResult5) + (fsResult6);
			int num4 = ((RectOffset)(model)).top;
			TraceRt.ViewEnter((425583564));
			fsResult fsResult8 = ((fsBaseConverter)(this)).SerializeMember<int>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("top"), (num4));
			TraceRt.ViewExit();
			return (fsResult7) + (fsResult8);
		}

		protected unsafe override fsResult DoDeserialize(Dictionary<string, fsData> data, ref RectOffset model)
		{
			fsResult success = fsResult.Success;
			int num = ((RectOffset)(model)).bottom;
			fsResult fsResult2 = (success) + (((fsBaseConverter)(this)).DeserializeMember<int>((Dictionary<string, fsData>)(data), (System.Type)(null), (string)("bottom"), out *(int*)((UIntPtr)(&num))));
			((RectOffset)(model)).bottom = (num);
			int num2 = ((RectOffset)(model)).left;
			fsResult fsResult3 = (fsResult2) + (((fsBaseConverter)(this)).DeserializeMember<int>((Dictionary<string, fsData>)(data), (System.Type)(null), (string)("left"), out *(int*)((UIntPtr)(&num2))));
			((RectOffset)(model)).left = (num2);
			int num3 = ((RectOffset)(model)).right;
			fsResult fsResult4 = (fsResult3) + (((fsBaseConverter)(this)).DeserializeMember<int>((Dictionary<string, fsData>)(data), (System.Type)(null), (string)("right"), out *(int*)((UIntPtr)(&num3))));
			((RectOffset)(model)).right = (num3);
			int num4 = ((RectOffset)(model)).top;
			fsResult result = (fsResult4) + (((fsBaseConverter)(this)).DeserializeMember<int>((Dictionary<string, fsData>)(data), (System.Type)(null), (string)("top"), out *(int*)((UIntPtr)(&num4))));
			((RectOffset)(model)).top = (num4);
			return result;
		}

		public override object CreateInstance(fsData data, System.Type storageType)
		{
			return new RectOffset();
		}
	}
}
