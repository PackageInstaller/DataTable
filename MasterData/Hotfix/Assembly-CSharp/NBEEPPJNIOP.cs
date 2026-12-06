using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CommonFrameWork;

public class NBEEPPJNIOP : Singleton<NBEEPPJNIOP>
{
	private DPDHDEHDNAG FLHHMBCCNEJ;

	public async Task<global::GCIKIDGGLHL<DPDHDEHDNAG>> OPOMAHEDOKF(uint LCHBIFICKIB, uint OILOCBFJNAI)
	{
		if (!DFDCJEJFMNG(LCHBIFICKIB, OILOCBFJNAI, out var _, out var _))
		{
			return global::GCIKIDGGLHL<DPDHDEHDNAG>.BAHKNEBAFDF;
		}
		global::GCIKIDGGLHL<DPDHDEHDNAG> result = await OGOCIJPIFPC.JCFDFAPAGLN<DPDHDEHDNAG, FIDHOBAMOMB>(new FIDHOBAMOMB
		{
			FHIJJKLFAHG = LCHBIFICKIB
		});
		FLHHMBCCNEJ = result.KMJFHKHIHJC;
		return result;
	}

	public int KCCKGBBLIHM(long IMLCKNJCCOI, uint EEDJKGBKIAG)
	{
		_ = -92;
		/*Error near IL_0002: Invalid branch target*/;
	}

	public LDEKHMNHICJ BEIHDKPBNJD(uint OAENJCJJELG, uint EMOAEIIAJCD)
	{
		ELNKOHHDJII dataById = LKPKEOCIFAI.NJALCOALAOC.GetDataById(EMOAEIIAJCD);
		if (dataById == null)
		{
			return null;
		}
		List<uint> list = dataById.PFDFBLLGMIF.ToList();
		list.Sort();
		for (int num = list.Count - 1; num >= 0; num--)
		{
			uint num2 = list.get_Item(num);
			if (IMPGHCAPJFD(OAENJCJJELG, num2, out var _))
			{
				return LKPKEOCIFAI.DBHJCKNNKKC.GetDataById(num2);
			}
		}
		return null;
	}

	public bool CCKBLIOKMFD(uint EMOAEIIAJCD)
	{
		ELNKOHHDJII dataById = LKPKEOCIFAI.NJALCOALAOC.GetDataById(EMOAEIIAJCD);
		if (dataById == null)
		{
			return false;
		}
		MNCHEBGKFDC dataById2 = LKPKEOCIFAI.OBCDCCCGFOG.GetDataById(dataById.IHHCGFHDAOF);
		if (dataById2 == null)
		{
			return false;
		}
		if (FLHHMBCCNEJ == null)
		{
			return false;
		}
		uint num = KJLPJPCEGBF(EMOAEIIAJCD);
		foreach (uint item in dataById2.CJMOHNKPPKA)
		{
			if (num >= item && !EDLALKJILIH(item))
			{
				return true;
			}
		}
		return false;
	}

	public async Task<global::GCIKIDGGLHL<MNBFMKKAMHF>> IMNNBMIHOMP(uint LCHBIFICKIB, uint OILOCBFJNAI, uint CJMOHNKPPKA)
	{
		if (!DFDCJEJFMNG(LCHBIFICKIB, OILOCBFJNAI, out var _, out var _))
		{
			return global::GCIKIDGGLHL<MNBFMKKAMHF>.BAHKNEBAFDF;
		}
		global::GCIKIDGGLHL<MNBFMKKAMHF> result = await OGOCIJPIFPC.JCFDFAPAGLN<MNBFMKKAMHF, JKGAMLKBIPE>(new JKGAMLKBIPE
		{
			FHIJJKLFAHG = LCHBIFICKIB,
			BMEIDPOBFAE = CJMOHNKPPKA
		});
		if (result.FFLPOHGNOJL())
		{
			if (FLHHMBCCNEJ == null)
			{
				FLHHMBCCNEJ = new DPDHDEHDNAG();
			}
			FLHHMBCCNEJ.CKIININLDNC.Add(result.KMJFHKHIHJC.BMEIDPOBFAE);
		}
		return result;
	}

	private bool NHGLLNMBCGN(uint OAENJCJJELG, uint HELGGKNPENJ)
	{
		if (!IMPGHCAPJFD(OAENJCJJELG, HELGGKNPENJ, out var _))
		{
			return false;
		}
		if (KIMPCFOKICH(OAENJCJJELG, HELGGKNPENJ))
		{
			return false;
		}
		return true;
	}

	public string FDEKOEECKGB(uint OAENJCJJELG, uint HELGGKNPENJ)
	{
		IMPGHCAPJFD(OAENJCJJELG, HELGGKNPENJ, out var EIDDALLNDMF);
		return EIDDALLNDMF;
	}

	public bool IHMONHDLMFI(uint KDABBICNPDJ, uint OILOCBFJNAI)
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
		if (!DFDCJEJFMNG(dataById.IHCHOJFOAAJ, OILOCBFJNAI, out var KNPGPGKIGOM, out var _))
		{
			return false;
		}
		if (!dataById2.IHKPHLFBMKJ.TryGetValue(OILOCBFJNAI, out var value))
		{
			return false;
		}
		return IHMONHDLMFI(KNPGPGKIGOM, value);
	}

	public void HIEEPMPIBJD()
	{
		FLHHMBCCNEJ = null;
	}

	public bool IHMONHDLMFI(FIIHKPPPKLA KNPGPGKIGOM, uint EMOAEIIAJCD)
	{
		if (KNPGPGKIGOM == null)
		{
			return false;
		}
		ELNKOHHDJII dataById = LKPKEOCIFAI.NJALCOALAOC.GetDataById(EMOAEIIAJCD);
		if (dataById == null)
		{
			return false;
		}
		foreach (uint item in dataById.PFDFBLLGMIF)
		{
			if (PDFFMDEKCHO(KNPGPGKIGOM.IHCHOJFOAAJ, item))
			{
				return true;
			}
		}
		return CCKBLIOKMFD(EMOAEIIAJCD);
	}

	public bool IMPGHCAPJFD(uint OAENJCJJELG, uint HELGGKNPENJ, out string EIDDALLNDMF)
	{
		FIIHKPPPKLA dataById = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(OAENJCJJELG);
		return IMPGHCAPJFD(dataById, HELGGKNPENJ, out EIDDALLNDMF);
	}

	public void LDPHGFDIFGG(uint OAENJCJJELG, uint HELGGKNPENJ)
	{
		PGCDLFJOLEL.JLMFMPLFJFL("IsNewOpenOfPuzzleStage{0}{1}", 1, OAENJCJJELG, HELGGKNPENJ);
	}

	public bool PDFFMDEKCHO(uint OAENJCJJELG, uint HELGGKNPENJ)
	{
		return NHGLLNMBCGN(OAENJCJJELG, HELGGKNPENJ);
	}

	public bool IMPGHCAPJFD(uint KDABBICNPDJ, uint OILOCBFJNAI, uint HELGGKNPENJ, out string EIDDALLNDMF)
	{
		if (!Singleton<FDBHFFLALCK>.Instance.IGKKBMEHGFP(KDABBICNPDJ, OILOCBFJNAI, out var KNPGPGKIGOM, out var _))
		{
			EIDDALLNDMF = string.Empty;
			return false;
		}
		return IMPGHCAPJFD(KNPGPGKIGOM, HELGGKNPENJ, out EIDDALLNDMF);
	}

	public bool EDLALKJILIH(uint CJMOHNKPPKA)
	{
		if (FLHHMBCCNEJ == null)
		{
			return false;
		}
		return FLHHMBCCNEJ.CKIININLDNC.Contains(CJMOHNKPPKA);
	}

	public bool DFDCJEJFMNG(uint KDABBICNPDJ, uint OILOCBFJNAI, out FIIHKPPPKLA KNPGPGKIGOM, out int PAPJDGEPNMB)
	{
		return Singleton<FDBHFFLALCK>.Instance.IGKKBMEHGFP(KDABBICNPDJ, OILOCBFJNAI, out KNPGPGKIGOM, out PAPJDGEPNMB);
	}

	public bool KIMPCFOKICH(uint OAENJCJJELG, uint HELGGKNPENJ)
	{
		return PGCDLFJOLEL.OOCOIBFDPPE("IsNewOpenOfPuzzleStage{0}{1}", OAENJCJJELG, HELGGKNPENJ) == 1;
	}

	public uint KJLPJPCEGBF(uint EMOAEIIAJCD)
	{
		ELNKOHHDJII dataById = LKPKEOCIFAI.NJALCOALAOC.GetDataById(EMOAEIIAJCD);
		if (dataById == null)
		{
			return 0u;
		}
		int num = 0;
		foreach (uint item in dataById.PFDFBLLGMIF)
		{
			LDEKHMNHICJ dataById2 = LKPKEOCIFAI.DBHJCKNNKKC.GetDataById(item);
			if (dataById2 != null)
			{
				OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(dataById2.FGFDEEDIBAO, NOFFPLPFIDD: false);
				if (oJKLJBHFLLF != null)
				{
					num += Singleton<ANLAMDLLMCM>.Instance.DICEOAAEAID((int)oJKLJBHFLLF.ILCLKEOEEBF);
				}
			}
		}
		return (uint)num;
	}

	public bool IMPGHCAPJFD(FIIHKPPPKLA KNPGPGKIGOM, uint HELGGKNPENJ, out string EIDDALLNDMF)
	{
		if (KNPGPGKIGOM == null)
		{
			EIDDALLNDMF = string.Empty;
			return false;
		}
		LDEKHMNHICJ dataById = LKPKEOCIFAI.DBHJCKNNKKC.GetDataById(HELGGKNPENJ);
		if (dataById == null)
		{
			EIDDALLNDMF = string.Empty;
			return false;
		}
		uint eEDJKGBKIAG = dataById.AONOBFFFPFK * 60;
		if (AGACMENOGGA(KNPGPGKIGOM.PJGLDKEOBNI, eEDJKGBKIAG))
		{
			if (dataById.ALIEKLKFKJL != 0)
			{
				uint num = dataById.ALIEKLKFKJL;
				LDEKHMNHICJ dataById2 = LKPKEOCIFAI.DBHJCKNNKKC.GetDataById(num);
				if (dataById2 == null)
				{
					EIDDALLNDMF = HOMJKCMHFCE.OEFJKLGKDEC(350101);
					return false;
				}
				OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(dataById2.FGFDEEDIBAO, NOFFPLPFIDD: false);
				if (oJKLJBHFLLF == null)
				{
					EIDDALLNDMF = HOMJKCMHFCE.OEFJKLGKDEC(350101);
					return false;
				}
				if (oJKLJBHFLLF.IGAHIEELFOG == 0L)
				{
					EIDDALLNDMF = HOMJKCMHFCE.OEFJKLGKDEC(350101);
					return false;
				}
			}
			EIDDALLNDMF = string.Empty;
			return true;
		}
		int num2 = KCCKGBBLIHM(KNPGPGKIGOM.PJGLDKEOBNI, dataById.AONOBFFFPFK * 60);
		EIDDALLNDMF = HOMJKCMHFCE.OEFJKLGKDEC(353005, num2);
		return false;
	}

	public bool AGACMENOGGA(long IMLCKNJCCOI, uint EEDJKGBKIAG)
	{
		_ = 5;
		/*Error near IL_0001: Unknown opcode: 0xA7*/;
	}
}
