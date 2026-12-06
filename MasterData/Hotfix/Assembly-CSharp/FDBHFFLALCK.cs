using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Activities.ActivityKittyCafe;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using LogEngine;
using Sirenix.Utilities;
using UnityEngine;

public class FDBHFFLALCK : Singleton<FDBHFFLALCK>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct NFLMIIKPELK
	{
		public bool ticketRedPoint;

		public bool isChallengeStageRed;

		public bool canShowRedMental;
	}

	[CompilerGenerated]
	private sealed class NGLIALFILPL
	{
		public uint activityCfgId;

		public uint entranceId;

		internal void JEODOHFLJJO(int errorcodeno)
		{
			if (errorcodeno == -1000001)
			{
				AGEJJEAHINA.BGHHJMKEFMD lCHDHKPOFMB = new AGEJJEAHINA.BGHHJMKEFMD(activityCfgId, entranceId);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIShootEnterPanel, lCHDHKPOFMB);
			}
		}

		public NGLIALFILPL()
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

	[CompilerGenerated]
	private sealed class GPIKLNIAKPN
	{
		public uint MNgameId;

		internal void KNEOIEAFEFH(int errCode)
		{
			if (errCode == -1000001)
			{
				Singleton<JBNKCOEAHKC>.Instance.KJCIKGFCDEP = MNgameId;
				Singleton<GOLDJKONGCB>.Instance.HIEEPMPIBJD();
				Singleton<GOLDJKONGCB>.Instance.MGOPBLGIHCE = Singleton<JBNKCOEAHKC>.Instance.EDFGEJADKBM;
				Singleton<JBNKCOEAHKC>.Instance.IAJDKKFMHPP(MNgameId);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDoodleJumpEnterPanel);
			}
		}

		public GPIKLNIAKPN()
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

	private CDPIKJODCFN.CJOBGLMBHBN JJJMNIECKPK;

	private uint NHHOCIHHOKK;

	private Dictionary<uint, DBELMPEEFOP> GKBBEPKFLNB = new Dictionary<uint, DBELMPEEFOP>();

	private Dictionary<uint, MapField<uint, bool>> NOPCFHDMBCE = new Dictionary<uint, MapField<uint, bool>>();

	public bool CENMJLHPMCO;

	private bool JKCPFIPLPFL = true;

	public CDPIKJODCFN.CJOBGLMBHBN AGNOCCEFBDN => JJJMNIECKPK;

	public uint FKGAHJNLFDI
	{
		get
		{
			return NHHOCIHHOKK;
		}
		set
		{
			NHHOCIHHOKK = value;
		}
	}

	public bool DGJMKNMIMIL => CENMJLHPMCO;

	public bool PLDMAJBJMHD => JKCPFIPLPFL;

	public bool GDMHBEJLJMF(uint CALMBONCKAC, uint GMJJHOCHBMC)
	{
		if (!NOPCFHDMBCE.ContainsKey(CALMBONCKAC))
		{
			return false;
		}
		if (NOPCFHDMBCE.get_Item(CALMBONCKAC).ContainsKey(GMJJHOCHBMC))
		{
			return NOPCFHDMBCE.get_Item(CALMBONCKAC)[GMJJHOCHBMC];
		}
		return false;
	}

	public bool FJFFEFJBBGC(uint KDABBICNPDJ)
	{
		if (DEPOABEHIOM(KDABBICNPDJ))
		{
			return false;
		}
		DBELMPEEFOP dBELMPEEFOP = OOPABIJHGPA(KDABBICNPDJ);
		if (dBELMPEEFOP != null)
		{
			string key = Singleton<AccountNetCmdHandler>.Instance.GetUID() + "_UIActivityThemePreheatPanel";
			if (!PlayerPrefs.HasKey(key))
			{
				return true;
			}
			uint num = dBELMPEEFOP.JIPCCPADALL;
			int num2 = PlayerPrefs.GetInt(key);
			if (num != num2)
			{
				return true;
			}
		}
		if (!MCKFFJIIPNI(KDABBICNPDJ))
		{
			return IDPHGEIHKKK(KDABBICNPDJ);
		}
		return true;
	}

	public bool EGKOIPLPCNN(uint KDABBICNPDJ, uint OILOCBFJNAI, bool CCFOGINKHGI = true, bool OAEFANHMKGK = true)
	{
		if (IGKKBMEHGFP(KDABBICNPDJ, OILOCBFJNAI, out var KNPGPGKIGOM, out var _))
		{
			if (CCFOGINKHGI)
			{
				if (!long.TryParse(PlayerPrefs.GetString(KKOMGMOFCOL(KDABBICNPDJ, OILOCBFJNAI), ""), out var result))
				{
					return true;
				}
				FIIHKPPPKLA fIIHKPPPKLA = KNPGPGKIGOM;
				if (fIIHKPPPKLA == null)
				{
					KCGABDGICPG dataById = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(KDABBICNPDJ);
					fIIHKPPPKLA = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(dataById.JCBIJCJMMHJ);
				}
				if (fIIHKPPPKLA == null)
				{
					return false;
				}
				if (result < fIIHKPPPKLA.EFEEKGFGNAF())
				{
					return true;
				}
			}
			switch (OILOCBFJNAI)
			{
			case 2001u:
			case 2002u:
			case 2003u:
			case 2004u:
			case 2005u:
			case 2006u:
			case 2007u:
			case 2008u:
			case 2009u:
			case 2010u:
			case 2011u:
			case 2012u:
			case 2013u:
			{
				KCGABDGICPG dataById2 = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(KDABBICNPDJ);
				MFNFLIEADHP dataById3 = LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(dataById2.FNFIJGALEAC);
				uint num = dataById3.JFGMAJNDNND[OILOCBFJNAI];
				AAINJJBBNDM dataById4 = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(num);
				NFLMIIKPELK nFLMIIKPELK = default;
				nFLMIIKPELK.canShowRedMental = false;
				HFHNELNBBGO dataById5 = LKPKEOCIFAI.DHOMDOHFFCD.GetDataById(dataById4.BJHIGAPDGBP);
				if (dataById5 == null)
				{
					dataById5 = LKPKEOCIFAI.DHOMDOHFFCD.GetDataById(dataById4.EKHBJHLEMNL);
				}
				RepeatedField<uint> repeatedField = dataById5?.BJHIGAPDGBP;
				if (repeatedField != null)
				{
					repeatedField.Sort();
					for (int i = 0; i < repeatedField.Count; i++)
					{
						CNIHEGJDDHA dataById6 = LKPKEOCIFAI.JFCAOAOGKMG.GetDataById(repeatedField[i]);
						if (dataById6.PAPJDGEPNMB != 12)
						{
							continue;
						}
						OJKLJBHFLLF oJKLJBHFLLF = Singleton<ANLAMDLLMCM>.Instance.CJFEDHMKPEP(dataById6.IHCHOJFOAAJ);
						if (oJKLJBHFLLF != null && (oJKLJBHFLLF == null || oJKLJBHFLLF.IGAHIEELFOG > 0))
						{
							continue;
						}
						bool flag3 = true;
						for (int j = 0; j < dataById6.FHGHOBHELNK.Count; j++)
						{
							OJKLJBHFLLF oJKLJBHFLLF2 = Singleton<ANLAMDLLMCM>.Instance.CJFEDHMKPEP(dataById6.FHGHOBHELNK[j]);
							if (oJKLJBHFLLF2 == null)
							{
								flag3 = false;
							}
							else if (oJKLJBHFLLF2.IGAHIEELFOG <= 0)
							{
								flag3 = false;
							}
						}
						if (flag3)
						{
							nFLMIIKPELK.canShowRedMental = flag3;
							break;
						}
					}
				}
				nFLMIIKPELK.ticketRedPoint = false;
				if ((OILOCBFJNAI == 2004 || OILOCBFJNAI == 2008 || OILOCBFJNAI == 2010) && JKCPFIPLPFL && dataById3.IHKPHLFBMKJ.TryGetValue(11003u, out var value))
				{
					OIJFLKHENML dataById7 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(value);
					if (dataById7 != null && dataById7.FJOHFBDLKDH.Count > 2)
					{
						int num2 = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(value, MDNIILLFDAD: false, 0L);
						int num3 = dataById7.FJOHFBDLKDH[2];
						nFLMIIKPELK.ticketRedPoint = num2 >= num3;
					}
				}
				nFLMIIKPELK.isChallengeStageRed = false;
				if (OILOCBFJNAI == 2002 || OILOCBFJNAI == 2006 || OILOCBFJNAI == 2012)
				{
					List<CNIHEGJDDHA> list = HOMJKCMHFCE.DDIKJJEAFPH(dataById4.IHCHOJFOAAJ, EPDPIGGHLGA: false);
					for (int k = 0; k < list.Count; k++)
					{
						if (!Singleton<MGAKAMGODCN>.Instance.JHDOICONKEJ(list.get_Item(k), out var _) && Singleton<MGAKAMGODCN>.Instance.NPEFCCNHBEL(list.get_Item(k)))
						{
							nFLMIIKPELK.isChallengeStageRed = true;
							break;
						}
					}
				}
				bool result2 = false;
				if (dataById4 != null)
				{
					if (OILOCBFJNAI == 2001 || OILOCBFJNAI == 2005 || OILOCBFJNAI == 2011 || OILOCBFJNAI == 2013)
					{
						List<AAINJJBBNDM> list2 = dataById4.BIPPGFMJDIN();
						for (int l = 0; l < list2.Count; l++)
						{
							if (DFNKMACLKDK(list2.get_Item(l), ref nFLMIIKPELK))
							{
								result2 = true;
								break;
							}
						}
					}
					else if (DFNKMACLKDK(dataById4, ref nFLMIIKPELK))
					{
						result2 = true;
					}
				}
				return result2;
			}
			case 11002u:
			{
				KCGABDGICPG dataById13 = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(KDABBICNPDJ);
				MFNFLIEADHP dataById14 = LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(dataById13.FNFIJGALEAC);
				if (!dataById14.JFGMAJNDNND.ContainsKey(OILOCBFJNAI))
				{
					return false;
				}
				uint bOMMPOGHGMC2 = dataById14.JFGMAJNDNND[OILOCBFJNAI];
				return Singleton<MGAKAMGODCN>.Instance.DKOLPJCAEKI(bOMMPOGHGMC2);
			}
			case 11004u:
			{
				KCGABDGICPG dataById11 = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(KDABBICNPDJ);
				MFNFLIEADHP dataById12 = LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(dataById11.FNFIJGALEAC);
				if (!dataById12.JFGMAJNDNND.ContainsKey(OILOCBFJNAI))
				{
					return false;
				}
				uint bOMMPOGHGMC = dataById12.JFGMAJNDNND[OILOCBFJNAI];
				return Singleton<MGAKAMGODCN>.Instance.FPJGHBIFGGJ(bOMMPOGHGMC);
			}
			case 11001u:
				return false;
			case 20006u:
				return Singleton<IBNODCBIFKG>.Instance.HIIEBPJCGFN(KNPGPGKIGOM);
			case 20005u:
				return Singleton<NBEEPPJNIOP>.Instance.IHMONHDLMFI(KDABBICNPDJ, OILOCBFJNAI);
			case 23001u:
				return Singleton<JAIIJHEMOBD>.Instance.BFOEBIFAFKJ(KDABBICNPDJ);
			case 22001u:
				return Singleton<LMAIIFAKIDH>.Instance.IBJLGPDJCPN();
			case 22002u:
				return IOMBCJGCKNG.PGLNFHHPLKN();
			case 22003u:
				return Singleton<LMAIIFAKIDH>.Instance.IBJLGPDJCPN();
			case 21001u:
				if (!Singleton<JEJFJPOIEMN>.Instance.KCNBAOONAFK(KDABBICNPDJ))
				{
					return Singleton<JEJFJPOIEMN>.Instance.DGFOCJLKJCL(KDABBICNPDJ);
				}
				return true;
			case 21003u:
				return Singleton<HNODGCDADKL>.Instance.LBPHGDHHILG();
			case 21002u:
				return false;
			case 21004u:
				if (!Singleton<BDFHNBHCONP>.Instance.KCNIJFGPIBM())
				{
					return Singleton<BDFHNBHCONP>.Instance.POBHCHIHGAI();
				}
				return true;
			case 21005u:
			{
				KCGABDGICPG dataById10 = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(KDABBICNPDJ);
				if (LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(dataById10.FNFIJGALEAC).IHKPHLFBMKJ.TryGetValue(OILOCBFJNAI, out var value2))
				{
					return Singleton<JBNKCOEAHKC>.Instance.MKHOMKGKKHK(value2);
				}
				break;
			}
			case 24001u:
				return Singleton<GAIMAAJAEGN>.Instance.HIIEBPJCGFN(KDABBICNPDJ);
			case 24002u:
				return Singleton<IKLGPGLPCHM>.Instance.IBJLGPDJCPN();
			case 25001u:
				return Singleton<ELCLECKEIGP>.Instance.CKGLMFKGFCO();
			case 23002u:
				return Singleton<PODBCEGJJLE>.Instance.MKHOMKGKKHK();
			case 23003u:
				return Singleton<NALBPDCCJAH>.Instance.FIHBBJAHPIM();
			case 25002u:
			{
				bool flag4 = Singleton<ELCLECKEIGP>.Instance.BBGNBEDPCNH();
				return Singleton<ELCLECKEIGP>.Instance.ODGAAGFHIIL() | flag4;
			}
			case 26001u:
			{
				KCGABDGICPG dataById8 = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(KDABBICNPDJ);
				MFNFLIEADHP dataById9 = LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(dataById8.FNFIJGALEAC);
				if (!dataById9.JFGMAJNDNND.ContainsKey(OILOCBFJNAI))
				{
					return false;
				}
				if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Activity))
				{
					return false;
				}
				uint bBADBPKMNDA = dataById9.JFGMAJNDNND[OILOCBFJNAI];
				return Singleton<BNCAOIBMLMO>.Instance.FIHBBJAHPIM(bBADBPKMNDA) != 0;
			}
			case 27001u:
				return Singleton<DJPFBGFCPHG>.Instance.FIHBBJAHPIM(0u) != 0;
			case 28001u:
				if (!Singleton<OEFDBCLGLED>.Instance.OPFAIHIOACK())
				{
					return Singleton<OEFDBCLGLED>.Instance.ONPFDBNLCIB();
				}
				return true;
			case 29001u:
			{
				bool flag = Singleton<ELCLECKEIGP>.Instance.LMMGEHEBNBH();
				bool flag2 = Singleton<ELCLECKEIGP>.Instance.IFCIBAHAFED();
				return flag | flag2;
			}
			}
		}
		return false;
	}

	public void ONFBCPBJIOB()
	{
		MessageBox.KMAIKLFCPGD(HOMJKCMHFCE.OEFJKLGKDEC(270144), (object a) =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		}, null, MessageBox.MNHIMMPCGOE.eMidBtn);
	}

	public DBELMPEEFOP OOPABIJHGPA(uint LCHBIFICKIB)
	{
		if (GKBBEPKFLNB.ContainsKey(LCHBIFICKIB))
		{
			return GKBBEPKFLNB.get_Item(LCHBIFICKIB);
		}
		return null;
	}

	private void LMEHDDJLIHD(ONKLEECKIDM BPNAMLNEDMJ)
	{
		if (!NOPCFHDMBCE.ContainsKey(BPNAMLNEDMJ.FHIJJKLFAHG))
		{
			NOPCFHDMBCE.set_Item(BPNAMLNEDMJ.FHIJJKLFAHG, new MapField<uint, bool>());
		}
		MCIHNGKIJOG dataById = LKPKEOCIFAI.MFIHONGNCKB.GetDataById(BPNAMLNEDMJ.PCILPNCKCPP);
		if (dataById != null)
		{
			NOPCFHDMBCE.get_Item(BPNAMLNEDMJ.FHIJJKLFAHG)[dataById.LLHOLOLDGHL] = true;
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(CFPODFFLANF.SimCafeTakeWarmUpReward, null, null);
	}

	[CompilerGenerated]
	internal static bool DFNKMACLKDK(AAINJJBBNDM DMLAAAJAFLL, ref NFLMIIKPELK P_1)
	{
		bool flag = Singleton<MGAKAMGODCN>.Instance.JOOBFFIAAOM(DMLAAAJAFLL.PFINJNBFBFG, out var _) != -1;
		if (MHCKECCEIAH.DDJAFONMJDC(DMLAAAJAFLL.AKJFLNJEBCF).Length > 0 || !flag)
		{
			return false;
		}
		bool flag2 = Singleton<MGAKAMGODCN>.Instance.ONBAMADCPKL(DMLAAAJAFLL.BJHIGAPDGBP) == -1;
		return (Singleton<ANLAMDLLMCM>.Instance.JDOCHIBBGDP(DMLAAAJAFLL.BJHIGAPDGBP) != 0) | flag2 | P_1.ticketRedPoint | P_1.isChallengeStageRed | P_1.canShowRedMental;
	}

	private void FNPLOKADAPN(CKDGCHLPHFO IHIJNGMLPPK)
	{
		if (GKBBEPKFLNB.ContainsKey(IHIJNGMLPPK.FHIJJKLFAHG))
		{
			GKBBEPKFLNB.get_Item(IHIJNGMLPPK.FHIJJKLFAHG).OOPCDMFNNIE = IHIJNGMLPPK.OOPCDMFNNIE;
		}
	}

	public void HIEEPMPIBJD()
	{
		GKBBEPKFLNB.Clear();
		NOPCFHDMBCE.Clear();
	}

	public void MMIBMDOEGJH(uint KDABBICNPDJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		KCGABDGICPG dataById = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(KDABBICNPDJ);
		if (LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(dataById.FFLDLHLGKPA).BFPEBBPGAEB.TryGetValue(3001u, out var value))
		{
			FIIHKPPPKLA dataById2 = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(value);
			long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			if (dataById2.INGKKACELNO > num || dataById2.ONICPOLHFEP < num || !Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.ThemeActivity))
			{
				return;
			}
		}
		CHMBOIOBCLP cHMBOIOBCLP = new CHMBOIOBCLP();
		cHMBOIOBCLP.FHIJJKLFAHG = KDABBICNPDJ;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(cHMBOIOBCLP, JJKNCOLEFOO);
	}

	private bool IDPHGEIHKKK(uint KDABBICNPDJ)
	{
		AMHPCAFPHAO dataById = LKPKEOCIFAI.BKOIMKMKLPN.GetDataById(KDABBICNPDJ);
		if (dataById == null)
		{
			return false;
		}
		uint num = dataById.NNOIDBNBAEH;
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.GEKOHCCEDMJ.GetDataById(num)?.BJHIGAPDGBP;
		uint num2 = OOPABIJHGPA(KDABBICNPDJ)?.OOPCDMFNNIE ?? 0;
		if (repeatedField != null)
		{
			foreach (uint item in repeatedField)
			{
				MCIHNGKIJOG dataById2 = LKPKEOCIFAI.MFIHONGNCKB.GetDataById(item);
				if (dataById2 != null && num2 >= dataById2.PLBJLNMMDCI && !GDMHBEJLJMF(KDABBICNPDJ, dataById2.LLHOLOLDGHL))
				{
					return true;
				}
			}
		}
		return false;
	}

	private void FLGIOPFPDMO(uint KDABBICNPDJ, uint OILOCBFJNAI, uint DJNFMGONDPM)
	{
		KCGABDGICPG dataById = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(KDABBICNPDJ);
		uint num = LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(dataById.FNFIJGALEAC).JFGMAJNDNND[OILOCBFJNAI];
		AAINJJBBNDM dataById2 = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(num);
		if (dataById2 == null)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260007));
			return;
		}
		PMNLBNJDBDB.LMPOGDFLNBF lCHDHKPOFMB = new PMNLBNJDBDB.LMPOGDFLNBF(0, num, dataById2.PFINJNBFBFG, DJNFMGONDPM);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityThemeBChallengePanel, lCHDHKPOFMB);
	}

	private bool MCKFFJIIPNI(uint KDABBICNPDJ)
	{
		DBELMPEEFOP dBELMPEEFOP = OOPABIJHGPA(KDABBICNPDJ);
		if (dBELMPEEFOP == null)
		{
			return false;
		}
		uint num = dBELMPEEFOP.JIPCCPADALL;
		KCGABDGICPG dataById = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(KDABBICNPDJ);
		MFNFLIEADHP dataById2 = LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(dataById.FNFIJGALEAC);
		uint num2 = 0u;
		foreach (KeyValuePair<uint, uint> item in dataById2.IHKPHLFBMKJ)
		{
			if (item.Key == 3001)
			{
				num2 = item.Value;
				break;
			}
		}
		AMHPCAFPHAO dataById3 = LKPKEOCIFAI.BKOIMKMKLPN.GetDataById(num2);
		if (dataById3 == null)
		{
			return false;
		}
		CLBCHDKINGM dataById4 = LKPKEOCIFAI.ANEDDIBGDNE.GetDataById(dataById3.OLJNLKIMMFB);
		KPJCFIKKLDC kPJCFIKKLDC = null;
		if (dataById4 != null)
		{
			foreach (uint item2 in dataById4.BJHIGAPDGBP)
			{
				KPJCFIKKLDC dataById5 = LKPKEOCIFAI.ENHPJKFBEAF.GetDataById(item2);
				if (dataById5.MPPMJOFBFII == num)
				{
					kPJCFIKKLDC = dataById5;
					break;
				}
			}
		}
		if (kPJCFIKKLDC != null)
		{
			foreach (uint item3 in kPJCFIKKLDC.NLNIODAMACF)
			{
				if (Singleton<JIOGEJPBIEP>.Instance.JHGJPHCBHMA(24u, item3) == 1)
				{
					return true;
				}
			}
		}
		return false;
	}

	private void DCBOILKEFFJ(PBAJOKNEPCA BPNAMLNEDMJ)
	{
		GKBBEPKFLNB.set_Item(BPNAMLNEDMJ.FHIJJKLFAHG, BPNAMLNEDMJ.EEJKJEEAIFF);
		if (!NOPCFHDMBCE.ContainsKey(BPNAMLNEDMJ.FHIJJKLFAHG))
		{
			NOPCFHDMBCE.set_Item(BPNAMLNEDMJ.FHIJJKLFAHG, new MapField<uint, bool>());
		}
		NOPCFHDMBCE.set_Item(BPNAMLNEDMJ.FHIJJKLFAHG, BPNAMLNEDMJ.EEJKJEEAIFF.EBDJJLOICEK);
	}

	public void NOFPCCOALKP()
	{
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(29202u))
		{
			return;
		}
		List<uint> list = Singleton<LCHCJLPEHJI>.Instance.GMAAPHPKCEL();
		for (int i = 0; i < list.Count; i++)
		{
			CDPIKJODCFN.CJOBGLMBHBN cJOBGLMBHBN = Singleton<NAPNGFEDADM>.Instance.DKBLOCMJINJ(list.get_Item(i));
			DALANANJKPD dALANANJKPD = Singleton<NAPNGFEDADM>.Instance.JGIAOACHANF(list.get_Item(i));
			KCGABDGICPG kCGABDGICPG = Singleton<NAPNGFEDADM>.Instance.IJJPLJFIKJF(list.get_Item(i), cJOBGLMBHBN);
			if (dALANANJKPD == null || (cJOBGLMBHBN != CDPIKJODCFN.CJOBGLMBHBN.WarmUp && cJOBGLMBHBN != CDPIKJODCFN.CJOBGLMBHBN.Official))
			{
				continue;
			}
			bool flag = false;
			MFNFLIEADHP dataById = LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(kCGABDGICPG.FNFIJGALEAC);
			if (dataById != null)
			{
				foreach (KeyValuePair<uint, uint> item in dataById.IHKPHLFBMKJ)
				{
					if (item.Key == 3001)
					{
						flag = true;
						break;
					}
				}
			}
			if (flag)
			{
				MMIBMDOEGJH(kCGABDGICPG.IHCHOJFOAAJ);
			}
		}
	}

	public void MLGLFNIOIHF(uint KDABBICNPDJ, uint OILOCBFJNAI, uint DJNFMGONDPM)
	{
		NGLIALFILPL CS_0024_003C_003E8__locals28 = new NGLIALFILPL();
		CS_0024_003C_003E8__locals28.activityCfgId = DJNFMGONDPM;
		CS_0024_003C_003E8__locals28.entranceId = KDABBICNPDJ;
		KCGABDGICPG dataById = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(CS_0024_003C_003E8__locals28.entranceId);
		MFNFLIEADHP dataById2 = LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(dataById.FNFIJGALEAC);
		FIIHKPPPKLA dataById3 = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(dataById.JCBIJCJMMHJ);
		switch (OILOCBFJNAI)
		{
		case 24001u:
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIMotorcycleMainPanel, new LOJAADGAMAF.CAOCJNKIKIE(CS_0024_003C_003E8__locals28.activityCfgId, CS_0024_003C_003E8__locals28.entranceId));
			break;
		case 23001u:
			Singleton<JAIIJHEMOBD>.Instance.NBKMHPGHEHE(CS_0024_003C_003E8__locals28.entranceId);
			break;
		case 23002u:
			BPFLPDBCAJM.GBJKECLLHEE = BPFLPDBCAJM.GIKMFAMHPIE.ThemeActivity;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICandyCatchEnterPanel);
			break;
		case 23003u:
		{
			ANHGHCNDEMC.IPHFIIPCJCF = ANHGHCNDEMC.OPHKJCCLEPD.ThemeActivity;
			DLBJPDDKJOM lCHDHKPOFMB3 = new DLBJPDDKJOM(CS_0024_003C_003E8__locals28.entranceId, OILOCBFJNAI);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICardFlipEnterPanel, lCHDHKPOFMB3);
			break;
		}
		case 22001u:
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIKittyCafeMainPanel);
			break;
		case 22002u:
			IOMBCJGCKNG.KPOBLNHONPM();
			break;
		case 22003u:
			ActivityKittyCafeHelper.HFJADODBKOH();
			break;
		case 21001u:
			FANDOJJEJKF.JLAGCKLLMEN(new FANDOJJEJKF.BJNDKNKPHAM(CS_0024_003C_003E8__locals28.activityCfgId, CS_0024_003C_003E8__locals28.entranceId));
			break;
		case 21003u:
			Singleton<HNODGCDADKL>.Instance.MBGBOJJPFBC();
			break;
		case 21004u:
			Singleton<BDFHNBHCONP>.Instance.BGCAEAAMFGH(CS_0024_003C_003E8__locals28.entranceId, (int errorcodeno) =>
			{
				if (errorcodeno == -1000001)
				{
					AGEJJEAHINA.BGHHJMKEFMD lCHDHKPOFMB4 = new AGEJJEAHINA.BGHHJMKEFMD(CS_0024_003C_003E8__locals28.activityCfgId, CS_0024_003C_003E8__locals28.entranceId);
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIShootEnterPanel, lCHDHKPOFMB4);
				}
			});
			break;
		case 21005u:
		{
			GPIKLNIAKPN CS_0024_003C_003E8__locals26 = new GPIKLNIAKPN();
			if (!dataById2.IHKPHLFBMKJ.TryGetValue(OILOCBFJNAI, out CS_0024_003C_003E8__locals26.MNgameId))
			{
				break;
			}
			Singleton<JBNKCOEAHKC>.Instance.EJFPBJBDOGK((int errCode) =>
			{
				if (errCode == -1000001)
				{
					Singleton<JBNKCOEAHKC>.Instance.KJCIKGFCDEP = CS_0024_003C_003E8__locals26.MNgameId;
					Singleton<GOLDJKONGCB>.Instance.HIEEPMPIBJD();
					Singleton<GOLDJKONGCB>.Instance.MGOPBLGIHCE = Singleton<JBNKCOEAHKC>.Instance.EDFGEJADKBM;
					Singleton<JBNKCOEAHKC>.Instance.IAJDKKFMHPP(CS_0024_003C_003E8__locals26.MNgameId);
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDoodleJumpEnterPanel);
				}
			});
			break;
		}
		case 11001u:
		{
			if (dataById2.IHKPHLFBMKJ.TryGetValue(OILOCBFJNAI, out var value4))
			{
				PMFKKOLKOEO.LEAPIPKKACH dMLAAAJAFLL = new PMFKKOLKOEO.LEAPIPKKACH(value4);
				Singleton<OILGONAIODM>.Instance.IMMHCFCPLEN(dMLAAAJAFLL);
			}
			break;
		}
		case 24002u:
		{
			if (!dataById2.IHKPHLFBMKJ.TryGetValue(OILOCBFJNAI, out var value3))
			{
				break;
			}
			Singleton<IKLGPGLPCHM>.Instance.GALFBCDNANP(CS_0024_003C_003E8__locals28.entranceId, value3, (int errCode) =>
			{
				if (errCode == -1000001)
				{
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChessMainPanel);
				}
			});
			break;
		}
		case 2001u:
		case 2003u:
		case 2005u:
		case 2007u:
		case 2009u:
		case 2011u:
		case 2013u:
			GJMLKHLCNCB(CS_0024_003C_003E8__locals28.entranceId, OILOCBFJNAI, CS_0024_003C_003E8__locals28.activityCfgId, 1);
			break;
		case 2004u:
		case 2008u:
		case 2010u:
			GJMLKHLCNCB(CS_0024_003C_003E8__locals28.entranceId, OILOCBFJNAI, CS_0024_003C_003E8__locals28.activityCfgId, 2);
			break;
		case 2002u:
		case 2006u:
		case 2012u:
			FLGIOPFPDMO(CS_0024_003C_003E8__locals28.entranceId, OILOCBFJNAI, CS_0024_003C_003E8__locals28.activityCfgId);
			break;
		case 3001u:
		{
			AEDMANNPPBB.CDCALLDLHBI lCHDHKPOFMB2 = new AEDMANNPPBB.CDCALLDLHBI(CS_0024_003C_003E8__locals28.activityCfgId, CS_0024_003C_003E8__locals28.entranceId);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityThemePreheatPanel, lCHDHKPOFMB2);
			break;
		}
		case 11002u:
		{
			NHOGKGNONIA(CS_0024_003C_003E8__locals28.entranceId, 11002u);
			uint bOMMPOGHGMC = Singleton<MGAKAMGODCN>.Instance.DGIPNOEPILJ(CS_0024_003C_003E8__locals28.activityCfgId, PAOHBBIKMBI.MainTask);
			if (!dataById2.HOADMGEFGNP.TryGetValue(11002u, out var value2))
			{
				value2 = dataById3.IHCHOJFOAAJ;
			}
			KJENFMDMCBJ.HHJGKOMGPAM lCHDHKPOFMB = new KJENFMDMCBJ.HHJGKOMGPAM(bOMMPOGHGMC, value2);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityThemeBAchievementPanel, lCHDHKPOFMB);
			break;
		}
		case 25001u:
			Singleton<ELCLECKEIGP>.Instance.CKBOEMDIMBE();
			break;
		case 25002u:
			Singleton<ELCLECKEIGP>.Instance.HPGAHKDECJE();
			break;
		case 26001u:
		{
			if (dataById2.IHKPHLFBMKJ.TryGetValue(OILOCBFJNAI, out var value))
			{
				Singleton<BNCAOIBMLMO>.Instance.FEFLJEABDBA(value);
			}
			break;
		}
		case 27001u:
			CBLHNAADKHA.ONABOELMJHO();
			break;
		case 28001u:
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIPlatformEnterPanel);
			break;
		case 29001u:
			Singleton<ELCLECKEIGP>.Instance.IGICPDFOBNG();
			break;
		default:
			LoggerHelper.Error($"暂未支持的子活动类型, 主题活动入口Id：{CS_0024_003C_003E8__locals28.entranceId}，submoduleId：{OILOCBFJNAI}({(PAOHBBIKMBI)OILOCBFJNAI})的，请检查配置是否错误，或者联系相关程序添加支持");
			break;
		case 21002u:
			break;
		}
	}

	private bool EFNKPPELEJP(uint OILOCBFJNAI)
	{
		if (OILOCBFJNAI != 2001 && OILOCBFJNAI != 2005 && OILOCBFJNAI != 2011)
		{
			return OILOCBFJNAI == 2013;
		}
		return true;
	}

	public void LPGHBBNLIFA()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<PBAJOKNEPCA>(AFKDMDMGOAJ.MsgScGetSimCafeWarmUpInfo, DCBOILKEFFJ);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<GOLKOMBLBEI>(AFKDMDMGOAJ.MsgScSimCafeDailyWarmUpRefresh, NNLOFACOJKP);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<ONKLEECKIDM>(AFKDMDMGOAJ.MsgScSimCafeTakeWarmUpReward, LMEHDDJLIHD);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<CKDGCHLPHFO>(AFKDMDMGOAJ.MsgScSimCafeWarmUpScoreUpdate, FNPLOKADAPN);
	}

	public void OCLEACEAJMH(uint DJNFMGONDPM, uint KDABBICNPDJ)
	{
		DALANANJKPD dataById = LKPKEOCIFAI.FHBIFFBLIIF.GetDataById(DJNFMGONDPM);
		if (dataById == null)
		{
			return;
		}
		if (dataById.ICAODFNHIHF.Count >= 2 && dataById.GFIBEGDGFLA != 0)
		{
			if (Singleton<FDBHFFLALCK>.Instance.IGKKBMEHGFP(KDABBICNPDJ, dataById.GFIBEGDGFLA, out var _, out var _))
			{
				CGBMGEDJEOK.FHDBJEBELGP((int)dataById.ICAODFNHIHF[1]);
			}
			else
			{
				CGBMGEDJEOK.FHDBJEBELGP((int)dataById.ICAODFNHIHF[0]);
			}
		}
		else if (dataById.ICAODFNHIHF.Count >= 1)
		{
			CGBMGEDJEOK.FHDBJEBELGP((int)dataById.ICAODFNHIHF[0]);
		}
	}

	private bool BEABIELKHMN(uint JBNLGMDCFFI)
	{
		AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(JBNLGMDCFFI, ignoreEmpty: true);
		if (dataById == null)
		{
			return false;
		}
		return dataById.BIPPGFMJDIN().Count >= 2;
	}

	private void NNLOFACOJKP(GOLKOMBLBEI IHIJNGMLPPK)
	{
		if (GKBBEPKFLNB.ContainsKey(IHIJNGMLPPK.FHIJJKLFAHG))
		{
			GKBBEPKFLNB.get_Item(IHIJNGMLPPK.FHIJJKLFAHG).JIPCCPADALL = IHIJNGMLPPK.JIPCCPADALL;
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(CFPODFFLANF.SimCafeDailyWarmUpRefresh, null, IHIJNGMLPPK.FHIJJKLFAHG);
	}

	public void LJFCCMFAJLK(uint LCHBIFICKIB, uint IKFDAONOKLM, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		KHBHDMCNHBA kHBHDMCNHBA = new KHBHDMCNHBA();
		kHBHDMCNHBA.FHIJJKLFAHG = LCHBIFICKIB;
		kHBHDMCNHBA.PCILPNCKCPP = IKFDAONOKLM;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(kHBHDMCNHBA, JJKNCOLEFOO);
	}

	public void BCFPBHNMAOC()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<PBAJOKNEPCA>(AFKDMDMGOAJ.MsgScGetSimCafeWarmUpInfo, DCBOILKEFFJ);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<GOLKOMBLBEI>(AFKDMDMGOAJ.MsgScSimCafeDailyWarmUpRefresh, NNLOFACOJKP);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<ONKLEECKIDM>(AFKDMDMGOAJ.MsgScSimCafeTakeWarmUpReward, LMEHDDJLIHD);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<CKDGCHLPHFO>(AFKDMDMGOAJ.MsgScSimCafeWarmUpScoreUpdate, FNPLOKADAPN);
	}

	public void NHOGKGNONIA(uint KDABBICNPDJ, uint OILOCBFJNAI)
	{
		if (OILOCBFJNAI == 2004)
		{
			JKCPFIPLPFL = false;
		}
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		PlayerPrefs.SetString(KKOMGMOFCOL(KDABBICNPDJ, OILOCBFJNAI), num.ToString());
	}

	public bool IGKKBMEHGFP(uint KDABBICNPDJ, uint OILOCBFJNAI, out FIIHKPPPKLA KNPGPGKIGOM, out int PAPJDGEPNMB)
	{
		KNPGPGKIGOM = null;
		PAPJDGEPNMB = 0;
		KCGABDGICPG dataById = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(KDABBICNPDJ);
		if (dataById == null)
		{
			return false;
		}
		MFNFLIEADHP dataById2 = LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(dataById.FNFIJGALEAC);
		if (dataById2 == null)
		{
			return false;
		}
		if (dataById2.ADMDOAHIKJH.TryGetValue(OILOCBFJNAI, out var value) && !Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(value))
		{
			PAPJDGEPNMB |= 1;
		}
		if (!dataById2.HOADMGEFGNP.ContainsKey(OILOCBFJNAI))
		{
			if (PAPJDGEPNMB != 0)
			{
				return false;
			}
			return true;
		}
		KNPGPGKIGOM = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(dataById2.HOADMGEFGNP[OILOCBFJNAI]);
		if (KNPGPGKIGOM == null)
		{
			return false;
		}
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num >= KNPGPGKIGOM.EFEEKGFGNAF() && num < KNPGPGKIGOM.COCEFBFAFOA())
		{
			if (PAPJDGEPNMB != 0)
			{
				return false;
			}
			return true;
		}
		if (num < KNPGPGKIGOM.EFEEKGFGNAF())
		{
			PAPJDGEPNMB |= 2;
		}
		else if (num >= KNPGPGKIGOM.COCEFBFAFOA())
		{
			PAPJDGEPNMB |= 4;
		}
		return false;
	}

	public bool KBJBGOAGMOD(uint KDABBICNPDJ)
	{
		KCGABDGICPG dataById = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(KDABBICNPDJ);
		if (dataById == null)
		{
			return false;
		}
		MFNFLIEADHP dataById2 = LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(dataById.FNFIJGALEAC);
		if (dataById2 == null)
		{
			return false;
		}
		foreach (KeyValuePair<uint, uint> item in dataById2.JFGMAJNDNND)
		{
			uint key = item.Key;
			if (key != 11001 && key != 11003 && key != 11005)
			{
				bool cCFOGINKHGI = key != 11004;
				if (EGKOIPLPCNN(KDABBICNPDJ, key, cCFOGINKHGI))
				{
					return true;
				}
			}
		}
		return false;
	}

	private string KKOMGMOFCOL(uint KDABBICNPDJ, uint OILOCBFJNAI)
	{
		return $"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_AnniversaryActivitySubRedDot_{KDABBICNPDJ}_{OILOCBFJNAI}";
	}

	public bool MLGMKALJEDF(uint KDABBICNPDJ, uint OILOCBFJNAI, bool CCFOGINKHGI = true, bool OAEFANHMKGK = true)
	{
		if (OILOCBFJNAI == 11004 || OILOCBFJNAI == 26001)
		{
			CCFOGINKHGI = false;
		}
		return EGKOIPLPCNN(KDABBICNPDJ, OILOCBFJNAI, CCFOGINKHGI, OAEFANHMKGK);
	}

	public int NGHNMOEKMHN(uint BGKDGCMOJJI, out string GHCHGFLLMFF)
	{
		FIIHKPPPKLA dataById = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(BGKDGCMOJJI);
		GHCHGFLLMFF = "";
		if (dataById == null)
		{
			return 1;
		}
		int result = Singleton<NAPNGFEDADM>.Instance.DFECANMOOHG(dataById);
		GHCHGFLLMFF = NJLJGIPKOMP.DPNHHMCGAOC(dataById.EFEEKGFGNAF());
		return result;
	}

	private bool DEPOABEHIOM(uint KDABBICNPDJ)
	{
		AMHPCAFPHAO dataById = LKPKEOCIFAI.BKOIMKMKLPN.GetDataById(KDABBICNPDJ);
		if (dataById == null)
		{
			return true;
		}
		uint num = dataById.NNOIDBNBAEH;
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.GEKOHCCEDMJ.GetDataById(num)?.BJHIGAPDGBP;
		if (repeatedField != null)
		{
			foreach (uint item in repeatedField)
			{
				MCIHNGKIJOG dataById2 = LKPKEOCIFAI.MFIHONGNCKB.GetDataById(item);
				if (!GDMHBEJLJMF(KDABBICNPDJ, dataById2.LLHOLOLDGHL))
				{
					return false;
				}
			}
		}
		return true;
	}

	private void GJMLKHLCNCB(uint KDABBICNPDJ, uint OILOCBFJNAI, uint DJNFMGONDPM, int FLMCCPHGMCC)
	{
		KCGABDGICPG dataById = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(KDABBICNPDJ);
		FIIHKPPPKLA dataById2 = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(dataById.JCBIJCJMMHJ);
		if (dataById2 != null)
		{
			MFNFLIEADHP dataById3 = LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(dataById.FNFIJGALEAC);
			uint num = dataById3.JFGMAJNDNND[OILOCBFJNAI];
			Singleton<MGAKAMGODCN>.Instance.GCEFELMEABG = num;
			Singleton<MGAKAMGODCN>.Instance.AEJLEAOBOGJ((int)num, FLMCCPHGMCC);
			FHDOAHMDBEJ.JFPNPECLGFM lCHDHKPOFMB = new FHDOAHMDBEJ.JFPNPECLGFM(EFNKPPELEJP(OILOCBFJNAI) && BEABIELKHMN(num), dataById2.IHCHOJFOAAJ, DJNFMGONDPM, dataById3);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityThemeBChapterPanel, lCHDHKPOFMB);
		}
	}
}
