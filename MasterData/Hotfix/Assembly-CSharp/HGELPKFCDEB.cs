using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HGELPKFCDEB : PFEJOJFDBCN
{
	public RectTransform LCOCFLDABAJ;

	protected GameObject PBIIAEOBHJL;

	protected override void LPGHBBNLIFA(Transform IIOABMACGMK)
	{
		LuaBindingNew component = IIOABMACGMK.GetComponent<LuaBindingNew>();
		HKNPMDEDDLE = component.JOKJKBCBJAG("mImg_Terrain") as Image;
		LCOCFLDABAJ = component.JOKJKBCBJAG("mTrans_TargetIconRoot") as RectTransform;
		PMJCJGMFHCL = HKNPMDEDDLE.rectTransform;
		KFMPKCOFJAC = component.JOKJKBCBJAG("mTran_MapPlayerRoot") as RectTransform;
		MFMGMIKAGDA = KFMPKCOFJAC.parent;
		RectTransform rectTransform = component.GMBACJEEACH<RectTransform>("mTrans_IconRoot");
		for (int i = 0; i < 3; i++)
		{
			CKGANNCNEOO[i] = rectTransform.GetChild(i).GetComponent<RectTransform>();
		}
		ANMAALFOGFO = component.JOKJKBCBJAG("mText_BoxNum") as Text;
		LANEAGIGLOP = ANMAALFOGFO?.transform.parent;
		ScrollListChild component2 = LCOCFLDABAJ.GetComponent<ScrollListChild>();
		PBIIAEOBHJL = component2.childItem.gameObject;
		BEOFGPMIFGN(component);
		BMHIJAOOJCL();
	}

	public GameObject JFFAGHMPGNK(IAJJCPPMILO OLHENONLIMO)
	{
		if (OLHENONLIMO == IAJJCPPMILO.EasterEggQuest)
		{
			return Object.Instantiate(CKABOMNFOLJ.EOOJPPCBNLE<GameObject>("Assets/_UI/Darkzone/DarkzoneMarkQuest2Item.prefab"), LCOCFLDABAJ);
		}
		return Object.Instantiate(PBIIAEOBHJL, LCOCFLDABAJ);
	}

	public HGELPKFCDEB(Transform IIOABMACGMK)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ != 72)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}
}
