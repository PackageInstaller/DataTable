using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class BossProgressPanelController : APanelController
{
	private MonoBossProgressPanelController monoData;

	private List<BossProgressTemplateItemView> m_listItemView;

	private List<BossProgressTemplateItemView> m_listItemViewPool;

	private HudState _hudState = HudState.TimelineHideUI;

	protected override void OnOpen()
	{
		Signals.Get<ShowAIBossHudPanelSignal>().AddListener(InitHudInfo);
		Signals.Get<CloseAIBossHudPanelSignal>().AddListener(CloseHudInfo);
		monoData.groupRoot.gameObject.SetActive(value: false);
		AddUpdate();
		m_listItemView = CollectionPool<List<BossProgressTemplateItemView>, BossProgressTemplateItemView>.Get();
		m_listItemViewPool = CollectionPool<List<BossProgressTemplateItemView>, BossProgressTemplateItemView>.Get();
		foreach (IEntityActor item in MonoSingleton<UIViewManager>.Instance.GetWorld().GetAllEntityActor())
		{
			EntityActor entityActor = item as EntityActor;
			if (entityActor != null && entityActor.OwnerEntity != null && MonsterUtility.IsBossType(entityActor.OwnerEntity))
			{
				FAIHudInfo info = new FAIHudInfo
				{
					OwnerEntityId = entityActor.OwnerEntity.ID
				};
				InitHudInfo(info);
			}
		}
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
	}

	protected override void OnClose()
	{
		Signals.Get<ShowAIBossHudPanelSignal>().RemoveListener(InitHudInfo);
		Signals.Get<CloseAIBossHudPanelSignal>().RemoveListener(CloseHudInfo);
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (m_listItemView != null)
		{
			foreach (BossProgressTemplateItemView item in m_listItemView)
			{
				Entity entity = world?.GetEntity(item.entityId);
				if (entity != null)
				{
					world?.GetService<IMessageSystem>("MessageService").DoBroadCast(1012u, entity);
				}
				item.OnRecycle();
			}
			CollectionPool<List<BossProgressTemplateItemView>, BossProgressTemplateItemView>.Release(m_listItemView);
			m_listItemView = null;
		}
		if (m_listItemViewPool != null)
		{
			CollectionPool<List<BossProgressTemplateItemView>, BossProgressTemplateItemView>.Release(m_listItemViewPool);
			m_listItemViewPool = null;
		}
		monoData.listBoss.IdleAll();
		RemoveUpdate();
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
	}

	protected override void OnUpdate()
	{
		float deltaTime = Time.deltaTime;
		foreach (BossProgressTemplateItemView item in m_listItemView)
		{
			item.DoRefresh(deltaTime);
		}
	}

	public void InitHudInfo(FAIHudInfo info)
	{
		foreach (BossProgressTemplateItemView item in m_listItemView)
		{
			if (item.entityId == info.OwnerEntityId)
			{
				item.OnRecycle();
				item.OnCreate(info.OwnerEntityId);
				return;
			}
		}
		monoData.groupRoot.gameObject.SetActive(value: true);
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		Entity entity = world?.GetEntity(info.OwnerEntityId);
		if (entity != null)
		{
			world?.GetService<IMessageSystem>("MessageService").DoBroadCast(1011u, entity);
		}
		BossProgressTemplateItemView bossProgressTemplateItemView = null;
		if (m_listItemViewPool.Count > 0)
		{
			bossProgressTemplateItemView = m_listItemViewPool.get_Item(0);
			m_listItemViewPool.RemoveAt(0);
		}
		else
		{
			bossProgressTemplateItemView = monoData.listBoss.AddListItem().GetComponent<BossProgressTemplateItemView>();
		}
		if (bossProgressTemplateItemView != null)
		{
			bossProgressTemplateItemView.OnCreate(info.OwnerEntityId);
			bossProgressTemplateItemView.SetActive(bValue: true);
		}
		m_listItemView.Add(bossProgressTemplateItemView);
	}

	private void CloseHudInfo(FAIHudInfo info)
	{
		for (int num = m_listItemView.Count - 1; num >= 0; num--)
		{
			BossProgressTemplateItemView bossProgressTemplateItemView = m_listItemView.get_Item(num);
			if (bossProgressTemplateItemView.entityId == info.OwnerEntityId)
			{
				bossProgressTemplateItemView.OnRecycle();
				bossProgressTemplateItemView.SetActive(bValue: false);
				m_listItemView.RemoveAt(num);
				m_listItemViewPool.Add(bossProgressTemplateItemView);
			}
		}
	}

	public override void OnMonitoredHudStateChange()
	{
		if (!MonoSingleton<UIViewManager>.Instance.CheckCanShow(ScreenId))
		{
			Hide();
		}
		else
		{
			Show();
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = gameObject.GetComponent<MonoBossProgressPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
