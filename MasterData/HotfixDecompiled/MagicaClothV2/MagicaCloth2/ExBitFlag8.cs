namespace MagicaCloth2
{
	[Serializable]
	public struct ExBitFlag8(byte initialValue = 0)
	{
		public byte Value = initialValue;

		[MethodImpl((MethodImplOptions)256)]
		public void Clear()
		{
			Value = 0;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void SetFlag(byte flag, bool sw)
		{
			if (sw)
			{
				Value |= flag;
			}
			else
			{
				Value &= (byte)(~flag);
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool IsSet(byte flag)
		{
			return (Value & flag) != 0;
		}
	}
}
