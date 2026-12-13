using UnityEngine;

namespace BlackJack.ProjectU.UI;

public interface ICaveRaidScene
{
	float GetPos();

	void SetPos(float _1);

	void SetActorPos(Vector3 _1);

	void StartActorMove(float _1);

	void StopActorMove(float _1);
}
