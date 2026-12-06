using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Lobby.World;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ODNBEBPMGJO
{
	public HDBDOJNLIMC JPCDKDEOKMG;

	public Vector3 JOOFAFHJIAH = Vector3.zero;

	public Action<ODNBEBPMGJO> BBOLIGLOAOC;

	private Camera KPADMDOFCMJ;

	private RectTransform ECKKFNNPDFE;

	private Vector2 PPKIGPIGBBO = new Vector2(0f, 25f);

	private bool NHGOLFDAMOH;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton FFMKONOGMHJ;

	private Text DCLHIBHKHKB;

	private RectTransform HDNOCBKKKCH;

	private Image DMNCJAGECHH;

	public ODNBEBPMGJO(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		KPADMDOFCMJ = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IDIFDAKBCOE;
		ECKKFNNPDFE = IIHMKDNGOAA.GetComponent<RectTransform>();
		FFMKONOGMHJ.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			BBOLIGLOAOC?.Invoke(this);
		});
		EventTriggerListener.GMBACJEEACH(FFMKONOGMHJ.gameObject).onEnter = LBLKBPDKPEL;
		EventTriggerListener.GMBACJEEACH(FFMKONOGMHJ.gameObject).onExit = KGIAMOJICPN;
	}

	public void OOBMAFNFHCM(HDBDOJNLIMC DMLAAAJAFLL, KOALNCOOKKG ELMFNGIGAFA, RectTransform JPLJOEOEMIP, Action<ODNBEBPMGJO> JJKNCOLEFOO = null)
	{
		JPCDKDEOKMG = DMLAAAJAFLL;
		BBOLIGLOAOC = JJKNCOLEFOO;
		DCLHIBHKHKB.text = DMLAAAJAFLL.CJNEODFGAGP.ToString();
		DMNCJAGECHH.sprite = APCFNMEIDEM.DJGMDMENJDO(NEHNHAKBBHB.CIMFDNIDILK[DMLAAAJAFLL.AFIBIPACKNA - 1]);
		Transform transform = ELMFNGIGAFA.CBAOPPPPHLO(DMLAAAJAFLL.CJNEODFGAGP);
		if (!(transform == null))
		{
			JOOFAFHJIAH = transform.position;
			Vector3 vector = KPADMDOFCMJ.WorldToScreenPoint(JOOFAFHJIAH);
			RectTransformUtility.ScreenPointToLocalPointInRectangle(JPLJOEOEMIP, vector, Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA, out var localPoint);
			ECKKFNNPDFE.anchoredPosition = localPoint + PPKIGPIGBBO;
			NHGOLFDAMOH = Singleton<ELCLECKEIGP>.Instance.LJHHGGIOGCN(ELMFNGIGAFA.FCPGFIFHLFO);
			LIECKMJFODD(NHGOLFDAMOH);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		DMNCJAGECHH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Type");
	}

	public void MHEEICBDOEE()
	{
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}

	public void LIECKMJFODD(bool KNFEIEGADEF)
	{
		HDNOCBKKKCH.KJKHOEOBEPE(KNFEIEGADEF);
	}

	[CompilerGenerated]
	private void OJNDBEMDGIB(GameObject PJIBLJBPEAO)
	{
		BBOLIGLOAOC?.Invoke(this);
	}

	private void KGIAMOJICPN(GameObject PJIBLJBPEAO)
	{
		JPHIEDAEGFF jPHIEDAEGFF = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.JBFBJMNODFO(JPCDKDEOKMG.ALHBKKJKIEO);
		if (jPHIEDAEGFF != null)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.LGDHPDCJOEI(jPHIEDAEGFF.LLJMDMEOLKJ);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void LBLKBPDKPEL(GameObject PJIBLJBPEAO)
	{
		JPHIEDAEGFF jPHIEDAEGFF = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.JBFBJMNODFO(JPCDKDEOKMG.ALHBKKJKIEO);
		if (jPHIEDAEGFF != null)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.GEEKAHDOMJH(jPHIEDAEGFF.LLJMDMEOLKJ);
		}
	}
}
