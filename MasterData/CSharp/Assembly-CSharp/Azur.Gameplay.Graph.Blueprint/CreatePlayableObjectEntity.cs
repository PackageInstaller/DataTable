using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("FBFF88")]
[Name("通用玩法 创建玩法组内单个对象", 0)]
[Category("世界/玩法")]
[Description("根据子对象Index(新架构下则为子对象id)进行创建")]
public class CreatePlayableObjectEntity : WorldFlowNode
{
	private FlowOutput m_success;

	private FlowOutput m_failure;

	private FlowOutput m_OutDirect;

	private ValueInput<int> m_puzzleObjectId;

	private ValueInput<bool> m_WaitCreated;

	private ValueInput<bool> m_AddDistributeAoiWhenCreate;

	private int m_entityId;

	public override string name => "创建玩法组内单个对象[根据Index进行创建]";

	protected override void RegisterPorts()
	{
		AddFlowInput("Creat", OnCreatVisible);
		m_success = AddFlowOutput("Success");
		m_failure = AddFlowOutput("Failure");
		m_OutDirect = AddFlowOutput("对象创建时");
		m_puzzleObjectId = AddValueInput<int>("Index List");
		m_WaitCreated = AddValueInput<bool>("WaitCreated");
		m_AddDistributeAoiWhenCreate = AddValueInput<bool>("玩法停止后仍存在");
		AddValueOutput("Creat Entity", () => m_entityId);
	}

	private void OnCreatVisible(Flow f)
	{
		OnInput(f);
	}

	private void OnInput(Flow f)
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit == null)
		{
			m_failure.Call(f);
			return;
		}
		int value = m_puzzleObjectId.value;
		if (playableUnit.useNewPlayableFramework)
		{
			if (!playableUnit.TryGetPlayableObject(value, out var target) || !(target is PlayableObjectSpawner { sealedUnit: var sealedUnit } playableObjectSpawner))
			{
				m_failure.Call(f);
				return;
			}
			AzurUnitInstanceComponentBase azurUnitInstanceComponentBase = sealedUnit?.GetComponent<AzurUnitInstanceComponentBase>();
			if (azurUnitInstanceComponentBase == null)
			{
				m_failure.Call(f);
				return;
			}
			ValueInput<bool> addDistributeAoiWhenCreate = m_AddDistributeAoiWhenCreate;
			if (addDistributeAoiWhenCreate != null && addDistributeAoiWhenCreate.value)
			{
				playableUnit.AddDistributedAoiItem(playableObjectSpawner);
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
				WaitInstanceCreated(azurUnitInstanceComponentBase);
				return;
			}
			azurUnitInstanceComponentBase.CreateInstance();
			if (m_WaitCreated.value)
			{
				azurUnitInstanceComponentBase.EventOnInstanceCreated -= WaitInstanceCreated;
				azurUnitInstanceComponentBase.EventOnInstanceCreated += WaitInstanceCreated;
			}
			else
			{
				m_success.Call(f);
			}
			return;
		}
		PlayableObject playableObject2 = playableUnit.FindPlayableObject(value);
		if (playableObject2 == null)
		{
			m_failure.Call(f);
			return;
		}
		playableObject2.PreloadHide = false;
		m_entityId = playableObject2.CreateEntity();
		ValueInput<bool> addDistributeAoiWhenCreate2 = m_AddDistributeAoiWhenCreate;
		if (addDistributeAoiWhenCreate2 != null && addDistributeAoiWhenCreate2.value)
		{
			playableUnit.AddDistributedAoiItem(playableObject2);
		}
		if (m_OutDirect.isConnected)
		{
			playableObject2.OnEntityCreated -= OnEntityCreated;
			playableObject2.OnEntityCreated += OnEntityCreated;
		}
		if (playableObject2.IsEnemyGroup())
		{
			m_success.Call(f);
		}
		else if (!m_WaitCreated.value || (playableObject2.entity != null && playableObject2.entityId != 0))
		{
			m_entityId = playableObject2.entityId;
			if (m_OutDirect.isConnected)
			{
				OnEntityCreated(playableObject2);
			}
			m_success.Call(f);
		}
		else
		{
			playableObject2.OnEntityCreated -= WaitEntityCreated;
			playableObject2.OnEntityCreated += WaitEntityCreated;
		}
	}

	private void OnEntityCreated(PlayableObject playable)
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit == null || playableUnit.useNewPlayableFramework)
		{
			return;
		}
		int value = m_puzzleObjectId.value;
		PlayableObject playableObject2 = playableUnit.FindPlayableObject(value);
		if (playableObject2 == null)
		{
			return;
		}
		m_entityId = playableObject2.entityId;
		if (m_entityId == 0)
		{
			if (playableObject2.entity == null)
			{
				return;
			}
			m_entityId = playableObject2.entity.data.entityId;
		}
		m_OutDirect.Call(Flow.New);
	}

	private void OnInstanceCreated(AzurUnitInstanceComponentBase instanceComponentBase)
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit != null && playableUnit.useNewPlayableFramework)
		{
			if (instanceComponentBase is WorldUnitInstanceComponent worldUnitInstanceComponent)
			{
				m_entityId = (worldUnitInstanceComponent.entityHandle?.GetData<AliveData>()?.entityId).GetValueOrDefault();
			}
			else if (instanceComponentBase is EnemyGroupInstanceComponent enemyGroupInstanceComponent)
			{
				m_entityId = (enemyGroupInstanceComponent.enemyGroup?.GetEnemyUnitByEnemyIndex(0)?.Entity?.GetData<AliveData>()?.entityId).GetValueOrDefault();
			}
			m_OutDirect.Call(default);
		}
	}

	private void WaitEntityCreated(PlayableObject playable)
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit == null || playableUnit.useNewPlayableFramework)
		{
			return;
		}
		int value = m_puzzleObjectId.value;
		PlayableObject playableObject2 = playableUnit.FindPlayableObject(value);
		if (playableObject2 == null)
		{
			return;
		}
		playableObject2.OnEntityCreated -= WaitEntityCreated;
		m_entityId = playableObject2.entityId;
		if (m_entityId == 0)
		{
			if (playableObject2.entity == null)
			{
				return;
			}
			m_entityId = playableObject2.entity.data.entityId;
		}
		m_success.Call(Flow.New);
	}

	private void WaitInstanceCreated(AzurUnitInstanceComponentBase instanceComponentBase)
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit != null && playableUnit.useNewPlayableFramework && instanceComponentBase.belongObject != null)
		{
			instanceComponentBase.EventOnInstanceCreated -= WaitInstanceCreated;
			if (instanceComponentBase is WorldUnitInstanceComponent worldUnitInstanceComponent)
			{
				m_entityId = (worldUnitInstanceComponent.entityHandle?.GetData<AliveData>()?.entityId).GetValueOrDefault();
			}
			else if (instanceComponentBase is EnemyGroupInstanceComponent enemyGroupInstanceComponent)
			{
				m_entityId = (enemyGroupInstanceComponent.enemyGroup?.GetEnemyUnitByEnemyIndex(0)?.Entity?.GetData<AliveData>()?.entityId).GetValueOrDefault();
			}
			m_success.Call(Flow.New);
		}
	}

	protected override void OnStop()
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit == null)
		{
			return;
		}
		int value = m_puzzleObjectId.value;
		if (playableUnit.useNewPlayableFramework)
		{
			if (playableUnit.TryGetPlayableObject(value, out var target) && target is PlayableObjectSpawner { sealedUnit: var sealedUnit })
			{
				AzurUnitInstanceComponentBase azurUnitInstanceComponentBase = sealedUnit?.GetComponent<AzurUnitInstanceComponentBase>();
				if (azurUnitInstanceComponentBase != null)
				{
					azurUnitInstanceComponentBase.EventOnInstanceCreated -= WaitInstanceCreated;
					azurUnitInstanceComponentBase.EventOnInstanceCreated -= OnInstanceCreated;
				}
			}
		}
		else
		{
			PlayableObject playableObject2 = playableUnit.FindPlayableObject(value);
			if (playableObject2 != null)
			{
				playableObject2.OnEntityCreated -= WaitEntityCreated;
				playableObject2.OnEntityCreated -= OnEntityCreated;
			}
		}
	}
}
