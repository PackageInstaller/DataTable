using UnityEngine;

namespace GameLogic.GameModules.CombatModule;

public class PositionKeeper : MonoBehaviour
{
	private Vector3 _startPos;

	private void Start()
	{
		_startPos = transform.position;
	}

	private void Update()
	{
		transform.position = _startPos;
	}

	private void OnEnable()
	{
		Start();
	}
}
