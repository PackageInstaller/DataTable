using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Gameplay.Managers;

namespace Lens.Framework.Avatar;

public class EffectAgent
{
	private IEffectAgentDriver m_Effect;

	private HashSet<IEffectAgentDriver> m_SubEffects = new HashSet<IEffectAgentDriver>();

	private EffectAgentPropertyStore m_Properties = new EffectAgentPropertyStore();

	public bool ignoreAvatarFade { get; private set; }

	public void SetIgnoreAvatarFade(bool ignore)
	{
		ignoreAvatarFade = ignore;
	}

	public void BindDriver(IEffectAgentDriver effect)
	{
		if (effect != null && m_Effect != effect)
		{
			m_Effect = effect;
			ReplayProperties();
		}
	}

	public void ReplayProperties()
	{
		if (m_Effect != null)
		{
			foreach (EffectProperty property in m_Properties)
			{
				property?.ApplyTo(m_Effect);
			}
		}
	}

	public void ReapplyEffectProperty(EffectConst.EffectProperty key)
	{
		if (TryGetProperty(key, out var property))
		{
			OnPropertyChanged(property);
		}
	}

	public void CollectDebugSetterSnapshots(List<SetterDebugSnapshot> snapshots)
	{
		if (snapshots == null)
		{
			return;
		}
		for (int i = 0; i < m_Properties.length; i++)
		{
			if (m_Properties.TryGetAt(i, out var property))
			{
				ISetter setter = property.DebugGetSetter();
				EffectConst.EffectProperty effectProperty = (EffectConst.EffectProperty)i;
				int foldKey = (i * 397) ^ SetterDebugSnapshotBuilder.GetFoldKey(setter, i);
				snapshots.Add(SetterDebugSnapshotBuilder.CreateSnapshot(effectProperty.ToString(), setter, foldKey));
			}
		}
	}

	public void OnEffectReset()
	{
		for (int i = 0; i < m_Properties.length; i++)
		{
			if (m_Properties.TryGetAt(i, out var property))
			{
				property.ResetAll();
				OnPropertyChanged(property);
				if (!EffectConst.ShouldKeepPropertyOnEffectReset((EffectConst.EffectProperty)i))
				{
					m_Properties.ReleaseAt(i);
				}
			}
		}
		m_Effect = null;
		m_SubEffects.Clear();
		ignoreAvatarFade = false;
	}

	public void ReleaseAllProperties()
	{
		for (int i = 0; i < m_Properties.length; i++)
		{
			m_Properties.ReleaseAt(i);
		}
		m_Effect = null;
		m_SubEffects.Clear();
		ignoreAvatarFade = false;
	}

	public T GetFinalProperty<T>(EffectConst.EffectProperty key)
	{
		return m_Properties.GetFinal<T>(key);
	}

	public void SetEffectProperty<T>(EffectConst.EffectProperty key, T value, EffectConst.Sign sign, EffectConst.Priory priority = EffectConst.Priory.LevelCommon)
	{
		if (m_Properties.Set(key, value, sign, priority, out var changedProperty))
		{
			OnPropertyChanged(changedProperty);
		}
	}

	public void ResetEffectProperty<T>(EffectConst.EffectProperty key, EffectConst.Sign sign, EffectConst.Priory priority = EffectConst.Priory.LevelCommon)
	{
		if (m_Properties.Reset<T>(key, sign, priority, out var changedProperty))
		{
			OnPropertyChanged(changedProperty);
		}
	}

	public T GetEffectProperty<T>(EffectConst.EffectProperty key, EffectConst.Sign sign, EffectConst.Priory priority = EffectConst.Priory.LevelCommon)
	{
		return m_Properties.Get<T>(key, sign, priority);
	}

	private bool TryGetProperty(EffectConst.EffectProperty key, out EffectProperty property)
	{
		return m_Properties.TryGet(key, out property);
	}

	private void OnPropertyChanged(EffectProperty property)
	{
		if (m_Effect != null)
		{
			property.ApplyTo(m_Effect);
		}
		foreach (IEffectAgentDriver subEffect in m_SubEffects)
		{
			property.ApplyTo(subEffect);
		}
	}

	private void OnSubEffectAttached(IEffectAgentDriver effect)
	{
		foreach (EffectProperty property in m_Properties)
		{
			property?.ApplyTo(effect);
		}
	}

	private void OnSubEffectDeAttached(IEffectAgentDriver effect)
	{
		foreach (EffectProperty property in m_Properties)
		{
			property?.UndoTo(effect);
		}
	}

	public static void AgentCopy2(EffectAgent src, EffectAgent dst, bool clearSrc = true)
	{
		if (src == null || dst == null)
		{
			MJLog.LogError("特效属性拷贝失败");
			return;
		}
		foreach (EffectProperty property3 in src.m_Properties)
		{
			if (property3 != null)
			{
				property3.Copy2(dst);
				if (dst.TryGetProperty(property3.propertyKey, out var property))
				{
					dst.OnPropertyChanged(property);
				}
			}
		}
		if (!clearSrc)
		{
			return;
		}
		for (int i = 0; i < src.m_Properties.length; i++)
		{
			if (src.m_Properties.TryGetAt(i, out var _))
			{
				src.m_Properties.ReleaseAt(i);
			}
		}
		src.m_Effect = null;
		src.m_SubEffects.Clear();
	}

	public void SetShow(bool show, EffectConst.Sign sign, EffectConst.Priory priority = EffectConst.Priory.LevelCommon)
	{
		if (!show)
		{
			SetEffectProperty(EffectConst.EffectProperty.Show, value: false, sign, priority);
		}
		else
		{
			ResetEffectProperty<bool>(EffectConst.EffectProperty.Show, sign, priority);
		}
	}

	public void SetAlpha(float alpha, EffectConst.Sign sign, EffectConst.Priory priority = EffectConst.Priory.LevelCommon)
	{
		SetEffectProperty(EffectConst.EffectProperty.Alpha, alpha, sign, priority);
	}

	public void SetSpeed(float speed, EffectConst.Sign sign, EffectConst.Priory priority = EffectConst.Priory.LevelCommon)
	{
		SetEffectProperty(EffectConst.EffectProperty.Speed, speed, sign, priority);
	}

	public void SetPause(bool pause, EffectConst.Sign sign, EffectConst.Priory priority = EffectConst.Priory.LevelCommon)
	{
		if (pause)
		{
			SetEffectProperty(EffectConst.EffectProperty.Pause, value: true, sign, priority);
		}
		else
		{
			ResetEffectProperty<bool>(EffectConst.EffectProperty.Pause, sign, priority);
		}
	}
}
