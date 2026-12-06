using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CompositeList))]
public class CompositeListDemo : MonoBehaviour
{
	private Color[] DEMILDDLMBN = new Color[9]
	{
		Color.black,
		Color.blue,
		Color.cyan,
		Color.gray,
		Color.green,
		Color.red,
		Color.white,
		Color.yellow,
		Color.magenta
	};

	private void Start()
	{
		CompositeList component = GetComponent<CompositeList>();
		component.itemTypeCollector = CAEOIFOMDCI;
		component.itemRenderer = IBKHNIKNMJB;
		component.NDHGHLJMJKB = 1000;
	}

	public IEEFODFFLHE CAEOIFOMDCI(int JFDBEBMJNEE)
	{
		IEEFODFFLHE result = default;
		result.MICLJJNHJEA = 200 + 50 * JFDBEBMJNEE % 200;
		result.PAPJDGEPNMB = JFDBEBMJNEE % 2;
		return result;
	}

	public void IBKHNIKNMJB(int JFDBEBMJNEE, int PAPJDGEPNMB, GameObject DNGMPHCIJAM)
	{
		Image component = DNGMPHCIJAM.GetComponent<Image>();
		component.color = DEMILDDLMBN[JFDBEBMJNEE % DEMILDDLMBN.Length];
		float y = 200 + 50 * JFDBEBMJNEE % 200;
		RectTransform component2 = component.GetComponent<RectTransform>();
		Vector2 sizeDelta = component2.sizeDelta;
		sizeDelta.y = y;
		component2.sizeDelta = sizeDelta;
	}
}
