using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class ReverseAdjustHorziontalEdge : MonoBehaviour
{
	private void Awake()
	{
		UIUtility.ReverseAdjustHorizontal2(gameObject.transform as RectTransform);
	}
}
