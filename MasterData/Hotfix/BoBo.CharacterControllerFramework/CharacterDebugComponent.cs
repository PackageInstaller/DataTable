using UnityEngine;

public class CharacterDebugComponent : MonoBehaviour
{
	public bool bDebug;

	private Character m_Character;

	private Controller m_Controller;

	private const float m_Distance = 1f;

	public Character OwnerCharacter
	{
		get
		{
			if (!m_Character)
			{
				m_Character = gameObject.GetComponent<Character>();
			}
			return m_Character;
		}
	}

	public Controller OwnerController
	{
		get
		{
			if (!m_Controller && (bool)m_Character)
			{
				m_Controller = m_Character.m_Controller;
			}
			return m_Controller;
		}
	}

	private void LateUpdate()
	{
		if (bDebug)
		{
			Vector3 position = OwnerCharacter.transform.position;
			Vector3 vector = position + Vector3.up * 0.05f;
			Vector3 vector2 = vector + Vector3.up * 0.05f;
			Vector3 vector3 = vector2 + Vector3.up * 0.05f;
			Vector3 forward = OwnerCharacter.transform.forward;
			Vector3 velocity = OwnerCharacter.GetCharacterMovement().Velocity;
			Vector3 currentAcceleration = OwnerCharacter.GetCharacterMovement().GetCurrentAcceleration();
			Vector3 lastMovementInputVector = OwnerCharacter.GetLastMovementInputVector();
			Debug.DrawLine(position, position + forward * 1f, Color.black);
			Debug.DrawLine(vector, vector + velocity * 1f * 0.4f, Color.white);
			Debug.DrawLine(vector2, vector2 + currentAcceleration * 1f * 0.05f, Color.green);
			Debug.DrawLine(vector3, vector3 + lastMovementInputVector * 1f, Color.red);
		}
	}
}
