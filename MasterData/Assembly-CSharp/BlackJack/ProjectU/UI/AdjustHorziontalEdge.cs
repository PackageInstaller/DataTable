using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class AdjustHorziontalEdge : MonoBehaviour
{
	private void Awake()
	{
		UIUtility.MarginAdjustHorizontal2(gameObject.transform as RectTransform);
	}
}
