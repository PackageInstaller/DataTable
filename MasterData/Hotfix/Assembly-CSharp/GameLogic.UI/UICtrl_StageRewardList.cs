using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UICtrl_StageRewardList : MonoBehaviour
{
	public UIGrid uiGrid_reward;

	private List<UIComponent_StageReward> _listComponent = new List<UIComponent_StageReward>();

	public void ResetPanelPosition()
	{
		UIPanel component = GetComponent<UIPanel>();
		if (component != null)
		{
			GLMisc.ResetDraggablePanelPosition_vert(component);
		}
	}

	public void ClearComponent()
	{
		for (int i = 0; i < _listComponent.Count; i++)
		{
			GLMisc.ReleaseUIComponent(_listComponent.get_Item(i));
		}
		_listComponent.Clear();
	}

	public void RefreshData(GameData_DungeonChapter chapterData)
	{
		ClearComponent();
		UpdateUI(chapterData);
	}

	public void RefreshData(GameData_DungeonChapterActivity chapterData)
	{
		ClearComponent();
		UpdateUI(chapterData);
	}

	public void RefreshProg(int current, List<int> listReward)
	{
		for (int i = 0; i < _listComponent.Count; i++)
		{
			bool got = listReward?.Contains(_listComponent.get_Item(i).Stage) ?? false;
			_listComponent.get_Item(i).RefreshProg(current, got);
		}
		uiGrid_reward.Reposition();
	}

	public void RefreshProg(int stage)
	{
		for (int i = 0; i < _listComponent.Count; i++)
		{
			if (stage == _listComponent.get_Item(i).Stage)
			{
				_listComponent.get_Item(i).SetFinishState();
				break;
			}
		}
		uiGrid_reward.Reposition();
	}

	private void UpdateUI(GameData_DungeonChapter chapterData)
	{
		if (chapterData == null || string.IsNullOrEmpty(chapterData.stageRewardShow) || string.IsNullOrEmpty(chapterData.stageReward))
		{
			return;
		}
		string[] array = chapterData.stageRewardShow.Split('|');
		string[] array2 = chapterData.stageReward.Split('|');
		for (int i = 0; i < array.Length && i < array2.Length; i++)
		{
			string[] array3 = array[i].Split(';');
			string[] array4 = array2[i].Split(';');
			if (array3.Length >= 2 && array4.Length >= 2)
			{
				int.TryParse(array3[0], out var result);
				int.TryParse(array3[1], out var result2);
				int.TryParse(array4[0], out var result3);
				GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(result);
				if (data != null)
				{
					CreateComponent(i, chapterData.ID, data, result2, result3);
				}
			}
		}
	}

	private void UpdateUI(GameData_DungeonChapterActivity chapterData)
	{
		if (chapterData == null || string.IsNullOrEmpty(chapterData.stageRewardShow) || string.IsNullOrEmpty(chapterData.stageReward))
		{
			return;
		}
		string[] array = chapterData.stageRewardShow.Split('|');
		string[] array2 = chapterData.stageReward.Split('|');
		for (int i = 0; i < array.Length && i < array2.Length; i++)
		{
			string[] array3 = array[i].Split(';');
			string[] array4 = array2[i].Split(';');
			if (array3.Length >= 2 && array4.Length >= 2)
			{
				int.TryParse(array3[0], out var result);
				int.TryParse(array3[1], out var result2);
				int.TryParse(array4[0], out var result3);
				GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(result);
				if (data != null)
				{
					CreateComponent(i, chapterData.ID, data, result2, result3);
				}
			}
		}
	}

	private void CreateComponent(int stage, int chapterId, GameData_Item rewardData, int count, int cond)
	{
		if (rewardData != null)
		{
			UIComponent_StageReward uIComponent = GLMisc.GetUIComponent<UIComponent_StageReward>(Name_UIComponent.UIComponent_StageReward, uiGrid_reward.transform);
			if (!(uIComponent == null))
			{
				uIComponent.RefreshData(stage, chapterId, rewardData, count, cond);
				_listComponent.Add(uIComponent);
			}
		}
	}
}
