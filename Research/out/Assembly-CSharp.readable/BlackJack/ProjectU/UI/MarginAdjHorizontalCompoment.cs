using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class MarginAdjHorizontalCompoment : MonoBehaviour
{
	private void Awake()
	{
		UIUtility.MarginAdjustHorizontal(gameObject.transform as RectTransform);
	}
}
