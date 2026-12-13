using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class MarginReversejHorizontalCompoment : MonoBehaviour
{
	private void Awake()
	{
		UIUtility.MarginReverseHorizontal(gameObject.transform as RectTransform);
	}
}
