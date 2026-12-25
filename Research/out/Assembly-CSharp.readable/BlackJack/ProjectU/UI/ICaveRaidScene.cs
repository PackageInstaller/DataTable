using UnityEngine;

namespace BlackJack.ProjectU.UI;

public interface ICaveRaidScene
{
	float GetPos();

	void SetPos(float p1);

	void SetActorPos(Vector3 p1);

	void StartActorMove(float p1);

	void StopActorMove(float p1);
}
