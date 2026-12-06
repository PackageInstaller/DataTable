using Cinemachine;
using UnityEngine;
using UnityEngine.Animations;

public abstract class GGPDFGFBBLL : JEDDCELOEPH.CLFPKNOMCEK
{
	private const string GEPGONNMGBP = "GrenadeFollow";

	protected int IDLPFOBKPIH;

	protected Vector3 DJBLFJKCJLB;

	protected Transform GJKAKFHGPHO;

	protected GEDOJPFMCMG HPAFCLOADNP;

	private PositionConstraint EBPJBIMFICL;

	protected abstract void DLDPJACFOBJ();

	private bool AHCOIBPMEPC(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object KADMGCKFHND)
	{
		if ((int)(KADMGCKFHND as DNJBEJGCEKM).PGLIFEADPLM == IDLPFOBKPIH)
		{
			DLDPJACFOBJ();
		}
		return true;
	}

	public override void CKJMPBMDOBD(FLJEKFHPFPE IAGHNCKEIFD)
	{
		IAGHNCKEIFD.GEMNPCKGAIA("GrenadeFollow", JEDDCELOEPH.LLNNCAOGNGA);
	}

	public override void LKOLLIOIEBI(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, float LPEDLCHNPJK, float AANEOANGHGB)
	{
		base.LKOLLIOIEBI(FFFGAJGEOLP, LPEDLCHNPJK, AANEOANGHGB);
		if (GJKAKFHGPHO != null && !EBPJBIMFICL.gameObject.activeInHierarchy)
		{
			EBPJBIMFICL.transform.position = GJKAKFHGPHO.position;
		}
		if (GJKAKFHGPHO == null || Vector3.Distance(GJKAKFHGPHO.position, DJBLFJKCJLB) < 1f)
		{
			if (AIMBMNHBDAE.LookAt != null && AIMBMNHBDAE.Follow != null)
			{
				AIMBMNHBDAE.InternalUpdateCameraState(Vector3.up, 10f);
			}
			AIMBMNHBDAE.LookAt = null;
			AIMBMNHBDAE.Follow = null;
		}
	}

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		DNJBEJGCEKM dNJBEJGCEKM = (DNJBEJGCEKM)LCHDHKPOFMB;
		GJKAKFHGPHO = dNJBEJGCEKM.PGLIFEADPLM as Transform;
		DJBLFJKCJLB = (Vector3)dNJBEJGCEKM.NGKDJOAJPGD;
		IDLPFOBKPIH = (int)dNJBEJGCEKM.JOKJKBCBJAG("SkillID");
		CFKGNJFCCFB(MKJAGHBNNEC("GrenadeFollow", 0));
		HPAFCLOADNP = (GEDOJPFMCMG)dNJBEJGCEKM.JOKJKBCBJAG("SkillAttacker");
		EBPJBIMFICL = KINLHOPGGPC(HPNEGFGKGCA.transform, "CameraFollow", GJKAKFHGPHO);
		Transform transform = EBPJBIMFICL.transform;
		AIMBMNHBDAE.LookAt = transform;
		AIMBMNHBDAE.Follow = transform;
		EBPJBIMFICL.translationAxis = Axis.X | Axis.Z;
		EBPJBIMFICL.translationOffset = Vector3.zero;
		EBPJBIMFICL.translationAtRest = Vector3.zero;
		Vector3 position = GJKAKFHGPHO.position;
		position.y = DJBLFJKCJLB.y;
		transform.position = position;
		CinemachineTransposer cinemachineComponent = AIMBMNHBDAE.GetCinemachineComponent<CinemachineTransposer>();
		if (cinemachineComponent != null)
		{
			Vector3 followOffset = DOOKJHKEONF.CFPDNAKDNKH();
			cinemachineComponent.m_FollowOffset = followOffset;
		}
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
	}

	public override void FAGHHFMMNLH(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP)
	{
		base.FAGHHFMMNLH(FFFGAJGEOLP);
		POKNMPLHGLK(41u, NIFOIDENHAG);
		POKNMPLHGLK(636u, AHCOIBPMEPC);
	}

	private bool NIFOIDENHAG(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object KADMGCKFHND)
	{
		if (((KADMGCKFHND as DNJBEJGCEKM).NGKDJOAJPGD as CBECIGCMOBD).JJPDIFGCGDP.LLECENAFMBE.HCJPPENCLFB == IDLPFOBKPIH)
		{
			DLDPJACFOBJ();
		}
		return true;
	}
}
