using Azur.Gameplay.Table;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class BuffElementComponent : BuffComponent
{
	private int curLayer;

	public LImage img_buff;

	public LImage img_mask;

	public GameObject go_buff;

	public RectTransform scale_content;

	public LImage endFiled;

	public Animation ani_name;

	public Animation ani_flash_name;

	private string currentAnimationName = "";

	private int m_remainingTime;

	public BuffElementTMPComponent pairedTmp { get; private set; }

	public void SetPairedTmp(BuffElementTMPComponent tmp)
	{
		pairedTmp = tmp;
	}

	public override void SetElement(BaseElement e)
	{
		base.SetElement(e);
		pairedTmp?.SetElement(e);
	}

	public override void RefreshElement(BaseElement ele)
	{
		base.RefreshElement(ele);
		pairedTmp?.RefreshElement(ele);
	}

	public override void Refresh()
	{
		base.Refresh();
		if (element == null || element.free || element.config == null)
		{
			pairedTmp?.Refresh();
			return;
		}
		curLayer = element.numberLayers;
		TDBuffInfo data = TDBaseTable<TDBuffInfoTable, TDBuffInfo, int>.GetData(element.elementConfigId);
		if (data == null || data.unitId.Length == 0)
		{
			pairedTmp?.Refresh();
			return;
		}
		go_buff.SetActive(value: true);
		img_mask.enabled = false;
		img_buff.LoadSprite(data.unitId[0]);
		pairedTmp?.Refresh();
	}

	public override void InternalUpdate(float deltaTime)
	{
		base.InternalUpdate(deltaTime);
		if (element == null || element.free || element.config == null)
		{
			return;
		}
		float f = element.endTime - TimeManager.localTime;
		if (!element.forever && m_remainingTime != Mathf.CeilToInt(f))
		{
			m_remainingTime = Mathf.CeilToInt(f);
			if (m_remainingTime <= 0)
			{
				element.free = true;
			}
		}
		if (m_remainingTime > 3 || element.forever)
		{
			ani_flash_name.Play("anim_battle_buffElement_flash_init");
			pairedTmp?.PlayFlashAnim("anim_battle_buffElement_flash_init");
			currentAnimationName = "anim_battle_buffElement_flash_init";
		}
		else if (currentAnimationName != "anim_battle_buffElement_flash")
		{
			ani_flash_name.Play("anim_battle_buffElement_flash");
			pairedTmp?.PlayFlashAnim("anim_battle_buffElement_flash");
			currentAnimationName = "anim_battle_buffElement_flash";
		}
		if (!ani_flash_name.isPlaying)
		{
			currentAnimationName = string.Empty;
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		BuffComponent.RestoreOnceAnimationPose(ani_name);
	}

	public override void Init()
	{
		base.Init();
		m_remainingTime = 0;
		string text = ((TDBaseTable<TDBuffInfoTable, TDBuffInfo, int>.GetData(element.elementConfigId).type == 1) ? "anim_battle_buffElement_buff_show" : "anim_battle_buffElement_debuff_show");
		ani_name.Play(text);
		pairedTmp?.PlayNameAnim(text);
	}
}
