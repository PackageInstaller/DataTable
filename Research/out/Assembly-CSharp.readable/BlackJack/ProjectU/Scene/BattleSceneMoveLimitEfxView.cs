using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class BattleSceneMoveLimitEfxView : MonoBehaviour
{
	public void Init(Vector2 p1)
	{
		float num = 1f;
		transform.localScale = new Vector3(p1.x * num, transform.localScale.y, p1.y * num);
	}
}
