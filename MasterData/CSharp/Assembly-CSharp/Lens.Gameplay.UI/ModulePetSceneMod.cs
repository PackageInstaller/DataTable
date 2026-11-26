using System;
using Azur.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModulePetSceneMod : UIModule
{
	private const string ON_DRAG_BEGIN = "on_drag_begin";

	private const string ON_DRAG = "on_drag";

	private const string ON_DRAG_END = "on_drag_end";

	private LDragButtonBinderWrap<UnityAction<Vector2>> m_onDragBegin;

	private LDragButtonBinderWrap<UnityAction<Vector2>> m_onDrag;

	private LDragButtonBinderWrap<UnityAction<Vector2>> m_onDragEnd;

	private Vector3 m_modEuler = Vector3.zero;

	private float m_oldDragX;

	private const float DragScale = 0.3f;

	public UnityAction<Vector3> m_rotateCallback;

	public override void BindComponent()
	{
		base.BindComponent();
		m_onDragBegin = new LDragButtonBinderWrap<UnityAction<Vector2>>("on_drag_begin", bind);
		m_onDrag = new LDragButtonBinderWrap<UnityAction<Vector2>>("on_drag", bind);
		m_onDragEnd = new LDragButtonBinderWrap<UnityAction<Vector2>>("on_drag_end", bind);
	}

	public override void Created()
	{
		m_onDragBegin.Add = OnDragBegin;
		m_onDrag.Add = OnDrag;
		m_onDragEnd.Add = OnDragEnd;
		ResetRotation();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		ResetRotation();
	}

	public void SetRotateCallback(UnityAction<Vector3> callback)
	{
		m_rotateCallback = (UnityAction<Vector3>)Delegate.Combine(m_rotateCallback, callback);
	}

	public void ResetRotation()
	{
		m_modEuler = Vector3.zero;
		ApplyScenePetRotation();
	}

	private void OnDragBegin(Vector2 pos)
	{
		m_oldDragX = pos.x;
		ApplyScenePetRotation();
	}

	private void OnDrag(Vector2 pos)
	{
		float num = (m_oldDragX - pos.x) * 0.3f;
		m_modEuler = new Vector3(0f, m_modEuler.y + num, 0f);
		ApplyScenePetRotation();
		m_oldDragX = pos.x;
	}

	private void OnDragEnd(Vector2 pos)
	{
		float num = (m_oldDragX - pos.x) * 0.3f;
		m_modEuler = new Vector3(0f, m_modEuler.y + num, 0f);
		ApplyScenePetRotation();
		m_oldDragX = pos.x;
	}

	private void ApplyScenePetRotation()
	{
		m_rotateCallback?.Invoke(m_modEuler);
	}
}
