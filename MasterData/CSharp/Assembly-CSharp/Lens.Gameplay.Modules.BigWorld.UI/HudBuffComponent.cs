using System;
using Azur.Gameplay.Table;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class HudBuffComponent : HudSubBaseComponent
{
	public GameObject buffGo;

	public LImage buffIcon;

	public LImage buffMask;

	public LTextMeshProUGUI buffDesc;

	public GameObject debuffGo;

	public LImage debuffIcon;

	public LImage debuffMask;

	public LTextMeshProUGUI debuffDesc;

	public GameObject animRoot;

	private Action<int> m_onCompleteCb;

	private float m_timer;

	private int m_index;

	private bool m_isInit;

	public void Show(TDBuffInfo info, Action<int> cb = null)
	{
		animRoot.SetActive(value: false);
		debuffGo.SetActive(info.type == 2);
		buffGo.SetActive(info.type != 2);
		if (info.type == 2)
		{
			debuffIcon.LoadSprite(info.unitId[0]);
			debuffMask.LoadSprite(info.unitId[0]);
			debuffDesc.text = info.tips.value;
		}
		else
		{
			buffIcon.LoadSprite(info.unitId[0]);
			buffMask.LoadSprite(info.unitId[0]);
			buffDesc.text = info.tips.value;
		}
		animRoot.SetActive(value: true);
		m_onCompleteCb = cb;
		m_isInit = true;
	}

	public void SetIndex(int index)
	{
		m_index = index;
	}

	public int GetIndex()
	{
		return m_index;
	}

	public void Tick()
	{
		if (m_isInit)
		{
			if (m_timer > 2.5f)
			{
				Hide();
			}
			else
			{
				m_timer += Time.deltaTime;
			}
		}
	}

	public void Hide(bool notCallback = false)
	{
		animRoot.SetActive(value: false);
		m_timer = 0f;
		m_isInit = false;
		if (m_onCompleteCb != null && !notCallback)
		{
			m_onCompleteCb(m_index);
		}
	}
}
