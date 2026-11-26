using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.Item;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleBossBuffBar : UIModule, IUpdateSystem
{
	private const string LAYOUT = "layout";

	private static readonly (int configId, string bindKey)[] CONFIG_BIND_KEYS = new (int, string)[1] { (400085021, "goldenCell") };

	private RectTransform m_layout;

	private Dictionary<int, RectTransform> m_cellPrefabByConfigId = new Dictionary<int, RectTransform>();

	private Dictionary<int, BattleBossBuffBar> m_nodeByConfigId = new Dictionary<int, BattleBossBuffBar>();

	private Dictionary<int, BattleBossBuffBar> m_nodePool = new Dictionary<int, BattleBossBuffBar>();

	private List<BattleBossBuffBar> m_dismissingNodes = new List<BattleBossBuffBar>();

	private List<BattleBossBuffBar> m_pendingRelease = new List<BattleBossBuffBar>();

	private EntityHandle m_listeningHero;

	private int m_elementMonitorId = -1;

	public override void BindComponent()
	{
		base.BindComponent();
		m_layout = bind.GetComponent<RectTransform>("layout");
		(int, string)[] cONFIG_BIND_KEYS = CONFIG_BIND_KEYS;
		for (int i = 0; i < cONFIG_BIND_KEYS.Length; i++)
		{
			var (key, key2) = cONFIG_BIND_KEYS[i];
			m_cellPrefabByConfigId.set_Item(key, bind.GetComponent<RectTransform>(key2));
		}
	}

	public override void Created()
	{
	}

	public override void OnOpen()
	{
		EventManager.AddEvent(EEventType.SwitchControlEntity, OnSwitchControlEntity);
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		RegisterHeroElementListeners(controllingHeroEntity);
		SyncExistingElements(controllingHeroEntity);
	}

	public void OnUpdate(float deltaTime)
	{
		foreach (KeyValuePair<int, BattleBossBuffBar> item in m_nodeByConfigId)
		{
			item.Value.Tick(deltaTime);
		}
		foreach (BattleBossBuffBar dismissingNode in m_dismissingNodes)
		{
			dismissingNode.Tick(deltaTime);
		}
		if (m_pendingRelease.Count <= 0)
		{
			return;
		}
		foreach (BattleBossBuffBar item2 in m_pendingRelease)
		{
			m_dismissingNodes.Remove(item2);
			ReleaseNode(item2);
		}
		m_pendingRelease.Clear();
	}

	private BattleBossBuffBar AcquireNode(int configId)
	{
		if (m_nodePool.TryGetValue(configId, out var value))
		{
			if (m_dismissingNodes.Contains(value))
			{
				value.onDismissed = null;
				m_dismissingNodes.Remove(value);
				m_pendingRelease.Remove(value);
			}
			value.gameObject.SetActive(value: true);
			UIEntityRegistry.RunBevSystem(value, EUIStatus.Opened);
			UIEntityRegistry.RunBevSystem(value, EUIStatus.Showed);
			value.PlayIn();
			return value;
		}
		BattleBossBuffBar battleBossBuffBar = new BattleBossBuffBar();
		GameObject gameObject = Object.Instantiate(m_cellPrefabByConfigId.get_Item(configId).gameObject, m_layout);
		battleBossBuffBar.Initialize(gameObject);
		gameObject.SetActive(value: true);
		UIEntityRegistry.RunBevSystem(battleBossBuffBar, EUIStatus.Opened);
		UIEntityRegistry.RunBevSystem(battleBossBuffBar, EUIStatus.Showed);
		m_nodePool.set_Item(configId, battleBossBuffBar);
		battleBossBuffBar.PlayIn();
		return battleBossBuffBar;
	}

	private void ReleaseNode(BattleBossBuffBar node)
	{
		UIEntityRegistry.RunBevSystem(node, EUIStatus.Closed);
		node.gameObject.SetActive(value: false);
	}

	private void OnSwitchControlEntity(EEventType type, BaseEventArgs args)
	{
		UnregisterHeroElementListeners(m_listeningHero);
		ReturnAllNodesToPool();
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		RegisterHeroElementListeners(controllingHeroEntity);
		SyncExistingElements(controllingHeroEntity);
	}

	private void RegisterHeroElementListeners(EntityHandle hero)
	{
		AliveEntity aliveEntity = hero?.GetEntity<AliveEntity>();
		if (aliveEntity?.data != null)
		{
			m_listeningHero = hero;
			m_elementMonitorId = ElementMonitorManager.RegisterCheck(aliveEntity.data.entityId, (ElementSnapshot snap) => m_cellPrefabByConfigId.ContainsKey(snap.elementId), OnElementAdded, OnElementRemoved);
			aliveEntity.handler.elementEventHandler.RegisterElementEventHandler(OnElementChanged);
		}
	}

	private void UnregisterHeroElementListeners(EntityHandle hero)
	{
		AliveEntity aliveEntity = hero?.GetEntity<AliveEntity>();
		if (aliveEntity?.data != null)
		{
			if (m_elementMonitorId >= 0)
			{
				ElementMonitorManager.UnRegisterCheck(aliveEntity.data.entityId, m_elementMonitorId);
				m_elementMonitorId = -1;
			}
			aliveEntity.handler.elementEventHandler.UnRegisterElementEventHandle(OnElementChanged);
			m_listeningHero = null;
		}
	}

	private void OnElementAdded(ElementSnapshot snapshot)
	{
		int elementId = snapshot.elementId;
		if (m_cellPrefabByConfigId.ContainsKey(elementId) && !m_nodeByConfigId.ContainsKey(elementId))
		{
			BaseElement baseElement = (m_listeningHero?.GetEntity<AliveEntity>())?.data.elementProperty.GetExistByUniqueId(snapshot.uniqueId);
			if (baseElement != null)
			{
				BattleBossBuffBar battleBossBuffBar = AcquireNode(elementId);
				m_nodeByConfigId.set_Item(elementId, battleBossBuffBar);
				battleBossBuffBar.SetFillAmount((float)baseElement.numberLayers / 100f);
			}
		}
	}

	private void OnElementRemoved(ElementSnapshot snapshot)
	{
		int elementId = snapshot.elementId;
		if (m_nodeByConfigId.TryGetValue(elementId, out var node))
		{
			m_nodeByConfigId.Remove(elementId);
			m_dismissingNodes.Add(node);
			node.onDismissed = () =>
			{
				m_pendingRelease.Add(node);
			};
			node.RequestDismiss();
		}
	}

	private void OnElementChanged(ElementEventInfo info)
	{
		if (info.numberLayers > 0 && m_nodeByConfigId.TryGetValue(info.configId, out var value))
		{
			value.SetFillAmount((float)info.numberLayers / 100f);
		}
	}

	private void SyncExistingElements(EntityHandle hero)
	{
		AliveEntity aliveEntity = hero?.GetEntity<AliveEntity>();
		if (aliveEntity == null)
		{
			return;
		}
		foreach (int key in m_cellPrefabByConfigId.Keys)
		{
			BaseElement existElement = aliveEntity.data.elementProperty.GetExistElement(key);
			if (existElement != null && !m_nodeByConfigId.ContainsKey(key))
			{
				BattleBossBuffBar battleBossBuffBar = AcquireNode(key);
				m_nodeByConfigId.set_Item(key, battleBossBuffBar);
				battleBossBuffBar.SetFillAmount((float)existElement.numberLayers / 100f);
			}
		}
	}

	private void ReturnAllNodesToPool()
	{
		foreach (KeyValuePair<int, BattleBossBuffBar> item in m_nodeByConfigId)
		{
			ReleaseNode(item.Value);
		}
		m_nodeByConfigId.Clear();
		foreach (BattleBossBuffBar dismissingNode in m_dismissingNodes)
		{
			dismissingNode.onDismissed = null;
			ReleaseNode(dismissingNode);
		}
		m_dismissingNodes.Clear();
		m_pendingRelease.Clear();
	}

	private void DestroyAllNodes()
	{
		foreach (KeyValuePair<int, BattleBossBuffBar> item in m_nodePool)
		{
			item.Value.onDismissed = null;
			UIEntityRegistry.RunBevSystem(item.Value, EUIStatus.Closed);
			Object.Destroy(item.Value.gameObject);
		}
		m_nodePool.Clear();
		m_nodeByConfigId.Clear();
		m_dismissingNodes.Clear();
		m_pendingRelease.Clear();
	}

	public override void OnClose()
	{
		EventManager.RemoveEvent(EEventType.SwitchControlEntity, OnSwitchControlEntity);
		UnregisterHeroElementListeners(m_listeningHero);
		DestroyAllNodes();
		moduleCtrl?.CloseAllSubModules();
	}
}
