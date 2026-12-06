using System;
using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using LobbyEventManager;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LHBDNAJDALJ
{
	private bool MMKEHADNIBI;

	private bool FJPNEGIFPHB;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform MBMCIEDOFJP;

	private RectTransform GNKBEFFADIE;

	private Text JLANDIPLNBF;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private long LELEIEIAIMM(uint CHPAMDGKAJJ, uint CHELPAKEKJD, uint FAANHOOCANF, uint HDONKAAPFGN)
	{
		int year = (int)(CHPAMDGKAJJ / 10000);
		int month = (int)(CHPAMDGKAJJ % 10000 / 100);
		int day = (int)(CHPAMDGKAJJ % 100);
		DateTime dateTime = new DateTime(year, month, day, (int)CHELPAKEKJD, (int)FAANHOOCANF, (int)HDONKAAPFGN);
		return new DateTimeOffset(dateTime).ToUnixTimeSeconds();
	}

	public void MHEEICBDOEE()
	{
	}

	public LHBDNAJDALJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		MBMCIEDOFJP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Normal");
		GNKBEFFADIE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finish");
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
	}

	public bool PCFGJOCDDLI()
	{
		if (!IIOABMACGMK.gameObject.activeSelf)
		{
			return true;
		}
		if (!MMKEHADNIBI)
		{
			return FJPNEGIFPHB;
		}
		return true;
	}

	public void PKBKGFGNFBL(uint JJCOAFPJJFF, string EDEGNGMJCPD)
	{
		MLJNMBAKBDD dataById = LKPKEOCIFAI.DJOGEMFJBHD.GetDataById(JJCOAFPJJFF);
		if (dataById == null)
		{
			LoggerHelper.Error("没有配置类型：" + JJCOAFPJJFF);
			return;
		}
		List<uint[]> list = EDEGNGMJCPD.Split('|').Select((string part) =>
		{
			string[] source = part.Split(':');
			return source.All((string s) => uint.TryParse(s, out var _)) ? source.Select(uint.Parse).ToArray() : null;
		}).Where((uint[] arr) =>
		{
			if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		})
			.ToList();
		List<string> list2 = new List<string>();
		switch (JJCOAFPJJFF)
		{
		case 1u:
		{
			MMKEHADNIBI = BaseLobbyEvent.LFIHKAGKCBB(EDEGNGMJCPD);
			string item10 = HOMJKCMHFCE.OEFJKLGKDEC((int)dataById.IPHIGCPAMGO);
			list2.Add(item10);
			break;
		}
		case 2u:
		{
			MMKEHADNIBI = BaseLobbyEvent.ILLFBOLHBHP(EDEGNGMJCPD);
			for (int num17 = 0; num17 < list.Count; num17++)
			{
				if (list.Count >= 2)
				{
					PCODPEIDJAH dataById9 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(list.get_Item(num17)[0]);
					string item7 = string.Format(HOMJKCMHFCE.OEFJKLGKDEC((int)dataById.IPHIGCPAMGO), dataById9.LOFOELMBDBM.EFBNCCHMFCE, list.get_Item(num17)[1]);
					list2.Add(item7);
				}
			}
			break;
		}
		case 3u:
		{
			MMKEHADNIBI = BaseLobbyEvent.INKOINABMPP(EDEGNGMJCPD);
			List<string> list5 = new List<string>();
			for (int num4 = 0; num4 < list.Count; num4++)
			{
				if (list.Count >= 1)
				{
					uint num5 = list.get_Item(num4)[0];
					PCODPEIDJAH dataById4 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(num5);
					list5.Add(dataById4.LOFOELMBDBM.EFBNCCHMFCE);
				}
			}
			string item = string.Format(HOMJKCMHFCE.OEFJKLGKDEC((int)dataById.IPHIGCPAMGO), string.Join(",", list5));
			list2.Add(item);
			break;
		}
		case 4u:
		{
			MMKEHADNIBI = BaseLobbyEvent.HPCBBABJGKM(EDEGNGMJCPD);
			Dictionary<uint, List<uint>> dictionary = new Dictionary<uint, List<uint>>();
			for (int num9 = 0; num9 < list.Count; num9++)
			{
				if (list.Count >= 2)
				{
					uint item3 = list.get_Item(num9)[0];
					uint key = list.get_Item(num9)[1];
					if (!dictionary.TryGetValue(key, out var value))
					{
						value = new List<uint>();
						dictionary.set_Item(key, value);
					}
					value.Add(item3);
				}
			}
			List<string> list8 = new List<string>();
			foreach (KeyValuePair<uint, List<uint>> item14 in dictionary)
			{
				list8.Clear();
				NGGBAOMODNK dataById7 = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(item14.Key);
				for (int num10 = 0; num10 < item14.Value.Count; num10++)
				{
					PCODPEIDJAH dataById8 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(item14.Value.get_Item(num10));
					list8.Add(dataById8.LOFOELMBDBM.EFBNCCHMFCE);
				}
				string item4 = string.Format(HOMJKCMHFCE.OEFJKLGKDEC((int)dataById.IPHIGCPAMGO), string.Join(",", list8), dataById7.NAIMIILIFKG);
				list2.Add(item4);
			}
			break;
		}
		case 5u:
		{
			MMKEHADNIBI = BaseLobbyEvent.KEAFMIPPIGG(EDEGNGMJCPD);
			List<string> list11 = new List<string>();
			for (int num24 = 0; num24 < list.Count; num24++)
			{
				if (list.Count >= 1)
				{
					uint num25 = list.get_Item(num24)[0];
					KNJIPKOPCLH dataById13 = LKPKEOCIFAI.KFMKALECNJI.GetDataById(num25);
					list11.Add(dataById13.LOFOELMBDBM.EFBNCCHMFCE);
				}
			}
			string item12 = string.Format(HOMJKCMHFCE.OEFJKLGKDEC((int)dataById.IPHIGCPAMGO), string.Join(",", list11));
			list2.Add(item12);
			break;
		}
		case 6u:
			MMKEHADNIBI = BaseLobbyEvent.KPFMJJGOOLO(EDEGNGMJCPD);
			if (list.Count >= 4)
			{
				uint num11 = list.get_Item(0)[0];
				int num12 = (int)(num11 / 10000);
				int num13 = (int)(num11 % 10000 / 100);
				int num14 = (int)(num11 % 100);
				string item5 = string.Format(HOMJKCMHFCE.OEFJKLGKDEC((int)dataById.IPHIGCPAMGO), num12, num13, num14);
				list2.Add(item5);
			}
			break;
		case 7u:
		{
			MMKEHADNIBI = BaseLobbyEvent.GABGIBHJLND(EDEGNGMJCPD);
			List<string> list10 = new List<string>();
			for (int num22 = 0; num22 < list.Count; num22++)
			{
				if (list.Count >= 1)
				{
					uint num23 = list.get_Item(num22)[0];
					LEHLFIHMDPK dataById12 = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(num23);
					list10.Add(dataById12.JOAPNCJEPOL.EFBNCCHMFCE);
				}
			}
			string item11 = string.Format(HOMJKCMHFCE.OEFJKLGKDEC((int)dataById.IPHIGCPAMGO), string.Join(",", list10));
			list2.Add(item11);
			break;
		}
		case 8u:
		{
			MMKEHADNIBI = BaseLobbyEvent.KJBKDMKIHDO(EDEGNGMJCPD);
			Singleton<ELCLECKEIGP>.Instance.MLHEDPBAPIM();
			for (int num20 = 0; num20 < list.Count; num20++)
			{
				if (list.Count >= 1)
				{
					uint num21 = list.get_Item(num20)[0];
					CONDFODNIPL dataById11 = LKPKEOCIFAI.HENHKMNDKJH.GetDataById(num21);
					string item9 = string.Format(HOMJKCMHFCE.OEFJKLGKDEC((int)dataById.IPHIGCPAMGO), dataById11.LMDHNAECLDI);
					list2.Add(item9);
				}
			}
			break;
		}
		case 9u:
		{
			MMKEHADNIBI = BaseLobbyEvent.KMKGDEBJFLE(EDEGNGMJCPD);
			List<string> list9 = new List<string>();
			for (int num18 = 0; num18 < list.Count; num18++)
			{
				if (list.Count >= 1)
				{
					uint num19 = list.get_Item(num18)[0];
					OOEDOMCFFAM dataById10 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(num19);
					list9.Add(dataById10.LOFOELMBDBM.EFBNCCHMFCE);
				}
			}
			string item8 = string.Format(HOMJKCMHFCE.OEFJKLGKDEC((int)dataById.IPHIGCPAMGO), string.Join(",", list9));
			list2.Add(item8);
			break;
		}
		case 10u:
		{
			MMKEHADNIBI = BaseLobbyEvent.DMILMGPKMNN(EDEGNGMJCPD);
			List<string> list6 = new List<string>();
			for (int num6 = 0; num6 < list.Count; num6++)
			{
				if (list.Count >= 1)
				{
					IOCMAIHBBPM dataById5 = LKPKEOCIFAI.FPJJNNELKBC.GetDataById(list.get_Item(num6)[0]);
					list6.Add(dataById5.BFMLOLHOLPC.EFBNCCHMFCE);
				}
			}
			string item2 = string.Join(",", list6);
			list2.Add(item2);
			break;
		}
		case 11u:
		{
			MMKEHADNIBI = BaseLobbyEvent.OFLBKGFHEAA(EDEGNGMJCPD);
			new List<string>();
			for (int num26 = 0; num26 < list.Count; num26++)
			{
				if (list.Count >= 1)
				{
					uint num27 = list.get_Item(num26)[0];
					OOEDOMCFFAM dataById14 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(num27);
					LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(dataById14.AHIMLLJCLLP);
					string item13 = string.Format(HOMJKCMHFCE.OEFJKLGKDEC((int)dataById.IPHIGCPAMGO), dataById14.LOFOELMBDBM.EFBNCCHMFCE);
					list2.Add(item13);
				}
			}
			break;
		}
		case 12u:
		{
			MMKEHADNIBI = BaseLobbyEvent.BJHJCINHANL(EDEGNGMJCPD);
			string[][] array = (from g in EDEGNGMJCPD.Split('|')
				select g.Split('_')).ToArray();
			if (array != null)
			{
				bool flag = true;
				for (int num15 = 0; num15 < array.Length; num15++)
				{
					bool flag2 = false;
					for (int num16 = 0; num16 < array[num15].Length; num16++)
					{
						flag2 |= Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(array[num15][num16].KBPCOLMMOPB()) != null;
					}
					flag &= flag2;
				}
				FJPNEGIFPHB = flag;
			}
			string item6 = HOMJKCMHFCE.OEFJKLGKDEC((int)dataById.IPHIGCPAMGO);
			list2.Add(item6);
			break;
		}
		case 13u:
		{
			MMKEHADNIBI = BaseLobbyEvent.MHHKPHBONMJ(EDEGNGMJCPD);
			List<string> list7 = new List<string>();
			for (int num7 = 0; num7 < list.Count; num7++)
			{
				uint num8 = list.get_Item(num7)[0];
				NGGBAOMODNK dataById6 = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(num8);
				if (dataById6 != null)
				{
					list7.Add(dataById6.NAIMIILIFKG.EFBNCCHMFCE);
				}
			}
			list2.Add(HOMJKCMHFCE.OEFJKLGKDEC((int)dataById.IPHIGCPAMGO, string.Join(",", list7)));
			break;
		}
		case 14u:
		{
			MMKEHADNIBI = BaseLobbyEvent.NGIKOLIAJMM(EDEGNGMJCPD);
			List<string> list3 = new List<string>();
			List<string> list4 = new List<string>();
			for (int num = 0; num < list.Count; num++)
			{
				uint num2 = list.get_Item(num)[0];
				POAKFPDCHCF dataById2 = LKPKEOCIFAI.HBCIGLLEPJB.GetDataById(num2);
				if (dataById2 != null)
				{
					uint num3 = dataById2.FDDMBOMMIPI;
					NGGBAOMODNK dataById3 = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(num3);
					if (dataById3 != null && !list3.Contains(dataById3.NAIMIILIFKG.EFBNCCHMFCE))
					{
						list3.Add(dataById3.NAIMIILIFKG.EFBNCCHMFCE);
					}
					list4.Add(dataById2.OKJLOMCJKKH.EFBNCCHMFCE);
				}
			}
			list2.Add(HOMJKCMHFCE.OEFJKLGKDEC((int)dataById.IPHIGCPAMGO, string.Join(",", list3), string.Join(",", list4)));
			break;
		}
		}
		JLANDIPLNBF.text = string.Join(",", list2);
		GNKBEFFADIE.KJKHOEOBEPE(MMKEHADNIBI);
		MBMCIEDOFJP.KJKHOEOBEPE(!MMKEHADNIBI);
	}
}
