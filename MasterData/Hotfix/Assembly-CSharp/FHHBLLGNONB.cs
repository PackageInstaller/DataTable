using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Lobby.World;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FHHBLLGNONB
{
	public HDBDOJNLIMC JPCDKDEOKMG;

	public Vector3 JOOFAFHJIAH = Vector3.zero;

	public float NIJDFMAMOHI;

	public Action<FHHBLLGNONB> BBOLIGLOAOC;

	private Camera KPADMDOFCMJ;

	private RectTransform ECKKFNNPDFE;

	private Vector2 PPKIGPIGBBO = new Vector2(0f, 0f);

	private bool NHGOLFDAMOH;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform DDKJEHBNIIB;

	private Text LDIMAGLOLCN;

	private RectTransform HCCCMKBBEIF;

	private GFButton FFMKONOGMHJ;

	public void MHEEICBDOEE()
	{
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}

	public void LIECKMJFODD(bool KNFEIEGADEF)
	{
		HCCCMKBBEIF.KJKHOEOBEPE(KNFEIEGADEF);
	}

	public FHHBLLGNONB(Transform IIHMKDNGOAA)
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

	[CompilerGenerated]
	private void DDNIAJLAHML(GameObject PJIBLJBPEAO)
	{
		BBOLIGLOAOC?.Invoke(this);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DDKJEHBNIIB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Root");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void KGIAMOJICPN(GameObject PJIBLJBPEAO)
	{
		JPHIEDAEGFF jPHIEDAEGFF = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.JBFBJMNODFO(JPCDKDEOKMG.ALHBKKJKIEO);
		if (jPHIEDAEGFF != null)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.LGDHPDCJOEI(jPHIEDAEGFF.LLJMDMEOLKJ);
		}
	}

	private void LBLKBPDKPEL(GameObject PJIBLJBPEAO)
	{
		JPHIEDAEGFF jPHIEDAEGFF = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.JBFBJMNODFO(JPCDKDEOKMG.ALHBKKJKIEO);
		if (jPHIEDAEGFF != null)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.GEEKAHDOMJH(jPHIEDAEGFF.LLJMDMEOLKJ);
		}
	}

	public void OOBMAFNFHCM(HDBDOJNLIMC DMLAAAJAFLL, KOALNCOOKKG ELMFNGIGAFA, RectTransform JPLJOEOEMIP, Action<FHHBLLGNONB> JJKNCOLEFOO = null)
	{
		JPCDKDEOKMG = DMLAAAJAFLL;
		BBOLIGLOAOC = JJKNCOLEFOO;
		LDIMAGLOLCN.text = DMLAAAJAFLL.CJNEODFGAGP.ToString();
		Transform transform = ELMFNGIGAFA.CBAOPPPPHLO(DMLAAAJAFLL.CJNEODFGAGP);
		if (!(transform == null))
		{
			JOOFAFHJIAH = transform.position;
			Vector3 vector = KPADMDOFCMJ.WorldToScreenPoint(JOOFAFHJIAH);
			NIJDFMAMOHI = ELMFNGIGAFA.GBNCDMBLKMC().transform.localEulerAngles.y;
			RectTransformUtility.ScreenPointToLocalPointInRectangle(JPLJOEOEMIP, vector, Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA, out var localPoint);
			ECKKFNNPDFE.anchoredPosition = localPoint + PPKIGPIGBBO;
			NHGOLFDAMOH = Singleton<ELCLECKEIGP>.Instance.LJHHGGIOGCN(ELMFNGIGAFA.FCPGFIFHLFO);
			LIECKMJFODD(NHGOLFDAMOH);
		}
	}
}
