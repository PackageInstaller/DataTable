using UnityEngine;
using UnityEngine.UI;

public class VirtualListLayoutDemo : MonoBehaviour
{
	public VirtualListLayout ListLayoutA;

	public VirtualListLayout ListLayoutB;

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
		ListLayoutA.ABEOKLHACPO = IMEGMNLEKDE;
		ListLayoutA.PLPAJEHLGFB = IBKHNIKNMJB;
		ListLayoutA.NDHGHLJMJKB = 200;
		ListLayoutB.ABEOKLHACPO = IMEGMNLEKDE;
		ListLayoutB.PLPAJEHLGFB = IBKHNIKNMJB;
		ListLayoutB.NDHGHLJMJKB = 100;
	}

	public OONLPLPJHMF IMEGMNLEKDE()
	{
		OONLPLPJHMF oONLPLPJHMF = new OONLPLPJHMF();
		GameObject gameObject = new GameObject("renderItem");
		gameObject.AddComponent<CanvasGroup>();
		gameObject.AddComponent<RectTransform>();
		gameObject.AddComponent<Image>();
		oONLPLPJHMF.DNGMPHCIJAM = gameObject;
		return oONLPLPJHMF;
	}

	public void IBKHNIKNMJB(int JFDBEBMJNEE, OONLPLPJHMF OIAPNLFMIFI)
	{
		OIAPNLFMIFI.DNGMPHCIJAM.GetComponent<Image>().color = DEMILDDLMBN[JFDBEBMJNEE % DEMILDDLMBN.Length];
	}
}
