namespace MagicaCloth2
{
	[Serializable]
	public struct ExBitFlag16(ushort initialValue = 0)
	{
		public ushort Value = initialValue;

		public void Clear()
		{
			Value = 0;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void SetFlag(ushort flag, bool sw)
		{
			if (sw)
			{
				Value |= flag;
			}
			else
			{
				Value &= (ushort)(~flag);
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool IsSet(ushort flag)
		{
			return (Value & flag) != 0;
		}
	}
}
