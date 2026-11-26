using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDChatIsolateLangue
{
	public int rowOffset;

	public int id => TDBaseTable<TDChatIsolateLangueTable, TDChatIsolateLangue, int>.GetInstance().GetInt(rowOffset, 0);

	public int isOpen => TDBaseTable<TDChatIsolateLangueTable, TDChatIsolateLangue, int>.GetInstance().GetInt(rowOffset, 1);

	public LangString isolateLangue => Singleton<TableMgr>.Instance.GetLangStr("chat_isolate_langue", TDBaseTable<TDChatIsolateLangueTable, TDChatIsolateLangue, int>.GetInstance().GetVString(rowOffset, 2));

	public static bool operator ==(TDChatIsolateLangue left, TDChatIsolateLangue right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDChatIsolateLangue left, TDChatIsolateLangue right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDChatIsolateLangue? left, TDChatIsolateLangue? right)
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

	public static bool operator !=(TDChatIsolateLangue? left, TDChatIsolateLangue? right)
	{
		return !(left == right);
	}
}
