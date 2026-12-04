using System;
using System.Collections.Generic;
using System.Text;
using CSnap.Core;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using cfg;
using cfg.AI;
using cfg.common;

namespace CSnap.Client;

public class HUDNameItemView : HUDBaseItemView
{
	public static StringBuilder sb = new StringBuilder();

	[SerializeField]
	public UITextMeshPro txt_Name;

	private Color color = Color.white;

	public override bool IsHudType(EHUDType eType)
	{
		return eType == EHUDType.Name;
	}

	public override void OnCreate(uint ownerEntityId)
	{
		base.OnCreate(ownerEntityId);
		RefreshName();
	}

	public override void AddListeners()
	{
		base.AddListeners();
		if (OwnerEntity != null)
		{
			PassiveSkillComponent component = OwnerEntity.GetComponent<PassiveSkillComponent>();
			if (component != null)
			{
				PassiveSkillCompData passiveSkillComp = component.PassiveSkillComp;
				passiveSkillComp.OnSkillAdd = (Action<PassiveSkillBase>)Delegate.Combine(passiveSkillComp.OnSkillAdd, new Action<PassiveSkillBase>(OnSkillAddCall));
				PassiveSkillCompData passiveSkillComp2 = component.PassiveSkillComp;
				passiveSkillComp2.OnSkillRemove = (Action<PassiveSkillBase>)Delegate.Combine(passiveSkillComp2.OnSkillRemove, new Action<PassiveSkillBase>(OnSkillRemoveCall));
			}
		}
	}

	public override void RemoveListeners()
	{
		base.RemoveListeners();
		if (OwnerEntity != null)
		{
			PassiveSkillComponent component = OwnerEntity.GetComponent<PassiveSkillComponent>();
			if (component != null)
			{
				PassiveSkillCompData passiveSkillComp = component.PassiveSkillComp;
				passiveSkillComp.OnSkillAdd = (Action<PassiveSkillBase>)Delegate.Remove(passiveSkillComp.OnSkillAdd, new Action<PassiveSkillBase>(OnSkillAddCall));
				PassiveSkillCompData passiveSkillComp2 = component.PassiveSkillComp;
				passiveSkillComp2.OnSkillRemove = (Action<PassiveSkillBase>)Delegate.Remove(passiveSkillComp2.OnSkillRemove, new Action<PassiveSkillBase>(OnSkillRemoveCall));
			}
		}
	}

	private void OnSkillAddCall(PassiveSkillBase skillBase)
	{
		RefreshName();
	}

	private void OnSkillRemoveCall(PassiveSkillBase skillBase)
	{
		RefreshName();
	}

	public void SetVisibleByStatus(bool hasStatus)
	{
		SetActive(!hasStatus);
	}

	private void RefreshName()
	{
		Entity ownerEntity = OwnerEntity;
		if (ownerEntity == null)
		{
			return;
		}
		if (ownerEntity.HasTag(1001))
		{
			RoleAvatarInfoComponent component = ownerEntity.GetComponent<RoleAvatarInfoComponent>();
			if (component != null)
			{
				World ownerWorld = OwnerWorld;
				object obj;
				if (ownerWorld == null)
				{
					obj = null;
				}
				else
				{
					Entity entity = ownerWorld.GetEntity(component.PlayerEntityId);
					obj = ((entity != null) ? entity.GetComponent<PlayerPropertyAvartarComponent>() : null);
				}
				PlayerPropertyAvartarComponent playerPropertyAvartarComponent = (PlayerPropertyAvartarComponent)obj;
				if (playerPropertyAvartarComponent != null)
				{
					txt_Name.SetText(playerPropertyAvartarComponent.PlayerName);
				}
			}
			return;
		}
		AIReplicationStateComponent component2 = ownerEntity.GetComponent<AIReplicationStateComponent, Game>();
		MonsterInfoComponent component3 = ownerEntity.GetComponent<MonsterInfoComponent>();
		if (component3 == null || component3.InstanceInfo == null || component3.InstanceInfo.MonsterName == 0)
		{
			return;
		}
		LevelType levelType = component3.InstanceInfo.LevelType;
		if (levelType == LevelType.Normal || levelType == LevelType.Elite || ownerEntity.HasTag(1018))
		{
			sb.Length = 0;
			if (component2 != null)
			{
				VersionList<int> aISkillGroupItemIds = component2.AISkillGroupItemIds;
				if (aISkillGroupItemIds.Count > 0)
				{
					Tables tables = OwnerWorld.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables();
					foreach (int item in aISkillGroupItemIds)
					{
						MonsterSkillGroupItem monsterSkillGroupItem = tables.TbMonsterSkillGroupItem.Get(item);
						if (monsterSkillGroupItem == null)
						{
							Debug.LogError($"[HUDName] TbMonsterSkillGroupItem Null {item}");
							continue;
						}
						PassiveSkillGroup passiveSkillGroup = tables.TbPassiveSkillGroup.Get(monsterSkillGroupItem.SkillGroupId);
						if (passiveSkillGroup == null)
						{
							Debug.LogError($"[HUDName] TbPassiveSkillGroup Null {monsterSkillGroupItem.SkillGroupId}");
							continue;
						}
						foreach (KeyValuePair<int, int> item2 in passiveSkillGroup.SkillGroupName)
						{
							if (LocalizationManager.Instance.TryGetLanguage((ulong)item2.Value, out var value))
							{
								sb.Append(value);
								sb.Append(" ");
							}
						}
					}
				}
			}
			if (LocalizationManager.Instance.TryGetLanguage((ulong)component3.InstanceInfo.MonsterName, out var value2))
			{
				if (sb.Length > 0)
				{
					sb.Append(value2);
					txt_Name.SetText(sb.ToString());
				}
				else
				{
					txt_Name.SetText(value2);
				}
			}
			switch (levelType)
			{
			case LevelType.Normal:
				ColorUtility.TryParseHtmlString("#f0fcfd", out color);
				break;
			case LevelType.Elite:
				ColorUtility.TryParseHtmlString("#fff65e", out color);
				break;
			}
			txt_Name.color = color;
		}
		else if (levelType == LevelType.Boss)
		{
			txt_Name.SetText((ulong)component3.InstanceInfo.MonsterName);
		}
		else
		{
			txt_Name.SetText(string.Empty);
		}
	}
}
