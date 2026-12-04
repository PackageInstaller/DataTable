using CSnap.Core;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class RoundPrepareSystem : SystemBase, IEnterStateSystem, ISystem
{
	public void EnterState()
	{
		if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("BattleWarmUpTimePanelController"))
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("BattleWarmUpTimePanelController");
		}
		ResetRoleDatas();
	}

	private void ResetRoleDatas()
	{
		World world = GetWorld();
		IAudioService service = world.GetService<IAudioService>(EServiceType.AudioService);
		Entity[] entities = GetContext<Game>().GetEntities(Matcher.AllOfTags(1001));
		foreach (Entity entity in entities)
		{
			PawnUtil.InterruptVoice(world, entity, service);
			PawnUtil.ResetRoleEntity(world, entity);
		}
	}
}
