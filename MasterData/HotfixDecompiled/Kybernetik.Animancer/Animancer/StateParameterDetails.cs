namespace Animancer
{
	public struct StateParameterDetails
	{
		public string label;

		public string name;

		public AnimatorControllerParameterType type;

		public object value;

		public const string NoBinding = "NoBinding";

		public bool SupportsBinding => (object)name != "NoBinding";

		public StateParameterDetails(string label, string name, AnimatorControllerParameterType type, object value)
		{
			this.label = label;
			this.name = name;
			this.type = type;
			this.value = value;
		}

		public StateParameterDetails(string label, AnimatorControllerParameterType type, object value)
			: this(label, "NoBinding", type, value)
		{
		}
	}
}
