using CSnap.Core;

namespace CustomGamePlay;

public class ClientProcessChangeInteractLifeCountDataSystem : ClientProcessReliableMsgBaseSystem<InteractChangeCurLifeCountS2CReliable>
{
	protected override bool ProcessSingleReliableMsg(InteractChangeCurLifeCountS2CReliable _msg)
	{
		(GetWorld()?.GetSingletonComponent<InteractLifeCountSingleComponent>(createNew: false))?.ChangeLifeCountData(_msg.InteractId, _msg.MinValue, _msg.MaxValue, _msg.CurValue, _msg.ChangePerSec, _msg.LastChangeTime);
		return true;
	}
}
