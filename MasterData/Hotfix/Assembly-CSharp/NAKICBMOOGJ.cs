using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NAKICBMOOGJ
{
	private NNCBAFBAFMB DBHCAHIKGJG;

	private bool DGEMNPHGMHJ;

	private bool APJDPHKMFGK;

	private bool DOLLCPJIPHF;

	private uint KDFPEPIHIPC;

	private Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private GFButton FFMKONOGMHJ;

	private Image KBJIHANLOPA;

	private Image KOOCLOOAHJL;

	private Image JEEKKLCGABF;

	private Image KGKOPIEMAFF;

	private RectTransform EDOGGLLBNCF;

	private Image BPPGMBNAPJJ;

	private Animator KNLOEPNJDIK;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		KBJIHANLOPA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg1");
		KOOCLOOAHJL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg2");
		JEEKKLCGABF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_HL1");
		KGKOPIEMAFF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_HL2");
		EDOGGLLBNCF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBg");
		BPPGMBNAPJJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgLock");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	private void FDLJOFLLPCM()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(GHJFOOCMCDJ.BattleDialogClickTabItem, null, DBHCAHIKGJG.ODMAPFKNDAO);
	}

	public void MHEEICBDOEE()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(GHJFOOCMCDJ.BattleDialogClickTabItem, OIEIIPPNALE);
	}

	[CompilerGenerated]
	private void GANEDFLGDCF(GameObject PJIBLJBPEAO)
	{
		FDLJOFLLPCM();
	}

	private void OIEIIPPNALE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA.NGKDJOAJPGD != null)
		{
			if (DBHCAHIKGJG != null)
			{
				KDFPEPIHIPC = (uint)DKMPBDOFJNA.NGKDJOAJPGD;
				FFMKONOGMHJ.interactable = KDFPEPIHIPC != DBHCAHIKGJG.ODMAPFKNDAO;
			}
		}
		else
		{
			Debug.LogError("message.Content == null in UIBtn_ControlFightBattleTabItem.ListenClick()!");
		}
	}

	public void AGBIEHDPONB(IOLKPKPJCOJ BLBAOLKJKLI)
	{
		DBHCAHIKGJG = BLBAOLKJKLI.ODMAPFKNDAO;
		DGEMNPHGMHJ = BLBAOLKJKLI.BAHAOJPLAEG;
		APJDPHKMFGK = BLBAOLKJKLI.DOGHIDEMFJP;
		DOLLCPJIPHF = BLBAOLKJKLI.OCPCPAPOHFG;
		if (DGEMNPHGMHJ)
		{
			KBJIHANLOPA.gameObject.SetActive(value: true);
			JEEKKLCGABF.gameObject.SetActive(value: true);
			KOOCLOOAHJL.gameObject.SetActive(value: false);
			KGKOPIEMAFF.gameObject.SetActive(value: false);
		}
		else
		{
			KBJIHANLOPA.gameObject.SetActive(value: false);
			JEEKKLCGABF.gameObject.SetActive(value: false);
			KOOCLOOAHJL.gameObject.SetActive(value: true);
			KGKOPIEMAFF.gameObject.SetActive(value: true);
		}
		KNLOEPNJDIK.SetBool("Now", APJDPHKMFGK);
		if (DOLLCPJIPHF)
		{
			FFMKONOGMHJ.enabled = false;
			EDOGGLLBNCF.gameObject.SetActive(value: false);
			BPPGMBNAPJJ.gameObject.SetActive(value: true);
			ALECGJNLLNK.gameObject.SetActive(value: false);
		}
		else
		{
			FFMKONOGMHJ.enabled = true;
			EDOGGLLBNCF.gameObject.SetActive(value: true);
			BPPGMBNAPJJ.gameObject.SetActive(value: false);
			ALECGJNLLNK.gameObject.SetActive(value: true);
			ALECGJNLLNK.text = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(DBHCAHIKGJG.ODMAPFKNDAO).FKDGELDHGHP;
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public NAKICBMOOGJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		ButtonEventTriggerListener.GMBACJEEACH(FFMKONOGMHJ.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			FDLJOFLLPCM();
		};
		Singleton<MessageSystemEx>.Instance.AddListener(GHJFOOCMCDJ.BattleDialogClickTabItem, OIEIIPPNALE);
	}
}
