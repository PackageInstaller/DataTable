using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ECKGLKHHKNG : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public enum LKDJOIOOMLC
	{
		Polarity = 1,
		Calibration,
		Decompose
	}

	private string FGEANDDHBBM;

	private PACDLCIAFCK JJMOIGJDDKD;

	private PACDLCIAFCK IFOLJIIEKNP;

	private bool MMFEOMOCMGM;

	private Action JJKNCOLEFOO;

	private LKDJOIOOMLC FEEJEHECLHL = LKDJOIOOMLC.Polarity;

	private AJKNCHEJGEA POMJAFHMFNI;

	private GameObject KKEPGMEBKEG;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Animator KNLOEPNJDIK;

	private Text LEFLHILHEOH;

	private Text AKHHNPEEKOE;

	private RectTransform DABFGMJMKBB;

	private Image MPGMPIKJAEI;

	private Image OKPEIDJDKMK;

	private Image IGDLLOEKMBM;

	private Image HJJFKAAPBBD;

	private Image MFKJAPBBBAB;

	private RectTransform MIIBGMNJONP;

	private Image NKJJAEKHBPJ;

	private RectTransform OPKKJDLCEAB;

	private RectTransform AEBAMEABOIO;

	private RectTransform HFIFOOHKIBM;

	private RectTransform MDFIJJNGHLI;

	private RectTransform DDCIJKBBDBN;

	private RectTransform NGNOFNHIBGP;

	private Image GCLAMIDCKEG;

	private Text MDPHBEDHNFI;

	private Button MIGJLFBMGAN;

	private Button EKLHLCICAGO;

	private Text FLPKHBEKEOA;

	[CompilerGenerated]
	private void AIFEMELFONF()
	{
		DLODMMBEMDK(NGADOECMJMP: false);
		Singleton<IDIKFEAIMIJ>.Instance.ABPBKIKLJON(JJMOIGJDDKD.IHCHOJFOAAJ, JBHGONLKJKI: true, (int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO == -1000001)
			{
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(251050));
			}
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIChrWeaponPartsPolaritySuccessDialog);
			DLODMMBEMDK(NGADOECMJMP: true);
		});
		JJMOIGJDDKD.MKBLHKKBIPA();
	}

	private void MKFILCAHEFO()
	{
		Transform oPKKJDLCEAB = OPKKJDLCEAB;
		Transform aEBAMEABOIO = AEBAMEABOIO;
		bool flag = false;
		aEBAMEABOIO.EJIOKCJNFOL(JMIBAFKJDJF: false);
		List<MIJLJPAACOI> list = PACDLCIAFCK.FGLCMLIOPLN(JJMOIGJDDKD, HFIFOOHKIBM, 0u, CKGHPECNAFJ: true);
		if (list != null)
		{
			if (list.Count >= 1)
			{
				list.get_Item(list.Count - 1).FPEFBOPOHJM(DOPNDNCHIAB: false);
			}
			if (list.Count % 2 == 0 && list.Count >= 2)
			{
				list.get_Item(list.Count - 2).FPEFBOPOHJM(DOPNDNCHIAB: false);
			}
		}
		for (int i = 0; i < oPKKJDLCEAB.childCount; i++)
		{
			oPKKJDLCEAB.GetChild(i).EJIOKCJNFOL(JMIBAFKJDJF: false);
		}
		int num = 1;
		List<PPBLPOHELCD> fILHAICHNNC = JJMOIGJDDKD.FILHAICHNNC;
		for (int j = 0; j < fILHAICHNNC.Count; j++)
		{
			PPBLPOHELCD eFGGJLCAEDO = fILHAICHNNC.get_Item(j);
			Transform transform = ((num >= oPKKJDLCEAB.childCount) ? UnityEngine.Object.Instantiate(aEBAMEABOIO, oPKKJDLCEAB, worldPositionStays: false) : oPKKJDLCEAB.GetChild(num));
			transform.EJIOKCJNFOL(JMIBAFKJDJF: true);
			PACDLCIAFCK.LENPMNLPDAK(transform, eFGGJLCAEDO, JJMOIGJDDKD.IHJHMBEOMGH);
			num++;
		}
		MIIBGMNJONP.EJIOKCJNFOL(JMIBAFKJDJF: false);
		bool flag2 = false;
		for (int k = 0; k < HFIFOOHKIBM.childCount; k++)
		{
			if (HFIFOOHKIBM.GetChild(k).gameObject.activeSelf)
			{
				flag2 = true;
				break;
			}
		}
		flag = flag2 || fILHAICHNNC.Count > 0 || JJMOIGJDDKD.KKDPKKJAADO.Length != 0;
		DDCIJKBBDBN.EJIOKCJNFOL(flag);
	}

	[CompilerGenerated]
	private void IAPIMMNBPPI()
	{
		DLODMMBEMDK(NGADOECMJMP: false);
		Singleton<IDIKFEAIMIJ>.Instance.ABPBKIKLJON(JJMOIGJDDKD.IHCHOJFOAAJ, JBHGONLKJKI: false, (int FBALCCPOKGO) =>
		{
			DLODMMBEMDK(NGADOECMJMP: true);
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIChrWeaponPartsPolaritySuccessDialog);
		});
	}

	[CompilerGenerated]
	private void NIMGJGINAED(GameObject PJIBLJBPEAO)
	{
		if (Singleton<IDIKFEAIMIJ>.Instance.LKGPEGOBKKA())
		{
			AIFEMELFONF();
			return;
		}
		JBJDAHEKFPF.GEAMGMBIHOP lCHDHKPOFMB = new JBJDAHEKFPF.GEAMGMBIHOP(HOMJKCMHFCE.OEFJKLGKDEC(251048), "", () =>
		{
			DLODMMBEMDK(NGADOECMJMP: false);
			Singleton<IDIKFEAIMIJ>.Instance.ABPBKIKLJON(JJMOIGJDDKD.IHCHOJFOAAJ, JBHGONLKJKI: true, (int FBALCCPOKGO) =>
			{
				if (FBALCCPOKGO == -1000001)
				{
					PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(251050));
				}
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIChrWeaponPartsPolaritySuccessDialog);
				DLODMMBEMDK(NGADOECMJMP: true);
			});
			JJMOIGJDDKD.MKBLHKKBIPA();
		}, null, EIEFPGOLEPL: true, "", 251049, KOOODOBOGBA.OFPKOLFGBEM.Default, null, () =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			_ = /*Error near IL_0002: Stack underflow*/>> 3;
		});
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComTodayTipsDialog, lCHDHKPOFMB);
	}

	public ECKGLKHHKNG(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		if (BLBAOLKJKLI.CEGOMBCLFEM is AOAPOBHLIDP { JJMOIGJDDKD: not null } aOAPOBHLIDP)
		{
			FGEANDDHBBM = aOAPOBHLIDP.FGEANDDHBBM;
			JJMOIGJDDKD = aOAPOBHLIDP.JJMOIGJDDKD;
			IFOLJIIEKNP = aOAPOBHLIDP.JJMOIGJDDKD.IHJHMBEOMGH;
			MMFEOMOCMGM = aOAPOBHLIDP.MMFEOMOCMGM;
			JJKNCOLEFOO = aOAPOBHLIDP.JJKNCOLEFOO;
			if (aOAPOBHLIDP.FEEJEHECLHL != 0)
			{
				FEEJEHECLHL = aOAPOBHLIDP.FEEJEHECLHL;
			}
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		LEFLHILHEOH = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextFit_GroupDescribe");
		AKHHNPEEKOE = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextFit_ProficiencyDescribe");
		DABFGMJMKBB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Fx");
		MPGMPIKJAEI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_PartsIcon");
		OKPEIDJDKMK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_PolarityIcon");
		IGDLLOEKMBM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_TypeIcon");
		HJJFKAAPBBD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Quality");
		MFKJAPBBBAB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_QualityLine");
		MIIBGMNJONP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GroupSkill");
		NKJJAEKHBPJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_SuitIcon");
		OPKKJDLCEAB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_OtherPartsSkillDescribe");
		AEBAMEABOIO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PartsSkill1");
		HFIFOOHKIBM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Attribute");
		MDFIJJNGHLI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Attribute1");
		DDCIJKBBDBN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_AdditionEffect");
		NGNOFNHIBGP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SpIcon");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		MIGJLFBMGAN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Redo");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		FLPKHBEKEOA = EBPOFLJGDIC.GMBACJEEACH<Text>("mTrans_TextNext");
	}

	private void PKBKGFGNFBL()
	{
		string fMEGPAFPPMG = JJMOIGJDDKD.HJANMMINPGN;
		MPGMPIKJAEI.sprite = APCFNMEIDEM.LEBANBDENFK(fMEGPAFPPMG);
		HJJFKAAPBBD.color = HOMJKCMHFCE.BNKHNBLJLLJ((int)JJMOIGJDDKD.LLHOLOLDGHL, HJJFKAAPBBD.color.a);
		MFKJAPBBBAB.color = HOMJKCMHFCE.BNKHNBLJLLJ((int)JJMOIGJDDKD.LLHOLOLDGHL, MFKJAPBBBAB.color.a);
		IGDLLOEKMBM.EJIOKCJNFOL(JMIBAFKJDJF: false);
		IGDLLOEKMBM.sprite = Singleton<JIHMNDGPNMF>.Instance.NAMDLNMPNAN(JJMOIGJDDKD.NJHNENBKMKG.HJANMMINPGN);
		NGNOFNHIBGP.EJIOKCJNFOL(JJMOIGJDDKD.AJNDDJCCPAL);
		DABFGMJMKBB.EJIOKCJNFOL(JJMOIGJDDKD.DBJAPJGPCKD != 0);
		if (FEEJEHECLHL == LKDJOIOOMLC.Polarity)
		{
			MKFILCAHEFO();
			EGEJLACNDMA();
			IMGHLAAAHKD();
			GCLAMIDCKEG.EJIOKCJNFOL(JMIBAFKJDJF: false);
		}
		else if (FEEJEHECLHL == LKDJOIOOMLC.Calibration)
		{
			JGHMKCAPMAK();
			GCLAMIDCKEG.EJIOKCJNFOL(JMIBAFKJDJF: true);
			GCLAMIDCKEG.sprite = APCFNMEIDEM.NBGFBKGKBJN("Icon_Calibration_2");
		}
		else if (FEEJEHECLHL == LKDJOIOOMLC.Decompose)
		{
			GCLAMIDCKEG.EJIOKCJNFOL(JMIBAFKJDJF: true);
			GCLAMIDCKEG.sprite = APCFNMEIDEM.NBGFBKGKBJN("Icon_Decompose_2");
			MKFILCAHEFO();
			EGEJLACNDMA();
			IMGHLAAAHKD();
		}
	}

	[CompilerGenerated]
	private void IPCDFDBEEHP(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(251050));
		}
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIChrWeaponPartsPolaritySuccessDialog);
		DLODMMBEMDK(NGADOECMJMP: true);
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		POMJAFHMFNI?.OFCHJEBIIKP();
		POMJAFHMFNI = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.54f, (object BPHHALPPCME) =>
		{
			MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject PJIBLJBPEAO) =>
			{
				if (!MMFEOMOCMGM)
				{
					Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIChrWeaponPartsPolaritySuccessDialog);
				}
			};
			MHCKECCEIAH.DCCGIKDBLPO(MIGJLFBMGAN).onClick = (GameObject PJIBLJBPEAO) =>
			{
				if (Singleton<IDIKFEAIMIJ>.Instance.LKGPEGOBKKA())
				{
					AIFEMELFONF();
				}
				else
				{
					JBJDAHEKFPF.GEAMGMBIHOP lCHDHKPOFMB = new JBJDAHEKFPF.GEAMGMBIHOP(HOMJKCMHFCE.OEFJKLGKDEC(251048), "", () =>
					{
						DLODMMBEMDK(NGADOECMJMP: false);
						Singleton<IDIKFEAIMIJ>.Instance.ABPBKIKLJON(JJMOIGJDDKD.IHCHOJFOAAJ, JBHGONLKJKI: true, (int FBALCCPOKGO) =>
						{
							if (FBALCCPOKGO == -1000001)
							{
								PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(251050));
							}
							Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIChrWeaponPartsPolaritySuccessDialog);
							DLODMMBEMDK(NGADOECMJMP: true);
						});
						JJMOIGJDDKD.MKBLHKKBIPA();
					}, null, EIEFPGOLEPL: true, "", 251049, KOOODOBOGBA.OFPKOLFGBEM.Default, null, () =>
					{
						//IL_0001: Unknown result type (might be due to invalid IL or missing references)
						_ = /*Error near IL_0002: Stack underflow*/>> 3;
					});
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComTodayTipsDialog, lCHDHKPOFMB);
				}
			};
			MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = (GameObject PJIBLJBPEAO) =>
			{
				if (Singleton<IDIKFEAIMIJ>.Instance.LKGPEGOBKKA())
				{
					IAPIMMNBPPI();
				}
				else
				{
					JBJDAHEKFPF.GEAMGMBIHOP lCHDHKPOFMB = new JBJDAHEKFPF.GEAMGMBIHOP(HOMJKCMHFCE.OEFJKLGKDEC(251052), "", () =>
					{
						DLODMMBEMDK(NGADOECMJMP: false);
						Singleton<IDIKFEAIMIJ>.Instance.ABPBKIKLJON(JJMOIGJDDKD.IHCHOJFOAAJ, JBHGONLKJKI: false, (int FBALCCPOKGO) =>
						{
							DLODMMBEMDK(NGADOECMJMP: true);
							Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIChrWeaponPartsPolaritySuccessDialog);
						});
					}, null, EIEFPGOLEPL: true, "", 251051, KOOODOBOGBA.OFPKOLFGBEM.Default, null, () =>
					{
						//IL_0001: Unknown result type (might be due to invalid IL or missing references)
						_ = /*Error near IL_0002: Stack underflow*/>> 3;
					});
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComTodayTipsDialog, lCHDHKPOFMB);
				}
			};
		});
	}

	protected override void FALCDMCOLAO()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(MIGJLFBMGAN).onClick = null;
		JJKNCOLEFOO?.Invoke();
		if (POMJAFHMFNI != null)
		{
			POMJAFHMFNI.OFCHJEBIIKP();
			POMJAFHMFNI = null;
		}
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(KKEPGMEBKEG);
		base.FALCDMCOLAO();
	}

	[CompilerGenerated]
	private void DMPDNBEMAAO(GameObject PJIBLJBPEAO)
	{
		if (Singleton<IDIKFEAIMIJ>.Instance.LKGPEGOBKKA())
		{
			IAPIMMNBPPI();
			return;
		}
		JBJDAHEKFPF.GEAMGMBIHOP lCHDHKPOFMB = new JBJDAHEKFPF.GEAMGMBIHOP(HOMJKCMHFCE.OEFJKLGKDEC(251052), "", () =>
		{
			DLODMMBEMDK(NGADOECMJMP: false);
			Singleton<IDIKFEAIMIJ>.Instance.ABPBKIKLJON(JJMOIGJDDKD.IHCHOJFOAAJ, JBHGONLKJKI: false, (int FBALCCPOKGO) =>
			{
				DLODMMBEMDK(NGADOECMJMP: true);
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIChrWeaponPartsPolaritySuccessDialog);
			});
		}, null, EIEFPGOLEPL: true, "", 251051, KOOODOBOGBA.OFPKOLFGBEM.Default, null, () =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			_ = /*Error near IL_0002: Stack underflow*/>> 3;
		});
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComTodayTipsDialog, lCHDHKPOFMB);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MDPHBEDHNFI.text = FGEANDDHBBM;
	}

	[CompilerGenerated]
	private void NKMBFNHACLD(object BPHHALPPCME)
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (!MMFEOMOCMGM)
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIChrWeaponPartsPolaritySuccessDialog);
			}
		};
		MHCKECCEIAH.DCCGIKDBLPO(MIGJLFBMGAN).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (Singleton<IDIKFEAIMIJ>.Instance.LKGPEGOBKKA())
			{
				AIFEMELFONF();
			}
			else
			{
				JBJDAHEKFPF.GEAMGMBIHOP lCHDHKPOFMB = new JBJDAHEKFPF.GEAMGMBIHOP(HOMJKCMHFCE.OEFJKLGKDEC(251048), "", () =>
				{
					DLODMMBEMDK(NGADOECMJMP: false);
					Singleton<IDIKFEAIMIJ>.Instance.ABPBKIKLJON(JJMOIGJDDKD.IHCHOJFOAAJ, JBHGONLKJKI: true, (int FBALCCPOKGO) =>
					{
						if (FBALCCPOKGO == -1000001)
						{
							PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(251050));
						}
						Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIChrWeaponPartsPolaritySuccessDialog);
						DLODMMBEMDK(NGADOECMJMP: true);
					});
					JJMOIGJDDKD.MKBLHKKBIPA();
				}, null, EIEFPGOLEPL: true, "", 251049, KOOODOBOGBA.OFPKOLFGBEM.Default, null, () =>
				{
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					_ = /*Error near IL_0002: Stack underflow*/>> 3;
				});
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComTodayTipsDialog, lCHDHKPOFMB);
			}
		};
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (Singleton<IDIKFEAIMIJ>.Instance.LKGPEGOBKKA())
			{
				IAPIMMNBPPI();
			}
			else
			{
				JBJDAHEKFPF.GEAMGMBIHOP lCHDHKPOFMB = new JBJDAHEKFPF.GEAMGMBIHOP(HOMJKCMHFCE.OEFJKLGKDEC(251052), "", () =>
				{
					DLODMMBEMDK(NGADOECMJMP: false);
					Singleton<IDIKFEAIMIJ>.Instance.ABPBKIKLJON(JJMOIGJDDKD.IHCHOJFOAAJ, JBHGONLKJKI: false, (int FBALCCPOKGO) =>
					{
						DLODMMBEMDK(NGADOECMJMP: true);
						Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIChrWeaponPartsPolaritySuccessDialog);
					});
				}, null, EIEFPGOLEPL: true, "", 251051, KOOODOBOGBA.OFPKOLFGBEM.Default, null, () =>
				{
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					_ = /*Error near IL_0002: Stack underflow*/>> 3;
				});
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComTodayTipsDialog, lCHDHKPOFMB);
			}
		};
	}

	private void IMGHLAAAHKD()
	{
		EKLHLCICAGO.transform.parent.EJIOKCJNFOL(MMFEOMOCMGM);
		MIGJLFBMGAN.transform.parent.EJIOKCJNFOL(MMFEOMOCMGM);
		GDAFPBPJKPG.enabled = !MMFEOMOCMGM;
		FLPKHBEKEOA.enabled = !MMFEOMOCMGM;
	}

	private void JGHMKCAPMAK()
	{
		List<MIJLJPAACOI> list = PACDLCIAFCK.AIAHPNGFCCB(JJMOIGJDDKD, HFIFOOHKIBM);
		DDCIJKBBDBN.EJIOKCJNFOL(JMIBAFKJDJF: true);
		HFIFOOHKIBM.EJIOKCJNFOL(JMIBAFKJDJF: true);
		OPKKJDLCEAB.EJIOKCJNFOL(JMIBAFKJDJF: false);
		if (list != null && list.Count % 2 == 0 && list.Count >= 2)
		{
			list.get_Item(list.Count - 2).FPEFBOPOHJM(DOPNDNCHIAB: false);
		}
	}

	[CompilerGenerated]
	private void OBIFDCKIPFI(GameObject PJIBLJBPEAO)
	{
		if (!MMFEOMOCMGM)
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIChrWeaponPartsPolaritySuccessDialog);
		}
	}

	private void EGEJLACNDMA()
	{
		if (DABFGMJMKBB.childCount > 0)
		{
			GameObject gameObject = DABFGMJMKBB.GetChild(0).gameObject;
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
		}
		KKEPGMEBKEG = Singleton<JIHMNDGPNMF>.Instance.AIGKKKLBFHA("UI_PolarityIcon_Normal");
		if (!(KKEPGMEBKEG == null))
		{
			KKEPGMEBKEG.transform.SetParent(DABFGMJMKBB, worldPositionStays: false);
		}
	}

	[CompilerGenerated]
	private void HFGKKFBHAKE(int FBALCCPOKGO)
	{
		DLODMMBEMDK(NGADOECMJMP: true);
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIChrWeaponPartsPolaritySuccessDialog);
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		PKBKGFGNFBL();
	}
}
