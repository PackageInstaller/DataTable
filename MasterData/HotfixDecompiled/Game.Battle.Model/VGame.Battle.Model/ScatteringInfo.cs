namespace VGame.Battle.Model
{
	public class ScatteringInfo
	{
		[fsSerializeAs("id")]
		[MemoryPackOrder(-10)]
		public int id;

		[fsSerializeAs("pos")]
		[MemoryPackOrder(-9)]
		public TSVector pos;

		[fsSerializeAs("hidden")]
		[MemoryPackOrder(-8)]
		public bool hidden;

		[fsSerializeAs("rot")]
		[MemoryPackOrder(-7)]
		public TSQuaternion rotation = TSQuaternion.identity;

		public TSVector forward => (rotation) * (TSVector.forward);
	}
}
