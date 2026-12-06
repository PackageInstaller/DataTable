using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UI._3DModel.CollectionRoom;
using UniRx;
using UnityEngine;
using UnityEngine.EventSystems;

public class FDALOFJGGKP : MJHJCPICCOD
{
	private MCCINGKALKF JHLPAPKEKJK;

	private bool ELMDOAJLKMH;

	private bool HJEMLJEODFO = true;

	private KJFPIPDILKP LCHJEOPGGJH;

	private EHHOIKPPCHM ODABDEPHICM;

	private IDisposable EBBINEPHJPL;

	private IDisposable BIDOFAIEELE;

	public new EHHOIKPPCHM EHHOIKPPCHM => ODABDEPHICM;

	public new void MOCACBMMNKC(bool HAGLNLAFGNA)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 82;
		/*Error near IL_0004: Unknown opcode: 0xAA*/;
	}

	private void DFLHKAFCHBL()
	{
		JBPOJJINJEF();
		EBBINEPHJPL = this.ObserveEveryValueChanged((FDALOFJGGKP x) => x.ODABDEPHICM.CBHNBBGNINH).Subscribe((int MDLJCPCEJCM) =>
		{
			PIFEODEPDGD();
		}).AddTo(HOODHEPCCMM);
		BIDOFAIEELE = this.ObserveEveryValueChanged((FDALOFJGGKP x) => x.ODABDEPHICM.FODBJDFHHJC).Subscribe((bool MDLJCPCEJCM) =>
		{
			BFEMBIOHJHE();
		}).AddTo(HOODHEPCCMM);
	}

	private void OnDrag(PointerEventData DMLAAAJAFLL, Vector3 GPAMMKPMLML)
	{
		if (ODABDEPHICM != null && ELMDOAJLKMH)
		{
			JHLPAPKEKJK.HJLOFIINCIN(GPAMMKPMLML);
		}
	}

	public override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		JBPOJJINJEF();
	}

	public new void CBIPHMHCHHI(bool HAGLNLAFGNA)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = -11;
		/*Error near IL_0004: Unknown opcode: 0xAA*/;
	}

	private void BFEMBIOHJHE()
	{
		if (ODABDEPHICM != null)
		{
			OLFBJKKJLAN(ODABDEPHICM.FODBJDFHHJC);
		}
	}

	[CompilerGenerated]
	private void AGDEBBELBMH(int MDLJCPCEJCM)
	{
		PIFEODEPDGD();
	}

	public FDALOFJGGKP(Transform NMMILDIJDLE, bool OCGOGGDCOFE)
		: base(NMMILDIJDLE, OCGOGGDCOFE)
	{
	}

	public void GEPCEIIKLAO(OIJFLKHENML OEDJAIAEONJ)
	{
		ODABDEPHICM = null;
		JBPOJJINJEF();
		AGBIEHDPONB(OEDJAIAEONJ, 0, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
	}

	public void ADJNHKNABFA(MCCINGKALKF OCJGCICHDJA)
	{
		JHLPAPKEKJK = OCJGCICHDJA;
		ScrollRectDragHelper scrollRectDragHelper = ScrollRectDragHelper.GMBACJEEACH(HOODHEPCCMM.gameObject);
		scrollRectDragHelper.onBeginDrag = BONEDDNPILJ;
		scrollRectDragHelper.onDrag = OnDrag;
		scrollRectDragHelper.onEndDrag = DIHJNMIPNJM;
		scrollRectDragHelper.onClick = LFOBCGNGCPB;
		scrollRectDragHelper.onCancelDrag = CJFFHFJDNJJ;
	}

	public FDALOFJGGKP HONDOEGBPHO(MJHJCPICCOD KACOAKLCHFH)
	{
		return KACOAKLCHFH as FDALOFJGGKP;
	}

	private void DIHJNMIPNJM(PointerEventData DMLAAAJAFLL, Vector3 GPAMMKPMLML)
	{
		if (ODABDEPHICM == null || !ELMDOAJLKMH || JPCDKDEOKMG == null)
		{
			return;
		}
		NCIPOELKPIE nCIPOELKPIE = JHLPAPKEKJK as NCIPOELKPIE;
		bool flag = MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.HAMLJADMKOP(ODABDEPHICM.GCOIMLPPGIH, KFGPEHFOADM: false);
		(uint, Vector2Int) tuple = MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.OLLKOCBJJAE(GPAMMKPMLML);
		if (tuple.Item1 == 255)
		{
			nCIPOELKPIE?.POJBKOAOGJB(GPAMMKPMLML);
			ELMDOAJLKMH = false;
			return;
		}
		if (flag && ODABDEPHICM.CBHNBBGNINH >= ODABDEPHICM.MPHHMBBAMOB && nCIPOELKPIE != null)
		{
			if (JHLPAPKEKJK.EJGDFHIMJNG(GPAMMKPMLML, JPCDKDEOKMG.IHCHOJFOAAJ, DPFDHKKBHEE: true) == ENMMMBOJPAL.AddNew)
			{
				int x = nCIPOELKPIE.MOIELMBGDED(GPAMMKPMLML, nCIPOELKPIE.AKPGJPICHEL).x;
				nCIPOELKPIE.POJBKOAOGJB(GPAMMKPMLML);
				LCHJEOPGGJH.LHGHBHJOCBC(ODABDEPHICM, tuple.Item1, (uint)x);
			}
			ELMDOAJLKMH = false;
			return;
		}
		ENMMMBOJPAL eNMMMBOJPAL = JHLPAPKEKJK.EOGHFFGOFGL(GPAMMKPMLML, JPCDKDEOKMG.IHCHOJFOAAJ, DPFDHKKBHEE: true);
		ELMDOAJLKMH = false;
		if (eNMMMBOJPAL == ENMMMBOJPAL.AddNew)
		{
			ODABDEPHICM.GCJGMEPNDLK();
		}
		LCHJEOPGGJH.IMGHLAAAHKD();
		LCHJEOPGGJH.CCCBAKPOLPE(HAGLNLAFGNA: true);
	}

	private void LFOBCGNGCPB(GameObject BPNAMLNEDMJ)
	{
		if (ODABDEPHICM != null && HJEMLJEODFO && JPCDKDEOKMG != null)
		{
			JHLPAPKEKJK.ACKHELIEMDB();
		}
	}

	public new void GEPCEIIKLAO(EHHOIKPPCHM BBCIAKKJAGH)
	{
		ODABDEPHICM = BBCIAKKJAGH;
		DFLHKAFCHBL();
		AGBIEHDPONB(BBCIAKKJAGH.HLBEMDFFEFE, 0, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
	}

	public void BIKFKNAMNIA(KJFPIPDILKP DOOKDDOEPED)
	{
		LCHJEOPGGJH = DOOKDDOEPED;
	}

	private void BONEDDNPILJ(PointerEventData DMLAAAJAFLL, Vector3 GPAMMKPMLML)
	{
		if (ODABDEPHICM == null || DMLAAAJAFLL.pointerId < -1 || ELMDOAJLKMH)
		{
			return;
		}
		ELMDOAJLKMH = false;
		if (HJEMLJEODFO && JPCDKDEOKMG != null)
		{
			ELMDOAJLKMH = JHLPAPKEKJK.LPKLMNDLCLL(GPAMMKPMLML, ODABDEPHICM.JDCOBDCNKLP.IHCHOJFOAAJ, DPFDHKKBHEE: true);
			if (ELMDOAJLKMH)
			{
				LCHJEOPGGJH.EJKDGNDHAGB();
			}
		}
	}

	private void JBPOJJINJEF()
	{
		EBBINEPHJPL?.Dispose();
		BIDOFAIEELE?.Dispose();
	}

	public void PIFEODEPDGD()
	{
		if (ODABDEPHICM != null)
		{
			BFEMBIOHJHE();
			MNIMDPJAEFF.KJKHOEOBEPE(JLDANEKNAAH: true);
			MOCACBMMNKC(ODABDEPHICM.BHBBDDPPHKJ > 0);
			if (ODABDEPHICM.CBHNBBGNINH > 0)
			{
				LKOFIPCLDFP(ODABDEPHICM.CBHNBBGNINH + "/" + ODABDEPHICM.MPHHMBBAMOB);
			}
			else
			{
				LKOFIPCLDFP(ODABDEPHICM.MPHHMBBAMOB.ToString());
			}
		}
	}

	[CompilerGenerated]
	private void DNJKCIIECKF(bool MDLJCPCEJCM)
	{
		BFEMBIOHJHE();
	}

	private void CJFFHFJDNJJ()
	{
		if (ODABDEPHICM != null)
		{
			JHLPAPKEKJK.AIJNCAPLLCJ();
		}
	}

	public FDALOFJGGKP(Transform IIHMKDNGOAA)
		: base(IIHMKDNGOAA)
	{
	}
}
