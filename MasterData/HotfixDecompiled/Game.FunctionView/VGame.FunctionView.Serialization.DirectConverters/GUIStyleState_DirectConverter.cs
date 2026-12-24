namespace VGame.FunctionView.Serialization.DirectConverters
{
	public class GUIStyleState_DirectConverter : fsDirectConverter<GUIStyleState>
	{
		protected override fsResult DoSerialize(GUIStyleState model, Dictionary<string, fsData> serialized)
		{
			fsResult success = fsResult.Success;
			Texture2D texture2D = ((GUIStyleState)(model)).background;
			TraceRt.ViewEnter((370851397));
			fsResult fsResult2 = ((fsBaseConverter)(this)).SerializeMember<Texture2D>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("background"), (Texture2D)(texture2D));
			TraceRt.ViewExit();
			fsResult fsResult3 = (success) + (fsResult2);
			Color color = ((GUIStyleState)(model)).textColor;
			TraceRt.ViewEnter((484263536));
			fsResult fsResult4 = ((fsBaseConverter)(this)).SerializeMember<Color>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("textColor"), (color));
			TraceRt.ViewExit();
			return (fsResult3) + (fsResult4);
		}

		protected unsafe override fsResult DoDeserialize(Dictionary<string, fsData> data, ref GUIStyleState model)
		{
			fsResult success = fsResult.Success;
			Texture2D texture2D = ((GUIStyleState)(model)).background;
			fsResult fsResult2 = (success) + (((fsBaseConverter)(this)).DeserializeMember<Texture2D>((Dictionary<string, fsData>)(data), (System.Type)(null), (string)("background"), out *(Texture2D*)((UIntPtr)(&texture2D))));
			((GUIStyleState)(model)).background = (Texture2D)(texture2D);
			Color color = ((GUIStyleState)(model)).textColor;
			fsResult result = (fsResult2) + (((fsBaseConverter)(this)).DeserializeMember<Color>((Dictionary<string, fsData>)(data), (System.Type)(null), (string)("textColor"), out *(Color*)((UIntPtr)(&color))));
			((GUIStyleState)(model)).textColor = (color);
			return result;
		}

		public override object CreateInstance(fsData data, System.Type storageType)
		{
			return new GUIStyleState();
		}
	}
}
