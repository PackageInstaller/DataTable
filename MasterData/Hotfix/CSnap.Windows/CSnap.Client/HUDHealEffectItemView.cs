using System.Collections.Generic;
using UnityEngine;

namespace CSnap.Client;

public class HUDHealEffectItemView : HUDBaseItemView
{
	[SerializeField]
	private Animation _animFx;

	private string _healEffectAnimName = "Ani_Player_HealEffect";

	[SerializeField]
	private float AnimDuration = 0.6f;

	[SerializeField]
	private GameObject _goFx;

	private float m_stopHealAnimTime;

	public override bool IsHudType(EHUDType eType)
	{
		return eType == EHUDType.HealEffect;
	}

	public override void Recycle()
	{
		base.Recycle();
		if (m_stopHealAnimTime > 0f)
		{
			m_stopHealAnimTime = 0f;
			_animFx.Stop();
			_animFx.gameObject.SetActive(value: false);
		}
	}

	public override void DoRefresh(float deltaTime)
	{
		base.DoRefresh(deltaTime);
		if (m_stopHealAnimTime > 0f && Time.time >= m_stopHealAnimTime)
		{
			m_stopHealAnimTime = 0f;
			_animFx.Stop();
			_animFx.gameObject.SetActive(value: false);
		}
	}

	protected override void OnShow()
	{
		base.OnShow();
		AddUpdate(4);
	}

	protected override void OnHide()
	{
		base.OnHide();
		if (m_stopHealAnimTime > 0f)
		{
			m_stopHealAnimTime = 0f;
			_animFx.Stop();
			_animFx.gameObject.SetActive(value: false);
		}
		RemoveUpdate();
	}

	public override void AddListeners()
	{
		base.AddListeners();
		if (OwnerEntity != null)
		{
			Signals.Get<OnHealEntityList>().AddListener(OnHealEntityList);
		}
	}

	public override void RemoveListeners()
	{
		base.RemoveListeners();
		if (OwnerEntity != null)
		{
			Signals.Get<OnHealEntityList>().RemoveListener(OnHealEntityList);
		}
	}

	private void OnHealEntityList(List<uint> entityList)
	{
		if (OwnerEntity != null && entityList.Contains(OwnerEntity.ID))
		{
			if (m_stopHealAnimTime <= 0f)
			{
				_animFx.gameObject.SetActive(value: true);
				_animFx.get_Item(_healEffectAnimName).enabled = true;
				_animFx.get_Item(_healEffectAnimName).time = 0f;
				_animFx.Play(_healEffectAnimName);
			}
			m_stopHealAnimTime = Time.time + AnimDuration;
		}
	}

	public override void SetActive(bool bValue)
	{
		base.SetActive(bValue);
		if (_goFx != null)
		{
			_goFx.SetActive(bValue);
		}
	}
}
