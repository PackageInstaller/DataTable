using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Unity.Mathematics;

namespace Azur.Gameplay.Table;

public struct TDDungeonEntrustArea
{
	private Dictionary<int, string> m_entranceImgDic;

	public int rowOffset;

	public int id => TDBaseTable<TDDungeonEntrustAreaTable, TDDungeonEntrustArea, int>.GetInstance().GetInt(rowOffset, 0);

	public List<int> areascope => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDDungeonEntrustAreaTable, TDDungeonEntrustArea, int>.GetInstance().GetVString(rowOffset, 1));

	public string[] uiperform => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDDungeonEntrustAreaTable, TDDungeonEntrustArea, int>.GetInstance().GetVString(rowOffset, 2));

	public int heroid => TDBaseTable<TDDungeonEntrustAreaTable, TDDungeonEntrustArea, int>.GetInstance().GetInt(rowOffset, 3);

	public string shoptimeline => TDBaseTable<TDDungeonEntrustAreaTable, TDDungeonEntrustArea, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString shoptimelineVStr => TDBaseTable<TDDungeonEntrustAreaTable, TDDungeonEntrustArea, int>.GetInstance().GetVString(rowOffset, 4);

	public string timelinegather => TDBaseTable<TDDungeonEntrustAreaTable, TDDungeonEntrustArea, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString timelinegatherVStr => TDBaseTable<TDDungeonEntrustAreaTable, TDDungeonEntrustArea, int>.GetInstance().GetVString(rowOffset, 5);

	public string[] shopUibackground => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDDungeonEntrustAreaTable, TDDungeonEntrustArea, int>.GetInstance().GetVString(rowOffset, 6));

	public List<float> shopTimelinePos => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDDungeonEntrustAreaTable, TDDungeonEntrustArea, int>.GetInstance().GetVString(rowOffset, 7));

	public List<float> shopTimelineRot => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDDungeonEntrustAreaTable, TDDungeonEntrustArea, int>.GetInstance().GetVString(rowOffset, 8));

	public List<float> shopCharacterPos => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDDungeonEntrustAreaTable, TDDungeonEntrustArea, int>.GetInstance().GetVString(rowOffset, 9));

	public List<float> shopCharacterRot => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDDungeonEntrustAreaTable, TDDungeonEntrustArea, int>.GetInstance().GetVString(rowOffset, 10));

	public List<float> heroposition => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDDungeonEntrustAreaTable, TDDungeonEntrustArea, int>.GetInstance().GetVString(rowOffset, 11));

	public List<float> herorotation => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDDungeonEntrustAreaTable, TDDungeonEntrustArea, int>.GetInstance().GetVString(rowOffset, 12));

	public string[] uibackground => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDDungeonEntrustAreaTable, TDDungeonEntrustArea, int>.GetInstance().GetVString(rowOffset, 13));

	public string shopvoice => TDBaseTable<TDDungeonEntrustAreaTable, TDDungeonEntrustArea, int>.GetInstance().GetVString(rowOffset, 14).value;

	public VString shopvoiceVStr => TDBaseTable<TDDungeonEntrustAreaTable, TDDungeonEntrustArea, int>.GetInstance().GetVString(rowOffset, 14);

	public string voice => TDBaseTable<TDDungeonEntrustAreaTable, TDDungeonEntrustArea, int>.GetInstance().GetVString(rowOffset, 15).value;

	public VString voiceVStr => TDBaseTable<TDDungeonEntrustAreaTable, TDDungeonEntrustArea, int>.GetInstance().GetVString(rowOffset, 15);

	public List<int> permanententranceType => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDDungeonEntrustAreaTable, TDDungeonEntrustArea, int>.GetInstance().GetVString(rowOffset, 16));

	public string[] permanententrance => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDDungeonEntrustAreaTable, TDDungeonEntrustArea, int>.GetInstance().GetVString(rowOffset, 17));

	public int uiShowTime => TDBaseTable<TDDungeonEntrustAreaTable, TDDungeonEntrustArea, int>.GetInstance().GetInt(rowOffset, 18);

	public int uiQuitTime => TDBaseTable<TDDungeonEntrustAreaTable, TDDungeonEntrustArea, int>.GetInstance().GetInt(rowOffset, 19);

	public int cutInType => TDBaseTable<TDDungeonEntrustAreaTable, TDDungeonEntrustArea, int>.GetInstance().GetInt(rowOffset, 20);

	public int unitid => TDBaseTable<TDDungeonEntrustAreaTable, TDDungeonEntrustArea, int>.GetInstance().GetInt(rowOffset, 21);

	public string GetEntranceImg(int type)
	{
		_TryInit();
		return m_entranceImgDic.GetValueOrDefault(type);
	}

	private void _TryInit()
	{
		if (m_entranceImgDic == null)
		{
			m_entranceImgDic = new Dictionary<int, string>();
			int num = math.min(permanententrance.Length, permanententranceType.Count);
			for (int i = 0; i < num; i++)
			{
				m_entranceImgDic.set_Item(permanententranceType.get_Item(i), permanententrance[i]);
			}
		}
	}

	public static bool operator ==(TDDungeonEntrustArea left, TDDungeonEntrustArea right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDDungeonEntrustArea left, TDDungeonEntrustArea right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDDungeonEntrustArea? left, TDDungeonEntrustArea? right)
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

	public static bool operator !=(TDDungeonEntrustArea? left, TDDungeonEntrustArea? right)
	{
		return !(left == right);
	}
}
