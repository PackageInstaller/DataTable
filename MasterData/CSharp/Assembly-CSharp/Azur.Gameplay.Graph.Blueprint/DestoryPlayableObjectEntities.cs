using System.Collections.Generic;
using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.Interface;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("ffd040")]
[Name("通用玩法 销毁玩法组内对象", 0)]
[HasRefreshButton]
[Category("世界/玩法")]
[Description("根据index删除玩法子对象，可能是spawner或者是怪物组,index传入-1则自动找当前蓝图子对象")]
public class DestoryPlayableObjectEntities : WorldFlowNode
{
	[Name("多个", 0)]
	[GatherPortsCallback]
	public bool m_IsList;

	[Name("使用Tag", 0)]
	[GatherPortsCallback]
	public bool m_IsTag;

	[Name("假的开关(无视)", 0)]
	[GatherPortsCallback]
	public bool isDissolveEntity;

	[Name("溶解效果时长", 0)]
	[GatherPortsCallback]
	public float dissolveEntityTime = 2f;

	private FlowOutput m_Out;

	private FlowOutput m_Destroyed;

	private ValueInput<int> m_Index;

	private ValueInput<List<int>> m_Indexs;

	private ValueInput<string> m_Tag;

	private ValueInput<List<string>> m_Tags;

	private List<int> m_PlayableObjectIds = new List<int>();

	private int m_DestroyedEntityId;

	private Dictionary<int, uint> m_DissolveTimerDict = new Dictionary<int, uint>();

	private Dictionary<int, IPlayableObject> m_PlayableObjectDict = new Dictionary<int, IPlayableObject>();

	public override string name => "通用玩法 销毁玩法组内对象 " + (m_IsList ? "[多个]" : "[单个]") + (m_IsTag ? "[根据Tag]" : "[根据Index]");

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		m_Out = AddFlowOutput("Out");
		if (m_IsTag)
		{
			if (m_IsList)
			{
				m_Tags = AddValueInput<List<string>>("TagList");
			}
			else
			{
				m_Tag = AddValueInput<string>("Tag");
			}
		}
		else if (m_IsList)
		{
			m_Indexs = AddValueInput<List<int>>("IndexList");
		}
		else
		{
			m_Index = AddValueInput<int>("Index");
		}
		if (!m_IsList && !m_IsTag)
		{
			m_Destroyed = AddFlowOutput("destroyed");
		}
		AddValueOutput("DestroyIndexList", () => m_PlayableObjectIds);
	}

	protected override void OnStop()
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit != null)
		{
			int index = m_Index?.value ?? (-1);
			PlayableObject playableObject2 = playableUnit.FindPlayableObject(index);
			if (playableObject2 != null)
			{
				playableObject2.OnEntityDestroyed -= OnEntityDestroyed;
			}
		}
		if (m_DissolveTimerDict.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<int, uint> item in m_DissolveTimerDict)
		{
			if (item.Value != 0)
			{
				InvokeManager.Cancel(item.Value);
				if (m_PlayableObjectDict.TryGetValue(item.Key, out var value))
				{
					value?.DestroyInstance();
				}
			}
		}
		m_DissolveTimerDict.Clear();
		m_PlayableObjectDict.Clear();
	}

	private void OnFlowInput(Flow f)
	{
		PlayableUnit playableUnitWithIPlayableObject = PlayableGraphHelper.GetPlayableUnitWithIPlayableObject(graphTarget, out var iPlayableObject);
		if (playableUnitWithIPlayableObject == null)
		{
			return;
		}
		if (m_PlayableObjectDict == null)
		{
			m_PlayableObjectDict = new Dictionary<int, IPlayableObject>();
		}
		if (m_DissolveTimerDict == null)
		{
			m_DissolveTimerDict = new Dictionary<int, uint>();
		}
		m_PlayableObjectIds.Clear();
		m_DestroyedEntityId = 0;
		if (m_IsTag)
		{
			if (m_IsList)
			{
				if (m_Tags.value != null)
				{
					foreach (string item in m_Tags.value)
					{
						if (string.IsNullOrEmpty(item))
						{
							continue;
						}
						List<IPlayableObject> resultList = new List<IPlayableObject>();
						playableUnitWithIPlayableObject.FindIPlayableObjects(item, ref resultList);
						foreach (IPlayableObject item2 in resultList)
						{
							m_PlayableObjectIds.Add(item2.id);
							DissolveDestroyEntity(item2);
						}
					}
				}
			}
			else if (m_Tag.value != null)
			{
				List<IPlayableObject> resultList2 = new List<IPlayableObject>();
				playableUnitWithIPlayableObject.FindIPlayableObjects(m_Tag.value, ref resultList2);
				foreach (IPlayableObject item3 in resultList2)
				{
					m_PlayableObjectIds.Add(item3.id);
					DissolveDestroyEntity(item3);
				}
			}
		}
		else if (m_IsList)
		{
			if (m_Indexs.value != null)
			{
				foreach (int item4 in m_Indexs.value)
				{
					IPlayableObject playableObject = playableUnitWithIPlayableObject.FindIPlayableObject(item4);
					if (playableObject != null)
					{
						m_PlayableObjectIds.Add(playableObject.id);
						DissolveDestroyEntity(playableObject);
					}
				}
			}
		}
		else
		{
			IPlayableObject playableObject2 = ((m_Index.value != -1) ? playableUnitWithIPlayableObject.FindIPlayableObject(m_Index.value) : iPlayableObject);
			if (playableObject2 != null)
			{
				m_PlayableObjectIds.Add(playableObject2.id);
				EnemyGroupUnit enemyGroupUnit;
				if (playableObject2.TryGetWorldEntity(out var entityHandle))
				{
					if (playableObject2 is PlayableObject playableObject3)
					{
						playableObject3.OnEntityDestroyed -= OnEntityDestroyed;
						playableObject3.OnEntityDestroyed += OnEntityDestroyed;
					}
					else if (playableObject2 is PlayableObjectBase playableObject4)
					{
						playableObject4.RegisterInstanceDestroyCallback(OnPlayableObjectInstanceDestroy);
					}
					m_DestroyedEntityId = entityHandle.GetData<BaseData>().entityId;
					DissolveDestroyEntity(playableObject2);
				}
				else if (playableObject2.TryGetEnemyGroupUnit(out enemyGroupUnit))
				{
					if (playableObject2 is PlayableObject playableObject5)
					{
						playableObject5.OnEnemyGroupDestroy -= OnEnemyGroupDestroyed;
						playableObject5.OnEnemyGroupDestroy += OnEnemyGroupDestroyed;
					}
					else if (playableObject2 is PlayableObjectBase playableObject6)
					{
						playableObject6.RegisterInstanceDestroyCallback(OnPlayableObjectInstanceDestroy);
					}
					DissolveDestroyEntity(playableObject2);
				}
				else
				{
					m_Destroyed.Call(default);
				}
			}
		}
		m_Out.Call(f);
	}

	private void DissolveDestroyEntity(IPlayableObject playableObject)
	{
		if (playableObject == null || (m_DissolveTimerDict.TryGetValue(playableObject.id, out var value) && value != 0))
		{
			return;
		}
		if (!playableObject.TryGetWorldEntity(out var entityHandle))
		{
			playableObject.DestroyInstance();
			return;
		}
		int aoiSid = playableObject.GetAoiItemSid();
		if (aoiSid == 0)
		{
			playableObject?.DestroyInstance();
			return;
		}
		m_PlayableObjectDict.set_Item(playableObject.id, playableObject);
		m_DissolveTimerDict.set_Item(playableObject.id, WorldHelper.DissolveEntity(entityHandle, destroy: false, dissolveEntityTime, isShow: false, EEntityHideSource.BluePrintCommon, () =>
		{
			if (playableObject.GetAoiItemSid() == aoiSid)
			{
				m_PlayableObjectDict.Remove(playableObject.id);
				m_DissolveTimerDict.Remove(playableObject.id);
				playableObject.DestroyInstance();
			}
		}));
		if (m_DissolveTimerDict.get_Item(playableObject.id) == 0)
		{
			playableObject?.DestroyInstance();
		}
	}

	private void OnEntityDestroyed(PlayableObject playableObject, int destroyedEntityId)
	{
		playableObject.OnEntityDestroyed -= OnEntityDestroyed;
		if (playableObject.id == m_Index.value && destroyedEntityId == m_DestroyedEntityId)
		{
			m_DestroyedEntityId = 0;
			OnFlowDestroyed();
		}
	}

	private void OnEnemyGroupDestroyed(PlayableObject playableObject)
	{
		playableObject.OnEnemyGroupDestroy -= OnEnemyGroupDestroyed;
		if (playableObject.id == m_Index.value)
		{
			m_DestroyedEntityId = 0;
			OnFlowDestroyed();
		}
	}

	private void OnPlayableObjectInstanceDestroy(AzurUnitInstanceComponentBase instanceComp)
	{
		instanceComp.EventOnInstanceDestroy -= OnPlayableObjectInstanceDestroy;
		if (instanceComp.belongObject.id == m_Index.value)
		{
			m_DestroyedEntityId = 0;
			OnFlowDestroyed();
		}
	}

	private void OnFlowDestroyed()
	{
		m_Destroyed.Call(Flow.New);
	}
}
