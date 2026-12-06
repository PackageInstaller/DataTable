using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class FDAPNGJEHHM : JDLFPCJFJHK
{
	[Serializable]
	private class DisplayInfo : MonoBehaviour
	{
		public uint DisplayId;

		public bool IsGirdDisplay;

		public bool IsImplicated;

		public DisplayInfo()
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

	[CompilerGenerated]
	private uint BAMKJDLCHGG__BackingField;

	private const string MPLJJPBBJLC = "DisplayRoot";

	private const string HEAKDELLBPK = "EntityDisplay_";

	private const string BKKGOBCMFNO = "RecycleRoot";

	private const string HLPOPCKNIJM = "DisappearRoot";

	public GameObject DGLGJGNBKKD;

	private GameObject OFOANODEMJB;

	private GameObject MMCLNJPOIFI;

	private GameObject GEPJLJIBILK;

	private HashSet<uint> GICBNKCPAFB = new HashSet<uint> { 9004u, 9005u, 9007u, 9008u };

	private AMNPGNDLIKL EKEDLFOHNOM = new AMNPGNDLIKL();

	private NEMEANFGFJM MFKFJOMLMMN = new NEMEANFGFJM();

	private OOECKAGMNDL CDGIICGJAGM = new OOECKAGMNDL();

	private JECCAIJADGL OEDMAOPCDEG = new JECCAIJADGL();

	private IGMFGFBJJIM DOBBFKLIAMC = new IGMFGFBJJIM();

	private LPFCMBGLGBM BEIHDJCGIKB = new LPFCMBGLGBM();

	protected Dictionary<uint, Material> LDDIFDECEEF = new Dictionary<uint, Material>();

	private int DGCDJNJGJAC;

	public uint HPABHDCNFIK
	{
		[CompilerGenerated]
		get
		{
			return BAMKJDLCHGG__BackingField;
		}
		[CompilerGenerated]
		set
		{
			BAMKJDLCHGG__BackingField = value;
		}
	}

	public GameObject EOKHAKCMEHF()
	{
		return CDGIICGJAGM.GIACDMMGELJ();
	}

	public void LJKDKNBEOJM(bool JMIBAFKJDJF)
	{
		if (!(null == GEPJLJIBILK))
		{
			GEPJLJIBILK.SetActive(JMIBAFKJDJF);
		}
	}

	public void NALMLFBHNBK()
	{
		EKEDLFOHNOM.NALMLFBHNBK();
		MFKFJOMLMMN.NALMLFBHNBK();
		CDGIICGJAGM.NALMLFBHNBK();
		OEDMAOPCDEG.NALMLFBHNBK();
		PGIPAFAJPGC();
		CJBAGPENGBN();
		if (DGLGJGNBKKD != null)
		{
			DGLGJGNBKKD.transform.SetParent(OFOANODEMJB.transform);
		}
	}

	public void CJBAGPENGBN()
	{
		LIGFBHMPGCE();
		MOJPKBGNHNO();
	}

	public void MOJPKBGNHNO()
	{
		if (null == DGLGJGNBKKD || !DGLGJGNBKKD.GGIKAPJFCNL<DisplayInfo>().IsImplicated)
		{
			return;
		}
		Transform parent = DGLGJGNBKKD.transform.parent;
		for (int num = parent.childCount - 2; num >= 0; num--)
		{
			Transform child = parent.GetChild(num);
			DisplayInfo component = child.GetComponent<DisplayInfo>();
			if (!(null == component) && component.IsImplicated)
			{
				child.gameObject.SetActive(value: true);
				break;
			}
		}
	}

	public void NPKGGGHLCMF(GameObject NMMILDIJDLE)
	{
		KMHKALEOPCK(NMMILDIJDLE);
		EKEDLFOHNOM.NPKGGGHLCMF(DGLGJGNBKKD, HPABHDCNFIK);
		MFKFJOMLMMN.NPKGGGHLCMF(DGLGJGNBKKD, HPABHDCNFIK);
		CDGIICGJAGM.NPKGGGHLCMF(DGLGJGNBKKD, HPABHDCNFIK);
		OEDMAOPCDEG.NPKGGGHLCMF(DGLGJGNBKKD, HPABHDCNFIK);
		PLKKJBFMCDK();
	}

	public void LIGFBHMPGCE()
	{
		if (null == DGLGJGNBKKD || !DGLGJGNBKKD.GGIKAPJFCNL<DisplayInfo>().IsGirdDisplay)
		{
			return;
		}
		Transform parent = DGLGJGNBKKD.transform.parent;
		for (int num = parent.childCount - 2; num >= 0; num--)
		{
			Transform child = parent.GetChild(num);
			DisplayInfo component = child.GetComponent<DisplayInfo>();
			if (!(null == component) && component.IsGirdDisplay)
			{
				child.gameObject.SetActive(value: true);
				break;
			}
		}
	}

	private void CPPKCCPOJAJ()
	{
		if (null == DGLGJGNBKKD || !DGLGJGNBKKD.GGIKAPJFCNL<DisplayInfo>().IsGirdDisplay)
		{
			return;
		}
		DisplayInfo[] componentsInChildren = DGLGJGNBKKD.transform.parent.GetComponentsInChildren<DisplayInfo>();
		foreach (DisplayInfo displayInfo in componentsInChildren)
		{
			if (!(displayInfo.gameObject == DGLGJGNBKKD) && displayInfo.IsGirdDisplay)
			{
				displayInfo.gameObject.SetActive(value: false);
			}
		}
	}

	private void KMHKALEOPCK(GameObject NMMILDIJDLE)
	{
		Transform transform = NMMILDIJDLE.transform.Find("DisplayRoot");
		if (null == transform)
		{
			GEPJLJIBILK = new GameObject("DisplayRoot");
			GEPJLJIBILK.transform.SetParent(NMMILDIJDLE.transform, worldPositionStays: false);
			transform = GEPJLJIBILK.transform;
		}
		else
		{
			GEPJLJIBILK = transform.gameObject;
		}
		GameObject eMDMCDGFADF = Singleton<KMLMIFNHHKP>.Instance.EMDMCDGFADF;
		if (eMDMCDGFADF == null)
		{
			JPEAOPCAEDK.MLMGJKIELBH("找不到地格根节点" + Singleton<KMLMIFNHHKP>.Instance.BJMMIMJNOON + "，无法创建地格表现");
			return;
		}
		Transform transform2 = eMDMCDGFADF.transform.Find("RecycleRoot");
		if (null == transform2)
		{
			OFOANODEMJB = new GameObject("RecycleRoot");
			OFOANODEMJB.transform.SetParent(eMDMCDGFADF.transform);
		}
		else
		{
			OFOANODEMJB = transform2.gameObject;
		}
		Transform transform3 = eMDMCDGFADF.transform.Find("DisappearRoot");
		if (null == transform3)
		{
			MMCLNJPOIFI = new GameObject("DisappearRoot");
			MMCLNJPOIFI.transform.SetParent(eMDMCDGFADF.transform);
		}
		else
		{
			MMCLNJPOIFI = transform3.gameObject;
		}
		AMBOBCBHDLA dataById = LKPKEOCIFAI.OKHIEEFAALD.GetDataById(HPABHDCNFIK);
		if (dataById == null)
		{
			JPEAOPCAEDK.MLMGJKIELBH($"MonopolyPointResources表中没有找到ID：{HPABHDCNFIK}对应的数据");
			return;
		}
		if (null == DGLGJGNBKKD)
		{
			DGLGJGNBKKD = new GameObject(string.Format("{0}_{1}_{2}", "EntityDisplay_", dataById.LOFOELMBDBM, HPABHDCNFIK));
		}
		DGLGJGNBKKD.transform.localPosition = Vector3.zero;
		DGLGJGNBKKD.transform.localRotation = Quaternion.identity;
		DGLGJGNBKKD.transform.SetParent(transform, worldPositionStays: false);
		DGLGJGNBKKD.transform.SetAsLastSibling();
		DisplayInfo displayInfo = DGLGJGNBKKD.GGIKAPJFCNL<DisplayInfo>();
		displayInfo.DisplayId = HPABHDCNFIK;
		displayInfo.IsImplicated = GICBNKCPAFB.Contains(HPABHDCNFIK);
		displayInfo.IsGirdDisplay = !string.IsNullOrEmpty(dataById.GBHHJDCNCLH);
	}

	public void HFOJEAFIHIG(Action MPKADOCJKHE = null)
	{
		BEIHDJCGIKB.NPKGGGHLCMF(DGLGJGNBKKD, HPABHDCNFIK, MPKADOCJKHE);
		BEIHDJCGIKB.BGELNDOENPH(400);
	}

	private Material JAIAIGDHANC(uint IHCHOJFOAAJ)
	{
		if (!LDDIFDECEEF.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			AMBOBCBHDLA dataById = LKPKEOCIFAI.OKHIEEFAALD.GetDataById(IHCHOJFOAAJ);
			if (dataById == null)
			{
				JPEAOPCAEDK.MLMGJKIELBH($"listMonopolyPointResourcesDatas can't find data! id = {IHCHOJFOAAJ}");
				return null;
			}
			if (string.IsNullOrEmpty(dataById.GBHHJDCNCLH))
			{
				return null;
			}
			value = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Material>(KNEIEALBCIK.EPCDHEJKGPM + "/" + dataById.GBHHJDCNCLH + ".mat");
			if (value != null)
			{
				LDDIFDECEEF.Add(IHCHOJFOAAJ, value);
			}
		}
		return value;
	}

	public void GCOIBHGFMOC()
	{
		EKEDLFOHNOM.GCOIBHGFMOC();
		MFKFJOMLMMN.GCOIBHGFMOC();
		CDGIICGJAGM.GCOIBHGFMOC();
		OEDMAOPCDEG.GCOIBHGFMOC();
		DOBBFKLIAMC.GCOIBHGFMOC();
		BEIHDJCGIKB.GCOIBHGFMOC();
	}

	private void PLKKJBFMCDK()
	{
		CPPKCCPOJAJ();
		BPBGKKOBIOO();
	}

	public void BGELNDOENPH(int CJNEODFGAGP)
	{
		DGCDJNJGJAC = CJNEODFGAGP;
	}

	public void OJLOMBLMFDA(int CJNEODFGAGP)
	{
		CDGIICGJAGM?.BGELNDOENPH(CJNEODFGAGP);
	}

	private void PGIPAFAJPGC()
	{
		GameObject gameObject = EOKHAKCMEHF();
		DOBBFKLIAMC.NPKGGGHLCMF(MMCLNJPOIFI, HPABHDCNFIK);
		if (DOBBFKLIAMC.GLJNNIENOBL != null && gameObject != null)
		{
			DOBBFKLIAMC.GLJNNIENOBL.transform.position = gameObject.transform.position;
			DOBBFKLIAMC.GLJNNIENOBL.transform.rotation = gameObject.transform.rotation;
		}
	}

	private void BPBGKKOBIOO()
	{
		if (null == DGLGJGNBKKD || !DGLGJGNBKKD.GGIKAPJFCNL<DisplayInfo>().IsImplicated)
		{
			return;
		}
		DisplayInfo[] componentsInChildren = DGLGJGNBKKD.transform.parent.GetComponentsInChildren<DisplayInfo>();
		foreach (DisplayInfo displayInfo in componentsInChildren)
		{
			if (!(displayInfo.gameObject == DGLGJGNBKKD) && displayInfo.IsImplicated)
			{
				displayInfo.gameObject.SetActive(value: false);
			}
		}
	}
}
