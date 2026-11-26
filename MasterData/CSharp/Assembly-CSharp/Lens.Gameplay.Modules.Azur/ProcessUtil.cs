using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Modules.Azur;

public class ProcessUtil
{
	public static void InteractQuery(WorldEntity entity, string param)
	{
		string[] array = param.Split(',');
		if (array.Length < 4 || !int.TryParse(array[2], out var result) || !int.TryParse(array[3], out var result2))
		{
			MJLog.LogError(StringTool.Format("大世界对象{0}的调查交互参数有错误！{1}", entity.GetWorldGuid(), param));
			return;
		}
		string text = array[1];
		Entity entity2 = EntityManager.ControllingEntity?.entity;
		if (entity2 == null)
		{
			return;
		}
		SerialProcess process = SerialProcess.GetProcess(null);
		if (!string.IsNullOrEmpty(text))
		{
			process.AddProcess(PlayAnimationProcess.GetProcess(entity2.data.entityId, text));
		}
		if (result2 == 1)
		{
			process.AddProcess(FuncProcess.GetProcess(() =>
			{
				AzurWorld.service.map.TryInteractObject(entity.GetWorldGuid());
			}));
		}
		process.AddProcess(StoryProcess.GetProcess(result));
		if (result2 == 2)
		{
			process.AddProcess(FuncProcess.GetProcess(() =>
			{
				AzurWorld.service.map.TryInteractObject(entity.GetWorldGuid());
			}));
		}
		AzurWorld.processMgr.StartProcess(process);
	}
}
