using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CommonFrameWork;
using DG.Tweening;
using GF2.Message;
using LogEngine;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NEPBOGEKLMI : global::ONKMKGKDLOA<ECAJEDEBNIP>
{
	[CompilerGenerated]
	private sealed class MBNJDIMBLLJ
	{
		public NEPBOGEKLMI _003C_003E4__this;

		public Dictionary<uint, float> globalXPosDic;

		public float mainNodeSpaceWithJudge;

		public float factionWidth;

		public float chronicleWidth;

		public Func<PKHHCCFIGGL, bool> _003C_003E9__2;

		internal void FKHKDEFJKOG(PKHHCCFIGGL currNode, float startFrom, ref GOHBEFJIDBJ P_2)
		{
			if (currNode.AKFBPHIKGDJ.PAPJDGEPNMB == 3 || currNode.AKFBPHIKGDJ.PAPJDGEPNMB == 7 || !currNode.DHBAFFEJAFD().Equals(P_2.dayMark))
			{
				return;
			}
			bool flag = false;
			foreach (PKHHCCFIGGL item in currNode.CLCALKEHBOP)
			{
				if (item.AKFBPHIKGDJ.PAPJDGEPNMB == 7 && Singleton<DJPFBGFCPHG>.Instance.GAGLMPKEELC(_003C_003E4__this.CILOLBFHGEB, item.BJHIGAPDGBP, _003C_003E4__this.DNJKHODJANO, out var BKNGGIOBONM, out var NKLPKGJHPEL) && !((BKNGGIOBONM.AKFBPHIKGDJ.NKPOOCKHIDF == 0) ^ (NKLPKGJHPEL.AKFBPHIKGDJ.NKPOOCKHIDF == 0)) && globalXPosDic.TryGetValue(BKNGGIOBONM.AKFBPHIKGDJ.IHCHOJFOAAJ, out var value) && !(startFrom - value >= mainNodeSpaceWithJudge))
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				startFrom = startFrom - 138f + mainNodeSpaceWithJudge;
			}
			float num = ((currNode.AKFBPHIKGDJ.PAPJDGEPNMB == 6) ? factionWidth : chronicleWidth) + 138f;
			P_2.xPosDic.set_Item(currNode.BJHIGAPDGBP, startFrom);
			P_2.currLen = Math.Max(P_2.currLen, startFrom + num);
			foreach (PKHHCCFIGGL item2 in currNode.ADKHGECBJEB)
			{
				FKHKDEFJKOG(item2, startFrom + num, ref P_2);
			}
		}

		public MBNJDIMBLLJ()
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

		internal bool AEBKHNKLCGA(PKHHCCFIGGL pre)
		{
			if (pre.AKFBPHIKGDJ.PAPJDGEPNMB != 7)
			{
				return Singleton<DJPFBGFCPHG>.Instance.GCNFOGKOIFE(pre.BJHIGAPDGBP, _003C_003E4__this.DNJKHODJANO);
			}
			return false;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct GOHBEFJIDBJ
	{
		public string dayMark;

		public Dictionary<uint, float> xPosDic;

		public float currLen;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct CJHKHNOPLHH
	{
		public int index;

		public NEPBOGEKLMI _003C_003E4__this;

		public List<IBONADCAOMN> inactiveList;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct DJKPEIIIEGA
	{
		public int index;

		public NEPBOGEKLMI _003C_003E4__this;
	}

	private const float ANEPEEOIFEH = 470f;

	private const float KODJDLDFJPI = 470f;

	private const float MHCBAJNAPFJ = 70f;

	private const float PLHBINAMFBP = 138f;

	private const float MICDGEGKHGI = 200f;

	private const float HOIFPDGBPDJ = 138f;

	public const float HAKEEIPNNGK = 16f;

	public const float OABCABDECJO = 60f;

	public const float KOJGFJDPHIG = 18f;

	private uint CILOLBFHGEB;

	private CGKCKCMMIPA GPICJBGNLOG;

	private List<(uint, int)> LBNJBOLONPF = new List<(uint, int)>();

	private GGCJNLGIJMO CCJEBALNGPJ;

	private long OPIKPHBENMD;

	private long EJNBHOBNINC;

	private int ICPGGMLCKEG;

	private int LOCGBBADKGC;

	private bool JAJKDPCKKFN;

	private bool DNJKHODJANO;

	private AJKNCHEJGEA ALFJGNBLCGA;

	private AJKNCHEJGEA BPHIIJKBFCD;

	private Tweener CNPANDPECGB;

	private Dictionary<uint, EABDLONHKMB> AICNKOHLCDG = new Dictionary<uint, EABDLONHKMB>();

	private List<IBONADCAOMN> ILMCLPIJNIG = new List<IBONADCAOMN>();

	private List<Transform> LMDLBIJCOPA = new List<Transform>();

	private List<Transform> EEIDNGJAKGA = new List<Transform>();

	private int ENGPOJCLHNE;

	private bool IIDHABALDGG;

	private const float HDADAEHNAAM = 1.5f;

	private Vector2 BEGMHAJILOD;

	private Vector2 FFBMCMDNDDO;

	private Vector2 GHABIJICMBD;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform ABCKJGHKPGL;

	private ScrollListChild FAALMOIFKAC;

	private Text BMNDKJFOMAB;

	private RectTransform LJLIAIOJIAE;

	private RectTransform DBEDJGKCMCP;

	private SmoothMask IEGOEGJLKFC;

	private GFButton MPPLODIENKK;

	private RectTransform HMNPBICDAFC;

	private Text FAAIAPONOAI;

	private ScrollRect JLMGHFEKJLJ;

	private RectTransform BLBMEPGKAHH;

	private Text GMMFKFHECLJ;

	private ScrollListChild DBPCKBEFCNJ;

	private ScrollListChild HDEJAJGIJPD;

	private ScrollListChild GFEEOCDCDKE;

	private RectTransform HFGHFMJGDEH;

	private RectTransform OPIAMCINHNL;

	private ScrollListChild GKCBKGKFPGL;

	private ScrollListChild MDJJCOMJIGH;

	private void BEFOBHPEBGF()
	{
		JLMGHFEKJLJ.onValueChanged.AddListener(AKJAOPNECGL);
		MPPLODIENKK.FEKHJKFFPAE.AddListener(EPBMOMKKOGF);
		MPPLODIENKK.HGLPLLCIFCM.AddListener(PAIFHKAGPOL);
	}

	private long ABJAHGMAILN()
	{
		long num = 0L;
		ALKDEBFOGJD aLKDEBFOGJD = Singleton<DJPFBGFCPHG>.Instance.FNPFEPLPGJC();
		if (aLKDEBFOGJD == null)
		{
			return 0L;
		}
		DKMAGOGOAMK dataById = LKPKEOCIFAI.FDNEFCHFOGD.GetDataById(aLKDEBFOGJD.ECEBHMECOGM);
		if (dataById == null)
		{
			return 0L;
		}
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			LJKBBEJFMPI dataById2 = LKPKEOCIFAI.MDKIHBNFKCG.GetDataById(item);
			if (dataById2 == null)
			{
				continue;
			}
			num = math.max(num, dataById2.ACFFDNHHDGH);
			foreach (uint item2 in dataById2.NBLHJDLOIOB)
			{
				GBODIIGNLIF dataById3 = LKPKEOCIFAI.APCLPCFHIMM.GetDataById(item2);
				if (dataById3 != null)
				{
					num = math.max(num, dataById3.LMPKNNDBFFF);
				}
			}
		}
		return num;
	}

	[CompilerGenerated]
	private void CKIDEDNIIFC(object BPHHALPPCME)
	{
		Singleton<DJPFBGFCPHG>.Instance.DOIGABFFGON(CILOLBFHGEB, (int NJGJJINEDHN) =>
		{
			OOBMAFNFHCM();
			AINLMDPAEIC();
		});
	}

	protected override void MOMDEMJBBCE(bool JPPCPLHNDAK, bool IFBAPAGJAPD)
	{
		if (IFBAPAGJAPD)
		{
			OOBMAFNFHCM();
		}
		IIOABMACGMK.KJKHOEOBEPE(IFBAPAGJAPD);
	}

	[CompilerGenerated]
	private void EIIPADCCDLD()
	{
		JLMGHFEKJLJ.enabled = true;
	}

	[CompilerGenerated]
	private void MKNIHGFFCAK(EABDLONHKMB ACCGGGPIHAM, EABDLONHKMB FMDHHEJLPML, ref CJHKHNOPLHH P_2)
	{
		if (P_2.index >= ILMCLPIJNIG.Count)
		{
			ILMCLPIJNIG.Add(new IBONADCAOMN(GKCBKGKFPGL.GHHMGPGKEBD()));
		}
		IBONADCAOMN iBONADCAOMN = ILMCLPIJNIG.get_Item(P_2.index);
		bool flag = ACCGGGPIHAM.FLECDLKDAFF.AKFBPHIKGDJ.PAPJDGEPNMB == 7;
		bool flag2 = FMDHHEJLPML.FLECDLKDAFF.AKFBPHIKGDJ.PAPJDGEPNMB == 7;
		if ((flag | flag2) && !Mathf.Approximately(ACCGGGPIHAM.NDFAIFNOBMP().y, FMDHHEJLPML.NDFAIFNOBMP().y))
		{
			EABDLONHKMB eABDLONHKMB = (flag ? ACCGGGPIHAM : FMDHHEJLPML);
			EABDLONHKMB eABDLONHKMB2 = (flag ? FMDHHEJLPML : ACCGGGPIHAM);
			bool flag3 = eABDLONHKMB.NDFAIFNOBMP().x > eABDLONHKMB2.NDFAIFNOBMP().x;
			Vector2 iELCECJECBE = ((eABDLONHKMB.NDFAIFNOBMP().y > eABDLONHKMB2.NDFAIFNOBMP().y) ? eABDLONHKMB2.LKAPPOEELPJ() : eABDLONHKMB2.FAAHLNHOJPG());
			Vector2 lLMIPOFIFOC = (flag3 ? eABDLONHKMB.NOKFKFEIMJH(out var _) : eABDLONHKMB.FDOFNBMDOGB());
			iBONADCAOMN.FLBMFGBFIIA(iELCECJECBE, lLMIPOFIFOC, iELCECJECBE.x);
		}
		else
		{
			Vector2 iELCECJECBE2 = ACCGGGPIHAM.FDOFNBMDOGB();
			Vector2 lLMIPOFIFOC2 = FMDHHEJLPML.NOKFKFEIMJH(out var AOFIBJHNADB2);
			iBONADCAOMN.FLBMFGBFIIA(iELCECJECBE2, lLMIPOFIFOC2, (iELCECJECBE2.x + AOFIBJHNADB2.x) / 2f);
		}
		iBONADCAOMN.MHCBHMHCEJC(ACCGGGPIHAM.IGPGPFPFPKL().name + "_" + FMDHHEJLPML.IGPGPFPFPKL().name);
		bool num = ACCGGGPIHAM is DJDLCODPFDH dJDLCODPFDH && dJDLCODPFDH.BPMILOLIPAA() != LIDBLMAGPEI.Unlocked;
		bool flag4 = FMDHHEJLPML is DJDLCODPFDH dJDLCODPFDH2 && dJDLCODPFDH2.BPMILOLIPAA() != LIDBLMAGPEI.Unlocked;
		bool flag5 = !num && !flag4;
		iBONADCAOMN.GDCNKCFENBG(flag5);
		if (!flag5)
		{
			P_2.inactiveList.Add(iBONADCAOMN);
		}
		iBONADCAOMN.FJCKNDEFDKB(IDJOLHPECMD: true);
		P_2.index++;
	}

	private int HACMGAJNGIL(long LMPKNNDBFFF)
	{
		if (CCJEBALNGPJ == null)
		{
			return 0;
		}
		return (int)math.floor(1f * (float)math.max(0L, LMPKNNDBFFF - CCJEBALNGPJ.ACFFDNHHDGH) / 86400f);
	}

	public override void OOBMAFNFHCM()
	{
		bool flag = false;
		if (!JAJKDPCKKFN)
		{
			JAJKDPCKKFN = true;
			flag = true;
			CEPPPPGCPDB();
		}
		GBKEMHIHBOF();
		CGDKHGHHNJN();
		if (flag)
		{
			CCHPACDOGKI();
		}
	}

	private void INMLBONEAHC()
	{
		if (IIDHABALDGG)
		{
			int y = LBNDLJMILCI();
			ENGPOJCLHNE = math.min(math.min(LOCGBBADKGC, y), ICPGGMLCKEG);
			HLGBJEOKDBJ(ENGPOJCLHNE);
			NKLCONIFCLK(ENGPOJCLHNE);
			AADOJOEDNNE();
		}
	}

	private void HLGBJEOKDBJ(int NPFIMMGKEMM)
	{
		if (0 <= NPFIMMGKEMM && NPFIMMGKEMM <= ICPGGMLCKEG)
		{
			float x = 1f * (float)NPFIMMGKEMM / (float)ICPGGMLCKEG * BLBMEPGKAHH.rect.width;
			HMNPBICDAFC.anchoredPosition = new Vector2(x, HMNPBICDAFC.anchoredPosition.y);
		}
	}

	public NEPBOGEKLMI(RectTransform IIHMKDNGOAA, KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF NMMILDIJDLE = null, uint OAENJCJJELG = 0u, bool ECPOKAPOICN = false)
		: base(IIHMKDNGOAA, NMMILDIJDLE)
	{
		CILOLBFHGEB = OAENJCJJELG;
		DNJKHODJANO = ECPOKAPOICN;
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void AINLMDPAEIC()
	{
		BPHIIJKBFCD?.OFCHJEBIIKP();
		long num = OLEFGCABJMN();
		if (num == 0L)
		{
			return;
		}
		uint num2 = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		long num3 = num - num2;
		if (num3 <= 0)
		{
			return;
		}
		LoggerHelper.Info($"[GuildWar] Init Timer 找到下一个待解锁节点 time:{num} / currTime:{num2} / diffTime:{num3}");
		BPHIIJKBFCD = Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(num3, (object BPHHALPPCME) =>
		{
			Singleton<DJPFBGFCPHG>.Instance.DOIGABFFGON(CILOLBFHGEB, (int NJGJJINEDHN) =>
			{
				OOBMAFNFHCM();
				AINLMDPAEIC();
			});
		});
	}

	private void GDAGKPKHHNM()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(HEODNAMEOGK.OnStoryChecked, GBKEMHIHBOF);
	}

	private void GBKEMHIHBOF(DNJBEJGCEKM IHIJNGMLPPK = null)
	{
		List<EABDLONHKMB> list = new List<EABDLONHKMB>();
		List<EABDLONHKMB> list2 = new List<EABDLONHKMB>();
		foreach (EABDLONHKMB value in AICNKOHLCDG.Values)
		{
			if (value.FLECDLKDAFF.AKFBPHIKGDJ.PAPJDGEPNMB == 7)
			{
				list2.Add(value);
			}
			else
			{
				list.Add(value);
			}
		}
		list.Sort((EABDLONHKMB a, EABDLONHKMB b) => a.NDFAIFNOBMP().x.CompareTo(b.NDFAIFNOBMP().x));
		List<EABDLONHKMB> list3 = new List<EABDLONHKMB>();
		bool flag = false;
		foreach (EABDLONHKMB item in list)
		{
			bool flag2 = Singleton<DJPFBGFCPHG>.Instance.GCNFOGKOIFE(item.FLECDLKDAFF.BJHIGAPDGBP, DNJKHODJANO);
			item.GEGNNMEHKKM(!flag2);
			if (flag2)
			{
				list3.Add(item);
			}
			else
			{
				flag = true;
			}
		}
		foreach (EABDLONHKMB item2 in list2)
		{
			bool flag3 = Singleton<DJPFBGFCPHG>.Instance.GAGLMPKEELC(CILOLBFHGEB, item2.FLECDLKDAFF.BJHIGAPDGBP, DNJKHODJANO, out var _, out var _);
			item2.GEGNNMEHKKM(!flag3);
			if (flag3)
			{
				list3.Add(item2);
			}
		}
		foreach (EABDLONHKMB item3 in list3)
		{
			if (!(item3 is DJDLCODPFDH dJDLCODPFDH))
			{
				continue;
			}
			if (!item3.FLECDLKDAFF.FNLGCMJABCJ())
			{
				bool flag4 = true;
				foreach (PKHHCCFIGGL item4 in item3.FLECDLKDAFF.ABALPCBLBFJ())
				{
					if (Singleton<DJPFBGFCPHG>.Instance.JEMKAAANCJC(item4.AKFBPHIKGDJ.PAPJDGEPNMB) && Singleton<DJPFBGFCPHG>.Instance.GCNFOGKOIFE(item4.BJHIGAPDGBP, DNJKHODJANO) && item4.FNLGCMJABCJ())
					{
						flag4 = false;
						break;
					}
				}
				dJDLCODPFDH.OKDGDDLGOAH(flag4 ? LIDBLMAGPEI.Locked : LIDBLMAGPEI.Invalid);
			}
			else
			{
				dJDLCODPFDH.OKDGDDLGOAH(LIDBLMAGPEI.Unlocked);
			}
			dJDLCODPFDH.OOBMAFNFHCM();
		}
		ABCKJGHKPGL.KJKHOEOBEPE(flag);
		if (flag)
		{
			float num = 0f;
			foreach (EABDLONHKMB item5 in list3)
			{
				num = Mathf.Max(num, item5.FDOFNBMDOGB().x);
			}
			ABCKJGHKPGL.anchorMin = new Vector2(0f, 0.5f);
			ABCKJGHKPGL.anchorMax = new Vector2(0f, 0.5f);
			ABCKJGHKPGL.pivot = new Vector2(0f, 0.5f);
			ABCKJGHKPGL.anchoredPosition = new Vector2(num + 138f, 0f);
		}
		JHEHKPICLEM();
		float num2 = 0f;
		foreach (EABDLONHKMB item6 in list3)
		{
			num2 = Mathf.Max(num2, item6.FDOFNBMDOGB().x);
		}
		if (flag)
		{
			num2 = Mathf.Max(num2, ABCKJGHKPGL.anchoredPosition.x + ABCKJGHKPGL.rect.width);
		}
		float x = Mathf.Max(num2 + 470f, OPIAMCINHNL.sizeDelta.x);
		HFGHFMJGDEH.sizeDelta = new Vector2(x, HFGHFMJGDEH.sizeDelta.y);
		DDFCDLEJGAB();
	}

	private void EPBMOMKKOGF()
	{
		CNPANDPECGB?.Kill();
		IIDHABALDGG = true;
		RectTransformUtility.ScreenPointToLocalPointInRectangle(BLBMEPGKAHH, Input.mousePosition, Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA, out BEGMHAJILOD);
		GHABIJICMBD = BEGMHAJILOD;
		FFBMCMDNDDO = HMNPBICDAFC.anchoredPosition;
		JLMGHFEKJLJ.enabled = false;
	}

	private void PAIFHKAGPOL()
	{
		IIDHABALDGG = false;
		BEGMHAJILOD = Vector2.zero;
		GHABIJICMBD = Vector2.zero;
		FFBMCMDNDDO = Vector2.zero;
	}

	private void DDFCDLEJGAB()
	{
		DJKPEIIIEGA dJKPEIIIEGA = default;
		dJKPEIIIEGA._003C_003E4__this = this;
		dJKPEIIIEGA.index = 0;
		Dictionary<string, EABDLONHKMB> dictionary = new Dictionary<string, EABDLONHKMB>();
		foreach (EABDLONHKMB value2 in AICNKOHLCDG.Values)
		{
			if (!value2.PGFBCNEONGP() && value2.FLECDLKDAFF.AKFBPHIKGDJ.PAPJDGEPNMB != 7)
			{
				string key = value2.FLECDLKDAFF.DHBAFFEJAFD();
				if (!dictionary.TryGetValue(key, out var value) || value2.NDFAIFNOBMP().x < value.NDFAIFNOBMP().x)
				{
					dictionary.set_Item(key, value2);
				}
			}
		}
		List<string> list = dictionary.Keys.ToList();
		list.Sort();
		foreach (string item in list)
		{
			EABDLONHKMB eABDLONHKMB = dictionary.get_Item(item);
			DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(eABDLONHKMB.FLECDLKDAFF.AKFBPHIKGDJ.ACFFDNHHDGH);
			string cDDHIEABJHG = HOMJKCMHFCE.OEFJKLGKDEC(100037, dateTime.Month, dateTime.Day);
			COLCCNJELEG(cDDHIEABJHG, eABDLONHKMB.NDFAIFNOBMP().x, ref dJKPEIIIEGA);
		}
		for (int i = dJKPEIIIEGA.index; i < EEIDNGJAKGA.Count; i++)
		{
			EEIDNGJAKGA.get_Item(i).KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	[CompilerGenerated]
	private void COLCCNJELEG(string CDDHIEABJHG, float MDLJCPCEJCM, ref DJKPEIIIEGA P_2)
	{
		if (P_2.index >= EEIDNGJAKGA.Count)
		{
			EEIDNGJAKGA.Add(MDJJCOMJIGH.GHHMGPGKEBD());
		}
		Transform transform = EEIDNGJAKGA.get_Item(P_2.index);
		transform.GetComponentInChildren<Text>().IADCEMBKBHK(CDDHIEABJHG);
		RectTransform rectTransform = (RectTransform)transform;
		rectTransform.anchorMin = new Vector2(0f, 1f);
		rectTransform.anchorMax = new Vector2(0f, 1f);
		rectTransform.pivot = new Vector2(0f, 1f);
		rectTransform.anchoredPosition = new Vector2(MDLJCPCEJCM, 0f);
		transform.KJKHOEOBEPE(JLDANEKNAAH: true);
		transform.GetComponentInChildren<Animator>()?.SetBool("Bool", value: true);
		P_2.index++;
	}

	private void KBHLPOGLEIK()
	{
		ALKDEBFOGJD dataById = LKPKEOCIFAI.KOIDGBKCHDA.GetDataById(CILOLBFHGEB);
		if (dataById == null)
		{
			return;
		}
		CBKAPIIHNKG dataById2 = LKPKEOCIFAI.GMAHKDHHPPO.GetDataById(dataById.OEHOAGIEBKF);
		if (dataById2 == null)
		{
			return;
		}
		OPIKPHBENMD = ABJAHGMAILN();
		int count = dataById2.BJHIGAPDGBP.Count;
		for (int i = 0; i < count; i++)
		{
			uint num = dataById2.BJHIGAPDGBP[i];
			GGCJNLGIJMO dataById3 = LKPKEOCIFAI.MPGNODMMEAI.GetDataById(num);
			if (CCJEBALNGPJ == null)
			{
				CCJEBALNGPJ = dataById3;
			}
			int num2 = (int)((dataById3.GINCOJIAGKC - dataById3.ACFFDNHHDGH) / 86400);
			LBNJBOLONPF.Add((num, num2));
			ICPGGMLCKEG += num2;
			EJNBHOBNINC = math.max(EJNBHOBNINC, dataById3.GINCOJIAGKC);
		}
		float width = BLBMEPGKAHH.rect.width;
		float num3 = 0f;
		DBEDJGKCMCP.KJKHOEOBEPE(JLDANEKNAAH: false);
		for (int j = 0; j < LBNJBOLONPF.Count - 1; j++)
		{
			RectTransform rectTransform = UnityEngine.Object.Instantiate(DBEDJGKCMCP, BLBMEPGKAHH);
			num3 += 1f * (float)LBNJBOLONPF.get_Item(j).Item2 / (float)ICPGGMLCKEG * width;
			rectTransform.anchoredPosition = new Vector2(num3, rectTransform.anchoredPosition.y);
			rectTransform.KJKHOEOBEPE(JLDANEKNAAH: true);
			LMDLBIJCOPA.Add(rectTransform);
		}
	}

	[CompilerGenerated]
	private void KGEMLHEIMFE(EABDLONHKMB NMHIDLMLBHE, RectTransform OMPKACBLAOM, ref CJHKHNOPLHH P_2)
	{
		if (P_2.index >= ILMCLPIJNIG.Count)
		{
			ILMCLPIJNIG.Add(new IBONADCAOMN(GKCBKGKFPGL.GHHMGPGKEBD()));
		}
		IBONADCAOMN iBONADCAOMN = ILMCLPIJNIG.get_Item(P_2.index);
		iBONADCAOMN.FLBMFGBFIIA(LLMIPOFIFOC: new Vector2(OMPKACBLAOM.anchoredPosition.x - 16f, OMPKACBLAOM.anchoredPosition.y), IELCECJECBE: NMHIDLMLBHE.FDOFNBMDOGB());
		iBONADCAOMN.MHCBHMHCEJC(NMHIDLMLBHE.IGPGPFPFPKL().name + "_" + OMPKACBLAOM.name);
		iBONADCAOMN.GDCNKCFENBG(ECACABAAFDJ: false);
		P_2.inactiveList.Add(iBONADCAOMN);
		iBONADCAOMN.FJCKNDEFDKB(IDJOLHPECMD: true);
		P_2.index++;
	}

	private long OLEFGCABJMN()
	{
		if (GPICJBGNLOG == null)
		{
			return 0L;
		}
		List<PKHHCCFIGGL> list = (from o in GPICJBGNLOG.CONMKNPOAPA.Values.ToList()
			orderby o.AKFBPHIKGDJ.ACFFDNHHDGH
			select o).ToList();
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		foreach (PKHHCCFIGGL item in list)
		{
			if (num < item.AKFBPHIKGDJ.ACFFDNHHDGH)
			{
				return item.AKFBPHIKGDJ.ACFFDNHHDGH;
			}
		}
		return 0L;
	}

	protected override void OAFMEBBCDCJ()
	{
		base.OAFMEBBCDCJ();
		INMLBONEAHC();
	}

	private int FABLIJLJCJO()
	{
		RectTransform content = JLMGHFEKJLJ.content;
		RectTransform viewport = JLMGHFEKJLJ.viewport;
		if (content.rect.width <= viewport.rect.width)
		{
			return 0;
		}
		if (AICNKOHLCDG.Count <= 0)
		{
			return 0;
		}
		float num = 0f - content.anchoredPosition.x + viewport.rect.width / 2f;
		float num2 = float.MaxValue;
		long num3 = 0L;
		foreach (KeyValuePair<uint, EABDLONHKMB> item in AICNKOHLCDG)
		{
			EABDLONHKMB value = item.Value;
			if (!value.PGFBCNEONGP() && value.FLECDLKDAFF.AKFBPHIKGDJ.PAPJDGEPNMB != 7)
			{
				float num4 = Mathf.Abs(value.NDFAIFNOBMP().x + value.OIHEOPDMIIO() / 2f - num);
				if (num4 < num2)
				{
					num2 = num4;
					num3 = value.FLECDLKDAFF.AKFBPHIKGDJ.ACFFDNHHDGH;
				}
			}
		}
		if (num3 == 0L)
		{
			return 0;
		}
		return HACMGAJNGIL(num3);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ABCKJGHKPGL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ToBeContinued");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		BMNDKJFOMAB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ToBeContinued");
		LJLIAIOJIAE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Phase");
		DBEDJGKCMCP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PhaseBarLineTemplate");
		IEGOEGJLKFC = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_PhaseBarProgress");
		MPPLODIENKK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Positioning");
		HMNPBICDAFC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBtnPositioning");
		FAAIAPONOAI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Date");
		JLMGHFEKJLJ = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_ChronicleList");
		BLBMEPGKAHH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBarInfo");
		GMMFKFHECLJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BottomPhase");
		DBPCKBEFCNJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ChapterChronicle");
		HDEJAJGIJPD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ChapterBranch");
		GFEEOCDCDKE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ChapterFaction");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		OPIAMCINHNL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Viewport");
		GKCBKGKFPGL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpLines");
		MDJJCOMJIGH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ChapterDate");
	}

	[CompilerGenerated]
	private void KBELCNNFHDG(int NJGJJINEDHN)
	{
		OOBMAFNFHCM();
		AINLMDPAEIC();
	}

	private void CCHPACDOGKI()
	{
		NKLCONIFCLK(LOCGBBADKGC, 0f, AGKJDDDAEMN: true);
	}

	protected override void IBFLLHDMMKE()
	{
		GKKEMOLFHGO();
		NFPBKALFOFL();
		foreach (Transform item in LMDLBIJCOPA)
		{
			UnityEngine.Object.Destroy(item.gameObject);
		}
		LMDLBIJCOPA.Clear();
		foreach (EABDLONHKMB value in AICNKOHLCDG.Values)
		{
			value.MHEEICBDOEE();
		}
		AICNKOHLCDG.Clear();
		foreach (IBONADCAOMN item2 in ILMCLPIJNIG)
		{
			item2.MHEEICBDOEE();
		}
		ILMCLPIJNIG.Clear();
		foreach (Transform item3 in EEIDNGJAKGA)
		{
			if (item3 != null)
			{
				UnityEngine.Object.Destroy(item3.gameObject);
			}
		}
		EEIDNGJAKGA.Clear();
		CNPANDPECGB?.Kill();
		ALFJGNBLCGA?.OFCHJEBIIKP();
		ALFJGNBLCGA = null;
		BPHIIJKBFCD?.OFCHJEBIIKP();
		BPHIIJKBFCD = null;
		JLMGHFEKJLJ.enabled = true;
		JLMGHFEKJLJ.horizontalNormalizedPosition = 0f;
		base.IBFLLHDMMKE();
	}

	private void LILABLAKKFO(EABDLONHKMB OIAPNLFMIFI, float MKLGCENPBKL)
	{
		RectTransform content = JLMGHFEKJLJ.content;
		RectTransform viewport = JLMGHFEKJLJ.viewport;
		float x = OIAPNLFMIFI.NDFAIFNOBMP().x;
		float num = OIAPNLFMIFI.OIHEOPDMIIO();
		float num2 = 1.5f * (num + 138f);
		float x2 = x - num2;
		float b = math.max(0f, content.rect.width - viewport.rect.width);
		x2 = math.clamp(x2, 0f, b);
		CNPANDPECGB?.Kill();
		CNPANDPECGB = content.DOAnchorPos(new Vector2(0f - x2, content.anchoredPosition.y), MKLGCENPBKL).OnComplete(() =>
		{
			JLMGHFEKJLJ.enabled = true;
		});
	}

	private void CEPPPPGCPDB()
	{
		MBNJDIMBLLJ CS_0024_003C_003E8__locals8 = new MBNJDIMBLLJ();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		GPICJBGNLOG = Singleton<DJPFBGFCPHG>.Instance.OEHDJHKAMFC(CILOLBFHGEB, MAILEKIFOGK: false, DNJKHODJANO);
		DJDLCODPFDH dJDLCODPFDH = new DJDLCODPFDH(DBPCKBEFCNJ.GHHMGPGKEBD(), DNJKHODJANO);
		CS_0024_003C_003E8__locals8.chronicleWidth = dJDLCODPFDH.OIHEOPDMIIO();
		float num = dJDLCODPFDH.LMMECNLGAOD();
		dJDLCODPFDH.MHEEICBDOEE();
		BOJDEBPEJAG bOJDEBPEJAG = new BOJDEBPEJAG(GFEEOCDCDKE.GHHMGPGKEBD(), DNJKHODJANO);
		CS_0024_003C_003E8__locals8.factionWidth = bOJDEBPEJAG.OIHEOPDMIIO();
		bOJDEBPEJAG.MHEEICBDOEE();
		AEMGDAGBDMN aEMGDAGBDMN = new AEMGDAGBDMN(HDEJAJGIJPD.GHHMGPGKEBD(), DNJKHODJANO);
		float num2 = aEMGDAGBDMN.OIHEOPDMIIO();
		aEMGDAGBDMN.MHEEICBDOEE();
		CS_0024_003C_003E8__locals8.mainNodeSpaceWithJudge = 400f + num2;
		Dictionary<string, Dictionary<int, List<PKHHCCFIGGL>>> dictionary = new Dictionary<string, Dictionary<int, List<PKHHCCFIGGL>>>();
		HashSet<PKHHCCFIGGL> hashSet = new HashSet<PKHHCCFIGGL>();
		foreach (PKHHCCFIGGL value6 in GPICJBGNLOG.CONMKNPOAPA.Values)
		{
			switch (value6.AKFBPHIKGDJ.PAPJDGEPNMB)
			{
			case 7u:
				hashSet.Add(value6);
				continue;
			case 3u:
				continue;
			}
			if (Singleton<DJPFBGFCPHG>.Instance.PHMGHFPBBOE(value6.AKFBPHIKGDJ.IHCHOJFOAAJ))
			{
				string key = value6.DHBAFFEJAFD();
				if (!dictionary.TryGetValue(key, out var value))
				{
					value = new Dictionary<int, List<PKHHCCFIGGL>>();
					dictionary.set_Item(key, value);
				}
				int key2 = value6.EOEKOHBGMPO();
				if (!value.TryGetValue(key2, out var value2))
				{
					value2 = new List<PKHHCCFIGGL>();
					value.set_Item(key2, value2);
				}
				value2.Add(value6);
			}
		}
		foreach (Dictionary<int, List<PKHHCCFIGGL>> value7 in dictionary.Values)
		{
			foreach (List<PKHHCCFIGGL> value8 in value7.Values)
			{
				value8.Sort((PKHHCCFIGGL a, PKHHCCFIGGL b) => a.BJHIGAPDGBP.CompareTo(b.BJHIGAPDGBP));
			}
		}
		List<string> list = dictionary.Keys.ToList();
		list.Sort();
		CS_0024_003C_003E8__locals8.globalXPosDic = new Dictionary<uint, float>();
		float num3 = 470f;
		GOHBEFJIDBJ gOHBEFJIDBJ = default;
		for (int num4 = 0; num4 < list.Count; num4++)
		{
			gOHBEFJIDBJ.dayMark = list.get_Item(num4);
			Dictionary<int, List<PKHHCCFIGGL>> dictionary2 = dictionary.get_Item(gOHBEFJIDBJ.dayMark);
			List<int> list2 = dictionary2.Keys.ToList();
			list2.Sort();
			gOHBEFJIDBJ.xPosDic = new Dictionary<uint, float>();
			List<PKHHCCFIGGL> list3 = dictionary2.get_Item(list2.get_Item(0));
			gOHBEFJIDBJ.currLen = 0f;
			foreach (PKHHCCFIGGL item in list3)
			{
				CS_0024_003C_003E8__locals8.FKHKDEFJKOG(item, num3, ref gOHBEFJIDBJ);
			}
			num3 = gOHBEFJIDBJ.currLen;
			foreach (KeyValuePair<uint, float> item2 in gOHBEFJIDBJ.xPosDic)
			{
				CS_0024_003C_003E8__locals8.globalXPosDic.set_Item(item2.Key, item2.Value);
			}
			Dictionary<uint, int> dictionary3 = new Dictionary<uint, int>();
			Dictionary<uint, float> dictionary4 = new Dictionary<uint, float>();
			int num5 = 1;
			for (int num6 = 0; num6 < list2.Count; num6++)
			{
				list3 = dictionary2.get_Item(list2.get_Item(num6));
				num5 = Math.Max(num5, list3.Count);
				int num7 = 0;
				foreach (PKHHCCFIGGL item3 in list3)
				{
					int num8 = 0;
					if (list3.Count == 1)
					{
						List<PKHHCCFIGGL> list4 = item3.CLCALKEHBOP.Where((PKHHCCFIGGL pre) => pre.AKFBPHIKGDJ.PAPJDGEPNMB != 7 && Singleton<DJPFBGFCPHG>.Instance.GCNFOGKOIFE(pre.BJHIGAPDGBP, CS_0024_003C_003E8__locals8._003C_003E4__this.DNJKHODJANO)).ToList();
						if (list4.Count == 1 && dictionary3.TryGetValue(list4.get_Item(0).BJHIGAPDGBP, out var value3))
						{
							num8 = value3;
						}
						else
						{
							foreach (PKHHCCFIGGL item4 in list4)
							{
								if (item4.AKFBPHIKGDJ.PAPJDGEPNMB != 7 && Singleton<DJPFBGFCPHG>.Instance.GCNFOGKOIFE(item4.BJHIGAPDGBP, DNJKHODJANO))
								{
									num8++;
								}
							}
							num8 = Math.Max(0, num8 - 1);
						}
					}
					dictionary3.set_Item(item3.BJHIGAPDGBP, num8);
					if (item3.AKFBPHIKGDJ.PAPJDGEPNMB == 6)
					{
						dictionary4.set_Item(item3.BJHIGAPDGBP, 0f);
						continue;
					}
					float num9 = num + 70f;
					float num10 = (float)Math.Max(0, num5 - 1 - num8) * num9 / 2f;
					dictionary4.set_Item(item3.BJHIGAPDGBP, num10 - (float)num7 * num9);
					num7++;
				}
			}
			for (int num11 = 0; num11 < list2.Count; num11++)
			{
				foreach (PKHHCCFIGGL item5 in dictionary2.get_Item(list2.get_Item(num11)))
				{
					EABDLONHKMB eABDLONHKMB = null;
					eABDLONHKMB = ((item5.AKFBPHIKGDJ.PAPJDGEPNMB != 6) ? ((EABDLONHKMB)new DJDLCODPFDH(DBPCKBEFCNJ.GHHMGPGKEBD(), DNJKHODJANO)) : ((EABDLONHKMB)new BOJDEBPEJAG(GFEEOCDCDKE.GHHMGPGKEBD(), DNJKHODJANO)));
					eABDLONHKMB.OCKAMIOKFFH(item5);
					AICNKOHLCDG.Add(item5.BJHIGAPDGBP, eABDLONHKMB);
					eABDLONHKMB.NPNKGFPCEAM(gOHBEFJIDBJ.xPosDic.get_Item(item5.BJHIGAPDGBP), dictionary4.get_Item(item5.BJHIGAPDGBP));
					eABDLONHKMB.OINEFCMHPIM(item5.AKFBPHIKGDJ.IHCHOJFOAAJ.ToString());
				}
			}
		}
		HFGHFMJGDEH.sizeDelta = new Vector2(Math.Max(num3 + 470f, OPIAMCINHNL.sizeDelta.x), HFGHFMJGDEH.sizeDelta.y);
		foreach (PKHHCCFIGGL item6 in hashSet)
		{
			if (Singleton<DJPFBGFCPHG>.Instance.GAGLMPKEELC(CILOLBFHGEB, item6.BJHIGAPDGBP, DNJKHODJANO, out var BKNGGIOBONM, out var NKLPKGJHPEL))
			{
				AICNKOHLCDG.TryGetValue(BKNGGIOBONM?.AKFBPHIKGDJ?.IHCHOJFOAAJ ?? 0, out var value4);
				AICNKOHLCDG.TryGetValue(NKLPKGJHPEL?.AKFBPHIKGDJ?.IHCHOJFOAAJ ?? 0, out var value5);
				if (value4 == null || value5 == null)
				{
					LoggerHelper.Error($"judge node[{item6.AKFBPHIKGDJ.IHCHOJFOAAJ}] 找不到入度或者出度 in({BKNGGIOBONM?.AKFBPHIKGDJ?.IHCHOJFOAAJ ?? 0})[{value4 != null}] out({NKLPKGJHPEL?.AKFBPHIKGDJ?.IHCHOJFOAAJ ?? 0})[{value5 != null}]");
				}
				else
				{
					AEMGDAGBDMN aEMGDAGBDMN2 = new AEMGDAGBDMN(HDEJAJGIJPD.GHHMGPGKEBD(), DNJKHODJANO);
					aEMGDAGBDMN2.OCKAMIOKFFH(item6);
					AICNKOHLCDG.Add(item6.BJHIGAPDGBP, aEMGDAGBDMN2);
					float mDLJCPCEJCM = (value4.NDFAIFNOBMP().x + value4.OIHEOPDMIIO() + value5.NDFAIFNOBMP().x) / 2f - aEMGDAGBDMN2.OIHEOPDMIIO() / 2f;
					float jNMGEKPDOCF = (value4.NDFAIFNOBMP().y + value5.NDFAIFNOBMP().y) / 2f;
					aEMGDAGBDMN2.NPNKGFPCEAM(mDLJCPCEJCM, jNMGEKPDOCF);
					aEMGDAGBDMN2.OINEFCMHPIM(item6.AKFBPHIKGDJ.IHCHOJFOAAJ.ToString());
				}
			}
		}
		JHEHKPICLEM();
		AINLMDPAEIC();
		GDAGKPKHHNM();
		BEFOBHPEBGF();
		KBHLPOGLEIK();
	}

	private void NKLCONIFCLK(int NPFIMMGKEMM, float MKLGCENPBKL = 0.3f, bool AGKJDDDAEMN = false)
	{
		if (CCJEBALNGPJ == null)
		{
			return;
		}
		long num = CCJEBALNGPJ.ACFFDNHHDGH + NPFIMMGKEMM * 86400;
		DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(num);
		int month = dateTime.Month;
		int day = dateTime.Day;
		EABDLONHKMB eABDLONHKMB = null;
		EABDLONHKMB eABDLONHKMB2 = null;
		foreach (KeyValuePair<uint, EABDLONHKMB> item in AICNKOHLCDG)
		{
			EABDLONHKMB value = item.Value;
			if (!value.PGFBCNEONGP() && value.FLECDLKDAFF.AKFBPHIKGDJ.PAPJDGEPNMB != 7)
			{
				DateTime dateTime2 = DKPKAKAEJLO.ODOGCFLNIEM(value.FLECDLKDAFF.AKFBPHIKGDJ.ACFFDNHHDGH);
				if (dateTime2.Month == month && dateTime2.Day == day)
				{
					eABDLONHKMB = value;
					break;
				}
				if ((value.FLECDLKDAFF.AKFBPHIKGDJ.ACFFDNHHDGH < num) && value.FLECDLKDAFF.AKFBPHIKGDJ.ACFFDNHHDGH > (eABDLONHKMB2?.FLECDLKDAFF.AKFBPHIKGDJ.ACFFDNHHDGH ?? 0))
				{
					eABDLONHKMB2 = value;
				}
			}
		}
		if (eABDLONHKMB != null)
		{
			LILABLAKKFO(eABDLONHKMB, MKLGCENPBKL);
		}
		else if (AGKJDDDAEMN && eABDLONHKMB2 != null)
		{
			LILABLAKKFO(eABDLONHKMB2, MKLGCENPBKL);
		}
	}

	private void CGDKHGHHNJN()
	{
		if (CCJEBALNGPJ == null)
		{
			return;
		}
		LOCGBBADKGC = 0;
		long num = 0L;
		foreach (EABDLONHKMB value in AICNKOHLCDG.Values)
		{
			if (value.FLECDLKDAFF.FNLGCMJABCJ())
			{
				num = math.max(num, value.FLECDLKDAFF.AKFBPHIKGDJ.ACFFDNHHDGH);
			}
		}
		if (num >= OPIKPHBENMD)
		{
			num = EJNBHOBNINC;
		}
		LOCGBBADKGC = HACMGAJNGIL(num);
		IEGOEGJLKFC.FillAmount = math.clamp(1f * (float)LOCGBBADKGC / (float)ICPGGMLCKEG, 0f, 1f);
	}

	private void JHEHKPICLEM()
	{
		CJHKHNOPLHH cJHKHNOPLHH = default;
		cJHKHNOPLHH._003C_003E4__this = this;
		cJHKHNOPLHH.inactiveList = new List<IBONADCAOMN>();
		cJHKHNOPLHH.index = 0;
		foreach (PKHHCCFIGGL value3 in GPICJBGNLOG.CONMKNPOAPA.Values)
		{
			if (!AICNKOHLCDG.TryGetValue(value3.BJHIGAPDGBP, out var value))
			{
				continue;
			}
			foreach (PKHHCCFIGGL item in value3.ADKHGECBJEB)
			{
				if (AICNKOHLCDG.TryGetValue(item.BJHIGAPDGBP, out var value2) && !value.PGFBCNEONGP() && !value2.PGFBCNEONGP())
				{
					MKNIHGFFCAK(value, value2, ref cJHKHNOPLHH);
				}
			}
		}
		if (ABCKJGHKPGL.gameObject.activeSelf)
		{
			float num = float.MinValue;
			foreach (EABDLONHKMB value4 in AICNKOHLCDG.Values)
			{
				if (!value4.PGFBCNEONGP() && value4.FLECDLKDAFF.AKFBPHIKGDJ.PAPJDGEPNMB != 7)
				{
					float x = value4.FDOFNBMDOGB().x;
					if (x > num)
					{
						num = x;
					}
				}
			}
			foreach (EABDLONHKMB value5 in AICNKOHLCDG.Values)
			{
				if (!value5.PGFBCNEONGP() && value5.FLECDLKDAFF.AKFBPHIKGDJ.PAPJDGEPNMB != 7 && Mathf.Approximately(value5.FDOFNBMDOGB().x, num))
				{
					KGEMLHEIMFE(value5, ABCKJGHKPGL, ref cJHKHNOPLHH);
				}
			}
		}
		for (int i = cJHKHNOPLHH.index; i < ILMCLPIJNIG.Count; i++)
		{
			ILMCLPIJNIG.get_Item(i).FJCKNDEFDKB(IDJOLHPECMD: false);
		}
		int num2 = 0;
		foreach (IBONADCAOMN item2 in cJHKHNOPLHH.inactiveList)
		{
			item2.NHEEOCIMLBN(num2++);
		}
	}

	private int LBNDLJMILCI()
	{
		if (!IIDHABALDGG)
		{
			return 0;
		}
		if (RectTransformUtility.ScreenPointToLocalPointInRectangle(BLBMEPGKAHH, Input.mousePosition, Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA, out var localPoint))
		{
			GHABIJICMBD = localPoint;
		}
		float width = BLBMEPGKAHH.rect.width;
		float num = GHABIJICMBD.x - BEGMHAJILOD.x;
		float x = FFBMCMDNDDO.x + num;
		x = math.clamp(x, 0f, width);
		int num2 = (int)math.floor(x / width * (float)ICPGGMLCKEG);
		LoggerHelper.Info($"[LD] _GetDaySpanByMouseDeltaOnBar // deltaX:{num} localX:{x} day:{num2}");
		return num2;
	}

	private void GKKEMOLFHGO()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(HEODNAMEOGK.OnStoryChecked, GBKEMHIHBOF);
	}

	private void AADOJOEDNNE()
	{
		if (CCJEBALNGPJ == null)
		{
			return;
		}
		int eNGPOJCLHNE = ENGPOJCLHNE;
		int num = 0;
		long num2 = 0L;
		int count = LBNJBOLONPF.Count;
		for (int i = 0; i < count; i++)
		{
			(uint, int) tuple = LBNJBOLONPF.get_Item(i);
			num += tuple.Item2;
			if ((i >= count - 1 || eNGPOJCLHNE < num) && eNGPOJCLHNE <= num)
			{
				GGCJNLGIJMO dataById = LKPKEOCIFAI.MPGNODMMEAI.GetDataById(tuple.Item1);
				GMMFKFHECLJ.text = dataById.OFMPDOCELNF.EFBNCCHMFCE;
				num2 = CCJEBALNGPJ.ACFFDNHHDGH + eNGPOJCLHNE * 86400;
				break;
			}
		}
		if (num2 > 0)
		{
			DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(num2);
			FAAIAPONOAI.text = HOMJKCMHFCE.OEFJKLGKDEC(100037, dateTime.Month, dateTime.Day);
		}
	}

	private void AKJAOPNECGL(Vector2 JNEHOGMOOKP)
	{
		if (!IIDHABALDGG)
		{
			int y = FABLIJLJCJO();
			ENGPOJCLHNE = math.min(math.min(LOCGBBADKGC, y), ICPGGMLCKEG);
			HLGBJEOKDBJ(ENGPOJCLHNE);
			AADOJOEDNNE();
		}
	}

	private void NFPBKALFOFL()
	{
		JLMGHFEKJLJ.onValueChanged.RemoveListener(AKJAOPNECGL);
		MPPLODIENKK.FEKHJKFFPAE.RemoveListener(EPBMOMKKOGF);
		MPPLODIENKK.HGLPLLCIFCM.RemoveListener(PAIFHKAGPOL);
	}
}
