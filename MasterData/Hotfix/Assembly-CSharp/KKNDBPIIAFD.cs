using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KKNDBPIIAFD
{
	private uint JDELLKJPCJH;

	private int CLPGIOHLBAA;

	private int HHAHAOCAMPE;

	private int COACHGFPJNP;

	private uint HHIGMHJBDFC;

	private uint HDBAAMDBLAK;

	private static readonly int GGKJCGLJEKO = Animator.StringToHash("Switch");

	private static readonly int OLEACPBGPIB = Animator.StringToHash("Line");

	private AJKNCHEJGEA LHOHBODNCDL;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator ECGHONOLNHH;

	private Image GCLAMIDCKEG;

	private Text ALECGJNLLNK;

	private GFButton LGIJLGKEHGO;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(uint BBADBPKMNDA, int MDLJCPCEJCM, int JNMGEKPDOCF, int JFDBEBMJNEE)
	{
		JDELLKJPCJH = BBADBPKMNDA;
		CLPGIOHLBAA = MDLJCPCEJCM;
		HHAHAOCAMPE = JNMGEKPDOCF;
		COACHGFPJNP = JFDBEBMJNEE;
		int num = Singleton<DKLFMKBIOFE>.Instance.KBAJPJKPKJA(JDELLKJPCJH, (uint)COACHGFPJNP);
		if (num > 0)
		{
			using (IEnumerator<KeyValuePair<uint, uint>> enumerator = LKPKEOCIFAI.BPJPOKANOEK.GetDataById(num).IEJMHKIGCLA.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					KeyValuePair<uint, uint> current = enumerator.Current;
					HHIGMHJBDFC = current.Key;
					HDBAAMDBLAK = current.Value;
					GCLAMIDCKEG.sprite = APCFNMEIDEM.JDOODAFMHIC(HHIGMHJBDFC);
					ALECGJNLLNK.text = $"×{HDBAAMDBLAK}";
				}
			}
			ECGHONOLNHH.SetInteger(GGKJCGLJEKO, 2);
		}
		else
		{
			ECGHONOLNHH.SetInteger(GGKJCGLJEKO, 0);
		}
		LPNDNCFNJGC(num > 0, HHIGMHJBDFC);
	}

	[CompilerGenerated]
	private void NAHJCFEHFNN(object BPHHALPPCME)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(1509u, this, new EDMFKMKKCMD
		{
			GKAJGGPDEPI = false,
			BDFDDDMNJBL = CLPGIOHLBAA,
			BOMFNOBHNJA = HHAHAOCAMPE
		});
	}

	public void KGAGGJNGEFP()
	{
		ECGHONOLNHH.SetTrigger(OLEACPBGPIB);
	}

	private void LPNDNCFNJGC(bool ODLJDGMOEGK, uint IKFDAONOKLM)
	{
		if (ODLJDGMOEGK)
		{
			OIJFLKHENML oEDJAIAEONJ = HOMJKCMHFCE.OMFPOKKFHHO(IKFDAONOKLM);
			MHCKECCEIAH.DCCGIKDBLPO(LGIJLGKEHGO).onClick = null;
			Singleton<KPCJJPMADCP>.Instance.LDLOOKIHCMO(LGIJLGKEHGO.gameObject, oEDJAIAEONJ, 0, FHLACNJDNDM: false, NIIFDJDJMNP: false, 0uL);
		}
		else
		{
			MHCKECCEIAH.DCCGIKDBLPO(LGIJLGKEHGO).onClick = DIAOCBNCOLB;
		}
	}

	public void MHEEICBDOEE()
	{
		LHOHBODNCDL?.OFCHJEBIIKP();
		LHOHBODNCDL = null;
		Object.Destroy(IIOABMACGMK.gameObject);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ECGHONOLNHH = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnim_Root");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		LGIJLGKEHGO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn");
	}

	public KKNDBPIIAFD(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	[CompilerGenerated]
	private void CPLCLENDJML(int CLPIBAHMDDP)
	{
		if (CLPIBAHMDDP != -1000001)
		{
			return;
		}
		int num = Singleton<DKLFMKBIOFE>.Instance.KBAJPJKPKJA(JDELLKJPCJH, (uint)COACHGFPJNP);
		using (IEnumerator<KeyValuePair<uint, uint>> enumerator = LKPKEOCIFAI.BPJPOKANOEK.GetDataById(num).IEJMHKIGCLA.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				KeyValuePair<uint, uint> current = enumerator.Current;
				HHIGMHJBDFC = current.Key;
				HDBAAMDBLAK = current.Value;
				GCLAMIDCKEG.sprite = APCFNMEIDEM.JDOODAFMHIC(HHIGMHJBDFC);
				ALECGJNLLNK.text = $"×{HDBAAMDBLAK}";
			}
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(1509u, this, new EDMFKMKKCMD
		{
			GKAJGGPDEPI = true,
			BDFDDDMNJBL = CLPGIOHLBAA,
			BOMFNOBHNJA = HHAHAOCAMPE
		});
		ECGHONOLNHH.SetInteger(GGKJCGLJEKO, 1);
		LPNDNCFNJGC(num > 0, HHIGMHJBDFC);
		LHOHBODNCDL = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.5f, (object BPHHALPPCME) =>
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1509u, this, new EDMFKMKKCMD
			{
				GKAJGGPDEPI = false,
				BDFDDDMNJBL = CLPGIOHLBAA,
				BOMFNOBHNJA = HHAHAOCAMPE
			});
		});
	}

	private void DIAOCBNCOLB(GameObject PJIBLJBPEAO)
	{
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		if (Singleton<DKLFMKBIOFE>.Instance.GCJJEAIEKOM(JDELLKJPCJH))
		{
			Singleton<DKLFMKBIOFE>.Instance.PPKHJLOOIBN((uint)COACHGFPJNP, (int CLPIBAHMDDP) =>
			{
				if (CLPIBAHMDDP == -1000001)
				{
					int num = Singleton<DKLFMKBIOFE>.Instance.KBAJPJKPKJA(JDELLKJPCJH, (uint)COACHGFPJNP);
					using (IEnumerator<KeyValuePair<uint, uint>> enumerator = LKPKEOCIFAI.BPJPOKANOEK.GetDataById(num).IEJMHKIGCLA.GetEnumerator())
					{
						if (enumerator.MoveNext())
						{
							KeyValuePair<uint, uint> current = enumerator.Current;
							HHIGMHJBDFC = current.Key;
							HDBAAMDBLAK = current.Value;
							GCLAMIDCKEG.sprite = APCFNMEIDEM.JDOODAFMHIC(HHIGMHJBDFC);
							ALECGJNLLNK.text = $"×{HDBAAMDBLAK}";
						}
					}
					Singleton<MessageSystemEx>.Instance.SendMessage(1509u, this, new EDMFKMKKCMD
					{
						GKAJGGPDEPI = true,
						BDFDDDMNJBL = CLPGIOHLBAA,
						BOMFNOBHNJA = HHAHAOCAMPE
					});
					ECGHONOLNHH.SetInteger(GGKJCGLJEKO, 1);
					LPNDNCFNJGC(num > 0, HHIGMHJBDFC);
					LHOHBODNCDL = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.5f, (object BPHHALPPCME) =>
					{
						Singleton<MessageSystemEx>.Instance.SendMessage(1509u, this, new EDMFKMKKCMD
						{
							GKAJGGPDEPI = false,
							BDFDDDMNJBL = CLPGIOHLBAA,
							BOMFNOBHNJA = HHAHAOCAMPE
						});
					});
				}
			});
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260131));
		}
	}
}
