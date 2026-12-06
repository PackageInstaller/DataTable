using CommonFrameWork;
using Lobby.World;
using LobbyEventManager;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IPPECBNHDCD
{
	public ENFOKJHHGFG.PAECPFAIEIM FJLCJIEGCKC;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image LMOJAIEHJMC;

	private RectTransform HLONGAAJBPM;

	public void PKBKGFGNFBL(KGMCKCGNLHH ANMJBNGALGD)
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.AmoParty)
		{
			FJLCJIEGCKC = ENFOKJHHGFG.PAECPFAIEIM.Amowish;
		}
		else if (ANMJBNGALGD.IHAAMANEKNM == KGMCKCGNLHH.BMBABILIBMH.Dialogue)
		{
			FJLCJIEGCKC = ENFOKJHHGFG.PAECPFAIEIM.Party_Dialog;
		}
		else if (ANMJBNGALGD.IHAAMANEKNM == KGMCKCGNLHH.BMBABILIBMH.Levels)
		{
			FJLCJIEGCKC = ENFOKJHHGFG.PAECPFAIEIM.Party_Level;
		}
		else if (ANMJBNGALGD.IHAAMANEKNM == KGMCKCGNLHH.BMBABILIBMH.Interaction)
		{
			FJLCJIEGCKC = ENFOKJHHGFG.PAECPFAIEIM.Party_ItemInteract;
		}
		else
		{
			FJLCJIEGCKC = ENFOKJHHGFG.PAECPFAIEIM.Party;
		}
		HLONGAAJBPM.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (ANMJBNGALGD.IHAAMANEKNM == KGMCKCGNLHH.BMBABILIBMH.TakePhoto)
		{
			if (uint.TryParse(ANMJBNGALGD.EKAKCJAOLPC, out var result))
			{
				ALOHBCMAJFB dataById = LKPKEOCIFAI.ENIGMJBICON.GetDataById(result);
				if (dataById != null)
				{
					HLONGAAJBPM.KJKHOEOBEPE(JLDANEKNAAH: true);
					LMOJAIEHJMC.KJKHOEOBEPE(JLDANEKNAAH: false);
					Vector3 localPosition = ENFOKJHHGFG.CDJLIEIAHHN(new Vector3((float)dataById.EAJMIOICNJC[0], (float)dataById.EAJMIOICNJC[1], (float)dataById.EAJMIOICNJC[2]));
					IIOABMACGMK.gameObject.transform.localPosition = localPosition;
					LHNGKALMHLN.PNKHBCMAHLG(HLONGAAJBPM, (float)dataById.PNCCEFNAMCC * 2f);
					LHNGKALMHLN.BACAOAGGCMG(HLONGAAJBPM, (float)dataById.PNCCEFNAMCC * 2f);
				}
			}
		}
		else
		{
			LMOJAIEHJMC.sprite = ENFOKJHHGFG.IKAHLLCBEIK(FJLCJIEGCKC);
			Vector3 localPosition2 = ENFOKJHHGFG.CDJLIEIAHHN(new Vector3((float)ANMJBNGALGD.CNLMPCFIHMD.IIDJJJGGNBA[0], (float)ANMJBNGALGD.CNLMPCFIHMD.IIDJJJGGNBA[1], (float)ANMJBNGALGD.CNLMPCFIHMD.IIDJJJGGNBA[2]));
			IIOABMACGMK.gameObject.transform.localPosition = localPosition2;
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void Update()
	{
		if (HLONGAAJBPM.gameObject.activeSelf)
		{
			HLONGAAJBPM.localScale = new Vector3(1f / IIOABMACGMK.localScale.x, 1f / IIOABMACGMK.localScale.y, 1f);
		}
	}

	public void MHEEICBDOEE()
	{
	}

	public void PKBKGFGNFBL(BaseLobbyEvent LHHJMBJIDEL, ENFOKJHHGFG.PAECPFAIEIM FJLCJIEGCKC)
	{
		this.FJLCJIEGCKC = FJLCJIEGCKC;
		HLONGAAJBPM.KJKHOEOBEPE(JLDANEKNAAH: false);
		LMOJAIEHJMC.sprite = ENFOKJHHGFG.IKAHLLCBEIK(FJLCJIEGCKC);
		Vector3 localPosition = ENFOKJHHGFG.CDJLIEIAHHN(HJFIHDFHLNM.NFDAGKBGOFP(LHHJMBJIDEL.EventSpotData));
		IIOABMACGMK.gameObject.transform.localPosition = localPosition;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		LMOJAIEHJMC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgIcon");
		HLONGAAJBPM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Round");
	}

	public IPPECBNHDCD(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
