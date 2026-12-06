using CommonFrameWork;
using MiniGames.Motorcycle;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JBKHCNECBAE
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator LBCCGLOHPAA;

	private GFButton BHMBNPHKLKN;

	private Button HPFHDENFOGI;

	public JBKHCNECBAE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		ButtonEventTriggerListener.GMBACJEEACH(BHMBNPHKLKN).onClick = (GameObject o) =>
		{
			MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.player.NALHCDFIFHB();
		};
		HPFHDENFOGI.gameObject.JMHGAPHAOEO(GameRoot.Instance.AdapterPlatform != JNPNBDMGFKB.JEJPLLIPMBJ.Mobile);
		HPFHDENFOGI.gameObject.JMHGAPHAOEO(GameRoot.Instance.AdapterPlatform != JNPNBDMGFKB.JEJPLLIPMBJ.Mobile);
		new PAJHHBEOKAA(HPFHDENFOGI.transform).HACMGHNIMIE(APCFNMEIDEM.CBCCOEEJCOB("UIRes/Atlas/Icon/KeyIcon/Icon_KeyPC_Mouse1"));
	}

	public void LKOLLIOIEBI()
	{
	}

	public void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		LBCCGLOHPAA = EBPOFLJGDIC.GMBACJEEACH<Animator>("Animator_Self");
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
		HPFHDENFOGI = EBPOFLJGDIC.GMBACJEEACH<Button>("mPCKey_InputKeyIcon_PC");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
