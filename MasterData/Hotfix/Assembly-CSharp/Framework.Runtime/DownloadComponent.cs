using System.Collections.Generic;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

namespace Framework.Runtime;

[DisallowMultipleComponent]
public sealed class DownloadComponent : MonoBehaviour
{
	private const int KCAHNMKFCNG = 0;

	private const int GOMLPCLGDHF = 1048576;

	private KPJIMPGAOJE BMOBHPJICCK;

	[SerializeField]
	private Transform m_InstanceRoot;

	[SerializeField]
	private string m_DownloadAgentHelperTypeName = "Framework.Runtime.UnityWebRequestDownloadAgentHelper";

	[SerializeField]
	private DownloadAgentHelperBase m_CustomDownloadAgentHelper;

	[SerializeField]
	private int m_DownloadAgentHelperCount = 3;

	[SerializeField]
	private float m_Timeout = 30f;

	[SerializeField]
	private int m_FlushSize = 1048576;

	public bool FPHPIGPBFAB
	{
		get
		{
			return BMOBHPJICCK.FPHPIGPBFAB;
		}
		set
		{
			BMOBHPJICCK.FPHPIGPBFAB = value;
		}
	}

	public int CCHACPDJAHA => BMOBHPJICCK.CCHACPDJAHA;

	public int NEBELKGMPEN => BMOBHPJICCK.NEBELKGMPEN;

	public int CNJBKOHPDLE => BMOBHPJICCK.CNJBKOHPDLE;

	public int EDJCOFCECBL => BMOBHPJICCK.EDJCOFCECBL;

	public float EGGNJHAPOBA
	{
		get
		{
			return BMOBHPJICCK.EGGNJHAPOBA;
		}
		set
		{
			BMOBHPJICCK.EGGNJHAPOBA = (m_Timeout = value);
		}
	}

	public int GDBOIIBNCHN
	{
		get
		{
			return BMOBHPJICCK.GDBOIIBNCHN;
		}
		set
		{
			BMOBHPJICCK.GDBOIIBNCHN = (m_FlushSize = value);
		}
	}

	public float BLNIDDBNDBF => BMOBHPJICCK.BLNIDDBNDBF;

	public int HEBJNMCDOEL()
	{
		return BMOBHPJICCK.HEBJNMCDOEL();
	}

	public int JNPPBAGDHKA(string GIEGOFCNHIO, string BACMMHGFDBC, string LCHEENAAGGA)
	{
		return JNPPBAGDHKA(GIEGOFCNHIO, BACMMHGFDBC, LCHEENAAGGA, 0, null);
	}

	private void BGCEKDFOBAG(object KLEKEKBHFIK, KKLHGHOHIFL ILCDDLDDHCM)
	{
	}

	public void FBMKMBOPCIP(List<AEMBFNBBPAN> JNPKKNPHAOK)
	{
		BMOBHPJICCK.FBMKMBOPCIP(JNPKKNPHAOK);
	}

	public AEMBFNBBPAN[] NPCONIBCHJN(string LCHEENAAGGA)
	{
		return BMOBHPJICCK.NPCONIBCHJN(LCHEENAAGGA);
	}

	public AEMBFNBBPAN[] FBMKMBOPCIP()
	{
		return BMOBHPJICCK.FBMKMBOPCIP();
	}

	public int PMFKAGHFOLJ(string LCHEENAAGGA)
	{
		return BMOBHPJICCK.PMFKAGHFOLJ(LCHEENAAGGA);
	}

	private void GBINPMJENAF(object KLEKEKBHFIK, CMJHCBNFFAF ILCDDLDDHCM)
	{
	}

	public int JNPPBAGDHKA(string GIEGOFCNHIO, string BACMMHGFDBC, string LCHEENAAGGA, int OFEAMDIDEMG)
	{
		return JNPPBAGDHKA(GIEGOFCNHIO, BACMMHGFDBC, LCHEENAAGGA, OFEAMDIDEMG, null);
	}

	public bool DAFGLBMLMBJ(int NGKNEEBMAAD)
	{
		return BMOBHPJICCK.DAFGLBMLMBJ(NGKNEEBMAAD);
	}

	private void EJHPCMNFLJG(object KLEKEKBHFIK, ADFCBOHJHDB ILCDDLDDHCM)
	{
	}

	public int JNPPBAGDHKA(string GIEGOFCNHIO, string BACMMHGFDBC, int OFEAMDIDEMG)
	{
		return JNPPBAGDHKA(GIEGOFCNHIO, BACMMHGFDBC, null, OFEAMDIDEMG, null);
	}

	private void DFDOGJCFEDB(object KLEKEKBHFIK, OKFFFBBGEJI ILCDDLDDHCM)
	{
	}

	public void Awake()
	{
		BMOBHPJICCK = Singleton<ILGCDGNEIGJ>.Instance;
		if (BMOBHPJICCK == null)
		{
			LoggerHelper.Error("Download manager is invalid.");
			return;
		}
		BMOBHPJICCK.HACEEOIOGIE += JFLNIGLHHGO;
		BMOBHPJICCK.JLJIONOJOGA += DFDOGJCFEDB;
		BMOBHPJICCK.NNJJDFBCCEI += BGCEKDFOBAG;
		BMOBHPJICCK.CNIJGMKKHJH += EJHPCMNFLJG;
		BMOBHPJICCK.DNMJDHLJMCL += GBINPMJENAF;
		BMOBHPJICCK.GDBOIIBNCHN = m_FlushSize;
		BMOBHPJICCK.EGGNJHAPOBA = m_Timeout;
	}

	private void ANKIIFHCDOD(int JFDBEBMJNEE)
	{
		DownloadAgentHelperBase component = new GameObject($"Download Agent Helper - {JFDBEBMJNEE}", typeof(UnityWebRequestDownloadAgentHelper)).GetComponent<UnityWebRequestDownloadAgentHelper>();
		if (component == null)
		{
			LoggerHelper.Error("Can not create download agent helper.");
			return;
		}
		Transform transform = component.transform;
		transform.SetParent(m_InstanceRoot);
		transform.localScale = Vector3.one;
		BMOBHPJICCK.ANKIIFHCDOD(component);
	}

	public AEMBFNBBPAN EBHEINDKDOK(int NGKNEEBMAAD)
	{
		return BMOBHPJICCK.EBHEINDKDOK(NGKNEEBMAAD);
	}

	private void JFLNIGLHHGO(object KLEKEKBHFIK, CDJHLGGEBIP ILCDDLDDHCM)
	{
	}

	public int JNPPBAGDHKA(string GIEGOFCNHIO, string BACMMHGFDBC, string LCHEENAAGGA, object LCHDHKPOFMB)
	{
		return JNPPBAGDHKA(GIEGOFCNHIO, BACMMHGFDBC, LCHEENAAGGA, 0, LCHDHKPOFMB);
	}

	public int JNPPBAGDHKA(string GIEGOFCNHIO, string BACMMHGFDBC, string LCHEENAAGGA, int OFEAMDIDEMG, object LCHDHKPOFMB)
	{
		return BMOBHPJICCK.JNPPBAGDHKA(GIEGOFCNHIO, BACMMHGFDBC, LCHEENAAGGA, OFEAMDIDEMG, LCHDHKPOFMB);
	}

	public int JNPPBAGDHKA(string GIEGOFCNHIO, string BACMMHGFDBC)
	{
		return JNPPBAGDHKA(GIEGOFCNHIO, BACMMHGFDBC, null, 0, null);
	}

	private void Start()
	{
		if (m_InstanceRoot == null)
		{
			m_InstanceRoot = new GameObject("Download Agent Instances").transform;
			m_InstanceRoot.SetParent(gameObject.transform);
			m_InstanceRoot.localScale = Vector3.one;
		}
		for (int i = 0; i < m_DownloadAgentHelperCount; i++)
		{
			ANKIIFHCDOD(i);
		}
	}

	public int JNPPBAGDHKA(string GIEGOFCNHIO, string BACMMHGFDBC, int OFEAMDIDEMG, object LCHDHKPOFMB)
	{
		return JNPPBAGDHKA(GIEGOFCNHIO, BACMMHGFDBC, null, OFEAMDIDEMG, LCHDHKPOFMB);
	}

	public int JNPPBAGDHKA(string GIEGOFCNHIO, string BACMMHGFDBC, object LCHDHKPOFMB)
	{
		return JNPPBAGDHKA(GIEGOFCNHIO, BACMMHGFDBC, null, 0, LCHDHKPOFMB);
	}

	public void NPCONIBCHJN(string LCHEENAAGGA, List<AEMBFNBBPAN> JNPKKNPHAOK)
	{
		BMOBHPJICCK.NPCONIBCHJN(LCHEENAAGGA, JNPKKNPHAOK);
	}
}
