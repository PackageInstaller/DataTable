namespace StoryFlowSys
{
	public class SliderSuffixAttribute : PropertyAttribute
	{
		public enum SuffixMode
		{
			FromMinToMax,
			FromMaxToMin
		}

		public float MinValue { get; private set; }

		public float MaxValue { get; private set; }

		public string Suffix { get; private set; }

		public SuffixMode Mode { get; private set; }

		public SliderSuffixAttribute(float minValue, float maxValue, SuffixMode mode = SuffixMode.FromMinToMax, string suffix = "")
		{
			((SliderSuffixAttribute)(this)).MinValue = (minValue);
			((SliderSuffixAttribute)(this)).MaxValue = (maxValue);
			((SliderSuffixAttribute)(this)).Mode = (SliderSuffixAttribute.SuffixMode)((int)mode);
			((SliderSuffixAttribute)(this)).Suffix = (string)(suffix);
		}
	}
}
