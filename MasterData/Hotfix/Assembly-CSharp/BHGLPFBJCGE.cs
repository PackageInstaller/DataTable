using CommonFrameWork;
using MiniGames.Motorcycle;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BHGLPFBJCGE
{
	private uint FFDEHDOMLGE;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator LBCCGLOHPAA;

	private GFButton BHMBNPHKLKN;

	private Image DHAIJNHGOKM;

	private Image AGOKBDPADPF;

	private PCKeyComponent HPFHDENFOGI;

	public void MHEEICBDOEE()
	{
	}

	private void GPCJLNNDJHN()
	{
		Player player = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.player;
		if (!(player == null))
		{
			uint num = player.CMBHGPDOBMN;
			float iMBDBDFDNLH = 0f;
			if (num % 2 == 0)
			{
				iMBDBDFDNLH = 180f / (float)num;
			}
			if (DHAIJNHGOKM != null && DHAIJNHGOKM.material != null)
			{
				AGAKLCLLJEN.MGHDDJJGMBG(DHAIJNHGOKM.material, "_Segments", num);
				AGAKLCLLJEN.MGHDDJJGMBG(DHAIJNHGOKM.material, "_Rotation", iMBDBDFDNLH);
			}
			if (AGOKBDPADPF != null && AGOKBDPADPF.material != null)
			{
				AGAKLCLLJEN.MGHDDJJGMBG(AGOKBDPADPF.material, "_Segments", num);
				AGAKLCLLJEN.MGHDDJJGMBG(AGOKBDPADPF.material, "_Rotation", iMBDBDFDNLH);
			}
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		LBCCGLOHPAA = EBPOFLJGDIC.GMBACJEEACH<Animator>("Animator_Self");
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
		DHAIJNHGOKM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgBg");
		AGOKBDPADPF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Progress");
		HPFHDENFOGI = EBPOFLJGDIC.GMBACJEEACH<PCKeyComponent>("mPCKey_InputKeyIcon_PC");
	}

	public BHGLPFBJCGE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		ButtonEventTriggerListener.GMBACJEEACH(BHMBNPHKLKN).onClick = (GameObject o) =>
		{
			Player player = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.player;
			if (player.JNOLPIDOFGP() && !player.isCrashing)
			{
				player.JHPODMNBCBF();
			}
		};
		HPFHDENFOGI.gameObject.JMHGAPHAOEO(GameRoot.Instance.AdapterPlatform != JNPNBDMGFKB.JEJPLLIPMBJ.Mobile);
		new JLAOALIBKFD(HPFHDENFOGI.GPJCOMGOKNB().transform).MHCBHMHCEJC(HOMJKCMHFCE.OEFJKLGKDEC(420004));
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void LKOLLIOIEBI()
	{
		Player player = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.player;
		if (!(player == null))
		{
			AGOKBDPADPF.fillAmount = (float)player.curCrashNum / (float)player.DBKAGNFBLDG;
			if (FFDEHDOMLGE != player.DBKAGNFBLDG)
			{
				GPCJLNNDJHN();
				FFDEHDOMLGE = player.DBKAGNFBLDG;
			}
			BHMBNPHKLKN.interactable = player.JNOLPIDOFGP();
			LBCCGLOHPAA?.SetBool("Fx", player.JNOLPIDOFGP());
		}
	}
}
