using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;
using LFloatMath.Math;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class BuffViewComponent : TComponent
{
	public enum EBuffEffectType
	{
		None,
		DummyFollow,
		DummyFollowNoRotation,
		DummyPosition,
		WorldDirection,
		CustomRotation
	}

	public List<BuffView> buffs = new List<BuffView>();

	public UnitView unit;

	public int shield;

	protected override void OnDispose()
	{
		for (int i = 0; i < buffs.Count; i++)
		{
			RemoveEffect(buffs.get_Item(i));
			buffs.get_Item(i).guid = 0;
			buffs.get_Item(i).maker = 0;
		}
		buffs.Clear();
		unit = null;
	}

	public override void OnCreate(TEntity entity)
	{
		unit = entity as UnitView;
	}

	public override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		TargetSelectIndicatorEntry targetSelectIndicatorEntry = null;
		List<UnitView> list = null;
		try
		{
			for (int i = 0; i < buffs.Count; i++)
			{
				BuffView buffView = buffs.get_Item(i);
				if (!buffView.effectPreviewEnabled)
				{
					continue;
				}
				if (!buffView.visible)
				{
					SetEffectPreview(buffView, preview: false);
					continue;
				}
				if (targetSelectIndicatorEntry == null && unit != null && !unit.disposed && !unit.IsDead())
				{
					SkillViewComponent component = unit.GetComponent<SkillViewComponent>(ETComponentType.SkillViewComponent);
					if (component != null && component.hasTargetSelectInput)
					{
						targetSelectIndicatorEntry = component.indicatorEntry;
						if (targetSelectIndicatorEntry != null)
						{
							list = ListPool<UnitView>.Get();
							targetSelectIndicatorEntry.CollectSelectedTargets(list);
						}
					}
				}
				SetEffectPreview(buffView, targetSelectIndicatorEntry != null && CheckWorldDirectionPreview(buffView, list));
			}
		}
		finally
		{
			if (list != null)
			{
				ListPool<UnitView>.Put(list);
			}
		}
	}

	private bool CheckWorldDirectionPreview(BuffView buff, List<UnitView> rEffectPreviewTargets)
	{
		EWorldDirection eWorldDirection = (EWorldDirection)(1 << buff.effectDynamicParam);
		LVector2 pos = unit.GetPos();
		for (int i = 0; i < rEffectPreviewTargets.Count; i++)
		{
			UnitView unitView = rEffectPreviewTargets.get_Item(i);
			if (unitView != null && !unitView.disposed && !unitView.IsDead() && BattleUtil.CheckTeamRelation(unit.teamIndex, unitView.teamIndex) == ETargetRelation.Enemy && (WorldDirectionUtil.GetDirectionByDirection(unitView.GetPos() - pos) & eWorldDirection) != 0)
			{
				return true;
			}
		}
		return false;
	}

	public void SetEffectRotation(int buffGuid, Quaternion rotation)
	{
		if (TryGet(buffGuid, out var view) && view.effectType == 5)
		{
			view.effectRotation = rotation;
			unit.GetComponent<EffectComponent>(ETComponentType.EffectComponent)?.SetEffectRotation(view.effectGuid, rotation);
		}
	}

	public void OnBuffAdd(BuffData buff)
	{
		if (buff.guid == 0 || buff.target != unit.guid)
		{
			return;
		}
		int buffID = buff.buffID;
		int stack = buff.stack;
		int timeDuration = buff.timeDuration;
		BuffView buffView = Get(buff.guid, buffID, out var isNew);
		CfgBuff cfgBuff = TableCenter.buff.Get(buffID);
		bool flag = !isNew && buffView.state == EBuffViewState.PreviewAdd;
		if (isNew)
		{
			buffView.state = EBuffViewState.Normal;
			InitializeEffectData(buffView);
		}
		else if (flag)
		{
			int effectDynamicParam = buffView.effectDynamicParam;
			InitializeEffectData(buffView);
			if (effectDynamicParam != buffView.effectDynamicParam)
			{
				RemoveEffect(buffView);
			}
			buffView.state = EBuffViewState.Normal;
		}
		buffView.maker = buff.maker;
		buffView.stack = stack;
		buffView.duration = timeDuration;
		buffView.startTime = buff.timeStart;
		if (buffView.state != EBuffViewState.PreviewRemove)
		{
			ChangeEffectOnStackChanged(buffView);
		}
		if (cfgBuff.EffectAudio > 0)
		{
			ManagerCenter.Audio.PlayAudioById(cfgBuff.EffectAudio);
		}
		MsgDispatcher.Broadcast(MsgEventType.BattleView_Buff_Add, unit, buff);
	}

	public void OnBuffRemove(BuffData rData)
	{
		RefreshBuffData(rData);
	}

	public void OnBuffRefresh(BuffData rData)
	{
		RefreshBuffData(rData);
	}

	private void RefreshBuffData(BuffData rData)
	{
		if (rData.target == unit.guid && TryGet(rData.guid, out var view))
		{
			view.maker = rData.maker;
			view.stack = rData.stack;
			view.duration = rData.timeDuration;
			view.startTime = rData.timeStart;
			ChangeEffectOnStackChanged(view);
		}
	}

	public void OnDestroy(BuffData rBuff)
	{
		if (rBuff.target != unit.guid || !TryGet(rBuff.guid, out var view))
		{
			return;
		}
		bool valueOrDefault = Singleton<BattleManager>.Instance?.ctrl?.haloCtrl?.IsPreviewTarget(unit, rBuff.buffID) == true;
		if (view.state == EBuffViewState.PreviewRemove || !valueOrDefault)
		{
			RemoveView(view);
			return;
		}
		for (int i = 0; i < buffs.Count; i++)
		{
			BuffView buffView = buffs.get_Item(i);
			if (buffView != view && buffView.buffID == view.buffID && buffView.visible)
			{
				RemoveView(view);
				return;
			}
		}
		view.guid = 0;
		view.maker = 0;
		view.state = EBuffViewState.PreviewAdd;
		SetPreviewData(view);
		ChangeEffectOnStackChanged(view);
	}

	public void PreviewAdd(int buffId)
	{
		bool flag = false;
		bool flag2 = false;
		for (int i = 0; i < buffs.Count; i++)
		{
			BuffView buffView = buffs.get_Item(i);
			if (buffView.buffID == buffId)
			{
				flag = true;
				if (buffView.state == EBuffViewState.PreviewRemove)
				{
					buffView.state = EBuffViewState.Normal;
					ChangeEffectOnStackChanged(buffView);
					flag2 = true;
				}
			}
		}
		if (!flag)
		{
			BuffView buffView2 = Get(0, buffId, out var _);
			buffView2.state = EBuffViewState.PreviewAdd;
			SetPreviewData(buffView2);
			InitializeEffectData(buffView2);
			ChangeEffectOnStackChanged(buffView2);
			CfgBuff cfgBuff = TableCenter.buff.Get(buffId);
			if (cfgBuff.EffectAudio > 0)
			{
				ManagerCenter.Audio.PlayAudioById(cfgBuff.EffectAudio);
			}
			flag2 = true;
		}
		if (flag2)
		{
			NotifyViewChanged();
		}
	}

	public void PreviewRemove(int buffId)
	{
		bool flag = false;
		for (int num = buffs.Count - 1; num >= 0; num--)
		{
			BuffView buffView = buffs.get_Item(num);
			if (buffView.buffID == buffId && buffView.state != EBuffViewState.PreviewRemove)
			{
				if (buffView.state == EBuffViewState.PreviewAdd)
				{
					RemoveView(buffView);
				}
				else
				{
					buffView.state = EBuffViewState.PreviewRemove;
					buffView.effectPreviewActive = false;
					RemoveEffect(buffView);
				}
				flag = true;
			}
		}
		if (flag)
		{
			NotifyViewChanged();
		}
	}

	public bool TryGet(int guid, out BuffView view)
	{
		view = null;
		if (guid == 0)
		{
			return false;
		}
		for (int i = 0; i < buffs.Count; i++)
		{
			if (buffs.get_Item(i).guid == guid)
			{
				view = buffs.get_Item(i);
				return true;
			}
		}
		return false;
	}

	public bool TryGetPreviewByCid(int buffId, out BuffView view)
	{
		for (int i = 0; i < buffs.Count; i++)
		{
			BuffView buffView = buffs.get_Item(i);
			if (buffView.guid == 0 && buffView.state == EBuffViewState.PreviewAdd && buffView.buffID == buffId)
			{
				view = buffView;
				return true;
			}
		}
		view = null;
		return false;
	}

	public bool TryGetView((int buffGuid, int previewCid) identity, out BuffView view)
	{
		if (identity.buffGuid == 0)
		{
			return TryGetPreviewByCid(identity.previewCid, out view);
		}
		return TryGet(identity.buffGuid, out view);
	}

	private BuffView Get(int guid, int buffId, out bool isNew)
	{
		isNew = false;
		if (TryGet(guid, out var view))
		{
			return view;
		}
		if (TryGetPreviewByCid(buffId, out view))
		{
			view.guid = guid;
			return view;
		}
		view = new BuffView
		{
			guid = guid,
			buffID = buffId,
			state = EBuffViewState.Normal
		};
		buffs.Add(view);
		isNew = true;
		return view;
	}

	private void InitializeEffectData(BuffView view)
	{
		CfgBuff cfgBuff = TableCenter.buff.Get(view.buffID);
		view.effectType = cfgBuff.EffectType;
		view.effectDynamicParam = 0;
		EBuffEffectType effectType = (EBuffEffectType)view.effectType;
		if (effectType != EBuffEffectType.WorldDirection)
		{
			_ = 5;
			return;
		}
		for (int i = 0; i < cfgBuff.Effect.Count; i++)
		{
			CfgBuffEffect cfgBuffEffect = TableCenter.buffeffect.Get(cfgBuff.Effect.get_Item(i));
			if (cfgBuffEffect.Type == 14)
			{
				view.effectDynamicParam = ((cfgBuffEffect.EffectParam.Count > 0) ? cfgBuffEffect.EffectParam.get_Item(0) : 0);
				break;
			}
		}
	}

	private void SetPreviewData(BuffView view)
	{
		CfgBuff cfgBuff = TableCenter.buff.Get(view.buffID);
		view.stack = 1;
		view.duration = cfgBuff.Duration;
		view.startTime = (Singleton<BattleManager>.Instance?.ctrl?.data?.realRound).GetValueOrDefault();
	}

	private void RemoveView(BuffView view)
	{
		RemoveEffect(view);
		buffs.Remove(view);
		view.guid = 0;
		view.maker = 0;
	}

	private void RemoveEffect(BuffView view)
	{
		if (view.effectGuid != 0)
		{
			(unit?.GetComponent<EffectComponent>(ETComponentType.EffectComponent))?.RemoveEffect(view.effectGuid);
		}
		view.effectGuid = 0u;
		view.effectName = string.Empty;
	}

	private void NotifyViewChanged()
	{
		if (unit != null && !unit.disposed)
		{
			MsgDispatcher.Broadcast(MsgEventType.BattleView_Buff, unit);
		}
	}

	private void ChangeEffectOnStackChanged(BuffView buff)
	{
		int num = buff.stack - 1;
		CfgBuff cfgBuff = TableCenter.buff.Get(buff.buffID);
		string text = string.Empty;
		if (cfgBuff.EffectView.Count > num && num >= 0)
		{
			text = cfgBuff.EffectView.get_Item(num);
		}
		if (string.IsNullOrEmpty(text))
		{
			for (int i = 0; i < cfgBuff.EffectView.Count; i++)
			{
				int num2 = cfgBuff.EffectView.Count - 1 - i;
				if (num2 <= num && string.IsNullOrEmpty(cfgBuff.EffectView.get_Item(num2)))
				{
					text = cfgBuff.EffectView.get_Item(num2);
					break;
				}
			}
		}
		bool effectPreviewActive = buff.effectPreviewActive;
		buff.effectNormalName = text;
		buff.effectPreviewName = ((num >= 0 && num < cfgBuff.PreviewEffectView.Count) ? cfgBuff.PreviewEffectView.get_Item(num) : string.Empty);
		buff.effectPreviewEnabled = buff.effectType == 4 && !string.IsNullOrEmpty(buff.effectPreviewName);
		if (!buff.effectPreviewEnabled || !buff.visible)
		{
			buff.effectPreviewActive = false;
		}
		if (!buff.visible)
		{
			RemoveEffect(buff);
			return;
		}
		text = (buff.effectPreviewActive ? buff.effectPreviewName : buff.effectNormalName);
		if (!string.IsNullOrEmpty(text) | effectPreviewActive)
		{
			ApplyEffect(buff, text);
		}
	}

	private void SetEffectPreview(BuffView buff, bool preview)
	{
		bool flag = preview && buff.effectPreviewEnabled && buff.visible;
		if (buff.effectPreviewActive != flag)
		{
			buff.effectPreviewActive = flag;
			string effectName;
			if (buff.visible)
			{
				effectName = (flag ? buff.effectPreviewName : buff.effectNormalName);
			}
			else
			{
				effectName = string.Empty;
			}
			ApplyEffect(buff, effectName);
		}
	}

	private void ApplyEffect(BuffView buff, string effectName)
	{
		if (effectName == buff.effectName)
		{
			return;
		}
		RemoveEffect(buff);
		if (!string.IsNullOrEmpty(effectName))
		{
			CfgBuff cfgBuff = TableCenter.buff.Get(buff.buffID);
			uint effectGuid = unit.GetComponent<EffectComponent>(ETComponentType.EffectComponent).AddBuffEffect(effectName, cfgBuff.EffectDummy, cfgBuff.EffectLoop, buff);
			if (cfgBuff.EffectLoop)
			{
				buff.effectGuid = effectGuid;
				buff.effectName = effectName;
			}
		}
	}
}
