using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CLDFCIIDPLK : LAFHHMMEIFI
{
	private OOJCCPCNFMO AJFIEFKMKMP;

	private List<ODFDAAEPAEO> JEHDDLLNDOP = new List<ODFDAAEPAEO>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text ALECGJNLLNK;

	private Text MJHHCGHOFKO;

	private GFButton GGMOOAPGDEF;

	private GFButton IHEPGGJGKNK;

	private ScrollListChild JANNAICKDJP;

	private UICountdown AEAEMNGPIFA;

	private Image GCLAMIDCKEG;

	private Animator KBHCFONAGAM;

	private Animator GEBFDIKCHND;

	private Text IIAFDHHBJAD;

	private RectTransform DMIKCECDGDC;

	private RectTransform COIBJHEHNAL;

	[CompilerGenerated]
	private void LJLFJPKKEME(int CLPIBAHMDDP)
	{
		if (CLPIBAHMDDP == -1000001)
		{
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
			if (IIOABMACGMK != null)
			{
				OOBMAFNFHCM();
			}
		}
	}

	public void MHEEICBDOEE()
	{
	}

	[CompilerGenerated]
	private void CAHEEJJIPOE(object BPHHALPPCME)
	{
		OOBMAFNFHCM();
	}

	private void KDPEEOEGMLB()
	{
		Singleton<OENPCAKBCGK>.Instance.KACEHGJNFHL(FNGJOOCFPDL, (int CLPIBAHMDDP) =>
		{
			if (CLPIBAHMDDP == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
				if (IIOABMACGMK != null)
				{
					OOBMAFNFHCM();
				}
			}
		});
	}

	public override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void OOBMAFNFHCM()
	{
		Singleton<OENPCAKBCGK>.Instance.PBJKCNJGDMP(FNGJOOCFPDL, out var INGDNGOJBEE, out var APEJLAGPNBJ, out var _, out var IAIEEMOMKOE);
		if (AJFIEFKMKMP.BBDEOICEIGG == 0)
		{
			if (APEJLAGPNBJ >= AJFIEFKMKMP.JALFGACJMAA)
			{
				if (PGCDLFJOLEL.OOCOIBFDPPE("AnniversarySignInAddress") == 0)
				{
					PGCDLFJOLEL.JLMFMPLFJFL("AnniversarySignInAddress", 1);
					GEBFDIKCHND.SetInteger("Switch", 1);
				}
				else
				{
					GEBFDIKCHND.SetInteger("Switch", 2);
				}
				COIBJHEHNAL.gameObject.SetActive(value: false);
			}
			else
			{
				GEBFDIKCHND.SetInteger("Switch", 0);
				COIBJHEHNAL.gameObject.SetActive(value: false);
			}
		}
		if (AJFIEFKMKMP.KHPLMIGJBFI == 0)
		{
			if (IAIEEMOMKOE)
			{
				KBHCFONAGAM.SetInteger("Switch", 2);
				MJHHCGHOFKO.text = HOMJKCMHFCE.OEFJKLGKDEC(395007);
				DMIKCECDGDC.gameObject.SetActive(value: false);
			}
			else if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() > AJFIEFKMKMP.DKOKMOAGMAG)
			{
				KBHCFONAGAM.SetInteger("Switch", 1);
				MJHHCGHOFKO.text = HOMJKCMHFCE.OEFJKLGKDEC(395006);
				DMIKCECDGDC.gameObject.SetActive(value: true);
			}
			else
			{
				KBHCFONAGAM.SetInteger("Switch", 0);
				MJHHCGHOFKO.text = HOMJKCMHFCE.OEFJKLGKDEC(395004, NJLJGIPKOMP.BDEPALOFJJM(AJFIEFKMKMP.DKOKMOAGMAG));
				DMIKCECDGDC.gameObject.SetActive(value: false);
			}
		}
		uint num = AJFIEFKMKMP.GIAAOBBMIHI;
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.LGLLMDDFEDK.GetDataById(num).BJHIGAPDGBP;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			uint num2 = repeatedField[i];
			BPABOMNDNGC dataById = LKPKEOCIFAI.KEABJHLONDM.GetDataById(num2);
			if (i >= JEHDDLLNDOP.Count)
			{
				ODFDAAEPAEO item = new ODFDAAEPAEO(JANNAICKDJP.GHHMGPGKEBD());
				JEHDDLLNDOP.Add(item);
			}
			ODFDAAEPAEO oDFDAAEPAEO = JEHDDLLNDOP.get_Item(i);
			oDFDAAEPAEO.PKBKGFGNFBL(FNGJOOCFPDL, dataById, INGDNGOJBEE, APEJLAGPNBJ);
			oDFDAAEPAEO.ELGBDMANPHM(KDPEEOEGMLB);
		}
		JEHDDLLNDOP.Sort((ODFDAAEPAEO a, ODFDAAEPAEO b) => a.MHKCMOAAGHP().CompareTo(b.MHKCMOAAGHP()));
		foreach (ODFDAAEPAEO item2 in JEHDDLLNDOP)
		{
			item2.IGPGPFPFPKL()?.SetAsLastSibling();
		}
	}

	[CompilerGenerated]
	private void PINOFAAKJDL(GameObject PJIBLJBPEAO)
	{
		FFGEEMHKEMA();
	}

	public override GameObject PJAAFIACCHN()
	{
		return IIOABMACGMK.gameObject;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		MJHHCGHOFKO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Claim");
		GGMOOAPGDEF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Reward");
		IHEPGGJGKNK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Address");
		JANNAICKDJP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScroll_Reward");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mText_Time");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		KBHCFONAGAM = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Reward");
		GEBFDIKCHND = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Address");
		IIAFDHHBJAD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextAddress");
		DMIKCECDGDC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RewardRedPoint");
		COIBJHEHNAL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_AddressRedPoint");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		OHFINPJHGHO();
	}

	[CompilerGenerated]
	private void BFPIJGFCHFE(int CLPIBAHMDDP)
	{
		if (CLPIBAHMDDP == -1000001)
		{
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
			if (IIOABMACGMK != null)
			{
				OHFINPJHGHO();
			}
		}
	}

	public CLDFCIIDPLK(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void OEPPNEBFDNL()
	{
		Singleton<OENPCAKBCGK>.Instance.PBJKCNJGDMP(FNGJOOCFPDL, out var _, out var _, out var _, out var IAIEEMOMKOE);
		if (IAIEEMOMKOE)
		{
			foreach (uint key in AJFIEFKMKMP.LLOCLKCINCO.Keys)
			{
				NLMJDPDDGON.JLKLAKGIIAK(HOMJKCMHFCE.OMFPOKKFHHO(key), 0, BIOLIGKLMKG: false, NHFOLONOJIO: false, 0uL);
			}
			return;
		}
		if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() > AJFIEFKMKMP.DKOKMOAGMAG)
		{
			Singleton<OENPCAKBCGK>.Instance.MCDAJBGCPKG(FNGJOOCFPDL, (int CLPIBAHMDDP) =>
			{
				if (CLPIBAHMDDP == -1000001)
				{
					Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
					if (IIOABMACGMK != null)
					{
						OHFINPJHGHO();
					}
				}
			});
			return;
		}
		foreach (uint key2 in AJFIEFKMKMP.LLOCLKCINCO.Keys)
		{
			NLMJDPDDGON.JLKLAKGIIAK(HOMJKCMHFCE.OMFPOKKFHHO(key2), 0, BIOLIGKLMKG: false, NHFOLONOJIO: false, 0uL);
		}
	}

	[CompilerGenerated]
	private void DKOECEMCMDE(GameObject PJIBLJBPEAO)
	{
		OEPPNEBFDNL();
	}

	public override void OHFINPJHGHO()
	{
		base.OHFINPJHGHO();
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
		DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		AEAEMNGPIFA.GMBABDPHHIL(DFENLGALDEA);
		AJFIEFKMKMP = LKPKEOCIFAI.HJPBGFOJJNJ.GetDataById(FNGJOOCFPDL);
		if (AJFIEFKMKMP == null)
		{
			LoggerHelper.Error("eventSigninAnniversaryData == null in UIAnniversary1stSignInItem.RefreshList()");
			return;
		}
		if (AJFIEFKMKMP.KHPLMIGJBFI == 0)
		{
			foreach (uint key in AJFIEFKMKMP.LLOCLKCINCO.Keys)
			{
				AJFIEFKMKMP.LLOCLKCINCO.TryGetValue(key, out var value);
				GCLAMIDCKEG.sprite = APCFNMEIDEM.JDOODAFMHIC(key);
				ALECGJNLLNK.text = $"×{value}";
			}
			GGMOOAPGDEF.KJKHOEOBEPE(JLDANEKNAAH: true);
			ButtonEventTriggerListener.GMBACJEEACH(GGMOOAPGDEF.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
			{
				OEPPNEBFDNL();
			};
		}
		else
		{
			GGMOOAPGDEF.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		if (AJFIEFKMKMP.BBDEOICEIGG == 0)
		{
			IHEPGGJGKNK.KJKHOEOBEPE(JLDANEKNAAH: true);
			ButtonEventTriggerListener.GMBACJEEACH(IHEPGGJGKNK.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
			{
				FFGEEMHKEMA();
			};
		}
		else
		{
			IHEPGGJGKNK.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.25f, (object BPHHALPPCME) =>
		{
			OOBMAFNFHCM();
		});
	}

	private void FFGEEMHKEMA()
	{
		Singleton<OENPCAKBCGK>.Instance.PBJKCNJGDMP(FNGJOOCFPDL, out var _, out var APEJLAGPNBJ, out var _, out var _);
		if (APEJLAGPNBJ >= AJFIEFKMKMP.JALFGACJMAA)
		{
			PGCDLFJOLEL.JLMFMPLFJFL("AnniversarySignInAddressRedPoint", 1);
			Singleton<OENPCAKBCGK>.Instance.LPMJBJNIIGE();
			KNMJBGBOJFO lCHDHKPOFMB = new KNMJBGBOJFO(FNGJOOCFPDL);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIAnniversary1stSignInAddressDialog, lCHDHKPOFMB);
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(395024));
		}
	}
}
