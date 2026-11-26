using System;
using System.Collections.Generic;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class DamageTextDistribution : IClass
{
	private Dictionary<int, DamageText> m_entityLastDamageText = new Dictionary<int, DamageText>();

	public DamageTextDistributionInfo distributionInfo;

	public float m_time;

	private System.Random m_random;

	private int m_xIndex;

	private int m_yIndey;

	private int m_xDir = 1;

	private int m_yDir = 1;

	private int m_xIndexMax;

	private int m_yIndexMax;

	private Vector2 m_range;

	private Vector3 m_offset = Vector3.zero;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public bool init { get; private set; }

	public void Init(DamageTextDistributionInfo _distributionInfo)
	{
		if (!init)
		{
			distributionInfo = _distributionInfo;
			m_random = new System.Random((int)objIndex);
			m_range = new Vector2(distributionInfo.widthRange / 2f, distributionInfo.heightRange / 2f);
			m_xIndexMax = Mathf.Abs((int)(m_range.x / distributionInfo.offsetX));
			m_yIndexMax = Mathf.Abs((int)(m_range.y / distributionInfo.offsetY));
			m_time = Time.realtimeSinceStartup;
			init = true;
		}
	}

	public void AddNextDamageText(DamageText damageText)
	{
		if (!m_entityLastDamageText.TryGetValue(damageText.receiverEntityId, out var value))
		{
			m_entityLastDamageText.Add(damageText.receiverEntityId, damageText);
		}
		else if (damageText.addTimer > value.addTimer)
		{
			m_entityLastDamageText.set_Item(damageText.receiverEntityId, damageText);
		}
	}

	public void RemoveDamageText(DamageText damageText)
	{
		if (m_entityLastDamageText.ContainsKey(damageText.receiverEntityId))
		{
			m_entityLastDamageText.Remove(damageText.receiverEntityId);
		}
	}

	public DamageText GetLastDamageText(int _receiverEntityId)
	{
		m_entityLastDamageText.TryGetValue(_receiverEntityId, out var value);
		return value;
	}

	public void OnReset()
	{
		distributionInfo = null;
		init = false;
	}

	public Vector3 GetRootPosOffset()
	{
		bool flag = Time.realtimeSinceStartup - m_time >= distributionInfo.revertTime;
		if (m_offset.Equals(Vector3.zero) | flag)
		{
			m_time = Time.realtimeSinceStartup;
			int num = m_random.Next(-(int)distributionInfo.widthRange / 2, (int)distributionInfo.widthRange / 2);
			int num2 = m_random.Next(-(int)distributionInfo.heightRange / 2, (int)distributionInfo.heightRange / 2);
			m_xIndex = (int)((float)num / distributionInfo.offsetX);
			m_yIndey = (int)((float)num2 / distributionInfo.offsetY);
			UpdateDir();
		}
		else
		{
			UpdateDir();
			m_xIndex += m_xDir;
			m_yIndey += m_yDir;
		}
		m_offset.x = distributionInfo.offsetX * (float)m_xIndex + distributionInfo.centerOffsetX;
		m_offset.y = distributionInfo.offsetY * (float)m_yIndey + distributionInfo.centerOffsetY;
		return m_offset;
	}

	private void UpdateDir()
	{
		if (m_xIndex >= 0 && m_xIndex + 1 > m_xIndexMax)
		{
			m_xIndex = -m_xIndexMax;
			m_xDir = 1;
		}
		if (m_xIndex < 0 && m_xIndex - 1 < -m_xIndexMax)
		{
			m_xIndex = m_xIndexMax;
			m_xDir = -1;
		}
		if (m_yIndey >= 0 && m_yIndey + 1 > m_yIndexMax)
		{
			m_yIndey = -m_yIndexMax;
			m_yDir = 1;
		}
		if (m_yIndey < 0 && m_yIndey - 1 < -m_yIndexMax)
		{
			m_yIndey = m_yIndexMax;
			m_yDir = -1;
		}
	}
}
