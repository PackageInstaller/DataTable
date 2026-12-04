#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public class PVEGameModeClearSystem : GameModeClearSystem
{
	private List<Entity> voteEnttiys = new List<Entity>();

	protected IMatcher localRoleMatcher = CommonMatcher.LocalRoleMatcher;

	protected override void OnSubCreate()
	{
		Log.Publish("[GameModeClearSystem] OnSubCreate");
		IAllOfMatcher matcher = Matcher.AllOfTags(11);
		monitors += GetContext<Singleton>().GetGroup(matcher).OnAdded(Process);
	}

	protected override void OnSubInitialize()
	{
		Log.Publish("[PVEGameModeClearSystem] OnSubInitialize");
	}

	protected override void OnSubProcess(World world)
	{
		ResetRoleBackPackDatas();
		ResetRoleDatas();
	}

	private void CollectVoteEnttiys(List<Entity> entities)
	{
		voteEnttiys.AddRange(entities);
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

	private void ResetRoleBackPackDatas()
	{
		LevelUtils.ClearAwardedCommunityItem(GetWorld());
		Dictionary<int, ItemsBase> dataMap = GetWorld().GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbItemsBase.DataMap;
		Entity[] entities = GetContext<Game>().GetEntities(CommonMatcher.AllPawnNotOBMatcher);
		foreach (Entity entity in entities)
		{
			PlayerBackPackComponent component = entity.GetComponent<PlayerBackPackComponent, Game>();
			for (int num = component.BackPackItemInfos.Count - 1; num >= 0; num--)
			{
				FBackPackItemInfo fBackPackItemInfo = component.BackPackItemInfos.get_Item(num);
				if (dataMap.ContainsKey(fBackPackItemInfo.Id) && dataMap[fBackPackItemInfo.Id].IsPoiInherit)
				{
					BackPackUtils.RemoveBackPackItemFromEntity(GetWorld(), entity.ID, EBackPackItemType.Item, fBackPackItemInfo.Id, EEnterBackPackWay.Reissue);
				}
			}
		}
	}
}
