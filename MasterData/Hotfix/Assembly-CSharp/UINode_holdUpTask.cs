using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public class UINode_holdUpTask : MonoBehaviour
{
	public GameObject uiObj_normal;

	public GameObject uiObj_special;

	public UILabel label_name;

	public UILabel label_desc;

	public UI2DSprite sprite_icon;

	private int _dungeonId;

	public void RefreshData(ProtoData_HoldUp_task taskInfo)
	{
		_dungeonId = taskInfo.dungeonId;
		if (taskInfo.isSpecial)
		{
			GLMisc.SetActive(uiObj_normal, in_enable: false);
			GLMisc.SetActive(uiObj_special, in_enable: true);
		}
		else
		{
			GLMisc.SetActive(uiObj_normal, in_enable: true);
			GLMisc.SetActive(uiObj_special, in_enable: false);
		}
		RefreshEnemyIcon(taskInfo.isSpecial);
	}

	private void RefreshEnemyIcon(bool isSpecial)
	{
		GameData_HoldUpEvent data = Singleton<DataHub>.Get().GetData<GameData_HoldUpEvent>(_dungeonId);
		if (data == null)
		{
			return;
		}
		GameData_Dungeon data2 = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(_dungeonId);
		if (data2 != null)
		{
			string[] array = data2.name.Split('|');
			string text = string.Empty;
			if (array.Length != 0)
			{
				text = "(" + array[0] + ")";
			}
			if (isSpecial)
			{
				GLMisc.SetText(label_name, data.TitleSpecial + text);
				GLMisc.SetText(label_desc, data.DescSpecial);
			}
			else
			{
				GLMisc.SetText(label_name, data.TitleNormal + text);
				GLMisc.SetText(label_desc, data.DescNormal);
			}
			GameData_Character data3 = Singleton<DataHub>.Get().GetData<GameData_Character>(data.CharacterId);
			if (data3 != null)
			{
				string icon = data3.icon;
				string in_spriteName = (isSpecial ? (icon + "_RARE") : icon);
				GLMisc.SetUI2DSprite(sprite_icon, MonoSingleton<UIAtlasMgr>.Get().HoldUpEnemy.GetSprite(in_spriteName));
			}
		}
	}

	public void CB_ClickGoto()
	{
		GameData_DungeonDrama data = Singleton<DataHub>.Get().GetData<GameData_DungeonDrama>(_dungeonId);
		if (data != null)
		{
			GameData_DungeonChapter data2 = Singleton<DataHub>.Get().GetData<GameData_DungeonChapter>(data.chapterId);
			if (data2 != null)
			{
				HelperGotoUI.Go(12 + ";" + data2.chapterId + ";0;" + _dungeonId);
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { "UIPop_HoldUpTaskList" });
			}
		}
	}
}
