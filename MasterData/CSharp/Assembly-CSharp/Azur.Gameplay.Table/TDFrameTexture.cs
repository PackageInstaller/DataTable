using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDFrameTexture
{
	public int rowOffset;

	public int id => TDBaseTable<TDFrameTextureTable, TDFrameTexture, int>.GetInstance().GetInt(rowOffset, 0);

	public string[] frameImage => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDFrameTextureTable, TDFrameTexture, int>.GetInstance().GetVString(rowOffset, 1));

	public int column => TDBaseTable<TDFrameTextureTable, TDFrameTexture, int>.GetInstance().GetInt(rowOffset, 2);

	public int row => TDBaseTable<TDFrameTextureTable, TDFrameTexture, int>.GetInstance().GetInt(rowOffset, 3);

	public int frameNum => TDBaseTable<TDFrameTextureTable, TDFrameTexture, int>.GetInstance().GetInt(rowOffset, 4);

	public int fps => TDBaseTable<TDFrameTextureTable, TDFrameTexture, int>.GetInstance().GetInt(rowOffset, 5);

	public static bool operator ==(TDFrameTexture left, TDFrameTexture right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDFrameTexture left, TDFrameTexture right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDFrameTexture? left, TDFrameTexture? right)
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

	public static bool operator !=(TDFrameTexture? left, TDFrameTexture? right)
	{
		return !(left == right);
	}
}
