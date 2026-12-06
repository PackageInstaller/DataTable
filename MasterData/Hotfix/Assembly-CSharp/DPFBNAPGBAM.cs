using System;
using System.Runtime.CompilerServices;
using AVG3DSystem;
using CommonFrameWork;
using Lobby.World;
using LogEngine;
using MICASDK;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DPFBNAPGBAM : HNKNNPGHGEH
{
	[CompilerGenerated]
	private sealed class BDOHOFPPHDI
	{
		public DPFBNAPGBAM _003C_003E4__this;

		public AVG3DEngine engine;

		public LLAJBEBEJAP data;

		public bool isSelected;

		internal void KPDGEIKHKCH(GameObject go)
		{
			_003C_003E4__this.LJKHLADGOFK();
		}

		internal void PDBCHIGAAGO(GameObject go)
		{
			_003C_003E4__this.KCFAMBJOICN();
		}

		public BDOHOFPPHDI()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void AOFDKCMIBNB(object o)
		{
			GameObject gameObject = engine.IEMJPCPOJKP.JIPOHBMMHEL(data.DHMDGHJLEGJ);
			if (gameObject == null)
			{
				LoggerHelper.Error("AVG3d UIBtn_LobbyCouplesInteractItem Load targetGun == null. " + data.DHMDGHJLEGJ);
				return;
			}
			Transform transform = MMJCJHGDHGJ.ELKJBCBJPNG(gameObject.transform, data.GCMGIIHPMPH);
			if (transform == null)
			{
				return;
			}
			Vector2 localPoint = Vector2.zero;
			Vector2 screenPoint = Vector2.zero;
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB?.CameraMgr?.IDIFDAKBCOE?.gameObject.activeInHierarchy ?? false)
			{
				screenPoint = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IDIFDAKBCOE.WorldToScreenPoint(transform.position);
			}
			else
			{
				if ((engine.BAECKMHJHKB.HAKKAGBEFBJ.MOLDBGCPHMJ == OPAIOHOAACK.Lobby_Dual_Scene_LevaSSR02 || engine.BAECKMHJHKB.HAKKAGBEFBJ.MOLDBGCPHMJ == OPAIOHOAACK.Lobby_Dual_Scene_SpringfieldSSR03) && Singleton<DAKEBNIBNDP>.Instance.IFFHGPEIJDB(engine.BAECKMHJHKB.HAKKAGBEFBJ.MOLDBGCPHMJ) is HEPEOCAANDF hEPEOCAANDF)
				{
					screenPoint = hEPEOCAANDF.IDIFDAKBCOE.WorldToScreenPoint(transform.position);
				}
				if (engine.IBLHFEPPAHI.MetaData != null && engine.IBLHFEPPAHI.MetaData.FOPAOAMGKIC == "WeddingAvg" && Singleton<DAKEBNIBNDP>.Instance.IFFHGPEIJDB(OPAIOHOAACK.LobbyWedding) is AMMNOFAGAJP aMMNOFAGAJP)
				{
					screenPoint = aMMNOFAGAJP.IDIFDAKBCOE.WorldToScreenPoint(transform.position);
				}
				if (engine.IBLHFEPPAHI.MetaData?.FOPAOAMGKIC == "Regress" && Singleton<DAKEBNIBNDP>.Instance.IFFHGPEIJDB(OPAIOHOAACK.Regress) is BDJAJIFPHMF bDJAJIFPHMF)
				{
					screenPoint = bDJAJIFPHMF.IDIFDAKBCOE.WorldToScreenPoint(transform.position);
				}
			}
			if (RectTransformUtility.ScreenPointToLocalPointInRectangle(_003C_003E4__this.IIOABMACGMK.parent.GetComponent<RectTransform>(), screenPoint, engine.HIENJGPMOIE.UICamera, out localPoint))
			{
				_003C_003E4__this.IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: true);
				localPoint.x += data.CAPFNJKDAMJ;
				localPoint.y += data.EDGGJLKNPNH;
				_003C_003E4__this.IIOABMACGMK.GetComponent<RectTransform>().anchoredPosition = localPoint;
				_003C_003E4__this.NNPNLELMGOD.SetBool("Bool", !isSelected);
			}
		}
	}

	private AVG3DEngine KABEFJGNOMD;

	private Action<HNKNNPGHGEH> NHDKOLJELPL;

	private AJKNCHEJGEA DAJCDMAMFBD;

	public bool AACOAIMFPIK = true;

	private bool JGOFOKFGDKI;

	private bool CGGBBAMBOIC;

	private int KKDPKKJAADO;

	private float EAIBMBKECBK = 2f;

	private float KLGAHPIPLKO = 0.03f;

	private LongPressTriggerListener AFIOFNKKECK;

	private LongPressTriggerListener FKCCDHGGECC;

	private float FNIHMBGCKPG = 0.1f;

	private uint CEFGJPFFDJE;

	private bool KAKLDOEMKAD;

	private float NPBJPHHKLLB = 15f;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text FFAGHPODMMP;

	private Text CHDLBLMCOAO;

	private Text IPGEKAPNEJH;

	private Text EMMBHCICEAE;

	private GFButton DPDKKAODOOJ;

	private RectTransform DONEIFMMHON;

	private RectTransform CNNCDDMJIDF;

	private RectTransform KNLFIBGKPCI;

	private RectTransform PANKDOKOPGN;

	private RectTransform HBHOOPFEAJM;

	private RectTransform ACMCHBPIFLH;

	private Image FBHLGPLOBEK;

	private RectTransform LJCNOJGCLFI;

	private Animator NNPNLELMGOD;

	private RectTransform PNBIAJAJHIN;

	private RectTransform ALADFINEJAF;

	private RectTransform OFCBCPLJACP;

	public void LJKHLADGOFK()
	{
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (CEFGJPFFDJE == 0)
		{
			CEFGJPFFDJE = num;
		}
		else if ((float)(num - CEFGJPFFDJE) <= FNIHMBGCKPG)
		{
			KCFAMBJOICN();
		}
		else
		{
			CEFGJPFFDJE = 0u;
		}
	}

	public void LPGHBBNLIFA(AVG3DEngine KABEFJGNOMD, LLAJBEBEJAP DMLAAAJAFLL, Action<HNKNNPGHGEH> CCOEAPFFNHD, bool JGOFOKFGDKI)
	{
		BDOHOFPPHDI CS_0024_003C_003E8__locals39 = new BDOHOFPPHDI();
		CS_0024_003C_003E8__locals39._003C_003E4__this = this;
		CS_0024_003C_003E8__locals39.engine = KABEFJGNOMD;
		CS_0024_003C_003E8__locals39.data = DMLAAAJAFLL;
		CS_0024_003C_003E8__locals39.isSelected = JGOFOKFGDKI;
		AACOAIMFPIK = true;
		HDONMCLGGHG(CS_0024_003C_003E8__locals39.data);
		this.JGOFOKFGDKI = CS_0024_003C_003E8__locals39.isSelected;
		IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: false);
		this.KABEFJGNOMD = CS_0024_003C_003E8__locals39.engine;
		NHDKOLJELPL = CCOEAPFFNHD;
		bool flag = CS_0024_003C_003E8__locals39.data.MGANLHLJEMM == AVG3DSelectionManager.KPGEJGIDBGC.Click;
		DONEIFMMHON.KJKHOEOBEPE(flag);
		PNBIAJAJHIN.KJKHOEOBEPE(flag && CS_0024_003C_003E8__locals39.data.IFKEAPGIIAL == KNAJMAEBAFN.Heart);
		CNNCDDMJIDF.KJKHOEOBEPE(CS_0024_003C_003E8__locals39.data.MGANLHLJEMM == AVG3DSelectionManager.KPGEJGIDBGC.LongPress);
		KNLFIBGKPCI.KJKHOEOBEPE(CS_0024_003C_003E8__locals39.data.MGANLHLJEMM == AVG3DSelectionManager.KPGEJGIDBGC.Slide);
		PANKDOKOPGN.KJKHOEOBEPE(CS_0024_003C_003E8__locals39.data.MGANLHLJEMM == AVG3DSelectionManager.KPGEJGIDBGC.ContinuousClick);
		string text = NHHAILKKDGO.GHANPBPAOJN(CS_0024_003C_003E8__locals39.data.KCEEFNIBIKJ, CS_0024_003C_003E8__locals39.data.DHGFBMKIALI);
		switch (CS_0024_003C_003E8__locals39.data.MGANLHLJEMM)
		{
		case AVG3DSelectionManager.KPGEJGIDBGC.Click:
			if (CS_0024_003C_003E8__locals39.data.IFKEAPGIIAL == KNAJMAEBAFN.Default)
			{
				ALADFINEJAF.KJKHOEOBEPE(JLDANEKNAAH: true);
				OFCBCPLJACP.KJKHOEOBEPE(JLDANEKNAAH: true);
				FFAGHPODMMP.text = text;
			}
			else if (CS_0024_003C_003E8__locals39.data.IFKEAPGIIAL == KNAJMAEBAFN.Heart)
			{
				ALADFINEJAF.KJKHOEOBEPE(JLDANEKNAAH: false);
				OFCBCPLJACP.KJKHOEOBEPE(JLDANEKNAAH: true);
				FFAGHPODMMP.text = text;
			}
			MHCKECCEIAH.DCCGIKDBLPO(DPDKKAODOOJ).onClick = (GameObject go) =>
			{
				CS_0024_003C_003E8__locals39._003C_003E4__this.KCFAMBJOICN();
			};
			break;
		case AVG3DSelectionManager.KPGEJGIDBGC.LongPress:
			CHDLBLMCOAO.text = text;
			LJCNOJGCLFI.KJKHOEOBEPE(JLDANEKNAAH: true);
			EAIBMBKECBK = CS_0024_003C_003E8__locals39.data.DBLLGEADHFK;
			ADCLAKLLJGA();
			break;
		case AVG3DSelectionManager.KPGEJGIDBGC.Slide:
			IPGEKAPNEJH.text = text;
			HBHOOPFEAJM.rotation = Quaternion.Euler(new Vector3(0f, 0f, CS_0024_003C_003E8__locals39.data.NNBGHGEIAAC));
			ADFFMMGAJNH();
			break;
		case AVG3DSelectionManager.KPGEJGIDBGC.ContinuousClick:
			EMMBHCICEAE.text = text;
			MHCKECCEIAH.DCCGIKDBLPO(DPDKKAODOOJ).onClick = (GameObject go) =>
			{
				CS_0024_003C_003E8__locals39._003C_003E4__this.LJKHLADGOFK();
			};
			break;
		}
		if (DAJCDMAMFBD != null)
		{
			DAJCDMAMFBD.OFCHJEBIIKP();
			DAJCDMAMFBD = null;
		}
		DAJCDMAMFBD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.6f, (object o) =>
		{
			GameObject gameObject = CS_0024_003C_003E8__locals39.engine.IEMJPCPOJKP.JIPOHBMMHEL(CS_0024_003C_003E8__locals39.data.DHMDGHJLEGJ);
			if (gameObject == null)
			{
				LoggerHelper.Error("AVG3d UIBtn_LobbyCouplesInteractItem Load targetGun == null. " + CS_0024_003C_003E8__locals39.data.DHMDGHJLEGJ);
			}
			else
			{
				Transform transform = MMJCJHGDHGJ.ELKJBCBJPNG(gameObject.transform, CS_0024_003C_003E8__locals39.data.GCMGIIHPMPH);
				if (!(transform == null))
				{
					Vector2 localPoint = Vector2.zero;
					Vector2 screenPoint = Vector2.zero;
					if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB?.CameraMgr?.IDIFDAKBCOE?.gameObject.activeInHierarchy ?? false)
					{
						screenPoint = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IDIFDAKBCOE.WorldToScreenPoint(transform.position);
					}
					else
					{
						if ((CS_0024_003C_003E8__locals39.engine.BAECKMHJHKB.HAKKAGBEFBJ.MOLDBGCPHMJ == OPAIOHOAACK.Lobby_Dual_Scene_LevaSSR02 || CS_0024_003C_003E8__locals39.engine.BAECKMHJHKB.HAKKAGBEFBJ.MOLDBGCPHMJ == OPAIOHOAACK.Lobby_Dual_Scene_SpringfieldSSR03) && Singleton<DAKEBNIBNDP>.Instance.IFFHGPEIJDB(CS_0024_003C_003E8__locals39.engine.BAECKMHJHKB.HAKKAGBEFBJ.MOLDBGCPHMJ) is HEPEOCAANDF hEPEOCAANDF)
						{
							screenPoint = hEPEOCAANDF.IDIFDAKBCOE.WorldToScreenPoint(transform.position);
						}
						if (CS_0024_003C_003E8__locals39.engine.IBLHFEPPAHI.MetaData != null && CS_0024_003C_003E8__locals39.engine.IBLHFEPPAHI.MetaData.FOPAOAMGKIC == "WeddingAvg" && Singleton<DAKEBNIBNDP>.Instance.IFFHGPEIJDB(OPAIOHOAACK.LobbyWedding) is AMMNOFAGAJP aMMNOFAGAJP)
						{
							screenPoint = aMMNOFAGAJP.IDIFDAKBCOE.WorldToScreenPoint(transform.position);
						}
						if (CS_0024_003C_003E8__locals39.engine.IBLHFEPPAHI.MetaData?.FOPAOAMGKIC == "Regress" && Singleton<DAKEBNIBNDP>.Instance.IFFHGPEIJDB(OPAIOHOAACK.Regress) is BDJAJIFPHMF bDJAJIFPHMF)
						{
							screenPoint = bDJAJIFPHMF.IDIFDAKBCOE.WorldToScreenPoint(transform.position);
						}
					}
					if (RectTransformUtility.ScreenPointToLocalPointInRectangle(CS_0024_003C_003E8__locals39._003C_003E4__this.IIOABMACGMK.parent.GetComponent<RectTransform>(), screenPoint, CS_0024_003C_003E8__locals39.engine.HIENJGPMOIE.UICamera, out localPoint))
					{
						CS_0024_003C_003E8__locals39._003C_003E4__this.IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: true);
						localPoint.x += CS_0024_003C_003E8__locals39.data.CAPFNJKDAMJ;
						localPoint.y += CS_0024_003C_003E8__locals39.data.EDGGJLKNPNH;
						CS_0024_003C_003E8__locals39._003C_003E4__this.IIOABMACGMK.GetComponent<RectTransform>().anchoredPosition = localPoint;
						CS_0024_003C_003E8__locals39._003C_003E4__this.NNPNLELMGOD.SetBool("Bool", !CS_0024_003C_003E8__locals39.isSelected);
					}
				}
			}
		});
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FFAGHPODMMP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextClick");
		CHDLBLMCOAO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextPressDown");
		IPGEKAPNEJH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextSlide");
		EMMBHCICEAE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextDoubleClick");
		DPDKKAODOOJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_LobbyCouplesInteractItem");
		DONEIFMMHON = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Click");
		CNNCDDMJIDF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PressDown");
		KNLFIBGKPCI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Slide");
		PANKDOKOPGN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_DoubleClick");
		HBHOOPFEAJM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SlideArrow");
		ACMCHBPIFLH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Main");
		FBHLGPLOBEK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_PressDownImage");
		LJCNOJGCLFI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PressDownImage");
		NNPNLELMGOD = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_LobbyCouplesInteractItem");
		PNBIAJAJHIN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SkinWedding");
		ALADFINEJAF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRoundNormal");
		OFCBCPLJACP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpText");
	}

	public void OCJHPGDFPFE(bool ALGKFPNBBEJ)
	{
		JGOFOKFGDKI = ALGKFPNBBEJ;
		if (NNPNLELMGOD != null)
		{
			NNPNLELMGOD.SetBool("Bool", !JGOFOKFGDKI);
		}
	}

	private void KCFAMBJOICN()
	{
		if (AACOAIMFPIK)
		{
			CGGBBAMBOIC = true;
			NHDKOLJELPL(this);
		}
	}

	private void CHBNADPBFIF(GameObject PJIBLJBPEAO, PointerEventData DMLAAAJAFLL)
	{
		AFIOFNKKECK.FNPHJKMHNCC(0);
		FBHLGPLOBEK.fillAmount = 0f;
		LJCNOJGCLFI.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	public void ADCLAKLLJGA()
	{
		if (AFIOFNKKECK == null)
		{
			AFIOFNKKECK = LongPressTriggerListener.FEFCMDCNIAL(IIOABMACGMK.gameObject, 0.3f, JMFAECPCKND: true);
			AFIOFNKKECK.interval = KLGAHPIPLKO;
			AFIOFNKKECK.durationThreshold = 0.03f;
			AFIOFNKKECK.GIEADHDPGBM(KPFLMPNOGDJ);
			AFIOFNKKECK.FNPHJKMHNCC(0);
			AFIOFNKKECK.FODNHJGGLHD(1);
			AFIOFNKKECK.ECLJHLHHIEH(0);
			AFIOFNKKECK.longPressStart = CHBNADPBFIF;
			AFIOFNKKECK.longPressEnd = CODENOMJBFP;
			FBHLGPLOBEK.fillAmount = 0f;
			LJCNOJGCLFI.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void FHLEGIMFMEG()
	{
		if (NNPNLELMGOD != null)
		{
			NNPNLELMGOD.SetBool("Bool", !JGOFOKFGDKI);
		}
	}

	public void MHEEICBDOEE()
	{
		JGOFOKFGDKI = false;
		if (DAJCDMAMFBD != null)
		{
			DAJCDMAMFBD.OFCHJEBIIKP();
			DAJCDMAMFBD = null;
		}
		if (IIOABMACGMK != null && IIOABMACGMK.gameObject != null)
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public void ADFFMMGAJNH()
	{
		MHCKECCEIAH.BOCIIACNIHB(IIOABMACGMK).onBeginDrag = BJBFLKCMOIG;
		MHCKECCEIAH.BOCIIACNIHB(IIOABMACGMK).onEndDrag = IFCJOCBBOOK;
	}

	public DPFBNAPGBAM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void KPFLMPNOGDJ(GameObject PJIBLJBPEAO, PointerEventData DMLAAAJAFLL, int NPAMGIOMCLA)
	{
		float num = 0f;
		num = ((!((float)NPAMGIOMCLA >= EAIBMBKECBK / KLGAHPIPLKO)) ? ((float)NPAMGIOMCLA * KLGAHPIPLKO / EAIBMBKECBK) : 1f);
		HFFMPBOADJK(num);
	}

	private void BJBFLKCMOIG(GameObject PJIBLJBPEAO)
	{
		KAKLDOEMKAD = true;
	}

	private Vector3 DNAPMHGODMK()
	{
		if (GameRoot.Instance.PlatformType == PlatformSetting.PlatformType.WIN)
		{
			return GFInput.mousePosition;
		}
		if (GFInput.touchCount > 0)
		{
			return GFInput.touches[0].position;
		}
		return Vector3.zero;
	}

	private void HFFMPBOADJK(float MONKLCPHGBP)
	{
		FBHLGPLOBEK.fillAmount = MONKLCPHGBP;
		if (MONKLCPHGBP >= 1f)
		{
			KCFAMBJOICN();
		}
	}

	private void IFCJOCBBOOK(GameObject PJIBLJBPEAO)
	{
		Vector3 vector = DNAPMHGODMK();
		RectTransformUtility.ScreenPointToLocalPointInRectangle(KNLFIBGKPCI, vector, KABEFJGNOMD.HIENJGPMOIE.UICamera, out var localPoint);
		Vector2 to = localPoint - new Vector2(KNLFIBGKPCI.transform.position.x, KNLFIBGKPCI.transform.position.y);
		float num = Vector2.Angle(HBHOOPFEAJM.rotation * Vector3.down, to);
		KAKLDOEMKAD = false;
		if (num >= NPBJPHHKLLB * -1f && num <= NPBJPHHKLLB)
		{
			KCFAMBJOICN();
		}
	}

	public void AKPGFBCHOBE()
	{
		if (NNPNLELMGOD != null)
		{
			if (CGGBBAMBOIC)
			{
				NNPNLELMGOD.SetTrigger("FadeOut_1");
			}
			else
			{
				NNPNLELMGOD.SetTrigger("FadeOut_2");
			}
		}
	}

	private void CODENOMJBFP(GameObject PJIBLJBPEAO, PointerEventData DMLAAAJAFLL)
	{
		LJCNOJGCLFI.KJKHOEOBEPE(JLDANEKNAAH: false);
	}
}
