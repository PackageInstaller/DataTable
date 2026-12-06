using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using LogEngine;

public class KDNAIFILDIH : Singleton<KDNAIFILDIH>
{
	public class GEJIGCMFMIK
	{
		public uint NLCJHAFHLMG;

		public uint IEPJFCPCEFI;

		public uint BJHMKKGJPME;

		public GEJIGCMFMIK()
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

	private MapField<uint, uint> OIEAGLIMMHL = new MapField<uint, uint>();

	private MapField<uint, uint> KJGPBOFIAFH = new MapField<uint, uint>();

	private uint DGNDELKNOLG;

	private void AHLNMAGAEHN(uint NLCJHAFHLMG, uint JFFCBKFJCGF)
	{
		OIEAGLIMMHL[NLCJHAFHLMG] = JFFCBKFJCGF;
	}

	public void LPGHBBNLIFA()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<FMOAMGKABMD>(AFKDMDMGOAJ.MsgScDormInfo, DJNOAACLOKD);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<HLAFHLOABAD>(AFKDMDMGOAJ.MsgScGuns, AJHODDPBMDK);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<DKLHGEOEINM>(AFKDMDMGOAJ.MsgScGunCostumeParts, ADDMBIGEAEH);
	}

	public bool MGBKIILEOIM(uint GLMELCHINHI)
	{
		OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(GLMELCHINHI);
		if (dataById == null)
		{
			return false;
		}
		int num = Singleton<BJMKLHLNMJL>.Instance.FJMOFKDCHHI((uint)LGKMAACCKOO.Costume.GetHashCode(), GLMELCHINHI);
		bool flag = false;
		if (dataById.GCGALJKGBCI == 3)
		{
			uint eONGALBBLOO = dataById.ICEADEAOIJM;
			LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(eONGALBBLOO);
			if (lDLDDKKCPLH != null)
			{
				flag = lDLDDKKCPLH.NHNONCOPGKP;
			}
		}
		if (dataById.DJKLINDEHIN != 0 || (dataById.DJKLINDEHIN == 0 && (flag || num > 0)))
		{
			uint num2 = 0u;
			if (dataById.DJKLINDEHIN == 2)
			{
				num2 = Singleton<AFAFONNFOPA>.Instance.BFLCOJIICLO();
			}
			if (num2 >= dataById.IFNPDCOLLDA)
			{
				EHNKCJFKNHE dataById2 = LKPKEOCIFAI.GDBEAAGJCAJ.GetDataById(GLMELCHINHI, ignoreEmpty: true);
				if (dataById2 == null)
				{
					return false;
				}
				for (int i = 0; i < dataById2.LGEEEPBGCFA.Count; i++)
				{
					foreach (uint item in LKPKEOCIFAI.DCCJMOKCKND.GetDataById(dataById2.LGEEEPBGCFA[i]).OFHDNCKBNJE)
					{
						uint kOKKEMABOMA = LKPKEOCIFAI.BBIJIEEAMLI.GetDataById(item).CICBJAGANKJ;
						if (LHEGEODNNOJ(GLMELCHINHI, kOKKEMABOMA, item))
						{
							return true;
						}
					}
				}
			}
		}
		return false;
	}

	public void HCHIGKHMPAI(uint GLMELCHINHI, uint KOKKEMABOMA)
	{
		GameSettingConfig.SetInt($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_costum_parts_rp_{GLMELCHINHI}_{KOKKEMABOMA}", 1);
	}

	public bool HNIHCHKJOIN(uint GLMELCHINHI, uint JCJIKALMBOP, bool EMENEPLEBBO = false)
	{
		if (LKPKEOCIFAI.CJPJOENAHLN.GetDataById(GLMELCHINHI) == null)
		{
			return false;
		}
		HPFJCIFGOAF dataById = LKPKEOCIFAI.BBIJIEEAMLI.GetDataById(JCJIKALMBOP);
		if (dataById.MHLBFDCIHJG == 0 || dataById.HFECNFHCGGM == 0)
		{
			return false;
		}
		OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(dataById.HFECNFHCGGM);
		if (dataById2 == null)
		{
			return false;
		}
		if (Singleton<BJMKLHLNMJL>.Instance.FJMOFKDCHHI((uint)dataById2.PAPJDGEPNMB, dataById.HFECNFHCGGM) != 0)
		{
			return false;
		}
		if (dataById.MHLBFDCIHJG == 0)
		{
			return false;
		}
		KHLHEMECDPM dataById3 = LKPKEOCIFAI.GFPDNAOJING.GetDataById(dataById.MHLBFDCIHJG);
		if (dataById3 == null)
		{
			return false;
		}
		if (dataById3.BMFEGDJKMHF != 0 && Singleton<OILGONAIODM>.Instance.NFMCCHKFGFG(dataById3.DNCKMICLJBI, dataById3.IPCCHGPGMFC))
		{
			return true;
		}
		if (!EMENEPLEBBO)
		{
			return PIIPNBINCEM(GLMELCHINHI, JCJIKALMBOP);
		}
		return false;
	}

	public bool LHEGEODNNOJ(uint GLMELCHINHI, uint KOKKEMABOMA, uint MEHDHOIEBHM)
	{
		if (!Singleton<EDKIFPKEJCF>.Instance.OLAHHGMIAMM(PLKEMDLEAEJ.GunSkinPart))
		{
			return false;
		}
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(KOKKEMABOMA);
		if (dataById == null)
		{
			return false;
		}
		if (Singleton<BJMKLHLNMJL>.Instance.FJMOFKDCHHI((uint)dataById.PAPJDGEPNMB, KOKKEMABOMA) == 0)
		{
			return false;
		}
		if (LKPKEOCIFAI.BBIJIEEAMLI.GetDataById(MEHDHOIEBHM).BGCNNINBNOJ == 1)
		{
			return false;
		}
		return GameSettingConfig.GetInt($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_costum_parts_rp_{GLMELCHINHI}_{KOKKEMABOMA}") == 0;
	}

	private void DJNOAACLOKD(FMOAMGKABMD BPNAMLNEDMJ)
	{
		OIEAGLIMMHL = BPNAMLNEDMJ.DDFIFHBONLF;
	}

	public uint PLJBOAFEJDA(uint NLCJHAFHLMG, uint NAKOJHMLEDK, uint GLMHFKJLMDP = 0u)
	{
		uint num = 0u;
		switch ((OFNEGFFMPLO.CDCCBFNLLIC.ANNJFJIICDM)NAKOJHMLEDK)
		{
		case OFNEGFFMPLO.CDCCBFNLLIC.ANNJFJIICDM.None:
			LoggerHelper.Error("GetGunCostumePart PlanType.None, CostumeId: " + NLCJHAFHLMG);
			break;
		case OFNEGFFMPLO.CDCCBFNLLIC.ANNJFJIICDM.Lounge:
			if (OIEAGLIMMHL.ContainsKey(NLCJHAFHLMG))
			{
				num = OIEAGLIMMHL[NLCJHAFHLMG];
			}
			break;
		case OFNEGFFMPLO.CDCCBFNLLIC.ANNJFJIICDM.Barrack:
			if (KJGPBOFIAFH.ContainsKey(NLCJHAFHLMG))
			{
				num = KJGPBOFIAFH[NLCJHAFHLMG];
			}
			break;
		default:
			if (NAKOJHMLEDK == 3)
			{
				num = Singleton<FHBNACNALEO>.Instance.PJELFDICGEM(GLMHFKJLMDP, NLCJHAFHLMG);
			}
			break;
		}
		OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(NLCJHAFHLMG);
		if (num == 0 && EOACMDIDFFB(dataById))
		{
			num = new Dictionary<uint, uint>(dataById.CLNBDIDKEEM(0u)).HFIOGCOCBPK(dataById.IHCHOJFOAAJ);
		}
		return num;
	}

	public List<uint> IMDEHNCNKBH(OOEDOMCFFAM OKOHJMONMDH)
	{
		EHNKCJFKNHE dataById = LKPKEOCIFAI.GDBEAAGJCAJ.GetDataById(OKOHJMONMDH.BJHIGAPDGBP);
		List<uint> list = new List<uint>();
		if (dataById == null)
		{
			LoggerHelper.Error($"GetCostumValidParts partsTypeListData == null clothId: {OKOHJMONMDH.BJHIGAPDGBP}");
			return list;
		}
		foreach (uint item in dataById.LGEEEPBGCFA)
		{
			BEKIHEFNAOA dataById2 = LKPKEOCIFAI.DCCJMOKCKND.GetDataById(item);
			if (dataById2 == null)
			{
				LoggerHelper.Error("GetCostumValidParts partsGroupData: " + item + " is Null");
				continue;
			}
			foreach (uint item2 in dataById2.OFHDNCKBNJE.ToList())
			{
				uint num = LKPKEOCIFAI.BBIJIEEAMLI.GetDataById(item2).MHLBFDCIHJG;
				if (num == 0)
				{
					continue;
				}
				KHLHEMECDPM dataById3 = LKPKEOCIFAI.GFPDNAOJING.GetDataById(num);
				if (dataById3 != null)
				{
					bool flag = false;
					if (dataById3.BMFEGDJKMHF != 0 && Singleton<OILGONAIODM>.Instance.NFMCCHKFGFG(dataById3.DNCKMICLJBI, dataById3.IPCCHGPGMFC))
					{
						flag = true;
						list.Add(num);
					}
					if (!flag && Singleton<OILGONAIODM>.Instance.NFMCCHKFGFG(dataById3.MNHAHNPNCGH, dataById3.DPNEGCDHJHI))
					{
						list.Add(num);
					}
				}
			}
		}
		return list;
	}

	public bool AGCLPCKDCLO()
	{
		foreach (EOICOPLMKAL item in Singleton<JPNCPBHPNLA>.Instance.CPLIINGDIPN())
		{
			if (CKDGJMKGPNL(item.BJHIGAPDGBP))
			{
				return true;
			}
		}
		return false;
	}

	private void ADDMBIGEAEH(DKLHGEOEINM BPNAMLNEDMJ)
	{
		if (DGNDELKNOLG == 0)
		{
			LoggerHelper.Error("OnSCGunCostumeParts targetGunId == 0.");
		}
		else if (BPNAMLNEDMJ.MKACNEEAPKN == OFNEGFFMPLO.CDCCBFNLLIC.ANNJFJIICDM.None)
		{
			LoggerHelper.Error("OnSCGunCostumeParts PlanType.None, CostumeId: " + BPNAMLNEDMJ.OKKOOLHAJIJ + " CostumeParts: " + BPNAMLNEDMJ.HJAMBANEMFE);
		}
		else if (BPNAMLNEDMJ.MKACNEEAPKN == OFNEGFFMPLO.CDCCBFNLLIC.ANNJFJIICDM.Lounge)
		{
			uint dOFPGCPBAOM = 0u;
			if (OIEAGLIMMHL.ContainsKey(BPNAMLNEDMJ.OKKOOLHAJIJ))
			{
				dOFPGCPBAOM = OIEAGLIMMHL[BPNAMLNEDMJ.OKKOOLHAJIJ];
			}
			KPIPCGLADPC(BPNAMLNEDMJ.OKKOOLHAJIJ, dOFPGCPBAOM, BPNAMLNEDMJ.HJAMBANEMFE);
			AHLNMAGAEHN(BPNAMLNEDMJ.OKKOOLHAJIJ, BPNAMLNEDMJ.HJAMBANEMFE);
		}
		else if (BPNAMLNEDMJ.MKACNEEAPKN == OFNEGFFMPLO.CDCCBFNLLIC.ANNJFJIICDM.Barrack)
		{
			uint dOFPGCPBAOM2 = 0u;
			if (KJGPBOFIAFH.ContainsKey(BPNAMLNEDMJ.OKKOOLHAJIJ))
			{
				dOFPGCPBAOM2 = KJGPBOFIAFH[BPNAMLNEDMJ.OKKOOLHAJIJ];
			}
			KPIPCGLADPC(BPNAMLNEDMJ.OKKOOLHAJIJ, dOFPGCPBAOM2, BPNAMLNEDMJ.HJAMBANEMFE);
			FBHDAKIIBDL(BPNAMLNEDMJ.OKKOOLHAJIJ, BPNAMLNEDMJ.HJAMBANEMFE);
		}
	}

	private void KPIPCGLADPC(uint NLCJHAFHLMG, uint DOFPGCPBAOM, uint IHDDLCDHDIM)
	{
		if (DOFPGCPBAOM == IHDDLCDHDIM)
		{
			return;
		}
		OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(NLCJHAFHLMG);
		if (dataById == null)
		{
			return;
		}
		Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>(dataById.CLNBDIDKEEM(DOFPGCPBAOM));
		Dictionary<uint, uint> dictionary2 = dataById.CLNBDIDKEEM(IHDDLCDHDIM);
		foreach (KeyValuePair<uint, uint> item in dictionary)
		{
			uint key = item.Key;
			uint value = item.Value;
			if (dictionary2.TryGetValue(key, out var value2) && value != value2)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(41506u, null, new GEJIGCMFMIK
				{
					NLCJHAFHLMG = NLCJHAFHLMG,
					IEPJFCPCEFI = value,
					BJHMKKGJPME = value2
				});
			}
		}
	}

	public bool CKDGJMKGPNL(long GLMHFKJLMDP)
	{
		foreach (uint item in Singleton<CPEBOKAGMIK>.Instance.EJICDILLFFL((uint)GLMHFKJLMDP))
		{
			if (MGBKIILEOIM(item))
			{
				return true;
			}
		}
		return false;
	}

	public void JBFAHIIFDND(uint GLMHFKJLMDP, uint NLCJHAFHLMG, uint JFFCBKFJCGF, uint NAKOJHMLEDK, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (NAKOJHMLEDK == 3)
		{
			Singleton<ELCLECKEIGP>.Instance.ILPCLNHKGPD(GLMHFKJLMDP, NLCJHAFHLMG, JFFCBKFJCGF, JJKNCOLEFOO);
			Singleton<FHBNACNALEO>.Instance.CJONMIHKFFG(NLCJHAFHLMG, JFFCBKFJCGF);
			return;
		}
		DGNDELKNOLG = GLMHFKJLMDP;
		MLBJMCCANGJ mLBJMCCANGJ = new MLBJMCCANGJ();
		mLBJMCCANGJ.OMPKIALFHKL = GLMHFKJLMDP;
		mLBJMCCANGJ.OKKOOLHAJIJ = NLCJHAFHLMG;
		mLBJMCCANGJ.HJAMBANEMFE = JFFCBKFJCGF;
		mLBJMCCANGJ.MKACNEEAPKN = (OFNEGFFMPLO.CDCCBFNLLIC.ANNJFJIICDM)NAKOJHMLEDK;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(mLBJMCCANGJ, JJKNCOLEFOO);
	}

	public bool BNDCIBIBDAI(uint GLMELCHINHI, uint JCJIKALMBOP)
	{
		return HNIHCHKJOIN(GLMELCHINHI, JCJIKALMBOP, EMENEPLEBBO: true);
	}

	public bool EOACMDIDFFB(OOEDOMCFFAM OKOHJMONMDH)
	{
		if (OKOHJMONMDH == null)
		{
			return false;
		}
		if (OKOHJMONMDH.JAIEIHPFGKG != 1)
		{
			return false;
		}
		if (OKOHJMONMDH.PGFBCNEONGP == 0)
		{
			return true;
		}
		if (OKOHJMONMDH.PGFBCNEONGP == 1 && IMDEHNCNKBH(OKOHJMONMDH).Count != 0)
		{
			return true;
		}
		return false;
	}

	public void BCFPBHNMAOC()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<FMOAMGKABMD>(AFKDMDMGOAJ.MsgScDormInfo, DJNOAACLOKD);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<HLAFHLOABAD>(AFKDMDMGOAJ.MsgScGuns, AJHODDPBMDK);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<DKLHGEOEINM>(AFKDMDMGOAJ.MsgScGunCostumeParts, ADDMBIGEAEH);
	}

	private void FBHDAKIIBDL(uint NLCJHAFHLMG, uint JFFCBKFJCGF)
	{
		KJGPBOFIAFH[NLCJHAFHLMG] = JFFCBKFJCGF;
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(DGNDELKNOLG);
		if (eOICOPLMKAL.DHANAGEHHOM.LMDNLBCMGBO == NLCJHAFHLMG)
		{
			eOICOPLMKAL.DHANAGEHHOM.HJAMBANEMFE = JFFCBKFJCGF;
		}
	}

	private void AJHODDPBMDK(HLAFHLOABAD BPNAMLNEDMJ)
	{
		KJGPBOFIAFH = BPNAMLNEDMJ.DDFIFHBONLF;
	}

	public bool PIIPNBINCEM(uint GLMELCHINHI, uint JCJIKALMBOP)
	{
		if (LKPKEOCIFAI.CJPJOENAHLN.GetDataById(GLMELCHINHI) == null)
		{
			return false;
		}
		HPFJCIFGOAF dataById = LKPKEOCIFAI.BBIJIEEAMLI.GetDataById(JCJIKALMBOP);
		if (dataById.MHLBFDCIHJG == 0 || dataById.HFECNFHCGGM == 0)
		{
			return false;
		}
		OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(dataById.HFECNFHCGGM);
		if (dataById2 == null)
		{
			return false;
		}
		if (Singleton<BJMKLHLNMJL>.Instance.FJMOFKDCHHI((uint)dataById2.PAPJDGEPNMB, dataById.HFECNFHCGGM) != 0)
		{
			return false;
		}
		if (dataById.MHLBFDCIHJG == 0)
		{
			return false;
		}
		KHLHEMECDPM dataById3 = LKPKEOCIFAI.GFPDNAOJING.GetDataById(dataById.MHLBFDCIHJG);
		if (dataById3 == null)
		{
			return false;
		}
		if (Singleton<OILGONAIODM>.Instance.NFMCCHKFGFG(dataById3.MNHAHNPNCGH, dataById3.DPNEGCDHJHI))
		{
			return true;
		}
		return false;
	}
}
