using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class SceneObjView : MonoBehaviour
{
	public virtual void Init()
	{
	}

	public virtual void SetActive(bool p1)
	{
		gameObject.SetActiveSafely(p1);
	}

	public virtual void ResetView()
	{
	}
}
