namespace VGame.AutoTest
{
	[Serializable]
	public class ObservationSpec
	{
		[JsonProperty("k")]
		public string Kind;

		[JsonProperty("id")]
		public string Id;

		[JsonProperty("op")]
		public string Op;

		[JsonProperty("v")]
		public string Value;

		[JsonProperty("w")]
		public int Weight;

		public const string KIND_EVENT = "evt";

		public const string KIND_NODE = "node";

		public const string KIND_TEXT = "text";

		public const string KIND_COUNT = "count";

		public const string KIND_SCENE = "scene";

		public const string KIND_UI = "ui";

		public const string OP_FIRED = "fired";

		public const string OP_APPEAR = "appear";

		public const string OP_DISAPPEAR = "disappear";

		public const string OP_CHANGED = "changed";

		public const string OP_EQ = "eq";

		public const string OP_DELTA = "delta";

		public const int WEIGHT_EVENT = 3;

		public const int WEIGHT_NODE = 2;

		public const int WEIGHT_CONTENT = 1;

		public const int WEIGHT_GLOBAL_UI = 0;
	}
}
