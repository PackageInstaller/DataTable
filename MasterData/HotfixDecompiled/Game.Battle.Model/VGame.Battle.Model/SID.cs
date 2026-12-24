namespace VGame.Battle.Model
{
	[StructLayout(LayoutKind.Explicit)]
	public struct SID
	{
		[FieldOffset(0)]
		public ushort sid;

		public ushort GameId
		{
			get
			{
				return (ushort)(sid & ExprUtility.Multiply((-405688039), (-1390410537)));
			}
			set
			{
				sid = (ushort)ExprUtility.Or((sid & (57344)), (value & ExprUtility.Multiply((-405688039), (-1390410537))));
			}
		}

		public ushort RoleIndex
		{
			get
			{
				return (ushort)((sid >> 13) & 7);
			}
			set
			{
				sid = (ushort)(ExprUtility.And((sid), (8191)) | ((value & 7) << 13));
			}
		}

		public static implicit operator SID(ushort value)
		{
			return new SID(value);
		}

		public static implicit operator SID(uint value)
		{
			return new SID((ushort)value);
		}

		public SID(ushort sid)
		{
			this.sid = sid;
		}
	}
}
