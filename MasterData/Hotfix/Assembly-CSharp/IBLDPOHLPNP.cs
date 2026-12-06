using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IBLDPOHLPNP
{
	private static readonly int EGMHDMLMOCD = Animator.StringToHash("Arrow");

	private static readonly int PKLGACBDJPG = Animator.StringToHash("Circle");

	private static readonly int COAJIAIFHLN = Animator.StringToHash("Place");

	private IDEHOABKLNI BHOFGJKMDCD;

	private bool JLIDILMEKMG;

	private string CGCHEJJAPCD = "Assets/_UI/UIRes/Sprites/Lobby/Edit/Icon_LobbyEditAppearancePanel_Rotation2.png";

	private string IFGIJNIPBLK = "Assets/_UI/UIRes/Sprites/Lobby/Edit/Icon_LobbyEditAppearancePanel_Rotation.png";

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton GNDFPJKMCKC;

	private GFButton GODFJEAOHNB;

	private GFButton OCBECJPINBE;

	private GFButton IMMJGMBKNAO;

	private Animator KNLOEPNJDIK;

	public Transform MKHIDAGGAKH;

	public Transform FPIAGMCHEII;

	public Image LMOJAIEHJMC;

	public IBLDPOHLPNP(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		KNLOEPNJDIK.SetBool(EGMHDMLMOCD, value: false);
		OCBECJPINBE.onClick.RemoveAllListeners();
		GODFJEAOHNB.onClick.RemoveAllListeners();
		GNDFPJKMCKC.onClick.RemoveAllListeners();
		IMMJGMBKNAO.onClick.RemoveAllListeners();
		GNDFPJKMCKC.onClick.AddListener(BELMFFBCGBO);
		GODFJEAOHNB.onClick.AddListener(JPBHBJMEBGO);
		OCBECJPINBE.onClick.AddListener(EMMJLKILLLP);
		IMMJGMBKNAO.onClick.AddListener(FLCCGGLKHLH);
	}

	private void FLCCGGLKHLH()
	{
		BHOFGJKMDCD.BJFKKLHCIPI();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.KJKHOEOBEPE(IDJOLHPECMD);
	}

	public void NMOMHHPIHIB(IDEHOABKLNI EBPKKKAFKHD)
	{
		BHOFGJKMDCD = EBPKKKAFKHD;
		EventTrigger eventTrigger = GODFJEAOHNB.gameObject.PLEEIGGKEIJ<EventTrigger>();
		eventTrigger.triggers.Clear();
		EventTrigger.Entry entry = new EventTrigger.Entry
		{
			eventID = EventTriggerType.PointerDown
		};
		entry.callback.RemoveAllListeners();
		entry.callback.AddListener(BJBFLKCMOIG);
		eventTrigger.triggers.Add(entry);
		EventTrigger.Entry entry2 = new EventTrigger.Entry
		{
			eventID = EventTriggerType.Drag
		};
		entry2.callback.RemoveAllListeners();
		entry2.callback.AddListener(BPDGKJGCMMO);
		eventTrigger.triggers.Add(entry2);
		EventTrigger.Entry entry3 = new EventTrigger.Entry
		{
			eventID = EventTriggerType.PointerUp
		};
		entry3.callback.RemoveAllListeners();
		entry3.callback.AddListener(FGDCPAKJOIM);
		eventTrigger.triggers.Add(entry3);
	}

	private void KKPBMLHEDDC(IHLIMPKMAMA DMLAAAJAFLL)
	{
		JLIDILMEKMG = DMLAAAJAFLL.PAPJDGEPNMB != 2 && !DMLAAAJAFLL.CGCDEOAOIAO;
		GODFJEAOHNB.interactable = !DMLAAAJAFLL.CGCDEOAOIAO;
		IMMJGMBKNAO.KJKHOEOBEPE(DMLAAAJAFLL.PAPJDGEPNMB == 1);
		OCBECJPINBE.KJKHOEOBEPE(!DMLAAAJAFLL.ONNHDJNINMJ && !DMLAAAJAFLL.GBPGEPLGCIK);
		LMOJAIEHJMC.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB((DMLAAAJAFLL.PAPJDGEPNMB == 2) ? CGCHEJJAPCD : IFGIJNIPBLK));
	}

	private void BJBFLKCMOIG(BaseEventData DMLAAAJAFLL)
	{
		if (JLIDILMEKMG)
		{
			BHOFGJKMDCD.FHDEKAPOBLL((PointerEventData)DMLAAAJAFLL);
		}
	}

	public void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GNDFPJKMCKC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Delete");
		GODFJEAOHNB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Rotation");
		OCBECJPINBE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Mirror");
		IMMJGMBKNAO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Copy");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		MKHIDAGGAKH = EBPOFLJGDIC.GMBACJEEACH<Transform>("mTrans_GrpAction");
		FPIAGMCHEII = EBPOFLJGDIC.GMBACJEEACH<Transform>("mTrans_ImgFrame");
		LMOJAIEHJMC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgIcon");
	}

	private void BPDGKJGCMMO(BaseEventData DMLAAAJAFLL)
	{
		if (JLIDILMEKMG)
		{
			BHOFGJKMDCD.BPDGKJGCMMO((PointerEventData)DMLAAAJAFLL);
		}
	}

	private void JPBHBJMEBGO()
	{
		if (!JLIDILMEKMG)
		{
			BHOFGJKMDCD.JPBHBJMEBGO();
		}
	}

	private void BELMFFBCGBO()
	{
		BHOFGJKMDCD.MCBFENJDEBG();
	}

	private void FGDCPAKJOIM(BaseEventData DMLAAAJAFLL)
	{
		if (JLIDILMEKMG)
		{
			BHOFGJKMDCD.FGDCPAKJOIM((PointerEventData)DMLAAAJAFLL);
		}
	}

	public void DHPLLDELCHG(FreeStickerWall.JPFGGEFGCEG OIAPNLFMIFI, bool LOILLEENKPO)
	{
		KCNDDCGBCNK(OIAPNLFMIFI.MFAEDABLJDB.IKFKMEDHPLI);
		JLIDILMEKMG = OIAPNLFMIFI.HFMEINEPBBE == COAFAECBGHI.Circle && !OIAPNLFMIFI.MFAEDABLJDB.IKFKMEDHPLI.CGCDEOAOIAO;
		LMOJAIEHJMC.sprite = APCFNMEIDEM.CBCCOEEJCOB((OIAPNLFMIFI.HFMEINEPBBE == COAFAECBGHI.Aabb) ? CGCHEJJAPCD : IFGIJNIPBLK);
		KNLOEPNJDIK.SetBool(PKLGACBDJPG, OIAPNLFMIFI.HFMEINEPBBE == COAFAECBGHI.Circle);
		KNLOEPNJDIK.SetInteger(COAJIAIFHLN, LOILLEENKPO ? 1 : 2);
	}

	public void KCNDDCGBCNK(IHLIMPKMAMA DMLAAAJAFLL)
	{
		KNLOEPNJDIK.SetBool(PKLGACBDJPG, value: false);
		KNLOEPNJDIK.SetInteger(COAJIAIFHLN, 0);
		FPIAGMCHEII.KJKHOEOBEPE(JLDANEKNAAH: true);
		KNLOEPNJDIK.SetBool(EGMHDMLMOCD, value: false);
		MKHIDAGGAKH.GetComponent<CanvasGroup>().blocksRaycasts = true;
		KKPBMLHEDDC(DMLAAAJAFLL);
	}

	private void EMMJLKILLLP()
	{
		BHOFGJKMDCD.GJCOODMPONI();
	}

	public void AMCIGPCBILG(bool MIDDKNKLIJC = false)
	{
		KNLOEPNJDIK.SetBool(EGMHDMLMOCD, value: true);
		MKHIDAGGAKH.GetComponent<CanvasGroup>().blocksRaycasts = false;
		FPIAGMCHEII.KJKHOEOBEPE(MIDDKNKLIJC);
	}
}
