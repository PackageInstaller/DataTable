#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client;

public class HUDBuffItemView : HUDBaseItemView
{
	[SerializeField]
	public RectTransform content_layout;

	public Dictionary<int, AIBuffItemView> BuffMap = new Dictionary<int, AIBuffItemView>();

	private Action<GameObject, object> _afterLoadAction;

	public override bool IsHudType(EHUDType eType)
	{
		return eType == EHUDType.Buff;
	}

	public override void OnCreate(uint ownerEntityId)
	{
		base.OnCreate(ownerEntityId);
		PassiveSkillComponent component = OwnerEntity.GetComponent<PassiveSkillComponent>();
		if (component != null)
		{
			foreach (PassiveSkillBase allSkill in component.PassiveSkillComp.AllSkillList)
			{
				CreateBuffItem(allSkill);
			}
		}
		_afterLoadAction = AfterLoadAction;
	}

	public override void Recycle()
	{
		_afterLoadAction = null;
		RecycleAllBuffItem();
		base.Recycle();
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

	protected void CreateBuffItem(PassiveSkillBase skillBase)
	{
		if (!string.IsNullOrEmpty(skillBase.GetCfg().SkillIcon) && _afterLoadAction != null)
		{
			PoolService.GetDefault().SpawnAsync("AIBuffItemView", _afterLoadAction, skillBase);
		}
	}

	public void AfterLoadAction(GameObject buffItemGO, object param)
	{
		if (_afterLoadAction == null)
		{
			return;
		}
		if (buffItemGO == null)
		{
			Log.Error("[HUDBuffItemView] AIBuffItemView Null");
		}
		else if (param is PassiveSkillBase passiveSkillBase)
		{
			buffItemGO.transform.position = Vector3.zero;
			buffItemGO.transform.rotation = Quaternion.identity;
			buffItemGO.transform.localScale = Vector3.one;
			buffItemGO.SetActive(value: true);
			AIBuffItemView component = buffItemGO.GetComponent<AIBuffItemView>();
			component.Init();
			component.SetIcon(passiveSkillBase.GetCfg().SkillIcon);
			if (BuffMap.TryAdd(passiveSkillBase.GetCfg().Id, component))
			{
				buffItemGO.transform.SetParent(content_layout, worldPositionStays: false);
			}
		}
	}

	private void OnSkillAddCall(PassiveSkillBase skillBase)
	{
		CreateBuffItem(skillBase);
	}

	private void OnSkillRemoveCall(PassiveSkillBase skillBase)
	{
		if (BuffMap.TryGetValue(skillBase.GetCfg().Id, out var value))
		{
			RecycleBuffItem(value);
		}
	}

	protected void RecycleAllBuffItem()
	{
		foreach (KeyValuePair<int, AIBuffItemView> item in BuffMap)
		{
			RecycleBuffItem(item.Value);
		}
		BuffMap.Clear();
	}

	protected void RecycleBuffItem(AIBuffItemView itemView)
	{
		if (!(itemView == null))
		{
			PoolService.GetDefault().Release(itemView.gameObject);
		}
	}
}
