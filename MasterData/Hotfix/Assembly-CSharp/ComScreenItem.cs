using UnityEngine;
using UnityEngine.UI;

public class ComScreenItem : MonoBehaviour
{
	private Transform CLOKJBDCILM;

	public Button m_BtnSort;

	public Button m_BtnAscend;

	public Text m_TextSortName;

	public void PKBKGFGNFBL(int KFHKDLHKMLC)
	{
		m_TextSortName.text = HOMJKCMHFCE.OEFJKLGKDEC(KFHKDLHKMLC);
	}

	public ComScreenItem(Transform PPJGFEAOAKE, Transform NMMILDIJDLE)
	{
		CLOKJBDCILM = PPJGFEAOAKE;
		CLOKJBDCILM.SetParent(NMMILDIJDLE, worldPositionStays: false);
		m_BtnSort = BJELBPNBMGF.HFDJAMHIMAA<Button>(CLOKJBDCILM, "Btn_Dropdown");
		m_BtnAscend = BJELBPNBMGF.HFDJAMHIMAA<Button>(CLOKJBDCILM, "Btn_Screen");
		m_TextSortName = BJELBPNBMGF.HFDJAMHIMAA<Text>(CLOKJBDCILM, "Btn_Dropdown/Text_SuitName");
	}
}
