using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FGNLMNGJLCM
{
	private Transform KDEEIFHFNEE;

	private ScrollListChild EANLGNOHIBE;

	private PKHILNAEEMJ JIPMMENKHPG;

	private bool PELPOJIADEC;

	public bool LCKAJMEMNGB;

	private bool KOOAAIJOPNA;

	private EEMLEKMCKEM LIBGMKLAIJM;

	private AJKNCHEJGEA PDFIFJDDOGB;

	private bool HHCNENDLMBM;

	private bool IDALOJLBDIL;

	private Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton HLIJFLBNEJI;

	private Text HEKKHOILICA;

	private RectTransform EOBGKDBDOME;

	private Animator DBMGOJPDOKN;

	private Text FCJGBLAINCN;

	private Image GCLAMIDCKEG;

	private Image EKGKGMEMMGK;

	private RectTransform PJHIPKKFCBK;

	private Image PFDGNLCEPMH;

	private RectTransform PMHLCLCGONE;

	[CompilerGenerated]
	private void MFKPDHFCGAF(object BPHHALPPCME)
	{
		KOOAAIJOPNA = false;
		PDFIFJDDOGB = null;
		JALFHEHFJCL();
	}

	public void JLILENIOOCC(bool ANCILHJGJMO)
	{
		if (!HNPDKPBBNJF.HKAJBNMPFNJ(EOBGKDBDOME))
		{
			PJHIPKKFCBK.KJKHOEOBEPE(PELPOJIADEC && !ANCILHJGJMO);
		}
	}

	private void EHHDIGMOFAA()
	{
		if (GCLAMIDCKEG != null)
		{
			GCLAMIDCKEG.color = Color.white;
		}
		HEKKHOILICA.text = string.Format(LIBGMKLAIJM.AKGAKMDGDOC());
		PMHLCLCGONE.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (LIBGMKLAIJM.DDKBEGNNMIK(out var OPOCALNNACM))
		{
			EKGKGMEMMGK.KJKHOEOBEPE(JLDANEKNAAH: false);
			PFDGNLCEPMH.KJKHOEOBEPE(JLDANEKNAAH: false);
			GCLAMIDCKEG.KJKHOEOBEPE(JLDANEKNAAH: true);
			if (OPOCALNNACM.Item1 == BPNIJPGCKBD.Duty)
			{
				FAEIKKPAJNL(APCFNMEIDEM.CKOFPPACCAC((int)OPOCALNNACM.Item2));
			}
		}
		else if (!DFLJPAPCPNL())
		{
			if (NEABACLEHGN())
			{
				EKGKGMEMMGK.KJKHOEOBEPE(JLDANEKNAAH: false);
				PFDGNLCEPMH.KJKHOEOBEPE(JLDANEKNAAH: false);
				GCLAMIDCKEG.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			else if (LIBGMKLAIJM.CFHCDPHLFGL)
			{
				EKGKGMEMMGK.KJKHOEOBEPE(JLDANEKNAAH: false);
				PFDGNLCEPMH.KJKHOEOBEPE(JLDANEKNAAH: true);
				GCLAMIDCKEG.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			else
			{
				EKGKGMEMMGK.KJKHOEOBEPE(JLDANEKNAAH: true);
				PFDGNLCEPMH.KJKHOEOBEPE(JLDANEKNAAH: false);
				GCLAMIDCKEG.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
	}

	public void HEIOIBOCHLK()
	{
		if (!(KDEEIFHFNEE == null) && LIBGMKLAIJM != null && LCKAJMEMNGB && !KOOAAIJOPNA)
		{
			EHHDIGMOFAA();
			HHCNENDLMBM = true;
			LHJOGKCFBBF();
		}
	}

	public void MHEEICBDOEE()
	{
		HHCNENDLMBM = false;
		IDALOJLBDIL = false;
		if (LBKIEKEGODH.KAKGOBDGHCI())
		{
			HLIJFLBNEJI.onClick.RemoveListener(FABOJDPIMLK);
		}
		else
		{
			HLIJFLBNEJI.enabled = true;
		}
		KDEEIFHFNEE = null;
		JIPMMENKHPG = null;
		LIBGMKLAIJM = null;
		PELPOJIADEC = false;
		LCKAJMEMNGB = false;
		KOOAAIJOPNA = false;
		if (PDFIFJDDOGB != null)
		{
			PDFIFJDDOGB.OFCHJEBIIKP();
			PDFIFJDDOGB = null;
		}
	}

	public FGNLMNGJLCM()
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

	private bool FDMGFGHDJHM(GHCJGELIJML BBBCBJOMFIE)
	{
		if (!OOJNGADBFIK.DDKIEOPNEJF(BBBCBJOMFIE, out var ONKHCFCMHDE))
		{
			return false;
		}
		string gKDIGOENCBN = ONKHCFCMHDE.GKDIGOENCBN;
		Sprite sprite = (string.IsNullOrEmpty(gKDIGOENCBN) ? null : APCFNMEIDEM.FMDKIMCMDMB(gKDIGOENCBN));
		if (sprite == null)
		{
			return false;
		}
		FAEIKKPAJNL(sprite);
		return true;
	}

	public void FABOJDPIMLK()
	{
		if (LIBGMKLAIJM != null)
		{
			NOIBENINIII nOIBENINIII = DMAIBPDOCDD.NCNAIGCOEIB.GFNAAIIAOCK.AGKLHECLKBL;
			if (CDCLGCKOLNM.CIFICAPLELP(nOIBENINIII))
			{
				nOIBENINIII.KGEIICEKNJL.MNLOHFJJBLJ(LIBGMKLAIJM);
			}
		}
	}

	private bool CCPCODKOALO()
	{
		if (DBMGOJPDOKN != null && DBMGOJPDOKN.isActiveAndEnabled)
		{
			return DBMGOJPDOKN.isInitialized;
		}
		return false;
	}

	public void NLALMFKELLJ()
	{
		if (!PELPOJIADEC && LIBGMKLAIJM != null)
		{
			JIPMMENKHPG.MONNJFEDIJJ(this);
		}
	}

	public void PFCMEJCNCJO(int JFDBEBMJNEE)
	{
		if (LBKIEKEGODH.KAKGOBDGHCI())
		{
			KDEEIFHFNEE.transform.SetSiblingIndex(JFDBEBMJNEE + 1);
		}
		else
		{
			KDEEIFHFNEE.transform.SetSiblingIndex(JFDBEBMJNEE);
		}
	}

	public void FCBNHDKJMLK()
	{
		HEIOIBOCHLK();
	}

	public void MLOGMAKDOEA(bool BBIDFCCAKMM, bool IDJOLHPECMD, bool ANCILHJGJMO)
	{
		bool flag = IDJOLHPECMD && CCPCODKOALO();
		if (flag)
		{
			DBMGOJPDOKN.SetBool("Bool", LIBGMKLAIJM.DDJOICBAOMO(DMAIBPDOCDD.NCNAIGCOEIB.GFNAAIIAOCK.AGKLHECLKBL));
		}
		PELPOJIADEC = BBIDFCCAKMM;
		DMAIBPDOCDD.NCNAIGCOEIB.GFNAAIIAOCK.PNNOCLNCJMC.NKKEJDKGIKJ(LIBGMKLAIJM.LAGNECEFGEM.MCJPFDOOONA, BBIDFCCAKMM);
		if (HNPDKPBBNJF.HKAJBNMPFNJ(EOBGKDBDOME))
		{
			return;
		}
		if (flag)
		{
			DBMGOJPDOKN.ResetTrigger("Highlighted");
			DBMGOJPDOKN.ResetTrigger("Normal");
			if (BBIDFCCAKMM)
			{
				DBMGOJPDOKN.SetTrigger("Highlighted");
			}
			else
			{
				DBMGOJPDOKN.SetTrigger("Normal");
			}
		}
		EOBGKDBDOME.gameObject.SetActive(BBIDFCCAKMM);
		PJHIPKKFCBK.KJKHOEOBEPE(BBIDFCCAKMM && !ANCILHJGJMO);
	}

	public void DNDDCNOHPFJ()
	{
		if (!(KDEEIFHFNEE == null) && LIBGMKLAIJM != null && LCKAJMEMNGB)
		{
			EHHDIGMOFAA();
		}
	}

	public void ENGADFKMDHK(bool LJFMEEHFADN)
	{
		if (PELPOJIADEC)
		{
			JIPMMENKHPG.MONNJFEDIJJ(null);
		}
		HHCNENDLMBM = false;
		IDALOJLBDIL = false;
		HLIJFLBNEJI.interactable = false;
		LCKAJMEMNGB = false;
		LIBGMKLAIJM = null;
		if (PDFIFJDDOGB != null)
		{
			PDFIFJDDOGB.OFCHJEBIIKP();
			PDFIFJDDOGB = null;
		}
		if (LJFMEEHFADN && CCPCODKOALO())
		{
			EHMDJBPDNHP();
			DBMGOJPDOKN.SetTrigger("FadeOut");
			KOOAAIJOPNA = true;
			PDFIFJDDOGB = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.16f, (object BPHHALPPCME) =>
			{
				KOOAAIJOPNA = false;
				PDFIFJDDOGB = null;
				JALFHEHFJCL();
			});
		}
		else
		{
			KOOAAIJOPNA = false;
			JALFHEHFJCL();
		}
		if (!HNPDKPBBNJF.HKAJBNMPFNJ(EOBGKDBDOME))
		{
			EOBGKDBDOME.gameObject.SetActive(value: false);
		}
		PJHIPKKFCBK.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private bool DFLJPAPCPNL()
	{
		if (!LIBGMKLAIJM.IJPDPFMMIHM(out var JIIPEPEMJPO))
		{
			return false;
		}
		LKPOBDHKNKA lKPOBDHKNKA = JCFBEKBMEJI.DALEECININJ;
		if (lKPOBDHKNKA == null || !lKPOBDHKNKA.KMPCABJPFMF(JIIPEPEMJPO, out var NLNIODAMACF) || NLNIODAMACF == null)
		{
			return false;
		}
		bool flag = NLNIODAMACF.BFNMHCFDELN == PABGMDOBDPM.CanFinish || NLNIODAMACF.BFNMHCFDELN == PABGMDOBDPM.Finished;
		PFDGNLCEPMH.KJKHOEOBEPE(flag);
		MILELMBOCLO mILELMBOCLO = lKPOBDHKNKA.HGDPGLJBLDN();
		PMHLCLCGONE.KJKHOEOBEPE(!flag && mILELMBOCLO.AFFJPPPMDLD && mILELMBOCLO.DBOHNGAAECE == JIIPEPEMJPO);
		if (flag)
		{
			EKGKGMEMMGK.KJKHOEOBEPE(JLDANEKNAAH: false);
			GCLAMIDCKEG.KJKHOEOBEPE(JLDANEKNAAH: false);
			return true;
		}
		bool flag2 = FDMGFGHDJHM(NLNIODAMACF) || NEABACLEHGN();
		EKGKGMEMMGK.KJKHOEOBEPE(!flag2);
		GCLAMIDCKEG.KJKHOEOBEPE(flag2);
		return true;
	}

	public void EHMDJBPDNHP()
	{
		DBMGOJPDOKN.ResetTrigger("FadeIn");
		DBMGOJPDOKN.ResetTrigger("FadeOut");
	}

	public bool BOACKBAJKII(out float CMENPPKKNAC)
	{
		CMENPPKKNAC = float.MaxValue;
		if (!LCKAJMEMNGB)
		{
			return false;
		}
		if (LIBGMKLAIJM == null || LIBGMKLAIJM.LAGNECEFGEM == null || LIBGMKLAIJM.LAGNECEFGEM.MCJPFDOOONA == null)
		{
			return false;
		}
		Vector3 vector = DMAIBPDOCDD.NCNAIGCOEIB.GFNAAIIAOCK.AGKLHECLKBL.COAJIAIFHLN.NNIKPDKALCI;
		Vector3 position = LIBGMKLAIJM.LAGNECEFGEM.MCJPFDOOONA.DIMLPEDMIBI.FMFKPIGFEJD.position;
		Vector3 vector2 = vector - position;
		CMENPPKKNAC = Vector3.SqrMagnitude(new Vector3(vector2.x, 0f, vector2.z));
		return true;
	}

	public void LLKKLGIOMMI(EEMLEKMCKEM HIKCGIHCPJB, int JFDBEBMJNEE)
	{
		HHAHKCHBOLM();
		LIBGMKLAIJM = HIKCGIHCPJB;
		LCKAJMEMNGB = true;
		KOOAAIJOPNA = false;
		HLIJFLBNEJI.interactable = true;
		EHHDIGMOFAA();
		if (PDFIFJDDOGB != null)
		{
			PDFIFJDDOGB.OFCHJEBIIKP();
			PDFIFJDDOGB = null;
		}
		HHCNENDLMBM = true;
		PFCMEJCNCJO(JFDBEBMJNEE);
		LHJOGKCFBBF();
	}

	private void OHDMAJGCOJG(KeyCode CLPIBAHMDDP)
	{
		MHCKECCEIAH.HHLHDJKKDAG(EOBGKDBDOME.transform)?.KOBKKHFICPO(CLPIBAHMDDP);
	}

	private void JALFHEHFJCL()
	{
		HHCNENDLMBM = false;
		IDALOJLBDIL = false;
		if (!(KDEEIFHFNEE == null))
		{
			DBMGOJPDOKN.keepAnimatorControllerStateOnDisable = false;
			if (LBKIEKEGODH.KAKGOBDGHCI())
			{
				HLIJFLBNEJI.onClick.RemoveListener(FABOJDPIMLK);
				HLIJFLBNEJI.enabled = true;
			}
			else
			{
				HLIJFLBNEJI.enabled = false;
			}
			EANLGNOHIBE.HPHCNHJIOMP(KDEEIFHFNEE);
			KDEEIFHFNEE = null;
		}
	}

	private bool NEABACLEHGN()
	{
		if (!LIBGMKLAIJM.FOALNJPDLOJ(out var PNGCMDKCJHK))
		{
			return false;
		}
		Sprite sprite = APCFNMEIDEM.FMDKIMCMDMB(PNGCMDKCJHK);
		if (sprite == null)
		{
			return false;
		}
		FAEIKKPAJNL(sprite);
		return true;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
		if (IDJOLHPECMD)
		{
			HEIOIBOCHLK();
		}
		else
		{
			IDALOJLBDIL = false;
		}
	}

	public void OOBMAFNFHCM()
	{
		if (LIBGMKLAIJM != null && CCPCODKOALO())
		{
			DBMGOJPDOKN.SetBool("Bool", LIBGMKLAIJM.DDJOICBAOMO(DMAIBPDOCDD.NCNAIGCOEIB.GFNAAIIAOCK.AGKLHECLKBL));
		}
	}

	public void IICDKMLMEOI(bool EFDKDLOJPBC)
	{
		LCKAJMEMNGB = EFDKDLOJPBC;
		if (EFDKDLOJPBC)
		{
			EHHDIGMOFAA();
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HLIJFLBNEJI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Interactive");
		HEKKHOILICA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		if (!LBKIEKEGODH.KAKGOBDGHCI())
		{
			EOBGKDBDOME = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Key");
			FCJGBLAINCN = MHCKECCEIAH.HHLHDJKKDAG(EOBGKDBDOME);
			PJHIPKKFCBK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Mouse");
		}
		DBMGOJPDOKN = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
		DBMGOJPDOKN.keepAnimatorControllerStateOnDisable = true;
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		EKGKGMEMMGK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Dot");
		PFDGNLCEPMH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Complete");
		PMHLCLCGONE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Track");
	}

	private void FAEIKKPAJNL(Sprite IFECOKPIPNB)
	{
		if (!(GCLAMIDCKEG == null))
		{
			GCLAMIDCKEG.sprite = IFECOKPIPNB;
		}
	}

	public void LHJOGKCFBBF()
	{
		if (KDEEIFHFNEE == null || LIBGMKLAIJM == null || !LCKAJMEMNGB || KOOAAIJOPNA)
		{
			return;
		}
		if (!KDEEIFHFNEE.gameObject.activeInHierarchy || !CCPCODKOALO())
		{
			IDALOJLBDIL = false;
		}
		else
		{
			if (!HHCNENDLMBM && IDALOJLBDIL && (DBMGOJPDOKN.IsInTransition(0) || !DBMGOJPDOKN.GetCurrentAnimatorStateInfo(0).IsName("Empty")))
			{
				return;
			}
			EHMDJBPDNHP();
			DBMGOJPDOKN.SetTrigger("FadeIn");
			DBMGOJPDOKN.SetBool("Bool", LIBGMKLAIJM.DDJOICBAOMO(DMAIBPDOCDD.NCNAIGCOEIB.GFNAAIIAOCK.AGKLHECLKBL));
			if (!HNPDKPBBNJF.HKAJBNMPFNJ(EOBGKDBDOME))
			{
				DBMGOJPDOKN.ResetTrigger("Highlighted");
				DBMGOJPDOKN.ResetTrigger("Normal");
				if (PELPOJIADEC)
				{
					DBMGOJPDOKN.SetTrigger("Highlighted");
				}
				else
				{
					DBMGOJPDOKN.SetTrigger("Normal");
				}
			}
			HHCNENDLMBM = false;
			IDALOJLBDIL = true;
		}
	}

	public void BIPHEMFGAFD(ScrollListChild IIHMKDNGOAA, PKHILNAEEMJ OENHPMBDGMN)
	{
		JIPMMENKHPG = OENHPMBDGMN;
		EANLGNOHIBE = IIHMKDNGOAA;
		PELPOJIADEC = false;
		LCKAJMEMNGB = false;
		KOOAAIJOPNA = false;
		LIBGMKLAIJM = null;
	}

	private void HHAHKCHBOLM()
	{
		if (!(KDEEIFHFNEE != null))
		{
			KDEEIFHFNEE = EANLGNOHIBE.JBJILGPFMHJ();
			CABFAEFNFJI(KDEEIFHFNEE);
			DBMGOJPDOKN.keepAnimatorControllerStateOnDisable = true;
			if (LBKIEKEGODH.KAKGOBDGHCI())
			{
				HLIJFLBNEJI.onClick.AddListener(FABOJDPIMLK);
				HLIJFLBNEJI.enabled = true;
			}
			else
			{
				HLIJFLBNEJI.enabled = false;
			}
			if (!HNPDKPBBNJF.HKAJBNMPFNJ(EOBGKDBDOME))
			{
				DMAIBPDOCDD.LCCKJLDEKND.MFLKIGNCGGK(AMGPMBCLBIO.Interact, OHDMAJGCOJG);
				EOBGKDBDOME.gameObject.SetActive(value: false);
			}
			PJHIPKKFCBK.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}
}
