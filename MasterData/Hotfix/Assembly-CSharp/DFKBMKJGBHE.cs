using System;
using System.Collections.Generic;
using Cinemachine;
using CommonFrameWork;
using DarkSpace;
using GF2.Message;
using UnityEngine;

public abstract class DFKBMKJGBHE : global::LKIEDBJHDOG<LIEFDMJFIAB>, APKIMNJGBFI, HJMBKBNJAML
{
	protected delegate bool DAIDLHJNKGK(object KLEKEKBHFIK, object LCHDHKPOFMB);

	public const int NOJHLGKNBJE = 10;

	public const int AONAFPPEKFA = 11;

	protected MBHEJKEGLHF JPKCGPJHJFK;

	protected KKDCJCLIKOK FHBJGJDPGIG;

	private EANDAENIPDI LIOHFAPFDCB;

	protected GameObject MNCGEGOLCPO;

	private CinemachineVirtualCamera IJPEEJCNNAL;

	private LIEFDMJFIAB FJHIBPEADPF;

	private global::HNKLHDJFJJL<LIEFDMJFIAB> HPFGEDPNCAL;

	private readonly Dictionary<uint, DAIDLHJNKGK> LPGDAGDGOJC = new Dictionary<uint, DAIDLHJNKGK>();

	public abstract string GDFKCANJPHO { get; }

	public abstract JFMFIBLOPCJ NEEEBMNANPD { get; }

	protected virtual bool DJEOACAHAEE
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	protected virtual bool EJCLDFFJJCK
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public Transform BJGCNJKPAGC
	{
		get
		{
			if (BADMHDJFNBB.NJDAHKKCOKB.IPHNMIEDLEA.JKECPNIAEIG != null)
			{
				return BADMHDJFNBB.NJDAHKKCOKB.IPHNMIEDLEA.JKECPNIAEIG;
			}
			return DMAIBPDOCDD.LHPMBLEIAIJ.NNJCNLKGHFA;
		}
	}

	protected EANDAENIPDI AKFBPHIKGDJ
	{
		get
		{
			return LIOHFAPFDCB ?? (LIOHFAPFDCB = IDENHPMLGAF());
		}
		set
		{
			LIOHFAPFDCB = value;
		}
	}

	public Transform PAHPBBBPIBC => IJPEEJCNNAL.Follow;

	protected void CBKKMGEBFPF<TData>(string LOFOELMBDBM, TData DMLAAAJAFLL)
	{
		HPFGEDPNCAL.PKBKGFGNFBL(LOFOELMBDBM, DMLAAAJAFLL);
	}

	protected void NIMAJCCANDJ(uint EBIKBKEKOHI, DAIDLHJNKGK HDHFMFLADDJ)
	{
		FJHIBPEADPF.NIMAJCCANDJ(EBIKBKEKOHI);
		if (LPGDAGDGOJC.ContainsKey(EBIKBKEKOHI))
		{
			Dictionary<uint, DAIDLHJNKGK> lPGDAGDGOJC = LPGDAGDGOJC;
			lPGDAGDGOJC.set_Item(EBIKBKEKOHI, (DAIDLHJNKGK)Delegate.Remove(lPGDAGDGOJC.get_Item(EBIKBKEKOHI), HDHFMFLADDJ));
		}
	}

	[Obsolete("废弃函数,会暴露fsm对象,调用无效")]
	protected new void HGJBCKELKPO(int EBIKBKEKOHI, global::MKDDICDOMJM<LIEFDMJFIAB> HDHFMFLADDJ)
	{
	}

	protected void GAOLAJPPONI()
	{
		if (DHEEFIAKEGC<MBHEJKEGLHF>("DzLastCameraData", out var DMLAAAJAFLL))
		{
			JPKCGPJHJFK = DMLAAAJAFLL;
			float aALPBEJJFCM = DMLAAAJAFLL.AALPBEJJFCM;
			CinemachineFramingTransposer cinemachineFramingTransposer = PPAGDOHCAHF();
			if (DMLAAAJAFLL.CBMMNJHIOLH > 0f)
			{
				cinemachineFramingTransposer.m_CameraDistance = DMLAAAJAFLL.CBMMNJHIOLH;
			}
			if (aALPBEJJFCM > 0f)
			{
				cinemachineFramingTransposer.m_XDamping = aALPBEJJFCM;
				cinemachineFramingTransposer.m_YDamping = aALPBEJJFCM;
				cinemachineFramingTransposer.m_ZDamping = aALPBEJJFCM;
			}
		}
	}

	[Obsolete("废弃函数,会暴露fsm对象,调用无效")]
	protected new void POKNMPLHGLK(int EBIKBKEKOHI, global::MKDDICDOMJM<LIEFDMJFIAB> HDHFMFLADDJ)
	{
	}

	public void LBDLCCAFBDM(IKDBLFHJGFF IMKMEEMFBJP)
	{
	}

	protected bool DHEEFIAKEGC<TData>(string LOFOELMBDBM, out TData DMLAAAJAFLL)
	{
		if (HPFGEDPNCAL.HMCAMIAPLCE(LOFOELMBDBM))
		{
			DMLAAAJAFLL = HPFGEDPNCAL.GHMPEKMPECH<TData>(LOFOELMBDBM);
			return true;
		}
		DMLAAAJAFLL = default;
		return false;
	}

	private void AFALLJJHPKF()
	{
		FHBJGJDPGIG.PFIEFKIAKAN(AKFBPHIKGDJ);
	}

	private void EBOJHOBAKCA(OGOEBMNDMNN MPOJPCMBLEB)
	{
		switch (MPOJPCMBLEB)
		{
		default:
			_ = 1000;
			break;
		case OGOEBMNDMNN.Player:
			MBLPKENIAKM(BJGCNJKPAGC);
			break;
		case OGOEBMNDMNN.TriggerSelf:
		{
			GameObject gameObject = BADMHDJFNBB.NJDAHKKCOKB.DMCKKKIGELD.NOGKGCKDMEL.FEIMHDHNKPF?.HAHCEGNLBLL.MCJPFDOOONA?.DIMLPEDMIBI.PECNJHLPLBO;
			if (!(gameObject == null) && !(gameObject.transform == null))
			{
				MBLPKENIAKM(gameObject.transform);
			}
			break;
		}
		case OGOEBMNDMNN.RoomCenter:
		{
			int fGGOFDJBDKM = BADMHDJFNBB.NJDAHKKCOKB.AGKLHECLKBL.COAJIAIFHLN.FHLDLJFHCML.PPPFEEDEDIK();
			if (DMAIBPDOCDD.JOFCDBFLMNO.PLOMCILFBBK.BLKOEBLOPKK(fGGOFDJBDKM, out var FDDMBOMMIPI) && (bool)IJPEEJCNNAL.Follow)
			{
				IJPEEJCNNAL.Follow.position = FDDMBOMMIPI.BKFONFKGBBN().DABFGEAIMIC();
			}
			break;
		}
		case OGOEBMNDMNN.Default:
			MBLPKENIAKM(BJGCNJKPAGC);
			break;
		case OGOEBMNDMNN.DzEvent:
			break;
		}
	}

	private GameObject MKJAGHBNNEC(string LPDEJPJJGNE, int JHELKODGFKH)
	{
		GameObject gameObject = FHBJGJDPGIG.EPGLPEMPNMK.MKJAGHBNNEC(LPDEJPJJGNE, JHELKODGFKH);
		uint num = LKPKEOCIFAI.FNDKCHDODEH.OBLELMBFKHK;
		gameObject.GetComponentInChildren<CinemachineVirtualCamera>().m_Lens.FarClipPlane = num;
		return gameObject;
	}

	public override void FAGHHFMMNLH(global::HNKLHDJFJJL<LIEFDMJFIAB> FFFGAJGEOLP)
	{
		FHBJGJDPGIG = FFFGAJGEOLP.GIHKAGKCKEL.AIHHGGJACHM;
		FJHIBPEADPF = FFFGAJGEOLP.GIHKAGKCKEL;
		HPFGEDPNCAL = FFFGAJGEOLP;
		base.FAGHHFMMNLH(FFFGAJGEOLP);
		GEMNPCKGAIA(GDFKCANJPHO, 1);
	}

	protected void OBOONDNMPED<TState>(object LCHDHKPOFMB = null, bool MAMDJECMAAF = true) where TState : DFKBMKJGBHE
	{
		FJHIBPEADPF.DMNAGNHAPLB<TState>(LCHDHKPOFMB, MAMDJECMAAF);
		TState sender = HPFGEDPNCAL.JJJALFFELEN<TState>();
		Singleton<MessageSystemEx>.Instance.SendMessage(1110001u, sender);
	}

	protected void ODLLBBCPILD(Vector3 DIHNFFJHBCO)
	{
		IJPEEJCNNAL.transform.position = DIHNFFJHBCO;
	}

	private void GEMNPCKGAIA(string LPDEJPJJGNE, int CCFNJIAIHMB)
	{
		FHBJGJDPGIG.EPGLPEMPNMK.GEMNPCKGAIA(LPDEJPJJGNE, CCFNJIAIHMB);
	}

	public void HKNEPIEJNNK(IKDBLFHJGFF IMKMEEMFBJP)
	{
		if (!(null == IJPEEJCNNAL) && IMKMEEMFBJP.HKIAHPPIIPP && IJPEEJCNNAL.Follow == DMAIBPDOCDD.LHPMBLEIAIJ.NNJCNLKGHFA)
		{
			IJPEEJCNNAL.Follow = IMKMEEMFBJP.FMFKPIGFEJD;
			Singleton<MessageSystemEx>.Instance.SendMessage(1110027u, IMKMEEMFBJP.FMFKPIGFEJD);
		}
	}

	public bool CLOIGAPKOJL(object KLEKEKBHFIK, uint EBIKBKEKOHI, object LCHDHKPOFMB)
	{
		if (LPGDAGDGOJC.TryGetValue(EBIKBKEKOHI, out var value) && value != null)
		{
			return value(KLEKEKBHFIK, LCHDHKPOFMB);
		}
		return false;
	}

	private EANDAENIPDI IDENHPMLGAF()
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xFF*/;
	}

	protected void BNNGFBOANFK(float IMBDBDFDNLH)
	{
		CinemachineFramingTransposer cinemachineFramingTransposer = PPAGDOHCAHF();
		cinemachineFramingTransposer.m_XDamping = IMBDBDFDNLH;
		cinemachineFramingTransposer.m_YDamping = IMBDBDFDNLH;
		cinemachineFramingTransposer.m_ZDamping = IMBDBDFDNLH;
	}

	public override void OONPKLNIDAK(global::HNKLHDJFJJL<LIEFDMJFIAB> FFFGAJGEOLP)
	{
		base.OONPKLNIDAK(FFFGAJGEOLP);
		if (MNCGEGOLCPO != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(MNCGEGOLCPO);
			MNCGEGOLCPO = null;
		}
		LPGDAGDGOJC.Clear();
	}

	public void MKDMNANKCAJ()
	{
		if ((bool)Camera.main)
		{
			Vector3 position = IJPEEJCNNAL.transform.position;
			Camera.main.transform.position = position;
		}
	}

	protected void MBLPKENIAKM(Transform NMJPJJGPDDL)
	{
		if (!(NMJPJJGPDDL == null) && NMJPJJGPDDL.gameObject.activeInHierarchy)
		{
			if (NMJPJJGPDDL != null)
			{
				ICGIBJMKKJL.JDBICMFCDPD("SetVirtualCameraFollow followTrans=>" + NMJPJJGPDDL.name);
			}
			IJPEEJCNNAL.Follow = NMJPJJGPDDL;
			if (NEEEBMNANPD != JFMFIBLOPCJ.DragCamera)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(1110027u, NMJPJJGPDDL);
			}
		}
	}

	public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<LIEFDMJFIAB> FFFGAJGEOLP, global::LKIEDBJHDOG<LIEFDMJFIAB> PPDCFMMNJGJ)
	{
		base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
		if (PPDCFMMNJGJ == null)
		{
			return;
		}
		if (IJPEEJCNNAL != null)
		{
			CinemachineFramingTransposer cinemachineFramingTransposer = PPAGDOHCAHF();
			MBHEJKEGLHF mBHEJKEGLHF = new MBHEJKEGLHF();
			if ((bool)IJPEEJCNNAL.Follow)
			{
				mBHEJKEGLHF.PONPHNKLBAG = IJPEEJCNNAL.Follow.position;
				mBHEJKEGLHF.BIJDNGKHKAP = IJPEEJCNNAL.Follow;
			}
			mBHEJKEGLHF.CBMMNJHIOLH = cinemachineFramingTransposer.m_CameraDistance;
			mBHEJKEGLHF.PFNMMNOCEDL = IJPEEJCNNAL.transform.position;
			mBHEJKEGLHF.AALPBEJJFCM = cinemachineFramingTransposer.m_XDamping;
			HPFGEDPNCAL.PKBKGFGNFBL("DzLastCameraData", mBHEJKEGLHF);
		}
		JPKCGPJHJFK = null;
		if (MNCGEGOLCPO != null)
		{
			MKPIHHGMKLH(MNCGEGOLCPO);
			MNCGEGOLCPO = null;
		}
		MBLPKENIAKM(null);
	}

	private void CFKGNJFCCFB(GameObject BJNGHCLFJAL)
	{
		MNCGEGOLCPO = BJNGHCLFJAL;
		IJPEEJCNNAL = MNCGEGOLCPO.GetComponentInChildren<CinemachineVirtualCamera>();
		MNCGEGOLCPO.SetActive(value: true);
	}

	protected void MKPIHHGMKLH(GameObject BPNAMLNEDMJ)
	{
		FHBJGJDPGIG.EPGLPEMPNMK.MKPIHHGMKLH(BPNAMLNEDMJ);
	}

	public CinemachineFramingTransposer PPAGDOHCAHF()
	{
		CinemachineFramingTransposer cinemachineFramingTransposer = IJPEEJCNNAL.GetCinemachineComponent<CinemachineFramingTransposer>();
		if (cinemachineFramingTransposer == null)
		{
			cinemachineFramingTransposer = IJPEEJCNNAL.AddCinemachineComponent<CinemachineFramingTransposer>();
		}
		return cinemachineFramingTransposer;
	}

	protected void JFLBMIDKDDD()
	{
		Camera camera = DMAIBPDOCDD.LHPMBLEIAIJ.IGKANLBFFGJ;
		if ((bool)Camera.main)
		{
			Transform transform = camera.transform;
			IJPEEJCNNAL.transform.SetPositionAndRotation(transform.position, transform.rotation);
			IJPEEJCNNAL.m_Lens.FieldOfView = NKKIJGDCLGA.NKAPEHMHMDB.fieldOfView;
			IJPEEJCNNAL.gameObject.SetActive(value: true);
		}
	}

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<LIEFDMJFIAB> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
		AFALLJJHPKF();
		CFKGNJFCCFB(MKJAGHBNNEC(GDFKCANJPHO, 0));
		GAOLAJPPONI();
	}

	protected void POKNMPLHGLK(uint EBIKBKEKOHI, DAIDLHJNKGK HDHFMFLADDJ)
	{
		FJHIBPEADPF.POKNMPLHGLK(EBIKBKEKOHI);
		if (!LPGDAGDGOJC.ContainsKey(EBIKBKEKOHI))
		{
			LPGDAGDGOJC.set_Item(EBIKBKEKOHI, HDHFMFLADDJ);
			return;
		}
		Dictionary<uint, DAIDLHJNKGK> lPGDAGDGOJC = LPGDAGDGOJC;
		lPGDAGDGOJC.set_Item(EBIKBKEKOHI, (DAIDLHJNKGK)Delegate.Combine(lPGDAGDGOJC.get_Item(EBIKBKEKOHI), HDHFMFLADDJ));
	}

	public void OLMIJIBHIHK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (IJPEEJCNNAL == null || DJEOACAHAEE)
		{
			return;
		}
		DzCameraSettingData dzCameraSettingData = (DzCameraSettingData)DKMPBDOFJNA.PGLIFEADPLM;
		if (!EJCLDFFJJCK)
		{
			if (dzCameraSettingData.Follow != null)
			{
				MBLPKENIAKM(dzCameraSettingData.Follow);
			}
			else
			{
				EBOJHOBAKCA(dzCameraSettingData.FocusType);
			}
		}
		CinemachineFramingTransposer cinemachineFramingTransposer = PPAGDOHCAHF();
		if (dzCameraSettingData.Distance > 0f)
		{
			cinemachineFramingTransposer.m_CameraDistance = dzCameraSettingData.Distance;
		}
		if (dzCameraSettingData.Damping > 0f)
		{
			cinemachineFramingTransposer.m_XDamping = dzCameraSettingData.Damping;
			cinemachineFramingTransposer.m_YDamping = dzCameraSettingData.Damping;
			cinemachineFramingTransposer.m_ZDamping = dzCameraSettingData.Damping;
		}
	}
}
