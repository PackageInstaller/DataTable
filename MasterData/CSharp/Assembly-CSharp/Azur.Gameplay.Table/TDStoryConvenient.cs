using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDStoryConvenient
{
	public int rowOffset;

	public int id => TDBaseTable<TDStoryConvenientTable, TDStoryConvenient, int>.GetInstance().GetInt(rowOffset, 0);

	public int story_id => TDBaseTable<TDStoryConvenientTable, TDStoryConvenient, int>.GetInstance().GetInt(rowOffset, 1);

	public int type => TDBaseTable<TDStoryConvenientTable, TDStoryConvenient, int>.GetInstance().GetInt(rowOffset, 2);

	public string next_ID => TDBaseTable<TDStoryConvenientTable, TDStoryConvenient, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString next_IDVStr => TDBaseTable<TDStoryConvenientTable, TDStoryConvenient, int>.GetInstance().GetVString(rowOffset, 3);

	public string hero_id => TDBaseTable<TDStoryConvenientTable, TDStoryConvenient, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString hero_idVStr => TDBaseTable<TDStoryConvenientTable, TDStoryConvenient, int>.GetInstance().GetVString(rowOffset, 4);

	public LangString speaker_Name => Singleton<TableMgr>.Instance.GetLangStr("story_convenient", TDBaseTable<TDStoryConvenientTable, TDStoryConvenient, int>.GetInstance().GetVString(rowOffset, 5));

	public LangString dialog_Detail => Singleton<TableMgr>.Instance.GetLangStr("story_convenient", TDBaseTable<TDStoryConvenientTable, TDStoryConvenient, int>.GetInstance().GetVString(rowOffset, 6));

	public LangString option1 => Singleton<TableMgr>.Instance.GetLangStr("story_convenient", TDBaseTable<TDStoryConvenientTable, TDStoryConvenient, int>.GetInstance().GetVString(rowOffset, 7));

	public int option1_GotoiD => TDBaseTable<TDStoryConvenientTable, TDStoryConvenient, int>.GetInstance().GetInt(rowOffset, 8);

	public LangString option2 => Singleton<TableMgr>.Instance.GetLangStr("story_convenient", TDBaseTable<TDStoryConvenientTable, TDStoryConvenient, int>.GetInstance().GetVString(rowOffset, 9));

	public int option2_GotoiD => TDBaseTable<TDStoryConvenientTable, TDStoryConvenient, int>.GetInstance().GetInt(rowOffset, 10);

	public LangString option3 => Singleton<TableMgr>.Instance.GetLangStr("story_convenient", TDBaseTable<TDStoryConvenientTable, TDStoryConvenient, int>.GetInstance().GetVString(rowOffset, 11));

	public int option3_GotoiD => TDBaseTable<TDStoryConvenientTable, TDStoryConvenient, int>.GetInstance().GetInt(rowOffset, 12);

	public LangString option4 => Singleton<TableMgr>.Instance.GetLangStr("story_convenient", TDBaseTable<TDStoryConvenientTable, TDStoryConvenient, int>.GetInstance().GetVString(rowOffset, 13));

	public int option4_GotoiD => TDBaseTable<TDStoryConvenientTable, TDStoryConvenient, int>.GetInstance().GetInt(rowOffset, 14);

	public LangString option5 => Singleton<TableMgr>.Instance.GetLangStr("story_convenient", TDBaseTable<TDStoryConvenientTable, TDStoryConvenient, int>.GetInstance().GetVString(rowOffset, 15));

	public int option5_GotoiD => TDBaseTable<TDStoryConvenientTable, TDStoryConvenient, int>.GetInstance().GetInt(rowOffset, 16);

	public string option_unlockcondition => TDBaseTable<TDStoryConvenientTable, TDStoryConvenient, int>.GetInstance().GetVString(rowOffset, 17).value;

	public VString option_unlockconditionVStr => TDBaseTable<TDStoryConvenientTable, TDStoryConvenient, int>.GetInstance().GetVString(rowOffset, 17);

	public List<float> player_position => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDStoryConvenientTable, TDStoryConvenient, int>.GetInstance().GetVString(rowOffset, 18));

	public List<float> player_rotation => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDStoryConvenientTable, TDStoryConvenient, int>.GetInstance().GetVString(rowOffset, 19));

	public string turn => TDBaseTable<TDStoryConvenientTable, TDStoryConvenient, int>.GetInstance().GetVString(rowOffset, 20).value;

	public VString turnVStr => TDBaseTable<TDStoryConvenientTable, TDStoryConvenient, int>.GetInstance().GetVString(rowOffset, 20);

	public int forceSwitchProtagonist => TDBaseTable<TDStoryConvenientTable, TDStoryConvenient, int>.GetInstance().GetInt(rowOffset, 21);

	public int forceDismount => TDBaseTable<TDStoryConvenientTable, TDStoryConvenient, int>.GetInstance().GetInt(rowOffset, 22);

	public string play_anim => TDBaseTable<TDStoryConvenientTable, TDStoryConvenient, int>.GetInstance().GetVString(rowOffset, 23).value;

	public VString play_animVStr => TDBaseTable<TDStoryConvenientTable, TDStoryConvenient, int>.GetInstance().GetVString(rowOffset, 23);

	public int expandld => TDBaseTable<TDStoryConvenientTable, TDStoryConvenient, int>.GetInstance().GetInt(rowOffset, 24);

	public string expandParams => TDBaseTable<TDStoryConvenientTable, TDStoryConvenient, int>.GetInstance().GetVString(rowOffset, 25).value;

	public VString expandParamsVStr => TDBaseTable<TDStoryConvenientTable, TDStoryConvenient, int>.GetInstance().GetVString(rowOffset, 25);

	public int tag_id => TDBaseTable<TDStoryConvenientTable, TDStoryConvenient, int>.GetInstance().GetInt(rowOffset, 26);

	public int type_callback => TDBaseTable<TDStoryConvenientTable, TDStoryConvenient, int>.GetInstance().GetInt(rowOffset, 27);

	public string voiceEventId => TDBaseTable<TDStoryConvenientTable, TDStoryConvenient, int>.GetInstance().GetVString(rowOffset, 28).value;

	public VString voiceEventIdVStr => TDBaseTable<TDStoryConvenientTable, TDStoryConvenient, int>.GetInstance().GetVString(rowOffset, 28);

	public string sound => TDBaseTable<TDStoryConvenientTable, TDStoryConvenient, int>.GetInstance().GetVString(rowOffset, 29).value;

	public VString soundVStr => TDBaseTable<TDStoryConvenientTable, TDStoryConvenient, int>.GetInstance().GetVString(rowOffset, 29);

	public int voiceNpcType => TDBaseTable<TDStoryConvenientTable, TDStoryConvenient, int>.GetInstance().GetInt(rowOffset, 30);

	public List<int> voiceNpcId => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDStoryConvenientTable, TDStoryConvenient, int>.GetInstance().GetVString(rowOffset, 31));

	public int fadeIn => TDBaseTable<TDStoryConvenientTable, TDStoryConvenient, int>.GetInstance().GetInt(rowOffset, 32);

	public int fadeOut => TDBaseTable<TDStoryConvenientTable, TDStoryConvenient, int>.GetInstance().GetInt(rowOffset, 33);

	public static bool operator ==(TDStoryConvenient left, TDStoryConvenient right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDStoryConvenient left, TDStoryConvenient right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDStoryConvenient? left, TDStoryConvenient? right)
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

	public static bool operator !=(TDStoryConvenient? left, TDStoryConvenient? right)
	{
		return !(left == right);
	}
}
