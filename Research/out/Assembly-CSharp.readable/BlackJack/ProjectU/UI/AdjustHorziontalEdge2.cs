using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class AdjustHorziontalEdge2 : MonoBehaviour
{
	private void Awake()
	{
		UIUtility.MarginAdjustHorizontal3(gameObject.transform as RectTransform);
	}
}
