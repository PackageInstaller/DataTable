using System.Collections.Generic;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UICtrl_FileList : MonoBehaviour
{
	private static readonly float SHOW_ANIM_INTERVAL = 0.1f;

	public UIPanel uiPanel;

	public Transform uiTrans_addTo;

	public UILayoutTable uiLayout;

	private List<UIComponent_file> _listFile = new List<UIComponent_file>();

	public void ResetPanelPosition()
	{
		GLMisc.ResetDraggablePanelPosition_vert(uiPanel);
	}

	public void ClearComponent()
	{
		for (int i = 0; i < _listFile.Count; i++)
		{
			GLMisc.ReleaseUIComponent(_listFile.get_Item(i));
		}
		_listFile.Clear();
	}

	public void RefreshData(Buddy buddy, List<CompArchiveReward> listReward)
	{
		ClearComponent();
		if (buddy == null)
		{
			return;
		}
		List<GameData_CharacterArchiveLevel> files = buddy.Archive.GetFiles();
		if (files == null || files.Count == 0)
		{
			return;
		}
		int levelBreak = buddy.LevelBreak;
		for (int i = 0; i < files.Count; i++)
		{
			CompArchiveReward rewardData = CompArchiveReward.Default;
			for (int j = 0; j < listReward.Count; j++)
			{
				if (listReward.get_Item(j).charaId == buddy.ID && files.get_Item(i).breakLevel == listReward.get_Item(j).goal)
				{
					rewardData = listReward.get_Item(j);
					break;
				}
			}
			CreateComponent(files.get_Item(i), rewardData, levelBreak);
		}
	}

	public void PlayShowAnim()
	{
		for (int i = 0; i < _listFile.Count; i++)
		{
			_listFile.get_Item(i).Hide();
		}
		GameTimer.Create(0.05f, null, () =>
		{
			if (uiLayout != null && _listFile != null)
			{
				uiLayout.Reposition();
				for (int j = 0; j < _listFile.Count; j++)
				{
					_listFile.get_Item(j).Play((float)j * SHOW_ANIM_INTERVAL);
				}
			}
		});
	}

	private void CreateComponent(GameData_CharacterArchiveLevel data, CompArchiveReward rewardData, int breakLevel)
	{
		UIComponent_file uIComponent = GLMisc.GetUIComponent<UIComponent_file>(Name_UIComponent.UIComponent_file, uiTrans_addTo);
		if (!(uIComponent == null))
		{
			uIComponent.RefreshData(data, rewardData, breakLevel);
			_listFile.Add(uIComponent);
		}
	}
}
