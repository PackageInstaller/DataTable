using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Framework.Avatar;

public class AvatarEffectAgent : IBevAgent, IAvatarAgent, IClass
{
	private IAvatar m_AvatarOwner;

	private ModelControl m_Avatar;

	private HashSet<IEffect> m_Effects = new HashSet<IEffect>();

	private readonly Dictionary<int, EffectPool.EffectHandleRef> m_EffectRefs = new Dictionary<int, EffectPool.EffectHandleRef>();

	private readonly Dictionary<int, EffectControl> m_EffectControls = new Dictionary<int, EffectControl>();

	private readonly Dictionary<EffectControl, int> m_EffectControlOwnerIds = new Dictionary<EffectControl, int>();

	private RenderBevAgent m_RendererData;

	private int m_StaticEffectOwnerId = -1;

	private readonly Action<EffectControl> m_OnEffectRenderersChanged;

	private AvatarEffectPropertyStore m_Properties = new AvatarEffectPropertyStore();

	public uint objIndex { get; set; }

	public int version { get; set; }

	public IAvatar avatar => m_AvatarOwner;

	public AvatarEffectAgent()
	{
		m_OnEffectRenderersChanged = OnEffectRenderersChanged;
	}

	public void OnAvatarLoadDone(ModelControl avatar)
	{
		m_Avatar = avatar;
		List<IEffect> list = AzurCollectionPool<List<IEffect>, IEffect>.Get();
		((IModel)avatar).Gets(ref list);
		foreach (IEffect item in list)
		{
			if (m_Effects.Add(item))
			{
				if (item is EffectControl effectControl)
				{
					effectControl.EnsureAgentDriverBound();
					AddEffectRenderers(m_StaticEffectOwnerId--, effectControl);
				}
				else
				{
					item.Create();
					AddEffectRenderers(m_StaticEffectOwnerId--, item);
				}
			}
		}
		AzurCollectionPool<List<IEffect>, IEffect>.Release(list);
	}

	public void OnAvatarReset()
	{
		ResetState();
	}

	private void ResetState()
	{
		m_Avatar = null;
		for (int i = 0; i < m_Properties.length; i++)
		{
			if (m_Properties.TryGetAt(i, out var property))
			{
				property.ResetAll();
				OnPropertyChanged(property);
				m_Properties.ReleaseAt(i);
			}
		}
		foreach (IEffect effect in m_Effects)
		{
			if (effect is EffectControl effectControl)
			{
				effectControl.ReleaseAgentDriver();
			}
			else
			{
				effect.OnFree();
			}
		}
		m_Effects.Clear();
		foreach (EffectControl value in m_EffectControls.Values)
		{
			value.onRenderersChanged -= m_OnEffectRenderersChanged;
		}
		m_EffectControls.Clear();
		m_EffectControlOwnerIds.Clear();
		m_EffectRefs.Clear();
		m_RendererData?.ClearEffectRenderers();
		m_StaticEffectOwnerId = -1;
	}

	public void AttachEffect(EffectPool.EffectHandleRef effectRef)
	{
		if (effectRef.IsValid())
		{
			int handleIndex = effectRef.handleIndex;
			if (m_EffectRefs.TryAdd(handleIndex, effectRef))
			{
				OnEffectAttached(effectRef);
				IEffect effect = effectRef.effect;
				AddEffectRenderers(handleIndex, effect);
			}
		}
	}

	public void DeAttachEffect(EffectPool.EffectHandleRef effectRef)
	{
		int handleIndex = effectRef.handleIndex;
		if (handleIndex > 0 && m_EffectRefs.Remove(handleIndex, out var value))
		{
			OnEffectDeAttached(value);
			RemoveEffectControlTracking(handleIndex);
			m_RendererData?.RemoveEffectRenderers(handleIndex);
		}
	}

	public T GetFinalProperty<T>(AvatarEffectConst.AvatarProperty key)
	{
		return m_Properties.GetFinal<T>(key);
	}

	public void SetAvatarProperty<T>(AvatarEffectConst.AvatarProperty key, T value, AvatarEffectConst.Sign sign, AvatarEffectConst.Priory priority = AvatarEffectConst.Priory.LevelCommon)
	{
		if (m_Properties.Set(key, value, sign, priority, out var changedProperty))
		{
			OnPropertyChanged(changedProperty);
		}
	}

	public void ResetAvatarProperty<T>(AvatarEffectConst.AvatarProperty key, AvatarEffectConst.Sign sign, AvatarEffectConst.Priory priority = AvatarEffectConst.Priory.LevelCommon)
	{
		if (m_Properties.Reset<T>(key, sign, priority, out var changedProperty))
		{
			OnPropertyChanged(changedProperty);
		}
	}

	public T GetAvatarProperty<T>(AvatarEffectConst.AvatarProperty key, AvatarEffectConst.Sign sign, AvatarEffectConst.Priory priority = AvatarEffectConst.Priory.LevelCommon)
	{
		return m_Properties.Get<T>(key, sign, priority);
	}

	private void OnPropertyChanged(IAvatarEffectProperty property)
	{
		foreach (IEffect effect in m_Effects)
		{
			property.ApplyTo(effect.Agent);
		}
		foreach (KeyValuePair<int, EffectPool.EffectHandleRef> effectRef in m_EffectRefs)
		{
			property.ApplyTo(effectRef.Value.effectHandle?.Agent);
		}
	}

	private void OnEffectAttached(EffectPool.EffectHandleRef effectRef)
	{
		EffectAgent target = effectRef.effectHandle?.Agent;
		foreach (IAvatarEffectProperty property in m_Properties)
		{
			property.ApplyTo(target);
		}
	}

	private void OnEffectDeAttached(EffectPool.EffectHandleRef effectRef)
	{
		EffectAgent target = effectRef.effectHandle?.Agent;
		foreach (IAvatarEffectProperty property in m_Properties)
		{
			property.UndoTo(target);
		}
	}

	private void AddEffectRenderers(int ownerId, IEffect effect)
	{
		if (effect is EffectControl effectControl)
		{
			m_EffectControls.Add(ownerId, effectControl);
			m_EffectControlOwnerIds.Add(effectControl, ownerId);
			effectControl.onRenderersChanged += m_OnEffectRenderersChanged;
			m_RendererData?.AddEffectRenderers(ownerId, effectControl);
		}
		else if (effect != null)
		{
			m_RendererData?.AddEffectRenderers(ownerId, effect.gameObject);
		}
	}

	private void RemoveEffectControlTracking(int ownerId)
	{
		if (m_EffectControls.Remove(ownerId, out var value))
		{
			value.onRenderersChanged -= m_OnEffectRenderersChanged;
			m_EffectControlOwnerIds.Remove(value);
		}
	}

	private void OnEffectRenderersChanged(EffectControl effectControl)
	{
		if (!(effectControl == null) && m_EffectControlOwnerIds.TryGetValue(effectControl, out var value))
		{
			m_RendererData?.AddEffectRenderers(value, effectControl);
		}
	}

	public void OnInit(IAvatar avatar)
	{
		m_AvatarOwner = avatar;
		m_RendererData = avatar.agentProxy.Get<RenderBevAgent>();
	}

	public void OnReset()
	{
		ResetState();
		m_AvatarOwner = null;
		m_RendererData = null;
	}
}
