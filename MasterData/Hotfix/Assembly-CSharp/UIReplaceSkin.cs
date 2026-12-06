using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIReplaceSkin : MonoBehaviour
{
	[Serializable]
	private struct GraphicGroup
	{
		public int indexId;

		public Graphic component;
	}

	[SerializeField]
	private GraphicGroup[] indexedGraphic;

	[SerializeField]
	private UIReplaceSkinGroup[] m_SkinGroup;

	private static List<UIReplaceSkin> ENPFPFMJDJO = new List<UIReplaceSkin>(5);

	public void HIANLHCBBAF(int DCLFGECINEL, string ACCPPFCJFKG)
	{
		if (DCLFGECINEL < 0 || DCLFGECINEL >= m_SkinGroup.Length)
		{
			Debug.LogError($"Skinned Index:{DCLFGECINEL} Is InValid");
			return;
		}
		UIReplaceSkinGroup uIReplaceSkinGroup = m_SkinGroup[DCLFGECINEL];
		uIReplaceSkinGroup.HIANLHCBBAF(ACCPPFCJFKG);
	}

	public void OPACLMJBNOH(string LCHEENAAGGA, Color DEMILDDLMBN)
	{
		if (string.IsNullOrEmpty(LCHEENAAGGA))
		{
			Debug.LogError("换皮失败，tag不能为空");
			return;
		}
		for (int i = 0; i < m_SkinGroup.Length; i++)
		{
			if (m_SkinGroup[i].tag == LCHEENAAGGA)
			{
				OPACLMJBNOH(i, DEMILDDLMBN);
				break;
			}
		}
	}

	public static void HIANLHCBBAF(Transform OFMMBJAKPIN, string LCHEENAAGGA, string ACCPPFCJFKG, bool CEEDNFNCNAG = true)
	{
		if (OFMMBJAKPIN == null)
		{
			Debug.LogError("ReplaceImageDir trans is null");
		}
		else
		{
			HIANLHCBBAF(OFMMBJAKPIN.gameObject, LCHEENAAGGA, ACCPPFCJFKG, CEEDNFNCNAG);
		}
	}

	public static void HIANLHCBBAF(GameObject PJIBLJBPEAO, string LCHEENAAGGA, string ACCPPFCJFKG, bool CEEDNFNCNAG = true)
	{
		if (PJIBLJBPEAO == null)
		{
			Debug.LogError("ReplaceImageDir GameObject is null");
			return;
		}
		ENPFPFMJDJO.Clear();
		if (CEEDNFNCNAG)
		{
			PJIBLJBPEAO.GetComponentsInChildren(includeInactive: true, ENPFPFMJDJO);
		}
		else
		{
			UIReplaceSkin component = PJIBLJBPEAO.GetComponent<UIReplaceSkin>();
			if (component != null)
			{
				ENPFPFMJDJO.Add(component);
			}
		}
		for (int i = 0; i < ENPFPFMJDJO.Count; i++)
		{
			ENPFPFMJDJO.get_Item(i).HIANLHCBBAF(LCHEENAAGGA, ACCPPFCJFKG);
		}
	}

	public static void OPACLMJBNOH(GameObject PJIBLJBPEAO, string LCHEENAAGGA, Color DEMILDDLMBN, bool CEEDNFNCNAG = true)
	{
		if (PJIBLJBPEAO == null)
		{
			Debug.LogError("ReplaceColor GameObject is null");
			return;
		}
		ENPFPFMJDJO.Clear();
		if (CEEDNFNCNAG)
		{
			PJIBLJBPEAO.GetComponentsInChildren(includeInactive: true, ENPFPFMJDJO);
		}
		else
		{
			UIReplaceSkin component = PJIBLJBPEAO.GetComponent<UIReplaceSkin>();
			if (component != null)
			{
				ENPFPFMJDJO.Add(component);
			}
		}
		for (int i = 0; i < ENPFPFMJDJO.Count; i++)
		{
			ENPFPFMJDJO.get_Item(i).OPACLMJBNOH(LCHEENAAGGA, DEMILDDLMBN);
		}
	}

	private void MPBPDKHFOJN(Graphic GMJCMGJNLKM, Color DEMILDDLMBN)
	{
		if (!(GMJCMGJNLKM == null))
		{
			DEMILDDLMBN.a = GMJCMGJNLKM.color.a;
			GMJCMGJNLKM.color = DEMILDDLMBN;
		}
	}

	public static void OPACLMJBNOH(Transform OFMMBJAKPIN, string LCHEENAAGGA, Color DEMILDDLMBN, bool CEEDNFNCNAG = true)
	{
		if (OFMMBJAKPIN == null)
		{
			Debug.LogError("ReplaceColor trans is null");
		}
		else
		{
			OPACLMJBNOH(OFMMBJAKPIN.gameObject, LCHEENAAGGA, DEMILDDLMBN, CEEDNFNCNAG);
		}
	}

	public void OPACLMJBNOH(int DCLFGECINEL, Color DEMILDDLMBN)
	{
		if (DCLFGECINEL < 0 || DCLFGECINEL >= m_SkinGroup.Length)
		{
			Debug.LogError($"Skinned Index:{DCLFGECINEL} Is InValid");
			return;
		}
		UIReplaceSkinGroup uIReplaceSkinGroup = m_SkinGroup[DCLFGECINEL];
		uIReplaceSkinGroup.OPACLMJBNOH(DEMILDDLMBN);
	}

	public void HIANLHCBBAF(string LCHEENAAGGA, string ACCPPFCJFKG)
	{
		if (string.IsNullOrEmpty(LCHEENAAGGA))
		{
			Debug.LogError("换皮失败，tag不能为空");
			return;
		}
		for (int i = 0; i < m_SkinGroup.Length; i++)
		{
			if (m_SkinGroup[i].tag == LCHEENAAGGA)
			{
				HIANLHCBBAF(i, ACCPPFCJFKG);
				break;
			}
		}
	}

	public UIReplaceSkin()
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

	public void CKNMBAJGBDJ(int BDGGAGDOJOP, Color DEMILDDLMBN)
	{
		for (int i = 0; i < indexedGraphic.Length; i++)
		{
			if (indexedGraphic[i].indexId == BDGGAGDOJOP)
			{
				GraphicGroup graphicGroup = indexedGraphic[i];
				if (graphicGroup.component != null)
				{
					MPBPDKHFOJN(graphicGroup.component, DEMILDDLMBN);
				}
			}
		}
	}
}
