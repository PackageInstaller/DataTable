using UnityEngine;

public interface ITImelineRetarget<T> where T : MonoBehaviour
{
	bool IsTimelineMainCharacter { get; }

	void ReTarget(GameObject newTarget);
}
public interface ITImelineRetarget : ITImelineRetarget<MonoBehaviour>
{
	GameObject gameObject { get; }

	void Retarget()
	{
		ReTarget(gameObject);
	}

	GameObject GetCharacterRoot();
}
