using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UINode_diff : MonoBehaviour
{
	public UILabel uiLabel_diffSelect;

	public UILabel uiLabel_diffUnselect;

	public UILabel uiLabel_teach;

	public GameObject uiObj_select;

	public GameObject uiObj_unselect;

	private GameData_Rogue _data;

	private UI_RogueEntrance _page;

	public void OnDestroy()
	{
		_data = null;
		_page = null;
	}

	public void CB_Click()
	{
		if (!(_page == null))
		{
			_page.SelectDiff(_data);
		}
	}

	public void RefreshInfo(GameData_Rogue rogueData, UI_RogueEntrance page)
	{
		if (rogueData != null)
		{
			if (rogueData.Difficulty == 0)
			{
				uiLabel_diffSelect.text = "01";
				uiLabel_diffUnselect.text = "01";
				GLMisc.SetActive(uiLabel_teach, in_enable: true);
			}
			else
			{
				uiLabel_diffSelect.text = rogueData.Difficulty.ToString("00");
				uiLabel_diffUnselect.text = rogueData.Difficulty.ToString("00");
				GLMisc.SetActive(uiLabel_teach, in_enable: false);
			}
			if (Singleton<RogueManager>.Get().CheckRogueDiffUnlock(rogueData))
			{
				uiLabel_diffUnselect.color = CommonColor.C_FFFFFF;
			}
			else
			{
				uiLabel_diffUnselect.color = CommonColor.C_959595;
			}
			_data = rogueData;
			_page = page;
		}
	}

	public void RefreshSelect(int diff)
	{
		if (_data != null)
		{
			GLMisc.SetActive(uiObj_select, diff == _data.Difficulty);
			GLMisc.SetActive(uiObj_unselect, diff != _data.Difficulty);
		}
	}
}
