using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDCharVoiceHeroTab
{
	public int rowOffset;

	public int id => TDBaseTable<TDCharVoiceHeroTabTable, TDCharVoiceHeroTab, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("char_voice_hero_tab", TDBaseTable<TDCharVoiceHeroTabTable, TDCharVoiceHeroTab, int>.GetInstance().GetVString(rowOffset, 1));

	public string detailsVoice => TDBaseTable<TDCharVoiceHeroTabTable, TDCharVoiceHeroTab, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString detailsVoiceVStr => TDBaseTable<TDCharVoiceHeroTabTable, TDCharVoiceHeroTab, int>.GetInstance().GetVString(rowOffset, 2);

	public int detailsDelay => TDBaseTable<TDCharVoiceHeroTabTable, TDCharVoiceHeroTab, int>.GetInstance().GetInt(rowOffset, 3);

	public string skillVoice => TDBaseTable<TDCharVoiceHeroTabTable, TDCharVoiceHeroTab, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString skillVoiceVStr => TDBaseTable<TDCharVoiceHeroTabTable, TDCharVoiceHeroTab, int>.GetInstance().GetVString(rowOffset, 4);

	public int skillDelay => TDBaseTable<TDCharVoiceHeroTabTable, TDCharVoiceHeroTab, int>.GetInstance().GetInt(rowOffset, 5);

	public string talentVoice => TDBaseTable<TDCharVoiceHeroTabTable, TDCharVoiceHeroTab, int>.GetInstance().GetVString(rowOffset, 6).value;

	public VString talentVoiceVStr => TDBaseTable<TDCharVoiceHeroTabTable, TDCharVoiceHeroTab, int>.GetInstance().GetVString(rowOffset, 6);

	public int talentDelay => TDBaseTable<TDCharVoiceHeroTabTable, TDCharVoiceHeroTab, int>.GetInstance().GetInt(rowOffset, 7);

	public string equipVoice => TDBaseTable<TDCharVoiceHeroTabTable, TDCharVoiceHeroTab, int>.GetInstance().GetVString(rowOffset, 8).value;

	public VString equipVoiceVStr => TDBaseTable<TDCharVoiceHeroTabTable, TDCharVoiceHeroTab, int>.GetInstance().GetVString(rowOffset, 8);

	public int equipDelay => TDBaseTable<TDCharVoiceHeroTabTable, TDCharVoiceHeroTab, int>.GetInstance().GetInt(rowOffset, 9);

	public string soulessenceVoice => TDBaseTable<TDCharVoiceHeroTabTable, TDCharVoiceHeroTab, int>.GetInstance().GetVString(rowOffset, 10).value;

	public VString soulessenceVoiceVStr => TDBaseTable<TDCharVoiceHeroTabTable, TDCharVoiceHeroTab, int>.GetInstance().GetVString(rowOffset, 10);

	public int soulessenceDelay => TDBaseTable<TDCharVoiceHeroTabTable, TDCharVoiceHeroTab, int>.GetInstance().GetInt(rowOffset, 11);

	public string breakVoice => TDBaseTable<TDCharVoiceHeroTabTable, TDCharVoiceHeroTab, int>.GetInstance().GetVString(rowOffset, 12).value;

	public VString breakVoiceVStr => TDBaseTable<TDCharVoiceHeroTabTable, TDCharVoiceHeroTab, int>.GetInstance().GetVString(rowOffset, 12);

	public int breakDelay => TDBaseTable<TDCharVoiceHeroTabTable, TDCharVoiceHeroTab, int>.GetInstance().GetInt(rowOffset, 13);

	public string dataVoice => TDBaseTable<TDCharVoiceHeroTabTable, TDCharVoiceHeroTab, int>.GetInstance().GetVString(rowOffset, 14).value;

	public VString dataVoiceVStr => TDBaseTable<TDCharVoiceHeroTabTable, TDCharVoiceHeroTab, int>.GetInstance().GetVString(rowOffset, 14);

	public int dataDelay => TDBaseTable<TDCharVoiceHeroTabTable, TDCharVoiceHeroTab, int>.GetInstance().GetInt(rowOffset, 15);

	public static bool operator ==(TDCharVoiceHeroTab left, TDCharVoiceHeroTab right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDCharVoiceHeroTab left, TDCharVoiceHeroTab right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDCharVoiceHeroTab? left, TDCharVoiceHeroTab? right)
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

	public static bool operator !=(TDCharVoiceHeroTab? left, TDCharVoiceHeroTab? right)
	{
		return !(left == right);
	}
}
