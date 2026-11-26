using System.Collections.Generic;
using Azur.Core.MMap;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Lens.Gameplay.Modules.BigWorld;

public class HitRecord : IClass
{
	private Dictionary<ulong, float> m_hitValues = new Dictionary<ulong, float>();

	public List<TAccumulatedHitElementParams.EHitEClearType> clearTypes = new List<TAccumulatedHitElementParams.EHitEClearType>();

	public ulong sourceId { get; private set; }

	public AccumulatedHitElement element { get; private set; }

	public float hitValue
	{
		get
		{
			float num = 0f;
			foreach (float value in m_hitValues.Values)
			{
				num += value;
			}
			return num;
		}
	}

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void AddHit(ulong uuId, float hitValue)
	{
		if (!m_hitValues.TryGetValue(uuId, out var value))
		{
			m_hitValues.Add(uuId, hitValue);
			return;
		}
		value += hitValue;
		m_hitValues.set_Item(uuId, value);
	}

	public void ClearElement()
	{
		element = null;
	}

	public void SetSourceId(ulong _sourceId, AccumulatedHitElement _element)
	{
		element = _element;
		ConfigTAccumulatedHitElementParams configTAccumulatedHitElementParams = element.config.ReadAs<ConfigTAccumulatedHitElementParams>();
		for (int i = 0; i < configTAccumulatedHitElementParams.clearTypes.Count; i++)
		{
			clearTypes.Add(configTAccumulatedHitElementParams.clearTypes[i]);
		}
		sourceId = _sourceId;
	}

	public float GetAttackHitValue(ulong attackId)
	{
		return m_hitValues.GetValueOrDefault(attackId, 0f);
	}

	public void OnReset()
	{
		element = null;
		m_hitValues.Clear();
		clearTypes.Clear();
	}
}
