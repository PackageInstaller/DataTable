using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using UnityEngine;

namespace GameLogic.UI;

public class UINode_exploreRecord : MonoBehaviour
{
	public UILabel uiLabel_name;

	public UILabel uiLabel_dialog;

	public void RefreshData(GameData_ExploreDialog data)
	{
		if (data != null)
		{
			if (data.self == 1)
			{
				uiLabel_name.text = Singleton<PlayerManager>.Get().Master.Name;
			}
			else
			{
				uiLabel_name.text = data.name;
			}
			uiLabel_dialog.text = data.content;
		}
	}
}
