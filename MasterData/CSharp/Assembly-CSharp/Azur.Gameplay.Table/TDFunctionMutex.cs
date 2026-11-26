using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDFunctionMutex
{
	public int rowOffset;

	public int id => TDBaseTable<TDFunctionMutexTable, TDFunctionMutex, int>.GetInstance().GetInt(rowOffset, 0);

	public int groupId => TDBaseTable<TDFunctionMutexTable, TDFunctionMutex, int>.GetInstance().GetInt(rowOffset, 1);

	public string blockedTipKey => TDBaseTable<TDFunctionMutexTable, TDFunctionMutex, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString blockedTipKeyVStr => TDBaseTable<TDFunctionMutexTable, TDFunctionMutex, int>.GetInstance().GetVString(rowOffset, 2);

	public static bool operator ==(TDFunctionMutex left, TDFunctionMutex right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDFunctionMutex left, TDFunctionMutex right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDFunctionMutex? left, TDFunctionMutex? right)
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

	public static bool operator !=(TDFunctionMutex? left, TDFunctionMutex? right)
	{
		return !(left == right);
	}
}
