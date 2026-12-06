using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NIIHMMBJNKI
{
	private const float KHKEODLELDA = 0.5f;

	private List<LEDGKOHOBNM> NJCPAAGCFIA = new List<LEDGKOHOBNM>();

	private uint BDLBCGBFKFM;

	private Dictionary<uint, OPNDDFCEPBD> EHABOMNNGEL = new Dictionary<uint, OPNDDFCEPBD>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild FAALMOIFKAC;

	private RectTransform EEJMADGMLDO;

	private GFButton JIANIEBMFLF;

	private Text HOCBFALEKIO;

	private RectTransform BPHOHGJFFDP;

	private VerticalLayoutGroup CPJEAAJBDNH;

	private RectTransform JLFPCPPABAN;

	private RectTransform HFGHFMJGDEH;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	[CompilerGenerated]
	private void MCJLABDGGEN()
	{
		AGHHMENBCAK(IDJOLHPECMD: false);
	}

	private void OJMJNLKDBKG()
	{
		LKPKEOCIFAI.GNKOLMILBHD.ForcePreLoadAll();
		for (int i = 0; i < LKPKEOCIFAI.GNKOLMILBHD.Count; i++)
		{
			NJCPAAGCFIA.Add(LKPKEOCIFAI.GNKOLMILBHD.GetDataByIndex(i));
		}
		NJCPAAGCFIA.Sort((LEDGKOHOBNM a, LEDGKOHOBNM b) =>
		{
			int num = a.BGFEOLEEFFE.CompareTo(b.BGFEOLEEFFE);
			return (num == 0) ? a.IHCHOJFOAAJ.CompareTo(b.IHCHOJFOAAJ) : num;
		});
		foreach (LEDGKOHOBNM nJCPAAGCFIum in NJCPAAGCFIA)
		{
			if (EHABOMNNGEL.ContainsKey(nJCPAAGCFIum.BGFEOLEEFFE))
			{
				LoggerHelper.Error($"重复Key!! [{nJCPAAGCFIum.BGFEOLEEFFE}]");
				continue;
			}
			OPNDDFCEPBD oPNDDFCEPBD = new OPNDDFCEPBD(FAALMOIFKAC.JBJILGPFMHJ());
			oPNDDFCEPBD.CMAAAGGFBDD(nJCPAAGCFIum.EOMLLKAFFJM.EFBNCCHMFCE, nJCPAAGCFIum.FLEDMCFELLE.EFBNCCHMFCE);
			oPNDDFCEPBD.DNCNEFIKPBF(JLDANEKNAAH: false);
			EHABOMNNGEL.set_Item(nJCPAAGCFIum.BGFEOLEEFFE, oPNDDFCEPBD);
			BDLBCGBFKFM = (uint)Mathf.Max(BDLBCGBFKFM, nJCPAAGCFIum.BGFEOLEEFFE);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		EEJMADGMLDO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnFullScreenBg");
		JIANIEBMFLF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnFullScreenBg");
		HOCBFALEKIO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Hint");
		BPHOHGJFFDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Hint");
		CPJEAAJBDNH = EBPOFLJGDIC.GMBACJEEACH<VerticalLayoutGroup>("mVerticalLayoutGroup_Content");
		JLFPCPPABAN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpDescribe");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
	}

	public void GDCNKCFENBG(uint MGNODHKCFCA)
	{
		int num = 0;
		int num2 = 0;
		foreach (KeyValuePair<uint, OPNDDFCEPBD> item in EHABOMNNGEL)
		{
			uint key = item.Key;
			OPNDDFCEPBD value = item.Value;
			bool flag = (key == BDLBCGBFKFM && MGNODHKCFCA >= BDLBCGBFKFM) || key == MGNODHKCFCA;
			value.DNCNEFIKPBF(flag);
			if (flag)
			{
				num2 = num;
			}
			num++;
		}
		if (EHABOMNNGEL.Count > 0)
		{
			float spacing = CPJEAAJBDNH.spacing;
			float num3 = EHABOMNNGEL.Count;
			LayoutRebuilder.ForceRebuildLayoutImmediate(HFGHFMJGDEH);
			float height = ((RectTransform)EHABOMNNGEL.First().Value.IIOABMACGMK.gameObject.transform).rect.height;
			float num4 = num3 * height + (num3 - 1f) * spacing;
			float height2 = JLFPCPPABAN.rect.height;
			float num5 = num4 - height2 + (float)CPJEAAJBDNH.padding.top + (float)CPJEAAJBDNH.padding.bottom;
			if (!(num5 <= 0f))
			{
				float f = (float)num2 * (spacing + height);
				f = Mathf.Min(Mathf.Abs(f), num5);
				HFGHFMJGDEH.anchoredPosition = new Vector2(HFGHFMJGDEH.anchoredPosition.x, f);
			}
		}
	}

	private void CEPPPPGCPDB(RectTransform ALAOMJGKDBI)
	{
		OKFIJOLEPIN(ALAOMJGKDBI);
		OJMJNLKDBKG();
	}

	public NIIHMMBJNKI(Transform IIHMKDNGOAA, RectTransform ALAOMJGKDBI)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		CEPPPPGCPDB(ALAOMJGKDBI);
	}

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	private void OKFIJOLEPIN(RectTransform ALAOMJGKDBI)
	{
		UIBlockHepler uIBlockHepler = IIOABMACGMK.GGIKAPJFCNL<UIBlockHepler>();
		if (!(uIBlockHepler == null))
		{
			uIBlockHepler.MGPCJJANMAI(IIOABMACGMK as RectTransform, ALAOMJGKDBI, () =>
			{
				AGHHMENBCAK(IDJOLHPECMD: false);
			});
		}
	}
}
