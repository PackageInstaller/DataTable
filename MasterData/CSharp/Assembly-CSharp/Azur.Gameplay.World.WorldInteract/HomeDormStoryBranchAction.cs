using System.Collections.Generic;
using System.Text;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Story;
using LitJson;

namespace Azur.Gameplay.World.WorldInteract;

public class HomeDormStoryBranchAction : WorldInteractActionBase
{
	public class ActionParams
	{
		public int inDormStoryId;

		public int outDormStoryId;

		public int heroId;
	}

	public static string ActionParams2Json(ref ActionParams actionParams)
	{
		StringBuilder stringBuilder = new StringBuilder();
		JsonMapper.ToJson(writer: new JsonWriter(stringBuilder), obj: actionParams);
		return stringBuilder.ToString();
	}

	public override void InitAction(WorldInteractObject interact)
	{
		base.InitAction(interact);
		WorldEntity worldEntity = Host.GetWorldEntity();
		if (worldEntity != null && AzurWorld.worldUnitMgr.GetWorldUnit(worldEntity.worldData.worldUnitId) != null)
		{
			m_TarHandle = worldEntity.BindHandle;
		}
	}

	public override bool CanTrigger(bool inRange, WorldInteractData data)
	{
		return base.CanTrigger(inRange, data);
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		WorldInteractData data = Data;
		if ((uint)(reason - 1) <= 1u)
		{
			OnPlayStory(data);
		}
	}

	private void OnPlayStory(WorldInteractData data)
	{
		ActionParams actionParams = JsonMapper.ToObject<ActionParams>(data.overrideParam);
		if (actionParams == null)
		{
			MJLog.LogError("[家园][角色对话] HomeDormStoryBranchAction 参数有误", ELogModule.Home);
			return;
		}
		List<EntityHandle> list = new List<EntityHandle>(2);
		WorldEntity worldEntity = Host.GetWorldEntity();
		if (worldEntity != null)
		{
			list.Add(worldEntity.BindHandle);
		}
		AzurWorld.DialogueInteractMgr.curInteractHeroId = actionParams.heroId;
		int storyId = (AzurWorld.HomeDormMgr.IsInDorm ? actionParams.inDormStoryId : actionParams.outDormStoryId);
		StoryCallPlayParam storyCallPlayParam = new StoryCallPlayParam();
		if (AzurWorld.HomeMgr.isInHome)
		{
			storyCallPlayParam.npcList = list;
		}
		storyCallPlayParam.customMode = StoryCallPlayParam.ECustomDisplayMode.BlackList;
		AzurWorld.StoryMgr.PlayStory(storyId, null, isContinuous: false, null, null, null, storyCallPlayParam, ignoreCheckRepeat: true);
		RegisterWorldEvent(m_TarHandle, EWorldEvent.OnStoryEnd, OnCommonUnregister);
	}
}
