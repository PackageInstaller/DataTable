using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class ElementListComponent3D : CommonBarComponent3D
{
	public List<ElementList.ElementInfo> elementList;

	public LTextMeshProUGUI levelText;

	public override void Init(IHeadInfoComponent parent)
	{
		AliveEntity entity = m_aliveEntity.GetEntity<AliveEntity>();
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.HeroLevelChange, OnEventPlayerLevelChange);
		AzurWorld.formationMgr.RegisterEvent(EFormationEvent.ESyncFormationServerData, OnSyncFormationServerData);
		entity.handler.onLevalChangeHandler.Add(OnLevelChange);
		m_parent = parent;
		AliveData data = entity.data;
		List<int> list = null;
		if (data.entityType == EEntityType.Monster && data is MonsterData { config: var config } monsterData)
		{
			list = config.GetElement();
			string text = $"Lv.{monsterData.level}";
			if (!LockUtility.IsAlly(data.campType, ECampType.Player) && AzurWorld.HUDMgr.GetMonsterHubCol(monsterData.level, out var _, out var lvCol, out var _) && lvCol != null)
			{
				text = ColorUtils.GetColorStr(text, lvCol);
			}
			levelText.text = text;
		}
		else if (data.entityType == EEntityType.Pet && data is PetData { config: var config2 } petData)
		{
			list = config2.element;
			levelText.text = $"Lv.{petData.level}";
		}
		else if (data.entityType == EEntityType.KiBoMonster && data is KiBoMonsterData { config: var config3 } kiBoMonsterData)
		{
			list = config3.element;
			levelText.text = $"Lv.{kiBoMonsterData.level}";
		}
		else if (data.entityType == EEntityType.KiBo && data is KiBoData { config: var config4 } kiBoData)
		{
			list = config4.element;
			levelText.text = $"Lv.{kiBoData.level}";
		}
		else if ((data.entityType == EEntityType.BaseTower || data.entityType == EEntityType.DefenseTower) && data is TowerData { config: var config5 } towerData)
		{
			list = config5.element;
			levelText.text = $"Lv.{towerData.level}";
		}
		else
		{
			levelText.text = $"Lv.{data.level}";
		}
		if (list == null)
		{
			for (int i = 0; i < elementList.Count; i++)
			{
				elementList.get_Item(i).root.SetActive(value: false);
			}
			SetLevelTextPosition();
			return;
		}
		for (int j = 0; j < elementList.Count; j++)
		{
			if (j >= list.Count)
			{
				elementList.get_Item(j).root.SetActive(value: false);
				continue;
			}
			ElementList.ElementInfo elementInfo = elementList.get_Item(j);
			elementInfo.root.SetActive(value: true);
			TDElementType data2 = TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData(list.get_Item(j));
			if (data2 == null)
			{
				return;
			}
			elementInfo.elementIcon.LoadSprite(data2.petElem[0]);
		}
		SetLevelTextPosition();
		AddMainControlPostfix();
		LayoutRebuilder.ForceRebuildLayoutImmediate(transform as RectTransform);
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		LayoutRebuilder.ForceRebuildLayoutImmediate(transform as RectTransform);
	}

	public override void Release()
	{
		(m_aliveEntity?.GetEntity<AliveEntity>())?.handler.onLevalChangeHandler.Remove(OnLevelChange);
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.HeroLevelChange, OnEventPlayerLevelChange);
		AzurWorld.formationMgr.UnregisterEvent(EFormationEvent.ESyncFormationServerData, OnSyncFormationServerData);
		base.Release();
	}

	private void SetLevelTextPosition()
	{
		if (!(levelText != null) || !(levelText.rectTransform != null))
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < elementList.Count; i++)
		{
			if (elementList.get_Item(i).root != null && elementList.get_Item(i).root.activeSelf)
			{
				num++;
			}
		}
		Vector2 anchoredPosition = levelText.rectTransform.anchoredPosition;
		anchoredPosition.x = -67.6f + (float)Mathf.Max(1, num) * 40f;
		levelText.rectTransform.anchoredPosition = anchoredPosition;
	}

	private void AddMainControlPostfix()
	{
	}

	private void OnSyncFormationServerData(EFormationEvent id, VarList args = null)
	{
		AliveEntity aliveEntity = m_aliveEntity?.GetEntity<AliveEntity>();
		if (aliveEntity != null && aliveEntity.data.entityType == EEntityType.Monster && aliveEntity.data is MonsterData monsterData)
		{
			OnLevelChange(monsterData.level);
		}
	}

	private void OnEventPlayerLevelChange(EWorldEvent id, VarList args = null)
	{
		AliveEntity aliveEntity = m_aliveEntity?.GetEntity<AliveEntity>();
		if (aliveEntity != null && aliveEntity.data.entityType == EEntityType.Monster && aliveEntity.data is MonsterData monsterData)
		{
			OnLevelChange(monsterData.level);
		}
	}

	private void OnLevelChange(int level)
	{
		string text = $"Lv.{level}";
		AliveEntity aliveEntity = m_aliveEntity?.GetEntity<AliveEntity>();
		if (aliveEntity != null && aliveEntity.data.entityType == EEntityType.Monster && aliveEntity.data is MonsterData && !LockUtility.IsAlly(aliveEntity.data.campType, ECampType.Player) && AzurWorld.HUDMgr.GetMonsterHubCol(level, out var _, out var lvCol, out var _) && lvCol != null)
		{
			text = ColorUtils.GetColorStr(text, lvCol);
		}
		levelText.text = text;
		AddMainControlPostfix();
	}

	private void OnChangePlayerNetworkState()
	{
		AddMainControlPostfix();
	}

	public override void OnReceiveOtherComponentEvent(EBattleHeadInfoEventType type)
	{
		base.OnReceiveOtherComponentEvent(type);
		switch (type)
		{
		case EBattleHeadInfoEventType.KiBoVersusUltraSkillStart:
			gameObject.SetActive(value: false);
			levelText.enabled = false;
			break;
		case EBattleHeadInfoEventType.KiBoVersusUltraSkillStop:
			gameObject.SetActive(value: true);
			levelText.enabled = true;
			break;
		}
	}
}
