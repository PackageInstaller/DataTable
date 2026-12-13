using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class SceneObjView : MonoBehaviour
{
	public virtual void Init()
	{
	}

	public virtual void SetActive(bool _1)
	{
		gameObject.SetActiveSafely(_1);
	}

	public virtual void ResetView()
	{
	}
}
