using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class GIGBDILHHJG : AAKMOBMEIBK
{
	[CompilerGenerated]
	private sealed class PHEKNDJJGHF
	{
		public ScrollRect scrollRect;

		public PHEKNDJJGHF()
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

		internal void NCJLEAKHGAF(float x)
		{
			scrollRect.horizontalNormalizedPosition = x;
		}

		internal float OPLMKGCMMGM()
		{
			return scrollRect.horizontalNormalizedPosition;
		}
	}

	private IKNJDCOHGPN NOECEPBMMNP;

	private readonly ScrollListChild JJLHJBGDNIE;

	private readonly Dictionary<(uint, uint), (Transform, Transform, bool)> NJPFGJBLNIP = new Dictionary<(uint, uint), (Transform, Transform, bool)>();

	private List<KNBAPBEOJDE> LMBKMCIKAIG = new List<KNBAPBEOJDE>();

	private readonly Dictionary<uint, GKGMBDEKDBL> PILCGMKMLGK = new Dictionary<uint, GKGMBDEKDBL>();

	private HashSet<uint> GGOMENLEBEO = new HashSet<uint>();

	private KFJIBJKLGMP JCCKGPCDANN;

	private readonly Dictionary<(uint, uint), AMNCOLGCLID> CHGMEMAANFC = new Dictionary<(uint, uint), AMNCOLGCLID>();

	private GKGMBDEKDBL FKLHNNDEODL;

	protected override void KEINKKPOJNL()
	{
		base.KEINKKPOJNL();
		AOKBIBEHOLI();
		APPALMCAPJG();
	}

	public void NPNNNBHOOLA(uint LCOENBNFJBE)
	{
		if (!uint.TryParse(LKPKEOCIFAI.EHNNKJBHMJH.GetDataById(LCOENBNFJBE).AGELEMNMBKM, out var result) || !NOECEPBMMNP.EJCBONLLKJL.KLHEOOHKLPE.TryGetValue(result, out var value))
		{
			return;
		}
		foreach (NKMCHLKBPPN item in value)
		{
			if (item.EBGBJJIAFKH.OMLLHNECHED != LCOENBNFJBE && PILCGMKMLGK.TryGetValue(item.EBGBJJIAFKH.OMLLHNECHED, out var value2))
			{
				value2.PMIBPHFKOAG(LHAKAMMMCHM: false);
			}
		}
	}

	private void MKMKEPDKBIO(global::HOPHDNMHBOE<NKMCHLKBPPN> AHKJNCNKCOJ)
	{
		GKGMBDEKDBL gKGMBDEKDBL = AHKJNCNKCOJ as GKGMBDEKDBL;
		if (!IPKAGPABCDJ.LMICINANCDF)
		{
			PBOJIKOBBGI(AHKJNCNKCOJ.MDOEPDEILIN);
			return;
		}
		HBCJPJJGNEI(gKGMBDEKDBL);
		PPMJEKMHFLI(AHKJNCNKCOJ.MDOEPDEILIN);
		if (FKLHNNDEODL != AHKJNCNKCOJ)
		{
			FKLHNNDEODL?.LIFGEAPPCNK(LHAKAMMMCHM: true);
			FKLHNNDEODL = gKGMBDEKDBL;
			gKGMBDEKDBL.LIFGEAPPCNK(LHAKAMMMCHM: false);
		}
	}

	private void HBCJPJJGNEI(GKGMBDEKDBL LEAEBNNIHJC, float HIEIONGJBHK = -1f)
	{
		PHEKNDJJGHF CS_0024_003C_003E8__locals6 = new PHEKNDJJGHF();
		CS_0024_003C_003E8__locals6.scrollRect = JJLHJBGDNIE.GetComponentInParent<ScrollRect>();
		RectTransform component = LEAEBNNIHJC.MEEDMDMIPFM.GetComponent<RectTransform>();
		if (HIEIONGJBHK < 0f)
		{
			HIEIONGJBHK = (float)LKPKEOCIFAI.NFHGNKKDPII.GPDJILMHBLA;
		}
		float width = CS_0024_003C_003E8__locals6.scrollRect.content.rect.width;
		float width2 = CS_0024_003C_003E8__locals6.scrollRect.viewport.rect.width;
		float endValue = Mathf.Clamp(CS_0024_003C_003E8__locals6.scrollRect.content.InverseTransformPoint(component.position).x - width2 * HIEIONGJBHK, 0f, width - width2) / (width - width2);
		DOTween.To(() => CS_0024_003C_003E8__locals6.scrollRect.horizontalNormalizedPosition, (float x) =>
		{
			CS_0024_003C_003E8__locals6.scrollRect.horizontalNormalizedPosition = x;
		}, endValue, 0.2f).SetEase(Ease.InOutQuad);
	}

	public void AOKBIBEHOLI()
	{
		try
		{
			JAPKPBAGBHN();
			PBGGEOHGFIJ();
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object BPHHALPPCME) =>
			{
				HPODONAIKBE();
			});
		}
		catch (Exception ex)
		{
			ICGIBJMKKJL.HCACLDKOOCC(ex.ToString());
		}
	}

	protected override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		MMGHNLDDGKD();
		NJPFGJBLNIP.Clear();
		PILCGMKMLGK.Clear();
		LMBKMCIKAIG.Clear();
	}

	public void APPALMCAPJG()
	{
		foreach (KeyValuePair<uint, List<NKMCHLKBPPN>> item in NOECEPBMMNP.EJCBONLLKJL.KLHEOOHKLPE)
		{
			foreach (NKMCHLKBPPN item2 in item.Value)
			{
				if (PILCGMKMLGK.TryGetValue(item2.EBGBJJIAFKH.OMLLHNECHED, out var value))
				{
					value.PKBKGFGNFBL(item2);
					value.OOBMAFNFHCM();
				}
			}
		}
	}

	private void MMGHNLDDGKD()
	{
		foreach (KeyValuePair<(uint, uint), AMNCOLGCLID> item in CHGMEMAANFC)
		{
			item.Value.MHEEICBDOEE();
		}
		CHGMEMAANFC.Clear();
	}

	private void HPODONAIKBE()
	{
		foreach (KeyValuePair<(uint, uint), AMNCOLGCLID> item in CHGMEMAANFC)
		{
			item.Value.MHEEICBDOEE();
		}
		CHGMEMAANFC.Clear();
		foreach (KeyValuePair<(uint, uint), (Transform, Transform, bool)> item2 in NJPFGJBLNIP)
		{
			KCKMOHCANIL(item2.Key, item2.Value);
		}
	}

	private void JAPKPBAGBHN()
	{
		SortedDictionary<uint, List<NKMCHLKBPPN>> kLHEOOHKLPE = NOECEPBMMNP.EJCBONLLKJL.KLHEOOHKLPE;
		if (kLHEOOHKLPE == null)
		{
			return;
		}
		foreach (KNBAPBEOJDE item2 in LMBKMCIKAIG)
		{
			item2.GCOIBHGFMOC();
		}
		PILCGMKMLGK.Clear();
		LMBKMCIKAIG.Clear();
		NJPFGJBLNIP.Clear();
		JJLHJBGDNIE.PNIJEOPHBEE();
		foreach (KeyValuePair<uint, List<NKMCHLKBPPN>> item3 in kLHEOOHKLPE)
		{
			List<NKMCHLKBPPN> value = item3.Value;
			KNBAPBEOJDE kNBAPBEOJDE = new KNBAPBEOJDE(JJLHJBGDNIE.JBJILGPFMHJ() as RectTransform, CEIGGOIIOEM);
			kNBAPBEOJDE.PKBKGFGNFBL(value);
			kNBAPBEOJDE.BAANCKFMIHC(MKMKEPDKBIO);
			kNBAPBEOJDE.OOBMAFNFHCM();
			LMBKMCIKAIG.Add(kNBAPBEOJDE);
		}
		foreach (KeyValuePair<uint, GKGMBDEKDBL> item4 in PILCGMKMLGK)
		{
			string[] array = LKPKEOCIFAI.EHNNKJBHMJH.GetDataById(item4.Key).DDDLFFNACGN.Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				if (!string.IsNullOrEmpty(array[i]))
				{
					uint num = uint.Parse(array[i]);
					if (item4.Value.KJMBNAFDNBO(i, out var DHFPKICAKHB) && PILCGMKMLGK.TryGetValue(num, out var value2) && value2.NKJHCBLDKCB(out var DHFPKICAKHB2))
					{
						bool item = value2.MDOEPDEILIN.EENNBBCACIC != OIPECGCKCCB.Lock && item4.Value.MDOEPDEILIN.EENNBBCACIC != OIPECGCKCCB.Lock;
						NJPFGJBLNIP.Add((item4.Key, num), (DHFPKICAKHB, DHFPKICAKHB2, item));
					}
				}
			}
		}
		JJLHJBGDNIE.GetComponentInParent<ScrollRect>().horizontalNormalizedPosition = 0f;
	}

	private void PBGGEOHGFIJ()
	{
		GCKIFJJBDKO gCKIFJJBDKO = NOECEPBMMNP.EJCBONLLKJL.FJBGECHODDB(NOECEPBMMNP.EJCBONLLKJL.IMAHLBHBNAM);
		if (gCKIFJJBDKO == null)
		{
			return;
		}
		if (gCKIFJJBDKO.CHBHOPHEGHL)
		{
			FKOJHNAGDJG fKOJHNAGDJG = NOECEPBMMNP.EJCBONLLKJL.DIPIFKBFLEK(gCKIFJJBDKO.OMLLHNECHED);
			if (fKOJHNAGDJG == null || string.IsNullOrEmpty(fKOJHNAGDJG.DDDLFFNACGN))
			{
				return;
			}
			string s = fKOJHNAGDJG.DDDLFFNACGN.Split(',').First();
			gCKIFJJBDKO = NOECEPBMMNP.EJCBONLLKJL.FJBGECHODDB(uint.Parse(s));
		}
		if (PILCGMKMLGK.TryGetValue(gCKIFJJBDKO.OMLLHNECHED, out var value))
		{
			HBCJPJJGNEI(value, 0.5f);
		}
	}

	[CompilerGenerated]
	private void MEHMJECNLHJ(object BPHHALPPCME)
	{
		HPODONAIKBE();
	}

	public GIGBDILHHJG(Transform PPJGFEAOAKE, KFJIBJKLGMP ICGOGCPECCD)
		: base(PPJGFEAOAKE, ICGOGCPECCD)
	{
		JJLHJBGDNIE = PPJGFEAOAKE.GetComponent<ScrollListChild>();
		NOECEPBMMNP = IHNMOEOLPGL.NBALAEIFIEO<IKNJDCOHGPN>();
		JCCKGPCDANN = ICGOGCPECCD;
	}

	private void PBOJIKOBBGI(NKMCHLKBPPN LLCIIJDIDBP)
	{
		try
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRogueV2NodeTypeDialog, new GJKKAGCEPDH.POANEPOBCJB
			{
				IHAAMANEKNM = LLCIIJDIDBP.EBGBJJIAFKH.IHAAMANEKNM,
				DICNLKACNLM = GGOMENLEBEO
			});
		}
		catch (Exception ex)
		{
			ICGIBJMKKJL.HCACLDKOOCC(ex.ToString());
		}
	}

	private void KCKMOHCANIL((uint, uint) JJHIEGJDPCP, (Transform, Transform, bool) JLNLMGOBCAF)
	{
		AMNCOLGCLID aMNCOLGCLID = new AMNCOLGCLID(JLNLMGOBCAF.Item1);
		Vector3 localPosition = JLNLMGOBCAF.Item1.localPosition;
		Vector3 pDHLMMLEFML = JLNLMGOBCAF.Item1.InverseTransformPoint(JLNLMGOBCAF.Item2.position);
		FKOJHNAGDJG dataById = LKPKEOCIFAI.EHNNKJBHMJH.GetDataById(JJHIEGJDPCP.Item1);
		FKOJHNAGDJG dataById2 = LKPKEOCIFAI.EHNNKJBHMJH.GetDataById(JJHIEGJDPCP.Item2);
		NOECEPBMMNP.EJCBONLLKJL.KLHEOOHKLPE.TryGetValue(uint.Parse(dataById.AGELEMNMBKM), out var value);
		NOECEPBMMNP.EJCBONLLKJL.KLHEOOHKLPE.TryGetValue(uint.Parse(dataById2.AGELEMNMBKM), out var value2);
		int num = value?.Count ?? 0;
		int num2 = value2?.Count ?? 0;
		bool flag = localPosition.y - pDHLMMLEFML.y < 5f && localPosition.y - pDHLMMLEFML.y > -5f;
		bool flag2 = num < num2;
		pDHLMMLEFML = pDHLMMLEFML.KCLNMEODEMN(pDHLMMLEFML.x - (flag ? 30f : 10f));
		if (localPosition.y - pDHLMMLEFML.y > 5f)
		{
			pDHLMMLEFML = pDHLMMLEFML.CACCMFGNHCK(pDHLMMLEFML.y + (flag2 ? 5f : 15f));
		}
		if (localPosition.y - pDHLMMLEFML.y < -5f)
		{
			pDHLMMLEFML = pDHLMMLEFML.CACCMFGNHCK(pDHLMMLEFML.y - (flag2 ? 5f : 15f));
		}
		ColorUtility.TryParseHtmlString("#E7DFD6", out var color);
		aMNCOLGCLID.JEDOLDGHLKB(color);
		aMNCOLGCLID.BIDBEKLFPBK(localPosition, pDHLMMLEFML, JJHIEGJDPCP.Item1 + "--" + JJHIEGJDPCP.Item2, Color.white);
		CHGMEMAANFC.Add(JJHIEGJDPCP, aMNCOLGCLID);
	}

	public uint IBICDKENDJM()
	{
		return (uint)PILCGMKMLGK.Count;
	}

	private void PPMJEKMHFLI(NKMCHLKBPPN LLCIIJDIDBP)
	{
		JCCKGPCDANN.MBBEPNFAHBJ(LLCIIJDIDBP.EBGBJJIAFKH.OMLLHNECHED);
	}

	public void MBEFLFNPFKO()
	{
		FKLHNNDEODL?.LIFGEAPPCNK(LHAKAMMMCHM: true);
		FKLHNNDEODL = null;
	}

	private void CEIGGOIIOEM(uint IHCHOJFOAAJ, GKGMBDEKDBL AHKJNCNKCOJ)
	{
		PILCGMKMLGK.Add(IHCHOJFOAAJ, AHKJNCNKCOJ);
	}
}
