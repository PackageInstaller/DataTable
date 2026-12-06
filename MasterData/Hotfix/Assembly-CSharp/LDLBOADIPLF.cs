using Cinemachine;
using UnityEngine;

public abstract class LDLBOADIPLF : JEDDCELOEPH.CLFPKNOMCEK
{
	private const string MCIFGDGNOBO = "Move";

	protected Transform CCPFBMDGGGA;

	protected HCMEGELGGDA CEFINEHAJDF;

	public override void LKOLLIOIEBI(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, float LPEDLCHNPJK, float AANEOANGHGB)
	{
		base.LKOLLIOIEBI(FFFGAJGEOLP, LPEDLCHNPJK, AANEOANGHGB);
		if (CEFINEHAJDF != null)
		{
			KDBEGGHAILI(CEFINEHAJDF);
		}
	}

	protected void MLCBIPNBJLE(HCMEGELGGDA IEELGIJIDAL)
	{
		CEFINEHAJDF = IEELGIJIDAL;
		if (CEFINEHAJDF != null && CEFINEHAJDF.JEMOHMDKCNI.JLJJLHALGAD is GameObject gameObject)
		{
			CCPFBMDGGGA = gameObject.transform;
			AIMBMNHBDAE.LookAt = CCPFBMDGGGA;
			AIMBMNHBDAE.Follow = CCPFBMDGGGA;
		}
		CinemachineTransposer cinemachineComponent = AIMBMNHBDAE.GetCinemachineComponent<CinemachineTransposer>();
		if (cinemachineComponent != null)
		{
			Vector3 followOffset = DOOKJHKEONF.CFPDNAKDNKH();
			cinemachineComponent.m_FollowOffset = followOffset;
		}
	}

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		CFKGNJFCCFB(MKJAGHBNNEC("Move", 3));
		MLCBIPNBJLE(LCHDHKPOFMB as HCMEGELGGDA);
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
	}

	public override void CKJMPBMDOBD(FLJEKFHPFPE IAGHNCKEIFD)
	{
		IAGHNCKEIFD.GEMNPCKGAIA("Move", JEDDCELOEPH.JLCBALOGKHE * 2);
	}

	protected override void KKKPJAHDADK()
	{
		base.KKKPJAHDADK();
		FAAEJELHCGO(CEFINEHAJDF);
	}
}
