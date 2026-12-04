using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class EffectComponent : TComponent
{
	private const int NonLoopBuffEffectBlockFrames = 2;

	private UnitView unit;

	private Dictionary<uint, Effect> _effect = new Dictionary<uint, Effect>();

	private Dictionary<uint, EffectInitParam> add = new Dictionary<uint, EffectInitParam>();

	private List<uint> remove = new List<uint>();

	private Dictionary<int, Dictionary<string, int>> _nonLoopBuffEffectFrames = new Dictionary<int, Dictionary<string, int>>();

	private int _updateFrame;

	private bool _disposed;

	public override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		_updateFrame++;
		for (int i = 0; i < remove.Count; i++)
		{
			uint num = remove.get_Item(i);
			add.Remove(num);
			if (_effect.Remove(num))
			{
				Singleton<BattleEffectManager>.Instance.EnterEndStage(num);
			}
		}
		remove.Clear();
		foreach (KeyValuePair<uint, EffectInitParam> item in add)
		{
			PlayEffect(item.Key, item.Value);
		}
		add.Clear();
	}

	protected override void OnDispose()
	{
		add.Clear();
		remove.Clear();
		foreach (KeyValuePair<uint, Effect> item in _effect)
		{
			Singleton<BattleEffectManager>.Instance.EnterEndStage(item.Key);
		}
		_effect.Clear();
		_nonLoopBuffEffectFrames.Clear();
		_disposed = true;
	}

	public override void OnCreate(TEntity entity)
	{
		unit = entity as UnitView;
		_updateFrame = 0;
		_disposed = false;
	}

	public uint AddBuffEffect(string effectPath, int dummyID, bool isLoop, BuffView buff)
	{
		BattleViewBindPointComponent component = unit.GetComponent<BattleViewBindPointComponent>(ETComponentType.BattleViewBindPointComponent);
		if (component != null)
		{
			Transform bindPoint = component.GetBindPoint(dummyID);
			if (bindPoint == null)
			{
				return 0u;
			}
			Transform transform = bindPoint;
			Vector3 vector = Vector3.zero;
			EVFXSpace eVFXSpace = ((BuffViewComponent.EBuffEffectType)buff.effectType) switch
			{
				BuffViewComponent.EBuffEffectType.DummyFollow => EVFXSpace.Local, 
				BuffViewComponent.EBuffEffectType.DummyFollowNoRotation => EVFXSpace.LocalPosition, 
				BuffViewComponent.EBuffEffectType.DummyPosition => EVFXSpace.World, 
				BuffViewComponent.EBuffEffectType.WorldDirection => EVFXSpace.LocalPosition, 
				BuffViewComponent.EBuffEffectType.CustomRotation => EVFXSpace.LocalPosition, 
				_ => EVFXSpace.Auto, 
			};
			if (buff.effectType == 3)
			{
				transform = null;
				vector = bindPoint.position;
			}
			string buffEffectPath = PathConstant.GetBuffEffectPath(effectPath);
			if (!isLoop && ShouldDropNonLoopBuffEffect(dummyID, buffEffectPath))
			{
				return 0u;
			}
			CfgBuff cfgBuff = TableCenter.buff.Get(buff.buffID);
			float scale = 1f;
			if (!cfgBuff.NoEffectScale && unit.property.effectScale > 0f)
			{
				scale = unit.property.effectScale;
			}
			Transform parent = transform;
			Vector3 pos = vector;
			Quaternion effectRotation = buff.effectRotation;
			bool isLoop2 = isLoop;
			EVFXSpace vfxSpace = eVFXSpace;
			EffectInitParam rInitParam = new EffectInitParam(buffEffectPath, parent, pos, effectRotation, null, scale, isLoop2, vfxSpace);
			if (buff.effectType == 4)
			{
				rInitParam.direction = (EWorldDirection)(1 << buff.effectDynamicParam);
			}
			return AddEffect(rInitParam);
		}
		return 0u;
	}

	public uint AddTimelineEffect(string effectName, Vector3 worldPos, bool isLoop)
	{
		if (!string.IsNullOrEmpty(effectName))
		{
			UnitViewComponent component = unit.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent);
			string roleEffectPath = GetRoleEffectPath(effectName);
			EffectInitParam rInitParam = new EffectInitParam(roleEffectPath, component.transform, worldPos, component.rotation, null, 1f, isLoop, EVFXSpace.World);
			return AddEffect(rInitParam);
		}
		return 0u;
	}

	public uint AddTimelineEffect(string effectName, int dummyID, EVFXSpace space, bool isLoop, float defauleLength, Vector3 shifting)
	{
		if (!string.IsNullOrEmpty(effectName))
		{
			string roleEffectPath = GetRoleEffectPath(effectName);
			return AddTimelineEffectWithPath(roleEffectPath, dummyID, space, isLoop, defauleLength, byTimelineTrack: true, null, shifting);
		}
		return 0u;
	}

	public uint AddTimelineEffectWithPath(string effectPath, int dummyID, EVFXSpace space, bool isLoop, float defauleLength, bool byTimelineTrack, BattleViewBindPointComponent targetBindComp, Vector3 shifting)
	{
		UnitViewComponent component = unit.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent);
		Transform transform = null;
		if (component != null)
		{
			transform = unit.GetComponent<BattleViewBindPointComponent>(ETComponentType.BattleViewBindPointComponent).GetBindPoint(dummyID);
			Vector3 targetPos = component.position;
			if (defauleLength > 0f)
			{
				Vector3 forward = component.forward;
				targetPos = component.position + forward * defauleLength;
			}
			EffectInitParam rInitParam = new EffectInitParam(effectPath, transform, shifting, Quaternion.identity, targetPos, targetBindComp, 1f, isLoop, space, null, !byTimelineTrack);
			return AddEffect(rInitParam);
		}
		return 0u;
	}

	public uint AddBulletEffect(string effectPath, Vector3 rStartPos, Quaternion rStartRot, BattleViewBindPointComponent rTargetBind = null)
	{
		if (unit.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent) != null && !string.IsNullOrEmpty(effectPath))
		{
			EffectInitParam rInitParam = new EffectInitParam(effectPath, null, rStartPos, rStartRot, rTargetBind, 1f, isLoop: true, EVFXSpace.WorldPosition);
			return AddEffect(rInitParam);
		}
		return 0u;
	}

	public uint AddHitEffect(string rHitEffectPath)
	{
		int pointId = 2;
		if (unit.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent) != null)
		{
			Transform bindPoint = unit.GetComponent<BattleViewBindPointComponent>(ETComponentType.BattleViewBindPointComponent).GetBindPoint(pointId);
			if (!string.IsNullOrEmpty(rHitEffectPath))
			{
				EffectInitParam rInitParam = new EffectInitParam(rHitEffectPath, bindPoint, Vector3.zero, Quaternion.identity);
				return AddEffect(rInitParam);
			}
		}
		return 0u;
	}

	public void AddCureEffect(string cureEffectPath)
	{
		int pointId = 100;
		if (unit.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent) != null)
		{
			Transform bindPoint = unit.GetComponent<BattleViewBindPointComponent>(ETComponentType.BattleViewBindPointComponent).GetBindPoint(pointId);
			if (!string.IsNullOrEmpty(cureEffectPath))
			{
				EffectInitParam rInitParam = new EffectInitParam(cureEffectPath, bindPoint, Vector3.zero, Quaternion.identity);
				AddEffect(rInitParam);
			}
		}
	}

	private bool ShouldDropNonLoopBuffEffect(int dummyID, string effectPath)
	{
		if (!_nonLoopBuffEffectFrames.TryGetValue(dummyID, out var value))
		{
			value = new Dictionary<string, int>();
			_nonLoopBuffEffectFrames.Add(dummyID, value);
		}
		int updateFrame = _updateFrame;
		if (value.TryGetValue(effectPath, out var value2) && updateFrame - value2 < 2)
		{
			return true;
		}
		value.set_Item(effectPath, updateFrame);
		return false;
	}

	public uint AddEffect(EffectInitParam rInitParam)
	{
		if (_disposed)
		{
			LogGame.LogWarning("在结束后添加了特效");
			return 0u;
		}
		uint instId = Effect.GetInstId();
		add.TryAdd(instId, rInitParam);
		return instId;
	}

	public string GetRoleEffectPath(string rEffectName)
	{
		if (string.IsNullOrEmpty(rEffectName))
		{
			return "";
		}
		UnitViewComponent component = unit.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent);
		if (component == null && unit is TotemView totemView)
		{
			component = totemView.summonerUnit.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent);
		}
		UnitViewComponent.UnitViewRes curRes = component.curRes;
		if (curRes.entityType != 0)
		{
			return BattleScriptableLoader.GetMonsterEffectPath(curRes.resName, rEffectName);
		}
		return BattleScriptableLoader.GetHeroEffectPath(curRes.resName, rEffectName);
	}

	public string GetHitEffectBySkill(EDamageType rType, int nSkillID)
	{
		string text = string.Empty;
		if (nSkillID > 0)
		{
			CfgSkill cfgSkill = TableCenter.skill.Get(nSkillID);
			if (cfgSkill.HitEffect == "-1")
			{
				return string.Empty;
			}
			if (!string.IsNullOrEmpty(cfgSkill.HitEffect))
			{
				text = GetRoleEffectPath(cfgSkill.HitEffect);
			}
			else if (!string.IsNullOrEmpty(cfgSkill.CommonHitEffect))
			{
				text = cfgSkill.CommonHitEffect_fullPath;
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			text = PathConstant.GetBattleHitEffectPath(BattleClientUtil.GetHitEffectNameByDamageType(rType));
		}
		return text;
	}

	public string GetCureEffectBySkill(int skillID)
	{
		string text = string.Empty;
		if (skillID > 0)
		{
			CfgSkill cfgSkill = TableCenter.skill.Get(skillID);
			if (cfgSkill.HitEffect == "-1")
			{
				return string.Empty;
			}
			if (!string.IsNullOrEmpty(cfgSkill.HitEffect))
			{
				text = GetRoleEffectPath(cfgSkill.HitEffect);
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			text = PathConstant.GetBattleHitEffectPath("FX_Hit_Zhiliao");
		}
		return text;
	}

	public void SetEffectRotation(uint guid, Quaternion rotation)
	{
		if (add.TryGetValue(guid, out var value))
		{
			value.rotation = rotation;
			add.set_Item(guid, value);
		}
		else
		{
			Singleton<BattleEffectManager>.Instance.GetEffect(guid)?.SetRotation(rotation);
		}
	}

	public void RemoveEffect(uint uid)
	{
		remove.Add(uid);
	}

	private void PlayEffect(uint uid, EffectInitParam rParam)
	{
		Effect value = Singleton<BattleEffectManager>.Instance.PlayEffect(rParam, uid);
		if (rParam.isLoop)
		{
			_effect.TryAdd(uid, value);
		}
	}
}
