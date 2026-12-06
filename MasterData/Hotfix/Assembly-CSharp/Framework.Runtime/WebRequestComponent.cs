using System.Collections.Generic;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

namespace Framework.Runtime;

[DisallowMultipleComponent]
public sealed class WebRequestComponent : MonoBehaviour
{
	private const int KCAHNMKFCNG = 0;

	private ACBEAAFHCDL COOIDHNLILD;

	[SerializeField]
	private Transform m_InstanceRoot;

	[SerializeField]
	private string m_WebRequestAgentHelperTypeName = "Framework.Runtime.UnityWebRequestAgentHelper";

	[SerializeField]
	private WebRequestAgentHelperBase m_CustomWebRequestAgentHelper;

	[SerializeField]
	private int m_WebRequestAgentHelperCount = 1;

	[SerializeField]
	private float m_Timeout = 30f;

	public int CCHACPDJAHA => COOIDHNLILD.CCHACPDJAHA;

	public int NEBELKGMPEN => COOIDHNLILD.NEBELKGMPEN;

	public int CNJBKOHPDLE => COOIDHNLILD.CNJBKOHPDLE;

	public int EDJCOFCECBL => COOIDHNLILD.EDJCOFCECBL;

	public float EGGNJHAPOBA
	{
		get
		{
			return COOIDHNLILD.EGGNJHAPOBA;
		}
		set
		{
			COOIDHNLILD.EGGNJHAPOBA = (m_Timeout = value);
		}
	}

	public void DKKJPLMHLNJ(string LCHEENAAGGA, List<AEMBFNBBPAN> JNPKKNPHAOK)
	{
		COOIDHNLILD.DKKJPLMHLNJ(LCHEENAAGGA, JNPKKNPHAOK);
	}

	public AEMBFNBBPAN[] DKKJPLMHLNJ()
	{
		return COOIDHNLILD.DKKJPLMHLNJ();
	}

	public int MNANNKNEGLP(string JMOINLNKJOK, string LCHEENAAGGA, int OFEAMDIDEMG)
	{
		return MNANNKNEGLP(JMOINLNKJOK, null, null, LCHEENAAGGA, OFEAMDIDEMG, null);
	}

	public int MNANNKNEGLP(string JMOINLNKJOK, object LCHDHKPOFMB)
	{
		return MNANNKNEGLP(JMOINLNKJOK, null, null, null, 0, LCHDHKPOFMB);
	}

	public AEMBFNBBPAN[] OCKNJOPOKGD(string LCHEENAAGGA)
	{
		return COOIDHNLILD.OCKNJOPOKGD(LCHEENAAGGA);
	}

	private int MNANNKNEGLP(string JMOINLNKJOK, byte[] MMJFFFDOFFC, WWWForm EAFHFOIAGCH, string LCHEENAAGGA, int OFEAMDIDEMG, object LCHDHKPOFMB)
	{
		return COOIDHNLILD.MNANNKNEGLP(JMOINLNKJOK, MMJFFFDOFFC, LCHEENAAGGA, OFEAMDIDEMG, FKLEMFKFEJO.CPHAJOBJLKL(EAFHFOIAGCH, LCHDHKPOFMB));
	}

	public int MNANNKNEGLP(string JMOINLNKJOK, WWWForm EAFHFOIAGCH, int OFEAMDIDEMG, object LCHDHKPOFMB)
	{
		return MNANNKNEGLP(JMOINLNKJOK, null, EAFHFOIAGCH, null, OFEAMDIDEMG, LCHDHKPOFMB);
	}

	public int MNANNKNEGLP(string JMOINLNKJOK, int OFEAMDIDEMG, object LCHDHKPOFMB)
	{
		return MNANNKNEGLP(JMOINLNKJOK, null, null, null, OFEAMDIDEMG, LCHDHKPOFMB);
	}

	public void Awake()
	{
		COOIDHNLILD = Singleton<MNNJGFGPHPK>.Instance;
		if (COOIDHNLILD == null)
		{
			LoggerHelper.Error("Web request manager is invalid.");
			return;
		}
		COOIDHNLILD.EGGNJHAPOBA = m_Timeout;
		COOIDHNLILD.ICMHIIHNHBM += FIBODGDLPFK;
		COOIDHNLILD.BIIAAFGOPAA += LCKEKBJILGF;
		COOIDHNLILD.DNIDCIOMFAL += JFKFHICJGMF;
	}

	public int MNANNKNEGLP(string JMOINLNKJOK, WWWForm EAFHFOIAGCH, string LCHEENAAGGA)
	{
		return MNANNKNEGLP(JMOINLNKJOK, null, EAFHFOIAGCH, LCHEENAAGGA, 0, null);
	}

	public int MNANNKNEGLP(string JMOINLNKJOK, byte[] MMJFFFDOFFC, string LCHEENAAGGA, int OFEAMDIDEMG)
	{
		return MNANNKNEGLP(JMOINLNKJOK, MMJFFFDOFFC, null, LCHEENAAGGA, OFEAMDIDEMG, null);
	}

	public int MNANNKNEGLP(string JMOINLNKJOK)
	{
		return MNANNKNEGLP(JMOINLNKJOK, null, null, null, 0, null);
	}

	public int MNANNKNEGLP(string JMOINLNKJOK, WWWForm EAFHFOIAGCH, string LCHEENAAGGA, int OFEAMDIDEMG)
	{
		return MNANNKNEGLP(JMOINLNKJOK, null, EAFHFOIAGCH, LCHEENAAGGA, OFEAMDIDEMG, null);
	}

	private void JFKFHICJGMF(object KLEKEKBHFIK, EGHPGMEADBO ILCDDLDDHCM)
	{
	}

	public int MBBGGOCEFCB()
	{
		return COOIDHNLILD.MBBGGOCEFCB();
	}

	public AEMBFNBBPAN JGJBLKEFAMK(int NGKNEEBMAAD)
	{
		return COOIDHNLILD.JGJBLKEFAMK(NGKNEEBMAAD);
	}

	public int MNANNKNEGLP(string JMOINLNKJOK, string LCHEENAAGGA, int OFEAMDIDEMG, object LCHDHKPOFMB)
	{
		return MNANNKNEGLP(JMOINLNKJOK, null, null, LCHEENAAGGA, OFEAMDIDEMG, LCHDHKPOFMB);
	}

	public int MNANNKNEGLP(string JMOINLNKJOK, WWWForm EAFHFOIAGCH, string LCHEENAAGGA, object LCHDHKPOFMB)
	{
		return MNANNKNEGLP(JMOINLNKJOK, null, EAFHFOIAGCH, LCHEENAAGGA, 0, LCHDHKPOFMB);
	}

	public int MFNEDKBNKAC(string LCHEENAAGGA)
	{
		return COOIDHNLILD.MFNEDKBNKAC(LCHEENAAGGA);
	}

	public int MNANNKNEGLP(string JMOINLNKJOK, byte[] MMJFFFDOFFC, string LCHEENAAGGA, object LCHDHKPOFMB)
	{
		return MNANNKNEGLP(JMOINLNKJOK, MMJFFFDOFFC, null, LCHEENAAGGA, 0, LCHDHKPOFMB);
	}

	public int MNANNKNEGLP(string JMOINLNKJOK, WWWForm EAFHFOIAGCH, object LCHDHKPOFMB)
	{
		return MNANNKNEGLP(JMOINLNKJOK, null, EAFHFOIAGCH, null, 0, LCHDHKPOFMB);
	}

	public int MNANNKNEGLP(string JMOINLNKJOK, byte[] MMJFFFDOFFC, string LCHEENAAGGA)
	{
		return MNANNKNEGLP(JMOINLNKJOK, MMJFFFDOFFC, null, LCHEENAAGGA, 0, null);
	}

	public int MNANNKNEGLP(string JMOINLNKJOK, string LCHEENAAGGA)
	{
		return MNANNKNEGLP(JMOINLNKJOK, null, null, LCHEENAAGGA, 0, null);
	}

	public void DKKJPLMHLNJ(List<AEMBFNBBPAN> JNPKKNPHAOK)
	{
		COOIDHNLILD.DKKJPLMHLNJ(JNPKKNPHAOK);
	}

	public int MNANNKNEGLP(string JMOINLNKJOK, byte[] MMJFFFDOFFC, object LCHDHKPOFMB)
	{
		return MNANNKNEGLP(JMOINLNKJOK, MMJFFFDOFFC, null, null, 0, LCHDHKPOFMB);
	}

	private void FIBODGDLPFK(object KLEKEKBHFIK, AFKOHANFLDJ ILCDDLDDHCM)
	{
	}

	private void LCKEKBJILGF(object KLEKEKBHFIK, CNNEIADNGKN ILCDDLDDHCM)
	{
	}

	public int MNANNKNEGLP(string JMOINLNKJOK, WWWForm EAFHFOIAGCH, string LCHEENAAGGA, int OFEAMDIDEMG, object LCHDHKPOFMB)
	{
		return MNANNKNEGLP(JMOINLNKJOK, null, EAFHFOIAGCH, LCHEENAAGGA, OFEAMDIDEMG, LCHDHKPOFMB);
	}

	public int MNANNKNEGLP(string JMOINLNKJOK, string LCHEENAAGGA, object LCHDHKPOFMB)
	{
		return MNANNKNEGLP(JMOINLNKJOK, null, null, LCHEENAAGGA, 0, LCHDHKPOFMB);
	}

	private void Start()
	{
		if (m_InstanceRoot == null)
		{
			m_InstanceRoot = new GameObject("Web Request Agent Instances").transform;
			m_InstanceRoot.SetParent(gameObject.transform);
			m_InstanceRoot.localScale = Vector3.one;
		}
		for (int i = 0; i < m_WebRequestAgentHelperCount; i++)
		{
			GJJIABNCKDK(i);
		}
	}

	private void GJJIABNCKDK(int JFDBEBMJNEE)
	{
		WebRequestAgentHelperBase component = new GameObject($"Web Request Agent Helper - {JFDBEBMJNEE}", typeof(UnityWebRequestAgentHelper)).GetComponent<UnityWebRequestAgentHelper>();
		if (component == null)
		{
			LoggerHelper.Error("Can not create web request agent helper.");
			return;
		}
		Transform transform = component.transform;
		transform.SetParent(m_InstanceRoot);
		transform.localScale = Vector3.one;
		COOIDHNLILD.GJJIABNCKDK(component);
	}

	public int MNANNKNEGLP(string JMOINLNKJOK, byte[] MMJFFFDOFFC, string LCHEENAAGGA, int OFEAMDIDEMG, object LCHDHKPOFMB)
	{
		return MNANNKNEGLP(JMOINLNKJOK, MMJFFFDOFFC, null, LCHEENAAGGA, OFEAMDIDEMG, LCHDHKPOFMB);
	}

	public int MNANNKNEGLP(string JMOINLNKJOK, byte[] MMJFFFDOFFC, int OFEAMDIDEMG, object LCHDHKPOFMB)
	{
		return MNANNKNEGLP(JMOINLNKJOK, MMJFFFDOFFC, null, null, OFEAMDIDEMG, LCHDHKPOFMB);
	}

	public int MNANNKNEGLP(string JMOINLNKJOK, int OFEAMDIDEMG)
	{
		return MNANNKNEGLP(JMOINLNKJOK, null, null, null, OFEAMDIDEMG, null);
	}

	public int MNANNKNEGLP(string JMOINLNKJOK, WWWForm EAFHFOIAGCH)
	{
		return MNANNKNEGLP(JMOINLNKJOK, null, EAFHFOIAGCH, null, 0, null);
	}

	public bool PLHFDFHLNMF(int NGKNEEBMAAD)
	{
		return COOIDHNLILD.PLHFDFHLNMF(NGKNEEBMAAD);
	}

	public int MNANNKNEGLP(string JMOINLNKJOK, WWWForm EAFHFOIAGCH, int OFEAMDIDEMG)
	{
		return MNANNKNEGLP(JMOINLNKJOK, null, EAFHFOIAGCH, null, OFEAMDIDEMG, null);
	}

	public int MNANNKNEGLP(string JMOINLNKJOK, byte[] MMJFFFDOFFC, int OFEAMDIDEMG)
	{
		return MNANNKNEGLP(JMOINLNKJOK, MMJFFFDOFFC, null, null, OFEAMDIDEMG, null);
	}

	public int MNANNKNEGLP(string JMOINLNKJOK, byte[] MMJFFFDOFFC)
	{
		return MNANNKNEGLP(JMOINLNKJOK, MMJFFFDOFFC, null, null, 0, null);
	}
}
