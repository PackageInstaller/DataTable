using Cinemachine;
using CommonFrameWork;
using UnityEngine;

public abstract class FNHNHHKGLJH : JEDDCELOEPH.CLFPKNOMCEK
{
	private const string FJIOMMKMKFD = "EffectFollowCamera";

	protected string KEEFGBNONOG;

	private CinemachineTransposer GJMCIAKBNLO;

	private Transform IEELGIJIDAL;

	protected override bool NGEJGKENPEA
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, global::LKIEDBJHDOG<HGIFCJABNKJ> PPDCFMMNJGJ)
	{
		base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
		if (DOOKJHKEONF.ECACABAAFDJ && KEEFGBNONOG != null)
		{
			MonoSingleton<CameraPostEffect>.IMEHFOJFKKB.ACBMGBAHNJD(this, KEEFGBNONOG);
		}
	}

	public override void GBFEFEANGBB(bool ECACABAAFDJ)
	{
		base.GBFEFEANGBB(ECACABAAFDJ);
		if (KEEFGBNONOG != null)
		{
			if (ECACABAAFDJ)
			{
				MonoSingleton<CameraPostEffect>.IMEHFOJFKKB.LKCIAJFGPGA(this, KEEFGBNONOG);
			}
			else
			{
				MonoSingleton<CameraPostEffect>.IMEHFOJFKKB.ACBMGBAHNJD(this, KEEFGBNONOG);
			}
		}
	}

	public override void CKJMPBMDOBD(FLJEKFHPFPE IAGHNCKEIFD)
	{
		IAGHNCKEIFD.GEMNPCKGAIA("EffectFollowCamera", JEDDCELOEPH.LLNNCAOGNGA);
	}

	protected abstract void GNNCFLEJHEL(Transform PPJGFEAOAKE);

	protected abstract void NOFGKLNOEDL();

	public override void LKOLLIOIEBI(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, float LPEDLCHNPJK, float AANEOANGHGB)
	{
		base.LKOLLIOIEBI(FFFGAJGEOLP, LPEDLCHNPJK, AANEOANGHGB);
		if (IEELGIJIDAL == null || IEELGIJIDAL.transform.position.y < 11f)
		{
			GJMCIAKBNLO.m_XDamping = 4f;
			GJMCIAKBNLO.m_YDamping = 4f;
			GJMCIAKBNLO.m_ZDamping = 4f;
		}
	}

	private bool KGJMHOEMPIF(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object KADMGCKFHND)
	{
		AIMBMNHBDAE.LookAt = null;
		AIMBMNHBDAE.Follow = null;
		GNNCFLEJHEL(KLEKEKBHFIK as Transform);
		return true;
	}

	public override void FAGHHFMMNLH(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP)
	{
		base.FAGHHFMMNLH(FFFGAJGEOLP);
		POKNMPLHGLK(41u, NIFOIDENHAG);
		POKNMPLHGLK(221046u, KGJMHOEMPIF);
	}

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		CFKGNJFCCFB(MKJAGHBNNEC("EffectFollowCamera", 3));
		IEELGIJIDAL = LCHDHKPOFMB as Transform;
		AIMBMNHBDAE.LookAt = IEELGIJIDAL;
		AIMBMNHBDAE.Follow = IEELGIJIDAL;
		GJMCIAKBNLO = AIMBMNHBDAE.GetCinemachineComponent<CinemachineTransposer>();
		KEEFGBNONOG = FFFGAJGEOLP.GHMPEKMPECH<string>("volumeProfileName");
		if (DOOKJHKEONF.ECACABAAFDJ && KEEFGBNONOG != null)
		{
			MonoSingleton<CameraPostEffect>.IMEHFOJFKKB.LKCIAJFGPGA(this, KEEFGBNONOG);
		}
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
	}

	private bool NIFOIDENHAG(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object KADMGCKFHND)
	{
		NOFGKLNOEDL();
		return true;
	}
}
