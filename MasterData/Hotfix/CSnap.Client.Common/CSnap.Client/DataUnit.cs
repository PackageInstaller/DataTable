namespace CSnap.Client;

public struct DataUnit(DataUnit.Unit unit, double value, long rawValue)
{
	public struct Unit
	{
		public long binary { get; private set; }

		public string binaryUnit { get; private set; }

		public Unit(long binary, string binaryUnit)
		{
			this.binary = binary;
			this.binaryUnit = binaryUnit;
		}

		public DataUnit Convert(long data)
		{
			double value = (double)data / (double)binary;
			return new DataUnit(this, value, data);
		}
	}

	public double value = value;

	public long rawValue = rawValue;

	public Unit unit = unit;

	public static Unit B = new Unit(1L, "B");

	public static Unit KB = new Unit(B.binary * 1024, "KB");

	public static Unit MB = new Unit(KB.binary * 1024, "MB");

	public static Unit GB = new Unit(MB.binary * 1024, "GB");

	public static Unit TB = new Unit(GB.binary * 1024, "TB");

	public static Unit PB = new Unit(TB.binary * 1024, "PB");

	private static Unit[] Units = new Unit[5] { KB, MB, GB, TB, PB };

	public override string ToString()
	{
		return value.ToString("f2") + unit.binaryUnit;
	}

	public static DataUnit Match(long data)
	{
		for (int num = Units.Length - 1; num >= 0; num--)
		{
			Unit unit = Units[num];
			if (data >= unit.binary)
			{
				return unit.Convert(data);
			}
		}
		return B.Convert(data);
	}
}
