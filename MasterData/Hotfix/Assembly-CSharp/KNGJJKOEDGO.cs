using System;
using System.Collections.Generic;
using Cinemachine;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public abstract class KNGJJKOEDGO : global::LKIEDBJHDOG<KFCNEGEPMIK>, BNNDDIGGOKA, JCMIIHNGEBA
{
	protected delegate bool JOOKGNFBMDA(object KLEKEKBHFIK, object LCHDHKPOFMB);

	private NPBEOIKACNH HKEFNFGOIBN;

	private EANDAENIPDI LIOHFAPFDCB;

	protected GameObject MNCGEGOLCPO;

	private CinemachineVirtualCamera IJPEEJCNNAL;

	private KFCNEGEPMIK EPKGAGHEBFE;

	private global::HNKLHDJFJJL<KFCNEGEPMIK> HPFGEDPNCAL;

	private readonly Dictionary<uint, JOOKGNFBMDA> LPGDAGDGOJC = new Dictionary<uint, JOOKGNFBMDA>();

	public abstract string GDFKCANJPHO { get; }

	public abstract NGNLMMBMMLF.CHNCPNGBJIK NEEEBMNANPD { get; }

	protected string NMJKDPDJAGJ => GDFKCANJPHO + (LBKIEKEGODH.KAKGOBDGHCI() ? "_Mobile" : "_PC");

	protected Transform BJGCNJKPAGC
	{
		get
		{
			if (BADMHDJFNBB.NJDAHKKCOKB?.IPHNMIEDLEA?.JKECPNIAEIG != null)
			{
				return BADMHDJFNBB.NJDAHKKCOKB.IPHNMIEDLEA.JKECPNIAEIG;
			}
			return DMAIBPDOCDD.GOCAFCKIFMO.NNJCNLKGHFA;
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

	public CinemachineVirtualCamera BDBNOABOLEK => IJPEEJCNNAL;

	protected void DGCOFDNPJML(float MEEPBPJJGMN)
	{
		CinemachineFramingTransposer cinemachineFramingTransposer = PPAGDOHCAHF();
		if (cinemachineFramingTransposer != null)
		{
			cinemachineFramingTransposer.m_CameraDistance = MEEPBPJJGMN;
		}
	}

	public override void OONPKLNIDAK(global::HNKLHDJFJJL<KFCNEGEPMIK> FFFGAJGEOLP)
	{
		base.OONPKLNIDAK(FFFGAJGEOLP);
		if (MNCGEGOLCPO != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(MNCGEGOLCPO);
			MNCGEGOLCPO = null;
		}
		LPGDAGDGOJC.Clear();
	}

	public void HKNEPIEJNNK(KLEJAKJNEKA IMKMEEMFBJP)
	{
		if (!(null == IJPEEJCNNAL) && IMKMEEMFBJP.HKIAHPPIIPP && IJPEEJCNNAL.Follow == DMAIBPDOCDD.GOCAFCKIFMO.NNJCNLKGHFA)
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

	protected void GAOLAJPPONI()
	{
		if (DHEEFIAKEGC<AFGNNDAAHNF>("DzLastCameraData", out var DMLAAAJAFLL))
		{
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

	private EANDAENIPDI IDENHPMLGAF()
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xFF*/;
	}

	private void AFALLJJHPKF()
	{
		HKEFNFGOIBN.PFIEFKIAKAN(AKFBPHIKGDJ);
	}

	[Obsolete("废弃函数,会暴露fsm对象,调用无效")]
	protected new void POKNMPLHGLK(int EBIKBKEKOHI, global::MKDDICDOMJM<KFCNEGEPMIK> HDHFMFLADDJ)
	{
	}

	protected void MKPIHHGMKLH(GameObject BPNAMLNEDMJ)
	{
		HKEFNFGOIBN.EPGLPEMPNMK.MKPIHHGMKLH(BPNAMLNEDMJ);
	}

	public void MKDMNANKCAJ()
	{
		if ((bool)Camera.main)
		{
			Vector3 position = IJPEEJCNNAL.transform.position;
			Camera.main.transform.position = position;
		}
	}

	private GameObject MKJAGHBNNEC(string LPDEJPJJGNE, int JHELKODGFKH)
	{
		GameObject gameObject = HKEFNFGOIBN.EPGLPEMPNMK.MKJAGHBNNEC(LPDEJPJJGNE, JHELKODGFKH);
		uint num = LKPKEOCIFAI.FNDKCHDODEH.OBLELMBFKHK;
		gameObject.GetComponentInChildren<CinemachineVirtualCamera>().m_Lens.FarClipPlane = num;
		return gameObject;
	}

	protected void BNNGFBOANFK(float IMBDBDFDNLH)
	{
		CinemachineFramingTransposer cinemachineFramingTransposer = PPAGDOHCAHF();
		cinemachineFramingTransposer.m_XDamping = IMBDBDFDNLH;
		cinemachineFramingTransposer.m_YDamping = IMBDBDFDNLH;
		cinemachineFramingTransposer.m_ZDamping = IMBDBDFDNLH;
	}

	protected void POKNMPLHGLK(uint EBIKBKEKOHI, JOOKGNFBMDA HDHFMFLADDJ)
	{
		EPKGAGHEBFE.POKNMPLHGLK(EBIKBKEKOHI);
		if (!LPGDAGDGOJC.ContainsKey(EBIKBKEKOHI))
		{
			LPGDAGDGOJC.set_Item(EBIKBKEKOHI, HDHFMFLADDJ);
			return;
		}
		Dictionary<uint, JOOKGNFBMDA> lPGDAGDGOJC = LPGDAGDGOJC;
		lPGDAGDGOJC.set_Item(EBIKBKEKOHI, (JOOKGNFBMDA)Delegate.Combine(lPGDAGDGOJC.get_Item(EBIKBKEKOHI), HDHFMFLADDJ));
	}

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<KFCNEGEPMIK> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
		AFALLJJHPKF();
		CFKGNJFCCFB(MKJAGHBNNEC(NMJKDPDJAGJ, 0));
	}

	private void GEMNPCKGAIA(string LPDEJPJJGNE, int CCFNJIAIHMB)
	{
		HKEFNFGOIBN.EPGLPEMPNMK.GEMNPCKGAIA(LPDEJPJJGNE, CCFNJIAIHMB);
	}

	protected virtual void MBLPKENIAKM(Transform NMJPJJGPDDL)
	{
		if (!(NMJPJJGPDDL == null) && NMJPJJGPDDL.gameObject.activeInHierarchy)
		{
			if (NMJPJJGPDDL != null)
			{
				ICGIBJMKKJL.JDBICMFCDPD("SetVirtualCameraFollow followTrans=>" + NMJPJJGPDDL.name);
			}
			IJPEEJCNNAL.Follow = NMJPJJGPDDL;
			if (NEEEBMNANPD != NGNLMMBMMLF.CHNCPNGBJIK.DragCamera)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(1110027u, NMJPJJGPDDL);
			}
		}
	}

	public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<KFCNEGEPMIK> FFFGAJGEOLP, global::LKIEDBJHDOG<KFCNEGEPMIK> PPDCFMMNJGJ)
	{
		base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
		if (PPDCFMMNJGJ == null)
		{
			return;
		}
		if (IJPEEJCNNAL != null)
		{
			CinemachineFramingTransposer cinemachineFramingTransposer = PPAGDOHCAHF();
			AFGNNDAAHNF aFGNNDAAHNF = new AFGNNDAAHNF();
			if ((bool)IJPEEJCNNAL.Follow)
			{
				aFGNNDAAHNF.PONPHNKLBAG = IJPEEJCNNAL.Follow.position;
				aFGNNDAAHNF.BIJDNGKHKAP = IJPEEJCNNAL.Follow;
			}
			aFGNNDAAHNF.CBMMNJHIOLH = cinemachineFramingTransposer.m_CameraDistance;
			aFGNNDAAHNF.PFNMMNOCEDL = IJPEEJCNNAL.transform.position;
			aFGNNDAAHNF.AALPBEJJFCM = cinemachineFramingTransposer.m_XDamping;
			HPFGEDPNCAL.PKBKGFGNFBL("DzLastCameraData", aFGNNDAAHNF);
		}
		if (MNCGEGOLCPO != null)
		{
			MKPIHHGMKLH(MNCGEGOLCPO);
			MNCGEGOLCPO = null;
		}
		MBLPKENIAKM(null);
	}

	public void LBDLCCAFBDM(KLEJAKJNEKA IMKMEEMFBJP)
	{
	}

	protected void ODLLBBCPILD(Vector3 DIHNFFJHBCO)
	{
		IJPEEJCNNAL.transform.position = DIHNFFJHBCO;
	}

	protected void NIMAJCCANDJ(uint EBIKBKEKOHI, JOOKGNFBMDA HDHFMFLADDJ)
	{
		EPKGAGHEBFE.NIMAJCCANDJ(EBIKBKEKOHI);
		if (LPGDAGDGOJC.ContainsKey(EBIKBKEKOHI))
		{
			Dictionary<uint, JOOKGNFBMDA> lPGDAGDGOJC = LPGDAGDGOJC;
			lPGDAGDGOJC.set_Item(EBIKBKEKOHI, (JOOKGNFBMDA)Delegate.Remove(lPGDAGDGOJC.get_Item(EBIKBKEKOHI), HDHFMFLADDJ));
		}
	}

	public void OKGJPLHBPJC(KLEJAKJNEKA IMKMEEMFBJP)
	{
	}

	public override void FAGHHFMMNLH(global::HNKLHDJFJJL<KFCNEGEPMIK> FFFGAJGEOLP)
	{
		HKEFNFGOIBN = FFFGAJGEOLP.GIHKAGKCKEL.OEMBBCPEGBE;
		EPKGAGHEBFE = FFFGAJGEOLP.GIHKAGKCKEL;
		HPFGEDPNCAL = FFFGAJGEOLP;
		base.FAGHHFMMNLH(FFFGAJGEOLP);
		GEMNPCKGAIA(NMJKDPDJAGJ, 1);
	}

	private void CFKGNJFCCFB(GameObject BJNGHCLFJAL)
	{
		MNCGEGOLCPO = BJNGHCLFJAL;
		IJPEEJCNNAL = MNCGEGOLCPO.GetComponentInChildren<CinemachineVirtualCamera>();
		MNCGEGOLCPO.SetActive(value: true);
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

	protected void CBKKMGEBFPF<TData>(string LOFOELMBDBM, TData DMLAAAJAFLL)
	{
		HPFGEDPNCAL.PKBKGFGNFBL(LOFOELMBDBM, DMLAAAJAFLL);
	}

	protected void JFLBMIDKDDD()
	{
		Camera camera = DMAIBPDOCDD.GOCAFCKIFMO.BABHLDFLEFC;
		if ((bool)Camera.main)
		{
			Transform transform = camera.transform;
			IJPEEJCNNAL.transform.SetPositionAndRotation(transform.position, transform.rotation);
			IJPEEJCNNAL.m_Lens.FieldOfView = NKKIJGDCLGA.NKAPEHMHMDB.fieldOfView;
			IJPEEJCNNAL.gameObject.SetActive(value: true);
		}
	}

	[Obsolete("废弃函数,会暴露fsm对象,调用无效")]
	protected new void HGJBCKELKPO(int EBIKBKEKOHI, global::MKDDICDOMJM<KFCNEGEPMIK> HDHFMFLADDJ)
	{
	}

	protected void OBOONDNMPED<TState>(object LCHDHKPOFMB = null, bool MAMDJECMAAF = true) where TState : KNGJJKOEDGO
	{
		EPKGAGHEBFE.PHKGKIJGNIA<TState>(LCHDHKPOFMB, MAMDJECMAAF);
		TState sender = HPFGEDPNCAL.JJJALFFELEN<TState>();
		Singleton<MessageSystemEx>.Instance.SendMessage(1110001u, sender);
	}
}
