using System;
using Azur.Gameplay.Log;
using Lens.Gameplay.Managers;

namespace Lens.Gameplay.Modules.BigWorld.DebugActions;

public class DisplayNpcStateAction : BattleDebugAction
{
	public DisplayNpcStateAction()
	{
		Group = "Preview";
		SaveKey = null;
		DisplayName = "开启NPC状态记录";
		OnActiveUpdate = Update;
		OnActiveChanged = SetActive;
	}

	public void Update(float dt)
	{
	}

	public void SetActive(bool active)
	{
		if (EntitySampleInfoRecorder.isOpen == active)
		{
			return;
		}
		if (EntitySampleInfoRecorder.isOpen)
		{
			try
			{
				EntitySampleInfoRecorder.ExportCsv();
				MJLog.LogError("导出到csv完成！！");
			}
			catch (Exception ex)
			{
				MJLog.LogError(ex.Message, ELogModule.World);
			}
		}
		EntitySampleInfoRecorder.isOpen = active;
	}
}
