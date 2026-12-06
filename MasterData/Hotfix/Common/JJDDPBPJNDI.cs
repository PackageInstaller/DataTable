using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using GF2.Data;

public class JJDDPBPJNDI : MHENBDMLMAE, AGJJAJMOEEO, ADBLGNPIBCJ
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct EECIGOMPIBK
	{
		public JJDDPBPJNDI condBriefView;
	}

	public HashSet<int> MCECGOJNAPA = new HashSet<int>();

	public HashSet<DevelopProperty> MHHLPMPBCDJ = new HashSet<DevelopProperty>();

	public ulong NFFKJPBFJEF;

	public virtual void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<GHMNLIIJMFL>(ICHKEFEMKFB), MLJAAIOBKGA);
	}

	public virtual void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
	{
		HNHBCCDGDDP.CNCPCIANMPM<HashSet<int>, int>(MCECGOJNAPA);
		MCECGOJNAPA = null;
		HNHBCCDGDDP.CNCPCIANMPM<HashSet<DevelopProperty>, DevelopProperty>(MHHLPMPBCDJ);
		MHHLPMPBCDJ = null;
		NFFKJPBFJEF = 0uL;
	}

	public static void KOMLIODNDII(DKKCLPNLJGG GGNDELMPEHE, JJDDPBPJNDI FLODIHHFNGO)
	{
		EECIGOMPIBK eECIGOMPIBK = default;
		eECIGOMPIBK.condBriefView = FLODIHHFNGO;
		eECIGOMPIBK.condBriefView.Clear();
		using List<List<int>>.Enumerator enumerator = GGNDELMPEHE.GGGLCIHLBOA();
		while (enumerator.MoveNext())
		{
			foreach (int item in enumerator.Current)
			{
				ONKIIIMJEGC dataById = LKPKEOCIFAI.CKBCJJPJGON.GetDataById(item);
				if (dataById == null)
				{
					continue;
				}
				CHAOEKHDHFF cHAOEKHDHFF = (CHAOEKHDHFF)dataById.PAPJDGEPNMB;
				switch (cHAOEKHDHFF)
				{
				case CHAOEKHDHFF.eHasBuff:
					foreach (int item2 in dataById.FKDFIKOBPEP.ECIEEIFPAII)
					{
						eECIGOMPIBK.condBriefView.MCECGOJNAPA.Add(item2);
					}
					break;
				case CHAOEKHDHFF.eHasClassBuff:
				{
					NBIJMFMOKDC dataById2 = LKPKEOCIFAI.EHCEKFPMFGO.GetDataById((long)dataById.CMHIDKANHNC.PAPJDGEPNMB, ignoreEmpty: true);
					if (dataById2 != null)
					{
						for (int i = 0; i < dataById2.FHDFDOHJHPE.Count; i++)
						{
							eECIGOMPIBK.condBriefView.MCECGOJNAPA.Add((int)dataById2.FHDFDOHJHPE[i]);
						}
					}
					break;
				}
				case CHAOEKHDHFF.eHasTypeBuff:
					eECIGOMPIBK.condBriefView.NFFKJPBFJEF |= dataById.CMHIDKANHNC.PAPJDGEPNMB;
					break;
				case CHAOEKHDHFF.eStageBuff:
				{
					AFHIAELMENI aFHIAELMENI = dataById.IFIGAJPJBEK;
					eECIGOMPIBK.condBriefView.MCECGOJNAPA.Add(aFHIAELMENI.IGJBLBDLILK);
					eECIGOMPIBK.condBriefView.MCECGOJNAPA.Add(aFHIAELMENI.NLPCHCJCFHL);
					break;
				}
				case CHAOEKHDHFF.eAlliesCount:
				case CHAOEKHDHFF.eEnemyCount:
				{
					FLGIIJLFNPM fLGIIJLFNPM = dataById.DOMGBGEEJGJ;
					eECIGOMPIBK.condBriefView.MCECGOJNAPA.Add(fLGIIJLFNPM.IJBKADCCPOK);
					eECIGOMPIBK.condBriefView.MCECGOJNAPA.Add(fLGIIJLFNPM.JHIELOOMMNN);
					eECIGOMPIBK.condBriefView.NFFKJPBFJEF |= fLGIIJLFNPM.JMMDIABPOPA;
					eECIGOMPIBK.condBriefView.NFFKJPBFJEF |= fLGIIJLFNPM.AILELDBFMNA;
					break;
				}
				}
				switch (cHAOEKHDHFF)
				{
				case CHAOEKHDHFF.ePropPercent:
				{
					PJLHLMNIDDH pJLHLMNIDDH = dataById.FIMHOPBBGGO;
					AFNNPEGOGCA(pJLHLMNIDDH.DFALLDMLKKG, ref eECIGOMPIBK);
					AFNNPEGOGCA(pJLHLMNIDDH.KCGOOOOLPGF, ref eECIGOMPIBK);
					break;
				}
				case CHAOEKHDHFF.ePropFixed:
					AFNNPEGOGCA(dataById.DHCFMEMCJJL.DFALLDMLKKG, ref eECIGOMPIBK);
					break;
				case CHAOEKHDHFF.ePropCompare:
				{
					OEIIHNKALKP oEIIHNKALKP = dataById.NJFHBKNAFAA;
					AFNNPEGOGCA(oEIIHNKALKP.JCJFNEAEIDM, ref eECIGOMPIBK);
					AFNNPEGOGCA(oEIIHNKALKP.JAONGHCNHNL, ref eECIGOMPIBK);
					AFNNPEGOGCA(oEIIHNKALKP.DPCNHDOICNN, ref eECIGOMPIBK);
					AFNNPEGOGCA(oEIIHNKALKP.KCEBDOHHEPH, ref eECIGOMPIBK);
					break;
				}
				case CHAOEKHDHFF.ePropDiffCompare:
				{
					JAKPBFJLHPF jAKPBFJLHPF = dataById.DOBACKFLHLL;
					AFNNPEGOGCA(jAKPBFJLHPF.EIMDFNHNBPL, ref eECIGOMPIBK);
					AFNNPEGOGCA(jAKPBFJLHPF.DGIHHCPBGPD, ref eECIGOMPIBK);
					break;
				}
				}
			}
		}
	}

	public GHMNLIIJMFL GKMCAPFMCJE(EEOOCJKKFLF MLJAAIOBKGA)
	{
		return new GHMNLIIJMFL
		{
			MCECGOJNAPA = MLJAAIOBKGA.JFMHLCOKBOA(MCECGOJNAPA),
			MHHLPMPBCDJ = MLJAAIOBKGA.JFMHLCOKBOA(MHHLPMPBCDJ),
			NFFKJPBFJEF = NFFKJPBFJEF
		};
	}

	public bool ACICCCDGLIF()
	{
		if (MCECGOJNAPA.Count != 0 || MHHLPMPBCDJ.Count != 0)
		{
			return false;
		}
		if (NFFKJPBFJEF != 0L)
		{
			return false;
		}
		return true;
	}

	protected void KDDHKNKGMEJ(in GHMNLIIJMFL LPGHLGFNECL, EEOOCJKKFLF MLJAAIOBKGA)
	{
		HashSet<int> mCECGOJNAPA = MLJAAIOBKGA.HMAHCAJJIFG<HashSet<int>, int>(LPGHLGFNECL.MCECGOJNAPA);
		MCECGOJNAPA = mCECGOJNAPA;
		HashSet<DevelopProperty> mHHLPMPBCDJ = MLJAAIOBKGA.HMAHCAJJIFG<HashSet<DevelopProperty>, DevelopProperty>(LPGHLGFNECL.MHHLPMPBCDJ);
		MHHLPMPBCDJ = mHHLPMPBCDJ;
		NFFKJPBFJEF = LPGHLGFNECL.NFFKJPBFJEF;
	}

	[CompilerGenerated]
	internal static void AFNNPEGOGCA(DevelopProperty LOFOELMBDBM, ref EECIGOMPIBK P_1)
	{
		if (LOFOELMBDBM != DevelopProperty.None)
		{
			P_1.condBriefView.MHHLPMPBCDJ.Add(LOFOELMBDBM);
		}
	}

	public void Clear()
	{
		MCECGOJNAPA?.Clear();
		MHHLPMPBCDJ?.Clear();
		NFFKJPBFJEF = 0uL;
	}

	public virtual void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
	{
		OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
		if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
		{
			MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
			MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, GKMCAPFMCJE(MLJAAIOBKGA));
			MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
		}
	}
}
