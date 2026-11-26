using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDPcButtonHint
{
	public int rowOffset;

	public int id => TDBaseTable<TDPcButtonHintTable, TDPcButtonHint, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString text => Singleton<TableMgr>.Instance.GetLangStr("pc_button_hint", TDBaseTable<TDPcButtonHintTable, TDPcButtonHint, int>.GetInstance().GetVString(rowOffset, 1));

	public int type => TDBaseTable<TDPcButtonHintTable, TDPcButtonHint, int>.GetInstance().GetInt(rowOffset, 2);

	public int order => TDBaseTable<TDPcButtonHintTable, TDPcButtonHint, int>.GetInstance().GetInt(rowOffset, 3);

	public static bool operator ==(TDPcButtonHint left, TDPcButtonHint right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPcButtonHint left, TDPcButtonHint right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPcButtonHint? left, TDPcButtonHint? right)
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

	public static bool operator !=(TDPcButtonHint? left, TDPcButtonHint? right)
	{
		return !(left == right);
	}
}
