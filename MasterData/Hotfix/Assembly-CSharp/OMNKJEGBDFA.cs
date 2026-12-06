using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class OMNKJEGBDFA
{
	[CompilerGenerated]
	private sealed class PGDANDABBOE
	{
		public int bagIndex;

		public uint fastIndex;

		public NJEDNGHNLKB item;

		public PGDANDABBOE()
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

		internal void MMGCIEIBBLC(int ret)
		{
			if (ret != -1000001)
			{
				NOOKOPFNHOD = false;
				return;
			}
			Singleton<MHJIIPMGNOD>.Instance.CKADFGECACF((uint)bagIndex, HJIDLMLOJGF.Bag, fastIndex, HJIDLMLOJGF.Fast, 0u, 0u, JEDOIGONCGL(), 0uL, 0uL);
			FMFFKNCGGLH(item, KPMCDAFHDMH: false);
		}
	}

	public static bool IKMKPKJLMMA = false;

	public static KDICHLANMMG MCNIPAJHLGL;

	public static RectTransform BBPGBPPNOFI;

	public static EAMGCCLCLIE LAHPNPALPDP;

	public static AMLJHEGFDKH PLIBONANGDE;

	private static INCBEOJPKHJ NALLHCNOMFC;

	private static float CPHPPGBKEKE;

	private static float OGHODKECGNL;

	public static CKCFMAAMCKC PHNMAOGFKKM;

	public static CKCFMAAMCKC HMHCELGBGIL;

	public static HashSet<int> DBFOLCPHKGI = new HashSet<int>();

	public static bool NOOKOPFNHOD;

	public static bool IHODFFPEPLG
	{
		get
		{
			//IL_0001: Invalid comparison between Unknown and I4
			if ((int)/*Error near IL_0003: Stack underflow*/ <= 4)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000a: Stack underflow*/ <= /*Error near IL_000a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000c: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000e: Stack underflow*/ != /*Error near IL_000e: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	public static bool PLDFIPDGECC(NJEDNGHNLKB OIAPNLFMIFI, HJIDLMLOJGF KMGKMBGJOCK, uint GLMHFKJLMDP = 0u)
	{
		OIJFLKHENML oIJFLKHENML = OIAPNLFMIFI.DGCLFFFHGPI();
		CMEANPILAEG cMEANPILAEG = OIAPNLFMIFI.BBNIHFNPDFO();
		if (oIJFLKHENML != null && oIJFLKHENML.PAPJDGEPNMB == 341)
		{
			return KMGKMBGJOCK == HJIDLMLOJGF.Bag;
		}
		int JFDBEBMJNEE;
		switch (KMGKMBGJOCK)
		{
		case HJIDLMLOJGF.Repo:
			if (oIJFLKHENML != null)
			{
				return oIJFLKHENML.PAPJDGEPNMB != 318;
			}
			return true;
		case HJIDLMLOJGF.Safe:
		case HJIDLMLOJGF.Bag:
			return true;
		case HJIDLMLOJGF.AttachmentRepo:
			if (oIJFLKHENML != null)
			{
				return oIJFLKHENML.PAPJDGEPNMB == 318;
			}
			return false;
		case HJIDLMLOJGF.Season:
			if (cMEANPILAEG != null)
			{
				return cMEANPILAEG.DPDFPPMKGNP == 0;
			}
			return false;
		case HJIDLMLOJGF.Equip:
			if (oIJFLKHENML.PAPJDGEPNMB == 305)
			{
				return true;
			}
			if (oIJFLKHENML.PAPJDGEPNMB == 316)
			{
				PIFPDLFAIHL dataById4 = LKPKEOCIFAI.AIJEAGOAKEF.GetDataById(OIAPNLFMIFI.LPPNHNIELOA, ignoreEmpty: true);
				NJEDNGHNLKB nJEDNGHNLKB4 = Singleton<MHJIIPMGNOD>.Instance.LBHFJAEFBBA(KMGKMBGJOCK, dataById4.PAPJDGEPNMB - 1, GLMHFKJLMDP, out var _, 0uL);
				if (nJEDNGHNLKB4 != null)
				{
					return nJEDNGHNLKB4.LPPNHNIELOA != 0;
				}
				return false;
			}
			return false;
		case HJIDLMLOJGF.Fast:
			if (cMEANPILAEG != null)
			{
				return cMEANPILAEG.JFICBJBHEIC != 0;
			}
			return false;
		case HJIDLMLOJGF.WeaponMod:
		{
			if (oIJFLKHENML == null || oIJFLKHENML.PAPJDGEPNMB != 306)
			{
				return false;
			}
			IJJCGHOAMOD dataById = LKPKEOCIFAI.KFODGFEEHBF.GetDataById(OIAPNLFMIFI.LPPNHNIELOA);
			CEOHFCPIPCK dataById2 = LKPKEOCIFAI.HPIIFCLODME.GetDataById(dataById.PAPJDGEPNMB);
			NJEDNGHNLKB nJEDNGHNLKB3 = Singleton<MHJIIPMGNOD>.Instance.EBHGMHPHHAE(GLMHFKJLMDP, out JFDBEBMJNEE);
			AFNLIALJFKH dataById3 = LKPKEOCIFAI.DKDJNIMAIJM.GetDataById(nJEDNGHNLKB3.LPPNHNIELOA);
			return dataById2.JPMFEGCIKGD.Contains(dataById3.PAPJDGEPNMB);
		}
		case HJIDLMLOJGF.WeaponBullet:
		{
			if (oIJFLKHENML == null || oIJFLKHENML.PAPJDGEPNMB != 307)
			{
				return false;
			}
			NJEDNGHNLKB nJEDNGHNLKB2 = Singleton<MHJIIPMGNOD>.Instance.EBHGMHPHHAE(GLMHFKJLMDP, out JFDBEBMJNEE);
			uint num2 = LKPKEOCIFAI.DKDJNIMAIJM.GetDataById(nJEDNGHNLKB2.LPPNHNIELOA).AJGGBAGJJCI;
			return LKPKEOCIFAI.DDDOJDMMGOJ.GetDataById(OIAPNLFMIFI.LPPNHNIELOA).PAPJDGEPNMB == num2;
		}
		case HJIDLMLOJGF.ExclusiveWeapon:
		{
			if (oIJFLKHENML == null || oIJFLKHENML.PAPJDGEPNMB != 318)
			{
				return false;
			}
			NJEDNGHNLKB nJEDNGHNLKB = Singleton<MHJIIPMGNOD>.Instance.EBHGMHPHHAE(GLMHFKJLMDP, out JFDBEBMJNEE);
			if (nJEDNGHNLKB == null)
			{
				return false;
			}
			int num = MHJIIPMGNOD.LBGHGBKNGLC(OIAPNLFMIFI.LPPNHNIELOA, nJEDNGHNLKB.LPPNHNIELOA);
			if (num < 0)
			{
				return false;
			}
			if (!MHJIIPMGNOD.LMPKJCMNIEN(nJEDNGHNLKB.LPPNHNIELOA, num, out var _))
			{
				return false;
			}
			return true;
		}
		default:
			return false;
		}
	}

	public static bool GFAPNOCPECO(RectTransform ACCGGGPIHAM, RectTransform FMDHHEJLPML)
	{
		Rect rect = DBKLABHHJNF(ACCGGGPIHAM);
		Rect other = DBKLABHHJNF(FMDHHEJLPML);
		return rect.Overlaps(other);
	}

	public OMNKJEGBDFA()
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

	private static void NCAEIADJEFA(KDICHLANMMG JIFMALDDMLP)
	{
		if (JIFMALDDMLP != null && (JIFMALDDMLP.KMGKMBGJOCK == HJIDLMLOJGF.Bag || JIFMALDDMLP.KMGKMBGJOCK == HJIDLMLOJGF.Safe || JIFMALDDMLP.KMGKMBGJOCK == HJIDLMLOJGF.Equip || JIFMALDDMLP.KMGKMBGJOCK == HJIDLMLOJGF.ExclusiveWeapon || JIFMALDDMLP.KMGKMBGJOCK == HJIDLMLOJGF.AttachmentRepo))
		{
			(Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL() as BMPCFFFHKGM)?.AAENMDDOBLK(JIFMALDDMLP.FEGHKMHMHPE);
		}
	}

	public static uint CCCLICEHGAC(uint GLMHFKJLMDP, NJEDNGHNLKB OIAPNLFMIFI)
	{
		int num = OIAPNLFMIFI.DGCLFFFHGPI().PAPJDGEPNMB;
		NJEDNGHNLKB nJEDNGHNLKB = Singleton<MHJIIPMGNOD>.Instance.EBHGMHPHHAE(GLMHFKJLMDP, out var _);
		switch (num)
		{
		case 306:
			if (nJEDNGHNLKB == null)
			{
				return 2002007u;
			}
			return 2002058u;
		case 318:
		{
			if (nJEDNGHNLKB == null)
			{
				return 2012006u;
			}
			int num2 = MHJIIPMGNOD.LBGHGBKNGLC(OIAPNLFMIFI.LPPNHNIELOA, nJEDNGHNLKB.LPPNHNIELOA);
			if (num2 < 0)
			{
				return 2012006u;
			}
			if (!MHJIIPMGNOD.LMPKJCMNIEN(nJEDNGHNLKB.LPPNHNIELOA, num2, out var _))
			{
				return 2028049u;
			}
			return 0u;
		}
		default:
			return 2002007u;
		}
	}

	public static void CHELGOBCGEP()
	{
		if (!(Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL() is BMPCFFFHKGM))
		{
			NALLHCNOMFC = null;
			return;
		}
		if (NALLHCNOMFC != null)
		{
			CPHPPGBKEKE += Time.deltaTime;
			if (CPHPPGBKEKE > 0.25f)
			{
				if (!NALLHCNOMFC.MDHEGGPINOH().FEGHKMHMHPE.ACICCCDGLIF())
				{
					MCNIPAJHLGL = NALLHCNOMFC.MDHEGGPINOH();
					NCAEIADJEFA(MCNIPAJHLGL);
					Singleton<MessageSystemEx>.Instance.SendMessage(43002u, null);
					ANKHKMGHHOB.BNDMOMPFKNB(MCNIPAJHLGL.FEGHKMHMHPE.LPPNHNIELOA);
				}
				ANKHKMGHHOB.ONCMPCMKHKE();
				NALLHCNOMFC = null;
			}
			else
			{
				Vector2 vector = Vector2.zero;
				if (Input.touchCount > 0)
				{
					Touch touch = Input.GetTouch(0);
					if (touch.phase == TouchPhase.Moved)
					{
						vector = touch.deltaPosition;
						OGHODKECGNL += touch.deltaPosition.magnitude;
					}
					if (OGHODKECGNL <= 6f)
					{
						vector = Vector2.zero;
					}
				}
				else
				{
					vector = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));
				}
				if (vector.magnitude > 0f)
				{
					if (!IHODFFPEPLG && Mathf.Abs(vector.x) < Mathf.Abs(vector.y))
					{
						NALLHCNOMFC = null;
						DPGGMDJGCNH.NGNBONFJDOP.AAEBMKKMFAG();
						CBCLKFGOEII.BFKCFDMPDIA.AAEBMKKMFAG();
					}
					else
					{
						if (!NALLHCNOMFC.MDHEGGPINOH().FEGHKMHMHPE.ACICCCDGLIF())
						{
							MCNIPAJHLGL = NALLHCNOMFC.MDHEGGPINOH();
							NCAEIADJEFA(MCNIPAJHLGL);
							Singleton<MessageSystemEx>.Instance.SendMessage(43002u, null);
							ANKHKMGHHOB.BNDMOMPFKNB(MCNIPAJHLGL.FEGHKMHMHPE.LPPNHNIELOA);
						}
						ANKHKMGHHOB.ONCMPCMKHKE();
						NALLHCNOMFC = null;
					}
				}
			}
		}
		if (Input.GetMouseButtonUp(0))
		{
			BMPCFFFHKGM.CFNBIAMEIEB = true;
			NALLHCNOMFC = null;
			if (MCNIPAJHLGL != null)
			{
				if (LAHPNPALPDP != null)
				{
					LAHPNPALPDP.LENOGEGJKPG(MCNIPAJHLGL);
				}
				else if (PLIBONANGDE == null || !PLIBONANGDE.OPBHIEDJIBB(MCNIPAJHLGL))
				{
					ANKHKMGHHOB.ILNFJEDMEOL(MCNIPAJHLGL.FEGHKMHMHPE.LPPNHNIELOA);
					CKCFMAAMCKC.CNPOILEOFHF.Add(new CKCFMAAMCKC.KGMDDFGJPPG
					{
						KMGKMBGJOCK = MCNIPAJHLGL.KMGKMBGJOCK,
						MFKPKHGPOCK = MCNIPAJHLGL.MFKPKHGPOCK
					});
					Singleton<MessageSystemEx>.Instance.SendMessage(43012u, null);
					CKCFMAAMCKC.CNPOILEOFHF.Clear();
				}
				PLIBONANGDE = null;
				MCNIPAJHLGL = null;
				Singleton<MessageSystemEx>.Instance.SendMessage(43002u, null);
			}
			BMPCFFFHKGM.CFNBIAMEIEB = false;
		}
		LAHPNPALPDP = null;
	}

	public static void BEFDCFIFKJE(INCBEOJPKHJ OIAPNLFMIFI)
	{
		if (!IKMKPKJLMMA && Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL() is BMPCFFFHKGM)
		{
			NALLHCNOMFC = OIAPNLFMIFI;
			CPHPPGBKEKE = 0f;
			OGHODKECGNL = 0f;
			ANKHKMGHHOB.LMDHJMPJMGJ();
			Singleton<MessageSystemEx>.Instance.SendMessage(43001u, null);
		}
	}

	public static bool AGFKKOCPICG(uint IJLBMBEALKE, ANKHKMGHHOB.HAMFMEHIKFN OJDPCMGKCLK)
	{
		PGDANDABBOE CS_0024_003C_003E8__locals13 = new PGDANDABBOE();
		CS_0024_003C_003E8__locals13.fastIndex = IJLBMBEALKE;
		if (OJDPCMGKCLK == null || OJDPCMGKCLK.ICEEOKIEEPA == null)
		{
			return false;
		}
		HJIDLMLOJGF bLPHELPGJIA = OJDPCMGKCLK.BLPHELPGJIA;
		CS_0024_003C_003E8__locals13.item = OJDPCMGKCLK.ICEEOKIEEPA;
		ANKHKMGHHOB.MLBDIJOEAFN(CS_0024_003C_003E8__locals13.item.LPPNHNIELOA);
		if (bLPHELPGJIA == HJIDLMLOJGF.Bag)
		{
			Singleton<MHJIIPMGNOD>.Instance.CKADFGECACF((uint)OJDPCMGKCLK.FNABKCDNAAD, bLPHELPGJIA, CS_0024_003C_003E8__locals13.fastIndex, HJIDLMLOJGF.Fast, 0u, 0u, JEDOIGONCGL(), 0uL, 0uL);
			FMFFKNCGGLH(CS_0024_003C_003E8__locals13.item, KPMCDAFHDMH: false);
			return true;
		}
		if (!Singleton<MHJIIPMGNOD>.Instance.KHJMCCNEHPD(HJIDLMLOJGF.Bag, 1))
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2002046));
			return false;
		}
		CS_0024_003C_003E8__locals13.bagIndex = 0;
		CS_0024_003C_003E8__locals13.bagIndex = Singleton<MHJIIPMGNOD>.Instance.CFCAHOGICMM(CS_0024_003C_003E8__locals13.item, (uint)OJDPCMGKCLK.FNABKCDNAAD, bLPHELPGJIA, HJIDLMLOJGF.Bag, HBGEGBEDIFP: true, (int ret) =>
		{
			if (ret != -1000001)
			{
				NOOKOPFNHOD = false;
			}
			else
			{
				Singleton<MHJIIPMGNOD>.Instance.CKADFGECACF((uint)CS_0024_003C_003E8__locals13.bagIndex, HJIDLMLOJGF.Bag, CS_0024_003C_003E8__locals13.fastIndex, HJIDLMLOJGF.Fast, 0u, 0u, JEDOIGONCGL(), 0uL, 0uL);
				FMFFKNCGGLH(CS_0024_003C_003E8__locals13.item, KPMCDAFHDMH: false);
			}
		}, 0uL, FACMABGMPMI: false);
		if (CS_0024_003C_003E8__locals13.bagIndex >= 0)
		{
			NOOKOPFNHOD = true;
		}
		return CS_0024_003C_003E8__locals13.bagIndex >= 0;
	}

	public static void ABJPPMHNAEH(int OCKPJEHHLHC, uint PNNMKIICJPD)
	{
		if (OCKPJEHHLHC < 0 || PNNMKIICJPD == 0)
		{
			return;
		}
		CMEANPILAEG dataById = LKPKEOCIFAI.AAADHKPKHFM.GetDataById(PNNMKIICJPD, ignoreEmpty: true);
		if (dataById != null && dataById.JFICBJBHEIC != 0 && !Singleton<MHJIIPMGNOD>.Instance.FPGCLNKFNBB.Contains(PNNMKIICJPD))
		{
			List<int> list = Singleton<MHJIIPMGNOD>.Instance.CHOBOKFPGMJ(HJIDLMLOJGF.Fast, 1);
			if (list != null && list.Count != 0)
			{
				Singleton<MHJIIPMGNOD>.Instance.CKADFGECACF((uint)OCKPJEHHLHC, HJIDLMLOJGF.Bag, (uint)list.get_Item(0), HJIDLMLOJGF.Fast, 0u, 0u, null, 0uL, 0uL);
			}
		}
	}

	public static FPMEMJGMAJF JEDOIGONCGL()
	{
		NOOKOPFNHOD = true;
		return (int ret) =>
		{
			NOOKOPFNHOD = false;
		};
	}

	public static void FMFFKNCGGLH(NJEDNGHNLKB OIAPNLFMIFI, bool KPMCDAFHDMH)
	{
		PDOCNHDPILG.DBMKKEFBMDF(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(KPMCDAFHDMH ? 2002062 : 2002061), OIAPNLFMIFI.DGCLFFFHGPI().LOFOELMBDBM.EFBNCCHMFCE));
	}

	public static void NKJMJDLDEKP(bool FMDHHEJLPML)
	{
		DBFOLCPHKGI.Clear();
		IKMKPKJLMMA = FMDHHEJLPML;
		Singleton<MessageSystemEx>.Instance.SendMessage(43004u, null);
	}

	public static bool APBILCPJAII(NJEDNGHNLKB OIAPNLFMIFI, HJIDLMLOJGF KMGKMBGJOCK, int MFKPKHGPOCK, uint GLMHFKJLMDP = 0u)
	{
		OIJFLKHENML oIJFLKHENML = OIAPNLFMIFI.DGCLFFFHGPI();
		OIAPNLFMIFI.BBNIHFNPDFO();
		bool flag = PLDFIPDGECC(OIAPNLFMIFI, KMGKMBGJOCK, GLMHFKJLMDP);
		switch (KMGKMBGJOCK)
		{
		case HJIDLMLOJGF.Equip:
			if (oIJFLKHENML.PAPJDGEPNMB == 305)
			{
				KNAOGKHFFAI dataById3 = LKPKEOCIFAI.OHNOJKDECAP.GetDataById(OIAPNLFMIFI.LPPNHNIELOA, ignoreEmpty: true);
				if (flag && dataById3 != null)
				{
					return MFKPKHGPOCK + 1 == dataById3.PAPJDGEPNMB;
				}
				return false;
			}
			if (oIJFLKHENML.PAPJDGEPNMB == 316)
			{
				PIFPDLFAIHL dataById4 = LKPKEOCIFAI.AIJEAGOAKEF.GetDataById(OIAPNLFMIFI.LPPNHNIELOA, ignoreEmpty: true);
				if (flag)
				{
					return MFKPKHGPOCK + 1 == dataById4.PAPJDGEPNMB;
				}
				return false;
			}
			return false;
		case HJIDLMLOJGF.WeaponMod:
		{
			if (oIJFLKHENML == null || oIJFLKHENML.PAPJDGEPNMB != 306)
			{
				return false;
			}
			IJJCGHOAMOD dataById = LKPKEOCIFAI.KFODGFEEHBF.GetDataById(OIAPNLFMIFI.LPPNHNIELOA);
			CEOHFCPIPCK dataById2 = LKPKEOCIFAI.HPIIFCLODME.GetDataById(dataById.PAPJDGEPNMB);
			if (flag)
			{
				return int.Parse(dataById2.HMAMJFBDMBD) - 1 == MFKPKHGPOCK;
			}
			return false;
		}
		case HJIDLMLOJGF.ExclusiveWeapon:
		{
			int num = MHJIIPMGNOD.MMFFBDCCLGP(OIAPNLFMIFI.LPPNHNIELOA);
			if (flag)
			{
				return num == MFKPKHGPOCK;
			}
			return false;
		}
		case HJIDLMLOJGF.Season:
			if (flag && MFKPKHGPOCK >= 0)
			{
				return MFKPKHGPOCK < Singleton<MHJIIPMGNOD>.Instance.CMDEEDLMOKE.Count;
			}
			return false;
		default:
			return flag;
		}
	}

	public static Rect DBKLABHHJNF(RectTransform AJCPPGBMDJO)
	{
		Vector3[] array = new Vector3[4];
		AJCPPGBMDJO.GetWorldCorners(array);
		float width = array[2].x - array[0].x;
		float height = array[2].y - array[0].y;
		return new Rect(array[0].x, array[0].y, width, height);
	}
}
