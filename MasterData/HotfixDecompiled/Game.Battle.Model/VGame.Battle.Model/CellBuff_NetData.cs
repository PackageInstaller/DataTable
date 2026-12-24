namespace VGame.Battle.Model
{
	public struct CellBuff_NetData(CellBuff _data)
	{
		[MemoryPackOrder(0)]
		[fsSerializeAs("pos")]
		public Vector2_Int pos = _data.pos;

		[MemoryPackOrder(1)]
		[fsSerializeAs("buff")]
		public int buff = (int)_data.buff;
	}
}
