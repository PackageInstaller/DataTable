using UnityEngine;

namespace BoBo.CharacterControllerFramework.Internal;

public static class CharacterUtils
{
	public static Vector3 GetCharacterLocationUncrouch(Character character)
	{
		Vector3 position = character.transform.position;
		position.y += character.m_capsule.CDOHeight * 0.5f;
		return position;
	}

	public static float GetCrouchHalfHeightDelta(Character character)
	{
		return character.m_capsule.CDOHeight * 0.5f - character.GetCharacterMovement().m_CrouchedHalfHeight;
	}
}
