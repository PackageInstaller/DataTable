using System.Collections.Generic;
using UnityEngine;

namespace LuxURPEssentials;

[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(Renderer))]
public class InteractiveFoliage : MonoBehaviour
{
	public struct PHGPBAHAJPH(Vector3 KOIOGLNOFPH)
	{
		public Vector3 ECIAILFGEDL = KOIOGLNOFPH;

		public float JHAPPEPODDK = 0f;
	}

	public enum DJAJBAPOHPN
	{
		x,
		y,
		z,
		w
	}

	public LayerMask layerMask = 8192;

	[Tooltip("使用顶点色的哪个通道作为权重,默认 r")]
	public DJAJBAPOHPN m_WeightChanel;

	public float m_ColliderRadius = 1f;

	public float m_ColliderStrength = 2f;

	public float m_WaveFrequency = 6f;

	public float m_Resistance = 0.25f;

	public float m_MaxForceMagnitude = 8f;

	private const int JKKBEPAFLMN = 32;

	private Collider ALGHKBGKLIB;

	private Vector3 ECBDFNEDPCL = Vector3.zero;

	private List<PHGPBAHAJPH> GIBGPCODGCE = new List<PHGPBAHAJPH>();

	private List<Material> GEHFKOFKLDM = new List<Material>();

	private void NNPMFLNJMID(bool NMBFAHLNFFF)
	{
		foreach (Material item in GEHFKOFKLDM)
		{
			if (NMBFAHLNFFF)
			{
				item.EnableKeyword(GGHGJJOLADO.KPNOEHCIJKB);
			}
			else
			{
				item.DisableKeyword(GGHGJJOLADO.KPNOEHCIJKB);
			}
		}
	}

	private void DJEIFMBNNBG()
	{
		if (GIBGPCODGCE.Count == 0)
		{
			return;
		}
		ECBDFNEDPCL = Vector3.zero;
		for (int num = GIBGPCODGCE.Count - 1; num >= 0; num--)
		{
			PHGPBAHAJPH value = GIBGPCODGCE.get_Item(num);
			if (value.ECIAILFGEDL.magnitude > 0.01f)
			{
				float num2 = Mathf.Sin(value.JHAPPEPODDK * m_WaveFrequency);
				float num3 = JPNJLOOFIAI(1f, 0f, m_Resistance * Time.deltaTime);
				value.ECIAILFGEDL *= num3;
				value.JHAPPEPODDK += Time.deltaTime;
				GIBGPCODGCE.set_Item(num, value);
				ECBDFNEDPCL += value.ECIAILFGEDL * num2;
			}
			else
			{
				GIBGPCODGCE.RemoveAt(num);
			}
		}
		ECBDFNEDPCL = transform.InverseTransformVector(ECBDFNEDPCL);
		BMGGPHHCIEH();
	}

	private void BMGGPHHCIEH()
	{
		if (!(ECBDFNEDPCL.magnitude > 0.001f))
		{
			return;
		}
		foreach (Material item in GEHFKOFKLDM)
		{
			item?.SetVector(POFNDIAEJJE.EPKAABAAHKP, new Vector4(ECBDFNEDPCL.x, ECBDFNEDPCL.y, ECBDFNEDPCL.z, (float)m_WeightChanel));
		}
	}

	private void NMIHHCPGDFL(Vector3 KOIOGLNOFPH)
	{
		if (GIBGPCODGCE.Count < 32)
		{
			if (KOIOGLNOFPH.magnitude > m_MaxForceMagnitude)
			{
				KOIOGLNOFPH = KOIOGLNOFPH.normalized * m_MaxForceMagnitude;
			}
			GIBGPCODGCE.Add(new PHGPBAHAJPH(KOIOGLNOFPH));
		}
	}

	private void OnTriggerEnter(Collider FAGMGGJEEDO)
	{
		Transform component = FAGMGGJEEDO.gameObject.GetComponent<Transform>();
		Vector3 vector = GetComponent<Transform>().position - component.position;
		vector.y = 0f;
		float num = 0.25f + Mathf.Clamp01((m_ColliderRadius - vector.magnitude) / m_ColliderRadius) * 0.75f;
		NMIHHCPGDFL(vector.normalized * num * m_ColliderStrength);
	}

	private void OnDestroy()
	{
		if (GEHFKOFKLDM == null)
		{
			return;
		}
		foreach (Material item in GEHFKOFKLDM)
		{
			if (item != null)
			{
				Object.Destroy(item);
			}
		}
	}

	private void OnEnable()
	{
		GIBGPCODGCE.Clear();
		GEHFKOFKLDM.Clear();
		ALGHKBGKLIB = GetComponent<Collider>();
		if (Application.isPlaying)
		{
			Material[] materials = GetComponent<Renderer>().materials;
			foreach (Material item in materials)
			{
				GEHFKOFKLDM.Add(item);
			}
		}
	}

	private float JPNJLOOFIAI(float CONEILLICCH, float JCECOLIPJCB, float IMBDBDFDNLH)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((ulong)(int)(uint)/*Error near IL_0003: Stack underflow*/ > 1187036267520930099uL)
		{
			/*Error: Invalid branch target*/;
		}
		_ = null;
		/*Error near IL_000f: Unknown opcode: 0xF0*/;
	}

	private void Update()
	{
		DJEIFMBNNBG();
	}
}
