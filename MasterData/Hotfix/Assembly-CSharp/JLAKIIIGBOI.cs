using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JLAKIIIGBOI
{
	[CompilerGenerated]
	private readonly GameObject IBABLGDFIFO__BackingField;

	private AJKNCHEJGEA IGGJIGCDGHA;

	private LuaBindingNew EBPOFLJGDIC;

	private Image LDILIHMMIDB;

	private Image AELHGNBBNIO;

	private Animator EOBHELMIIEL;

	private Image LABMJKHBPJH;

	private Image PMGKAHAGKPH;

	private GameObject MLLNNPOCEDM
	{
		[CompilerGenerated]
		get
		{
			return IBABLGDFIFO__BackingField;
		}
	}

	[CompilerGenerated]
	private void CDIFNPGKNHD(object BPNAMLNEDMJ)
	{
		IGGJIGCDGHA = null;
		MLLNNPOCEDM.SetActive(value: false);
	}

	public void FPNPPHIPMGF(bool ECACABAAFDJ, bool LDFDKFBCNIF = true)
	{
		if (IGGJIGCDGHA != null)
		{
			IGGJIGCDGHA.CMDIPCEEPHO();
			IGGJIGCDGHA = null;
		}
		if (!ECACABAAFDJ & LDFDKFBCNIF)
		{
			EOBHELMIIEL.ResetTrigger("FadeIn");
			EOBHELMIIEL.SetTrigger("FadeOut");
			IGGJIGCDGHA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.18f, (object BPNAMLNEDMJ) =>
			{
				IGGJIGCDGHA = null;
				MLLNNPOCEDM.SetActive(value: false);
			});
		}
		else
		{
			EOBHELMIIEL.ResetTrigger("FadeOut");
			EOBHELMIIEL.SetTrigger("FadeIn");
			MLLNNPOCEDM.SetActive(ECACABAAFDJ);
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LDILIHMMIDB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Fill");
		AELHGNBBNIO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_SlotIcon");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
		LABMJKHBPJH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_UpOne");
		PMGKAHAGKPH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_UpTwo");
	}

	public JLAKIIIGBOI(Transform IIHMKDNGOAA)
	{
		IBABLGDFIFO__BackingField = IIHMKDNGOAA.gameObject;
		CABFAEFNFJI();
	}

	public void KCEIBOKCOJG(int JJDBINEHHEK)
	{
		switch (JJDBINEHHEK)
		{
		case 1:
			LABMJKHBPJH.KJKHOEOBEPE(JLDANEKNAAH: true);
			LABMJKHBPJH.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
			PMGKAHAGKPH.KJKHOEOBEPE(JLDANEKNAAH: false);
			break;
		case 2:
			LABMJKHBPJH.KJKHOEOBEPE(JLDANEKNAAH: false);
			PMGKAHAGKPH.KJKHOEOBEPE(JLDANEKNAAH: true);
			PMGKAHAGKPH.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
			break;
		case -1:
			LABMJKHBPJH.KJKHOEOBEPE(JLDANEKNAAH: true);
			LABMJKHBPJH.transform.localRotation = Quaternion.Euler(0f, 0f, 180f);
			PMGKAHAGKPH.KJKHOEOBEPE(JLDANEKNAAH: false);
			break;
		case -2:
			LABMJKHBPJH.KJKHOEOBEPE(JLDANEKNAAH: false);
			PMGKAHAGKPH.KJKHOEOBEPE(JLDANEKNAAH: true);
			PMGKAHAGKPH.transform.localRotation = Quaternion.Euler(0f, 0f, 180f);
			break;
		default:
			LABMJKHBPJH.KJKHOEOBEPE(JLDANEKNAAH: false);
			PMGKAHAGKPH.KJKHOEOBEPE(JLDANEKNAAH: false);
			break;
		}
	}

	public void CBJBPFGBMCH(Sprite HJANMMINPGN, Color DEMILDDLMBN)
	{
		AELHGNBBNIO.sprite = HJANMMINPGN;
		LDILIHMMIDB.color = DEMILDDLMBN;
	}

	public void JONMCMPPKML(float DEFOAMHMDLH)
	{
		LDILIHMMIDB.fillAmount = DEFOAMHMDLH;
		EOBHELMIIEL.SetBool("Mix", Mathf.Approximately(DEFOAMHMDLH, 1f));
	}
}
