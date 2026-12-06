using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace DarkSpace.AVG;

public class DzAdvUguiSelectionManager : MonoBehaviour
{
	protected enum AKDGGLPJOMA
	{
		None,
		Change
	}

	[CompilerGenerated]
	private sealed class JMDMKNLFNLO
	{
		public JCIAMGCFHOD selectionData;

		internal bool JDCPFNNADDB(GameObject x)
		{
			return x.name == selectionData.GEPGONNMGBP;
		}

		public JMDMKNLFNLO()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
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

	[CompilerGenerated]
	private KFLHJODDAMO HHOOHHPFHIL__BackingField;

	[SerializeField]
	protected AKDGGLPJOMA selectedColorMode;

	[SerializeField]
	protected Color selectedColor = new Color(0.8f, 0.8f, 0.8f);

	[SerializeField]
	protected List<GameObject> prefabList;

	private VerticalLayoutGroup DEDMDADKINL;

	private CanvasGroup DOBGCNIGHBB;

	private List<GameObject> FJCKKPPFOEF = new List<GameObject>();

	private Transform NDNOIOMJCGA;

	public KFLHJODDAMO AFCNKFAELJK
	{
		[CompilerGenerated]
		get
		{
			return HHOOHHPFHIL__BackingField;
		}
		[CompilerGenerated]
		set
		{
			HHOOHHPFHIL__BackingField = value;
		}
	}

	protected List<GameObject> AINBKBCEPEG => prefabList;

	protected KFLHCNILMAJ DKNAPGFFHBI => AFCNKFAELJK.DFHENCCJMJB;

	public VerticalLayoutGroup CHKAFKFPHIC => LHNGKALMHLN.FGHENAKNPKN(this, ref DEDMDADKINL);

	private CanvasGroup ADBIBNOJKBJ => LHNGKALMHLN.EDMFCKNEDOJ(gameObject, ref DOBGCNIGHBB);

	public List<GameObject> OLDCFFCHHMK => FJCKKPPFOEF;

	protected virtual void CPCCCGIOLPO(GameObject PJIBLJBPEAO, int JFDBEBMJNEE)
	{
		JCIAMGCFHOD dMLAAAJAFLL = DKNAPGFFHBI.JKNJHLCKBDN.get_Item(JFDBEBMJNEE);
		PJIBLJBPEAO.GetComponentInChildren<DzAdvUguiSelection>().LPGHBBNLIFA(dMLAAAJAFLL, EEADMCGNGEA);
	}

	protected virtual void KGMHJINBNED()
	{
		if (OLDCFFCHHMK != null)
		{
			foreach (GameObject item in OLDCFFCHHMK)
			{
				Object.Destroy(item);
			}
			OLDCFFCHHMK.Clear();
		}
		if (null != NDNOIOMJCGA)
		{
			NDNOIOMJCGA.gameObject.SetActive(value: false);
		}
	}

	protected virtual void EEADMCGNGEA(DzAdvUguiSelection OIAPNLFMIFI)
	{
		DKNAPGFFHBI.MLOGMAKDOEA(OIAPNLFMIFI.MDOEPDEILIN);
		KGMHJINBNED();
	}

	protected virtual void Awake()
	{
		NDNOIOMJCGA = transform.Find("Root");
		KGMHJINBNED();
	}

	public virtual void ALDBFKINOCC(KFLHCNILMAJ BCLHOEEIHEF)
	{
		OKPBBFCEMIP();
		ADBIBNOJKBJ.interactable = false;
		NDNOIOMJCGA.gameObject.SetActive(value: true);
	}

	protected virtual void OKPBBFCEMIP()
	{
		KGMHJINBNED();
		List<GameObject> list = new List<GameObject>();
		foreach (JCIAMGCFHOD item in DKNAPGFFHBI.JKNJHLCKBDN)
		{
			GameObject gameObject = Object.Instantiate(MIOBHCLNPNB(item), CHKAFKFPHIC.transform);
			DzAdvUguiSelection componentInChildren = gameObject.GetComponentInChildren<DzAdvUguiSelection>();
			if ((bool)componentInChildren)
			{
				componentInChildren.LPGHBBNLIFA(item, EEADMCGNGEA);
			}
			AKDGGLPJOMA aKDGGLPJOMA = selectedColorMode;
			if (aKDGGLPJOMA != AKDGGLPJOMA.None && aKDGGLPJOMA == AKDGGLPJOMA.Change && AFCNKFAELJK.LNHDEEGHNNJ.FEAEJGFCJAD.BKOOEELFODE(item))
			{
				gameObject.SendMessage("OnInitSelected", selectedColor);
			}
			OLDCFFCHHMK.Add(gameObject);
			if (!item.BDFDDDMNJBL.HasValue || !item.BOMFNOBHNJA.HasValue)
			{
				list.Add(gameObject);
			}
			else
			{
				LHNGKALMHLN.LNILLCFJMOJ(transform, gameObject, new Vector3(item.BDFDDDMNJBL.Value, item.BOMFNOBHNJA.Value, 0f));
			}
		}
	}

	public virtual void IFDOLALENLD(KFLHCNILMAJ BCLHOEEIHEF)
	{
		KGMHJINBNED();
	}

	public virtual void CKJHCADFBGH(KFLHCNILMAJ BCLHOEEIHEF)
	{
		ADBIBNOJKBJ.interactable = true;
	}

	public unsafe virtual void ENGADFKMDHK()
	{
		//IL_0009: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((sbyte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (sbyte)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0008: Stack underflow*/ = /*Error near IL_0008: Stack underflow*/;
		if ((int)/*Error near IL_000b: Stack underflow*/ <= (int)((short[])/*Error near IL_0009: Stack underflow*/)[/*Error near IL_0009: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ <= /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	public virtual void PGGIPMNNIKI()
	{
		gameObject.SetActive(value: true);
	}

	protected virtual GameObject MIOBHCLNPNB(JCIAMGCFHOD IHIINJMLHMP)
	{
		JMDMKNLFNLO CS_0024_003C_003E8__locals4 = new JMDMKNLFNLO();
		CS_0024_003C_003E8__locals4.selectionData = IHIINJMLHMP;
		GameObject gameObject = null;
		if (!string.IsNullOrEmpty(CS_0024_003C_003E8__locals4.selectionData.GEPGONNMGBP))
		{
			gameObject = AINBKBCEPEG.Find((GameObject x) => x.name == CS_0024_003C_003E8__locals4.selectionData.GEPGONNMGBP);
			if (gameObject != null)
			{
				return gameObject;
			}
			Debug.LogError("Not found Selection Prefab : " + CS_0024_003C_003E8__locals4.selectionData.GEPGONNMGBP);
		}
		return (AINBKBCEPEG.Count > 0) ? AINBKBCEPEG.get_Item(0) : null;
	}
}
