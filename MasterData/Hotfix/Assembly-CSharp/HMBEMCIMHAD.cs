using CommonFrameWork;
using MiniGames.Motorcycle;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HMBEMCIMHAD
{
	private uint PDCIMKNBPCE;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator LBCCGLOHPAA;

	private GFButton BHMBNPHKLKN;

	private Button HPFHDENFOGI;

	private RectTransform COKONJJNIME;

	private RectTransform ODDAPEMABAE;

	private Text ALECGJNLLNK;

	public void LKOLLIOIEBI()
	{
		Player player = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.player;
		uint chargeNum = player.aircraft.chargeNum;
		bool flag = player.aircraft.uiMotorcycleGameWeakness.ICCKPNKGKMJ();
		if (chargeNum == 0)
		{
			LBCCGLOHPAA.SetInteger("State", 1);
		}
		else if (!flag)
		{
			LBCCGLOHPAA.SetInteger("State", 2);
		}
		else
		{
			LBCCGLOHPAA.SetInteger("State", 0);
		}
		ODDAPEMABAE.gameObject.JMHGAPHAOEO(chargeNum != 0);
		ALECGJNLLNK.text = chargeNum.ToString();
		if (chargeNum > PDCIMKNBPCE)
		{
			LBCCGLOHPAA.SetTrigger("GrpAdd_FadeIn");
			COKONJJNIME.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			COKONJJNIME.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		}
		PDCIMKNBPCE = chargeNum;
	}

	public HMBEMCIMHAD(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		ButtonEventTriggerListener.GMBACJEEACH(BHMBNPHKLKN).onClick = (GameObject o) =>
		{
			MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.player.aircraft.attacker.FHNOPIJEJMA();
		};
		HPFHDENFOGI.gameObject.JMHGAPHAOEO(GameRoot.Instance.AdapterPlatform != JNPNBDMGFKB.JEJPLLIPMBJ.Mobile);
		new PAJHHBEOKAA(HPFHDENFOGI.transform).HACMGHNIMIE(APCFNMEIDEM.CBCCOEEJCOB("UIRes/Atlas/Icon/KeyIcon/Icon_KeyPC_Mouse2"));
	}

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		LBCCGLOHPAA = EBPOFLJGDIC.GMBACJEEACH<Animator>("Animator_Self");
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
		HPFHDENFOGI = EBPOFLJGDIC.GMBACJEEACH<Button>("mPCKey_InputKeyIcon_PC");
		COKONJJNIME = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Glow");
		ODDAPEMABAE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNum");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
	}
}
