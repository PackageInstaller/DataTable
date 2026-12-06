using System;
using CommonFrameWork;
using Google.Protobuf.Collections;
using Lobby.World;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CHEBBJIBOHA
{
	private bool PCGBPIGPNOL;

	private int GBFDGLCHEBG;

	private AEHEKFDGHAJ.JHGHNGJDPKJ KGMKMDHGCCH;

	private Action<int, AEHEKFDGHAJ.JHGHNGJDPKJ> HIMGMABCHLE;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator KNLOEPNJDIK;

	private Text DCLHIBHKHKB;

	private GFButton FFMKONOGMHJ;

	private RectTransform DLABECIBKKA;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CAHDLFEPJDA(GameObject PJIBLJBPEAO)
	{
		HIMGMABCHLE?.Invoke(GBFDGLCHEBG, KGMKMDHGCCH);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		DLABECIBKKA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Icon");
	}

	public void MODHPJANHPL(bool MKHDLMMIPJG)
	{
		KNLOEPNJDIK.SetBool("Finish", MKHDLMMIPJG);
		PCGBPIGPNOL = MKHDLMMIPJG;
	}

	public bool KELAGKMBLLE()
	{
		return PCGBPIGPNOL;
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE, AEHEKFDGHAJ.JHGHNGJDPKJ HHMHPFGICKA, Action<int, AEHEKFDGHAJ.JHGHNGJDPKJ> EEEHEFOFAMO)
	{
		GBFDGLCHEBG = JFDBEBMJNEE;
		HIMGMABCHLE = EEEHEFOFAMO;
		KGMKMDHGCCH = HHMHPFGICKA;
		DLABECIBKKA.KJKHOEOBEPE(HHMHPFGICKA.PLFCGHGANNE != AEHEKFDGHAJ.EOEBEOAGBKO.Item);
		switch (HHMHPFGICKA.PLFCGHGANNE)
		{
		case AEHEKFDGHAJ.EOEBEOAGBKO.Item:
		{
			PBGJJLLMIJO dataById3 = LKPKEOCIFAI.AFHEMICCHMO.GetDataById(HHMHPFGICKA.OEIGBOHBJPL);
			DCLHIBHKHKB.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(802057), dataById3.EAJAOJPAMGL.EFBNCCHMFCE);
			FFMKONOGMHJ.interactable = false;
			break;
		}
		case AEHEKFDGHAJ.EOEBEOAGBKO.Gun:
		{
			PCODPEIDJAH dataById4 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(HHMHPFGICKA.LNNPFEIBGOF);
			string text2 = string.Empty;
			if (HHMHPFGICKA.LIBEDPMDEPG != 0)
			{
				RepeatedField<uint> repeatedField3 = LKPKEOCIFAI.EDHKBAFKBDH.GetDataById(HHMHPFGICKA.LNNPFEIBGOF)?.LJEJOEMNIPO;
				if (repeatedField3 != null)
				{
					for (int k = 0; k < repeatedField3.Count; k++)
					{
						CAMFFFOKGEH dataById5 = LKPKEOCIFAI.MMEGANCKLLC.GetDataById(repeatedField3[k]);
						if (dataById5.KGJAJFPHMLP == HHMHPFGICKA.LIBEDPMDEPG)
						{
							text2 = dataById5.LOFOELMBDBM.EFBNCCHMFCE;
							break;
						}
					}
				}
			}
			else if (HHMHPFGICKA.DFFLDLFDINE != 0)
			{
				RepeatedField<uint> repeatedField4 = LKPKEOCIFAI.LCBCLIDCLPO.GetDataById(HHMHPFGICKA.LNNPFEIBGOF)?.LJEJOEMNIPO;
				if (repeatedField4 != null)
				{
					for (int l = 0; l < repeatedField4.Count; l++)
					{
						GNJFKGCMHJF dataById6 = LKPKEOCIFAI.BBNOOFOJBBG.GetDataById(repeatedField4[l]);
						if (dataById6.CHBBOLGJAGF == HHMHPFGICKA.DFFLDLFDINE)
						{
							text2 = dataById6.LOFOELMBDBM.EFBNCCHMFCE;
							break;
						}
					}
				}
			}
			else
			{
				DLABECIBKKA.KJKHOEOBEPE(JLDANEKNAAH: false);
				FFMKONOGMHJ.interactable = false;
			}
			if (text2.Length > 0)
			{
				DCLHIBHKHKB.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(802055), dataById4.LOFOELMBDBM.EFBNCCHMFCE, text2);
			}
			else
			{
				DCLHIBHKHKB.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(802057), dataById4.LOFOELMBDBM.EFBNCCHMFCE);
			}
			break;
		}
		case AEHEKFDGHAJ.EOEBEOAGBKO.Commander:
		{
			string text = string.Empty;
			uint num = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.HAOCDJKOFDL();
			if (num == 0)
			{
				num = ((Singleton<AccountNetCmdHandler>.Instance.LICNPMADMLO.FNECFFMCLPM != CKAPHICAFCE.Male) ? 1u : 2u);
			}
			if (HHMHPFGICKA.PLCJHLMJBMK != 0)
			{
				RepeatedField<uint> repeatedField = LKPKEOCIFAI.EDHKBAFKBDH.GetDataById(num)?.LJEJOEMNIPO;
				if (repeatedField != null)
				{
					for (int i = 0; i < repeatedField.Count; i++)
					{
						CAMFFFOKGEH dataById = LKPKEOCIFAI.MMEGANCKLLC.GetDataById(repeatedField[i]);
						if (dataById.KGJAJFPHMLP == HHMHPFGICKA.PLCJHLMJBMK)
						{
							text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
							break;
						}
					}
				}
			}
			else if (HHMHPFGICKA.POIKBBHINKK != 0)
			{
				RepeatedField<uint> repeatedField2 = LKPKEOCIFAI.LCBCLIDCLPO.GetDataById(HHMHPFGICKA.LNNPFEIBGOF)?.LJEJOEMNIPO;
				if (repeatedField2 != null)
				{
					for (int j = 0; j < repeatedField2.Count; j++)
					{
						GNJFKGCMHJF dataById2 = LKPKEOCIFAI.BBNOOFOJBBG.GetDataById(repeatedField2[j]);
						if (dataById2.CHBBOLGJAGF == HHMHPFGICKA.POIKBBHINKK)
						{
							text = dataById2.LOFOELMBDBM.EFBNCCHMFCE;
							break;
						}
					}
				}
			}
			if (text.Length > 0)
			{
				DCLHIBHKHKB.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(802055), Singleton<AccountNetCmdHandler>.Instance.GetName(), text);
			}
			else
			{
				DCLHIBHKHKB.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(802057), Singleton<AccountNetCmdHandler>.Instance.GetName());
			}
			break;
		}
		}
	}

	public CHEBBJIBOHA(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = CAHDLFEPJDA;
	}

	public void MHEEICBDOEE()
	{
	}
}
