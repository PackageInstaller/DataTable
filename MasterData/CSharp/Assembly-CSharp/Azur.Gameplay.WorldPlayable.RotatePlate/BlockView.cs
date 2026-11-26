using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.RotatePlate;

internal class BlockView : IClass
{
	private Transform m_Transform;

	private Vector3 m_DoorOpenOffset;

	private RotatePlateFlowPerformControl m_FlowControl;

	private bool m_FlowControlNotFound;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public ERotatePlateCircle circle { get; private set; }

	public int originPos { get; private set; }

	public PlayableObjectSpawner playableObject { get; private set; }

	public Transform transform
	{
		get
		{
			if (m_Transform == null)
			{
				PlayableObjectSpawner playableObjectSpawner = playableObject;
				if (playableObjectSpawner != null && playableObjectSpawner.TryGetWorldInstance(out var worldInstance))
				{
					m_Transform = worldInstance.transform;
				}
			}
			return m_Transform;
		}
	}

	public bool isDoorOpened { get; private set; }

	public RotatePlateFlowPerformControl flowControl
	{
		get
		{
			if (m_FlowControl == null && !m_FlowControlNotFound)
			{
				if (transform == null)
				{
					return null;
				}
				IModel component = transform.GetComponent<IModel>();
				if (component is ItemModelControl itemModelControl)
				{
					foreach (Component otherComponent in itemModelControl.otherComponents)
					{
						if (otherComponent is RotatePlateFlowPerformControl rotatePlateFlowPerformControl)
						{
							m_FlowControl = rotatePlateFlowPerformControl;
							break;
						}
					}
				}
				else if (component is ModelControl modelControl)
				{
					foreach (Component component2 in modelControl.components)
					{
						if (component2 is RotatePlateFlowPerformControl rotatePlateFlowPerformControl2)
						{
							m_FlowControl = rotatePlateFlowPerformControl2;
							break;
						}
					}
				}
				if (!m_FlowControl)
				{
					m_FlowControl = transform.GetComponent<RotatePlateFlowPerformControl>();
				}
				if (!m_FlowControl)
				{
					m_FlowControlNotFound = true;
				}
			}
			return m_FlowControl;
		}
	}

	public float curAngle { get; internal set; }

	public void Init(ERotatePlateCircle circle, int startPos, float startAngle, PlayableObjectSpawner playableObjectSpawner)
	{
		if (playableObjectSpawner != null)
		{
			this.circle = circle;
			originPos = startPos;
			playableObject = playableObjectSpawner;
			curAngle = startAngle;
			playableObject.RegisterInstanceCreateCallback(OnInstanceCreated, invokeCallbackIfCreated: true);
			_ = (bool)transform;
		}
	}

	public void SetDoorOpened(Vector3 openOffset, bool applyImmediately = false)
	{
		if (!isDoorOpened)
		{
			isDoorOpened = true;
			m_DoorOpenOffset = openOffset;
			if (applyImmediately)
			{
				ApplyDoorOpened();
			}
		}
	}

	private void OnInstanceCreated(AzurUnitInstanceComponentBase componentBase)
	{
		m_Transform = null;
		m_FlowControl = null;
		m_FlowControlNotFound = false;
		if (isDoorOpened)
		{
			ApplyDoorOpened();
		}
	}

	private void ApplyDoorOpened()
	{
		Transform transform = this.transform;
		if ((bool)transform)
		{
			transform.position += m_DoorOpenOffset;
		}
	}

	public void OnReset()
	{
		playableObject?.UnregisterInstanceCreateCallback(OnInstanceCreated);
		m_Transform = null;
		m_DoorOpenOffset = Vector3.zero;
		isDoorOpened = false;
		m_FlowControl = null;
		m_FlowControlNotFound = false;
		circle = ERotatePlateCircle.None;
		originPos = 0;
		playableObject = null;
	}
}
