using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class BattleSceneMoveLimitEfxView : MonoBehaviour
{
	public void Init(Vector2 _1)
	{
		float num = 1f;
		transform.localScale = new Vector3(_1.x * num, transform.localScale.y, _1.y * num);
	}
}
