using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Lobby.World;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DNOPECPKJEK
{
	public LEHLFIHMDPK BJFAENDAJHA;

	public int COACHGFPJNP;

	private Action<int> BBOLIGLOAOC;

	private RectTransform ECKKFNNPDFE;

	private bool JBJEMMJENDC;

	private bool PNHIAPFEMJH;

	private bool NHGOLFDAMOH;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton FFMKONOGMHJ;

	private RectTransform NDKDJMEBOGA;

	private Image DMNCJAGECHH;

	private RectTransform DLKGNKNFGEA;

	private RectTransform HDNOCBKKKCH;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void OOBMAFNFHCM(LEHLFIHMDPK EMFLAKIJLKP, int JFDBEBMJNEE, RectTransform NMMILDIJDLE, Action<int> JJKNCOLEFOO)
	{
		BJFAENDAJHA = EMFLAKIJLKP;
		COACHGFPJNP = JFDBEBMJNEE;
		BBOLIGLOAOC = JJKNCOLEFOO;
		KOALNCOOKKG kOALNCOOKKG = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(EMFLAKIJLKP.HGDCIDANMCL);
		Vector3 position = kOALNCOOKKG.GBNCDMBLKMC().transform.position;
		position.y += LKAHFEPBNMB(kOALNCOOKKG.GBNCDMBLKMC());
		Vector3 vector = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IDIFDAKBCOE.WorldToScreenPoint(position);
		RectTransformUtility.ScreenPointToLocalPointInRectangle(NMMILDIJDLE, vector, Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA, out var localPoint);
		ECKKFNNPDFE.anchoredPosition = localPoint;
		DMNCJAGECHH.sprite = APCFNMEIDEM.ELFJHCJBGAE(EMFLAKIJLKP.JPNDGMNCILK);
		JBJEMMJENDC = Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(EMFLAKIJLKP.HGDCIDANMCL);
		MCLJAJLDLNG(JBJEMMJENDC);
		if (!JBJEMMJENDC)
		{
			LIECKMJFODD(GHLHDFGGCIP: false);
			BCEGMOMEHNC(OAONPMIMEJA: false);
			return;
		}
		NHGOLFDAMOH = Singleton<ELCLECKEIGP>.Instance.LJHHGGIOGCN(EMFLAKIJLKP.HGDCIDANMCL);
		LIECKMJFODD(NHGOLFDAMOH);
		PNHIAPFEMJH = false;
		NCKCOELMFJL dataById = LKPKEOCIFAI.NBGBAELAJDE.GetDataById(EMFLAKIJLKP.LEJCBAAFINL);
		if (dataById != null)
		{
			foreach (uint item in dataById.CBNANIEIDMO)
			{
				CONDFODNIPL dataById2 = LKPKEOCIFAI.HENHKMNDKJH.GetDataById(item);
				if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(dataById2.HFECNFHCGGM, 0L) > 0 && Singleton<ELCLECKEIGP>.Instance.FDDMKHACAFN(item))
				{
					PNHIAPFEMJH = true;
					break;
				}
			}
		}
		BCEGMOMEHNC(PNHIAPFEMJH);
	}

	public DNOPECPKJEK(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		ECKKFNNPDFE = IIHMKDNGOAA.GetComponent<RectTransform>();
		FFMKONOGMHJ.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			BBOLIGLOAOC?.Invoke(COACHGFPJNP);
		});
		EventTriggerListener.GMBACJEEACH(FFMKONOGMHJ.gameObject).onEnter = LBLKBPDKPEL;
		EventTriggerListener.GMBACJEEACH(FFMKONOGMHJ.gameObject).onExit = KGIAMOJICPN;
	}

	public float LKAHFEPBNMB(GameObject BPNAMLNEDMJ)
	{
		Bounds bounds = new Bounds(BPNAMLNEDMJ.transform.position, Vector3.zero);
		Renderer[] componentsInChildren = BPNAMLNEDMJ.GetComponentsInChildren<Renderer>();
		foreach (Renderer renderer in componentsInChildren)
		{
			bounds.Encapsulate(renderer.bounds);
		}
		return bounds.size.y;
	}

	private void KGIAMOJICPN(GameObject PJIBLJBPEAO)
	{
		KOALNCOOKKG kOALNCOOKKG = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(BJFAENDAJHA.ONFNKGIOIAH);
		if (kOALNCOOKKG != null)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.LGDHPDCJOEI(kOALNCOOKKG.GBNCDMBLKMC());
		}
	}

	public void MHEEICBDOEE()
	{
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}

	[CompilerGenerated]
	private void OJNDBEMDGIB(GameObject PJIBLJBPEAO)
	{
		BBOLIGLOAOC?.Invoke(COACHGFPJNP);
	}

	public void MCLJAJLDLNG(bool MLAEJJNBIAI)
	{
		DLKGNKNFGEA.KJKHOEOBEPE(!MLAEJJNBIAI);
	}

	public void LIECKMJFODD(bool GHLHDFGGCIP)
	{
		HDNOCBKKKCH.KJKHOEOBEPE(GHLHDFGGCIP);
	}

	public void BCEGMOMEHNC(bool OAONPMIMEJA)
	{
		NDKDJMEBOGA.KJKHOEOBEPE(OAONPMIMEJA);
		if (NHGOLFDAMOH)
		{
			NDKDJMEBOGA.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		NDKDJMEBOGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_New");
		DMNCJAGECHH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Type");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
	}

	private void LBLKBPDKPEL(GameObject PJIBLJBPEAO)
	{
		KOALNCOOKKG kOALNCOOKKG = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(BJFAENDAJHA.ONFNKGIOIAH);
		if (kOALNCOOKKG != null)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.GEEKAHDOMJH(kOALNCOOKKG.GBNCDMBLKMC());
		}
	}
}
