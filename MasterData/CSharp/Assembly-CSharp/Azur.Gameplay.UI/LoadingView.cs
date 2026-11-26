using UnityEngine;

namespace Azur.Gameplay.UI;

public class LoadingView : UIModule
{
	private const string ICON_ACTIVE = "iconActive";

	private const string ROTATION = "rotation";

	private GameObjectBinderWrapBool m_iconActive;

	private RectTransformBinderWrapQuaternion m_rotation;

	private TimerComponent m_timer;

	private float _rotateZ;

	public override void BindComponent()
	{
		base.BindComponent();
		m_iconActive = new GameObjectBinderWrapBool("iconActive", bind);
		m_rotation = new RectTransformBinderWrapQuaternion("rotation", bind);
	}

	public override void Created()
	{
		_rotateZ = 0f;
		ClearTimer();
		m_timer = AddComponent<TimerComponent>();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		_rotateZ = 0f;
		OnClearTimer();
	}

	public override void OnClose()
	{
		base.OnClose();
		_rotateZ = 0f;
		OnClearTimer();
	}

	private void OnClearTimer()
	{
		if (m_timer != null)
		{
			m_timer.RemoveTimer("loadingViewTimer");
			m_timer.Destroy();
			m_timer = null;
		}
	}

	public void DoShow()
	{
		ClearTimer();
		_rotateZ = 0f;
		m_iconActive.Value = true;
		m_rotation.Value = Quaternion.Euler(new Vector3(0f, 0f, 0f));
		m_timer.AddTimer("loadingViewTimer", (float _) =>
		{
			_rotateZ -= 30f;
			m_rotation.Value = Quaternion.Euler(new Vector3(0f, 0f, _rotateZ));
		}, 0.1f);
	}

	public void DoHide()
	{
		ClearTimer();
		_rotateZ = 0f;
		m_iconActive.Value = false;
		m_rotation.Value = Quaternion.Euler(new Vector3(0f, 0f, 0f));
	}
}
