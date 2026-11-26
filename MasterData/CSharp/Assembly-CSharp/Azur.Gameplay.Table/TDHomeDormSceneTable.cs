using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDHomeDormSceneTable : TDBaseTable<TDHomeDormSceneTable, TDHomeDormScene, int>
{
	protected override string tableName => "home_dorm_scene";

	protected override string fingerprint => "ffa7776b76bfa925e197796e79096a32";

	protected override void ClearExtend()
	{
	}

	protected override TDHomeDormScene OnGenData(TDHomeDormScene data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(27)
		{
			{ "heroId", 0 },
			{ "canEnterDorm", 1 },
			{ "heroSpawnerId", 2 },
			{ "heroOutdoorAiTree", 3 },
			{ "heroDefaultPajamaSpawnerId", 4 },
			{ "heroPajamaSpawnerId", 5 },
			{ "heroIndoorAiTree", 6 },
			{ "unlockItem", 7 },
			{ "exclusivedormScene", 8 },
			{ "exclusivename", 9 },
			{ "dormIcon", 10 },
			{ "exclusivedormSceneNight", 11 },
			{ "jumpid", 12 },
			{ "sceneId", 13 },
			{ "name", 14 },
			{ "icon", 15 },
			{ "sceneIdNight", 16 },
			{ "inDormWeight", 17 },
			{ "inSquareWeight", 18 },
			{ "interactOptions", 19 },
			{ "interactOverrideParams", 20 },
			{ "regularTalkId", 21 },
			{ "sleepTalkId", 22 },
			{ "bathTalkId", 23 },
			{ "dailyStory", 24 },
			{ "outdoorBehavior", 25 },
			{ "outdoorBehaviorTag", 26 }
		};
	}
}
