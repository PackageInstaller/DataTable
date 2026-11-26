using System.Collections.Generic;
using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine.Pool;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("ffdd74")]
[Name("通用玩法 创建玩法组内多个对象【根据Tag】", 0)]
[Category("世界/玩法")]
[Description("根据tag创建玩法子对象，可能是spawner或者是怪物组")]
public class CreatePlayableObjectEntitiesWithTag : WorldFlowNode
{
	[Name("多个", 0)]
	[GatherPortsCallback]
	public bool m_IsList = true;

	private FlowOutput m_Out;

	private FlowOutput m_OutDirect;

	private ValueInput<string> m_InitTag;

	private ValueInput<List<string>> m_Tags;

	private List<int> m_PlayableObjectIds = new List<int>();

	private ValueInput<bool> m_IsWaitCreate;

	private List<int> m_CreatePlayableObjectIds = new List<int>();

	private ValueInput<bool> m_AddDistributeAoiWhenCreate;

	private EntityHandle m_EntityHandle;

	private int m_Id;

	private string m_Tag;

	private bool isCreate;

	private Flow m_F;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		AddFlowInput("停止单个对象创建监听", OnStopOutDirect);
		m_Out = AddFlowOutput("Out");
		m_OutDirect = AddFlowOutput("单个对象创建时");
		if (m_IsList)
		{
			m_Tags = AddValueInput<List<string>>("TagList");
		}
		else
		{
			m_InitTag = AddValueInput<string>("Tag");
		}
		m_IsWaitCreate = AddValueInput<bool>("isWaitCreate");
		m_AddDistributeAoiWhenCreate = AddValueInput<bool>("玩法停止后仍存在");
		AddValueOutput("Entity(单个对象创建时)", () => m_EntityHandle);
		AddValueOutput("Index(单个对象创建时)", () => m_Id);
		AddValueOutput("Tag(单个对象创建时)", () => m_Tag);
		AddValueOutput("IndexList", () => m_PlayableObjectIds);
		AddValueOutput("IndexListCount", () => m_PlayableObjectIds.Count);
	}

	private void OnFlowInput(Flow f)
	{
		if (m_IsList)
		{
			if (m_Tags.value == null)
			{
				return;
			}
		}
		else if (string.IsNullOrEmpty(m_InitTag.value))
		{
			return;
		}
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit == null)
		{
			return;
		}
		m_F = f;
		m_PlayableObjectIds.Clear();
		m_CreatePlayableObjectIds.Clear();
		isCreate = false;
		if (m_IsList)
		{
			foreach (string item in m_Tags.value)
			{
				if (!string.IsNullOrEmpty(item))
				{
					HandleCreateObjWithTag(item, playableUnit);
				}
			}
		}
		else
		{
			HandleCreateObjWithTag(m_InitTag.value, playableUnit);
		}
		isCreate = true;
		if (!m_IsWaitCreate.value || m_CreatePlayableObjectIds.Count == 0)
		{
			m_Out.Call(f);
		}
	}

	private void HandleCreateObjWithTag(string tag, PlayableUnit playableUnit)
	{
		bool flag = m_AddDistributeAoiWhenCreate?.value ?? false;
		if (playableUnit.useNewPlayableFramework)
		{
			List<PlayableObjectBase> resultList = CollectionPool<List<PlayableObjectBase>, PlayableObjectBase>.Get();
			resultList.Clear();
			if (!playableUnit.TryGetPlayableObjects(tag, ref resultList))
			{
				CollectionPool<List<PlayableObjectBase>, PlayableObjectBase>.Release(resultList);
				return;
			}
			foreach (PlayableObjectBase item in resultList)
			{
				if (!(item is PlayableObjectSpawner { sealedUnit: var sealedUnit } playableObjectSpawner))
				{
					continue;
				}
				AzurUnitInstanceComponentBase azurUnitInstanceComponentBase = sealedUnit?.GetComponent<AzurUnitInstanceComponentBase>();
				if (azurUnitInstanceComponentBase == null)
				{
					continue;
				}
				m_PlayableObjectIds.Add(item.id);
				if (flag)
				{
					playableUnit.AddDistributedAoiItem(item);
				}
				if (m_OutDirect.isConnected)
				{
					azurUnitInstanceComponentBase.EventOnInstanceCreated -= OnInstanceCreated;
					azurUnitInstanceComponentBase.EventOnInstanceCreated += OnInstanceCreated;
				}
				if (azurUnitInstanceComponentBase.createState != EPlayableObjInstanceCreateState.Idle && azurUnitInstanceComponentBase.createState != EPlayableObjInstanceCreateState.Destroy)
				{
					(playableObjectSpawner.sealedUnit?.GetComponent<AzurUnitVisibleComponent>())?.SetVisible(show: true, EEntityHideSource.PlayablePreloadHide);
				}
				if (azurUnitInstanceComponentBase.createState == EPlayableObjInstanceCreateState.Created)
				{
					if (m_OutDirect.isConnected)
					{
						OnInstanceCreated(azurUnitInstanceComponentBase);
					}
					continue;
				}
				azurUnitInstanceComponentBase.CreateInstance();
				if (m_IsWaitCreate.value && azurUnitInstanceComponentBase.createState != EPlayableObjInstanceCreateState.Created)
				{
					m_CreatePlayableObjectIds.Add(item.id);
					azurUnitInstanceComponentBase.EventOnInstanceCreated -= OnInstanceWaitCreated;
					azurUnitInstanceComponentBase.EventOnInstanceCreated += OnInstanceWaitCreated;
				}
			}
			CollectionPool<List<PlayableObjectBase>, PlayableObjectBase>.Release(resultList);
			return;
		}
		foreach (PlayableObject item2 in playableUnit.FindPlayableObjects(tag))
		{
			m_PlayableObjectIds.Add(item2.id);
			if (m_OutDirect.isConnected)
			{
				item2.OnEntityCreated -= OnEntityCreated;
				item2.OnEntityCreated += OnEntityCreated;
			}
			if (item2.entity != null)
			{
				item2.SetVisible(show: true, EEntityHideSource.PlayablePreloadHide);
				if (m_OutDirect.isConnected)
				{
					OnEntityCreated(item2);
				}
				continue;
			}
			item2.CreateEntity();
			if (flag)
			{
				playableUnit.AddDistributedAoiItem(item2);
			}
			if (m_IsWaitCreate.value && item2.isCreating)
			{
				m_CreatePlayableObjectIds.Add(item2.id);
				item2.OnEntityCreated += OnEntityWaitCreated;
			}
		}
	}

	private void OnStopOutDirect(Flow f)
	{
		if (m_IsList)
		{
			if (m_Tags.value == null)
			{
				return;
			}
		}
		else if (string.IsNullOrEmpty(m_InitTag.value))
		{
			return;
		}
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit == null)
		{
			return;
		}
		m_F = f;
		m_PlayableObjectIds.Clear();
		m_CreatePlayableObjectIds.Clear();
		isCreate = false;
		if (m_IsList)
		{
			foreach (string item in m_Tags.value)
			{
				if (!string.IsNullOrEmpty(item))
				{
					HandleStopCreateObjWithTag(item, playableUnit);
				}
			}
			return;
		}
		HandleStopCreateObjWithTag(m_InitTag.value, playableUnit);
	}

	private void HandleStopCreateObjWithTag(string tag, PlayableUnit playableUnit)
	{
		if (playableUnit.useNewPlayableFramework)
		{
			List<PlayableObjectBase> resultList = CollectionPool<List<PlayableObjectBase>, PlayableObjectBase>.Get();
			resultList.Clear();
			if (!playableUnit.TryGetPlayableObjects(tag, ref resultList))
			{
				CollectionPool<List<PlayableObjectBase>, PlayableObjectBase>.Release(resultList);
				return;
			}
			foreach (PlayableObjectBase item in resultList)
			{
				if (item is PlayableObjectSpawner { sealedUnit: var sealedUnit })
				{
					AzurUnitInstanceComponentBase azurUnitInstanceComponentBase = sealedUnit?.GetComponent<AzurUnitInstanceComponentBase>();
					if (azurUnitInstanceComponentBase != null)
					{
						azurUnitInstanceComponentBase.EventOnInstanceCreated -= OnInstanceCreated;
					}
				}
			}
			CollectionPool<List<PlayableObjectBase>, PlayableObjectBase>.Release(resultList);
			return;
		}
		foreach (PlayableObject item2 in playableUnit.FindPlayableObjects(tag))
		{
			item2.OnEntityCreated -= OnEntityCreated;
		}
	}

	private void OnEntityWaitCreated(PlayableObject playable)
	{
		if (PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _) != null)
		{
			playable.OnEntityCreated -= OnEntityWaitCreated;
			m_CreatePlayableObjectIds.Remove(playable.id);
			if (isCreate && m_CreatePlayableObjectIds.Count == 0)
			{
				m_Out.Call(m_F);
			}
		}
	}

	private void OnInstanceWaitCreated(AzurUnitInstanceComponentBase instanceComponentBase)
	{
		if (PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _) != null && instanceComponentBase.belongObject != null)
		{
			m_CreatePlayableObjectIds.Remove(instanceComponentBase.belongObject.id);
			instanceComponentBase.EventOnInstanceCreated -= OnInstanceWaitCreated;
			if (isCreate && m_CreatePlayableObjectIds.Count == 0)
			{
				m_Out.Call(m_F);
			}
		}
	}

	private void OnEntityCreated(PlayableObject playableObj)
	{
		if (PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _) != null)
		{
			m_Id = playableObj.id;
			m_Tag = playableObj.tag;
			if (playableObj.IsEnemyGroup())
			{
				m_EntityHandle = playableObj.enemyGroup?.GetEnemyUnitByEnemyIndex(0)?.Entity;
			}
			else
			{
				m_EntityHandle = playableObj.entityHandle;
			}
			m_OutDirect.Call(default);
		}
	}

	private void OnInstanceCreated(AzurUnitInstanceComponentBase instanceComponentBase)
	{
		if (PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _) != null)
		{
			m_Id = instanceComponentBase.belongObject.id;
			m_Tag = instanceComponentBase.belongObject.tag;
			if (instanceComponentBase is WorldUnitInstanceComponent worldUnitInstanceComponent)
			{
				m_EntityHandle = worldUnitInstanceComponent.entityHandle;
			}
			else if (instanceComponentBase is EnemyGroupInstanceComponent enemyGroupInstanceComponent)
			{
				m_EntityHandle = enemyGroupInstanceComponent.enemyGroup?.GetEnemyUnitByEnemyIndex(0)?.Entity;
			}
			m_OutDirect.Call(default);
		}
	}
}
