using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PAOMMPMAIHA
{
	private int JFDBEBMJNEE;

	private EOICOPLMKAL HFFBNOLPGEK;

	private CLHFHGJABNF AMNLAPCHKLM;

	private NBMHIEOAJJH LMFMAKKDNMJ = new NBMHIEOAJJH();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private GFButton FFMKONOGMHJ;

	private Animator KNLOEPNJDIK;

	private Text ALECGJNLLNK;

	[CompilerGenerated]
	private void OLCMCEFKCLL()
	{
		uint dEMPCKPCKPG = (uint)AMNLAPCHKLM.PAPJDGEPNMB;
		uint gLMHFKJLMDP = 0u;
		if (AMNLAPCHKLM.NMELFILMEOH.Count > 0)
		{
			gLMHFKJLMDP = AMNLAPCHKLM.NMELFILMEOH[0];
		}
		uint mDKCFBGGFFA = 2u;
		uint nOCDDIBFHED = AMNLAPCHKLM.IHCHOJFOAAJ;
		bool iGFDKGHPMNP = false;
		LMFMAKKDNMJ.EHHDIGMOFAA(dEMPCKPCKPG, gLMHFKJLMDP, mDKCFBGGFFA, nOCDDIBFHED, iGFDKGHPMNP);
		Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.GunPlotLog, null, LMFMAKKDNMJ);
		PBFFJGGCJIH.AKPGFBCHOBE();
		if (EBPOFLJGDIC != null)
		{
			EBPOFLJGDIC.DGMIHEGPOFM(OLNJLCGMCGL: false);
			EBPOFLJGDIC.MANDOPDKCMK(OLNJLCGMCGL: false);
		}
	}

	public void NOLOHKKKDAO()
	{
		bool value = true;
		int num = JFDBEBMJNEE;
		if (Singleton<JPNCPBHPNLA>.Instance.LDMMHBGKLHF(AMNLAPCHKLM.NMELFILMEOH[0]))
		{
			num++;
		}
		if (num == 1 && HFFBNOLPGEK.CBLHHMLLKCE == 1)
		{
			value = false;
		}
		else if (num == 2 && HFFBNOLPGEK.LNAPAONAFNB <= 20)
		{
			value = false;
		}
		KNLOEPNJDIK.SetBool("Bool", value);
	}

	[CompilerGenerated]
	private void BHDBNGBKDLM(GameObject MDLJCPCEJCM)
	{
		int num = JFDBEBMJNEE;
		if (Singleton<JPNCPBHPNLA>.Instance.LDMMHBGKLHF(AMNLAPCHKLM.NMELFILMEOH[0]))
		{
			num++;
		}
		switch (num)
		{
		case 0:
		{
			if (!(AMNLAPCHKLM.IBFFILGEKIN != ""))
			{
				break;
			}
			PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(AMNLAPCHKLM.NMELFILMEOH[0]);
			EBPOFLJGDIC.DGMIHEGPOFM(OLNJLCGMCGL: true);
			EBPOFLJGDIC.MANDOPDKCMK(OLNJLCGMCGL: true);
			PBFFJGGCJIH.LLCFHNLCHIG(dataById.IBFFILGEKIN + ".usm", DMOMGLOICFB.eVideoPath, () =>
			{
				uint dEMPCKPCKPG = (uint)AMNLAPCHKLM.PAPJDGEPNMB;
				uint gLMHFKJLMDP = 0u;
				if (AMNLAPCHKLM.NMELFILMEOH.Count > 0)
				{
					gLMHFKJLMDP = AMNLAPCHKLM.NMELFILMEOH[0];
				}
				uint mDKCFBGGFFA = 2u;
				uint nOCDDIBFHED = AMNLAPCHKLM.IHCHOJFOAAJ;
				bool iGFDKGHPMNP = false;
				LMFMAKKDNMJ.EHHDIGMOFAA(dEMPCKPCKPG, gLMHFKJLMDP, mDKCFBGGFFA, nOCDDIBFHED, iGFDKGHPMNP);
				Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.GunPlotLog, null, LMFMAKKDNMJ);
				PBFFJGGCJIH.AKPGFBCHOBE();
				if (EBPOFLJGDIC != null)
				{
					EBPOFLJGDIC.DGMIHEGPOFM(OLNJLCGMCGL: false);
					EBPOFLJGDIC.MANDOPDKCMK(OLNJLCGMCGL: false);
				}
			}, KDENJOBHODO: true, 1f, IJNGEGFKAHO: false, -1, 0, new uint[2] { dataById.KBPLKHOKBIM, dataById.CNABKHFNNCE });
			break;
		}
		case 1:
			if (HFFBNOLPGEK.CBLHHMLLKCE > 1)
			{
				if (ResUtils.AMCEDIBOBLD())
				{
					PMONGHLIIAK();
				}
				else
				{
					Singleton<CIKOJAGGNAH>.Instance.OACGHDDHOKL(AMNLAPCHKLM.NMELFILMEOH[0]);
				}
			}
			else
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(110059));
			}
			break;
		case 2:
			if (HFFBNOLPGEK.LNAPAONAFNB > 20)
			{
				if (ResUtils.AMCEDIBOBLD())
				{
					PMONGHLIIAK();
				}
				else
				{
					Singleton<CIKOJAGGNAH>.Instance.KOOHJGPAKNF(AMNLAPCHKLM.NMELFILMEOH[0]);
				}
			}
			else
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(110060));
			}
			break;
		}
	}

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
	}

	public PAOMMPMAIHA(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		ButtonEventTriggerListener.GMBACJEEACH(FFMKONOGMHJ.gameObject, 1u).onClick = (GameObject MDLJCPCEJCM) =>
		{
			int num = JFDBEBMJNEE;
			if (Singleton<JPNCPBHPNLA>.Instance.LDMMHBGKLHF(AMNLAPCHKLM.NMELFILMEOH[0]))
			{
				num++;
			}
			switch (num)
			{
			case 0:
				if (AMNLAPCHKLM.IBFFILGEKIN != "")
				{
					PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(AMNLAPCHKLM.NMELFILMEOH[0]);
					EBPOFLJGDIC.DGMIHEGPOFM(OLNJLCGMCGL: true);
					EBPOFLJGDIC.MANDOPDKCMK(OLNJLCGMCGL: true);
					PBFFJGGCJIH.LLCFHNLCHIG(dataById.IBFFILGEKIN + ".usm", DMOMGLOICFB.eVideoPath, () =>
					{
						uint dEMPCKPCKPG = (uint)AMNLAPCHKLM.PAPJDGEPNMB;
						uint gLMHFKJLMDP = 0u;
						if (AMNLAPCHKLM.NMELFILMEOH.Count > 0)
						{
							gLMHFKJLMDP = AMNLAPCHKLM.NMELFILMEOH[0];
						}
						uint mDKCFBGGFFA = 2u;
						uint nOCDDIBFHED = AMNLAPCHKLM.IHCHOJFOAAJ;
						bool iGFDKGHPMNP = false;
						LMFMAKKDNMJ.EHHDIGMOFAA(dEMPCKPCKPG, gLMHFKJLMDP, mDKCFBGGFFA, nOCDDIBFHED, iGFDKGHPMNP);
						Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.GunPlotLog, null, LMFMAKKDNMJ);
						PBFFJGGCJIH.AKPGFBCHOBE();
						if (EBPOFLJGDIC != null)
						{
							EBPOFLJGDIC.DGMIHEGPOFM(OLNJLCGMCGL: false);
							EBPOFLJGDIC.MANDOPDKCMK(OLNJLCGMCGL: false);
						}
					}, KDENJOBHODO: true, 1f, IJNGEGFKAHO: false, -1, 0, new uint[2] { dataById.KBPLKHOKBIM, dataById.CNABKHFNNCE });
				}
				break;
			case 1:
				if (HFFBNOLPGEK.CBLHHMLLKCE > 1)
				{
					if (ResUtils.AMCEDIBOBLD())
					{
						PMONGHLIIAK();
					}
					else
					{
						Singleton<CIKOJAGGNAH>.Instance.OACGHDDHOKL(AMNLAPCHKLM.NMELFILMEOH[0]);
					}
				}
				else
				{
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(110059));
				}
				break;
			case 2:
				if (HFFBNOLPGEK.LNAPAONAFNB > 20)
				{
					if (ResUtils.AMCEDIBOBLD())
					{
						PMONGHLIIAK();
					}
					else
					{
						Singleton<CIKOJAGGNAH>.Instance.KOOHJGPAKNF(AMNLAPCHKLM.NMELFILMEOH[0]);
					}
				}
				else
				{
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(110060));
				}
				break;
			}
		};
	}

	private void PMONGHLIIAK()
	{
		Singleton<GLPNLDJOLPF>.Instance.MOHGDHFBNFL(null, KHGIGPAOPDF: true);
	}

	public void PKBKGFGNFBL(CLHFHGJABNF JFHHJCFGEME, string LOFOELMBDBM, int JFDBEBMJNEE)
	{
		DCLHIBHKHKB.text = LOFOELMBDBM;
		ALECGJNLLNK.text = $"0{JFDBEBMJNEE + 1}";
		AMNLAPCHKLM = JFHHJCFGEME;
		HFFBNOLPGEK = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(JFHHJCFGEME.NMELFILMEOH[0]);
		this.JFDBEBMJNEE = JFDBEBMJNEE;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
