namespace VGame.Battle.Model
{
	public struct ModifierHandle(int nid, int part, int id, int version)
	{
		public ushort NumericId = (ushort)nid;

		public byte Part = (byte)part;

		public int Id = id;

		public int Version = version;

		public bool IsValid
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return (uint)NumericId > (uint)(0);
					case 0:
						return (byte)(0) != 0;
					}
					num = ((Id == 0) ? 0 : 2);
				}
			}
		}
	}
}
