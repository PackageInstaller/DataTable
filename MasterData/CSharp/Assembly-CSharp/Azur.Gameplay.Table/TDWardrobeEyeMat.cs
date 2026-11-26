using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDWardrobeEyeMat
{
	private const string StockingFolder = "Assets/Arts/Character/Common/Texture/Eye/";

	public int rowOffset;

	public int id => TDBaseTable<TDWardrobeEyeMatTable, TDWardrobeEyeMat, int>.GetInstance().GetInt(rowOffset, 0);

	public string baseMapCfg => TDBaseTable<TDWardrobeEyeMatTable, TDWardrobeEyeMat, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString baseMapCfgVStr => TDBaseTable<TDWardrobeEyeMatTable, TDWardrobeEyeMat, int>.GetInstance().GetVString(rowOffset, 1);

	public string denierCfg => TDBaseTable<TDWardrobeEyeMatTable, TDWardrobeEyeMat, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString denierCfgVStr => TDBaseTable<TDWardrobeEyeMatTable, TDWardrobeEyeMat, int>.GetInstance().GetVString(rowOffset, 2);

	public float eyeMin => TDBaseTable<TDWardrobeEyeMatTable, TDWardrobeEyeMat, int>.GetInstance().GetFloat(rowOffset, 3);

	public float eyeMax => TDBaseTable<TDWardrobeEyeMatTable, TDWardrobeEyeMat, int>.GetInstance().GetFloat(rowOffset, 4);

	public string color5 => TDBaseTable<TDWardrobeEyeMatTable, TDWardrobeEyeMat, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString color5VStr => TDBaseTable<TDWardrobeEyeMatTable, TDWardrobeEyeMat, int>.GetInstance().GetVString(rowOffset, 5);

	public string GetTexturePath(string textureCfg)
	{
		return "Assets/Arts/Character/Common/Texture/Eye/" + textureCfg + ".tga";
	}

	public static bool operator ==(TDWardrobeEyeMat left, TDWardrobeEyeMat right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWardrobeEyeMat left, TDWardrobeEyeMat right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWardrobeEyeMat? left, TDWardrobeEyeMat? right)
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

	public static bool operator !=(TDWardrobeEyeMat? left, TDWardrobeEyeMat? right)
	{
		return !(left == right);
	}
}
