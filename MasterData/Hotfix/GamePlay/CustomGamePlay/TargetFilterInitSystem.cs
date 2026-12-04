#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public class TargetFilterInitSystem : SystemBase, IInitializeSystem, ISystem
{
	public TargetFilterInitSystem()
		: base(null)
	{
	}

	public void Initialize()
	{
		InitTargetFilterConfig();
	}

	private void InitTargetFilterConfig()
	{
		TargetFilterUtils.TargetFilterPrefab.Clear();
		List<TargetFilterConfig> list = CollectionPool<List<TargetFilterConfig>, TargetFilterConfig>.Get();
		TbTargetFilterConfig tbTargetFilterConfig = GetWorld().GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbTargetFilterConfig;
		for (int i = 0; i < tbTargetFilterConfig.DataList.Count; i++)
		{
			TargetFilterConfig targetFilterConfig = tbTargetFilterConfig.DataList[i];
			if (targetFilterConfig.FilterType != 3)
			{
				RegisterFilterPrefabToDataMap(targetFilterConfig);
			}
			else
			{
				list.Add(targetFilterConfig);
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			RegisterFilterPrefabToDataMap(list[j]);
		}
		CollectionPool<List<TargetFilterConfig>, TargetFilterConfig>.Release(list);
	}

	private void RegisterFilterPrefabToDataMap(TargetFilterConfig filterConfig)
	{
		if (TargetFilterUtils.TargetFilterPrefab.ContainsKey(filterConfig.Id))
		{
			Log.Error("[TargetFilter]TargetFilterUtils.TargetFilterPrefab.ContainsKey:" + filterConfig.Id);
			return;
		}
		EFilterType filterType = (EFilterType)filterConfig.FilterType;
		World world = GetWorld();
		switch (filterType)
		{
		case EFilterType.RadiusFilter:
		{
			TargetFilter_Radius oneObject11 = CommonObjectPool.Instance().GetOneObject<TargetFilter_Radius>();
			oneObject11.Init(world, filterConfig);
			TargetFilterUtils.TargetFilterPrefab.Add(filterConfig.Id, oneObject11);
			break;
		}
		case EFilterType.Ring:
		{
			TargetFilter_Ring oneObject10 = CommonObjectPool.Instance().GetOneObject<TargetFilter_Ring>();
			oneObject10.Init(world, filterConfig);
			TargetFilterUtils.TargetFilterPrefab.Add(filterConfig.Id, oneObject10);
			break;
		}
		case EFilterType.EntityTag:
		{
			TargetFilter_EntityTag oneObject9 = CommonObjectPool.Instance().GetOneObject<TargetFilter_EntityTag>();
			oneObject9.Init(world, filterConfig);
			TargetFilterUtils.TargetFilterPrefab.Add(filterConfig.Id, oneObject9);
			break;
		}
		case EFilterType.Composite:
		{
			TargetFilter_Composite oneObject8 = CommonObjectPool.Instance().GetOneObject<TargetFilter_Composite>();
			oneObject8.Init(world, filterConfig);
			TargetFilterUtils.TargetFilterPrefab.Add(filterConfig.Id, oneObject8);
			break;
		}
		case EFilterType.FriendEnemyFilter:
		{
			TargetFilter_FriendEnemy oneObject7 = CommonObjectPool.Instance().GetOneObject<TargetFilter_FriendEnemy>();
			oneObject7.Init(world, filterConfig);
			TargetFilterUtils.TargetFilterPrefab.Add(filterConfig.Id, oneObject7);
			break;
		}
		case EFilterType.TeamRoleFilter:
		{
			TargetFilter_TeamRole oneObject6 = CommonObjectPool.Instance().GetOneObject<TargetFilter_TeamRole>();
			oneObject6.Init(world, filterConfig);
			TargetFilterUtils.TargetFilterPrefab.Add(filterConfig.Id, oneObject6);
			break;
		}
		case EFilterType.SelfFilter:
		{
			TargetFilter_SelfFilter oneObject5 = CommonObjectPool.Instance().GetOneObject<TargetFilter_SelfFilter>();
			oneObject5.Init(world, filterConfig);
			TargetFilterUtils.TargetFilterPrefab.Add(filterConfig.Id, oneObject5);
			break;
		}
		case EFilterType.RoleFilter:
		{
			TargetFilter_RoleFilter oneObject4 = CommonObjectPool.Instance().GetOneObject<TargetFilter_RoleFilter>();
			oneObject4.Init(world, filterConfig);
			TargetFilterUtils.TargetFilterPrefab.Add(filterConfig.Id, oneObject4);
			break;
		}
		case EFilterType.ClientScreenDisk:
		{
			TargetFilter_ScreenDisk oneObject3 = CommonObjectPool.Instance().GetOneObject<TargetFilter_ScreenDisk>();
			oneObject3.Init(world, filterConfig);
			TargetFilterUtils.TargetFilterPrefab.Add(filterConfig.Id, oneObject3);
			break;
		}
		case EFilterType.ColliderBindBase:
			Log.Error($"[TargetFilter]:ColliderBindBase 请勿使用基类配置 {filterConfig.Id}");
			break;
		case EFilterType.ColliderBind_CheckBox:
		{
			TargetFilter_ColliderCheckBox oneObject2 = CommonObjectPool.Instance().GetOneObject<TargetFilter_ColliderCheckBox>();
			oneObject2.Init(world, filterConfig);
			TargetFilterUtils.TargetFilterPrefab.Add(filterConfig.Id, oneObject2);
			break;
		}
		case EFilterType.ColliderBind_CheckCapsule:
			Log.Error($"[TargetFilter]:ColliderBind_CheckCapsule 暂未实现胶囊体类型，占位 {filterConfig.Id}");
			break;
		case EFilterType.ColliderBind_CheckSphere:
		{
			TargetFilter_ColliderCheckSphere oneObject = CommonObjectPool.Instance().GetOneObject<TargetFilter_ColliderCheckSphere>();
			oneObject.Init(world, filterConfig);
			TargetFilterUtils.TargetFilterPrefab.Add(filterConfig.Id, oneObject);
			break;
		}
		}
	}
}
