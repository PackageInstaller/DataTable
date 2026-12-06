using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NNJOOFEOCHC
{
	private int BFCBAKICBFH;

	private int COACHGFPJNP;

	private int HHIGMHJBDFC;

	private int HDBAAMDBLAK;

	private int OEDKGFPLBOE;

	private uint JDELLKJPCJH;

	private bool FAJGJBGFKNN;

	private AJKNCHEJGEA LHOHBODNCDL;

	private static readonly int GGKJCGLJEKO = Animator.StringToHash("Switch");

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator ECGHONOLNHH;

	private Image PKHDBPLOBGE;

	private Text ALECGJNLLNK;

	private GFButton LGIJLGKEHGO;

	private RectTransform HDNOCBKKKCH;

	private Image GCLAMIDCKEG;

	public void JCMJBKMNKEL(uint BBADBPKMNDA)
	{
		JDELLKJPCJH = BBADBPKMNDA;
		uint num = LKPKEOCIFAI.ILFCLAHACMP.GetDataById(BBADBPKMNDA).LBCILEGCOFH;
		using (IEnumerator<KeyValuePair<uint, uint>> enumerator = LKPKEOCIFAI.KFPMLHNNPML.GetDataById(num).LFEACHJADJL.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				KeyValuePair<uint, uint> current = enumerator.Current;
				HHIGMHJBDFC = (int)current.Key;
				HDBAAMDBLAK = (int)current.Value;
				BFCBAKICBFH = 3;
				COACHGFPJNP = 0;
				GCLAMIDCKEG.sprite = APCFNMEIDEM.JDOODAFMHIC(HHIGMHJBDFC);
				PKHDBPLOBGE.sprite = APCFNMEIDEM.JDOODAFMHIC(HHIGMHJBDFC);
				ALECGJNLLNK.text = $"×{HDBAAMDBLAK}";
			}
		}
		PPHEPBFGOIA(MMOOFMKFLBC: true);
	}

	private void ACPAPBOGBHF(bool PPPEAFMFOCE, int MGECHKNIMJO)
	{
		if (!PPPEAFMFOCE)
		{
			return;
		}
		OEDKGFPLBOE = 1;
		ECGHONOLNHH.SetInteger(GGKJCGLJEKO, MGECHKNIMJO);
		HDNOCBKKKCH.gameObject.SetActive(value: true);
		MHCKECCEIAH.DCCGIKDBLPO(LGIJLGKEHGO).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (!FAJGJBGFKNN && !CPCHHGOFGPK.NADKMOPHAHO())
			{
				CPCHHGOFGPK.HLOBHDPCLOL();
				Singleton<DKLFMKBIOFE>.Instance.ANIANHFJHMH((uint)BFCBAKICBFH, (uint)COACHGFPJNP, (int CLPIBAHMDDP) =>
				{
					if (CLPIBAHMDDP == -1000001)
					{
						FAJGJBGFKNN = true;
						Singleton<DKLFMKBIOFE>.Instance.LPMJBJNIIGE();
						Singleton<DKLFMKBIOFE>.Instance.CHPFDACCMLL(JDELLKJPCJH, (uint)BFCBAKICBFH, (uint)COACHGFPJNP);
						Singleton<MessageSystemEx>.Instance.SendMessage(1512u, this, new HILIABCIIKI
						{
							GKAJGGPDEPI = true
						});
						LHOHBODNCDL = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object BPHHALPPCME) =>
						{
							Singleton<MessageSystemEx>.Instance.SendMessage(1512u, this, new HILIABCIIKI
							{
								GKAJGGPDEPI = false
							});
							ECGHONOLNHH.SetInteger(GGKJCGLJEKO, 3);
							OEDKGFPLBOE = 2;
							HDNOCBKKKCH.gameObject.SetActive(OEDKGFPLBOE == 1);
							OIJFLKHENML oEDJAIAEONJ = HOMJKCMHFCE.OMFPOKKFHHO(HHIGMHJBDFC);
							Singleton<KPCJJPMADCP>.Instance.LDLOOKIHCMO(LGIJLGKEHGO.gameObject, oEDJAIAEONJ, 0, FHLACNJDNDM: false, NIIFDJDJMNP: false, 0uL);
							FAJGJBGFKNN = false;
						});
					}
				});
			}
		};
	}

	public NNJOOFEOCHC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ECGHONOLNHH = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnim_Root");
		PKHDBPLOBGE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_IconGlow");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		LGIJLGKEHGO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
	}

	[CompilerGenerated]
	private void CNCJDMKODLN(int CLPIBAHMDDP)
	{
		if (CLPIBAHMDDP == -1000001)
		{
			FAJGJBGFKNN = true;
			Singleton<DKLFMKBIOFE>.Instance.LPMJBJNIIGE();
			Singleton<DKLFMKBIOFE>.Instance.CHPFDACCMLL(JDELLKJPCJH, (uint)BFCBAKICBFH, (uint)COACHGFPJNP);
			Singleton<MessageSystemEx>.Instance.SendMessage(1512u, this, new HILIABCIIKI
			{
				GKAJGGPDEPI = true
			});
			LHOHBODNCDL = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object BPHHALPPCME) =>
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(1512u, this, new HILIABCIIKI
				{
					GKAJGGPDEPI = false
				});
				ECGHONOLNHH.SetInteger(GGKJCGLJEKO, 3);
				OEDKGFPLBOE = 2;
				HDNOCBKKKCH.gameObject.SetActive(OEDKGFPLBOE == 1);
				OIJFLKHENML oEDJAIAEONJ = HOMJKCMHFCE.OMFPOKKFHHO(HHIGMHJBDFC);
				Singleton<KPCJJPMADCP>.Instance.LDLOOKIHCMO(LGIJLGKEHGO.gameObject, oEDJAIAEONJ, 0, FHLACNJDNDM: false, NIIFDJDJMNP: false, 0uL);
				FAJGJBGFKNN = false;
			});
		}
	}

	public void IDHNKHMOEHN(bool AIOGINLADGN)
	{
		if (OEDKGFPLBOE != 2)
		{
			int mGECHKNIMJO = (AIOGINLADGN ? 1 : 2);
			ACPAPBOGBHF(PPPEAFMFOCE: true, mGECHKNIMJO);
		}
	}

	[CompilerGenerated]
	private void ACABGHLGGJD(object BPHHALPPCME)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(1512u, this, new HILIABCIIKI
		{
			GKAJGGPDEPI = false
		});
		ECGHONOLNHH.SetInteger(GGKJCGLJEKO, 3);
		OEDKGFPLBOE = 2;
		HDNOCBKKKCH.gameObject.SetActive(OEDKGFPLBOE == 1);
		OIJFLKHENML oEDJAIAEONJ = HOMJKCMHFCE.OMFPOKKFHHO(HHIGMHJBDFC);
		Singleton<KPCJJPMADCP>.Instance.LDLOOKIHCMO(LGIJLGKEHGO.gameObject, oEDJAIAEONJ, 0, FHLACNJDNDM: false, NIIFDJDJMNP: false, 0uL);
		FAJGJBGFKNN = false;
	}

	public void MHEEICBDOEE()
	{
		LHOHBODNCDL?.OFCHJEBIIKP();
		LHOHBODNCDL = null;
		Object.Destroy(IIOABMACGMK.gameObject);
	}

	public void PKBKGFGNFBL(uint BBADBPKMNDA, int ACCPPFCJFKG, int JFDBEBMJNEE, int IHCHOJFOAAJ, int CCFNJIAIHMB)
	{
		JDELLKJPCJH = BBADBPKMNDA;
		BFCBAKICBFH = ACCPPFCJFKG;
		COACHGFPJNP = JFDBEBMJNEE;
		HHIGMHJBDFC = IHCHOJFOAAJ;
		HDBAAMDBLAK = CCFNJIAIHMB;
		GCLAMIDCKEG.sprite = APCFNMEIDEM.JDOODAFMHIC(HHIGMHJBDFC);
		PKHDBPLOBGE.sprite = APCFNMEIDEM.JDOODAFMHIC(HHIGMHJBDFC);
		ALECGJNLLNK.text = $"×{HDBAAMDBLAK}";
		PPHEPBFGOIA();
	}

	[CompilerGenerated]
	private void OAOBGGMNPHD(GameObject PJIBLJBPEAO)
	{
		if (FAJGJBGFKNN || CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		Singleton<DKLFMKBIOFE>.Instance.ANIANHFJHMH((uint)BFCBAKICBFH, (uint)COACHGFPJNP, (int CLPIBAHMDDP) =>
		{
			if (CLPIBAHMDDP == -1000001)
			{
				FAJGJBGFKNN = true;
				Singleton<DKLFMKBIOFE>.Instance.LPMJBJNIIGE();
				Singleton<DKLFMKBIOFE>.Instance.CHPFDACCMLL(JDELLKJPCJH, (uint)BFCBAKICBFH, (uint)COACHGFPJNP);
				Singleton<MessageSystemEx>.Instance.SendMessage(1512u, this, new HILIABCIIKI
				{
					GKAJGGPDEPI = true
				});
				LHOHBODNCDL = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object BPHHALPPCME) =>
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(1512u, this, new HILIABCIIKI
					{
						GKAJGGPDEPI = false
					});
					ECGHONOLNHH.SetInteger(GGKJCGLJEKO, 3);
					OEDKGFPLBOE = 2;
					HDNOCBKKKCH.gameObject.SetActive(OEDKGFPLBOE == 1);
					OIJFLKHENML oEDJAIAEONJ = HOMJKCMHFCE.OMFPOKKFHHO(HHIGMHJBDFC);
					Singleton<KPCJJPMADCP>.Instance.LDLOOKIHCMO(LGIJLGKEHGO.gameObject, oEDJAIAEONJ, 0, FHLACNJDNDM: false, NIIFDJDJMNP: false, 0uL);
					FAJGJBGFKNN = false;
				});
			}
		});
	}

	private void PPHEPBFGOIA(bool MMOOFMKFLBC = false)
	{
		OEDKGFPLBOE = 0;
		bool flag = false;
		flag = ((!MMOOFMKFLBC) ? Singleton<DKLFMKBIOFE>.Instance.JFKNHONLKFH(JDELLKJPCJH, (uint)BFCBAKICBFH, (uint)COACHGFPJNP) : Singleton<DKLFMKBIOFE>.Instance.PPJDOAIJMCO(JDELLKJPCJH));
		OEDKGFPLBOE = (flag ? 2 : 0);
		HDNOCBKKKCH.gameObject.SetActive(value: false);
		ECGHONOLNHH.SetInteger(GGKJCGLJEKO, flag ? 4 : 0);
		OIJFLKHENML oEDJAIAEONJ = HOMJKCMHFCE.OMFPOKKFHHO(HHIGMHJBDFC);
		Singleton<KPCJJPMADCP>.Instance.LDLOOKIHCMO(LGIJLGKEHGO.gameObject, oEDJAIAEONJ, 0, FHLACNJDNDM: false, NIIFDJDJMNP: false, 0uL);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
