using UnityEngine;
using UnityEngine.UI;

public class VirtualListDemo : MonoBehaviour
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
		VirtualList component = GetComponent<VirtualList>();
		component.itemProvider = IMEGMNLEKDE;
		component.itemRenderer = IBKHNIKNMJB;
		component.NDHGHLJMJKB = 100000;
	}

	public void IBKHNIKNMJB(int JFDBEBMJNEE, OONLPLPJHMF OIAPNLFMIFI)
	{
		OIAPNLFMIFI.DNGMPHCIJAM.GetComponent<Image>().color = DEMILDDLMBN[JFDBEBMJNEE % DEMILDDLMBN.Length];
	}

	public OONLPLPJHMF IMEGMNLEKDE()
	{
		OONLPLPJHMF oONLPLPJHMF = new OONLPLPJHMF();
		GameObject gameObject = new GameObject("renderItem");
		gameObject.AddComponent<RectTransform>();
		gameObject.AddComponent<Image>();
		oONLPLPJHMF.DNGMPHCIJAM = gameObject;
		return oONLPLPJHMF;
	}
}
