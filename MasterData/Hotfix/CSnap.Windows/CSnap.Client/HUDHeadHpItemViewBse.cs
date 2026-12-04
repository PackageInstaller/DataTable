using UnityEngine;

namespace CSnap.Client;

public class HUDHeadHpItemViewBse : HUDBaseItemView
{
	[SerializeField]
	public UIEffectComponent effect;

	private float DisplayTimeRemain;

	private bool m_ParentActive;

	private bool m_HasInit;

	private bool m_IsActive;

	public float DisplayTimeTotal { get; set; }

	public bool ParentActive
	{
		get
		{
			return m_ParentActive;
		}
		set
		{
			m_ParentActive = value;
			if (!value)
			{
				SetDamageLightState(isActive: false);
			}
		}
	}

	public override void Recycle()
	{
		base.Recycle();
		m_HasInit = false;
		ParentActive = false;
	}

	protected void TickDamageLight(float deltaTime)
	{
		if (DisplayTimeRemain < 0f)
		{
			SetDamageLightState(isActive: false);
		}
		if (DisplayTimeRemain > 0f)
		{
			DisplayTimeRemain -= deltaTime;
			DisplayTimeRemain = Mathf.Max(0f, DisplayTimeRemain);
		}
	}

	protected void SetDamageLightState(bool isActive)
	{
		if (m_HasInit && m_IsActive == isActive)
		{
			return;
		}
		m_HasInit = true;
		m_IsActive = isActive;
		if (isActive)
		{
			if (!ParentActive)
			{
				return;
			}
			DisplayTimeRemain = DisplayTimeTotal;
		}
		else
		{
			DisplayTimeRemain = 0f;
		}
		ApplyDamageLightState(isActive);
	}

	protected virtual void ApplyDamageLightState(bool isActive)
	{
	}

	public override void OnCreate(uint ownerEntityId)
	{
		if (!bInit)
		{
			effect?.Reset();
		}
		base.OnCreate(ownerEntityId);
	}
}
