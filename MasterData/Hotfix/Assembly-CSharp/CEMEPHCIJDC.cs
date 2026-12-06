using System;
using System.Collections.Generic;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CEMEPHCIJDC
{
	private static readonly int EIBKMBGFGGO = Animator.StringToHash("Switch");

	private const float MAPAPBMEIDI = 166f;

	private const float PEKNGOFOMHM = 1f / 6f;

	private Animator IOLNINABNNA;

	private UIESMapWeatherLateVisualSync MEMCLFKBHCJ;

	private LayoutElement LIJOFHPINEN;

	private CanvasGroup GEJAGKOMKJO;

	private CanvasGroup FPLLOEIMPJP;

	private RectTransform LMANJJDFNHP;

	private Vector3 NMGNKCADAPC = Vector3.one;

	private bool IHFFLIADFLE;

	private bool AEOAJOMHDIN;

	private bool MBELAHICJHJ;

	private bool KDDKIADLOGO;

	private float PNDHAJDODDE;

	private float MDHIEPGIPFG;

	private float KDKLPDBNDHL;

	private float JKMECODBBLN;

	private Action<bool> MDFAJBOEOJF;

	private int MJBBJINBMJL = int.MinValue;

	private readonly List<BCKJMHBHBMK> DBGCKDBIGDL = new List<BCKJMHBHBMK>(4);

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text AEAEMNGPIFA;

	private GFButton CJJGDDPMCII;

	private ScrollListChild FAALMOIFKAC;

	private Text BJGGHLOBFJP;

	private GFButton CDMHCAJBMCM;

	public void PKBKGFGNFBL(string PELICDMMKDG, int APHNAKNEGED, int CHELPAKEKJD, int FAANHOOCANF, int KEMKPJHDEND = 0)
	{
		if (DCLHIBHKHKB != null)
		{
			DCLHIBHKHKB.text = PELICDMMKDG ?? string.Empty;
		}
		if (AEAEMNGPIFA != null)
		{
			AEAEMNGPIFA.text = $"{CHELPAKEKJD:00}:{FAANHOOCANF:00}";
		}
		if (BJGGHLOBFJP != null)
		{
			BJGGHLOBFJP.text = $"{KEMKPJHDEND}%";
		}
		IOLNINABNNA?.SetInteger(EIBKMBGFGGO, APHNAKNEGED);
		LBBDFPDJGDK(APHNAKNEGED);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
		if (IDJOLHPECMD)
		{
			NNKHBJOCOHD(PNDHAJDODDE);
		}
	}

	private static string[] GOKPONAKEAL(string EFAOABPGIJN)
	{
		if (string.IsNullOrEmpty(EFAOABPGIJN))
		{
			return new string[0];
		}
		string[] array = EFAOABPGIJN.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = array[i].Trim().Replace("|", "\n");
		}
		return array;
	}

	private void COJBBPGKMHL(bool PPPEAFMFOCE)
	{
		bool flag = MBELAHICJHJ != PPPEAFMFOCE;
		MBELAHICJHJ = PPPEAFMFOCE;
		CJJGDDPMCII?.gameObject.JMHGAPHAOEO(MBELAHICJHJ);
		bool flag2 = MBELAHICJHJ && AEOAJOMHDIN;
		if (flag || IHFFLIADFLE != flag2)
		{
			OLLKGLEHOLM(flag2, HLMFEMPKOEP: false, EGJMJPGDGIL: true);
		}
	}

	public void LBBDFPDJGDK(BBEOHKGEHIK NKFOCBOOFJP)
	{
		if (NKFOCBOOFJP == null)
		{
			OCALNGJEBAD();
			return;
		}
		MJBBJINBMJL = (int)NKFOCBOOFJP.IHCHOJFOAAJ;
		JJCEIAJHHHD();
		RepeatedField<uint> repeatedField = NKFOCBOOFJP.AGBDOHIGMLF;
		int num = ((NKFOCBOOFJP.MCKBJFEHOHB != null) ? NKFOCBOOFJP.MCKBJFEHOHB.Count : 0);
		int num2 = ((NKFOCBOOFJP.HPHPAHOKCIE != null) ? NKFOCBOOFJP.HPHPAHOKCIE.Count : 0);
		int num3 = Mathf.Min(num, Mathf.Min(num2, repeatedField.Length));
		if (num != num2 || num != repeatedField.Length)
		{
			Debug.LogWarning($"[UIESMapWeatherInfoItem] 天气信息条目配置数量不一致，按最短数量显示。weatherId={NKFOCBOOFJP.IHCHOJFOAAJ}, icons={num}, colors={num2}, texts={repeatedField.Length}");
		}
		if (num3 <= 0)
		{
			EBPBHFPDJGP(ECACABAAFDJ: false);
			COJBBPGKMHL(PPPEAFMFOCE: false);
			return;
		}
		if (FAALMOIFKAC == null)
		{
			COJBBPGKMHL(PPPEAFMFOCE: false);
			return;
		}
		EBPBHFPDJGP(ECACABAAFDJ: true);
		for (int i = 0; i < num3; i++)
		{
			Transform transform = FAALMOIFKAC.JBJILGPFMHJ();
			if (!(transform == null))
			{
				BCKJMHBHBMK bCKJMHBHBMK = new BCKJMHBHBMK(transform);
				string hKCDONDNPFM = HOMJKCMHFCE.OEFJKLGKDEC((int)repeatedField[i]);
				bCKJMHBHBMK.PKBKGFGNFBL(NKFOCBOOFJP.MCKBJFEHOHB[i], NKFOCBOOFJP.HPHPAHOKCIE[i], hKCDONDNPFM);
				bCKJMHBHBMK.AGHHMENBCAK(IDJOLHPECMD: true);
				DBGCKDBIGDL.Add(bCKJMHBHBMK);
			}
		}
		COJBBPGKMHL(PPPEAFMFOCE: true);
	}

	private void EBPBHFPDJGP(bool ECACABAAFDJ)
	{
		if (FAALMOIFKAC != null)
		{
			FAALMOIFKAC.gameObject.JMHGAPHAOEO(ECACABAAFDJ);
		}
	}

	private void IBHEBDFDKBP()
	{
		FHGELBGJNHJ.PGGIPMNNIKI();
	}

	private void ODFFLPKLPFL()
	{
		if (MBELAHICJHJ)
		{
			AEOAJOMHDIN = !IHFFLIADFLE;
			OLLKGLEHOLM(AEOAJOMHDIN, HLMFEMPKOEP: true, EGJMJPGDGIL: false);
		}
	}

	public void CFIMEKCGCKE(bool IDJOLHPECMD)
	{
		((AEAEMNGPIFA != null) ? AEAEMNGPIFA.transform.parent : null)?.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
		OCALNGJEBAD();
		CJJGDDPMCII?.onClick.RemoveListener(ODFFLPKLPFL);
		CDMHCAJBMCM?.onClick.RemoveListener(IBHEBDFDKBP);
		if (MEMCLFKBHCJ != null)
		{
			MEMCLFKBHCJ.OnLateUpdate = null;
		}
		MDFAJBOEOJF = null;
	}

	private void JKFKGABCBEB()
	{
		NNKHBJOCOHD(PNDHAJDODDE);
	}

	private void NNKHBJOCOHD(float DEFOAMHMDLH)
	{
		DEFOAMHMDLH = Mathf.Clamp01(DEFOAMHMDLH);
		if (LIJOFHPINEN != null)
		{
			LIJOFHPINEN.minHeight = 166f * DEFOAMHMDLH;
		}
		if (GEJAGKOMKJO != null)
		{
			GEJAGKOMKJO.alpha = DEFOAMHMDLH;
			bool flag = DEFOAMHMDLH > 0.001f;
			GEJAGKOMKJO.interactable = flag;
			GEJAGKOMKJO.blocksRaycasts = flag;
		}
		if (FPLLOEIMPJP != null)
		{
			FPLLOEIMPJP.alpha = DEFOAMHMDLH;
		}
		if (LMANJJDFNHP != null)
		{
			Vector3 nMGNKCADAPC = NMGNKCADAPC;
			float num = Mathf.Abs(nMGNKCADAPC.x);
			nMGNKCADAPC.x = Mathf.Lerp(num, 0f - num, DEFOAMHMDLH);
			LMANJJDFNHP.localScale = nMGNKCADAPC;
		}
		if (IIOABMACGMK is RectTransform rect)
		{
			LayoutRebuilder.MarkLayoutForRebuild(rect);
		}
	}

	public CEMEPHCIJDC(Transform IIHMKDNGOAA, bool FCHEJIGGIKG, Action<bool> GOOPEKPADMM)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		IOLNINABNNA = ((IIOABMACGMK != null) ? IIOABMACGMK.GetComponent<Animator>() : null);
		MEMCLFKBHCJ = ((IIOABMACGMK != null) ? IIOABMACGMK.GetComponent<UIESMapWeatherLateVisualSync>() : null);
		if (MEMCLFKBHCJ == null && IIOABMACGMK != null)
		{
			MEMCLFKBHCJ = IIOABMACGMK.gameObject.AddComponent<UIESMapWeatherLateVisualSync>();
		}
		if (MEMCLFKBHCJ != null)
		{
			MEMCLFKBHCJ.OnLateUpdate = JKFKGABCBEB;
		}
		Transform transform = ((IIOABMACGMK != null) ? IIOABMACGMK.Find("GrpDetail") : null);
		LIJOFHPINEN = ((transform != null) ? transform.GetComponent<LayoutElement>() : null);
		GEJAGKOMKJO = ((transform != null) ? transform.GetComponent<CanvasGroup>() : null);
		Transform transform2 = ((IIOABMACGMK != null) ? IIOABMACGMK.Find("GrpWeather/GrpBg/ImgMask") : null);
		FPLLOEIMPJP = ((transform2 != null) ? transform2.GetComponent<CanvasGroup>() : null);
		LMANJJDFNHP = ((IIOABMACGMK != null) ? (IIOABMACGMK.Find("Btn_Open/ImgArrow") as RectTransform) : null);
		if (LMANJJDFNHP != null)
		{
			NMGNKCADAPC = LMANJJDFNHP.localScale;
		}
		MDFAJBOEOJF = GOOPEKPADMM;
		AEOAJOMHDIN = FCHEJIGGIKG;
		CJJGDDPMCII?.onClick.AddListener(ODFFLPKLPFL);
		CDMHCAJBMCM?.onClick.AddListener(IBHEBDFDKBP);
		OLLKGLEHOLM(IJGFEIPLPLK: false, HLMFEMPKOEP: false, EGJMJPGDGIL: true);
	}

	private void OCALNGJEBAD()
	{
		MJBBJINBMJL = int.MinValue;
		JJCEIAJHHHD();
		EBPBHFPDJGP(ECACABAAFDJ: false);
		COJBBPGKMHL(PPPEAFMFOCE: false);
	}

	public void Update()
	{
		if (KDDKIADLOGO)
		{
			JKMECODBBLN += Time.unscaledDeltaTime;
			float num = Mathf.Abs(KDKLPDBNDHL - MDHIEPGIPFG);
			float num2 = Mathf.Max(0.0001f, 1f / 6f * num);
			float num3 = Mathf.Clamp01(JKMECODBBLN / num2);
			PNDHAJDODDE = Mathf.Lerp(MDHIEPGIPFG, KDKLPDBNDHL, num3);
			NNKHBJOCOHD(PNDHAJDODDE);
			if (num3 >= 1f)
			{
				KDDKIADLOGO = false;
			}
		}
	}

	private void JJCEIAJHHHD()
	{
		DBGCKDBIGDL.Clear();
		FAALMOIFKAC?.PNIJEOPHBEE();
	}

	private void OLLKGLEHOLM(bool IJGFEIPLPLK, bool HLMFEMPKOEP, bool EGJMJPGDGIL)
	{
		IHFFLIADFLE = IJGFEIPLPLK;
		float num = (IHFFLIADFLE ? 1f : 0f);
		if (EGJMJPGDGIL)
		{
			KDDKIADLOGO = false;
			PNDHAJDODDE = num;
			NNKHBJOCOHD(PNDHAJDODDE);
		}
		else
		{
			MDHIEPGIPFG = PNDHAJDODDE;
			KDKLPDBNDHL = num;
			JKMECODBBLN = 0f;
			KDDKIADLOGO = !Mathf.Approximately(MDHIEPGIPFG, KDKLPDBNDHL);
			if (!KDDKIADLOGO)
			{
				NNKHBJOCOHD(PNDHAJDODDE);
			}
		}
		if (HLMFEMPKOEP)
		{
			MDFAJBOEOJF?.Invoke(IHFFLIADFLE);
		}
	}

	private void LBBDFPDJGDK(int APHNAKNEGED)
	{
		if (MJBBJINBMJL != APHNAKNEGED)
		{
			if (APHNAKNEGED <= 0)
			{
				OCALNGJEBAD();
				return;
			}
			BBEOHKGEHIK nKFOCBOOFJP = LKPKEOCIFAI.NDGDFFJEIHB?.GetDataById((uint)APHNAKNEGED);
			LBBDFPDJGDK(nKFOCBOOFJP);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		CJJGDDPMCII = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Open");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		BJGGHLOBFJP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ExplorationValue");
		CDMHCAJBMCM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Info");
	}
}
