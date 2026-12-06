using System.Globalization;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LLPBKHMEALP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private struct BGCKPOIOABO
	{
		public Vector2 LNCPGHKBIDB;

		public Vector2 IOAHDOMAJCD;

		public bool AFFJPPPMDLD;

		public Vector2 AICHLLLHMPC(Vector3 NMKNAJPAIIM)
		{
			return new Vector2(Mathf.Clamp01(Mathf.InverseLerp(LNCPGHKBIDB.x, LNCPGHKBIDB.x + IOAHDOMAJCD.x, NMKNAJPAIIM.x)), Mathf.Clamp01(Mathf.InverseLerp(LNCPGHKBIDB.y, LNCPGHKBIDB.y + IOAHDOMAJCD.y, NMKNAJPAIIM.z)));
		}
	}

	private readonly PHOLGLFPJLJ NKMFKDOKDIB;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private Image CPMOMGJGKJC;

	private ScrollListChild BFCBCPCAAIP;

	private ScrollListChild MAMLKGDDNAL;

	private ScrollListChild KAJIADBBMCL;

	private ScrollRect ODDKEKFADEO;

	protected override void FALCDMCOLAO()
	{
		GKECIMPJFLD();
		base.FALCDMCOLAO();
	}

	private static bool EKMPPNIPMFH(AOKOAENIODH CGPKBOLDIDH, out Vector3 NMKNAJPAIIM)
	{
		NMKNAJPAIIM = Vector3.zero;
		if (CGPKBOLDIDH == null || string.IsNullOrEmpty(CGPKBOLDIDH.AIKOEBEIHPM))
		{
			return false;
		}
		string[] array = CGPKBOLDIDH.AIKOEBEIHPM.Split(',');
		if (array.Length < 3 || !float.TryParse(array[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var result) || !float.TryParse(array[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var result2) || !float.TryParse(array[2], NumberStyles.Float, CultureInfo.InvariantCulture, out var result3))
		{
			return false;
		}
		NMKNAJPAIIM = new Vector3(result / 100f, result2 / 100f, result3 / 100f);
		return true;
	}

	private static BGCKPOIOABO EJJNHJNHNHE(NJMDKMFPOGF PLIAKPIMEOB)
	{
		BGCKPOIOABO result = default;
		if (PLIAKPIMEOB == null || !HBMBNHIHLEF(PLIAKPIMEOB.JKDOJMIPCBE, out result.LNCPGHKBIDB) || !HBMBNHIHLEF(PLIAKPIMEOB.DHBPDDJPIEC, out result.IOAHDOMAJCD) || result.IOAHDOMAJCD.x <= 0f || result.IOAHDOMAJCD.y <= 0f)
		{
			return result;
		}
		result.AFFJPPPMDLD = true;
		return result;
	}

	private static bool HBMBNHIHLEF(string IMBDBDFDNLH, out Vector2 PLDNADKNAIA)
	{
		PLDNADKNAIA = Vector2.zero;
		if (string.IsNullOrEmpty(IMBDBDFDNLH))
		{
			return false;
		}
		string[] array = IMBDBDFDNLH.Split(',');
		if (array.Length < 2 || !float.TryParse(array[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var result) || !float.TryParse(array[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var result2))
		{
			return false;
		}
		PLDNADKNAIA = new Vector2(result, result2);
		return true;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		Button gDAFPBPJKPG = GDAFPBPJKPG;
		if ((object)gDAFPBPJKPG != null)
		{
			gDAFPBPJKPG.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
				if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			});
		}
		Button mDOKDHOMPNJ = MDOKDHOMPNJ;
		if ((object)mDOKDHOMPNJ != null)
		{
			mDOKDHOMPNJ.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
				if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			});
		}
		IPPHGLHMOEI();
	}

	private static bool BEEFHIBNBJO(AOKOAENIODH CGPKBOLDIDH, out uint LMHEDIJCOJE, out Vector2 PICKGBIHGBK)
	{
		LMHEDIJCOJE = CGPKBOLDIDH?.DFCKEGLOKNN ?? 0;
		PICKGBIHGBK = Vector2.zero;
		if (CGPKBOLDIDH == null || string.IsNullOrEmpty(CGPKBOLDIDH.HALLANOGNDC))
		{
			return false;
		}
		string[] array = CGPKBOLDIDH.HALLANOGNDC.Split(',');
		if (LMHEDIJCOJE == 1)
		{
			if (array.Length < 1 || !float.TryParse(array[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
			{
				return false;
			}
			float num = result / 100f;
			if (num <= 0f)
			{
				return false;
			}
			PICKGBIHGBK = new Vector2(num, 0f);
			return true;
		}
		if (LMHEDIJCOJE == 2)
		{
			if (array.Length < 2 || !float.TryParse(array[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var result2))
			{
				return false;
			}
			if (!float.TryParse(array[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var result3))
			{
				return false;
			}
			float num2 = result2 / 100f;
			float num3 = result3 / 100f;
			if (num2 <= 0f || num3 <= 0f)
			{
				return false;
			}
			PICKGBIHGBK = new Vector2(num2, num3);
			return true;
		}
		return false;
	}

	public LLPBKHMEALP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		NKMFKDOKDIB = BLBAOLKJKLI.CEGOMBCLFEM as PHOLGLFPJLJ;
	}

	private void POGJGLCGBPA(AOKOAENIODH CGPKBOLDIDH, Vector2 AGGJPFNCODF, BGCKPOIOABO KMAFPIKEIKI)
	{
		if (CGPKBOLDIDH == null || BFCBCPCAAIP == null || !KMAFPIKEIKI.AFFJPPPMDLD || !BEEFHIBNBJO(CGPKBOLDIDH, out var LMHEDIJCOJE, out var PICKGBIHGBK))
		{
			return;
		}
		Transform transform = BFCBCPCAAIP.JBJILGPFMHJ();
		RectTransform rectTransform = (transform as RectTransform) ?? transform?.GetComponent<RectTransform>();
		RectTransform rectTransform2 = BFCBCPCAAIP.transform as RectTransform;
		if (!(rectTransform == null) && !(rectTransform2 == null))
		{
			Vector2 mICLJJNHJEA = EFKDFGKOPBL(LMHEDIJCOJE, PICKGBIHGBK, KMAFPIKEIKI.IOAHDOMAJCD, rectTransform2.rect.size);
			if (!(mICLJJNHJEA.x <= 0f) && !(mICLJJNHJEA.y <= 0f))
			{
				GFCCMCPBEIJ(rectTransform, AGGJPFNCODF, rectTransform2);
				new AKJNFJCLGCL(rectTransform).PKBKGFGNFBL(LMHEDIJCOJE, rectTransform.anchoredPosition, mICLJJNHJEA, string.Empty, Color.white);
				rectTransform.rotation = Quaternion.identity;
			}
		}
	}

	[CompilerGenerated]
	private void GDCAPBDIOMM(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void MICFHFNFMPF(Vector2 AGGJPFNCODF, int JFDBEBMJNEE)
	{
		if (MAMLKGDDNAL == null)
		{
			return;
		}
		Transform transform = MAMLKGDDNAL.JBJILGPFMHJ();
		RectTransform rectTransform = (transform as RectTransform) ?? transform?.GetComponent<RectTransform>();
		if (!(rectTransform == null))
		{
			GFCCMCPBEIJ(rectTransform, AGGJPFNCODF, MAMLKGDDNAL.transform as RectTransform);
			Text componentInChildren = rectTransform.GetComponentInChildren<Text>(includeInactive: true);
			if (componentInChildren != null)
			{
				componentInChildren.text = JFDBEBMJNEE.ToString(CultureInfo.InvariantCulture);
			}
		}
	}

	private void NHLKOEHGBCM(string FDPFLMLGKMJ, int JFDBEBMJNEE)
	{
		if (KAJIADBBMCL == null)
		{
			return;
		}
		GameObject gameObject = KAJIADBBMCL.childItem?.gameObject;
		gameObject?.SetActive(value: true);
		Transform transform = KAJIADBBMCL.JBJILGPFMHJ();
		gameObject?.SetActive(value: false);
		if (!(transform == null))
		{
			Text text = transform.GetComponent<Text>() ?? transform.GetComponentInChildren<Text>(includeInactive: true);
			if (text != null)
			{
				text.text = $"<color=#e52f27>{JFDBEBMJNEE}.</color>{FDPFLMLGKMJ}";
			}
		}
	}

	private void GKECIMPJFLD()
	{
		KAJIADBBMCL?.PNIJEOPHBEE();
		BFCBCPCAAIP?.PNIJEOPHBEE();
		MAMLKGDDNAL?.PNIJEOPHBEE();
	}

	[CompilerGenerated]
	private void OMPIFFLLIOJ(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void IPPHGLHMOEI()
	{
		GKECIMPJFLD();
		if (NKMFKDOKDIB == null)
		{
			return;
		}
		NJMDKMFPOGF nJMDKMFPOGF = LKPKEOCIFAI.NFMPFOPHGIP?.GetDataById(NKMFKDOKDIB.GICFPAGICGE, ignoreEmpty: true);
		BGCKPOIOABO kMAFPIKEIKI = EJJNHJNHNHE(nJMDKMFPOGF);
		if (CPMOMGJGKJC != null)
		{
			string text = ((nJMDKMFPOGF == null) ? string.Empty : OAPJEDFGEFL.OBBMPDCADGJ(nJMDKMFPOGF.MKLKBKDAMOC));
			Sprite sprite = (string.IsNullOrEmpty(text) ? null : PBBDCHLHEGL.EOOJPPCBNLE<Sprite>(text));
			CPMOMGJGKJC.sprite = sprite;
			CPMOMGJGKJC.gameObject.SetActive(sprite != null);
		}
		HADMJIALLOH dataById = LKPKEOCIFAI.KJPEADEJLAH.GetDataById(NKMFKDOKDIB.BJJDGJBHGNC);
		if (dataById == null || dataById.EOEGAAFJLHM == null)
		{
			return;
		}
		int num = 0;
		foreach (uint item in dataById.EOEGAAFJLHM)
		{
			AOKOAENIODH dataById2 = LKPKEOCIFAI.NEEDPLDMGCG.GetDataById(item);
			if (dataById2 != null)
			{
				num++;
				string text2 = dataById2.NJMEEHFJBDF?.EFBNCCHMFCE ?? string.Empty;
				if (!string.IsNullOrEmpty(text2))
				{
					NHLKOEHGBCM(text2, num);
				}
				if (EKMPPNIPMFH(dataById2, out var NMKNAJPAIIM) && kMAFPIKEIKI.AFFJPPPMDLD)
				{
					Vector2 aGGJPFNCODF = kMAFPIKEIKI.AICHLLLHMPC(NMKNAJPAIIM);
					MICFHFNFMPF(aGGJPFNCODF, num);
					POGJGLCGBPA(dataById2, aGGJPFNCODF, kMAFPIKEIKI);
				}
			}
		}
		if (ODDKEKFADEO != null)
		{
			ODDKEKFADEO.verticalNormalizedPosition = 1f;
		}
	}

	private static void GFCCMCPBEIJ(RectTransform GKDMIBHGCOH, Vector2 AGGJPFNCODF, RectTransform IIHMKDNGOAA)
	{
		if (!(GKDMIBHGCOH == null) && !(IIHMKDNGOAA == null))
		{
			Rect rect = IIHMKDNGOAA.rect;
			GKDMIBHGCOH.anchoredPosition = new Vector2((AGGJPFNCODF.x - IIHMKDNGOAA.pivot.x) * rect.width, (AGGJPFNCODF.y - IIHMKDNGOAA.pivot.y) * rect.height);
			GKDMIBHGCOH.localScale = Vector3.one;
			GKDMIBHGCOH.rotation = Quaternion.identity;
		}
	}

	private static Vector2 EFKDFGKOPBL(uint LMHEDIJCOJE, Vector2 PICKGBIHGBK, Vector2 LGIPKDOOOCI, Vector2 EAMBILIBNLF)
	{
		switch (LMHEDIJCOJE)
		{
		case 1u:
			PICKGBIHGBK = new Vector2(PICKGBIHGBK.x * 2f, PICKGBIHGBK.x * 2f);
			break;
		default:
			return Vector2.zero;
		case 2u:
			break;
		}
		float num = Mathf.Max(Mathf.Abs(LGIPKDOOOCI.x), 0.0001f);
		float num2 = Mathf.Max(Mathf.Abs(LGIPKDOOOCI.y), 0.0001f);
		return new Vector2(PICKGBIHGBK.x / num * Mathf.Abs(EAMBILIBNLF.x), PICKGBIHGBK.y / num2 * Mathf.Abs(EAMBILIBNLF.y));
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		CPMOMGJGKJC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Map");
		BFCBCPCAAIP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Area");
		MAMLKGDDNAL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Sign");
		KAJIADBBMCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpList");
		ODDKEKFADEO = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_GrpList");
	}
}
