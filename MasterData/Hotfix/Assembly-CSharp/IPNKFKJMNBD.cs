using CommonFrameWork;
using MiniGames.TpsShoot;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IPNKFKJMNBD
{
	private bool IJGAICFJAOB;

	private float MGDKBABICII;

	private float NIIFDJDJMNP = 2f;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text LDIMAGLOLCN;

	public void OKJMCMBCJAJ()
	{
		IJGAICFJAOB = true;
		MGDKBABICII = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime;
		AGHHMENBCAK(IDJOLHPECMD: true);
	}

	public IPNKFKJMNBD(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void Update()
	{
		if (IJGAICFJAOB && MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime - MGDKBABICII >= NIIFDJDJMNP)
		{
			IJGAICFJAOB = false;
			AGHHMENBCAK(IDJOLHPECMD: false);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(IIOABMACGMK.gameObject);
	}

	public void MEGBENKDIPG(string EFAOABPGIJN)
	{
		LDIMAGLOLCN.text = EFAOABPGIJN;
	}
}
