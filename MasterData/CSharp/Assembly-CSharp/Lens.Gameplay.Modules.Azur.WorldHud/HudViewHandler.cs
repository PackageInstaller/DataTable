using System;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.WorldHud;

public class HudViewHandler : IClass
{
	protected HudDataHandler m_DataHandler;

	protected GameObject m_gameObject;

	protected RectTransform m_RectTransform;

	protected Vector2 m_NativeSize;

	protected Vector2 m_Scale;

	protected bool m_Active = true;

	public HudDataHandler DataHandler => m_DataHandler;

	public GameObject Gameobject => m_gameObject;

	public Vector2 UISize => m_NativeSize * m_Scale;

	public int Uuid
	{
		get
		{
			if (m_DataHandler == null)
			{
				return -1;
			}
			return m_DataHandler.Uuid;
		}
	}

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void Update(float dtime)
	{
		if (!(m_gameObject == null) && m_Active && m_gameObject.activeInHierarchy)
		{
			CaculateTransform();
		}
	}

	public virtual void OnReset()
	{
		HudDataHandler dataHandler = m_DataHandler;
		dataHandler.onActiveExptAoiChange = (Action<bool, int>)Delegate.Remove(dataHandler.onActiveExptAoiChange, new Action<bool, int>(OnActiveDataChange));
		HudDataHandler dataHandler2 = m_DataHandler;
		dataHandler2.onActiveChange = (Action<bool, int>)Delegate.Remove(dataHandler2.onActiveChange, new Action<bool, int>(OnActiveDataChange));
		if (m_RectTransform != null)
		{
			m_RectTransform.SetScale(0f, 0f, 0f);
			m_RectTransform.sizeDelta = m_NativeSize;
			m_RectTransform = null;
		}
		m_NativeSize = Vector2.zero;
		m_Scale = Vector2.zero;
		m_DataHandler = null;
		m_gameObject = null;
		m_Active = false;
	}

	public virtual void OnGameObjectLoadDone(GameObject gameObject)
	{
		m_gameObject = gameObject;
		m_RectTransform = m_gameObject.transform as RectTransform;
		m_Active = true;
	}

	public void AfterGameObjectLoadDone()
	{
		if (m_RectTransform != null)
		{
			m_NativeSize = m_RectTransform.sizeDelta;
		}
		if (m_DataHandler.HudType == WorldHudDefine.EWorldHudType.HeroOverHurt)
		{
			HudDataHandler dataHandler = m_DataHandler;
			dataHandler.onActiveChange = (Action<bool, int>)Delegate.Combine(dataHandler.onActiveChange, new Action<bool, int>(OnActiveDataChange));
		}
		else
		{
			HudDataHandler dataHandler2 = m_DataHandler;
			dataHandler2.onActiveExptAoiChange = (Action<bool, int>)Delegate.Combine(dataHandler2.onActiveExptAoiChange, new Action<bool, int>(OnActiveDataChange));
		}
		SetActive(DataHandler.IsActiveExceptAoi);
	}

	private void OnActiveDataChange(bool active, int uuid)
	{
		if (m_DataHandler.HudType == WorldHudDefine.EWorldHudType.HeroOverHurt)
		{
			SetActive(!DataHandler.NeedHide);
		}
		else
		{
			SetActive(DataHandler.IsActiveExceptAoi);
		}
	}

	public virtual void RefreshView()
	{
	}

	public virtual void CaculateTransform()
	{
		if (!(m_gameObject == null))
		{
			if (m_DataHandler.AttachedInfo.Target != null)
			{
				m_gameObject.transform.position = m_DataHandler.AttachedInfo.Target.position + m_DataHandler.AttachedInfo.PosOffset;
				m_gameObject.transform.rotation = m_DataHandler.AttachedInfo.RotOffset * m_DataHandler.AttachedInfo.Target.rotation;
			}
			else
			{
				m_gameObject.transform.position = m_DataHandler.AttachedInfo.PosOffset;
				m_gameObject.transform.rotation = m_DataHandler.AttachedInfo.RotOffset;
			}
			if (m_DataHandler.LookAtCamera && CameraManager.mainCamera != null)
			{
				m_gameObject.transform.LookAt(CameraManager.mainCamera.transform);
				m_gameObject.transform.forward = CameraManager.mainCamera.transform.forward;
			}
		}
	}

	protected virtual void SetActive(bool active)
	{
		m_gameObject?.SetActive(active);
	}

	protected void SetScale(float x, float y)
	{
		m_Scale = new Vector2(x, y);
	}

	public void Init(HudDataHandler data)
	{
		m_DataHandler = data;
	}
}
