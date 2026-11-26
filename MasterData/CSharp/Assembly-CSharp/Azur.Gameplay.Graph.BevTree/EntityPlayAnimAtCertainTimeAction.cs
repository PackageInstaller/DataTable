using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Name("Entity播放动画到指定帧", 0)]
[Description("Entity播放动画到指定帧")]
public class EntityPlayAnimAtCertainTimeAction : EntityOneBaseAction
{
	[Name("动画状态名", 0)]
	public BBParameter<string> animStateName;

	[Name("停在第N帧", 0)]
	public BBParameter<int> atFrame;

	[Name("是否禁用LookAt", 0)]
	public BBParameter<bool> disableLookAt;

	[Name("是否为停止(否则为恢复)", 0)]
	public BBParameter<bool> isStop;

	protected override bool OnPlay()
	{
		if (entity == null || !entity.IsValid())
		{
			return false;
		}
		string value = animStateName.value;
		if (string.IsNullOrEmpty(value))
		{
			return false;
		}
		int value2 = atFrame.value;
		AliveEntity aliveEntity = entity.GetEntity<AliveEntity>();
		if (aliveEntity == null)
		{
			return false;
		}
		if (isStop.value)
		{
			float? animatorStateLength = aliveEntity.data.animator.GetAnimatorStateLength(value, 0);
			if (!animatorStateLength.HasValue)
			{
				MJLog.LogError("Entity播放动画到指定帧: Entity: {0}, 无法获取动画长度, {1}", aliveEntity, value, ELogModule.Graph);
				return false;
			}
			float num = animatorStateLength.Value * 60f;
			float normalizedTime = (float)value2 / num;
			aliveEntity.data.animator.Play(value, -1, normalizedTime);
			aliveEntity.data.animator.SetStateSpeed(value, 0f);
			if (disableLookAt.value && aliveEntity is NpcEntity npcEntity)
			{
				npcEntity.Transmit(ETransmitType.DisableNPCLookAtPlayer, null);
			}
		}
		else
		{
			aliveEntity.data.animator.SetStateSpeed(value, 1f);
			if (disableLookAt.value && aliveEntity is NpcEntity npcEntity2)
			{
				npcEntity2.Transmit(ETransmitType.EnableNPCLookAtPlayer, null);
			}
		}
		return true;
	}
}
