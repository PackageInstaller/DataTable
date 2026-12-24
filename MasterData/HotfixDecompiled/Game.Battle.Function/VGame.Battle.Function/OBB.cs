namespace VGame.Battle.Function
{
	public struct OBB
	{
		public TSVector pos;

		public TSVector size;

		public TSQuaternion rot;

		public TSVector XAxis => (rot) * (TSVector.right);

		public TSVector YAxis => (rot) * (TSVector.up);

		public TSVector ZAxis => (rot) * (TSVector.forward);

		public TSVector Half_size => (size) / ((2));

		public static OBB Create(TSVector pos, TSQuaternion rotation, TSVector size)
		{
			return new OBB
			{
				rot = rotation,
				pos = pos,
				size = size
			};
		}
	}
}
