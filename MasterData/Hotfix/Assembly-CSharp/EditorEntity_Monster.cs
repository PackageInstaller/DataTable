using System;
using CommonFrameWork;
using UnityEngine;

[KLHOELNDKEP]
[ExecuteInEditMode]
public class EditorEntity_Monster : MonoBehaviour
{
	[KLHOELNDKEP]
	private const float PAMHPCKBNOM = 0.8f;

	[Range(-0.8f, 0.8f)]
	[SerializeField]
	[KLHOELNDKEP]
	[Header("在1.8格子范围内，基于格子中心点微调位置")]
	private float m_OffsetX;

	[KLHOELNDKEP]
	[SerializeField]
	[Range(-0.8f, 0.8f)]
	private float m_OffsetZ;

	[KLHOELNDKEP]
	private int MIBBDNIJFHK;

	[KLHOELNDKEP]
	private AGLFLMKHLFN OFPBHIJIKCC;

	[KLHOELNDKEP]
	private bool DMEGMLIDEOP;

	[KLHOELNDKEP]
	private Vector3 CEKHPJFNJMA;

	[KLHOELNDKEP]
	private string KPEGKGFNDIF;

	[KLHOELNDKEP]
	public Func<bool, bool> NeedRenderButton;

	[KLHOELNDKEP]
	public Action<string> OnRelateBoxButtonClicked;

	[KLHOELNDKEP]
	public string HDEKOGOEOCI
	{
		get
		{
			return KPEGKGFNDIF;
		}
		set
		{
			KPEGKGFNDIF = value;
		}
	}

	[KLHOELNDKEP]
	public int IONGNCKDGBP
	{
		get
		{
			return MIBBDNIJFHK;
		}
		set
		{
			MIBBDNIJFHK = value;
			transform.eulerAngles = new Vector3(0f, MIBBDNIJFHK, 0f);
		}
	}

	[KLHOELNDKEP]
	public float ECGEINBKHJI => m_OffsetX;

	[KLHOELNDKEP]
	public float HOEFHJNAGJA => m_OffsetZ;

	[KLHOELNDKEP]
	public event Action<Vector3> KBIHKLIKPFD;

	public EditorEntity_Monster()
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

	[KLHOELNDKEP]
	private static GameObject NIMJBEPIOGH()
	{
		return UnityEngine.Object.Instantiate(Singleton<JIHMNDGPNMF>.Instance.FJNHKJNFGKE("InnerRes/EditorRes/EnemyEditor/Armstrong/Cube1.prefab"));
	}

	[KLHOELNDKEP]
	private void CIGPKLPFCEF()
	{
		if (OFPBHIJIKCC != null)
		{
			Vector3 position = transform.position;
			LKBOJLMAFMB.LOODGIEKIDO(MAFGBGEHLBJ: transform.forward, KKLLNAOJDIL: OFPBHIJIKCC.ICPIOCBJCFE, DHGMFPJDFNG: OFPBHIJIKCC.EGMBIEBDHID * 2, FPCBBCBABEO: position + new Vector3(0f, 0.5f, 0f));
		}
	}

	[KLHOELNDKEP]
	public static float ALJGGJBACHG(float IMBDBDFDNLH)
	{
		return float.Parse(IMBDBDFDNLH.ToString("N2"));
	}

	[KLHOELNDKEP]
	private void OnValidate()
	{
		if (DMEGMLIDEOP)
		{
			Debug.Log($"m_OffsetX: {m_OffsetX}, m_OffsetZ: {m_OffsetZ}");
			Vector3 vector = CEKHPJFNJMA + new Vector3(m_OffsetX, 0f, m_OffsetZ);
			transform.position = vector;
			KBIHKLIKPFD(vector);
		}
		else
		{
			DMEGMLIDEOP = true;
		}
	}

	[KLHOELNDKEP]
	public void AOJLBFNFBLF(AGLFLMKHLFN DMLAAAJAFLL)
	{
		if (OFPBHIJIKCC == null || OFPBHIJIKCC.IJHJMEDIEPA != DMLAAAJAFLL.IJHJMEDIEPA)
		{
			OFPBHIJIKCC = DMLAAAJAFLL;
			IPOGLCLOALN();
		}
	}

	[KLHOELNDKEP]
	public void PBPMPLFJGEF(Vector3 MJKKFAGFKPA, Vector3 CNHMGEEHMJH)
	{
		CEKHPJFNJMA = CNHMGEEHMJH;
		Vector3 vector = MJKKFAGFKPA - CNHMGEEHMJH;
		m_OffsetX = ALJGGJBACHG(vector.x);
		m_OffsetZ = ALJGGJBACHG(vector.z);
	}

	[KLHOELNDKEP]
	private void OnDestroy()
	{
	}

	[KLHOELNDKEP]
	private void HMCKADBCGPC()
	{
		if (PlayerPrefs.GetInt("EnableShowMonsterWeakInSceneView") != 0)
		{
			_ = OFPBHIJIKCC;
		}
	}

	[KLHOELNDKEP]
	private void OnDrawGizmos()
	{
		CIGPKLPFCEF();
		JCAIJLIOHNL();
		HMCKADBCGPC();
	}

	[KLHOELNDKEP]
	private void IPOGLCLOALN()
	{
		GameObject gameObject = EJPONCEOMDM();
		if (gameObject == null)
		{
			gameObject = NIMJBEPIOGH();
		}
		gameObject.transform.SetParent(transform);
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localEulerAngles = Vector3.zero;
	}

	[KLHOELNDKEP]
	private void JCAIJLIOHNL()
	{
		PlayerPrefs.GetInt("EnableShowMonsterIdInSceneView");
	}

	[KLHOELNDKEP]
	private GameObject EJPONCEOMDM()
	{
		GameObject result = null;
		if (OFPBHIJIKCC != null)
		{
			for (int i = 0; i < transform.childCount; i++)
			{
				UnityEngine.Object.DestroyImmediate(transform.GetChild(i).gameObject);
			}
		}
		return result;
	}
}
