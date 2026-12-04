using CSnap.Core;
using CustomGamePlay;

namespace CSnap.Client;

public class ClientProcessBossBDShowS2CReliableSystem : ClientProcessReliableMsgBaseSystem<BossBDShowS2CReliableMsg>
{
	private bool isReady;

	protected override bool ProcessSingleReliableMsg(BossBDShowS2CReliableMsg requestMsg)
	{
		if (GetWorld().GetEntity(requestMsg.playerEntityId) == null)
		{
			return false;
		}
		VersionList<int> bossBDCanSelectedList = requestMsg.BossBDCanSelectedList;
		GenericPool<VersionList<int>>.Get().AddRange(bossBDCanSelectedList);
		return true;
	}
}
