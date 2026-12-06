using UnityEngine;
using UnityEngine.UI;

public class DragSlideShow : MonoBehaviour
{
	private int EHFFENEBLBA;

	private int IPHCJBPCJOO;

	public float speed;

	public float space;

	public RectTransform left;

	public RectTransform right;

	public RectTransform content;

	private float NPCEELOLOPB;

	private void DFCNDMINKNN(float MDLJCPCEJCM, RectTransform OIAPNLFMIFI)
	{
		OIAPNLFMIFI.anchoredPosition += new Vector2(MDLJCPCEJCM * speed * Time.deltaTime, 0f);
		if (MDLJCPCEJCM > 0f && OIAPNLFMIFI.anchoredPosition.x >= right.anchoredPosition.x)
		{
			RectTransform component = content.GetChild(EHFFENEBLBA).GetComponent<RectTransform>();
			OIAPNLFMIFI.anchoredPosition = new Vector2(component.anchoredPosition.x - space, component.anchoredPosition.y);
			EHFFENEBLBA = OIAPNLFMIFI.GetSiblingIndex();
			IPHCJBPCJOO = EHFFENEBLBA + 1;
			if (IPHCJBPCJOO > content.childCount - 1)
			{
				IPHCJBPCJOO = EHFFENEBLBA - 1;
			}
		}
		if (MDLJCPCEJCM < 0f && OIAPNLFMIFI.anchoredPosition.x <= left.anchoredPosition.x)
		{
			RectTransform component2 = content.GetChild(IPHCJBPCJOO).GetComponent<RectTransform>();
			OIAPNLFMIFI.anchoredPosition = new Vector2(component2.anchoredPosition.x + space, component2.anchoredPosition.y);
			IPHCJBPCJOO = OIAPNLFMIFI.GetSiblingIndex();
			EHFFENEBLBA = IPHCJBPCJOO - 1;
			if (EHFFENEBLBA < 0)
			{
				EHFFENEBLBA = IPHCJBPCJOO + 1;
			}
		}
	}

	private void Start()
	{
		EHFFENEBLBA = 0;
		IPHCJBPCJOO = content.childCount - 1;
		for (int i = 0; i < content.childCount; i++)
		{
			content.GetChild(i).GetChild(0).GetComponent<Text>()
				.text = i.ToString();
		}
	}

	private void Update()
	{
		if (GFInput.GetMouseButtonDown(0))
		{
			NPCEELOLOPB = GFInput.mousePosition.x;
		}
		if (GFInput.GetMouseButton(0))
		{
			for (int i = 0; i < content.childCount; i++)
			{
				DFCNDMINKNN(GFInput.mousePosition.x - NPCEELOLOPB, content.GetChild(i).GetComponent<RectTransform>());
			}
			NPCEELOLOPB = GFInput.mousePosition.x;
		}
	}

	public DragSlideShow()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
