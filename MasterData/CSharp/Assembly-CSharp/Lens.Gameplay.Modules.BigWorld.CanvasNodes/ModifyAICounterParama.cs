using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity/修改反击值")]
[Description("修改反击值")]
[Name("修改反击值", 0)]
public class ModifyAICounterParama : ActionTask
{
	[Name("修改反击阈值(秒)", 0)]
	public bool modifyCounterActionThreshold;

	[Name("修改反击值维持持续时间(秒)", 0)]
	public bool modifyAiCAValueKeepDuration;

	[ShowIf("modifyCounterActionThreshold", 1, false)]
	[Name("阈值加值", 0)]
	public float sholdValue;

	[ShowIf("modifyAiCAValueKeepDuration", 1, false)]
	[Name("持续时间加值(秒)", 0)]
	public int keepValue;

	[Name("清除反击数据", 0)]
	public bool clearCounterActionData;

	protected override void OnExecute()
	{
		AliveEntity aliveEntity = entity?.GetEntity<AliveEntity>();
		if (aliveEntity != null)
		{
			AIProperty aIProperty = entity?.GetEntity<AliveEntity>()?.data?.aiProperty;
			if (clearCounterActionData)
			{
				aliveEntity.Transmit(ETransmitType.ClearCACounter, null);
			}
			if (modifyCounterActionThreshold)
			{
				float counterActionThreshold = aIProperty.counterActionThreshold + sholdValue;
				aIProperty.SetCounterActionThreshold(counterActionThreshold);
			}
			if (modifyAiCAValueKeepDuration)
			{
				int aiCAValueKeepDuration = aIProperty.aiCAValueKeepDuration + keepValue;
				aIProperty.SetAiCAValueKeepDuration(aiCAValueKeepDuration);
			}
			EndAction(success: true);
		}
		else
		{
			EndAction(success: false);
		}
	}
}
