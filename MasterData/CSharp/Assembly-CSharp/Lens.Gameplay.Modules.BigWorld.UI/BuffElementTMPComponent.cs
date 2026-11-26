using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class BuffElementTMPComponent : BuffComponent
{
	public LTextMeshProUGUI txt_num;

	public LTextMeshProUGUI endTime;

	public Animation ani_name;

	public Animation ani_flash_name;

	private int curLayer;

	private int m_remainingTime;

	public void PlayNameAnim(string animName)
	{
		if (ani_name != null && !string.IsNullOrEmpty(animName))
		{
			ani_name.Play(animName);
		}
	}

	public void PlayFlashAnim(string animName)
	{
		if (ani_flash_name != null && !string.IsNullOrEmpty(animName))
		{
			ani_flash_name.Play(animName);
		}
	}

	public override void Refresh()
	{
		base.Refresh();
		if (element == null || element.free || element.config == null)
		{
			return;
		}
		curLayer = element.numberLayers;
		if (txt_num != null)
		{
			if (element.combineType == ECombineType.Overlying)
			{
				txt_num.text = curLayer.ToString();
			}
			else
			{
				txt_num.text = string.Empty;
			}
		}
	}

	public override void InternalUpdate(float deltaTime)
	{
		base.InternalUpdate(deltaTime);
		if (element == null || element.free || element.config == null)
		{
			return;
		}
		float f = element.endTime - TimeManager.localTime;
		if (!element.forever)
		{
			if (m_remainingTime == Mathf.CeilToInt(f))
			{
				return;
			}
			m_remainingTime = Mathf.CeilToInt(f);
			if (m_remainingTime > 0)
			{
				if (endTime != null)
				{
					endTime.text = $"{m_remainingTime}s";
				}
				return;
			}
			if (endTime != null)
			{
				endTime.text = string.Empty;
			}
			element.free = true;
		}
		else if (endTime != null)
		{
			endTime.text = string.Empty;
		}
	}

	public override void Init()
	{
		base.Init();
		m_remainingTime = 0;
		if (txt_num != null && txt_num.material != null)
		{
			txt_num.material.SetFloat("_CheckIsInRect", 0f);
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		BuffComponent.RestoreOnceAnimationPose(ani_name);
	}

	public override void DoReset()
	{
		base.DoReset();
		m_remainingTime = 0;
		curLayer = 0;
		if (txt_num != null)
		{
			txt_num.text = string.Empty;
		}
		if (endTime != null)
		{
			endTime.text = string.Empty;
		}
	}
}
