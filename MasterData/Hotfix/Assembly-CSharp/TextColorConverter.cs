using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TextColorConverter : MonoBehaviour
{
	public enum IBCPHEAJHMB
	{
		Text,
		Image
	}

	public IBCPHEAJHMB type;

	public string[] Folder = new string[1] { "Assets\\_UI" };

	public Color Original;

	public Color Target;

	public bool RemainAlpha = true;

	private List<Graphic> DEOEEOELGGA(GameObject BPNAMLNEDMJ)
	{
		return type switch
		{
			IBCPHEAJHMB.Text => new List<Graphic>(BPNAMLNEDMJ.GetComponentsInChildren<Text>(includeInactive: true)), 
			IBCPHEAJHMB.Image => new List<Graphic>(BPNAMLNEDMJ.GetComponentsInChildren<Image>(includeInactive: true)), 
			_ => null, 
		};
	}

	public void BBIDCLOJABF()
	{
	}
}
