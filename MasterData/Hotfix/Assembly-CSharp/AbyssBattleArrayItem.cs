using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public class AbyssBattleArrayItem : MonoBehaviour
{
	public UILabel label_score;

	public GameObject obj_pt;

	public UILabel label_areaName;

	public UIGrid grid_head;

	public GameObject[] uiObjs_buddys;

	public UI2DSprite[] sprites_rarity;

	public UI2DSprite[] sprites_head;

	public void RefreshData(ProtoData_NewAbyss_StageRecord dungeonInfo)
	{
		GameData_AbyssStage data = Singleton<DataHub>.Get().GetData<GameData_AbyssStage>(dungeonInfo.stageId);
		if (data != null)
		{
			GLMisc.SetText(label_areaName, GLMisc.StringText("UI_AbyssMapText" + data.ChapterId) + "·" + GLMisc.StringText("UI_AbyssAreaText" + data.Area));
			if (data.IsScoreDungeon == 1)
			{
				GLMisc.SetText(label_score, dungeonInfo.score.ToString());
				GLMisc.SetActive(obj_pt, in_enable: true);
			}
			else
			{
				GLMisc.SetText(label_score, GLMisc.StringText("UI_Abyss_Pass"));
				GLMisc.SetActive(obj_pt, in_enable: false);
			}
		}
		else
		{
			GLMisc.SetText(label_score, dungeonInfo.score.ToString());
		}
		GLMisc.HideAllChild(grid_head.transform);
		if (dungeonInfo.charaList != null)
		{
			for (int i = 0; i < dungeonInfo.charaList.Length; i++)
			{
				if (i >= uiObjs_buddys.Length)
				{
					continue;
				}
				GameData_Character data2 = Singleton<DataHub>.Get().GetData<GameData_Character>(dungeonInfo.charaList[i]);
				if (data2 != null)
				{
					GLMisc.SetActive(uiObjs_buddys[i], in_enable: true);
					GLMisc.SetUI2DSprite(sprites_head[i], MonoSingleton<UIAtlasMgr>.Get().CompPortraitSquare.GetSprite(data2.icon));
					GameData_CharacterPlayer data3 = Singleton<DataHub>.Get().GetData<GameData_CharacterPlayer>(data2.ID);
					if (data3 != null)
					{
						GLMisc.SetUI2DSprite(sprites_rarity[i], MonoSingleton<UIAtlasMgr>.Get().CompBuddy.GetSprite(GlobalConfig.CHARACTER_RARE_SQUARE_BG + data3.buddyStar));
					}
				}
			}
		}
		grid_head.Reposition();
	}
}
