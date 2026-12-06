using System.Collections.Generic;

internal sealed class FFJBNEEDEFL : AGJJAJMOEEO, ADBLGNPIBCJ
{
	private static Dictionary<IFFCMEAJHMC, DELEADCNEEF> CBJEJMNLGGE = new Dictionary<IFFCMEAJHMC, DELEADCNEEF>();

	private static Dictionary<MPFNOAPONOK, HKEDLGFAKOA> NHFIFEIOEHK = new Dictionary<MPFNOAPONOK, HKEDLGFAKOA>();

	private static Dictionary<DCAFFNFGOLA, MNAHPEBPHPP> KLFICEKGIPK = new Dictionary<DCAFFNFGOLA, MNAHPEBPHPP>();

	private Dictionary<uint, DBCJAJJHMCP> NALNCEKELPI = new Dictionary<uint, DBCJAJJHMCP>();

	private Dictionary<uint, ADBGGKDAPEN> LAEPELLMOBO = new Dictionary<uint, ADBGGKDAPEN>();

	private Dictionary<uint, BBLCPFOAICF> MFPDMLJPANG = new Dictionary<uint, BBLCPFOAICF>();

	private Dictionary<uint, int> BGDGBCGPKID = new Dictionary<uint, int>();

	private Dictionary<uint, int> AJDBAIEJIDH = new Dictionary<uint, int>();

	private Dictionary<uint, int> AEGBIMNIHJP = new Dictionary<uint, int>();

	private HashSet<uint> GILFIAEHKJJ = new HashSet<uint>();

	private INNEPKDCCGK JNENHIICPIH;

	private void KEEGOIHEOEA(uint FLAGOKDGNPL)
	{
		MPAEPMNFDBG dataById = LKPKEOCIFAI.FMCINKGIOOA.GetDataById(FLAGOKDGNPL);
		if (dataById == null)
		{
			return;
		}
		if (!CBJEJMNLGGE.TryGetValue(dataById.PAPJDGEPNMB, out var value))
		{
			NKPCJIMOOLG.HCACLDKOOCC($"尝试查找未注册的ConditionExpression, Type: {dataById.PAPJDGEPNMB}!");
			return;
		}
		DBCJAJJHMCP dBCJAJJHMCP = value.MMLBKJCAOIJ(FLAGOKDGNPL);
		if (dBCJAJJHMCP == null)
		{
			NKPCJIMOOLG.HCACLDKOOCC($"condition解析失败, Id: {FLAGOKDGNPL}  type: {dataById.PAPJDGEPNMB}");
		}
		else
		{
			IIHDKEOFGGI(FLAGOKDGNPL, dBCJAJJHMCP);
		}
	}

	private void FMAKNPCHCED(uint PIFMPJDAIEN)
	{
		DCHCJCDFFBN dataById = LKPKEOCIFAI.LMEOOKKFJLL.GetDataById(PIFMPJDAIEN);
		if (dataById == null)
		{
			return;
		}
		if (!NHFIFEIOEHK.TryGetValue(dataById.PAPJDGEPNMB, out var value))
		{
			NKPCJIMOOLG.HCACLDKOOCC($"尝试查找未注册的TargetFilterParser, Type: {dataById.PAPJDGEPNMB}!");
			return;
		}
		ADBGGKDAPEN aDBGGKDAPEN = value.MMLBKJCAOIJ(PIFMPJDAIEN);
		if (aDBGGKDAPEN == null)
		{
			NKPCJIMOOLG.HCACLDKOOCC($"TargetFilter解析失败, TargetFilterId: {PIFMPJDAIEN}   Type: {dataById.PAPJDGEPNMB}!");
		}
		else
		{
			KFDDEOJOBID(PIFMPJDAIEN, aDBGGKDAPEN);
		}
	}

	public void LPGHBBNLIFA(INNEPKDCCGK LBAGFFMFJLC)
	{
		JNENHIICPIH = LBAGFFMFJLC;
	}

	public void PKHHBLKINDM(IList<uint> DBBMIHKKDOP)
	{
		foreach (uint item in DBBMIHKKDOP)
		{
			NJBEGHBIKPH(item);
		}
	}

	public static void EFEALMIDKAA(DCAFFNFGOLA PAPJDGEPNMB, MNAHPEBPHPP KMLGMJJIGHI)
	{
		if (!KLFICEKGIPK.ContainsKey(PAPJDGEPNMB))
		{
			KLFICEKGIPK.Add(PAPJDGEPNMB, KMLGMJJIGHI);
		}
	}

	private void AADPGFAELCM(uint FLAGOKDGNPL)
	{
		MJAJABLBAAD(FLAGOKDGNPL);
	}

	private void IIJNIJDHJAN(MHPFNCHNKOP OIPNMIIEPGM, INNEPKDCCGK LBAGFFMFJLC, IList<uint> INHNJHAKMBH, ref List<KPMGCBPIFBH> INLLEKFIGMN)
	{
		List<KPMGCBPIFBH> PLDNADKNAIA = global::CBJBMMNFNCJ<List<KPMGCBPIFBH>>.BPNNBLKPKGL();
		LBAGFFMFJLC.NKGFNBPBCGI<NMMLEKNMOPP>().BPKCAGLACEB((KPMGCBPIFBH battleObject) => battleObject.OCKGAKBIJOF<GDIIMHCALLJ>() && !battleObject.OCKGAKBIJOF<INOCAMKDDEM>(), ref PLDNADKNAIA);
		foreach (uint item in INHNJHAKMBH)
		{
			if (!LAEPELLMOBO.TryGetValue(item, out var value))
			{
				NKPCJIMOOLG.HCACLDKOOCC($"尝试获取没有注册的TargetFilter, Id:{item}  Type: {LKPKEOCIFAI.LMEOOKKFJLL.GetDataById(item)?.PAPJDGEPNMB}!");
				continue;
			}
			INLLEKFIGMN.Clear();
			value.BLJNNJPPFNK(JNENHIICPIH, OIPNMIIEPGM, in PLDNADKNAIA, ref INLLEKFIGMN);
			PLDNADKNAIA.Clear();
			PLDNADKNAIA.AddRange(INLLEKFIGMN);
		}
		global::CBJBMMNFNCJ<List<KPMGCBPIFBH>>.ReleaseGlobal(PLDNADKNAIA);
	}

	private bool DFDGHGPJDDM(IList<uint> MMCJEGIFLCI, MHPFNCHNKOP OIPNMIIEPGM)
	{
		if (MMCJEGIFLCI == null)
		{
			return false;
		}
		foreach (uint item in MMCJEGIFLCI)
		{
			if (!NALNCEKELPI.TryGetValue(item, out var value))
			{
				NKPCJIMOOLG.HCACLDKOOCC($"尝试获取没有注册的Condition, ID: {item}  Type: {LKPKEOCIFAI.FMCINKGIOOA.GetDataById(item)?.PAPJDGEPNMB}!");
				return false;
			}
			if (!value.NNANHFAGKBI(OIPNMIIEPGM))
			{
				return false;
			}
		}
		return true;
	}

	public void NJBEGHBIKPH(uint CPGODOAFLFF)
	{
		GILFIAEHKJJ.Remove(CPGODOAFLFF);
		CLJIABELBPG dataById = LKPKEOCIFAI.OIKLPAJAAIE.GetDataById(CPGODOAFLFF);
		if (dataById != null)
		{
			OPFKHDPOBMH(dataById.FEJINKKCBKH);
			NMJCEGDLEPO(dataById.OAOFMEMAOHB);
			OIIJNCNHGHK(dataById.ECOAIAMODHN);
		}
	}

	public void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<EGAOMADGDDO>(ICHKEFEMKFB), MLJAAIOBKGA);
	}

	public void GCOIBHGFMOC()
	{
		JNENHIICPIH = null;
		CBJEJMNLGGE.Clear();
		NHFIFEIOEHK.Clear();
		KLFICEKGIPK.Clear();
		NALNCEKELPI.Clear();
		LAEPELLMOBO.Clear();
		MFPDMLJPANG.Clear();
		BGDGBCGPKID.Clear();
		AEGBIMNIHJP.Clear();
		AJDBAIEJIDH.Clear();
		GILFIAEHKJJ.Clear();
	}

	private void JHCIDHJPBNL(DPFGJCBFJKE PAPJDGEPNMB, ref List<CLJIABELBPG> PKLNJLAKDPH)
	{
		foreach (uint item in GILFIAEHKJJ)
		{
			CLJIABELBPG dataById = LKPKEOCIFAI.OIKLPAJAAIE.GetDataById(item);
			if (dataById == null)
			{
				break;
			}
			if (dataById.LPAHIBBBAIO == PAPJDGEPNMB)
			{
				PKLNJLAKDPH.Add(dataById);
			}
		}
	}

	private void OPFKHDPOBMH(IList<uint> BPCJAPCGBNI)
	{
		if (BPCJAPCGBNI == null)
		{
			return;
		}
		foreach (uint item in BPCJAPCGBNI)
		{
			AADPGFAELCM(item);
		}
	}

	public void FIIFAOMCGMC(uint CPGODOAFLFF)
	{
		GILFIAEHKJJ.Add(CPGODOAFLFF);
		CLJIABELBPG dataById = LKPKEOCIFAI.OIKLPAJAAIE.GetDataById(CPGODOAFLFF);
		if (dataById != null)
		{
			AGGOAECPBIO(dataById.FEJINKKCBKH);
			DFAJLBNHINA(dataById.OAOFMEMAOHB);
			NGIKMBKGNPF(dataById.ECOAIAMODHN);
		}
	}

	private void NDDEDHELDGD(uint NDJODELPCEN, BBLCPFOAICF KAGGIENLJDC)
	{
		if (MFPDMLJPANG.ContainsKey(NDJODELPCEN))
		{
			Dictionary<uint, int> aEGBIMNIHJP = AEGBIMNIHJP;
			int value = aEGBIMNIHJP.get_Item(NDJODELPCEN) + 1;
			aEGBIMNIHJP.set_Item(NDJODELPCEN, value);
		}
		else
		{
			MFPDMLJPANG.Add(NDJODELPCEN, KAGGIENLJDC);
			AEGBIMNIHJP.Add(NDJODELPCEN, 1);
		}
	}

	private void IIHDKEOFGGI(uint FLAGOKDGNPL, DBCJAJJHMCP MLOPOBIMJKB)
	{
		if (NALNCEKELPI.ContainsKey(FLAGOKDGNPL))
		{
			Dictionary<uint, int> bGDGBCGPKID = BGDGBCGPKID;
			int value = bGDGBCGPKID.get_Item(FLAGOKDGNPL) + 1;
			bGDGBCGPKID.set_Item(FLAGOKDGNPL, value);
		}
		else
		{
			NALNCEKELPI.Add(FLAGOKDGNPL, MLOPOBIMJKB);
			BGDGBCGPKID.Add(FLAGOKDGNPL, 1);
		}
	}

	private void GGFEFBFMOCL(uint PIFMPJDAIEN)
	{
		if (!AJDBAIEJIDH.TryGetValue(PIFMPJDAIEN, out var value))
		{
			NKPCJIMOOLG.HCACLDKOOCC($"尝试取消注册未注册的过的TargetFilter, Type: {PIFMPJDAIEN}!");
		}
		else if (value > 1)
		{
			Dictionary<uint, int> aJDBAIEJIDH = AJDBAIEJIDH;
			int value2 = aJDBAIEJIDH.get_Item(PIFMPJDAIEN) - 1;
			aJDBAIEJIDH.set_Item(PIFMPJDAIEN, value2);
		}
		else
		{
			LAEPELLMOBO.Remove(PIFMPJDAIEN);
			AJDBAIEJIDH.Remove(PIFMPJDAIEN);
		}
	}

	public bool KJPCBCAFECK(DPFGJCBFJKE DHFKMBNCLCI, MHPFNCHNKOP OIPNMIIEPGM, ref List<uint> BDAGDHEHDEM)
	{
		List<CLJIABELBPG> PKLNJLAKDPH = global::CBJBMMNFNCJ<List<CLJIABELBPG>>.BPNNBLKPKGL();
		JHCIDHJPBNL(DHFKMBNCLCI, ref PKLNJLAKDPH);
		foreach (CLJIABELBPG item in PKLNJLAKDPH)
		{
			if (item != null && DFDGHGPJDDM(item.FEJINKKCBKH, OIPNMIIEPGM))
			{
				List<KPMGCBPIFBH> INLLEKFIGMN = global::CBJBMMNFNCJ<List<KPMGCBPIFBH>>.BPNNBLKPKGL();
				IIJNIJDHJAN(OIPNMIIEPGM, JNENHIICPIH, item.OAOFMEMAOHB, ref INLLEKFIGMN);
				if (OFOJONKBLOC(OIPNMIIEPGM, item.ECOAIAMODHN, INLLEKFIGMN))
				{
					BDAGDHEHDEM?.Add(item.IHCHOJFOAAJ);
				}
				global::CBJBMMNFNCJ<List<KPMGCBPIFBH>>.ReleaseGlobal(INLLEKFIGMN);
			}
		}
		global::CBJBMMNFNCJ<List<CLJIABELBPG>>.ReleaseGlobal(PKLNJLAKDPH);
		List<uint> obj = BDAGDHEHDEM;
		if (obj == null)
		{
			return false;
		}
		return obj.Count > 0;
	}

	public static void JDGFHDDFMLI(MPFNOAPONOK PAPJDGEPNMB, HKEDLGFAKOA ECLNJDEBGFD)
	{
		if (!NHFIFEIOEHK.ContainsKey(PAPJDGEPNMB))
		{
			NHFIFEIOEHK.Add(PAPJDGEPNMB, ECLNJDEBGFD);
		}
	}

	private void NMJCEGDLEPO(IList<uint> INHNJHAKMBH)
	{
		if (INHNJHAKMBH == null)
		{
			return;
		}
		foreach (uint item in INHNJHAKMBH)
		{
			AJPNGHPINIK(item);
		}
	}

	private void JPAJMKGENOK(uint NDJODELPCEN)
	{
		if (!AEGBIMNIHJP.TryGetValue(NDJODELPCEN, out var value))
		{
			NKPCJIMOOLG.HCACLDKOOCC($"尝试取消注册未注册的过的ConditionBase, Type: {NDJODELPCEN}!");
		}
		else if (value > 1)
		{
			Dictionary<uint, int> aEGBIMNIHJP = AEGBIMNIHJP;
			int value2 = aEGBIMNIHJP.get_Item(NDJODELPCEN) - 1;
			aEGBIMNIHJP.set_Item(NDJODELPCEN, value2);
		}
		else
		{
			MFPDMLJPANG.Remove(NDJODELPCEN);
			AEGBIMNIHJP.Remove(NDJODELPCEN);
		}
	}

	private bool OFOJONKBLOC(MHPFNCHNKOP OIPNMIIEPGM, IList<uint> LLAOJNKCCMJ, List<KPMGCBPIFBH> FCCLKAPJDNH)
	{
		if (LLAOJNKCCMJ == null)
		{
			return false;
		}
		if (FCCLKAPJDNH == null)
		{
			return false;
		}
		foreach (uint item in LLAOJNKCCMJ)
		{
			if (!MFPDMLJPANG.TryGetValue(item, out var value))
			{
				NKPCJIMOOLG.HCACLDKOOCC($"尝试获取没有注册的Effect, ID: {item}  Type: {LKPKEOCIFAI.AMBGHBOMHKO.GetDataById(item)?.PAPJDGEPNMB}!");
			}
			else
			{
				value.DGFCIHCNDKP(JNENHIICPIH, FCCLKAPJDNH, OIPNMIIEPGM);
			}
		}
		return true;
	}

	private void NGIKMBKGNPF(IList<uint> HMCKGIABEOB)
	{
		if (HMCKGIABEOB == null)
		{
			return;
		}
		foreach (uint item in HMCKGIABEOB)
		{
			KPCBIGPMEIM(item);
		}
	}

	private void AGGOAECPBIO(IList<uint> BPCJAPCGBNI)
	{
		if (BPCJAPCGBNI == null)
		{
			return;
		}
		foreach (uint item in BPCJAPCGBNI)
		{
			KEEGOIHEOEA(item);
		}
	}

	private void OIIJNCNHGHK(IList<uint> HMCKGIABEOB)
	{
		if (HMCKGIABEOB == null)
		{
			return;
		}
		foreach (uint item in HMCKGIABEOB)
		{
			OLHFJCKFJBL(item);
		}
	}

	private void OLHFJCKFJBL(uint NDJODELPCEN)
	{
		JPAJMKGENOK(NDJODELPCEN);
	}

	public void EGCMFNMOBFH(IList<uint> DBBMIHKKDOP)
	{
		foreach (uint item in DBBMIHKKDOP)
		{
			FIIFAOMCGMC(item);
		}
	}

	private void KFDDEOJOBID(uint PIFMPJDAIEN, ADBGGKDAPEN KAGGIENLJDC)
	{
		if (LAEPELLMOBO.ContainsKey(PIFMPJDAIEN))
		{
			Dictionary<uint, int> aJDBAIEJIDH = AJDBAIEJIDH;
			int value = aJDBAIEJIDH.get_Item(PIFMPJDAIEN) + 1;
			aJDBAIEJIDH.set_Item(PIFMPJDAIEN, value);
		}
		else
		{
			LAEPELLMOBO.Add(PIFMPJDAIEN, KAGGIENLJDC);
			AJDBAIEJIDH.Add(PIFMPJDAIEN, 1);
		}
	}

	private void MJAJABLBAAD(uint FLAGOKDGNPL)
	{
		if (!BGDGBCGPKID.TryGetValue(FLAGOKDGNPL, out var value))
		{
			NKPCJIMOOLG.HCACLDKOOCC($"尝试取消注册未注册的过的ConditionBase, Type: {FLAGOKDGNPL}!");
		}
		else if (value > 1)
		{
			Dictionary<uint, int> bGDGBCGPKID = BGDGBCGPKID;
			int value2 = bGDGBCGPKID.get_Item(FLAGOKDGNPL) - 1;
			bGDGBCGPKID.set_Item(FLAGOKDGNPL, value2);
		}
		else
		{
			NALNCEKELPI.Remove(FLAGOKDGNPL);
			BGDGBCGPKID.Remove(FLAGOKDGNPL);
		}
	}

	private void AJPNGHPINIK(uint INHNJHAKMBH)
	{
		GGFEFBFMOCL(INHNJHAKMBH);
	}

	public EGAOMADGDDO IEPNGNIOGKE(EEOOCJKKFLF MLJAAIOBKGA)
	{
		return new EGAOMADGDDO
		{
			NALNCEKELPI = MLJAAIOBKGA.LCFLIKEAFNJ(NALNCEKELPI),
			LAEPELLMOBO = MLJAAIOBKGA.LCFLIKEAFNJ(LAEPELLMOBO),
			MFPDMLJPANG = MLJAAIOBKGA.LCFLIKEAFNJ(MFPDMLJPANG),
			BGDGBCGPKID = MLJAAIOBKGA.LCFLIKEAFNJ(BGDGBCGPKID),
			AJDBAIEJIDH = MLJAAIOBKGA.LCFLIKEAFNJ(AJDBAIEJIDH),
			AEGBIMNIHJP = MLJAAIOBKGA.LCFLIKEAFNJ(AEGBIMNIHJP),
			GILFIAEHKJJ = MLJAAIOBKGA.JFMHLCOKBOA(GILFIAEHKJJ),
			JNENHIICPIH = MLJAAIOBKGA.DCNPFJFDNCK(JNENHIICPIH)
		};
	}

	public void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
	{
		OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
		if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
		{
			MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
			MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, IEPNGNIOGKE(MLJAAIOBKGA));
			MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
		}
	}

	private void KPCBIGPMEIM(uint NDJODELPCEN)
	{
		LONLIAKFGHO dataById = LKPKEOCIFAI.AMBGHBOMHKO.GetDataById(NDJODELPCEN);
		if (dataById == null)
		{
			return;
		}
		if (!KLFICEKGIPK.TryGetValue(dataById.PAPJDGEPNMB, out var value))
		{
			NKPCJIMOOLG.HCACLDKOOCC($"尝试查找未注册的EffectParser, Type: {dataById.PAPJDGEPNMB}!");
			return;
		}
		BBLCPFOAICF bBLCPFOAICF = value.MMLBKJCAOIJ(NDJODELPCEN);
		if (bBLCPFOAICF == null)
		{
			NKPCJIMOOLG.HCACLDKOOCC($"Effect解析失败, EffectId: {NDJODELPCEN}   Type: {dataById.PAPJDGEPNMB}!");
		}
		else
		{
			NDDEDHELDGD(NDJODELPCEN, bBLCPFOAICF);
		}
	}

	private void DFAJLBNHINA(IList<uint> INHNJHAKMBH)
	{
		if (INHNJHAKMBH == null)
		{
			return;
		}
		foreach (uint item in INHNJHAKMBH)
		{
			FMAKNPCHCED(item);
		}
	}

	protected void KDDHKNKGMEJ(in EGAOMADGDDO FDNBKLADPKD, EEOOCJKKFLF MLJAAIOBKGA)
	{
		Dictionary<uint, DBCJAJJHMCP> nALNCEKELPI = MLJAAIOBKGA.KPDIFGAPCPB<Dictionary<uint, DBCJAJJHMCP>, uint, DBCJAJJHMCP>(FDNBKLADPKD.NALNCEKELPI);
		NALNCEKELPI = nALNCEKELPI;
		Dictionary<uint, ADBGGKDAPEN> lAEPELLMOBO = MLJAAIOBKGA.KPDIFGAPCPB<Dictionary<uint, ADBGGKDAPEN>, uint, ADBGGKDAPEN>(FDNBKLADPKD.LAEPELLMOBO);
		LAEPELLMOBO = lAEPELLMOBO;
		Dictionary<uint, BBLCPFOAICF> mFPDMLJPANG = MLJAAIOBKGA.KPDIFGAPCPB<Dictionary<uint, BBLCPFOAICF>, uint, BBLCPFOAICF>(FDNBKLADPKD.MFPDMLJPANG);
		MFPDMLJPANG = mFPDMLJPANG;
		Dictionary<uint, int> bGDGBCGPKID = MLJAAIOBKGA.KPDIFGAPCPB<Dictionary<uint, int>, uint, int>(FDNBKLADPKD.BGDGBCGPKID);
		BGDGBCGPKID = bGDGBCGPKID;
		Dictionary<uint, int> aJDBAIEJIDH = MLJAAIOBKGA.KPDIFGAPCPB<Dictionary<uint, int>, uint, int>(FDNBKLADPKD.AJDBAIEJIDH);
		AJDBAIEJIDH = aJDBAIEJIDH;
		Dictionary<uint, int> aEGBIMNIHJP = MLJAAIOBKGA.KPDIFGAPCPB<Dictionary<uint, int>, uint, int>(FDNBKLADPKD.AEGBIMNIHJP);
		AEGBIMNIHJP = aEGBIMNIHJP;
		HashSet<uint> gILFIAEHKJJ = MLJAAIOBKGA.HMAHCAJJIFG<HashSet<uint>, uint>(FDNBKLADPKD.GILFIAEHKJJ);
		GILFIAEHKJJ = gILFIAEHKJJ;
		JNENHIICPIH = MLJAAIOBKGA.DIIELFEDCEA<INNEPKDCCGK>(FDNBKLADPKD.JNENHIICPIH);
	}

	public static void NFLBJKPEMJM(IFFCMEAJHMC PAPJDGEPNMB, DELEADCNEEF KDMBHMKMKKP)
	{
		if (!CBJEJMNLGGE.ContainsKey(PAPJDGEPNMB))
		{
			CBJEJMNLGGE.Add(PAPJDGEPNMB, KDMBHMKMKKP);
		}
	}

	public void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
	{
		HNHBCCDGDDP.POKFADCPIHE<Dictionary<uint, DBCJAJJHMCP>, uint, DBCJAJJHMCP>(NALNCEKELPI);
		NALNCEKELPI = null;
		HNHBCCDGDDP.POKFADCPIHE<Dictionary<uint, ADBGGKDAPEN>, uint, ADBGGKDAPEN>(LAEPELLMOBO);
		LAEPELLMOBO = null;
		HNHBCCDGDDP.POKFADCPIHE<Dictionary<uint, BBLCPFOAICF>, uint, BBLCPFOAICF>(MFPDMLJPANG);
		MFPDMLJPANG = null;
		HNHBCCDGDDP.POKFADCPIHE<Dictionary<uint, int>, uint, int>(BGDGBCGPKID);
		BGDGBCGPKID = null;
		HNHBCCDGDDP.POKFADCPIHE<Dictionary<uint, int>, uint, int>(AJDBAIEJIDH);
		AJDBAIEJIDH = null;
		HNHBCCDGDDP.POKFADCPIHE<Dictionary<uint, int>, uint, int>(AEGBIMNIHJP);
		AEGBIMNIHJP = null;
		HNHBCCDGDDP.CNCPCIANMPM<HashSet<uint>, uint>(GILFIAEHKJJ);
		GILFIAEHKJJ = null;
		JNENHIICPIH = null;
	}
}
