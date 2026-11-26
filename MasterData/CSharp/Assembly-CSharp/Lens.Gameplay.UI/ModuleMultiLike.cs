using System;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleMultiLike : UIModule
{
	private LButton m_ToggleLike;

	private GameObject m_GoOn;

	private GameObject m_GoOff;

	private GameObject m_Go;

	private Action<bool> m_OnClick;

	private bool m_IsOn;

	public void SetOnClick(Action<bool> onClick)
	{
		m_OnClick = onClick;
	}

	public void UpdatePos(Vector3 pos)
	{
		if ((bool)m_Go)
		{
			m_Go.transform.localPosition = pos;
		}
	}

	public void SetVisible(bool visible)
	{
		gameObject.SetActive(visible);
	}

	public void Refresh(bool isLiked)
	{
		m_GoOn.SetActive(isLiked);
		m_GoOff.SetActive(!isLiked);
	}

	public override void Created()
	{
		InitStaticUI();
		m_ToggleLike?.onClick.AddListener(OnToggleLike);
	}

	public override void OnOpen()
	{
		Refresh(m_IsOn);
	}

	public override void Destroy()
	{
		m_ToggleLike.onClick.RemoveListener(OnToggleLike);
		base.Destroy();
		ClearStaticUI();
	}

	private void InitStaticUI()
	{
		m_ToggleLike = bind.GetComponent<LButton>("toggle_like");
		m_GoOn = bind.GetComponent<RectTransform>("on")?.gameObject;
		m_GoOff = bind.GetComponent<RectTransform>("off")?.gameObject;
		m_Go = bind.GetComponent<RectTransform>("ModuleMultiLike")?.gameObject;
		if (m_Go == null)
		{
			MJLog.LogError("ModuleMultiLike Get ModuleMultiLike failed, gameobject name: {0}", gameObject.name);
		}
		if (m_ToggleLike == null)
		{
			MJLog.LogError("ModuleMultiLike Get toggle_like failed, gameobject name: {0}", gameObject.name);
		}
		if (m_GoOn == null)
		{
			MJLog.LogError("ModuleMultiLike Get on failed, gameobject name: {0}", gameObject.name);
		}
		if (m_GoOff == null)
		{
			MJLog.LogError("ModuleMultiLike Get off failed, gameobject name: {0}", gameObject.name);
		}
	}

	private void ClearStaticUI()
	{
		m_ToggleLike = null;
		m_GoOn = null;
		m_GoOff = null;
	}

	private void OnToggleLike()
	{
		m_IsOn = !m_IsOn;
		m_OnClick?.Invoke(m_IsOn);
		Refresh(m_IsOn);
	}
}
