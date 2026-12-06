using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Data;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MDOAIMLBOHO
{
	private struct CMFDNDOLFAH
	{
		public uint BJHIGAPDGBP;

		public uint JINKPHMFNAN;
	}

	private JJDGINJBNHK JCPJAFPFHAE;

	private bool POBLNPKBBMH;

	private EOICOPLMKAL HFFBNOLPGEK;

	private List<MJHJCPICCOD> BKOOJKNPMNK = new List<MJHJCPICCOD>();

	private List<BKECPHEFIFD> IEEDIPHGPFC = new List<BKECPHEFIFD>();

	private Action IJCFKDHAEMM;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text NDFELDJKECK;

	private Component JHLCGCEPODD;

	private Text ALECGJNLLNK;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild KOAOKFEEHHA;

	private GFButton HNOJHDJADGE;

	private RectTransform PBNABNDLAND;

	private RectTransform HDNOCBKKKCH;

	private RectTransform KCFGFLILBMM;

	private RectTransform NAEHDGMNKHE;

	public void NICECAHCJLA()
	{
		List<CMFDNDOLFAH> list = new List<CMFDNDOLFAH>();
		foreach (KeyValuePair<uint, uint> item2 in HFFBNOLPGEK.PBAAJKLCKNC.HKFMKBEHIHI)
		{
			uint key = item2.Key;
			uint value = item2.Value;
			if (key == 2)
			{
				int num = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(key, 0L);
				string text = MHCKECCEIAH.DCGHMCOFJIE(num);
				string text2 = MHCKECCEIAH.DCGHMCOFJIE((int)value);
				if (num < value)
				{
					ALECGJNLLNK.text = "<color=#FF5E41>" + text + "</color>/" + text2;
				}
				else
				{
					ALECGJNLLNK.text = text + "/" + text2;
				}
			}
			else
			{
				list.Add(new CMFDNDOLFAH
				{
					BJHIGAPDGBP = key,
					JINKPHMFNAN = value
				});
			}
		}
		list.Sort((CMFDNDOLFAH a, CMFDNDOLFAH b) => a.BJHIGAPDGBP.CompareTo(b.BJHIGAPDGBP));
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			CMFDNDOLFAH cMFDNDOLFAH = list.get_Item(num2);
			if (num2 >= BKOOJKNPMNK.Count)
			{
				MJHJCPICCOD item = new MJHJCPICCOD(KOAOKFEEHHA.GHHMGPGKEBD());
				BKOOJKNPMNK.Add(item);
			}
			MJHJCPICCOD mJHJCPICCOD = BKOOJKNPMNK.get_Item(num2);
			OIJFLKHENML oEDJAIAEONJ = HOMJKCMHFCE.OMFPOKKFHHO(cMFDNDOLFAH.BJHIGAPDGBP);
			mJHJCPICCOD.LAAEJEMKHAG = true;
			mJHJCPICCOD.AGBIEHDPONB(oEDJAIAEONJ, (int)cMFDNDOLFAH.JINKPHMFNAN, 0L, NNDHIEINDCA: true, DFCNLEAMKFG: true, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
			int num3 = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(cMFDNDOLFAH.BJHIGAPDGBP, MDNIILLFDAD: false, 0L);
			mJHJCPICCOD.GFKPGFIOMIB(num3, cMFDNDOLFAH.JINKPHMFNAN);
		}
	}

	private void LKCEJEKLHEI(GameObject PJIBLJBPEAO)
	{
		uint num = CNOHENHOJHP();
		if (num != 0)
		{
			NLMJDPDDGON.JLKLAKGIIAK(LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num), 0, BIOLIGKLMKG: true, NHFOLONOJIO: false, 0uL);
			return;
		}
		HNOJHDJADGE.interactable = false;
		Singleton<HGEHPKLBIDM>.Instance.IMEHIFNGFAL((uint)HFFBNOLPGEK.IHCHOJFOAAJ, (int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO != -1000001)
			{
				HNOJHDJADGE.interactable = true;
			}
			else
			{
				uint num2 = Singleton<AccountNetCmdHandler>.Instance.LBBACKBAOLM;
				switch (num2)
				{
				case 0u:
					if (PJOKPBJCEIJ.FPDPDEMMJGB((uint)HFFBNOLPGEK.IHCHOJFOAAJ))
					{
						GLCDCPGIHHD();
					}
					else
					{
						HKHDCBCIDFE();
					}
					break;
				case 1u:
					HKHDCBCIDFE();
					break;
				case 2u:
					GLCDCPGIHHD();
					break;
				default:
					LoggerHelper.Error("OnClickStartBreak AccountNetCmdHandler.BarrackSkip 未定义的类型" + num2);
					break;
				}
				IJCFKDHAEMM?.Invoke();
			}
		});
	}

	private uint CNOHENHOJHP()
	{
		int result = 0;
		OIJFLKHENML oIJFLKHENML = null;
		if (HFFBNOLPGEK == null || HFFBNOLPGEK.PBAAJKLCKNC == null)
		{
			return (uint)result;
		}
		foreach (KeyValuePair<uint, uint> item in HFFBNOLPGEK.PBAAJKLCKNC.HKFMKBEHIHI)
		{
			uint key = item.Key;
			uint value = item.Value;
			if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(key, 0L) >= value)
			{
				continue;
			}
			if (key == 2)
			{
				return 2u;
			}
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(key);
			if (dataById == null)
			{
				continue;
			}
			if (oIJFLKHENML != null)
			{
				if (dataById.IILPPJKCLIO > oIJFLKHENML.IILPPJKCLIO)
				{
					oIJFLKHENML = dataById;
				}
			}
			else
			{
				oIJFLKHENML = dataById;
			}
		}
		if (oIJFLKHENML != null)
		{
			result = (int)oIJFLKHENML.IHCHOJFOAAJ;
		}
		return (uint)result;
	}

	public void MHEEICBDOEE()
	{
		HFFBNOLPGEK = null;
		foreach (MJHJCPICCOD item in BKOOJKNPMNK)
		{
			item?.MHEEICBDOEE();
		}
		BKOOJKNPMNK.Clear();
		foreach (BKECPHEFIFD item2 in IEEDIPHGPFC)
		{
			item2?.MHEEICBDOEE();
		}
		IEEDIPHGPFC.Clear();
		IJCFKDHAEMM = null;
	}

	private void EMCDCOACBCG()
	{
		int num = 0;
		int num2 = 1000;
		foreach (BKECPHEFIFD item in IEEDIPHGPFC)
		{
			item?.MHEEICBDOEE();
		}
		IEEDIPHGPFC.Clear();
		int num3 = 1;
		for (int i = num + 1; i < num2; i++)
		{
			if (Enum.IsDefined(typeof(DevelopProperty), i))
			{
				DevelopProperty developProperty = (DevelopProperty)i;
				int num4 = KJPIAEMBNHH.FFIDHACCMIF((int)HFFBNOLPGEK.OMPKIALFHKL, HFFBNOLPGEK.JJDBINEHHEK, developProperty) + HFFBNOLPGEK.KHBJNHJKCIF(developProperty, HFFBNOLPGEK.MCKNCEFNPOP);
				int num5 = KJPIAEMBNHH.FFIDHACCMIF((int)HFFBNOLPGEK.OMPKIALFHKL, HFFBNOLPGEK.JJDBINEHHEK, developProperty) + HFFBNOLPGEK.KHBJNHJKCIF(developProperty, HFFBNOLPGEK.MCKNCEFNPOP + 1);
				if (num5 - num4 > 0)
				{
					BKECPHEFIFD bKECPHEFIFD = new BKECPHEFIFD(FAALMOIFKAC.GHHMGPGKEBD());
					bKECPHEFIFD.HMDCFFBDPMH(num3, developProperty, num4, num5, CJDKLCLCPBF: true);
					num3++;
					IEEDIPHGPFC.Add(bKECPHEFIFD);
				}
			}
		}
	}

	public MDOAIMLBOHO(Transform IIHMKDNGOAA, JJDGINJBNHK JCPJAFPFHAE)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(HNOJHDJADGE).onClick = LKCEJEKLHEI;
		MHCKECCEIAH.DCCGIKDBLPO(PBNABNDLAND).onClick = (GameObject go) =>
		{
			NLMJDPDDGON.JLKLAKGIIAK(HOMJKCMHFCE.OMFPOKKFHHO(2L), 0, BIOLIGKLMKG: true, NHFOLONOJIO: false, 0uL);
		};
		this.JCPJAFPFHAE = JCPJAFPFHAE;
	}

	[CompilerGenerated]
	private void EDGCHGANPAN(BarrackTrainingTimelineBase.PNBBIBINLHI LPLGPNHPBFK, BarrackTimelineManager.FJDHLMIJDGC DHFKMBNCLCI)
	{
		if (LPLGPNHPBFK == BarrackTrainingTimelineBase.PNBBIBINLHI.Ending && DHFKMBNCLCI == BarrackTimelineManager.FJDHLMIJDGC.Started)
		{
			MJBNDCCJHAL lCHDHKPOFMB = new MJBNDCCJHAL
			{
				OMPKIALFHKL = (uint)HFFBNOLPGEK.IHCHOJFOAAJ,
				HCPHHBEOLJF = () =>
				{
					JCPJAFPFHAE.EDLGKFPBLLK();
					POBLNPKBBMH = false;
					BarrackHelper.NKMDEEJLBJH.EKELMLFAEFL();
				}
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrBreakDialogV3, lCHDHKPOFMB);
			HNIFHEFMIMH();
		}
	}

	private void CLIEFOEBIMK()
	{
		bool flag = Singleton<HGEHPKLBIDM>.Instance.FLHJDEMNJOP((uint)HFFBNOLPGEK.BJHIGAPDGBP);
		bool flag2 = Singleton<HGEHPKLBIDM>.Instance.IAJEAFBLOHF();
		bool jMIBAFKJDJF = flag & flag2;
		if (HDNOCBKKKCH != null)
		{
			HDNOCBKKKCH.EJIOKCJNFOL(jMIBAFKJDJF);
		}
		if (NAEHDGMNKHE != null)
		{
			RectTransform rectTransform = EBPOFLJGDIC.JOGCAHGFLCN(NAEHDGMNKHE);
			if (rectTransform != null)
			{
				rectTransform.EJIOKCJNFOL(jMIBAFKJDJF);
			}
		}
	}

	[CompilerGenerated]
	private void GANFBMLLGCK(BarrackTrainingTimelineBase.PNBBIBINLHI LPLGPNHPBFK, BarrackTimelineManager.FJDHLMIJDGC DHFKMBNCLCI)
	{
		switch (LPLGPNHPBFK)
		{
		case BarrackTrainingTimelineBase.PNBBIBINLHI.Training:
			switch (DHFKMBNCLCI)
			{
			case BarrackTimelineManager.FJDHLMIJDGC.Started:
				if (!PJOKPBJCEIJ.AAODPFINEII((uint)HFFBNOLPGEK.IHCHOJFOAAJ))
				{
					NJOOMDJPOKC lCHDHKPOFMB2 = new NJOOMDJPOKC
					{
						BDFBENAMIND = OGEBCOFCCGH.LLDEHOCFBLH.Break,
						KMCHOBEKBMD = NOMHCGKFOFA
					};
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UITrainingSkipPanel, lCHDHKPOFMB2);
				}
				break;
			case BarrackTimelineManager.FJDHLMIJDGC.WillEnd:
				if (Singleton<KOOODOBOGBA>.Instance.IPKNLKNMNGD(LODPNJFOIBN.UITrainingSkipPanel))
				{
					Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UITrainingSkipPanel);
				}
				break;
			}
			break;
		case BarrackTrainingTimelineBase.PNBBIBINLHI.Ending:
			if (DHFKMBNCLCI == BarrackTimelineManager.FJDHLMIJDGC.Started)
			{
				MJBNDCCJHAL lCHDHKPOFMB = new MJBNDCCJHAL
				{
					OMPKIALFHKL = (uint)HFFBNOLPGEK.IHCHOJFOAAJ,
					HCPHHBEOLJF = () =>
					{
						PJOKPBJCEIJ.CLNMLMOIBKC((uint)HFFBNOLPGEK.IHCHOJFOAAJ);
						JCPJAFPFHAE.EDLGKFPBLLK();
						POBLNPKBBMH = false;
						BarrackHelper.NKMDEEJLBJH.EKELMLFAEFL();
					}
				};
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrBreakDialogV3, lCHDHKPOFMB);
				HNIFHEFMIMH();
			}
			break;
		}
	}

	private void NOMHCGKFOFA()
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xF0*/;
	}

	private void GLCDCPGIHHD()
	{
		Action<BarrackTrainingTimelineBase.PNBBIBINLHI, BarrackTimelineManager.FJDHLMIJDGC> jJKNCOLEFOO = (BarrackTrainingTimelineBase.PNBBIBINLHI LPLGPNHPBFK, BarrackTimelineManager.FJDHLMIJDGC DHFKMBNCLCI) =>
		{
			switch (LPLGPNHPBFK)
			{
			case BarrackTrainingTimelineBase.PNBBIBINLHI.Training:
				switch (DHFKMBNCLCI)
				{
				case BarrackTimelineManager.FJDHLMIJDGC.Started:
					if (!PJOKPBJCEIJ.AAODPFINEII((uint)HFFBNOLPGEK.IHCHOJFOAAJ))
					{
						NJOOMDJPOKC lCHDHKPOFMB2 = new NJOOMDJPOKC
						{
							BDFBENAMIND = OGEBCOFCCGH.LLDEHOCFBLH.Break,
							KMCHOBEKBMD = NOMHCGKFOFA
						};
						Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UITrainingSkipPanel, lCHDHKPOFMB2);
					}
					break;
				case BarrackTimelineManager.FJDHLMIJDGC.WillEnd:
					if (Singleton<KOOODOBOGBA>.Instance.IPKNLKNMNGD(LODPNJFOIBN.UITrainingSkipPanel))
					{
						Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UITrainingSkipPanel);
					}
					break;
				}
				break;
			case BarrackTrainingTimelineBase.PNBBIBINLHI.Ending:
				if (DHFKMBNCLCI == BarrackTimelineManager.FJDHLMIJDGC.Started)
				{
					MJBNDCCJHAL lCHDHKPOFMB = new MJBNDCCJHAL
					{
						OMPKIALFHKL = (uint)HFFBNOLPGEK.IHCHOJFOAAJ,
						HCPHHBEOLJF = () =>
						{
							PJOKPBJCEIJ.CLNMLMOIBKC((uint)HFFBNOLPGEK.IHCHOJFOAAJ);
							JCPJAFPFHAE.EDLGKFPBLLK();
							POBLNPKBBMH = false;
							BarrackHelper.NKMDEEJLBJH.EKELMLFAEFL();
						}
					};
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrBreakDialogV3, lCHDHKPOFMB);
					HNIFHEFMIMH();
				}
				break;
			}
		};
		POBLNPKBBMH = true;
		BarrackHelper.NKMDEEJLBJH.LNCECJOKICP(HFFBNOLPGEK, jJKNCOLEFOO);
	}

	public bool NFPCBJLKFBL()
	{
		Transform iIOABMACGMK = IIOABMACGMK;
		if (iIOABMACGMK == null)
		{
			return false;
		}
		return iIOABMACGMK.gameObject.activeSelf;
	}

	public void GPOJEDNBGIM(bool ECACABAAFDJ)
	{
		if (ECACABAAFDJ)
		{
			EBPOFLJGDIC.GPOJEDNBGIM(KCFGFLILBMM);
		}
		else
		{
			EBPOFLJGDIC.BKHIIOLAPEG(KCFGFLILBMM);
		}
	}

	private void OHFINPJHGHO()
	{
		OOBMAFNFHCM();
		BLBEHBMAEJK();
	}

	public void PKBKGFGNFBL(EOICOPLMKAL HFFBNOLPGEK)
	{
		this.HFFBNOLPGEK = HFFBNOLPGEK;
	}

	[CompilerGenerated]
	private void OKGIILGENJB()
	{
		PJOKPBJCEIJ.CLNMLMOIBKC((uint)HFFBNOLPGEK.IHCHOJFOAAJ);
		JCPJAFPFHAE.EDLGKFPBLLK();
		POBLNPKBBMH = false;
		BarrackHelper.NKMDEEJLBJH.EKELMLFAEFL();
	}

	public void OJDMFPFOFLO(Action JJKNCOLEFOO)
	{
		IJCFKDHAEMM = JJKNCOLEFOO;
	}

	public bool NCHMMOFLNFG()
	{
		return POBLNPKBBMH;
	}

	public void OOBMAFNFHCM()
	{
		foreach (MJHJCPICCOD item in BKOOJKNPMNK)
		{
			item?.MHEEICBDOEE();
		}
		BKOOJKNPMNK.Clear();
		foreach (BKECPHEFIFD item2 in IEEDIPHGPFC)
		{
			item2?.MHEEICBDOEE();
		}
		IEEDIPHGPFC.Clear();
		if (HFFBNOLPGEK != null && HFFBNOLPGEK.DBJLGPHOJAF != null)
		{
			NDFELDJKECK.text = HFFBNOLPGEK.DBJLGPHOJAF.OMNHKBIKLIE.ToString();
		}
		EMCDCOACBCG();
		NICECAHCJLA();
		CLIEFOEBIMK();
		HNOJHDJADGE.interactable = true;
	}

	[CompilerGenerated]
	private void MJJDDDGMCMH(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO != -1000001)
		{
			HNOJHDJADGE.interactable = true;
			return;
		}
		uint num = Singleton<AccountNetCmdHandler>.Instance.LBBACKBAOLM;
		switch (num)
		{
		case 0u:
			if (PJOKPBJCEIJ.FPDPDEMMJGB((uint)HFFBNOLPGEK.IHCHOJFOAAJ))
			{
				GLCDCPGIHHD();
			}
			else
			{
				HKHDCBCIDFE();
			}
			break;
		case 1u:
			HKHDCBCIDFE();
			break;
		case 2u:
			GLCDCPGIHHD();
			break;
		default:
			LoggerHelper.Error("OnClickStartBreak AccountNetCmdHandler.BarrackSkip 未定义的类型" + num);
			break;
		}
		IJCFKDHAEMM?.Invoke();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		NDFELDJKECK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumAfter");
		JHLCGCEPODD = EBPOFLJGDIC.GMBACJEEACH<Component>("mText_Max");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		KOAOKFEEHHA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpItem");
		HNOJHDJADGE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mScrollListChild_BtnConfirm");
		PBNABNDLAND = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mBtn_ConsumeItem");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		KCFGFLILBMM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PsNavGrid");
		NAEHDGMNKHE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PsConfirm");
	}

	private void HKHDCBCIDFE()
	{
		Action<BarrackTrainingTimelineBase.PNBBIBINLHI, BarrackTimelineManager.FJDHLMIJDGC> jJKNCOLEFOO = (BarrackTrainingTimelineBase.PNBBIBINLHI LPLGPNHPBFK, BarrackTimelineManager.FJDHLMIJDGC DHFKMBNCLCI) =>
		{
			if (LPLGPNHPBFK == BarrackTrainingTimelineBase.PNBBIBINLHI.Ending && DHFKMBNCLCI == BarrackTimelineManager.FJDHLMIJDGC.Started)
			{
				MJBNDCCJHAL lCHDHKPOFMB = new MJBNDCCJHAL
				{
					OMPKIALFHKL = (uint)HFFBNOLPGEK.IHCHOJFOAAJ,
					HCPHHBEOLJF = () =>
					{
						JCPJAFPFHAE.EDLGKFPBLLK();
						POBLNPKBBMH = false;
						BarrackHelper.NKMDEEJLBJH.EKELMLFAEFL();
					}
				};
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrBreakDialogV3, lCHDHKPOFMB);
				HNIFHEFMIMH();
			}
		};
		POBLNPKBBMH = true;
		BarrackHelper.NKMDEEJLBJH.BPCLJDOEMON(HFFBNOLPGEK, jJKNCOLEFOO);
	}

	private void CBNHIAGIGNK()
	{
		foreach (MJHJCPICCOD item in BKOOJKNPMNK)
		{
			item?.MHEEICBDOEE();
		}
		BKOOJKNPMNK.Clear();
		foreach (BKECPHEFIFD item2 in IEEDIPHGPFC)
		{
			item2?.MHEEICBDOEE();
		}
		IEEDIPHGPFC.Clear();
	}

	public void FCHGPGONDMM(bool KGLHBNLBMMA)
	{
		GameObject gameObject = IIOABMACGMK.gameObject;
		if (gameObject.activeSelf != KGLHBNLBMMA)
		{
			GPOJEDNBGIM(KGLHBNLBMMA);
			gameObject.EJIOKCJNFOL(KGLHBNLBMMA);
			if (KGLHBNLBMMA)
			{
				OHFINPJHGHO();
			}
			else
			{
				CBNHIAGIGNK();
			}
		}
	}

	private void BLBEHBMAEJK()
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEA*/;
	}

	private void HNIFHEFMIMH()
	{
		if (HFFBNOLPGEK == null)
		{
			return;
		}
		KDBMMHFJHPO dataById = LKPKEOCIFAI.JGDKEIMBOJE.GetDataById(HFFBNOLPGEK.DHHOFLAJEIH);
		if (dataById != null)
		{
			AEKFOBHKCNL dataById2 = LKPKEOCIFAI.PJFPNMEHFBF.GetDataById(dataById.BLFHCKIEJKM);
			int num = (int)HFFBNOLPGEK.PBAAJKLCKNC.MJIONNECADD;
			if (dataById2 != null && num > 1 && dataById2.PFBLBBHBGOJ.Length > num - 2)
			{
				CGBMGEDJEOK.GIHGGCIHBLK((int)dataById2.PFBLBBHBGOJ[num - 2]);
			}
		}
	}

	[CompilerGenerated]
	private void KBALCFBCHHJ()
	{
		JCPJAFPFHAE.EDLGKFPBLLK();
		POBLNPKBBMH = false;
		BarrackHelper.NKMDEEJLBJH.EKELMLFAEFL();
	}
}
