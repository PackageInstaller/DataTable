using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.CommonAction;

public class PlayRandomFreeDialog : BaseCommonAction
{
	protected override void OnExecute()
	{
		PlayRandomFreeDialogData playRandomFreeDialogData = GetConfigData<PlayRandomFreeDialogData>();
		if (playRandomFreeDialogData == null || playRandomFreeDialogData.dialogList == null || playRandomFreeDialogData.dialogList.Count == 0)
		{
			MJLog.LogError("[PlayRandomFreeDialog] actionData 或 dialogList 为空，无法播放自由对话", ELogModule.FreedomDialog);
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		if (playRandomFreeDialogData.onlyMainPlayer && !CheckIsMainPlayerTriggered())
		{
			SetStatus(ECommonActionStatus.Success);
			return;
		}
		int num = SelectDialogByWeight(playRandomFreeDialogData.dialogList);
		if (num <= 0)
		{
			MJLog.LogError("[PlayRandomFreeDialog] 权重随机选取对话失败，selectedDialogId={0}", num, ELogModule.FreedomDialog);
			SetStatus(ECommonActionStatus.Fail);
		}
		else
		{
			AzurWorld.FreedomDialogMgr.PlayFreedomDialog(num);
			SetStatus(ECommonActionStatus.Success);
		}
	}

	protected override void OnUpdate(float deltaTime)
	{
	}

	protected override void OnStop()
	{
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

	private int SelectDialogByWeight(List<DialogWeightItem> dialogList)
	{
		int num = 0;
		foreach (DialogWeightItem dialog in dialogList)
		{
			if (dialog.weight > 0 && dialog.dialogId > 0)
			{
				num += dialog.weight;
			}
		}
		if (num <= 0)
		{
			List<DialogWeightItem> list = dialogList.FindAll((DialogWeightItem item) => item.dialogId > 0);
			if (list.Count == 0)
			{
				return -1;
			}
			return list.get_Item(Random.Range(0, list.Count)).dialogId;
		}
		int num2 = Random.Range(0, num);
		int num3 = 0;
		foreach (DialogWeightItem dialog2 in dialogList)
		{
			if (dialog2.weight > 0 && dialog2.dialogId > 0)
			{
				num3 += dialog2.weight;
				if (num2 < num3)
				{
					return dialog2.dialogId;
				}
			}
		}
		for (int num4 = dialogList.Count - 1; num4 >= 0; num4--)
		{
			if (dialogList.get_Item(num4).dialogId > 0)
			{
				return dialogList.get_Item(num4).dialogId;
			}
		}
		return -1;
	}
}
