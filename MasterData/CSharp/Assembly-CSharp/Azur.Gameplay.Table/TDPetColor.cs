using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using UnityEngine;

namespace Azur.Gameplay.Table;

public struct TDPetColor
{
	public int rowOffset;

	public int id => TDBaseTable<TDPetColorTable, TDPetColor, int>.GetInstance().GetInt(rowOffset, 0);

	public int starcolorId => TDBaseTable<TDPetColorTable, TDPetColor, int>.GetInstance().GetInt(rowOffset, 1);

	public string[] configId => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDPetColorTable, TDPetColor, int>.GetInstance().GetVString(rowOffset, 2));

	public List<float> colorRgb1 => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDPetColorTable, TDPetColor, int>.GetInstance().GetVString(rowOffset, 3));

	public List<float> colorRgb2 => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDPetColorTable, TDPetColor, int>.GetInstance().GetVString(rowOffset, 4));

	public List<float> colorHsv => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDPetColorTable, TDPetColor, int>.GetInstance().GetVString(rowOffset, 5));

	public List<float> flowHsv => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDPetColorTable, TDPetColor, int>.GetInstance().GetVString(rowOffset, 6));

	public List<float> tintColor => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDPetColorTable, TDPetColor, int>.GetInstance().GetVString(rowOffset, 7));

	public float tintRange => TDBaseTable<TDPetColorTable, TDPetColor, int>.GetInstance().GetFloat(rowOffset, 8);

	public float rimPower => TDBaseTable<TDPetColorTable, TDPetColor, int>.GetInstance().GetFloat(rowOffset, 9);

	public Color GetRgb1Color()
	{
		return new Color(ConvertToHDRColorFolat(colorRgb1.get_Item(0), colorRgb1.get_Item(4)), ConvertToHDRColorFolat(colorRgb1.get_Item(1), colorRgb1.get_Item(4)), ConvertToHDRColorFolat(colorRgb1.get_Item(2), colorRgb1.get_Item(4)), colorRgb1.get_Item(3));
	}

	public Color GetRgb2Color()
	{
		return new Color(ConvertToHDRColorFolat(colorRgb2.get_Item(0), colorRgb2.get_Item(4)), ConvertToHDRColorFolat(colorRgb2.get_Item(1), colorRgb2.get_Item(4)), ConvertToHDRColorFolat(colorRgb2.get_Item(2), colorRgb2.get_Item(4)), colorRgb2.get_Item(3));
	}

	public Color GetFlowColor()
	{
		return new Color(ConvertToHDRColorFolat(flowHsv.get_Item(0), flowHsv.get_Item(4)), ConvertToHDRColorFolat(flowHsv.get_Item(1), flowHsv.get_Item(4)), ConvertToHDRColorFolat(flowHsv.get_Item(2), flowHsv.get_Item(4)), flowHsv.get_Item(3));
	}

	public Color GetTintColor()
	{
		return new Color(ConvertToHDRColorFolat(tintColor.get_Item(0), tintColor.get_Item(4)), ConvertToHDRColorFolat(tintColor.get_Item(1), tintColor.get_Item(4)), ConvertToHDRColorFolat(tintColor.get_Item(2), tintColor.get_Item(4)), tintColor.get_Item(3));
	}

	private float ConvertToHDRColorFolat(float c, float hdrIntensity)
	{
		float num = Mathf.Pow(2f, hdrIntensity);
		return c / 255f * num;
	}

	public static bool operator ==(TDPetColor left, TDPetColor right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPetColor left, TDPetColor right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPetColor? left, TDPetColor? right)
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

	public static bool operator !=(TDPetColor? left, TDPetColor? right)
	{
		return !(left == right);
	}
}
