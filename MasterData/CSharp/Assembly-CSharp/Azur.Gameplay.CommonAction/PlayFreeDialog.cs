using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.CommonAction;

public class PlayFreeDialog : BaseCommonAction
{
	private const string COUNT_KEY_PREFIX = "PlayFreeDialog_Count_";

	protected override void OnExecute()
	{
		PlayFreeDialogData playFreeDialogData = GetConfigData<PlayFreeDialogData>();
		if (playFreeDialogData == null)
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		if (playFreeDialogData.onlyMainPlayer && !CheckIsMainPlayerTriggered())
		{
			SetStatus(ECommonActionStatus.Success);
			return;
		}
		if (playFreeDialogData.countPlayList != null && playFreeDialogData.countPlayList.Count > 0)
		{
			ExecuteCountMode(playFreeDialogData);
		}
		else
		{
			AzurWorld.FreedomDialogMgr.PlayFreedomDialog(playFreeDialogData.dialogId);
		}
		SetStatus(ECommonActionStatus.Success);
	}

	private bool CheckIsMainPlayerTriggered()
	{
		if (m_CommonBlackBoard == null)
		{
			return false;
		}
		HeroEntity heroEntity = EntityManager.ControllingHeroEntity?.GetEntity<HeroEntity>();
		if (heroEntity == null || heroEntity.data == null)
		{
			return false;
		}
		int entityId = heroEntity.data.entityId;
		if (m_CommonBlackBoard.GetValue<int>("entityIdTarget", out var value))
		{
			return value == entityId;
		}
		if (m_CommonBlackBoard.GetValue<int>("entityId", out var value2))
		{
			return value2 == entityId;
		}
		if (m_CommonBlackBoard.GetValue<List<IAreaUint>>("listIAreaUnit", out var value3))
		{
			if (value3 != null)
			{
				foreach (IAreaUint item in value3)
				{
					if (item is HeroEntity { data: not null } heroEntity2 && heroEntity2.data.entityId == entityId)
					{
						return true;
					}
				}
			}
			return false;
		}
		return false;
	}

	private void ExecuteCountMode(PlayFreeDialogData actionData)
	{
		string name = (string.IsNullOrEmpty(actionData.countKey) ? ("PlayFreeDialog_Count_" + actionData.dialogId) : ("PlayFreeDialog_Count_" + actionData.countKey));
		int currentCount = 0;
		TryGetBlackBoardValue<int>(name, out currentCount);
		currentCount++;
		SetBlackBoardValue(name, currentCount);
		CountPlayDialogItem countPlayDialogItem = actionData.countPlayList.Find((CountPlayDialogItem item) => item.triggerCount == currentCount);
		if (countPlayDialogItem != null && countPlayDialogItem.dialogId > 0)
		{
			AzurWorld.FreedomDialogMgr.PlayFreedomDialog(countPlayDialogItem.dialogId);
		}
	}

	protected override void OnUpdate(float deltaTime)
	{
	}

	protected override void OnStop()
	{
	}
}
