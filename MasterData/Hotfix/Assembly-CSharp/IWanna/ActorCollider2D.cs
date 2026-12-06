using System.Collections.Generic;
using UnityEngine;

namespace IWanna;

public class ActorCollider2D : MonoBehaviour
{
	public delegate void HBAFKBOCNEN(Collision2D HPMCCHPFFAJ);

	public delegate void FDAGBPFILAH(Collider2D HPMCCHPFFAJ);

	public delegate void EIOJPCIMEAD(IWannaActorBase HLENOEFFOKD);

	private bool AOCFMGCDOCN;

	private int ICNLPMMEKBF;

	private static ContactFilter2D ADDOPMKIKPM;

	private static Collider2D[] MCEJJEAINOK;

	public Collider2D c2d;

	public bool EnableNullActorTrigger;

	private IWannaActorBase BCPHPPMCIHH;

	public IWannaActorBase mActor;

	private Dictionary<GameObject, IWannaActorBase> NOIIMIPBPEJ;

	private bool BJOCDONIKOC
	{
		get
		{
			if (MBBBKJALPHC.IMEHFOJFKKB == null)
			{
				return true;
			}
			if (CEGJEFDDHMG.IMEHFOJFKKB == null)
			{
				return true;
			}
			if (!MBBBKJALPHC.IMEHFOJFKKB.BJOCDONIKOC)
			{
				return CEGJEFDDHMG.IMEHFOJFKKB.BJOCDONIKOC;
			}
			return true;
		}
	}

	public BoxCollider2D MOAOKKHEJPD
	{
		get
		{
			if (c2d is BoxCollider2D)
			{
				return (BoxCollider2D)c2d;
			}
			return null;
		}
	}

	public PolygonCollider2D CPDCFOGBFKI
	{
		get
		{
			if (c2d is PolygonCollider2D)
			{
				return (PolygonCollider2D)c2d;
			}
			return null;
		}
	}

	private Dictionary<GameObject, IWannaActorBase> BMPOKPPLPGH
	{
		get
		{
			if (NOIIMIPBPEJ == null)
			{
				NOIIMIPBPEJ = new Dictionary<GameObject, IWannaActorBase>();
			}
			return NOIIMIPBPEJ;
		}
	}

	public event HBAFKBOCNEN DJNBAPJNIMB;

	public event HBAFKBOCNEN ACDMMHHCALI;

	public event HBAFKBOCNEN GOHEANBDGMG;

	public event FDAGBPFILAH DHIEKBPIAEG;

	public event FDAGBPFILAH MDOCGLFONEG;

	public event FDAGBPFILAH MPOINCIKHPF;

	public event EIOJPCIMEAD PNEBHOKLCMN;

	public event EIOJPCIMEAD PLEIINJPMHD;

	public event EIOJPCIMEAD NFCCIMAGLJO;

	private void OnCollisionEnter2D(Collision2D HPMCCHPFFAJ)
	{
		if (BJOCDONIKOC)
		{
			return;
		}
		if (DJNBAPJNIMB != null)
		{
			DJNBAPJNIMB(HPMCCHPFFAJ);
		}
		BCPHPPMCIHH = IWannaActorBase.GMBACJEEACH(HPMCCHPFFAJ.gameObject);
		if (BCPHPPMCIHH == null || (BCPHPPMCIHH.CCJOJNIGGBE.actorCollider != null && BCPHPPMCIHH.CCJOJNIGGBE.actorCollider.c2d != HPMCCHPFFAJ.collider))
		{
			if (mActor != null && mActor.AFGJDJJPBKG() && !mActor.LBEEPJJMOLP())
			{
				IWannaWallDamage component = HPMCCHPFFAJ.gameObject.GetComponent<IWannaWallDamage>();
				if ((bool)component && component.EnableDamage)
				{
					HDCKEOJNJHH hDCKEOJNJHH = KPDPAEHDFBD.IMEHFOJFKKB.CPHAJOBJLKL<HDCKEOJNJHH>();
					hDCKEOJNJHH.LOKMLJIFKIO = -1061109567;
					mActor.MLPLHOKHBLE(hDCKEOJNJHH);
				}
			}
			if (EnableNullActorTrigger && (bool)mActor)
			{
				FHDHJEDOCJP fHDHJEDOCJP = KPDPAEHDFBD.IMEHFOJFKKB.CPHAJOBJLKL<FHDHJEDOCJP>();
				fHDHJEDOCJP.IEELGIJIDAL = null;
				fHDHJEDOCJP.ECCIJLBBHKB = false;
				mActor.MLPLHOKHBLE(fHDHJEDOCJP);
			}
			return;
		}
		EEOLCNKKEKN();
		if (BMPOKPPLPGH.ContainsKey(HPMCCHPFFAJ.gameObject))
		{
			return;
		}
		BMPOKPPLPGH.Add(HPMCCHPFFAJ.gameObject, BCPHPPMCIHH);
		BCPHPPMCIHH = BMPOKPPLPGH.get_Item(HPMCCHPFFAJ.gameObject);
		if ((bool)BCPHPPMCIHH)
		{
			if ((bool)mActor)
			{
				FHDHJEDOCJP fHDHJEDOCJP2 = KPDPAEHDFBD.IMEHFOJFKKB.CPHAJOBJLKL<FHDHJEDOCJP>();
				fHDHJEDOCJP2.IEELGIJIDAL = BCPHPPMCIHH;
				fHDHJEDOCJP2.ECCIJLBBHKB = false;
				mActor.MLPLHOKHBLE(fHDHJEDOCJP2);
			}
			if (PNEBHOKLCMN != null)
			{
				PNEBHOKLCMN(mActor);
			}
		}
	}

	private void OnTriggerExit2D(Collider2D HPMCCHPFFAJ)
	{
		if (BJOCDONIKOC)
		{
			return;
		}
		if (MPOINCIKHPF != null)
		{
			MPOINCIKHPF(HPMCCHPFFAJ);
		}
		if (!BMPOKPPLPGH.ContainsKey(HPMCCHPFFAJ.gameObject))
		{
			return;
		}
		BCPHPPMCIHH = BMPOKPPLPGH.get_Item(HPMCCHPFFAJ.gameObject);
		BMPOKPPLPGH.Remove(HPMCCHPFFAJ.gameObject);
		if ((bool)BCPHPPMCIHH)
		{
			if ((bool)mActor)
			{
				NBLPPJBLNEL nBLPPJBLNEL = KPDPAEHDFBD.IMEHFOJFKKB.CPHAJOBJLKL<NBLPPJBLNEL>();
				nBLPPJBLNEL.IEELGIJIDAL = BCPHPPMCIHH;
				mActor.MLPLHOKHBLE(nBLPPJBLNEL);
			}
			if (NFCCIMAGLJO != null)
			{
				NFCCIMAGLJO(BCPHPPMCIHH);
			}
		}
	}

	private void EEOLCNKKEKN()
	{
		if (!BJOCDONIKOC && !AOCFMGCDOCN)
		{
			AOCFMGCDOCN = true;
		}
	}

	private void OnTriggerStay2D(Collider2D HPMCCHPFFAJ)
	{
		if (BJOCDONIKOC)
		{
			return;
		}
		if (MDOCGLFONEG != null)
		{
			MDOCGLFONEG(HPMCCHPFFAJ);
		}
		if (!BMPOKPPLPGH.ContainsKey(HPMCCHPFFAJ.gameObject))
		{
			return;
		}
		BCPHPPMCIHH = BMPOKPPLPGH.get_Item(HPMCCHPFFAJ.gameObject);
		if ((bool)BCPHPPMCIHH)
		{
			if ((bool)mActor)
			{
				EDMAAGFDAJF eDMAAGFDAJF = KPDPAEHDFBD.IMEHFOJFKKB.CPHAJOBJLKL<EDMAAGFDAJF>();
				eDMAAGFDAJF.IEELGIJIDAL = BCPHPPMCIHH;
				mActor.MLPLHOKHBLE(eDMAAGFDAJF);
			}
			if (PLEIINJPMHD != null)
			{
				PLEIINJPMHD(BCPHPPMCIHH);
			}
		}
	}

	private void Awake()
	{
	}

	private void OnCollisionExit2D(Collision2D HPMCCHPFFAJ)
	{
		if (BJOCDONIKOC)
		{
			return;
		}
		if (GOHEANBDGMG != null)
		{
			GOHEANBDGMG(HPMCCHPFFAJ);
		}
		BCPHPPMCIHH = null;
		if (!BMPOKPPLPGH.ContainsKey(HPMCCHPFFAJ.gameObject))
		{
			return;
		}
		BCPHPPMCIHH = BMPOKPPLPGH.get_Item(HPMCCHPFFAJ.gameObject);
		BMPOKPPLPGH.Remove(HPMCCHPFFAJ.gameObject);
		if ((bool)BCPHPPMCIHH)
		{
			if ((bool)mActor)
			{
				NBLPPJBLNEL nBLPPJBLNEL = KPDPAEHDFBD.IMEHFOJFKKB.CPHAJOBJLKL<NBLPPJBLNEL>();
				nBLPPJBLNEL.IEELGIJIDAL = BCPHPPMCIHH;
				mActor.MLPLHOKHBLE(nBLPPJBLNEL);
			}
			if (NFCCIMAGLJO != null)
			{
				NFCCIMAGLJO(BCPHPPMCIHH);
			}
		}
	}

	private void FixedUpdate()
	{
		if (!BJOCDONIKOC && AOCFMGCDOCN)
		{
			AOCFMGCDOCN = false;
		}
	}

	private void OnTriggerEnter2D(Collider2D HPMCCHPFFAJ)
	{
		if (BJOCDONIKOC)
		{
			return;
		}
		if (DHIEKBPIAEG != null)
		{
			DHIEKBPIAEG(HPMCCHPFFAJ);
		}
		BCPHPPMCIHH = IWannaActorBase.GMBACJEEACH(HPMCCHPFFAJ.gameObject);
		if (BCPHPPMCIHH == null || (BCPHPPMCIHH.CCJOJNIGGBE.actorCollider != null && BCPHPPMCIHH.CCJOJNIGGBE.actorCollider.c2d != HPMCCHPFFAJ))
		{
			if (EnableNullActorTrigger && (bool)mActor)
			{
				FHDHJEDOCJP fHDHJEDOCJP = KPDPAEHDFBD.IMEHFOJFKKB.CPHAJOBJLKL<FHDHJEDOCJP>();
				fHDHJEDOCJP.IEELGIJIDAL = null;
				fHDHJEDOCJP.ECCIJLBBHKB = true;
				mActor.MLPLHOKHBLE(fHDHJEDOCJP);
			}
		}
		else
		{
			if (BMPOKPPLPGH.ContainsKey(HPMCCHPFFAJ.gameObject))
			{
				return;
			}
			BMPOKPPLPGH.Add(HPMCCHPFFAJ.gameObject, BCPHPPMCIHH);
			BCPHPPMCIHH = BMPOKPPLPGH.get_Item(HPMCCHPFFAJ.gameObject);
			if ((bool)BCPHPPMCIHH)
			{
				if ((bool)mActor)
				{
					FHDHJEDOCJP fHDHJEDOCJP2 = KPDPAEHDFBD.IMEHFOJFKKB.CPHAJOBJLKL<FHDHJEDOCJP>();
					fHDHJEDOCJP2.IEELGIJIDAL = BCPHPPMCIHH;
					fHDHJEDOCJP2.ECCIJLBBHKB = true;
					mActor.MLPLHOKHBLE(fHDHJEDOCJP2);
				}
				if (PNEBHOKLCMN != null)
				{
					PNEBHOKLCMN(mActor);
				}
			}
		}
	}

	private void OnCollisionStay2D(Collision2D HPMCCHPFFAJ)
	{
		if (BJOCDONIKOC)
		{
			return;
		}
		if (ACDMMHHCALI != null)
		{
			ACDMMHHCALI(HPMCCHPFFAJ);
		}
		EEOLCNKKEKN();
		if (!BMPOKPPLPGH.ContainsKey(HPMCCHPFFAJ.gameObject))
		{
			return;
		}
		BCPHPPMCIHH = BMPOKPPLPGH.get_Item(HPMCCHPFFAJ.gameObject);
		if ((bool)BCPHPPMCIHH)
		{
			if ((bool)mActor)
			{
				EDMAAGFDAJF eDMAAGFDAJF = KPDPAEHDFBD.IMEHFOJFKKB.CPHAJOBJLKL<EDMAAGFDAJF>();
				eDMAAGFDAJF.IEELGIJIDAL = BCPHPPMCIHH;
				mActor.MLPLHOKHBLE(eDMAAGFDAJF);
			}
			if (PLEIINJPMHD != null)
			{
				PLEIINJPMHD(BCPHPPMCIHH);
			}
		}
	}

	public ActorCollider2D()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
