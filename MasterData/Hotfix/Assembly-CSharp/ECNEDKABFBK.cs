using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ECNEDKABFBK
{
	[CompilerGenerated]
	private sealed class OAAFGDIICKH
	{
		public ECNEDKABFBK _003C_003E4__this;

		public int slotIndex;

		internal void PNEJKPGFCEC(object o)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(_003C_003E4__this.FAALMOIFKAC.transform.GetComponent<RectTransform>());
			_003C_003E4__this.FOLEHCGGDKH.BAKMEAMJNJG(slotIndex - 1, IBNEEGGFFAD: false);
		}

		public OAAFGDIICKH()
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

	private JJDGINJBNHK JCPJAFPFHAE;

	private bool POBLNPKBBMH;

	private EOICOPLMKAL HFFBNOLPGEK;

	private List<NINPLIKMAFG> NNCMBPKAGKK = new List<NINPLIKMAFG>();

	private List<NINPLIKMAFG> FIEHNFHOPDN = new List<NINPLIKMAFG>();

	private List<NINPLIKMAFG> LILGJPAJGDO = new List<NINPLIKMAFG>();

	private Action IJCFKDHAEMM;

	private ELFHGMIKNKC EFAIGMCHBIF;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text EDJIKMHPNBM;

	private ScrollListChild FAALMOIFKAC;

	private GFButton HNOJHDJADGE;

	private ScrollRectWrap FOLEHCGGDKH;

	private RectTransform NGAHDLCHJLE;

	private VerticalLayoutGroup DKOCJHNKGMP;

	private GFButton PBNABNDLAND;

	private Button CIKKCIPAHDL;

	private void EJMNGAJDLED()
	{
		Action<BarrackTrainingTimelineBase.PNBBIBINLHI, BarrackTimelineManager.FJDHLMIJDGC> jJKNCOLEFOO = (BarrackTrainingTimelineBase.PNBBIBINLHI LPLGPNHPBFK, BarrackTimelineManager.FJDHLMIJDGC DHFKMBNCLCI) =>
		{
			switch (LPLGPNHPBFK)
			{
			case BarrackTrainingTimelineBase.PNBBIBINLHI.Training:
				switch (DHFKMBNCLCI)
				{
				case BarrackTimelineManager.FJDHLMIJDGC.Started:
					if (!PJOKPBJCEIJ.GAPOGDHBFJD((uint)HFFBNOLPGEK.IHCHOJFOAAJ))
					{
						NJOOMDJPOKC lCHDHKPOFMB2 = new NJOOMDJPOKC
						{
							BDFBENAMIND = OGEBCOFCCGH.LLDEHOCFBLH.LevelUp,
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
					BAOLEEPKBFD lCHDHKPOFMB = new BAOLEEPKBFD
					{
						OMPKIALFHKL = (uint)HFFBNOLPGEK.IHCHOJFOAAJ,
						HCPHHBEOLJF = () =>
						{
							PJOKPBJCEIJ.OCPMKKBEJGI((uint)HFFBNOLPGEK.IHCHOJFOAAJ);
							JCPJAFPFHAE.EDLGKFPBLLK();
							POBLNPKBBMH = false;
							BarrackHelper.NKMDEEJLBJH.EKELMLFAEFL();
						}
					};
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrLevelUpDialogV3, lCHDHKPOFMB);
					HILMDINKNON();
				}
				break;
			}
		};
		POBLNPKBBMH = true;
		BarrackHelper.NKMDEEJLBJH.OCDDFHLJECI(HFFBNOLPGEK, jJKNCOLEFOO);
	}

	[CompilerGenerated]
	private void NPPPBPMAHPP(BarrackTrainingTimelineBase.PNBBIBINLHI LPLGPNHPBFK, BarrackTimelineManager.FJDHLMIJDGC DHFKMBNCLCI)
	{
		switch (LPLGPNHPBFK)
		{
		case BarrackTrainingTimelineBase.PNBBIBINLHI.Training:
			switch (DHFKMBNCLCI)
			{
			case BarrackTimelineManager.FJDHLMIJDGC.Started:
				if (!PJOKPBJCEIJ.GAPOGDHBFJD((uint)HFFBNOLPGEK.IHCHOJFOAAJ))
				{
					NJOOMDJPOKC lCHDHKPOFMB2 = new NJOOMDJPOKC
					{
						BDFBENAMIND = OGEBCOFCCGH.LLDEHOCFBLH.LevelUp,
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
				BAOLEEPKBFD lCHDHKPOFMB = new BAOLEEPKBFD
				{
					OMPKIALFHKL = (uint)HFFBNOLPGEK.IHCHOJFOAAJ,
					HCPHHBEOLJF = () =>
					{
						PJOKPBJCEIJ.OCPMKKBEJGI((uint)HFFBNOLPGEK.IHCHOJFOAAJ);
						JCPJAFPFHAE.EDLGKFPBLLK();
						POBLNPKBBMH = false;
						BarrackHelper.NKMDEEJLBJH.EKELMLFAEFL();
					}
				};
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrLevelUpDialogV3, lCHDHKPOFMB);
				HILMDINKNON();
			}
			break;
		}
	}

	private List<NINPLIKMAFG> PJMGBOIGABG(int CCFNJIAIHMB, float KLCPEBDGJAM)
	{
		List<NINPLIKMAFG> list = new List<NINPLIKMAFG>();
		for (int i = 1; i <= CCFNJIAIHMB; i++)
		{
			NINPLIKMAFG nINPLIKMAFG = new NINPLIKMAFG(FAALMOIFKAC.GHHMGPGKEBD());
			nINPLIKMAFG.PKBKGFGNFBL(-1, -1);
			nINPLIKMAFG.DGGKOILCEBJ(0f);
			nINPLIKMAFG.EPGMLKMFJHP(KLCPEBDGJAM);
			list.Add(nINPLIKMAFG);
		}
		return list;
	}

	private void OHFINPJHGHO()
	{
		OOBMAFNFHCM();
		BLBEHBMAEJK();
	}

	private void BLBEHBMAEJK()
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEA*/;
	}

	private void NOMHCGKFOFA()
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xF0*/;
	}

	private void LODNKPAEEKB(int FEAHIKAGNMM)
	{
		bool flag = Singleton<HGEHPKLBIDM>.Instance.IHKJMAOKMFO((uint)HFFBNOLPGEK.IHCHOJFOAAJ, (uint)FEAHIKAGNMM, PPOJMAGOLPL: false);
		HNOJHDJADGE.EJIOKCJNFOL(flag);
		NGAHDLCHJLE.EJIOKCJNFOL(!flag);
	}

	private void NAGKJHMEFBB(int JFDBEBMJNEE)
	{
		KALNDCABCFF(JFDBEBMJNEE + 1);
	}

	public bool NCHMMOFLNFG()
	{
		return POBLNPKBBMH;
	}

	private (long, long) JCJMFPNCPMH(int BCKJAFJBHIA)
	{
		long item = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(25u, 0L);
		long num = 0L;
		for (int i = HFFBNOLPGEK.JJDBINEHHEK + 1; i <= BCKJAFJBHIA; i++)
		{
			DNBMAADLBOI dataById = LKPKEOCIFAI.JIMNOFFHLPD.GetDataById(i);
			if (dataById != null)
			{
				num += dataById.GOLBJICPKEE;
			}
		}
		return (item, num);
	}

	private NINPLIKMAFG GFEPFLFDOEE()
	{
		foreach (NINPLIKMAFG item in FIEHNFHOPDN)
		{
			if (item.JOCCKNHMDJA())
			{
				return item;
			}
		}
		return null;
	}

	public void JBGBFBDDKBI()
	{
		NINPLIKMAFG nINPLIKMAFG = GFEPFLFDOEE();
		if (nINPLIKMAFG == null)
		{
			LoggerHelper.Error("RefreshItemCountByCurFocusLevel 没有选中的Slot?");
		}
		else
		{
			MKKHLJBCEAH(HFFBNOLPGEK.JJDBINEHHEK + nINPLIKMAFG.CMHGEDJMCAC());
		}
	}

	[CompilerGenerated]
	private void HPJKMDOBKMH()
	{
		PJOKPBJCEIJ.OCPMKKBEJGI((uint)HFFBNOLPGEK.IHCHOJFOAAJ);
		JCPJAFPFHAE.EDLGKFPBLLK();
		POBLNPKBBMH = false;
		BarrackHelper.NKMDEEJLBJH.EKELMLFAEFL();
	}

	[CompilerGenerated]
	private void EJGNCLFNHII(BarrackTrainingTimelineBase.PNBBIBINLHI LPLGPNHPBFK, BarrackTimelineManager.FJDHLMIJDGC DHFKMBNCLCI)
	{
		if (LPLGPNHPBFK == BarrackTrainingTimelineBase.PNBBIBINLHI.Ending && DHFKMBNCLCI == BarrackTimelineManager.FJDHLMIJDGC.Started)
		{
			BAOLEEPKBFD lCHDHKPOFMB = new BAOLEEPKBFD
			{
				OMPKIALFHKL = (uint)HFFBNOLPGEK.IHCHOJFOAAJ,
				HCPHHBEOLJF = () =>
				{
					JCPJAFPFHAE.EDLGKFPBLLK();
					POBLNPKBBMH = false;
					BarrackHelper.NKMDEEJLBJH.EKELMLFAEFL();
				}
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrLevelUpDialogV3, lCHDHKPOFMB);
			HILMDINKNON();
		}
	}

	public void FCHGPGONDMM(bool KGLHBNLBMMA)
	{
		GameObject gameObject = IIOABMACGMK.gameObject;
		if (gameObject.activeSelf != KGLHBNLBMMA)
		{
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

	private void CBNHIAGIGNK()
	{
		IPNLHHCMBLE(NNCMBPKAGKK);
		IPNLHHCMBLE(FIEHNFHOPDN);
		IPNLHHCMBLE(LILGJPAJGDO);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		EDJIKMHPNBM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ItemNum");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		HNOJHDJADGE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mScrollListChild_BtnConfirm");
		FOLEHCGGDKH = EBPOFLJGDIC.GMBACJEEACH<ScrollRectWrap>("mScrollRectWrap");
		NGAHDLCHJLE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Locked");
		DKOCJHNKGMP = EBPOFLJGDIC.GMBACJEEACH<VerticalLayoutGroup>("mLayoutGroup");
		PBNABNDLAND = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ConsumeItem");
		CIKKCIPAHDL = EBPOFLJGDIC.GMBACJEEACH<Button>("mPs_Confirm");
	}

	private void IPNLHHCMBLE(List<NINPLIKMAFG> JPFCMHEDDEJ)
	{
		foreach (NINPLIKMAFG item in JPFCMHEDDEJ)
		{
			item?.MHEEICBDOEE();
		}
		JPFCMHEDDEJ.Clear();
	}

	[CompilerGenerated]
	private void LONEIJAMMLI()
	{
		JCPJAFPFHAE.EDLGKFPBLLK();
		POBLNPKBBMH = false;
		BarrackHelper.NKMDEEJLBJH.EKELMLFAEFL();
	}

	public void OOBMAFNFHCM()
	{
		OAAFGDIICKH CS_0024_003C_003E8__locals5 = new OAAFGDIICKH();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		IPNLHHCMBLE(NNCMBPKAGKK);
		IPNLHHCMBLE(FIEHNFHOPDN);
		IPNLHHCMBLE(LILGJPAJGDO);
		if (HFFBNOLPGEK != null)
		{
			uint cCFNJIAIHMB = 0u;
			if (HFFBNOLPGEK.LNAPAONAFNB > HFFBNOLPGEK.JJDBINEHHEK)
			{
				cCFNJIAIHMB = HFFBNOLPGEK.LNAPAONAFNB - HFFBNOLPGEK.JJDBINEHHEK;
			}
			NNCMBPKAGKK = PJMGBOIGABG(1, 115f);
			FIEHNFHOPDN = DEDDDBDEDGO(cCFNJIAIHMB);
			LILGJPAJGDO = PJMGBOIGABG(1, 95f);
			LayoutRebuilder.ForceRebuildLayoutImmediate(FAALMOIFKAC.transform.GetComponent<RectTransform>());
			int num = ADDAJNEPMFF();
			CS_0024_003C_003E8__locals5.slotIndex = num - HFFBNOLPGEK.JJDBINEHHEK;
			EFAIGMCHBIF?.OFCHJEBIIKP();
			EFAIGMCHBIF = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(10, (object o) =>
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(CS_0024_003C_003E8__locals5._003C_003E4__this.FAALMOIFKAC.transform.GetComponent<RectTransform>());
				CS_0024_003C_003E8__locals5._003C_003E4__this.FOLEHCGGDKH.BAKMEAMJNJG(CS_0024_003C_003E8__locals5.slotIndex - 1, IBNEEGGFFAD: false);
			});
			HNOJHDJADGE.interactable = true;
		}
	}

	private List<NINPLIKMAFG> DEDDDBDEDGO(uint CCFNJIAIHMB)
	{
		List<NINPLIKMAFG> list = new List<NINPLIKMAFG>();
		for (int i = 1; i <= CCFNJIAIHMB; i++)
		{
			NINPLIKMAFG nINPLIKMAFG = new NINPLIKMAFG(FAALMOIFKAC.GHHMGPGKEBD());
			nINPLIKMAFG.PKBKGFGNFBL(i, HFFBNOLPGEK.JJDBINEHHEK + i);
			list.Add(nINPLIKMAFG);
		}
		return list;
	}

	[CompilerGenerated]
	private void OKHBDMGEEKN(int FBALCCPOKGO)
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
			if (PJOKPBJCEIJ.ADNJNOPELKE((uint)HFFBNOLPGEK.IHCHOJFOAAJ))
			{
				EJMNGAJDLED();
			}
			else
			{
				CLHJCPPOBKE();
			}
			break;
		case 1u:
			CLHJCPPOBKE();
			break;
		case 2u:
			EJMNGAJDLED();
			break;
		default:
			LoggerHelper.Error("OnClickStartTraining AccountNetCmdHandler.BarrackSkip 未定义的类型" + num);
			break;
		}
		IJCFKDHAEMM?.Invoke();
	}

	private void HILMDINKNON()
	{
		if (HFFBNOLPGEK == null)
		{
			return;
		}
		KDBMMHFJHPO dataById = LKPKEOCIFAI.JGDKEIMBOJE.GetDataById(HFFBNOLPGEK.DHHOFLAJEIH);
		if (dataById != null)
		{
			AEKFOBHKCNL dataById2 = LKPKEOCIFAI.PJFPNMEHFBF.GetDataById(dataById.BLFHCKIEJKM);
			if (dataById2 != null)
			{
				CGBMGEDJEOK.GIHGGCIHBLK((int)dataById2.PBNLALKEMDC);
			}
		}
	}

	private void GJEDCNPPNAG(GameObject PJIBLJBPEAO)
	{
		NINPLIKMAFG nINPLIKMAFG = GFEPFLFDOEE();
		if (nINPLIKMAFG == null)
		{
			LoggerHelper.Error("没有聚焦的Slot?, 遇到请联系程序!!!!");
			int dAPLHMPBLLP = ADDAJNEPMFF() - HFFBNOLPGEK.JJDBINEHHEK;
			KALNDCABCFF(dAPLHMPBLLP);
			return;
		}
		int num = nINPLIKMAFG.ELDHIKJAECJ();
		(long, long) tuple = JCJMFPNCPMH(num);
		long item = tuple.Item1;
		long item2 = tuple.Item2;
		item2 -= HFFBNOLPGEK.LDGIGHCJCIM;
		if (item < item2)
		{
			NLMJDPDDGON.JLKLAKGIIAK(LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(25L), 0, BIOLIGKLMKG: true, NHFOLONOJIO: false, 0uL);
			return;
		}
		HNOJHDJADGE.interactable = false;
		Singleton<HGEHPKLBIDM>.Instance.NENHKMFJCPG((uint)HFFBNOLPGEK.IHCHOJFOAAJ, (uint)num, (int FBALCCPOKGO) =>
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
					if (PJOKPBJCEIJ.ADNJNOPELKE((uint)HFFBNOLPGEK.IHCHOJFOAAJ))
					{
						EJMNGAJDLED();
					}
					else
					{
						CLHJCPPOBKE();
					}
					break;
				case 1u:
					CLHJCPPOBKE();
					break;
				case 2u:
					EJMNGAJDLED();
					break;
				default:
					LoggerHelper.Error("OnClickStartTraining AccountNetCmdHandler.BarrackSkip 未定义的类型" + num2);
					break;
				}
				IJCFKDHAEMM?.Invoke();
			}
		});
	}

	public ECNEDKABFBK(Transform IIHMKDNGOAA, JJDGINJBNHK JCPJAFPFHAE)
	{
		this.JCPJAFPFHAE = JCPJAFPFHAE;
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(HNOJHDJADGE).onClick = GJEDCNPPNAG;
		MHCKECCEIAH.DCCGIKDBLPO(PBNABNDLAND).onClick = (GameObject go) =>
		{
			NLMJDPDDGON.JLKLAKGIIAK(HOMJKCMHFCE.OMFPOKKFHHO(25L), 0, BIOLIGKLMKG: true, NHFOLONOJIO: false, 0uL);
		};
		FOLEHCGGDKH.LPGHBBNLIFA();
		FOLEHCGGDKH.NAGKJHMEFBB += NAGKJHMEFBB;
		POBLNPKBBMH = false;
	}

	private void KALNDCABCFF(int DAPLHMPBLLP)
	{
		if (DAPLHMPBLLP <= 0 || DAPLHMPBLLP > FIEHNFHOPDN.Count)
		{
			return;
		}
		NINPLIKMAFG nINPLIKMAFG = GFEPFLFDOEE();
		int num = -1;
		if (nINPLIKMAFG != null)
		{
			num = nINPLIKMAFG.CMHGEDJMCAC();
			if (DAPLHMPBLLP == num)
			{
				return;
			}
			nINPLIKMAFG.DDAHMDJLEBF();
		}
		NINPLIKMAFG nINPLIKMAFG2 = FIEHNFHOPDN.get_Item(DAPLHMPBLLP - 1);
		if (nINPLIKMAFG2 != null)
		{
			nINPLIKMAFG2.BHKOIFOOOLB();
			JHPAEILLHII(num, nINPLIKMAFG2.CMHGEDJMCAC());
		}
	}

	public void MHEEICBDOEE()
	{
		HFFBNOLPGEK = null;
		IPNLHHCMBLE(NNCMBPKAGKK);
		IPNLHHCMBLE(FIEHNFHOPDN);
		IPNLHHCMBLE(LILGJPAJGDO);
		FOLEHCGGDKH.NAGKJHMEFBB -= NAGKJHMEFBB;
		IJCFKDHAEMM = null;
		EFAIGMCHBIF?.OFCHJEBIIKP();
		EFAIGMCHBIF = null;
	}

	public bool NFPCBJLKFBL()
	{
		if (IIOABMACGMK == null)
		{
			return false;
		}
		return IIOABMACGMK.gameObject.activeSelf;
	}

	private int ADDAJNEPMFF()
	{
		int num = Singleton<HGEHPKLBIDM>.Instance.MIGNLDNEMJJ((uint)HFFBNOLPGEK.IHCHOJFOAAJ);
		if (num == HFFBNOLPGEK.JJDBINEHHEK)
		{
			return HFFBNOLPGEK.JJDBINEHHEK + 1;
		}
		return num;
	}

	private void MKKHLJBCEAH(int BCKJAFJBHIA)
	{
		(long, long) tuple = JCJMFPNCPMH(BCKJAFJBHIA);
		long item = tuple.Item1;
		long item2 = tuple.Item2;
		item2 -= HFFBNOLPGEK.LDGIGHCJCIM;
		string text = MHCKECCEIAH.DCGHMCOFJIE((int)item);
		string text2 = MHCKECCEIAH.DCGHMCOFJIE((int)item2);
		if (item < item2)
		{
			EDJIKMHPNBM.text = "<color=#FF5E41>" + text + "</color>/" + text2;
		}
		else
		{
			EDJIKMHPNBM.text = text + "/" + text2;
		}
	}

	public void OJDMFPFOFLO(Action JJKNCOLEFOO)
	{
		IJCFKDHAEMM = JJKNCOLEFOO;
	}

	private void JHPAEILLHII(int JLILOHMHILB, int MAAAEGGLGON)
	{
		MKKHLJBCEAH(HFFBNOLPGEK.JJDBINEHHEK + MAAAEGGLGON);
		LODNKPAEEKB(HFFBNOLPGEK.JJDBINEHHEK + MAAAEGGLGON);
	}

	private void CLHJCPPOBKE()
	{
		Action<BarrackTrainingTimelineBase.PNBBIBINLHI, BarrackTimelineManager.FJDHLMIJDGC> jJKNCOLEFOO = (BarrackTrainingTimelineBase.PNBBIBINLHI LPLGPNHPBFK, BarrackTimelineManager.FJDHLMIJDGC DHFKMBNCLCI) =>
		{
			if (LPLGPNHPBFK == BarrackTrainingTimelineBase.PNBBIBINLHI.Ending && DHFKMBNCLCI == BarrackTimelineManager.FJDHLMIJDGC.Started)
			{
				BAOLEEPKBFD lCHDHKPOFMB = new BAOLEEPKBFD
				{
					OMPKIALFHKL = (uint)HFFBNOLPGEK.IHCHOJFOAAJ,
					HCPHHBEOLJF = () =>
					{
						JCPJAFPFHAE.EDLGKFPBLLK();
						POBLNPKBBMH = false;
						BarrackHelper.NKMDEEJLBJH.EKELMLFAEFL();
					}
				};
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrLevelUpDialogV3, lCHDHKPOFMB);
				HILMDINKNON();
			}
		};
		POBLNPKBBMH = true;
		BarrackHelper.NKMDEEJLBJH.EIKMKGDHDGJ(HFFBNOLPGEK, jJKNCOLEFOO);
	}

	public void PKBKGFGNFBL(EOICOPLMKAL HFFBNOLPGEK)
	{
		this.HFFBNOLPGEK = HFFBNOLPGEK;
	}
}
