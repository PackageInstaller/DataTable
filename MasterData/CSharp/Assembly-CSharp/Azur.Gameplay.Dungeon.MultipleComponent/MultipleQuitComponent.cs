using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.GameEvent;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Protocal.ProtoID;

namespace Azur.Gameplay.Dungeon.MultipleComponent;

public class MultipleQuitComponent : IDungeonComponent, IClass
{
	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
	}

	public EDungeonComponentType GetComponentType()
	{
		return EDungeonComponentType.MultipleQuitScene;
	}

	public void Init(IDungeonComponentData data)
	{
	}

	public void Execute(IDungeonComponentData data)
	{
		if (data is MultipleQuitExecuteData)
		{
			NetManager.SendMessage(CSProtoIDType.CSProtoMultiCampaignQuit, null, (int errorCode, object rspData) =>
			{
				AzurWorld.DungeonEntrustManager?.store?.ClearCurChallenge();
				EventAdapter<EMultiTeamEvents>.instance.Dispatch(EMultiTeamEvents.MultiTeamCampaignQuit);
			});
		}
	}

	public void Refresh(IDungeonComponentData data)
	{
	}

	public void Update(float deltaTime)
	{
	}

	public void Stop()
	{
	}
}
