using UnityEngine;

namespace GameLogic.UI;

[ExecuteInEditMode]
public class UIScaleKeeper : MonoBehaviour
{
	private void Update()
	{
		transform.localScale = UIMgr.UiScaleRatio;
	}
}
