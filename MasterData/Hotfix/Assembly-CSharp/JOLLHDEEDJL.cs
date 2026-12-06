using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Sirenix.Utilities;
using UnityEngine;

public class JOLLHDEEDJL : Singleton<JOLLHDEEDJL>
{
	[Serializable]
	public class UintListWrapper
	{
		public List<uint> items;

		public UintListWrapper()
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

	[Serializable]
	public struct SelfPicCutData
	{
		public uint PicId;

		public Vector4 HorizonCut;

		public Vector4 VerticalCut;
	}

	public enum PPHKJMLHDLA
	{
		SelectSelfie = 1,
		EditorSelfie
	}

	public readonly Dictionary<(uint, uint), Vector4> BHNNJANKGHD = new Dictionary<(uint, uint), Vector4>();

	public readonly Dictionary<(uint, uint), Vector4> ECBKJNFJDFH = new Dictionary<(uint, uint), Vector4>();

	public readonly Dictionary<uint, HashSet<uint>> FMLODFDLIAK = new Dictionary<uint, HashSet<uint>>();

	public readonly Dictionary<uint, HashSet<uint>> CCCGOLDJADA = new Dictionary<uint, HashSet<uint>>();

	public readonly HashSet<uint> LNAGLCJJCPB = new HashSet<uint>();

	private readonly HashSet<uint> NCGOMOCOGEB = new HashSet<uint>();

	private readonly HashSet<uint> IANFHDCOIPL = new HashSet<uint>();

	private const float KLCJOKDHNHH = 1000f;

	private const float CJMMPIPOBPE = 888f;

	private const float FLGFBHOFMAJ = 500f;

	private const float NGNLEHCBINC = 1.7777778f;

	private const float FADPKFJEGLM = 0.5625f;

	private const string APKMLGBCNLE = "selfPicList";

	private List<uint> HBKDOMNJDHF = new List<uint>();

	private readonly Dictionary<uint, List<uint>> PNJBDCJKIHE = new Dictionary<uint, List<uint>>();

	private bool IDFNBEPAHNF;

	private const string KDOPAGHLKBA = "SelfPicCut";

	private List<uint> AJMFHJBHGNK = new List<uint>();

	private void PHLNHLNHMHB(uint IOFIAEPHKGL, PPHKJMLHDLA KKNELHKFBPJ)
	{
		switch (KKNELHKFBPJ)
		{
		case PPHKJMLHDLA.SelectSelfie:
		{
			List<uint> list = LNJEFOCOGOC(IOFIAEPHKGL);
			HashSet<uint> hashSet = CCCGOLDJADA.get_Item(IOFIAEPHKGL);
			EOKLDPGJBKO sender = new EOKLDPGJBKO
			{
				OMBDIJEFBBF = (uint)KKNELHKFBPJ,
				GIEOKKIGDDP = list,
				LHBNKEDANCH = hashSet.ToList(),
				IHBPNBFPAJO = (uint)hashSet.Count,
				MCMMMOCJECI = (uint)list.Count
			};
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.lobby_selfie_edit_log, sender, null);
			break;
		}
		case PPHKJMLHDLA.EditorSelfie:
		{
			EOKLDPGJBKO sender = new EOKLDPGJBKO
			{
				OMBDIJEFBBF = (uint)KKNELHKFBPJ,
				GIEOKKIGDDP = AJMFHJBHGNK,
				LHBNKEDANCH = AJMFHJBHGNK
			};
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.lobby_selfie_edit_log, sender, null);
			break;
		}
		}
	}

	public Vector4 MMCKJEIBPAO(uint ILBGHLHDPAO, bool CPBPMHOFGBB, bool OAKEPMDGNAJ)
	{
		if (CPBPMHOFGBB)
		{
			float num = (INFFGIHJAJH(OAKEPMDGNAJ) - 888.8889f) / 2f;
			return new Vector4(num, 0f, INFFGIHJAJH(OAKEPMDGNAJ) - num, 500f);
		}
		int num2 = MBNBHMPLEOG(ILBGHLHDPAO);
		float num3 = (INFFGIHJAJH(OAKEPMDGNAJ) - 281.25f) / 2f + (float)num2;
		return new Vector4(num3, 0f, num3 + 281.25f, 500f);
	}

	public Vector4 EHEJBBIMHHP(uint IOFIAEPHKGL, uint ILBGHLHDPAO, bool CPBPMHOFGBB, bool OAKEPMDGNAJ)
	{
		Vector4 value2;
		if (CPBPMHOFGBB)
		{
			if (BHNNJANKGHD.TryGetValue((IOFIAEPHKGL, ILBGHLHDPAO), out var value))
			{
				if (!ADLJEJDGBII(value))
				{
					return value;
				}
				return MMCKJEIBPAO(ILBGHLHDPAO, CPBPMHOFGBB, OAKEPMDGNAJ);
			}
		}
		else if (ECBKJNFJDFH.TryGetValue((IOFIAEPHKGL, ILBGHLHDPAO), out value2))
		{
			if (!ADLJEJDGBII(value2))
			{
				return value2;
			}
			return MMCKJEIBPAO(ILBGHLHDPAO, CPBPMHOFGBB, OAKEPMDGNAJ);
		}
		return MMCKJEIBPAO(ILBGHLHDPAO, CPBPMHOFGBB, OAKEPMDGNAJ);
	}

	private void KGBIAEPIBEC(KICKKGFIOOB IHIJNGMLPPK)
	{
		uint item = IHIJNGMLPPK.FEKLIJBAEAJ;
		NMPKCMAOBJO(IHIJNGMLPPK.EDMJDJNPBIL, out var ACCGGGPIHAM, out var FMDHHEJLPML, out var EPCMFJADIGC, out var GLMFLEDLPEK);
		if (IHIJNGMLPPK.LNJNEDCEIMG)
		{
			ECBKJNFJDFH.set_Item((item, IHIJNGMLPPK.IKLMPILBICA), new Vector4((int)ACCGGGPIHAM, (int)FMDHHEJLPML, (int)EPCMFJADIGC, (int)GLMFLEDLPEK));
		}
		else
		{
			BHNNJANKGHD.set_Item((item, IHIJNGMLPPK.IKLMPILBICA), new Vector4((int)ACCGGGPIHAM, (int)FMDHHEJLPML, (int)EPCMFJADIGC, (int)GLMFLEDLPEK));
		}
	}

	private void PICLDIMAIGL(PDFAJBLGJBP IHIJNGMLPPK)
	{
		uint key = IHIJNGMLPPK.FEKLIJBAEAJ;
		FMLODFDLIAK.get_Item(key).AddRange(IHIJNGMLPPK.AKAJAJADOPP);
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnLobbyPhotoWallRefresh, null, null);
	}

	public bool ELHOLCEDKCM(uint IOFIAEPHKGL, uint IHCHOJFOAAJ, bool OAKEPMDGNAJ)
	{
		if (BHNNJANKGHD.TryGetValue((IOFIAEPHKGL, IHCHOJFOAAJ), out var value))
		{
			if (Math.Abs((value.x + value.z) / 2f - INFFGIHJAJH(OAKEPMDGNAJ) / 2f) > 1f || Math.Abs((value.w + value.y) / 2f - 250f) > 1f)
			{
				return true;
			}
			if (888.8889f - (value.z - value.x) > 1f || 500f - (value.w - value.y) > 1f)
			{
				return true;
			}
		}
		if (ECBKJNFJDFH.TryGetValue((IOFIAEPHKGL, IHCHOJFOAAJ), out var value2))
		{
			int num = MBNBHMPLEOG(IHCHOJFOAAJ);
			if (Math.Abs((value2.x + value2.z) / 2f - INFFGIHJAJH(OAKEPMDGNAJ) / 2f - (float)num) > 1f || Math.Abs((value2.w + value2.y) / 2f - 250f) > 1f)
			{
				return true;
			}
		}
		return false;
	}

	public List<uint> IDKHPJJGNED()
	{
		List<uint> list = Singleton<MCNEIJBDNHP>.Instance.GMMECOLNADP();
		for (int i = 0; i < list.Count; i++)
		{
			list.get_Item(i) += 10000u;
		}
		return list;
	}

	public void HIEEPMPIBJD()
	{
		PNJBDCJKIHE.Clear();
		BHNNJANKGHD.Clear();
		ECBKJNFJDFH.Clear();
		FMLODFDLIAK.Clear();
		CCCGOLDJADA.Clear();
		NCGOMOCOGEB.Clear();
		IANFHDCOIPL.Clear();
	}

	private int MBNBHMPLEOG(uint ILBGHLHDPAO)
	{
		return LKPKEOCIFAI.CGBMHPKFHMB.GetDataById(ILBGHLHDPAO, ignoreEmpty: true)?.IKIAINLGHPE ?? 0;
	}

	private static SelfPicCutData OBPDMIFCHED(uint IOFIAEPHKGL, uint IHCHOJFOAAJ)
	{
		string mDODOCLDJJO = IOFIAEPHKGL + "SelfPicCut" + IHCHOJFOAAJ;
		if (PGCDLFJOLEL.DJBIKILEOPP(mDODOCLDJJO))
		{
			return JsonUtility.FromJson<SelfPicCutData>(PGCDLFJOLEL.IEHPKLPNECJ(mDODOCLDJJO));
		}
		return default;
	}

	public void NOGBPBPDGID()
	{
		List<uint> list = IDKHPJJGNED();
		foreach (KeyValuePair<uint, HashSet<uint>> cCCGOLDJADum in CCCGOLDJADA)
		{
			List<uint> list2 = cCCGOLDJADum.Value.ToList();
			uint key = cCCGOLDJADum.Key;
			foreach (uint item in list2)
			{
				if (!list.Contains(item))
				{
					cCCGOLDJADum.Value.Remove(item);
					BHNNJANKGHD.Remove((key, item));
					BHNNJANKGHD.Remove((key, item));
				}
			}
			CDMBFCCAMOH(key);
		}
		IANFHDCOIPL.Clear();
		IANFHDCOIPL.AddRange(list);
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnLobbyPhotoWallRefresh, null, null);
	}

	public void BFJAKONBGBD(uint IOFIAEPHKGL, bool OAKEPMDGNAJ)
	{
		if (OAKEPMDGNAJ)
		{
			CCCGOLDJADA.get_Item(IOFIAEPHKGL).Clear();
		}
		else
		{
			FMLODFDLIAK.get_Item(IOFIAEPHKGL).Clear();
		}
	}

	public void CFCIJOKMBJP(uint BBMLEEDFKOI, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		LHEAPBGMKMD lHEAPBGMKMD = new LHEAPBGMKMD();
		lHEAPBGMKMD.FEKLIJBAEAJ = BBMLEEDFKOI;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(lHEAPBGMKMD, JJKNCOLEFOO);
	}

	public bool JKCKOJMEAHE(uint IOFIAEPHKGL, uint IHCHOJFOAAJ, bool OAKEPMDGNAJ)
	{
		if (!OAKEPMDGNAJ)
		{
			return FMLODFDLIAK.get_Item(IOFIAEPHKGL).Contains(IHCHOJFOAAJ);
		}
		return CCCGOLDJADA.get_Item(IOFIAEPHKGL).Contains(IHCHOJFOAAJ);
	}

	public void BPFCJBLCBBN(uint IOFIAEPHKGL, uint JPLMBIDLJPA, bool CPBPMHOFGBB, Vector4 FEHOCNAHJDJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (!IDFNBEPAHNF)
		{
			IDFNBEPAHNF = true;
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object BPHHALPPCME) =>
			{
				IDFNBEPAHNF = false;
			});
			ADNCFHJJHKO aDNCFHJJHKO = new ADNCFHJJHKO();
			aDNCFHJJHKO.IKLMPILBICA = JPLMBIDLJPA;
			aDNCFHJJHKO.FEKLIJBAEAJ = IOFIAEPHKGL;
			aDNCFHJJHKO.EDMJDJNPBIL = DHKPIEEDPCJ((ushort)FEHOCNAHJDJ.x, (ushort)FEHOCNAHJDJ.y, (ushort)FEHOCNAHJDJ.z, (ushort)FEHOCNAHJDJ.w);
			aDNCFHJJHKO.LNJNEDCEIMG = !CPBPMHOFGBB;
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(aDNCFHJJHKO, JJKNCOLEFOO);
		}
	}

	public void PMFFNBGBNJG(uint IOFIAEPHKGL, bool OAKEPMDGNAJ)
	{
		uint num = LKPKEOCIFAI.IHMIGPPBMCB.DIJHDBOLNDF;
		if (OAKEPMDGNAJ)
		{
			foreach (uint item in IDKHPJJGNED())
			{
				if (CCCGOLDJADA.get_Item(IOFIAEPHKGL).Count + FMLODFDLIAK.get_Item(IOFIAEPHKGL).Count == num)
				{
					break;
				}
				CCCGOLDJADA.get_Item(IOFIAEPHKGL).Add(item);
			}
			return;
		}
		foreach (uint item2 in NCGOMOCOGEB)
		{
			if (CCCGOLDJADA.get_Item(IOFIAEPHKGL).Count + FMLODFDLIAK.get_Item(IOFIAEPHKGL).Count == num)
			{
				break;
			}
			FMLODFDLIAK.get_Item(IOFIAEPHKGL).Add(item2);
		}
	}

	private bool ADLJEJDGBII(Vector4 NLCDGLMIDNF)
	{
		if (NLCDGLMIDNF.x == 0f && NLCDGLMIDNF.y == 0f && NLCDGLMIDNF.z == 0f)
		{
			return NLCDGLMIDNF.w == 0f;
		}
		return false;
	}

	public bool LDHBHGLPMFE(uint IOFIAEPHKGL, uint IHCHOJFOAAJ, bool OAKEPMDGNAJ)
	{
		uint num = LKPKEOCIFAI.IHMIGPPBMCB.DIJHDBOLNDF;
		if (FMLODFDLIAK.get_Item(IOFIAEPHKGL).Contains(IHCHOJFOAAJ) || CCCGOLDJADA.get_Item(IOFIAEPHKGL).Contains(IHCHOJFOAAJ) || FMLODFDLIAK.get_Item(IOFIAEPHKGL).Count + CCCGOLDJADA.get_Item(IOFIAEPHKGL).Count >= num)
		{
			return false;
		}
		if (OAKEPMDGNAJ)
		{
			CCCGOLDJADA.get_Item(IOFIAEPHKGL).Add(IHCHOJFOAAJ);
		}
		else
		{
			FMLODFDLIAK.get_Item(IOFIAEPHKGL).Add(IHCHOJFOAAJ);
		}
		return true;
	}

	public void JNIALFBLEHI(uint IOFIAEPHKGL, uint IHCHOJFOAAJ, bool OAKEPMDGNAJ)
	{
		if (OAKEPMDGNAJ)
		{
			CCCGOLDJADA.get_Item(IOFIAEPHKGL).Remove(IHCHOJFOAAJ);
		}
		else
		{
			FMLODFDLIAK.get_Item(IOFIAEPHKGL).Remove(IHCHOJFOAAJ);
		}
	}

	public bool ELHOLCEDKCM(uint IHCHOJFOAAJ, bool OAKEPMDGNAJ)
	{
		foreach (DFAMFLNIKOJ item in LKPKEOCIFAI.GIEJBFOJPGA.GetList())
		{
			if (ELHOLCEDKCM(item.BBMLEEDFKOI, IHCHOJFOAAJ, OAKEPMDGNAJ))
			{
				return true;
			}
		}
		return false;
	}

	private void KHJNFKHFONN(HCNJPEIPMGA IHIJNGMLPPK)
	{
		NCGOMOCOGEB.Clear();
		IANFHDCOIPL.Clear();
		IANFHDCOIPL.AddRange(IDKHPJJGNED());
		foreach (uint item in LKPKEOCIFAI.JBDODGGDMAE.GetDataById(1L).BJHIGAPDGBP)
		{
			if (Singleton<AccountNetCmdHandler>.Instance.CFDEADGEOLG(item))
			{
				NCGOMOCOGEB.Add(item);
			}
		}
		uint num = IHIJNGMLPPK.FEKLIJBAEAJ;
		if (!FMLODFDLIAK.TryGetValue(num, out var value))
		{
			value = new HashSet<uint>();
			FMLODFDLIAK.Add(num, value);
		}
		if (!CCCGOLDJADA.TryGetValue(num, out var value2))
		{
			value2 = new HashSet<uint>();
			CCCGOLDJADA.Add(num, value2);
		}
		value.Clear();
		value2.Clear();
		value.AddRange(IHIJNGMLPPK.AKAJAJADOPP);
		value2.AddRange(LNJEFOCOGOC(num));
		foreach (KeyValuePair<uint, HKMBKIBFCCF> item2 in IHIJNGMLPPK.FFJKLEIAECN)
		{
			NMPKCMAOBJO(item2.Value.CHFJPDJNOMC, out var ACCGGGPIHAM, out var FMDHHEJLPML, out var EPCMFJADIGC, out var GLMFLEDLPEK);
			NMPKCMAOBJO(item2.Value.MKAOHNMNKNB, out var ACCGGGPIHAM2, out var FMDHHEJLPML2, out var EPCMFJADIGC2, out var GLMFLEDLPEK2);
			if (EPCMFJADIGC != 0 || GLMFLEDLPEK != 0)
			{
				BHNNJANKGHD.set_Item((num, item2.Key), new Vector4((int)ACCGGGPIHAM, (int)FMDHHEJLPML, (int)EPCMFJADIGC, (int)GLMFLEDLPEK));
			}
			if (EPCMFJADIGC2 != 0 || GLMFLEDLPEK2 != 0)
			{
				ECBKJNFJDFH.set_Item((num, item2.Key), new Vector4((int)ACCGGGPIHAM2, (int)FMDHHEJLPML2, (int)EPCMFJADIGC2, (int)GLMFLEDLPEK2));
			}
		}
		foreach (uint item3 in IDKHPJJGNED())
		{
			SelfPicCutData selfPicCutData = OBPDMIFCHED(num, item3);
			if (selfPicCutData.PicId != 0)
			{
				BHNNJANKGHD.set_Item((num, item3), selfPicCutData.HorizonCut);
				ECBKJNFJDFH.set_Item((num, item3), selfPicCutData.VerticalCut);
			}
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnLobbyPhotoWallRefresh, null, null);
	}

	[CompilerGenerated]
	private void LOCKFHBBNNN(object BPHHALPPCME)
	{
		IDFNBEPAHNF = false;
	}

	private static ulong DHKPIEEDPCJ(ushort ACCGGGPIHAM, ushort FMDHHEJLPML, ushort EPCMFJADIGC, ushort GLMFLEDLPEK)
	{
		return ((ulong)GLMFLEDLPEK << 48) | ((ulong)EPCMFJADIGC << 32) | ((ulong)FMDHHEJLPML << 16) | ACCGGGPIHAM;
	}

	public void MGGIIGMGAAE()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<HCNJPEIPMGA>(AFKDMDMGOAJ.MsgScGetLobbyPhotoCut, KHJNFKHFONN);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<KICKKGFIOOB>(AFKDMDMGOAJ.MsgScSetLobbyPhotoCut, KGBIAEPIBEC);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<PDFAJBLGJBP>(AFKDMDMGOAJ.MsgScLobbyChoosePhoto, PICLDIMAIGL);
	}

	private static void NMPKCMAOBJO(ulong IMBDBDFDNLH, out ushort ACCGGGPIHAM, out ushort FMDHHEJLPML, out ushort EPCMFJADIGC, out ushort GLMFLEDLPEK)
	{
		ACCGGGPIHAM = (ushort)(IMBDBDFDNLH & 0xFFFF);
		FMDHHEJLPML = (ushort)((IMBDBDFDNLH >> 16) & 0xFFFF);
		EPCMFJADIGC = (ushort)((IMBDBDFDNLH >> 32) & 0xFFFF);
		GLMFLEDLPEK = (ushort)((IMBDBDFDNLH >> 48) & 0xFFFF);
	}

	public uint HEPNHCFCBKO(uint JJHIEGJDPCP)
	{
		if (JJHIEGJDPCP >= 10000)
		{
			JJHIEGJDPCP -= 10000;
		}
		return JJHIEGJDPCP;
	}

	public bool HOGPHLBEOEC(uint JPLMBIDLJPA)
	{
		return NCGOMOCOGEB.Contains(JPLMBIDLJPA);
	}

	public void KMBAKDKBDNL(uint IOFIAEPHKGL, uint ECLBIJECEJM, bool CPBPMHOFGBB, Vector4 NLCDGLMIDNF)
	{
		PHLNHLNHMHB(IOFIAEPHKGL, PPHKJMLHDLA.EditorSelfie);
		SelfPicCutData pCFGKOADPEE = OBPDMIFCHED(IOFIAEPHKGL, ECLBIJECEJM);
		if (!CPBPMHOFGBB)
		{
			ECBKJNFJDFH.set_Item((IOFIAEPHKGL, ECLBIJECEJM), NLCDGLMIDNF);
			pCFGKOADPEE.VerticalCut = NLCDGLMIDNF;
		}
		else
		{
			BHNNJANKGHD.set_Item((IOFIAEPHKGL, ECLBIJECEJM), NLCDGLMIDNF);
			pCFGKOADPEE.HorizonCut = NLCDGLMIDNF;
		}
		pCFGKOADPEE.PicId = ECLBIJECEJM;
		KKGHPAPNMOC(IOFIAEPHKGL, pCFGKOADPEE);
	}

	public void PEABDHCADEP(uint IOFIAEPHKGL, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		FEMCCMAPEEA fEMCCMAPEEA = new FEMCCMAPEEA();
		fEMCCMAPEEA.FEKLIJBAEAJ = IOFIAEPHKGL;
		fEMCCMAPEEA.AKAJAJADOPP.AddRange(FMLODFDLIAK.get_Item(IOFIAEPHKGL));
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(fEMCCMAPEEA, JJKNCOLEFOO);
		CDMBFCCAMOH(IOFIAEPHKGL);
		if (!PNJBDCJKIHE.TryGetValue(IOFIAEPHKGL, out var value))
		{
			value = new List<uint>();
			PNJBDCJKIHE.set_Item(IOFIAEPHKGL, value);
		}
		value.Clear();
		value.AddRange(FMLODFDLIAK.get_Item(IOFIAEPHKGL));
		value.AddRange(CCCGOLDJADA.get_Item(IOFIAEPHKGL));
	}

	private void CDMBFCCAMOH(uint IOFIAEPHKGL, bool LLKMGPMBNOH = true)
	{
		if (LLKMGPMBNOH)
		{
			PHLNHLNHMHB(IOFIAEPHKGL, PPHKJMLHDLA.SelectSelfie);
		}
		if (CCCGOLDJADA.TryGetValue(IOFIAEPHKGL, out var value))
		{
			UintListWrapper obj = new UintListWrapper
			{
				items = value.ToList()
			};
			PGCDLFJOLEL.IAJOODHADFC("selfPicList" + IOFIAEPHKGL, JsonUtility.ToJson(obj));
		}
	}

	public int AFHGMBNPNGK(uint IOFIAEPHKGL, bool OAKEPMDGNAJ)
	{
		if (!OAKEPMDGNAJ)
		{
			return FMLODFDLIAK.get_Item(IOFIAEPHKGL).Count;
		}
		return CCCGOLDJADA.get_Item(IOFIAEPHKGL).Count;
	}

	public bool CBBNJLPIBDF(uint JJHIEGJDPCP, Texture2D JMLCKEBNCOC, bool NAEIHCMFEEE)
	{
		if (JJHIEGJDPCP >= 10000)
		{
			JJHIEGJDPCP -= 10000;
		}
		if (!NAEIHCMFEEE)
		{
			return Singleton<MCNEIJBDNHP>.Instance.JGFHGGFIKPF(JJHIEGJDPCP, JMLCKEBNCOC);
		}
		return Singleton<MCNEIJBDNHP>.Instance.LMKCKMCFBPK(JJHIEGJDPCP, JMLCKEBNCOC);
	}

	public void ACEJALMOBNJ(uint FCPGFIFHLFO, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		LHEAPBGMKMD lHEAPBGMKMD = new LHEAPBGMKMD();
		foreach (DFAMFLNIKOJ item in LKPKEOCIFAI.GIEJBFOJPGA.GetList())
		{
			if (item.HGDCIDANMCL == FCPGFIFHLFO && Singleton<KCCEOAPFOEH>.Instance.FAKIDMEIPPK(FCPGFIFHLFO))
			{
				lHEAPBGMKMD.FEKLIJBAEAJ = item.BBMLEEDFKOI;
				Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(lHEAPBGMKMD, JJKNCOLEFOO);
			}
		}
	}

	private float INFFGIHJAJH(bool OAKEPMDGNAJ)
	{
		if (!OAKEPMDGNAJ)
		{
			return 1000f;
		}
		return 888f;
	}

	private List<uint> LNJEFOCOGOC(uint IOFIAEPHKGL)
	{
		if (PGCDLFJOLEL.DJBIKILEOPP("selfPicList" + IOFIAEPHKGL))
		{
			UintListWrapper uintListWrapper = JsonUtility.FromJson<UintListWrapper>(PGCDLFJOLEL.IEHPKLPNECJ("selfPicList" + IOFIAEPHKGL));
			if (uintListWrapper == null)
			{
				return new List<uint>();
			}
			for (int num = uintListWrapper.items.Count - 1; num >= 0; num--)
			{
				if (!IANFHDCOIPL.Contains(uintListWrapper.items.get_Item(num)))
				{
					uintListWrapper.items.RemoveAt(num);
				}
			}
			return uintListWrapper.items;
		}
		if (PGCDLFJOLEL.DJBIKILEOPP("selfPicList") && IOFIAEPHKGL == 1)
		{
			UintListWrapper uintListWrapper2 = JsonUtility.FromJson<UintListWrapper>(PGCDLFJOLEL.IEHPKLPNECJ("selfPicList"));
			if (uintListWrapper2 == null)
			{
				return new List<uint>();
			}
			PGCDLFJOLEL.JPCNGMNFEIE("selfPicList");
			if (!CCCGOLDJADA.TryGetValue(IOFIAEPHKGL, out var value))
			{
				value = new HashSet<uint>();
			}
			value.Clear();
			for (int num2 = uintListWrapper2.items.Count - 1; num2 >= 0; num2--)
			{
				if (!IANFHDCOIPL.Contains(uintListWrapper2.items.get_Item(num2)))
				{
					uintListWrapper2.items.RemoveAt(num2);
				}
			}
			value.AddRange(uintListWrapper2.items);
			CDMBFCCAMOH(IOFIAEPHKGL, LLKMGPMBNOH: false);
			return uintListWrapper2.items;
		}
		return new List<uint>();
	}

	public void IKFCEIBKCKJ(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		foreach (DFAMFLNIKOJ item in LKPKEOCIFAI.GIEJBFOJPGA.GetList())
		{
			LHEAPBGMKMD lHEAPBGMKMD = new LHEAPBGMKMD();
			if (Singleton<KCCEOAPFOEH>.Instance.FAKIDMEIPPK(item.HGDCIDANMCL))
			{
				lHEAPBGMKMD.FEKLIJBAEAJ = item.BBMLEEDFKOI;
				Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(lHEAPBGMKMD, JJKNCOLEFOO);
			}
		}
	}

	private void KKGHPAPNMOC(uint IOFIAEPHKGL, SelfPicCutData PCFGKOADPEE)
	{
		PGCDLFJOLEL.IAJOODHADFC(IOFIAEPHKGL + "SelfPicCut" + PCFGKOADPEE.PicId, JsonUtility.ToJson(PCFGKOADPEE));
	}

	public List<uint> NHOJJOEPLFF(uint IOFIAEPHKGL, int CCFNJIAIHMB)
	{
		List<uint> list = new List<uint>();
		HBKDOMNJDHF.Clear();
		HBKDOMNJDHF.AddRange(FMLODFDLIAK.get_Item(IOFIAEPHKGL));
		HBKDOMNJDHF.AddRange(CCCGOLDJADA.get_Item(IOFIAEPHKGL));
		if (!PNJBDCJKIHE.TryGetValue(IOFIAEPHKGL, out var value))
		{
			value = new List<uint>();
			PNJBDCJKIHE.set_Item(IOFIAEPHKGL, value);
		}
		if (PNJBDCJKIHE.get_Item(IOFIAEPHKGL).Count == 0)
		{
			value.AddRange(HBKDOMNJDHF);
		}
		if (HBKDOMNJDHF.Count <= CCFNJIAIHMB)
		{
			list.AddRange(HBKDOMNJDHF);
			return list;
		}
		for (int i = 0; i < CCFNJIAIHMB; i++)
		{
			int index = UnityEngine.Random.Range(0, value.Count);
			list.Add(value.get_Item(index));
			value.RemoveAt(index);
			if (value.Count != 0)
			{
				continue;
			}
			foreach (uint item in HBKDOMNJDHF)
			{
				if (!list.Contains(item))
				{
					value.Add(item);
				}
			}
			if (value.Count == 0)
			{
				value.AddRange(HBKDOMNJDHF);
			}
		}
		return list;
	}

	public void HBFKLBJCIFJ()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<HCNJPEIPMGA>(AFKDMDMGOAJ.MsgScGetLobbyPhotoCut, KHJNFKHFONN);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<KICKKGFIOOB>(AFKDMDMGOAJ.MsgScSetLobbyPhotoCut, KGBIAEPIBEC);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<PDFAJBLGJBP>(AFKDMDMGOAJ.MsgScLobbyChoosePhoto, PICLDIMAIGL);
	}
}
