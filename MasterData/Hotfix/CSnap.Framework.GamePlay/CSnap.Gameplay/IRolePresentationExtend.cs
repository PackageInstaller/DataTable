using UnityEngine;

namespace CSnap.Gameplay;

public interface IRolePresentationExtend
{
	Transform LogicRoot { get; }

	Transform PresentationRoot { get; }

	void AfterPresentationRootUpdate(Vector3 actualVelocity, float deltaTime);
}
