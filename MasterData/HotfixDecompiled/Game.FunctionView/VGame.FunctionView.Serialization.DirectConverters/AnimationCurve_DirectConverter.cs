namespace VGame.FunctionView.Serialization.DirectConverters
{
	public class AnimationCurve_DirectConverter : fsDirectConverter<AnimationCurve>
	{
		protected override fsResult DoSerialize(AnimationCurve model, Dictionary<string, fsData> serialized)
		{
			fsResult success = fsResult.Success;
			Keyframe[] array = ((AnimationCurve)(model)).keys;
			TraceRt.ViewEnter((442507999));
			fsResult fsResult2 = ((fsBaseConverter)(this)).SerializeMember<Keyframe[]>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("keys"), (array));
			TraceRt.ViewExit();
			fsResult fsResult3 = (success) + (fsResult2);
			WrapMode wrapMode = ((AnimationCurve)(model)).preWrapMode;
			TraceRt.ViewEnter((279789666));
			fsResult fsResult4 = ((fsBaseConverter)(this)).SerializeMember<WrapMode>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("preWrapMode"), (WrapMode)((int)wrapMode));
			TraceRt.ViewExit();
			fsResult fsResult5 = (fsResult3) + (fsResult4);
			WrapMode wrapMode2 = ((AnimationCurve)(model)).postWrapMode;
			TraceRt.ViewEnter((330927849));
			fsResult fsResult6 = ((fsBaseConverter)(this)).SerializeMember<WrapMode>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("postWrapMode"), (WrapMode)((int)wrapMode2));
			TraceRt.ViewExit();
			return (fsResult5) + (fsResult6);
		}

		protected unsafe override fsResult DoDeserialize(Dictionary<string, fsData> data, ref AnimationCurve model)
		{
			fsResult success = fsResult.Success;
			Keyframe[] array = ((AnimationCurve)(model)).keys;
			fsResult fsResult2 = (success) + (((fsBaseConverter)(this)).DeserializeMember<Keyframe[]>((Dictionary<string, fsData>)(data), (System.Type)(null), (string)("keys"), out *(Keyframe[]*)((UIntPtr)(&array))));
			((AnimationCurve)(model)).keys = (array);
			WrapMode wrapMode = ((AnimationCurve)(model)).preWrapMode;
			fsResult fsResult3 = (fsResult2) + (((fsBaseConverter)(this)).DeserializeMember<WrapMode>((Dictionary<string, fsData>)(data), (System.Type)(null), (string)("preWrapMode"), out *(WrapMode*)((UIntPtr)(&wrapMode))));
			((AnimationCurve)(model)).preWrapMode = (WrapMode)((int)wrapMode);
			WrapMode wrapMode2 = ((AnimationCurve)(model)).postWrapMode;
			fsResult result = (fsResult3) + (((fsBaseConverter)(this)).DeserializeMember<WrapMode>((Dictionary<string, fsData>)(data), (System.Type)(null), (string)("postWrapMode"), out *(WrapMode*)((UIntPtr)(&wrapMode2))));
			((AnimationCurve)(model)).postWrapMode = (WrapMode)((int)wrapMode2);
			return result;
		}

		public override object CreateInstance(fsData data, System.Type storageType)
		{
			return new AnimationCurve();
		}
	}
}
