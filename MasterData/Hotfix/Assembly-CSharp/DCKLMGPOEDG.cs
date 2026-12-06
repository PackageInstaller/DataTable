using System;
using CommonFrameWork;
using UnityEngine;

public abstract class DCKLMGPOEDG
{
	private enum JIJKCKPDFEK
	{
		kNone,
		kRole,
		kPosition
	}

	private const string DNNDCMAJKNA = "IKTargetRoot";

	protected JFJBHMNCMHP DCONOFIJECJ;

	private Transform GIPCHBLHKMM;

	public static Vector3 BBADOHEPMDO = new Vector3(0f, 1f, 0f);

	private EIHDBNODNHE NCMBBBNHGMC;

	private GLPOLCCJPLN FPHFPIIKCLB;

	private FOLIEOFGDCF HIOEDLOGCKC;

	private Vector3 OEHGKJLKPKN;

	protected Transform KMBDIALLCAC;

	private JIJKCKPDFEK EMCGCLOENMI;

	private Vector3 MJEJFCAHIMB;

	private float HGBCIOEINLP;

	public float MPMLHCNHOGE = 720f;

	private EIHDBNODNHE MOJCIOMLIOJ;

	private float MIBBDNIJFHK;

	private float EPBBKHGKBJI;

	private float NAGCKGAAMNO;

	protected AnimConfig KHEOJPKDDPJ;

	protected bool NGMPGOOPPBF => DCONOFIJECJ?.AFFJPPPMDLD ?? false;

	public bool DOPNDNCHIAB
	{
		get
		{
			if (DCONOFIJECJ != null)
			{
				return DCONOFIJECJ.DOPNDNCHIAB;
			}
			return false;
		}
		set
		{
			if (DCONOFIJECJ != null)
			{
				DCONOFIJECJ.DOPNDNCHIAB = value;
			}
		}
	}

	protected abstract string ILLBNIMAJIA { get; }

	public Transform KKGEHCPMFDC
	{
		get
		{
			return DCONOFIJECJ?.KKGEHCPMFDC;
		}
		set
		{
			if (NGMPGOOPPBF)
			{
				DCONOFIJECJ.KKGEHCPMFDC = value;
			}
		}
	}

	protected float KEGGDENOAGC
	{
		get
		{
			return DCONOFIJECJ?.KEGGDENOAGC ?? 0f;
		}
		set
		{
			if (NGMPGOOPPBF)
			{
				DCONOFIJECJ.KEGGDENOAGC = value;
			}
		}
	}

	public float PKELDFLBJKL => KEGGDENOAGC;

	public float BDNNBDCCHAJ
	{
		get
		{
			if (NCMBBBNHGMC != null)
			{
				return NCMBBBNHGMC.BHPNAHLMIHE;
			}
			return KEGGDENOAGC;
		}
	}

	public Vector3 JCHFCHLMOFL
	{
		get
		{
			if (!(KKGEHCPMFDC == null))
			{
				return KKGEHCPMFDC.position;
			}
			return Vector3.zero;
		}
	}

	public Vector3 HJFMEKNFHOF()
	{
		if (KMBDIALLCAC == null)
		{
			return Vector3.zero;
		}
		return KMBDIALLCAC.transform.position;
	}

	public void JAGENCAIHDA(float MKLGCENPBKL = 0.25f)
	{
		if (NGMPGOOPPBF)
		{
			EMEENNIJGAH(JIJKCKPDFEK.kNone);
			if (MKLGCENPBKL > 0f && KKGEHCPMFDC != null)
			{
				JLDODGDMNFG(0f, KOIOGLNOFPH: false, MKLGCENPBKL);
			}
			else
			{
				FMIFFBLGHPL(0f);
			}
			FPHFPIIKCLB = null;
			MIBBDNIJFHK = AJOOKCLJMAP.FEPGEJACMBK(MIBBDNIJFHK);
			MOJCIOMLIOJ = new EIHDBNODNHE(MIBBDNIJFHK, 0f, MKLGCENPBKL);
		}
	}

	private void EMEENNIJGAH(JIJKCKPDFEK PAPJDGEPNMB)
	{
		EMCGCLOENMI = PAPJDGEPNMB;
		switch (EMCGCLOENMI)
		{
		case JIJKCKPDFEK.kNone:
			HIOEDLOGCKC = null;
			break;
		case JIJKCKPDFEK.kPosition:
			HIOEDLOGCKC = null;
			MJEJFCAHIMB = KMBDIALLCAC.position;
			HGBCIOEINLP = KMBDIALLCAC.transform.rotation.eulerAngles.y;
			if (KKGEHCPMFDC != null)
			{
				Vector3 aCCPPFCJFKG = KKGEHCPMFDC.position - KMBDIALLCAC.position;
				MIBBDNIJFHK = MHBBPBNNDHF(aCCPPFCJFKG);
			}
			break;
		case JIJKCKPDFEK.kRole:
			break;
		}
	}

	public void JAEFFHNAMFF(Vector3 IMBDBDFDNLH, bool KOIOGLNOFPH, float MKLGCENPBKL, AnimationCurve PGOKBCDFBNF)
	{
		if (!NGMPGOOPPBF)
		{
			return;
		}
		if (KKGEHCPMFDC == null)
		{
			PACHCJMNGDC(IMBDBDFDNLH);
			return;
		}
		EMEENNIJGAH(JIJKCKPDFEK.kPosition);
		OEHGKJLKPKN = IMBDBDFDNLH + BBADOHEPMDO;
		if (KOIOGLNOFPH || FPHFPIIKCLB == null || Vector3.Distance(FPHFPIIKCLB.BHPNAHLMIHE, OEHGKJLKPKN) > 0.1f || FPHFPIIKCLB.MKLGCENPBKL - FPHFPIIKCLB.GFALIFMFPKC > MKLGCENPBKL)
		{
			FPHFPIIKCLB = new GLPOLCCJPLN(KKGEHCPMFDC.position, OEHGKJLKPKN, MKLGCENPBKL, PGOKBCDFBNF);
		}
	}

	public void AAOMNENONNM()
	{
		if (DCONOFIJECJ != null)
		{
			DCONOFIJECJ.AAOMNENONNM();
		}
	}

	public void JLDODGDMNFG(float IMBDBDFDNLH, bool KOIOGLNOFPH = false, float MKLGCENPBKL = 0.25f, DLKCFCPAFPC PAPJDGEPNMB = DLKCFCPAFPC.linear)
	{
		if (NGMPGOOPPBF && (KOIOGLNOFPH || NCMBBBNHGMC == null || !Mathf.Approximately(NCMBBBNHGMC.BHPNAHLMIHE, IMBDBDFDNLH) || NCMBBBNHGMC.MKLGCENPBKL - NCMBBBNHGMC.GFALIFMFPKC > MKLGCENPBKL))
		{
			NCMBBBNHGMC = new EIHDBNODNHE(KEGGDENOAGC, Mathf.Clamp01(IMBDBDFDNLH), MKLGCENPBKL, PAPJDGEPNMB);
		}
	}

	private void AFLBANNKFGA(Vector3 HIBJHKBGELE)
	{
		Vector3 bHPNAHLMIHE = HIBJHKBGELE - KMBDIALLCAC.position;
		if (Mathf.Abs(Mathf.Abs(GLOHNDDICHG.OEOEOIIONHD(KMBDIALLCAC.forward, bHPNAHLMIHE)) % 180f) < 0.1f)
		{
			Vector3 vector = Vector3.Cross(Vector3.up, bHPNAHLMIHE.normalized);
			if (vector.sqrMagnitude < 0.001f)
			{
				vector = KMBDIALLCAC.right;
			}
			HIBJHKBGELE += vector * 0.05f;
		}
		Vector3 aCCPPFCJFKG = HIBJHKBGELE - KMBDIALLCAC.position;
		float num = MHBBPBNNDHF(aCCPPFCJFKG);
		aCCPPFCJFKG.y = 0f;
		EPBBKHGKBJI = Mathf.Max(aCCPPFCJFKG.magnitude, KHEOJPKDDPJ.IkMinDistance);
		NAGCKGAAMNO = HIBJHKBGELE.y;
		if (KHEOJPKDDPJ.IKRotateAngleLimit >= 180f)
		{
			MIBBDNIJFHK = AJOOKCLJMAP.FEPGEJACMBK(MIBBDNIJFHK);
			if (num - MIBBDNIJFHK > 180f)
			{
				num -= 360f;
			}
			else if (MIBBDNIJFHK - num > 180f)
			{
				num += 360f;
			}
		}
		MOJCIOMLIOJ = new EIHDBNODNHE(MIBBDNIJFHK, num, Mathf.Abs(MIBBDNIJFHK - num) / MPMLHCNHOGE);
		KKGEHCPMFDC = GIPCHBLHKMM;
	}

	public void BGEOHDGJPOC()
	{
		FMIFFBLGHPL(0f);
		NCMBBBNHGMC = null;
		FPHFPIIKCLB = null;
		MOJCIOMLIOJ = null;
		EMCGCLOENMI = JIJKCKPDFEK.kNone;
		if (GIPCHBLHKMM != null)
		{
			if (Application.isPlaying)
			{
				UnityEngine.Object.Destroy(GIPCHBLHKMM.gameObject);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(GIPCHBLHKMM.gameObject);
			}
			GIPCHBLHKMM = null;
		}
	}

	public bool PACHCJMNGDC(Vector3 MJKKFAGFKPA)
	{
		if (NGMPGOOPPBF)
		{
			EMEENNIJGAH(JIJKCKPDFEK.kPosition);
			OEHGKJLKPKN = MJKKFAGFKPA + BBADOHEPMDO;
			AFLBANNKFGA(OEHGKJLKPKN);
			FPHFPIIKCLB = null;
			return true;
		}
		return NGMPGOOPPBF;
	}

	public bool INJINGJJNCD(out Vector3 KJHBGFCCFCE)
	{
		if (!DOPNDNCHIAB || !NGMPGOOPPBF || KKGEHCPMFDC == null || KMBDIALLCAC == null)
		{
			KJHBGFCCFCE = Vector3.forward;
			return false;
		}
		KJHBGFCCFCE = KKGEHCPMFDC.position - KMBDIALLCAC.position;
		return true;
	}

	public void FMIFFBLGHPL(float IMBDBDFDNLH)
	{
		if (NGMPGOOPPBF)
		{
			KEGGDENOAGC = Mathf.Clamp01(IMBDBDFDNLH);
			NCMBBBNHGMC = null;
		}
	}

	public void OFEOOINBPKE()
	{
		if (!(GIPCHBLHKMM == null) && !(KMBDIALLCAC == null))
		{
			switch (EMCGCLOENMI)
			{
			case JIJKCKPDFEK.kNone:
				MIBBDNIJFHK = 0f;
				GIPCHBLHKMM.position = KMBDIALLCAC.position + KMBDIALLCAC.forward.normalized * KHEOJPKDDPJ.IkMinDistance;
				return;
			case JIJKCKPDFEK.kPosition:
				GIPCHBLHKMM.position = OEHGKJLKPKN;
				MJEJFCAHIMB = KMBDIALLCAC.position;
				HGBCIOEINLP = KMBDIALLCAC.transform.rotation.eulerAngles.y;
				break;
			case JIJKCKPDFEK.kRole:
				GIPCHBLHKMM.position = HIOEDLOGCKC.JILALONNJLE.HFGLPCNFDFP().position;
				break;
			}
			Vector3 position = GIPCHBLHKMM.position;
			Vector3 aCCPPFCJFKG = position - KMBDIALLCAC.position;
			float mIBBDNIJFHK = MHBBPBNNDHF(aCCPPFCJFKG);
			aCCPPFCJFKG.y = 0f;
			EPBBKHGKBJI = Mathf.Max(aCCPPFCJFKG.magnitude, KHEOJPKDDPJ.IkMinDistance);
			NAGCKGAAMNO = position.y;
			MIBBDNIJFHK = mIBBDNIJFHK;
			Vector3 vector = GLOHNDDICHG.MPIPBNPMLEF(KMBDIALLCAC.forward, MIBBDNIJFHK);
			vector.y = 0f;
			vector = KMBDIALLCAC.position + vector.normalized * EPBBKHGKBJI;
			vector.y = NAGCKGAAMNO;
			GIPCHBLHKMM.position = vector;
			KKGEHCPMFDC = GIPCHBLHKMM;
		}
	}

	public void MJBADALCAGF()
	{
		KKGEHCPMFDC = null;
	}

	public bool PACHCJMNGDC(HBLOAPNMMHD IEELGIJIDAL)
	{
		if (NGMPGOOPPBF)
		{
			if (IEELGIJIDAL.NLCEOGLCJCH == KJJGJOKJEMG.eRole)
			{
				EMEENNIJGAH(JIJKCKPDFEK.kRole);
				AFLBANNKFGA(((HCMEGELGGDA)(HIOEDLOGCKC = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.EPNMLFLMPJF(IEELGIJIDAL.GPNEDNDNELJ))).JEMOHMDKCNI.HFGLPCNFDFP().position);
			}
			else if (IEELGIJIDAL.NLCEOGLCJCH == KJJGJOKJEMG.eBodyPart)
			{
				EMEENNIJGAH(JIJKCKPDFEK.kPosition);
				AFLBANNKFGA(OEHGKJLKPKN = (Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI.FCEHIPINJJN(IEELGIJIDAL.GPNEDNDNELJ).AEMIODFJKKJ as BOJFGPGNBNC).HFGLPCNFDFP().position);
			}
			else
			{
				EMEENNIJGAH(JIJKCKPDFEK.kPosition);
				NCNLJOAEJGK nCNLJOAEJGK = IEELGIJIDAL.MIBCJKCDMDG();
				OEHGKJLKPKN = nCNLJOAEJGK.DNDDFBCEICN + BBADOHEPMDO;
				AFLBANNKFGA(OEHGKJLKPKN);
			}
			FPHFPIIKCLB = null;
		}
		return NGMPGOOPPBF;
	}

	public static Vector3 ADKDNDGBOHI(Vector3 LODNPOHKHNM, Vector3 OIFOGJLEPCO, float DHGMFPJDFNG)
	{
		Vector3 vector = Quaternion.AngleAxis(DHGMFPJDFNG, Vector3.up) * OIFOGJLEPCO;
		vector.Normalize();
		return LODNPOHKHNM + vector;
	}

	public DCKLMGPOEDG(Transform FPGEFLMBLHH, AnimConfig KJLDMPIDMEC)
	{
		KMBDIALLCAC = FPGEFLMBLHH;
		KHEOJPKDDPJ = KJLDMPIDMEC;
		GameObject gameObject = new GameObject(FPGEFLMBLHH.name + ILLBNIMAJIA);
		if (Singleton<OGNDAJIEOHA>.Instance?.IMGJCKONECM?.DKOAFMOOAJI?.KPJIBHDAFEJ != null)
		{
			gameObject.transform.SetParent(Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI.KPJIBHDAFEJ);
		}
		GIPCHBLHKMM = gameObject.transform;
	}

	public void JAEFFHNAMFF(Vector3 IMBDBDFDNLH, bool KOIOGLNOFPH = false, float MKLGCENPBKL = 0.25f, DLKCFCPAFPC PAPJDGEPNMB = DLKCFCPAFPC.linear)
	{
		if (!NGMPGOOPPBF)
		{
			return;
		}
		if (KKGEHCPMFDC == null)
		{
			PACHCJMNGDC(IMBDBDFDNLH);
			return;
		}
		EMEENNIJGAH(JIJKCKPDFEK.kPosition);
		OEHGKJLKPKN = IMBDBDFDNLH + BBADOHEPMDO;
		if (KOIOGLNOFPH || FPHFPIIKCLB == null || Vector3.Distance(FPHFPIIKCLB.BHPNAHLMIHE, OEHGKJLKPKN) > 0.1f || FPHFPIIKCLB.MKLGCENPBKL - FPHFPIIKCLB.GFALIFMFPKC > MKLGCENPBKL)
		{
			FPHFPIIKCLB = new GLPOLCCJPLN(KKGEHCPMFDC.position, OEHGKJLKPKN, MKLGCENPBKL, PAPJDGEPNMB);
		}
	}

	protected virtual float MHBBPBNNDHF(Vector3 ACCPPFCJFKG)
	{
		return Mathf.Clamp(GLOHNDDICHG.OEOEOIIONHD(KMBDIALLCAC.forward, ACCPPFCJFKG), 0f - KHEOJPKDDPJ.IKRotateAngleLimit, KHEOJPKDDPJ.IKRotateAngleLimit);
	}

	public float NCLLHAKOHGJ()
	{
		if (KKGEHCPMFDC == null)
		{
			return 0f;
		}
		Vector3 aCCPPFCJFKG = KKGEHCPMFDC.position - KMBDIALLCAC.position;
		return MHBBPBNNDHF(aCCPPFCJFKG);
	}

	public bool PACHCJMNGDC(FOLIEOFGDCF IOJPEFJHEJM)
	{
		if (NGMPGOOPPBF)
		{
			EMEENNIJGAH(JIJKCKPDFEK.kRole);
			HIOEDLOGCKC = IOJPEFJHEJM;
			AFLBANNKFGA(IOJPEFJHEJM.JILALONNJLE.HFGLPCNFDFP().position);
			FPHFPIIKCLB = null;
			return true;
		}
		return NGMPGOOPPBF;
	}

	public void Update(float PBJNMIALFIJ)
	{
		if (NCMBBBNHGMC != null)
		{
			NCMBBBNHGMC.Update(PBJNMIALFIJ);
			KEGGDENOAGC = NCMBBBNHGMC.IMBDBDFDNLH;
			if (NCMBBBNHGMC.OGLKPEKPCIA)
			{
				NCMBBBNHGMC = null;
			}
		}
		if (FPHFPIIKCLB != null)
		{
			FPHFPIIKCLB.Update(PBJNMIALFIJ);
			AFLBANNKFGA(FPHFPIIKCLB.IMBDBDFDNLH);
			if (FPHFPIIKCLB.OGLKPEKPCIA)
			{
				FPHFPIIKCLB = null;
			}
		}
		else if (EMCGCLOENMI == JIJKCKPDFEK.kRole)
		{
			if (HIOEDLOGCKC != null)
			{
				if (!HIOEDLOGCKC.LADOMFNPHAO)
				{
					AFLBANNKFGA(HIOEDLOGCKC.JILALONNJLE.HFGLPCNFDFP().position);
				}
				else
				{
					Vector3 vector = default;
					vector = ((HIOEDLOGCKC.JILALONNJLE == null || !(HIOEDLOGCKC.JILALONNJLE.JLJJLHALGAD != null)) ? (HIOEDLOGCKC.BHHDFGNPJGE.DNDDFBCEICN + BBADOHEPMDO) : HIOEDLOGCKC.JILALONNJLE.HFGLPCNFDFP().position);
					EMEENNIJGAH(JIJKCKPDFEK.kPosition);
					OEHGKJLKPKN = vector;
					AFLBANNKFGA(OEHGKJLKPKN);
					HIOEDLOGCKC = null;
				}
			}
		}
		else if (EMCGCLOENMI == JIJKCKPDFEK.kPosition && (Vector3.Distance(KMBDIALLCAC.position, MJEJFCAHIMB) > 0.1f || Math.Abs(HGBCIOEINLP - KMBDIALLCAC.transform.rotation.eulerAngles.y) > 5f))
		{
			AFLBANNKFGA(OEHGKJLKPKN);
			HGBCIOEINLP = KMBDIALLCAC.transform.rotation.eulerAngles.y;
			MJEJFCAHIMB = KMBDIALLCAC.position;
		}
		if (MOJCIOMLIOJ != null)
		{
			MOJCIOMLIOJ.Update(PBJNMIALFIJ);
			MIBBDNIJFHK = MOJCIOMLIOJ.IMBDBDFDNLH;
			if (MOJCIOMLIOJ.OGLKPEKPCIA)
			{
				MOJCIOMLIOJ = null;
			}
			Vector3 vector2 = GLOHNDDICHG.MPIPBNPMLEF(KMBDIALLCAC.forward, MIBBDNIJFHK);
			vector2.y = 0f;
			vector2 = KMBDIALLCAC.position + vector2.normalized * EPBBKHGKBJI;
			vector2.y = NAGCKGAAMNO;
			GIPCHBLHKMM.position = vector2;
		}
	}
}
