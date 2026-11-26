using System.Globalization;
using Azur.Core.Collection;
using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDPurchaseSdk
{
	public int rowOffset;

	public int id => TDBaseTable<TDPurchaseSdkTable, TDPurchaseSdk, int>.GetInstance().GetInt(rowOffset, 0);

	public string itemId => TDBaseTable<TDPurchaseSdkTable, TDPurchaseSdk, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString itemIdVStr => TDBaseTable<TDPurchaseSdkTable, TDPurchaseSdk, int>.GetInstance().GetVString(rowOffset, 1);

	public string repeatPurchase => TDBaseTable<TDPurchaseSdkTable, TDPurchaseSdk, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString repeatPurchaseVStr => TDBaseTable<TDPurchaseSdkTable, TDPurchaseSdk, int>.GetInstance().GetVString(rowOffset, 2);

	public int GetRepeatPurchaseTiedDiamondNum()
	{
		string text = repeatPurchase;
		if (string.IsNullOrEmpty(text))
		{
			return 0;
		}
		int num = 901;
		SpanSplitEnumerator spanSplitEnumerator = text.SplitSpan('|');
		while (spanSplitEnumerator.MoveNext())
		{
			SpanSplitEnumerator spanSplitEnumerator2 = spanSplitEnumerator.Current.SplitSpan('#');
			for (int i = 0; spanSplitEnumerator2.MoveNext(); i++)
			{
				switch (i)
				{
				case 1:
				{
					int.TryParse(spanSplitEnumerator2.Current, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result2);
					if (result2 == num)
					{
						continue;
					}
					break;
				}
				case 2:
				{
					int.TryParse(spanSplitEnumerator2.Current, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result);
					return result;
				}
				default:
					continue;
				}
				break;
			}
		}
		return 0;
	}

	public static bool operator ==(TDPurchaseSdk left, TDPurchaseSdk right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPurchaseSdk left, TDPurchaseSdk right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPurchaseSdk? left, TDPurchaseSdk? right)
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

	public static bool operator !=(TDPurchaseSdk? left, TDPurchaseSdk? right)
	{
		return !(left == right);
	}
}
