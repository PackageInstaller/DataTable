using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EKKPLCCGKOG
{
	private readonly int PGEJJIDFIGH = Animator.StringToHash("Selected");

	private readonly int CFGEOMMLGCL = Animator.StringToHash("Bool");

	private const float GHDOLLHLLNN = 0.3f;

	private Action OMFBGKIILBF;

	private bool MNLCEFNHAPC = true;

	private bool OEDLBAHOGDB;

	private bool IDDJBBAKIBJ;

	private bool AMJDHNICCAB;

	private bool JJHHGJIBCGA;

	private ELCLECKEIGP.POPDFBCHMBE DPHKIJKNJMH;

	private uint ILEKFOPKPNK;

	private bool ILBHBELPGNP;

	private List<MOPGJFBBCPI> DIGPPDBPPJO = new List<MOPGJFBBCPI>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text ALECGJNLLNK;

	private GFButton FBCOKIFJJON;

	private GFButton NENOAFNDENM;

	private GFButton FCMNOBCFLKI;

	private ScrollListChild OHOKHCODOGJ;

	private RectTransform GICDFPPFEMJ;

	private RectTransform KOHOCCKLHCJ;

	private RectTransform MCJLDCECHKJ;

	private RectTransform MBMCIEDOFJP;

	private Animator PFGLHHPLDLH;

	private Animator EJCNHIGEBHJ;

	private RectTransform JAMMFHEMALL;

	private CanvasGroup PAFEGIPLCBN;

	public void LNMCDCBPAPN(bool MMBAFBIKDJE)
	{
		AMJDHNICCAB = MMBAFBIKDJE;
		LOBMAFIIBKA();
	}

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		}
		foreach (MOPGJFBBCPI item in DIGPPDBPPJO)
		{
			item.MHEEICBDOEE();
		}
		DIGPPDBPPJO.Clear();
	}

	private static bool NFJLFFEJDNP(uint GDMIIBJCHPI, uint LCHBIFICKIB)
	{
		HALIBMEIGFH dataById = LKPKEOCIFAI.IHHMNNLBKKK.GetDataById(GDMIIBJCHPI);
		if (dataById == null || dataById.CBNANIEIDMO.Count == 0)
		{
			return false;
		}
		foreach (uint item in dataById.CBNANIEIDMO)
		{
			CONDFODNIPL dataById2 = LKPKEOCIFAI.HENHKMNDKJH.GetDataById(item);
			if (dataById2 != null && dataById2.EJAINCBCOHJ == LCHBIFICKIB)
			{
				return true;
			}
		}
		return false;
	}

	public void BEJBIOCMOHF(bool NNJKAFHMILJ)
	{
		GICDFPPFEMJ.KJKHOEOBEPE(!IDDJBBAKIBJ & NNJKAFHMILJ);
		KOHOCCKLHCJ.KJKHOEOBEPE(!IDDJBBAKIBJ & NNJKAFHMILJ);
		MCJLDCECHKJ.KJKHOEOBEPE(!IDDJBBAKIBJ && !NNJKAFHMILJ);
		MBMCIEDOFJP.KJKHOEOBEPE(IDDJBBAKIBJ);
	}

	public uint MOMMIIOINJF(uint ANMNDKFBGLL)
	{
		return LKPKEOCIFAI.HENHKMNDKJH.GetDataById(ANMNDKFBGLL, ignoreEmpty: true)?.EBGDFPKGDBA ?? 0;
	}

	private void LOBMAFIIBKA()
	{
		FCMNOBCFLKI.KJKHOEOBEPE(!AMJDHNICCAB && JJHHGJIBCGA);
		DMHCNBADHNM();
	}

	public unsafe (int, int) PKBKGFGNFBL(List<uint> IJJBLEEDEHA, bool PPKJGPHDGAL)
	{
		IJJBLEEDEHA.Sort();
		Dictionary<uint, int> dictionary = new Dictionary<uint, int>();
		Dictionary<uint, int> dictionary2 = new Dictionary<uint, int>();
		Dictionary<uint, List<uint>> dictionary3 = new Dictionary<uint, List<uint>>();
		foreach (uint item in IJJBLEEDEHA)
		{
			if (DPHKIJKNJMH == ELCLECKEIGP.POPDFBCHMBE.HandMade)
			{
				uint num = item;
				uint num2;
				if (GIDAIDHJBFI.EKHJNMNELMB(item))
				{
					num2 = GIDAIDHJBFI.AHCLGAMHKIG(item);
				}
				else
				{
					JNJGMKLLICE jNJGMKLLICE = new JNJGMKLLICE();
					jNJGMKLLICE.KADCAENJOCG(num);
					num2 = jNJGMKLLICE.HFECNFHCGGM;
				}
				if (LKPKEOCIFAI.AKBPJDNDBLC.GetDataById(num2) != null)
				{
					if (!dictionary.ContainsKey(num2))
					{
						dictionary.set_Item(num2, 1);
						dictionary2.set_Item(num2, GIDAIDHJBFI.CPLCFENBPGG(num));
						dictionary3.set_Item(num2, new List<uint> { num });
					}
					else
					{
						dictionary.get_Item(num2)++;
						dictionary2.get_Item(num2) += GIDAIDHJBFI.CPLCFENBPGG(num);
						dictionary3.get_Item(num2).Add(num);
					}
				}
			}
			else if (!dictionary.ContainsKey(item))
			{
				dictionary.set_Item(item, 1);
			}
			else
			{
				dictionary.get_Item(item)++;
			}
		}
		foreach (List<uint> value in dictionary3.Values)
		{
			value.Reverse();
		}
		DIGPPDBPPJO.ForEach((MOPGJFBBCPI e) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0005: Stack underflow*/ >> (int)(*(ushort*)(nint)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/)) != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0007: Read out of bounds.*/;
		});
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		bool flag = false;
		foreach (KeyValuePair<uint, int> item2 in dictionary)
		{
			if (num3 >= DIGPPDBPPJO.Count)
			{
				DIGPPDBPPJO.Add(new MOPGJFBBCPI(OHOKHCODOGJ.GHHMGPGKEBD()));
			}
			MOPGJFBBCPI mOPGJFBBCPI = DIGPPDBPPJO.get_Item(num3);
			KGMDBNNJBJO(mOPGJFBBCPI);
			if (DPHKIJKNJMH == ELCLECKEIGP.POPDFBCHMBE.HandMade)
			{
				(num6, num7) = mOPGJFBBCPI.PKBKGFGNFBL(DPHKIJKNJMH, 0u, item2.Value, (uint)dictionary2.get_Item(item2.Key), 0u, 0u, 0u, dictionary3.get_Item(item2.Key), PPKJGPHDGAL);
				dictionary3.get_Item(item2.Key).RemoveAt(dictionary3.get_Item(item2.Key).Count - 1);
			}
			else
			{
				(num6, num7) = mOPGJFBBCPI.PKBKGFGNFBL(DPHKIJKNJMH, item2.Key, item2.Value, 0u, 0u, 0u, 0u, null, PPKJGPHDGAL);
			}
			num4 += num6;
			num5 += num7;
			flag |= mOPGJFBBCPI.MOJEFDDALPO;
			num3++;
		}
		GFLBMHNJPDB(num3 > 0);
		CBHNBBGNINH(num4, num5, flag);
		return (num4, num5);
	}

	[CompilerGenerated]
	private void CDOFNEDJODH(GameObject BPHHALPPCME)
	{
		PFOPPBCIFEP(!MNLCEFNHAPC);
	}

	public void CEJLOKCKGEN(ELCLECKEIGP.POPDFBCHMBE PAPJDGEPNMB)
	{
		DPHKIJKNJMH = PAPJDGEPNMB;
		switch (DPHKIJKNJMH)
		{
		case ELCLECKEIGP.POPDFBCHMBE.HandMade:
			MHCBHMHCEJC(HOMJKCMHFCE.OEFJKLGKDEC(802225));
			break;
		case ELCLECKEIGP.POPDFBCHMBE.Exhibition:
			MHCBHMHCEJC(HOMJKCMHFCE.OEFJKLGKDEC(802226));
			break;
		case ELCLECKEIGP.POPDFBCHMBE.Photo:
			MHCBHMHCEJC(HOMJKCMHFCE.OEFJKLGKDEC(802228));
			break;
		case ELCLECKEIGP.POPDFBCHMBE.Furniture:
			MHCBHMHCEJC(HOMJKCMHFCE.OEFJKLGKDEC(802229));
			break;
		default:
			MHCBHMHCEJC("");
			break;
		}
	}

	public void IAPMMJGCLGM(bool NJGKJGCJKAH)
	{
		PAFEGIPLCBN.alpha = (NJGKJGCJKAH ? 0.3f : 1f);
	}

	public uint BLGPKKOHDLK(uint FCPGFIFHLFO)
	{
		LKPKEOCIFAI.HBCIGLLEPJB.ForcePreLoadAll();
		for (int i = 0; i < LKPKEOCIFAI.HBCIGLLEPJB.Count; i++)
		{
			POAKFPDCHCF dataByIndex = LKPKEOCIFAI.HBCIGLLEPJB.GetDataByIndex(i);
			if (dataByIndex.EMFLAKIJLKP.Contains(FCPGFIFHLFO))
			{
				return dataByIndex.MCFFCOHPAJP;
			}
		}
		return 0u;
	}

	public unsafe (int, int) FFNMHNMIPDJ(List<(uint key, int total, int owned, bool isByItemId)> NKMIPLNKFGC, bool PPKJGPHDGAL)
	{
		DIGPPDBPPJO.ForEach((MOPGJFBBCPI e) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0005: Stack underflow*/ >> (int)(*(ushort*)(nint)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/)) != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0007: Read out of bounds.*/;
		});
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		foreach (var item in NKMIPLNKFGC)
		{
			if (num >= DIGPPDBPPJO.Count)
			{
				DIGPPDBPPJO.Add(new MOPGJFBBCPI(OHOKHCODOGJ.GHHMGPGKEBD()));
			}
			MOPGJFBBCPI mOPGJFBBCPI = DIGPPDBPPJO.get_Item(num);
			KGMDBNNJBJO(mOPGJFBBCPI);
			(int, int) tuple = mOPGJFBBCPI.PKBKGFGNFBL(ELCLECKEIGP.POPDFBCHMBE.StickerTotal, item.key, item.total, (uint)item.owned, 0u, 0u, 0u, null, PPKJGPHDGAL, item.isByItemId);
			num4 = tuple.Item1;
			num5 = tuple.Item2;
			num2 += num4;
			num3 += num5;
			num++;
		}
		GFLBMHNJPDB(num > 0);
		CBHNBBGNINH(num2, num3);
		return (num2, num3);
	}

	public void OHFINPJHGHO()
	{
		OHEALBOHPAA();
		foreach (MOPGJFBBCPI item in DIGPPDBPPJO)
		{
			item.OHFINPJHGHO();
		}
	}

	private void KGMDBNNJBJO(MOPGJFBBCPI OIAPNLFMIFI)
	{
		OIAPNLFMIFI.JCHNOIJONAF(JMIBAFKJDJF: true);
		OIAPNLFMIFI.LIGEKHLIBHL(OEDLBAHOGDB);
		OIAPNLFMIFI.JBBKKCLMIIL(IDDJBBAKIBJ);
		OIAPNLFMIFI.HOPDIPMFOEO(ILEKFOPKPNK);
	}

	public unsafe (int, int) PKBKGFGNFBL(Dictionary<(uint furnitureId, uint outfitId), int> JHJCGKOGPFD, bool PPKJGPHDGAL)
	{
		int num = 0;
		DIGPPDBPPJO.ForEach((MOPGJFBBCPI e) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0005: Stack underflow*/ >> (int)(*(ushort*)(nint)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/)) != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0007: Read out of bounds.*/;
		});
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		bool flag = false;
		HashSet<uint> hashSet = new HashSet<uint>();
		HashSet<uint> hashSet2 = new HashSet<uint>();
		uint num6 = 0u;
		bool flag2 = false;
		Dictionary<(uint, uint), int> dictionary = new Dictionary<(uint, uint), int>(JHJCGKOGPFD);
		List<(uint, uint)> list = new List<(uint, uint)>();
		foreach (KeyValuePair<(uint, uint), int> item7 in dictionary)
		{
			if (item7.Key.Item1 == 4294967294u)
			{
				list.Add(item7.Key);
			}
		}
		foreach (var item8 in list)
		{
			dictionary.Remove(item8);
			if (item8.Item2 != 0 && num6 == 0)
			{
				num6 = item8.Item2;
				flag2 = GIDAIDHJBFI.KGEABINNEDN(num6);
				uint gGEOGMCOIEK = (flag2 ? 1u : 0u);
				if (num >= DIGPPDBPPJO.Count)
				{
					DIGPPDBPPJO.Add(new MOPGJFBBCPI(OHOKHCODOGJ.GHHMGPGKEBD()));
				}
				MOPGJFBBCPI mOPGJFBBCPI = DIGPPDBPPJO.get_Item(num);
				KGMDBNNJBJO(mOPGJFBBCPI);
				(int, int) tuple = mOPGJFBBCPI.DAEMAIHIPAL(1u, num6, gGEOGMCOIEK, 0u, 0u, PPKJGPHDGAL);
				num4 = tuple.Item1;
				num5 = tuple.Item2;
				num2 += num4;
				num3 += num5;
				flag |= mOPGJFBBCPI.MOJEFDDALPO;
				num++;
				hashSet.Add(num6);
			}
		}
		Dictionary<uint, uint> dictionary2 = new Dictionary<uint, uint>();
		foreach (KeyValuePair<(uint, uint), int> item9 in dictionary)
		{
			dictionary2.set_Item(item9.Key.Item1, item9.Key.Item2);
		}
		HashSet<uint> hashSet3 = ELCLECKEIGP.CNAGCHAHOBA(dictionary2, ILEKFOPKPNK);
		bool flag3 = (num6 != 0) & flag2;
		Dictionary<(uint, uint), int> dictionary3 = new Dictionary<(uint, uint), int>();
		if (!flag3)
		{
			List<(uint, uint)> list2 = new List<(uint, uint)>();
			foreach (KeyValuePair<(uint, uint), int> item10 in dictionary)
			{
				if ((LKPKEOCIFAI.AKFPNKIJMND.GetDataById(item10.Key.Item1)?.ICHENGEAMGJ ?? 0) != 0)
				{
					list2.Add(item10.Key);
				}
			}
			list2.Sort(((uint furnitureId, uint outfitId) a, (uint furnitureId, uint outfitId) b) => (a.furnitureId == b.furnitureId) ? a.outfitId.CompareTo(b.outfitId) : a.furnitureId.CompareTo(b.furnitureId));
			Dictionary<uint, int> dictionary4 = new Dictionary<uint, int>();
			foreach (var item11 in list2)
			{
				LEHLFIHMDPK dataById = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(item11.Item1);
				if (!dictionary4.TryGetValue(item11.Item1, out var value))
				{
					int num7 = ((dataById.CICBJAGANKJ != 0) ? Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(dataById.CICBJAGANKJ, 0L) : 0);
					int num8 = Singleton<ELCLECKEIGP>.Instance.MFIELALHFNE(item11.Item1, ILEKFOPKPNK);
					value = Math.Max(0, num7 - num8);
					dictionary4.set_Item(item11.Item1, value);
				}
				int num9 = Math.Min(dictionary.get_Item(item11), dictionary4.get_Item(item11.Item1));
				dictionary4.get_Item(item11.Item1) -= num9;
				dictionary3.set_Item(item11, num9);
			}
		}
		List<(uint, uint, uint, uint, uint, int, int)> list3 = new List<(uint, uint, uint, uint, uint, int, int)>();
		HashSet<uint> hashSet4 = new HashSet<uint>();
		foreach (KeyValuePair<(uint, uint), int> item12 in dictionary)
		{
			uint item = item12.Key.Item1;
			uint item2 = item12.Key.Item2;
			int value2 = item12.Value;
			if ((LKPKEOCIFAI.AKFPNKIJMND.GetDataById(item)?.ICHENGEAMGJ ?? 0) != 0)
			{
				if (!flag3)
				{
					bool flag4 = Singleton<ELCLECKEIGP>.Instance.FKJLAPLIIHM(item2);
					int item3 = (dictionary3.TryGetValue(item12.Key, out var value3) ? value3 : 0);
					list3.Add((3u, item2, flag4 ? 1u : 0u, item2, item, value2, item3));
				}
				continue;
			}
			if (!Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(item))
			{
				uint num10 = BLGPKKOHDLK(item);
				if (!hashSet4.Contains(num10))
				{
					list3.Add((0u, num10, 0u, item2, item, 1, -1));
					hashSet4.Add(num10);
				}
				continue;
			}
			bool flag5 = Singleton<ELCLECKEIGP>.Instance.FKJLAPLIIHM(item2);
			uint num11 = MOMMIIOINJF(item2);
			CONDFODNIPL dataById2 = LKPKEOCIFAI.HENHKMNDKJH.GetDataById(item2, ignoreEmpty: true);
			if (dataById2 != null && dataById2.EJAINCBCOHJ != 0 && hashSet3.Contains(dataById2.EJAINCBCOHJ))
			{
				(uint, uint, uint, uint, uint, int, int) item4 = (1u, dataById2.EJAINCBCOHJ, flag5 ? 1u : 0u, item2, item, 1, -1);
				if (!hashSet.Contains(dataById2.EJAINCBCOHJ))
				{
					list3.Add(item4);
					hashSet.Add(dataById2.EJAINCBCOHJ);
				}
			}
			else if (num11 != 0)
			{
				(uint, uint, uint, uint, uint, int, int) item5 = (2u, num11, flag5 ? 1u : 0u, item2, item, 1, -1);
				if (!hashSet2.Contains(num11) && (num6 == 0 || !NFJLFFEJDNP(num11, num6)))
				{
					list3.Add(item5);
					hashSet2.Add(num11);
				}
			}
			else
			{
				(uint, uint, uint, uint, uint, int, int) item6 = (3u, item2, flag5 ? 1u : 0u, item2, item, 1, -1);
				list3.Add(item6);
			}
		}
		list3.Sort(((uint, uint, uint, uint, uint, int, int) a, (uint, uint, uint, uint, uint, int, int) b) =>
		{
			int num12 = a.Item1.CompareTo(b.Item1);
			return (num12 != 0) ? num12 : a.Item2.CompareTo(b.Item2);
		});
		foreach (var item13 in list3)
		{
			if (num >= DIGPPDBPPJO.Count)
			{
				DIGPPDBPPJO.Add(new MOPGJFBBCPI(OHOKHCODOGJ.GHHMGPGKEBD()));
			}
			MOPGJFBBCPI mOPGJFBBCPI2 = DIGPPDBPPJO.get_Item(num);
			KGMDBNNJBJO(mOPGJFBBCPI2);
			(int, int) tuple2 = mOPGJFBBCPI2.DAEMAIHIPAL(item13.Item1, item13.Item2, item13.Item3, item13.Item4, item13.Item5, PPKJGPHDGAL, item13.Item6, item13.Item7);
			num4 = tuple2.Item1;
			num5 = tuple2.Item2;
			num2 += num4;
			num3 += num5;
			flag |= mOPGJFBBCPI2.MOJEFDDALPO;
			num++;
		}
		GFLBMHNJPDB(num > 0);
		CBHNBBGNINH(num2, num3, flag);
		return (num2, num3);
	}

	private void PCPANOLKFGF()
	{
		ButtonEventTriggerListener.GMBACJEEACH(FCMNOBCFLKI).onClick = (GameObject BPHHALPPCME) =>
		{
			OMFBGKIILBF?.Invoke();
		};
		ButtonEventTriggerListener.GMBACJEEACH(FBCOKIFJJON).onClick = (GameObject BPHHALPPCME) =>
		{
			PFOPPBCIFEP(!MNLCEFNHAPC);
		};
		ButtonEventTriggerListener.GMBACJEEACH(NENOAFNDENM).onClick = (GameObject o) =>
		{
			if (/*Error: ldloca 144 (out-of-bounds)*/ >= /*Error near IL_0002: ldloc 3 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 99;
			/*Error near IL_0007: Unknown opcode: 0xAA*/;
		};
	}

	public void FCHNNDCJJHO(bool HAGLNLAFGNA)
	{
		JJHHGJIBCGA = HAGLNLAFGNA;
		LOBMAFIIBKA();
	}

	public bool NHINJBKIHMN()
	{
		if (IIOABMACGMK != null)
		{
			return IIOABMACGMK.gameObject.activeSelf;
		}
		return false;
	}

	public EKKPLCCGKOG(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		PCPANOLKFGF();
		BEJBIOCMOHF(NNJKAFHMILJ: false);
	}

	public void GFLBMHNJPDB(bool JMIBAFKJDJF)
	{
		IIOABMACGMK.KJKHOEOBEPE(JMIBAFKJDJF);
		OHFINPJHGHO();
	}

	public void MHCBHMHCEJC(string LOFOELMBDBM)
	{
		DCLHIBHKHKB.text = LOFOELMBDBM;
	}

	public bool LNHBGBEAHIP()
	{
		return OEDLBAHOGDB;
	}

	public void OHEALBOHPAA()
	{
		EJCNHIGEBHJ.SetBool(PGEJJIDFIGH, MNLCEFNHAPC);
		DMHCNBADHNM();
	}

	public void PBKIGMIJOPD(Action JJKNCOLEFOO)
	{
		OMFBGKIILBF = JJKNCOLEFOO;
	}

	public unsafe (int, int) PKBKGFGNFBL(List<(uint, GIDAIDHJBFI.NPEENCDBOJC)> IJJBLEEDEHA, bool PPKJGPHDGAL)
	{
		IJJBLEEDEHA.Sort(((uint, GIDAIDHJBFI.NPEENCDBOJC) a, (uint, GIDAIDHJBFI.NPEENCDBOJC) b) =>
		{
			int num7 = a.Item2.CompareTo(b.Item2);
			if (num7 != 0)
			{
				return num7;
			}
			uint item2 = a.Item1;
			uint item3 = b.Item1;
			GPDKGJNAOKO gPDKGJNAOKO2 = new GPDKGJNAOKO();
			gPDKGJNAOKO2.KADCAENJOCG(item2);
			uint mMABGJHKGAM2 = gPDKGJNAOKO2.MMABGJHKGAM;
			gPDKGJNAOKO2.KADCAENJOCG(item3);
			uint mMABGJHKGAM3 = gPDKGJNAOKO2.MMABGJHKGAM;
			return mMABGJHKGAM2.CompareTo(mMABGJHKGAM3);
		});
		uint num = 0u;
		Dictionary<uint, int> dictionary = new Dictionary<uint, int>();
		Dictionary<uint, int> dictionary2 = new Dictionary<uint, int>();
		Dictionary<uint, List<uint>> dictionary3 = new Dictionary<uint, List<uint>>();
		foreach (var item4 in IJJBLEEDEHA)
		{
			switch (item4.Item2)
			{
			case GIDAIDHJBFI.NPEENCDBOJC.Wallpaper:
				(num, _) = item4;
				break;
			case GIDAIDHJBFI.NPEENCDBOJC.Exhibition:
			{
				uint item = item4.Item1;
				GPDKGJNAOKO gPDKGJNAOKO = new GPDKGJNAOKO();
				gPDKGJNAOKO.KADCAENJOCG(item);
				uint mMABGJHKGAM = gPDKGJNAOKO.MMABGJHKGAM;
				if (LKPKEOCIFAI.AKBPJDNDBLC.GetDataById(mMABGJHKGAM) != null)
				{
					if (!dictionary.ContainsKey(mMABGJHKGAM))
					{
						dictionary.set_Item(mMABGJHKGAM, 1);
						dictionary2.set_Item(mMABGJHKGAM, GIDAIDHJBFI.CPLCFENBPGG(item));
						dictionary3.set_Item(mMABGJHKGAM, new List<uint> { item });
					}
					else
					{
						dictionary.get_Item(mMABGJHKGAM)++;
						dictionary2.get_Item(mMABGJHKGAM) += GIDAIDHJBFI.CPLCFENBPGG(item);
						dictionary3.get_Item(mMABGJHKGAM).Add(item);
					}
				}
				break;
			}
			}
		}
		foreach (List<uint> value in dictionary3.Values)
		{
			value.Reverse();
		}
		int num2 = 0;
		DIGPPDBPPJO.ForEach((MOPGJFBBCPI e) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0005: Stack underflow*/ >> (int)(*(ushort*)(nint)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/)) != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0007: Read out of bounds.*/;
		});
		MOPGJFBBCPI mOPGJFBBCPI = null;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		foreach (KeyValuePair<uint, int> item5 in dictionary)
		{
			if (num2 >= DIGPPDBPPJO.Count)
			{
				DIGPPDBPPJO.Add(new MOPGJFBBCPI(OHOKHCODOGJ.GHHMGPGKEBD()));
			}
			mOPGJFBBCPI = DIGPPDBPPJO.get_Item(num2);
			KGMDBNNJBJO(mOPGJFBBCPI);
			(num5, num6) = mOPGJFBBCPI.PKBKGFGNFBL(DPHKIJKNJMH, 0u, item5.Value, (uint)dictionary2.get_Item(item5.Key), 0u, 0u, 0u, dictionary3.get_Item(item5.Key), PPKJGPHDGAL);
			dictionary3.get_Item(item5.Key).RemoveAt(dictionary3.get_Item(item5.Key).Count - 1);
			num3 += num5;
			num4 += num6;
			num2++;
		}
		if (num != 0)
		{
			if (num2 >= DIGPPDBPPJO.Count)
			{
				DIGPPDBPPJO.Add(new MOPGJFBBCPI(OHOKHCODOGJ.GHHMGPGKEBD()));
			}
			mOPGJFBBCPI = DIGPPDBPPJO.get_Item(num2);
			KGMDBNNJBJO(mOPGJFBBCPI);
			(int, int) tuple3 = mOPGJFBBCPI.PKBKGFGNFBL(ELCLECKEIGP.POPDFBCHMBE.ExhibitionWallPaper, num, 1, 0u, 0u, 0u, 0u, null, PPKJGPHDGAL);
			num5 = tuple3.Item1;
			num6 = tuple3.Item2;
			num3 += num5;
			num4 += num6;
			num2++;
		}
		GFLBMHNJPDB(num2 > 0);
		CBHNBBGNINH(num3, num4);
		return (num3, num4);
	}

	[CompilerGenerated]
	private void JPADDFEJKEE(GameObject BPHHALPPCME)
	{
		OMFBGKIILBF?.Invoke();
	}

	public void LIGEKHLIBHL(bool JGOFOKFGDKI, bool EBDIEHKCIKP = false, bool NNPPOLLLKCL = true)
	{
		OEDLBAHOGDB = JGOFOKFGDKI;
		DMHCNBADHNM();
		if (!IDDJBBAKIBJ)
		{
			IAPMMJGCLGM(!EBDIEHKCIKP && !OEDLBAHOGDB);
			FCHNNDCJJHO(HAGLNLAFGNA: true);
		}
		foreach (MOPGJFBBCPI item in DIGPPDBPPJO)
		{
			item.LIGEKHLIBHL(JGOFOKFGDKI);
		}
		if (NNPPOLLLKCL)
		{
			Dictionary<ELCLECKEIGP.POPDFBCHMBE, bool> content = new Dictionary<ELCLECKEIGP.POPDFBCHMBE, bool> { [DPHKIJKNJMH] = JGOFOKFGDKI };
			Singleton<MessageSystemEx>.Instance.SendMessage(41801u, this, content);
		}
	}

	public void DMHCNBADHNM()
	{
		PFGLHHPLDLH.SetBool(CFGEOMMLGCL, OEDLBAHOGDB);
	}

	public void JBBKKCLMIIL(bool HAGLNLAFGNA)
	{
		IDDJBBAKIBJ = HAGLNLAFGNA;
		FCHNNDCJJHO(!IDDJBBAKIBJ);
		IAPMMJGCLGM(NJGKJGCJKAH: false);
		foreach (MOPGJFBBCPI item in DIGPPDBPPJO)
		{
			item.JBBKKCLMIIL(IDDJBBAKIBJ);
		}
	}

	public void HOPDIPMFOEO(uint FGGOFDJBDKM)
	{
		ILEKFOPKPNK = FGGOFDJBDKM;
		foreach (MOPGJFBBCPI item in DIGPPDBPPJO)
		{
			item.HOPDIPMFOEO(FGGOFDJBDKM);
		}
	}

	public void CBHNBBGNINH(int MBJFDNPFFDM, int OAOGNLALFOE, bool EGKLFGBDHFD = false)
	{
		ALECGJNLLNK.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(802240), MBJFDNPFFDM, OAOGNLALFOE);
		BEJBIOCMOHF((MBJFDNPFFDM < OAOGNLALFOE) | EGKLFGBDHFD);
	}

	public void PFOPPBCIFEP(bool JIKKEIMOBHN = true)
	{
		MNLCEFNHAPC = JIKKEIMOBHN;
		EJCNHIGEBHJ.SetBool(PGEJJIDFIGH, MNLCEFNHAPC);
		JAMMFHEMALL.KJKHOEOBEPE(JIKKEIMOBHN);
		if (!JIKKEIMOBHN)
		{
			return;
		}
		foreach (MOPGJFBBCPI item in DIGPPDBPPJO)
		{
			item.OHFINPJHGHO();
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		FBCOKIFJJON = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_TitleS");
		NENOAFNDENM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnHint");
		FCMNOBCFLKI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Check");
		OHOKHCODOGJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ContentS");
		GICDFPPFEMJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgHint");
		KOHOCCKLHCJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnHint");
		MCJLDCECHKJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Reach");
		MBMCIEDOFJP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Normal");
		PFGLHHPLDLH = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Check");
		EJCNHIGEBHJ = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_TitleS");
		JAMMFHEMALL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ContentS");
		PAFEGIPLCBN = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup_Root");
	}
}
