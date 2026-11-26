using Cinemachine;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CharacterMovement;

public class PointClick : MonoBehaviour
{
	private AliveEntity _entity;

	private CinemachineComposer _composer;

	private GameObject _cube;

	private Vector3 m_lastPosition = Vector3.zero;

	private void Awake()
	{
		_cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
		Collider component = _cube.GetComponent<Collider>();
		if (component != null)
		{
			Object.DestroyImmediate(component);
		}
		_cube.SetActive(value: false);
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void Update()
	{
		if (!Input.GetMouseButtonUp(0) || !Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out var hitInfo, 999f))
		{
			return;
		}
		Vector3 point = hitInfo.point;
		if (!(Vector3.Distance(m_lastPosition, point) < 0.01f))
		{
			m_lastPosition = point;
			_cube.transform.position = point;
			if (EntityManager.ControllingEntity.entity != null)
			{
				SetAIDestinationArgs setAIDestinationArgs = new SetAIDestinationArgs();
				setAIDestinationArgs.destination = point;
				EntityManager.ControllingEntity.entity.Transmit(ETransmitType.SetAIDestination, setAIDestinationArgs);
			}
		}
	}
}
