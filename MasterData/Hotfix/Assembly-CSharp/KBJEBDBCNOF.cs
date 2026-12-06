using System;
using GF.DarKov;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KBJEBDBCNOF
{
	private uint KOKKEMABOMA;

	private Action ADIMGIIICNC;

	private bool ONPNFKCIBDF = true;

	private Image NAIBMBBMOOF;

	private string DGBGDJBGJEC = "Assets/_UI/UIRes/Atlas/ES/PlayerDetails/Icon_ES_Use_Color_{0}.png";

	private static readonly int HHFFFELNHFH = Animator.StringToHash("PositionTip");

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image GCLAMIDCKEG;

	private Text ALECGJNLLNK;

	private RectTransform FDMHEGIFCFM;

	private Text FCJGBLAINCN;

	private Image OFJCCNOKLIE;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		OFJCCNOKLIE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_IconColor");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		FDMHEGIFCFM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mKey_OP");
		FCJGBLAINCN = MHCKECCEIAH.HHLHDJKKDAG(FDMHEGIFCFM);
	}

	public void HEOPIBHGAOA()
	{
		GameObject gameObject = ((IIOABMACGMK != null) ? IIOABMACGMK.gameObject : null);
		if (!(gameObject == null))
		{
			EventTriggerListener component = gameObject.GetComponent<EventTriggerListener>();
			if (!(component == null))
			{
				component.onEnter = null;
				component.onExit = null;
			}
		}
	}

	public void FKFJOBOHJKF()
	{
		IIOABMACGMK.GetComponent<Animator>().NPLHKJDDACM(HHFFFELNHFH);
	}

	public void OAPEBNKPMFN()
	{
		ADIMGIIICNC?.Invoke();
	}

	public void OHDMAJGCOJG(KeyCode CLPIBAHMDDP)
	{
		if (!(FCJGBLAINCN == null))
		{
			FCJGBLAINCN.KOBKKHFICPO(CLPIBAHMDDP);
		}
	}

	public void NEMNPNFCIIG()
	{
		GameObject gameObject = ((IIOABMACGMK != null) ? IIOABMACGMK.gameObject : null);
		if (!(gameObject == null))
		{
			ADIMGIIICNC = null;
			EventTriggerListener component = gameObject.GetComponent<EventTriggerListener>();
			if (!(component == null))
			{
				component.onClick = null;
			}
		}
	}

	private void ALBGEPMDMEG(GameObject IEELGIJIDAL)
	{
		if (!(IEELGIJIDAL == null))
		{
			BagItemInputHandler component = IEELGIJIDAL.GetComponent<BagItemInputHandler>();
			if (component != null)
			{
				component.NIJCKENBIHJ();
			}
			EventTriggerListener component2 = IEELGIJIDAL.GetComponent<EventTriggerListener>();
			if (component2 != null)
			{
				component2.FMBIDEALODJ();
				component2.onBeginDrag = null;
				component2.onDrag = null;
				component2.onEndDrag = null;
				component2.onPress = null;
				component2.onUp = null;
				component2.param = null;
				component2.paramData = null;
			}
		}
	}

	public void HPEFPJAPHLK(bool ECACABAAFDJ)
	{
		bool flag = KOKKEMABOMA != 0;
		GCLAMIDCKEG.KJKHOEOBEPE(ECACABAAFDJ & flag);
		NAIBMBBMOOF.KJKHOEOBEPE(ECACABAAFDJ & flag);
		ALECGJNLLNK.KJKHOEOBEPE((ECACABAAFDJ & flag) && ONPNFKCIBDF);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void GJJDFMJHOAH()
	{
		ALBGEPMDMEG((IIOABMACGMK != null) ? IIOABMACGMK.gameObject : null);
	}

	public void MBKJMCHIMMD(uint KOKKEMABOMA, int INBEPFFJIJG = 0)
	{
		this.KOKKEMABOMA = KOKKEMABOMA;
		NAIBMBBMOOF.KJKHOEOBEPE(KOKKEMABOMA != 0);
		if (this.KOKKEMABOMA == 0)
		{
			GCLAMIDCKEG.KJKHOEOBEPE(JLDANEKNAAH: false);
			ALECGJNLLNK.KJKHOEOBEPE(JLDANEKNAAH: false);
			OFJCCNOKLIE.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		GCLAMIDCKEG.KJKHOEOBEPE(JLDANEKNAAH: true);
		GCLAMIDCKEG.NOKAKOLECDM(APCFNMEIDEM.NKNPPPJIJLH(KOKKEMABOMA));
		int num = HOMJKCMHFCE.OMFPOKKFHHO(KOKKEMABOMA)?.LLHOLOLDGHL ?? 1;
		if (NAIBMBBMOOF != null)
		{
			NAIBMBBMOOF.material = null;
			NAIBMBBMOOF.color = Color.white;
			NAIBMBBMOOF.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB(string.Format(LKBDNFLEOMD.PGMOFBHPKDI, num)));
		}
		if (OFJCCNOKLIE != null)
		{
			OFJCCNOKLIE.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB(string.Format(DGBGDJBGJEC, num)));
			OFJCCNOKLIE.KJKHOEOBEPE(KOKKEMABOMA != 0);
		}
		ALECGJNLLNK.KJKHOEOBEPE(ONPNFKCIBDF);
		CBHNBBGNINH(INBEPFFJIJG);
	}

	public void CBHNBBGNINH(int INBEPFFJIJG)
	{
		ALECGJNLLNK.supportRichText = true;
		ALECGJNLLNK.text = ((INBEPFFJIJG > 0) ? INBEPFFJIJG.ToString() : "<color=#FF5E41>0</color>");
	}

	public void NEHHEEHPAOF(EventTriggerListener.ADAEIOBCAMB PIEJCMLCBBL, EventTriggerListener.ADAEIOBCAMB CNAEFEOPFPD)
	{
		GameObject gameObject = ((IIOABMACGMK != null) ? IIOABMACGMK.gameObject : null);
		if (!(gameObject == null))
		{
			EventTriggerListener eventTriggerListener = EventTriggerListener.GMBACJEEACH(gameObject);
			eventTriggerListener.onEnter = PIEJCMLCBBL;
			eventTriggerListener.onExit = CNAEFEOPFPD;
			if (eventTriggerListener.onClick == null)
			{
				eventTriggerListener.onClick = (GameObject _) =>
				{
				};
			}
		}
	}

	public void OHHNGGFHFCB(object AGFOOEIJDHF, object EOGMPOAMPEK, MFKKHHCPBEP OPIJMIMINBF, MFKKHHCPBEP DPBOAECAGAB, MFKKHHCPBEP LFHHOFIHNNE, MFKKHHCPBEP HOIFFIIGKMB, MFKKHHCPBEP KJGAILHNPNC)
	{
		NDLHFNJLHBP((IIOABMACGMK != null) ? IIOABMACGMK.gameObject : null, AGFOOEIJDHF, EOGMPOAMPEK, LFHHOFIHNNE, HOIFFIIGKMB, KJGAILHNPNC, OPIJMIMINBF, DPBOAECAGAB);
	}

	public void HAJHFHAIOLJ()
	{
		_ = KOKKEMABOMA;
	}

	public void OIFCJHBNCPH(bool KGLHBNLBMMA)
	{
		ONPNFKCIBDF = KGLHBNLBMMA;
		ALECGJNLLNK.KJKHOEOBEPE(KGLHBNLBMMA && KOKKEMABOMA != 0);
	}

	public void NONDEAEKNPH(string JJHIEGJDPCP)
	{
		FCJGBLAINCN.text = JJHIEGJDPCP;
	}

	public void MHEEICBDOEE()
	{
		GJJDFMJHOAH();
		NEMNPNFCIIG();
		HEOPIBHGAOA();
	}

	public void HBACGGGLJHI(Action GLJMANKBFFB)
	{
		GameObject gameObject = ((IIOABMACGMK != null) ? IIOABMACGMK.gameObject : null);
		if (!(gameObject == null))
		{
			EventTriggerListener.GMBACJEEACH(gameObject).onClick = (GameObject _) =>
			{
			};
			ADIMGIIICNC = GLJMANKBFFB;
		}
	}

	public Transform ELBHMEOONGG()
	{
		return IIOABMACGMK;
	}

	private void NDLHFNJLHBP(GameObject IEELGIJIDAL, object AGFOOEIJDHF, object EOGMPOAMPEK, MFKKHHCPBEP LFHHOFIHNNE, MFKKHHCPBEP HOIFFIIGKMB, MFKKHHCPBEP KJGAILHNPNC, MFKKHHCPBEP OPIJMIMINBF, MFKKHHCPBEP DPBOAECAGAB)
	{
		//IL_0004: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			if ((long)/*Error near IL_0006: Stack underflow*/ > 7L)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0006: Invalid branch target*/;
		}
		if (/*Error near IL_0025: Stack underflow*/ < /*Error near IL_0025: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0027: Stack underflow*/ != /*Error near IL_0027: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0027: Unknown opcode: 0xB1*/;
	}

	public KBJEBDBCNOF(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		FDMHEGIFCFM.KJKHOEOBEPE(JLDANEKNAAH: true);
	}
}
