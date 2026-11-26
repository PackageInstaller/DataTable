using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDWorldSceneLayer
{
	public int rowOffset;

	public int id => TDBaseTable<TDWorldSceneLayerTable, TDWorldSceneLayer, int>.GetInstance().GetInt(rowOffset, 0);

	public int cityId => TDBaseTable<TDWorldSceneLayerTable, TDWorldSceneLayer, int>.GetInstance().GetInt(rowOffset, 1);

	public string sceneLayer => TDBaseTable<TDWorldSceneLayerTable, TDWorldSceneLayer, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString sceneLayerVStr => TDBaseTable<TDWorldSceneLayerTable, TDWorldSceneLayer, int>.GetInstance().GetVString(rowOffset, 2);

	public string appearCond => TDBaseTable<TDWorldSceneLayerTable, TDWorldSceneLayer, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString appearCondVStr => TDBaseTable<TDWorldSceneLayerTable, TDWorldSceneLayer, int>.GetInstance().GetVString(rowOffset, 3);

	public string disappearCond => TDBaseTable<TDWorldSceneLayerTable, TDWorldSceneLayer, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString disappearCondVStr => TDBaseTable<TDWorldSceneLayerTable, TDWorldSceneLayer, int>.GetInstance().GetVString(rowOffset, 4);

	public static bool operator ==(TDWorldSceneLayer left, TDWorldSceneLayer right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWorldSceneLayer left, TDWorldSceneLayer right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWorldSceneLayer? left, TDWorldSceneLayer? right)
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

	public static bool operator !=(TDWorldSceneLayer? left, TDWorldSceneLayer? right)
	{
		return !(left == right);
	}
}
