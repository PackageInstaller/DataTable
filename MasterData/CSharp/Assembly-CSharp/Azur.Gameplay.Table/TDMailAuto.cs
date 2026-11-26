namespace Azur.Gameplay.Table;

public struct TDMailAuto
{
	public int rowOffset;

	public int id => TDBaseTable<TDMailAutoTable, TDMailAuto, int>.GetInstance().GetInt(rowOffset, 0);

	public int mailId => TDBaseTable<TDMailAutoTable, TDMailAuto, int>.GetInstance().GetInt(rowOffset, 1);

	public static bool operator ==(TDMailAuto left, TDMailAuto right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDMailAuto left, TDMailAuto right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDMailAuto? left, TDMailAuto? right)
	{
		if (left.HasValue ^ right.HasValue)
		{
			if (!left.HasValue)
			{
				return right.Value.rowOffset == 0;
			}
			return left.Value.rowOffset == 0;
		}
		return left.GetValueOrDefault() == right.GetValueOrDefault();
	}

	public static bool operator !=(TDMailAuto? left, TDMailAuto? right)
	{
		return !(left == right);
	}
}
