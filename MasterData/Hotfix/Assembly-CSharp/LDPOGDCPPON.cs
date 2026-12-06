using UnityEngine;

public class LDPOGDCPPON : global::OPNHILNJIEI<AEBMFMDFHNP>
{
	private EJMAAEEBJLB[] NHFOKHHGEPH;

	private const float KAPFPJGADNO = 0.5f;

	private const float LFICOAHPEOD = 1.2f;

	private const float KAOLJABIKJG = 15f;

	private const float DPKEBIHFAHM = 20f;

	private const float GLFBKHCDGKA = 1f;

	private const float DLCEGKFGAEI = 0.65f;

	private const float HGKEGFOLCPO = 60f;

	private float[] CNHCIAOHMNA;

	private float PIAPIPKGLHL;

	private float NMIIDIFMDCM;

	private float[] GNHKKJFEPOB;

	private float HANAFJDEOAH;

	private Vector3 NIAKMLFMAPG;

	private Vector3 DCBIFDCJFAO;

	private int AKEENILMFPA;

	private const float HHKOMAKHPEL = 2f;

	protected override void HPEMFOAJBLD()
	{
		base.HPEMFOAJBLD();
		if (NHFOKHHGEPH != null && NHFOKHHGEPH.Length >= 2)
		{
			NIAKMLFMAPG = JOPHHGNACBO.BMPKMJAHGJB;
		}
	}

	protected override void HEDCNIKFCDC()
	{
		GFKBKBMMPCO.HODHNIDGMKD.set_Item(0, JOPHHGNACBO.BMPKMJAHGJB);
		NHFOKHHGEPH = LAPHFPGPNCG.FMGIACCOBAN(GFKBKBMMPCO.HODHNIDGMKD, 0.5f, 1.2f, 15f, 20f, 0.01f, GFKBKBMMPCO.LOAMKFDBMPH);
		if (NHFOKHHGEPH.Length < 2)
		{
			Debug.LogError($"CarMove: drift path too short ({NHFOKHHGEPH.Length})", JOPHHGNACBO.JLJJLHALGAD);
			MHIOJJOMPLN();
			return;
		}
		GNHKKJFEPOB = new float[NHFOKHHGEPH.Length - 1];
		HANAFJDEOAH = 0f;
		for (int i = 0; i < GNHKKJFEPOB.Length; i++)
		{
			GNHKKJFEPOB[i] = Vector3.Distance(NHFOKHHGEPH[i + 1].OPADFCOKLIM, NHFOKHHGEPH[i].OPADFCOKLIM);
			HANAFJDEOAH += GNHKKJFEPOB[i];
		}
		CNHCIAOHMNA = new float[NHFOKHHGEPH.Length - 1];
		for (int j = 0; j < CNHCIAOHMNA.Length; j++)
		{
			float num = Mathf.Clamp01(Vector3.Angle(NHFOKHHGEPH[j].KJHBGFCCFCE, NHFOKHHGEPH[j + 1].KJHBGFCCFCE) / 60f);
			CNHCIAOHMNA[j] = Mathf.Lerp(1f, 0.65f, num * num);
		}
		PIAPIPKGLHL = 0f;
		NMIIDIFMDCM = 0f;
		AKEENILMFPA = 0;
		DCBIFDCJFAO = (GFKBKBMMPCO.MGHPALGAPKG ? (-JOPHHGNACBO.KEDKDBNFCJF) : JOPHHGNACBO.KEDKDBNFCJF);
		JOPHHGNACBO.BMPKMJAHGJB = NHFOKHHGEPH[0].OPADFCOKLIM;
		LFPPIPOANDF.CIAEDPEJOJI("RunStart");
	}

	public override void KBIEPEIGKDF()
	{
		base.KBIEPEIGKDF();
		if (NHFOKHHGEPH == null || NHFOKHHGEPH.Length < 2)
		{
			return;
		}
		Vector3 vector = JOPHHGNACBO.BMPKMJAHGJB - NIAKMLFMAPG;
		vector.y = 0f;
		float magnitude = vector.magnitude;
		if (magnitude <= Mathf.Epsilon)
		{
			if (JOPHHGNACBO.JMPMDLNJKKJ())
			{
				AKEENILMFPA++;
				if (AKEENILMFPA > 200)
				{
					Debug.LogError($"CarMove: root motion stuck for {200} frames", JOPHHGNACBO.JLJJLHALGAD);
					JCABDJCIAEJ();
					MHIOJJOMPLN();
					return;
				}
			}
		}
		else
		{
			AKEENILMFPA = 0;
		}
		NMIIDIFMDCM += magnitude;
		float num = EKILOOGCIDN();
		if (num < 0.15f)
		{
			num = 0.15f;
		}
		PIAPIPKGLHL += magnitude * num;
		if (PIAPIPKGLHL >= HANAFJDEOAH)
		{
			JCABDJCIAEJ();
			MHIOJJOMPLN();
			return;
		}
		float num2 = 0f;
		int value = 0;
		for (int i = 0; i < GNHKKJFEPOB.Length; i++)
		{
			if (num2 + GNHKKJFEPOB[i] > PIAPIPKGLHL)
			{
				value = i;
				break;
			}
			num2 += GNHKKJFEPOB[i];
		}
		value = Mathf.Clamp(value, 0, GNHKKJFEPOB.Length - 1);
		float num3 = GNHKKJFEPOB[value];
		float t = ((num3 > 0f) ? Mathf.Clamp01((PIAPIPKGLHL - num2) / num3) : 0f);
		JOPHHGNACBO.BMPKMJAHGJB = Vector3.Lerp(NHFOKHHGEPH[value].OPADFCOKLIM, NHFOKHHGEPH[value + 1].OPADFCOKLIM, t);
		Vector3 normalized = Vector3.Slerp(NHFOKHHGEPH[value].KJHBGFCCFCE, NHFOKHHGEPH[value + 1].KJHBGFCCFCE, t).normalized;
		float num4 = Mathf.Min(2f, HANAFJDEOAH * 0.5f);
		if (PIAPIPKGLHL < num4)
		{
			float t2 = PIAPIPKGLHL / num4;
			normalized = Vector3.Slerp(DCBIFDCJFAO, normalized, t2).normalized;
		}
		JOPHHGNACBO.KEDKDBNFCJF = (GFKBKBMMPCO.MGHPALGAPKG ? (-normalized) : normalized);
	}

	private void JCABDJCIAEJ()
	{
		EJMAAEEBJLB eJMAAEEBJLB = NHFOKHHGEPH[NHFOKHHGEPH.Length - 1];
		JOPHHGNACBO.BMPKMJAHGJB = eJMAAEEBJLB.OPADFCOKLIM;
		JOPHHGNACBO.KEDKDBNFCJF = (GFKBKBMMPCO.MGHPALGAPKG ? (-eJMAAEEBJLB.KJHBGFCCFCE) : eJMAAEEBJLB.KJHBGFCCFCE);
	}

	private float EKILOOGCIDN()
	{
		if (HANAFJDEOAH <= 0f)
		{
			return 1f;
		}
		float a = Mathf.Clamp01(NMIIDIFMDCM / 1f);
		float b = Mathf.Clamp01((HANAFJDEOAH - NMIIDIFMDCM) / 1f);
		float num = Mathf.Min(a, b);
		float a2 = num * num * (3f - 2f * num);
		float b2 = 1f;
		if (CNHCIAOHMNA != null && CNHCIAOHMNA.Length != 0)
		{
			float num2 = 0f;
			int value = 0;
			for (int i = 0; i < GNHKKJFEPOB.Length; i++)
			{
				if (num2 + GNHKKJFEPOB[i] > NMIIDIFMDCM)
				{
					value = i;
					break;
				}
				num2 += GNHKKJFEPOB[i];
			}
			value = Mathf.Clamp(value, 0, CNHCIAOHMNA.Length - 1);
			b2 = CNHCIAOHMNA[value];
		}
		return Mathf.Min(a2, b2);
	}

	protected override void CPBMNOHGBKN()
	{
		LFPPIPOANDF.CIAEDPEJOJI("RunStop");
	}
}
