namespace VGame.FunctionView.Serialization.DirectConverters
{
	public class Gradient_DirectConverter : fsDirectConverter<Gradient>
	{
		protected override fsResult DoSerialize(Gradient model, Dictionary<string, fsData> serialized)
		{
			fsResult success = fsResult.Success;
			GradientAlphaKey[] array = ((Gradient)(model)).alphaKeys;
			TraceRt.ViewEnter((161832239));
			fsResult fsResult2 = ((fsBaseConverter)(this)).SerializeMember<GradientAlphaKey[]>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("alphaKeys"), (array));
			TraceRt.ViewExit();
			fsResult fsResult3 = (success) + (fsResult2);
			GradientColorKey[] array2 = ((Gradient)(model)).colorKeys;
			TraceRt.ViewEnter((ExprUtility.Add((541111397), (-282276467))));
			fsResult fsResult4 = ((fsBaseConverter)(this)).SerializeMember<GradientColorKey[]>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("colorKeys"), (array2));
			TraceRt.ViewExit();
			return (fsResult3) + (fsResult4);
		}

		protected unsafe override fsResult DoDeserialize(Dictionary<string, fsData> data, ref Gradient model)
		{
			fsResult success = fsResult.Success;
			GradientAlphaKey[] array = ((Gradient)(model)).alphaKeys;
			fsResult fsResult2 = (success) + (((fsBaseConverter)(this)).DeserializeMember<GradientAlphaKey[]>((Dictionary<string, fsData>)(data), (System.Type)(null), (string)("alphaKeys"), out *(GradientAlphaKey[]*)((UIntPtr)(&array))));
			((Gradient)(model)).alphaKeys = (array);
			GradientColorKey[] array2 = ((Gradient)(model)).colorKeys;
			fsResult result = (fsResult2) + (((fsBaseConverter)(this)).DeserializeMember<GradientColorKey[]>((Dictionary<string, fsData>)(data), (System.Type)(null), (string)("colorKeys"), out *(GradientColorKey[]*)((UIntPtr)(&array2))));
			((Gradient)(model)).colorKeys = (array2);
			return result;
		}

		public override object CreateInstance(fsData data, System.Type storageType)
		{
			return new Gradient();
		}
	}
}
