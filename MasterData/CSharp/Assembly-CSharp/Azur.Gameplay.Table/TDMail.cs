using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDMail
{
	public int rowOffset;

	public int id => TDBaseTable<TDMailTable, TDMail, int>.GetInstance().GetInt(rowOffset, 0);

	public int type => TDBaseTable<TDMailTable, TDMail, int>.GetInstance().GetInt(rowOffset, 1);

	public int title => TDBaseTable<TDMailTable, TDMail, int>.GetInstance().GetInt(rowOffset, 2);

	public int name => TDBaseTable<TDMailTable, TDMail, int>.GetInstance().GetInt(rowOffset, 3);

	public int content => TDBaseTable<TDMailTable, TDMail, int>.GetInstance().GetInt(rowOffset, 4);

	public LangString jumpShow => Singleton<TableMgr>.Instance.GetLangStr("mail", TDBaseTable<TDMailTable, TDMail, int>.GetInstance().GetVString(rowOffset, 5));

	public int jumpType => TDBaseTable<TDMailTable, TDMail, int>.GetInstance().GetInt(rowOffset, 6);

	public string link => TDBaseTable<TDMailTable, TDMail, int>.GetInstance().GetVString(rowOffset, 7).value;

	public VString linkVStr => TDBaseTable<TDMailTable, TDMail, int>.GetInstance().GetVString(rowOffset, 7);

	public List<int> questionnaireParam => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDMailTable, TDMail, int>.GetInstance().GetVString(rowOffset, 8));

	public int jumpId => TDBaseTable<TDMailTable, TDMail, int>.GetInstance().GetInt(rowOffset, 9);

	public int iscollection => TDBaseTable<TDMailTable, TDMail, int>.GetInstance().GetInt(rowOffset, 10);

	public static bool operator ==(TDMail left, TDMail right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDMail left, TDMail right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDMail? left, TDMail? right)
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

	public static bool operator !=(TDMail? left, TDMail? right)
	{
		return !(left == right);
	}
}
