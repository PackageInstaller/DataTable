using System;
using System.Collections.Generic;
using UnityEngine;

namespace GF.Spline;

[DisallowMultipleComponent]
[ExecuteAlways]
public class Spline : MonoBehaviour
{
	[Serializable]
	private struct DistanceSample
	{
		public float distance;

		public float time;
	}

	private struct PEBPMIKCEND
	{
		public float LMPKNNDBFFF;

		public Vector3 OPADFCOKLIM;
	}

	private const float DHMJLBDFJJA = 0.0001f;

	private const int AGBNOEOIDOP = 10;

	private const float OMLEEHFJHNL = 0.01f;

	private const float LHECJDLDDHN = 0.0025f;

	private const float OBIJHACDOGL = 0.0001f;

	private const double PKAKPEJBPHP = 1E-09;

	private const int EOCCFGKIFDF = 8;

	[SerializeField]
	private ACDGHMAPIEJ m_Mode;

	[SerializeField]
	private bool m_Closed;

	[SerializeField]
	private Color m_Color = new Color(0.25f, 0.85f, 1f, 1f);

	[SerializeField]
	private List<SplineKnot> m_Knots = new List<SplineKnot>();

	[NonSerialized]
	private bool IPMOEKJNBNN = true;

	[NonSerialized]
	private float DLOOECOBGDA;

	[NonSerialized]
	private int PNGCACNAAKM;

	[NonSerialized]
	private float[] GNHKKJFEPOB;

	[NonSerialized]
	private DistanceSample[][] MIMJHODCGCE;

	[NonSerialized]
	private Bounds[] DLJOLHAGPJK;

	[NonSerialized]
	private Bounds KMCIGGBAIDO;

	public ACDGHMAPIEJ BFPDEPBEOAK
	{
		get
		{
			return m_Mode;
		}
		set
		{
			if (m_Mode != value)
			{
				m_Mode = value;
				EFNKABBDJLN();
			}
		}
	}

	public bool CICLOEKMCDE
	{
		get
		{
			return m_Closed;
		}
		set
		{
			bool flag = value && m_Knots.Count > 2;
			if (m_Closed != flag)
			{
				m_Closed = flag;
				EFNKABBDJLN();
			}
		}
	}

	public Color DCCLOJIMBMG
	{
		get
		{
			return m_Color;
		}
		set
		{
			if (!m_Color.Equals(value))
			{
				m_Color = value;
				EFNKABBDJLN();
			}
		}
	}

	public int KINBICICPJF => m_Knots.Count;

	public int KDHMKDKBGIH
	{
		get
		{
			if (m_Knots.Count < 2)
			{
				return 0;
			}
			if (!m_Closed)
			{
				return m_Knots.Count - 1;
			}
			return m_Knots.Count;
		}
	}

	public float LFBGOBBCKDE
	{
		get
		{
			LMHIFOFFFDH();
			return DLOOECOBGDA;
		}
	}

	public int JDJBCOBPEKK
	{
		get
		{
			LMHIFOFFFDH();
			return PNGCACNAAKM;
		}
	}

	public Bounds IBKAOGPNBLN
	{
		get
		{
			LMHIFOFFFDH();
			return KMCIGGBAIDO;
		}
	}

	public event Action DMHBIJDDLPH;

	public void AIMEFGFLOJK(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < m_Knots.Count && m_Knots.Count > 2)
		{
			m_Knots.RemoveAt(JFDBEBMJNEE);
			if (m_Closed && m_Knots.Count < 3)
			{
				m_Closed = false;
			}
			EFNKABBDJLN();
		}
	}

	public LJFACOOKJPD GKBDHGNLCEM(Vector3 AIKBEILBMJH)
	{
		if (!NPBOPDMLIIN(AIKBEILBMJH, out var _, out var DCMKMAKLBDF))
		{
			return new LJFACOOKJPD(Vector3.zero, Vector3.right);
		}
		return DCMKMAKLBDF;
	}

	private int AEINGDIBOKD(int JFDBEBMJNEE, int CCFNJIAIHMB)
	{
		if (CCFNJIAIHMB <= 0)
		{
			return 0;
		}
		while (JFDBEBMJNEE < 0)
		{
			JFDBEBMJNEE += CCFNJIAIHMB;
		}
		while (JFDBEBMJNEE >= CCFNJIAIHMB)
		{
			JFDBEBMJNEE -= CCFNJIAIHMB;
		}
		return JFDBEBMJNEE;
	}

	private SplineKnot CHEAKHNHDKK(Vector3 OPADFCOKLIM, Vector3 MAFGBGEHLBJ)
	{
		if (MAFGBGEHLBJ.sqrMagnitude < 0.0001f)
		{
			MAFGBGEHLBJ = Vector3.right;
		}
		MAFGBGEHLBJ.Normalize();
		SplineKnot result = new SplineKnot(OPADFCOKLIM);
		result.tangentIn = -MAFGBGEHLBJ;
		result.tangentOut = MAFGBGEHLBJ;
		result.brokenTangents = false;
		return result;
	}

	private void DJOMMPAGLOC(int LGNNNAHDDKO, float LMPKNNDBFFF, out Vector3 OPADFCOKLIM, out Vector3 OKNEOPAPHGO)
	{
		int index = JBCCPINAEKL(LGNNNAHDDKO);
		Vector3 position = m_Knots.get_Item(LGNNNAHDDKO).position;
		Vector3 position2 = m_Knots.get_Item(index).position;
		OPADFCOKLIM = Vector3.Lerp(position, position2, LMPKNNDBFFF);
		OKNEOPAPHGO = position2 - position;
		if (OKNEOPAPHGO.sqrMagnitude < 0.0001f)
		{
			OKNEOPAPHGO = Vector3.right;
		}
		else
		{
			OKNEOPAPHGO.Normalize();
		}
	}

	public int BKKLAGOKNLH(int JFDBEBMJNEE)
	{
		if (m_Knots.Count == 0)
		{
			m_Knots.Add(CHEAKHNHDKK(Vector3.zero, Vector3.right));
			EFNKABBDJLN();
			return 0;
		}
		if (KDHMKDKBGIH > 0 && JFDBEBMJNEE >= 0 && JFDBEBMJNEE < KDHMKDKBGIH)
		{
			return FGNPIHHFIHC(JFDBEBMJNEE, 0.5f);
		}
		return FBOCDCKDPAP();
	}

	public void KGBBLAGAJGN(int JFDBEBMJNEE, SplineKnot HEICJNFJBAL)
	{
		m_Knots.set_Item(JFDBEBMJNEE, HEICJNFJBAL);
		EFNKABBDJLN();
	}

	public void OMGAFIHCFLA(int JFDBEBMJNEE, Vector3 GPJKBPBCLCD)
	{
		SplineKnot value = m_Knots.get_Item(JFDBEBMJNEE);
		value.tangentIn = GPJKBPBCLCD;
		if (!value.brokenTangents)
		{
			value.tangentOut = -GPJKBPBCLCD;
		}
		m_Knots.set_Item(JFDBEBMJNEE, value);
		EFNKABBDJLN();
	}

	public int FHFLKOLHACE(int LGNNNAHDDKO)
	{
		LMHIFOFFFDH();
		if (LGNNNAHDDKO < 0 || LGNNNAHDDKO >= KDHMKDKBGIH || MIMJHODCGCE == null)
		{
			return 0;
		}
		return MIMJHODCGCE[LGNNNAHDDKO]?.Length ?? 0;
	}

	public void KKOBJKGNBKG(int LGNNNAHDDKO, float PPDLJJFAFBK, out Vector3 OPADFCOKLIM, out Vector3 OKNEOPAPHGO)
	{
		PPDLJJFAFBK = Mathf.Clamp01(PPDLJJFAFBK);
		if (m_Mode == ACDGHMAPIEJ.Linear)
		{
			DJOMMPAGLOC(LGNNNAHDDKO, PPDLJJFAFBK, out OPADFCOKLIM, out OKNEOPAPHGO);
		}
		else if (m_Mode == ACDGHMAPIEJ.CatmullRom)
		{
			HGBHNIMBOGB(LGNNNAHDDKO, PPDLJJFAFBK, out OPADFCOKLIM, out OKNEOPAPHGO);
		}
		else
		{
			JAIPCDOBMON(LGNNNAHDDKO, PPDLJJFAFBK, out OPADFCOKLIM, out OKNEOPAPHGO);
		}
	}

	public Vector3 PPFMOKGIOHM(Vector3 AIKBEILBMJH)
	{
		if (!NPBOPDMLIIN(AIKBEILBMJH, out var _, out var DCMKMAKLBDF))
		{
			return Vector3.zero;
		}
		return DCMKMAKLBDF.OPADFCOKLIM;
	}

	private void AGGODMFKDCN(int LGNNNAHDDKO, Vector3 AIKBEILBMJH, float BKAHDCCPEHL, float JIOKLLGBMKC, out float PPDLJJFAFBK, out Vector3 OPADFCOKLIM, out Vector3 OKNEOPAPHGO, out float DFFCOOBJIPL)
	{
		float num = Mathf.Min(BKAHDCCPEHL, JIOKLLGBMKC);
		float num2 = Mathf.Max(BKAHDCCPEHL, JIOKLLGBMKC);
		if (num2 - num <= 0.0001f)
		{
			PPDLJJFAFBK = num;
			KKOBJKGNBKG(LGNNNAHDDKO, PPDLJJFAFBK, out OPADFCOKLIM, out OKNEOPAPHGO);
			DFFCOOBJIPL = (OPADFCOKLIM - AIKBEILBMJH).sqrMagnitude;
			return;
		}
		for (int i = 0; i < 8; i++)
		{
			float num3 = Mathf.Lerp(num, num2, 1f / 3f);
			float num4 = Mathf.Lerp(num, num2, 2f / 3f);
			float num5 = CFAPGIFJBNB(LGNNNAHDDKO, AIKBEILBMJH, num3);
			float num6 = CFAPGIFJBNB(LGNNNAHDDKO, AIKBEILBMJH, num4);
			if (num5 <= num6)
			{
				num2 = num4;
			}
			else
			{
				num = num3;
			}
		}
		float num7 = (num + num2) * 0.5f;
		float num8 = CFAPGIFJBNB(LGNNNAHDDKO, AIKBEILBMJH, num);
		float num9 = CFAPGIFJBNB(LGNNNAHDDKO, AIKBEILBMJH, num7);
		float num10 = CFAPGIFJBNB(LGNNNAHDDKO, AIKBEILBMJH, num2);
		PPDLJJFAFBK = num7;
		DFFCOOBJIPL = num9;
		if (num8 < DFFCOOBJIPL)
		{
			PPDLJJFAFBK = num;
			DFFCOOBJIPL = num8;
		}
		if (num10 < DFFCOOBJIPL)
		{
			PPDLJJFAFBK = num2;
			DFFCOOBJIPL = num10;
		}
		KKOBJKGNBKG(LGNNNAHDDKO, PPDLJJFAFBK, out OPADFCOKLIM, out OKNEOPAPHGO);
	}

	public void POJKBEHCMAO(int JFDBEBMJNEE, Vector3 JNFPMMCPBLB)
	{
		SplineKnot value = m_Knots.get_Item(JFDBEBMJNEE);
		value.tangentOut = JNFPMMCPBLB;
		if (!value.brokenTangents)
		{
			value.tangentIn = -JNFPMMCPBLB;
		}
		m_Knots.set_Item(JFDBEBMJNEE, value);
		EFNKABBDJLN();
	}

	private DistanceSample[] OFKKJONOOOH(int LGNNNAHDDKO, out double DIDGGOPGKLJ, out Bounds HGMPMHGOEIA)
	{
		if (m_Mode == ACDGHMAPIEJ.Linear)
		{
			KKOBJKGNBKG(LGNNNAHDDKO, 0f, out var OPADFCOKLIM, out var _);
			KKOBJKGNBKG(LGNNNAHDDKO, 1f, out var OPADFCOKLIM2, out var _);
			DIDGGOPGKLJ = CBMMNJHIOLH(OPADFCOKLIM, OPADFCOKLIM2);
			HGMPMHGOEIA = new Bounds(OPADFCOKLIM, Vector3.zero);
			HGMPMHGOEIA.Encapsulate(OPADFCOKLIM2);
			return new DistanceSample[2]
			{
				new DistanceSample
				{
					distance = 0f,
					time = 0f
				},
				new DistanceSample
				{
					distance = BPDDLAIPGOK(DIDGGOPGKLJ),
					time = 1f
				}
			};
		}
		List<PEBPMIKCEND> list = new List<PEBPMIKCEND>(33);
		KKOBJKGNBKG(LGNNNAHDDKO, 0f, out var OPADFCOKLIM3, out var _);
		KKOBJKGNBKG(LGNNNAHDDKO, 1f, out var OPADFCOKLIM4, out var _);
		list.Add(new PEBPMIKCEND
		{
			LMPKNNDBFFF = 0f,
			OPADFCOKLIM = OPADFCOKLIM3
		});
		EOALGIEBIAF(LGNNNAHDDKO, 0f, OPADFCOKLIM3, 1f, OPADFCOKLIM4, 0, list);
		HGMPMHGOEIA = CHDMDNIFIAB(list);
		DistanceSample[] array = new DistanceSample[list.Count];
		double num = 0.0;
		array[0].distance = 0f;
		array[0].time = 0f;
		for (int i = 1; i < list.Count; i++)
		{
			num += CBMMNJHIOLH(list.get_Item(i - 1).OPADFCOKLIM, list.get_Item(i).OPADFCOKLIM);
			array[i].distance = BPDDLAIPGOK(num);
			array[i].time = list.get_Item(i).LMPKNNDBFFF;
		}
		DIDGGOPGKLJ = num;
		return array;
	}

	public float DHOBJPPHOAB(int LGNNNAHDDKO)
	{
		LMHIFOFFFDH();
		if (LGNNNAHDDKO < 0 || LGNNNAHDDKO >= KDHMKDKBGIH)
		{
			return 0f;
		}
		return GNHKKJFEPOB[LGNNNAHDDKO];
	}

	public int FGNPIHHFIHC(int LGNNNAHDDKO, float PPDLJJFAFBK)
	{
		if (KDHMKDKBGIH == 0)
		{
			return FBOCDCKDPAP();
		}
		PPDLJJFAFBK = Mathf.Clamp01(PPDLJJFAFBK);
		int index = JBCCPINAEKL(LGNNNAHDDKO);
		KKOBJKGNBKG(LGNNNAHDDKO, PPDLJJFAFBK, out var OPADFCOKLIM, out var OKNEOPAPHGO);
		if (OKNEOPAPHGO.sqrMagnitude < 0.0001f)
		{
			OKNEOPAPHGO = Vector3.right;
		}
		SplineKnot item = CHEAKHNHDKK(OPADFCOKLIM, OKNEOPAPHGO.normalized);
		if (m_Mode == ACDGHMAPIEJ.Bezier)
		{
			Vector3 position = m_Knots.get_Item(LGNNNAHDDKO).position;
			Vector3 position2 = m_Knots.get_Item(index).position;
			float a = Vector3.Distance(position, item.position);
			float b = Vector3.Distance(item.position, position2);
			float num = Mathf.Min(a, b) / 3f;
			item.tangentIn = -OKNEOPAPHGO.normalized * num;
			item.tangentOut = OKNEOPAPHGO.normalized * num;
			item.brokenTangents = false;
		}
		int num2 = LGNNNAHDDKO + 1;
		m_Knots.Insert(num2, item);
		EFNKABBDJLN();
		return num2;
	}

	public LJFACOOKJPD IDPFBPNPBHI(float KDAAMAMAICA)
	{
		NNANHFAGKBI(KDAAMAMAICA, out var OPADFCOKLIM, out var OKNEOPAPHGO);
		return new LJFACOOKJPD(OPADFCOKLIM, OKNEOPAPHGO);
	}

	private bool COEBBFEEKKP(int LGNNNAHDDKO, float BKAHDCCPEHL, Vector3 KBMIOPOODDH, float JIOKLLGBMKC, Vector3 FMNEIAPBPMC)
	{
		double num = CBMMNJHIOLH(KBMIOPOODDH, FMNEIAPBPMC);
		double num2 = Math.Max(0.009999999776482582, num * 0.0024999999441206455);
		double num3 = num2 * num2;
		float pPDLJJFAFBK = Mathf.Lerp(BKAHDCCPEHL, JIOKLLGBMKC, 0.25f);
		float pPDLJJFAFBK2 = (BKAHDCCPEHL + JIOKLLGBMKC) * 0.5f;
		float pPDLJJFAFBK3 = Mathf.Lerp(BKAHDCCPEHL, JIOKLLGBMKC, 0.75f);
		KKOBJKGNBKG(LGNNNAHDDKO, pPDLJJFAFBK, out var OPADFCOKLIM, out var _);
		KKOBJKGNBKG(LGNNNAHDDKO, pPDLJJFAFBK2, out var OPADFCOKLIM2, out var _);
		KKOBJKGNBKG(LGNNNAHDDKO, pPDLJJFAFBK3, out var OPADFCOKLIM3, out var _);
		Vector3 fMDHHEJLPML = Vector3.Lerp(KBMIOPOODDH, FMNEIAPBPMC, 0.25f);
		Vector3 fMDHHEJLPML2 = Vector3.Lerp(KBMIOPOODDH, FMNEIAPBPMC, 0.5f);
		Vector3 fMDHHEJLPML3 = Vector3.Lerp(KBMIOPOODDH, FMNEIAPBPMC, 0.75f);
		double num4 = Math.Max(AECICLFIDNO(OPADFCOKLIM, fMDHHEJLPML), Math.Max(AECICLFIDNO(OPADFCOKLIM2, fMDHHEJLPML2), AECICLFIDNO(OPADFCOKLIM3, fMDHHEJLPML3)));
		double num5 = CBMMNJHIOLH(KBMIOPOODDH, OPADFCOKLIM) + CBMMNJHIOLH(OPADFCOKLIM, OPADFCOKLIM2) + CBMMNJHIOLH(OPADFCOKLIM2, OPADFCOKLIM3) + CBMMNJHIOLH(OPADFCOKLIM3, FMNEIAPBPMC) - num;
		if (num4 <= num3 + 1E-09)
		{
			return num5 <= num2 + 1E-09;
		}
		return false;
	}

	public void OJGOHECAACL(int JFDBEBMJNEE, bool BKIHIBJFANE)
	{
		SplineKnot HEICJNFJBAL = m_Knots.get_Item(JFDBEBMJNEE);
		HEICJNFJBAL.brokenTangents = BKIHIBJFANE;
		if (!BKIHIBJFANE)
		{
			AKEPENOIIEE(ref HEICJNFJBAL);
		}
		m_Knots.set_Item(JFDBEBMJNEE, HEICJNFJBAL);
		EFNKABBDJLN();
	}

	private static double AECICLFIDNO(Vector3 ACCGGGPIHAM, Vector3 FMDHHEJLPML)
	{
		double num = (double)ACCGGGPIHAM.x - (double)FMDHHEJLPML.x;
		double num2 = (double)ACCGGGPIHAM.y - (double)FMDHHEJLPML.y;
		double num3 = (double)ACCGGGPIHAM.z - (double)FMDHHEJLPML.z;
		return num * num + num2 * num2 + num3 * num3;
	}

	private void PNEBIHJBNAM(int LGNNNAHDDKO, Vector3 AIKBEILBMJH, out float PPDLJJFAFBK, out Vector3 OPADFCOKLIM, out Vector3 OKNEOPAPHGO, out float DFFCOOBJIPL)
	{
		if (m_Mode == ACDGHMAPIEJ.Linear)
		{
			FBINOPFKEIO(LGNNNAHDDKO, AIKBEILBMJH, out PPDLJJFAFBK, out OPADFCOKLIM, out OKNEOPAPHGO, out DFFCOOBJIPL);
			return;
		}
		DistanceSample[] array = MIMJHODCGCE[LGNNNAHDDKO];
		if (array == null || array.Length == 0)
		{
			KKOBJKGNBKG(LGNNNAHDDKO, 0f, out OPADFCOKLIM, out OKNEOPAPHGO);
			PPDLJJFAFBK = 0f;
			DFFCOOBJIPL = (OPADFCOKLIM - AIKBEILBMJH).sqrMagnitude;
			return;
		}
		if (array.Length == 1)
		{
			KKOBJKGNBKG(LGNNNAHDDKO, array[0].time, out OPADFCOKLIM, out OKNEOPAPHGO);
			PPDLJJFAFBK = array[0].time;
			DFFCOOBJIPL = (OPADFCOKLIM - AIKBEILBMJH).sqrMagnitude;
			return;
		}
		float time = array[0].time;
		float time2 = array[1].time;
		float num = float.PositiveInfinity;
		KKOBJKGNBKG(LGNNNAHDDKO, array[0].time, out var OPADFCOKLIM2, out var _);
		for (int i = 1; i < array.Length; i++)
		{
			KKOBJKGNBKG(LGNNNAHDDKO, array[i].time, out var OPADFCOKLIM3, out var _);
			MCPMLENMNDE(OPADFCOKLIM2, OPADFCOKLIM3, AIKBEILBMJH, out var _, out var FNEEBNJLCIB);
			float sqrMagnitude = (FNEEBNJLCIB - AIKBEILBMJH).sqrMagnitude;
			if (sqrMagnitude < num)
			{
				num = sqrMagnitude;
				time = array[i - 1].time;
				time2 = array[i].time;
			}
			OPADFCOKLIM2 = OPADFCOKLIM3;
		}
		AGGODMFKDCN(LGNNNAHDDKO, AIKBEILBMJH, time, time2, out PPDLJJFAFBK, out OPADFCOKLIM, out OKNEOPAPHGO, out DFFCOOBJIPL);
	}

	private void EOALGIEBIAF(int LGNNNAHDDKO, float BKAHDCCPEHL, Vector3 KBMIOPOODDH, float JIOKLLGBMKC, Vector3 FMNEIAPBPMC, int KABDNJFGKME, List<PEBPMIKCEND> MGGAMAAKFEI)
	{
		if (KABDNJFGKME >= 10 || COEBBFEEKKP(LGNNNAHDDKO, BKAHDCCPEHL, KBMIOPOODDH, JIOKLLGBMKC, FMNEIAPBPMC))
		{
			MGGAMAAKFEI.Add(new PEBPMIKCEND
			{
				LMPKNNDBFFF = JIOKLLGBMKC,
				OPADFCOKLIM = FMNEIAPBPMC
			});
		}
		else
		{
			float num = (BKAHDCCPEHL + JIOKLLGBMKC) * 0.5f;
			KKOBJKGNBKG(LGNNNAHDDKO, num, out var OPADFCOKLIM, out var _);
			EOALGIEBIAF(LGNNNAHDDKO, BKAHDCCPEHL, KBMIOPOODDH, num, OPADFCOKLIM, KABDNJFGKME + 1, MGGAMAAKFEI);
			EOALGIEBIAF(LGNNNAHDDKO, num, OPADFCOKLIM, JIOKLLGBMKC, FMNEIAPBPMC, KABDNJFGKME + 1, MGGAMAAKFEI);
		}
	}

	private void AKEPENOIIEE(ref SplineKnot HEICJNFJBAL)
	{
		if (HEICJNFJBAL.tangentOut.sqrMagnitude >= HEICJNFJBAL.tangentIn.sqrMagnitude)
		{
			HEICJNFJBAL.tangentIn = -HEICJNFJBAL.tangentOut;
		}
		else
		{
			HEICJNFJBAL.tangentOut = -HEICJNFJBAL.tangentIn;
		}
	}

	public LJFACOOKJPD DOKHKBMHEOE(float MEEPBPJJGMN)
	{
		LEMPMANOANN(MEEPBPJJGMN, out var OPADFCOKLIM, out var OKNEOPAPHGO);
		return new LJFACOOKJPD(OPADFCOKLIM, OKNEOPAPHGO);
	}

	private void MCPMLENMNDE(Vector3 CONEILLICCH, Vector3 JCECOLIPJCB, Vector3 PLBJLNMMDCI, out float PPDLJJFAFBK, out Vector3 FNEEBNJLCIB)
	{
		Vector3 rhs = JCECOLIPJCB - CONEILLICCH;
		float sqrMagnitude = rhs.sqrMagnitude;
		if (sqrMagnitude <= 0.0001f)
		{
			PPDLJJFAFBK = 0f;
			FNEEBNJLCIB = CONEILLICCH;
		}
		else
		{
			PPDLJJFAFBK = Mathf.Clamp01(Vector3.Dot(PLBJLNMMDCI - CONEILLICCH, rhs) / sqrMagnitude);
			FNEEBNJLCIB = Vector3.Lerp(CONEILLICCH, JCECOLIPJCB, PPDLJJFAFBK);
		}
	}

	private Vector3 JLPLDFHCLPG(int DBHMCGMAMPB)
	{
		if (m_Closed)
		{
			int index = AEINGDIBOKD(DBHMCGMAMPB, m_Knots.Count);
			return m_Knots.get_Item(index).position;
		}
		if (DBHMCGMAMPB < 0)
		{
			return m_Knots.get_Item(0).position;
		}
		if (DBHMCGMAMPB >= m_Knots.Count)
		{
			return m_Knots.get_Item(m_Knots.Count - 1).position;
		}
		return m_Knots.get_Item(DBHMCGMAMPB).position;
	}

	private static float BPDDLAIPGOK(double IMBDBDFDNLH)
	{
		if (IMBDBDFDNLH <= 0.0)
		{
			return 0f;
		}
		return (float)(Math.Round(IMBDBDFDNLH / 9.999999747378752E-05, MidpointRounding.AwayFromZero) * 9.999999747378752E-05);
	}

	public void IHIPKMLAPDI(int JFDBEBMJNEE, Vector3 OPADFCOKLIM)
	{
		SplineKnot value = m_Knots.get_Item(JFDBEBMJNEE);
		value.position = OPADFCOKLIM;
		m_Knots.set_Item(JFDBEBMJNEE, value);
		EFNKABBDJLN();
	}

	private void Reset()
	{
		m_Knots.Clear();
		m_Mode = ACDGHMAPIEJ.Bezier;
		float num = 9f / (10f * (float)Math.PI);
		Vector3[] array = new Vector3[11];
		for (int i = 0; i < 11; i++)
		{
			float num2 = (float)i / 10f;
			float num3 = num2 * ((float)Math.PI * 4f);
			float num4 = num * num3;
			array[i] = new Vector3(Mathf.Sin(num3) * num4, num2 * 3.4f, Mathf.Cos(num3) * num4);
		}
		for (int j = 0; j < 11; j++)
		{
			Vector3 vector = j switch
			{
				0 => Vector3.forward, 
				10 => array[j] - array[j - 1], 
				_ => array[j + 1] - array[j - 1], 
			};
			if (vector.sqrMagnitude < 0.0001f)
			{
				vector = Vector3.forward;
			}
			vector.Normalize();
			SplineKnot item = CHEAKHNHDKK(array[j], vector);
			float a = ((j > 0) ? Vector3.Distance(array[j], array[j - 1]) : Vector3.Distance(array[j], array[j + 1]));
			float b = ((j < 10) ? Vector3.Distance(array[j], array[j + 1]) : Vector3.Distance(array[j], array[j - 1]));
			float num5 = Mathf.Min(a, b) * 0.35f;
			if (j == 0)
			{
				item.tangentIn = Vector3.back * num5;
				item.tangentOut = Vector3.forward * num5;
			}
			else
			{
				item.tangentIn = -vector * num5;
				item.tangentOut = vector * num5;
			}
			item.brokenTangents = false;
			m_Knots.Add(item);
		}
		m_Closed = false;
		m_Color = new Color(0.25f, 0.85f, 1f, 1f);
		EFNKABBDJLN();
	}

	private float CFAPGIFJBNB(int LGNNNAHDDKO, Vector3 AIKBEILBMJH, float PPDLJJFAFBK)
	{
		KKOBJKGNBKG(LGNNNAHDDKO, PPDLJJFAFBK, out var OPADFCOKLIM, out var _);
		return (OPADFCOKLIM - AIKBEILBMJH).sqrMagnitude;
	}

	private int JBCCPINAEKL(int JFDBEBMJNEE)
	{
		if (m_Closed)
		{
			return (JFDBEBMJNEE + 1) % m_Knots.Count;
		}
		return JFDBEBMJNEE + 1;
	}

	public Vector3 MFPEJCFOBLJ(float MEEPBPJJGMN)
	{
		LEMPMANOANN(MEEPBPJJGMN, out var OPADFCOKLIM, out var _);
		return OPADFCOKLIM;
	}

	public bool NPBOPDMLIIN(Vector3 AIKBEILBMJH, out float KDAAMAMAICA, out LJFACOOKJPD DCMKMAKLBDF)
	{
		KDAAMAMAICA = 0f;
		DCMKMAKLBDF = new LJFACOOKJPD(Vector3.zero, Vector3.right);
		if (KDHMKDKBGIH <= 0)
		{
			return false;
		}
		LMHIFOFFFDH();
		float num = float.PositiveInfinity;
		int num2 = -1;
		float num3 = 0f;
		Vector3 oPADFCOKLIM = Vector3.zero;
		Vector3 oKNEOPAPHGO = Vector3.right;
		for (int i = 0; i < KDHMKDKBGIH; i++)
		{
			if (!(DLJOLHAGPJK[i].SqrDistance(AIKBEILBMJH) > num))
			{
				PNEBIHJBNAM(i, AIKBEILBMJH, out var PPDLJJFAFBK, out var OPADFCOKLIM, out var OKNEOPAPHGO, out var DFFCOOBJIPL);
				if (!(DFFCOOBJIPL >= num))
				{
					num = DFFCOOBJIPL;
					num2 = i;
					num3 = PPDLJJFAFBK;
					oPADFCOKLIM = OPADFCOKLIM;
					oKNEOPAPHGO = OKNEOPAPHGO;
				}
			}
		}
		if (num2 < 0)
		{
			return false;
		}
		KDAAMAMAICA = ((KDHMKDKBGIH > 0) ? (((float)num2 + num3) / (float)KDHMKDKBGIH) : 0f);
		DCMKMAKLBDF = new LJFACOOKJPD(oPADFCOKLIM, oKNEOPAPHGO);
		return true;
	}

	public void LEMPMANOANN(float MEEPBPJJGMN, out Vector3 OPADFCOKLIM, out Vector3 OKNEOPAPHGO)
	{
		if (KDHMKDKBGIH == 0)
		{
			OPADFCOKLIM = Vector3.zero;
			OKNEOPAPHGO = Vector3.right;
			return;
		}
		LMHIFOFFFDH();
		if (DLOOECOBGDA <= 0.0001f)
		{
			NNANHFAGKBI(0f, out OPADFCOKLIM, out OKNEOPAPHGO);
			return;
		}
		MEEPBPJJGMN = ((!m_Closed) ? Mathf.Clamp(MEEPBPJJGMN, 0f, DLOOECOBGDA) : Mathf.Repeat(MEEPBPJJGMN, DLOOECOBGDA));
		for (int i = 0; i < KDHMKDKBGIH; i++)
		{
			float num = GNHKKJFEPOB[i];
			if (MEEPBPJJGMN > num && i < KDHMKDKBGIH - 1)
			{
				MEEPBPJJGMN -= num;
				continue;
			}
			float pPDLJJFAFBK = NOIEAIHMNGO(i, MEEPBPJJGMN);
			KKOBJKGNBKG(i, pPDLJJFAFBK, out OPADFCOKLIM, out OKNEOPAPHGO);
			return;
		}
		KKOBJKGNBKG(KDHMKDKBGIH - 1, 1f, out OPADFCOKLIM, out OKNEOPAPHGO);
	}

	private void CDIFPDKKLGF()
	{
		if (m_Knots == null)
		{
			m_Knots = new List<SplineKnot>();
		}
		if (m_Knots.Count == 0)
		{
			m_Knots.Add(CHEAKHNHDKK(new Vector3(-1.5f, 0f, 0f), Vector3.left));
			m_Knots.Add(CHEAKHNHDKK(new Vector3(1.5f, 0f, 0f), Vector3.right));
		}
		if (m_Knots.Count == 1)
		{
			m_Knots.Add(CHEAKHNHDKK(m_Knots.get_Item(0).position + Vector3.right * 2f, Vector3.right));
		}
	}

	private void EFNKABBDJLN()
	{
		IPMOEKJNBNN = true;
		if (DMHBIJDDLPH != null)
		{
			DMHBIJDDLPH();
		}
	}

	private void JAIPCDOBMON(int LGNNNAHDDKO, float LMPKNNDBFFF, out Vector3 OPADFCOKLIM, out Vector3 OKNEOPAPHGO)
	{
		int index = JBCCPINAEKL(LGNNNAHDDKO);
		SplineKnot splineKnot = m_Knots.get_Item(LGNNNAHDDKO);
		SplineKnot splineKnot2 = m_Knots.get_Item(index);
		float num = 1f - LMPKNNDBFFF;
		float num2 = num * num;
		float num3 = LMPKNNDBFFF * LMPKNNDBFFF;
		OPADFCOKLIM = num2 * num * splineKnot.position + 3f * num2 * LMPKNNDBFFF * (splineKnot.position + splineKnot.tangentOut) + 3f * num * num3 * (splineKnot2.position + splineKnot2.tangentIn) + num3 * LMPKNNDBFFF * splineKnot2.position;
		OKNEOPAPHGO = 3f * num2 * splineKnot.tangentOut + 6f * num * LMPKNNDBFFF * (splineKnot2.position + splineKnot2.tangentIn - (splineKnot.position + splineKnot.tangentOut)) + 3f * num3 * -splineKnot2.tangentIn;
		if (OKNEOPAPHGO.sqrMagnitude < 0.0001f)
		{
			OKNEOPAPHGO = (splineKnot2.position - splineKnot.position).normalized;
		}
		else
		{
			OKNEOPAPHGO.Normalize();
		}
	}

	private void OnValidate()
	{
		CDIFPDKKLGF();
		if (m_Closed && m_Knots.Count < 3)
		{
			m_Closed = false;
		}
		EFNKABBDJLN();
	}

	public void NNANHFAGKBI(float KDAAMAMAICA, out Vector3 OPADFCOKLIM, out Vector3 OKNEOPAPHGO)
	{
		if (KDHMKDKBGIH == 0)
		{
			OPADFCOKLIM = Vector3.zero;
			OKNEOPAPHGO = Vector3.right;
			return;
		}
		KDAAMAMAICA = ((!m_Closed) ? Mathf.Clamp01(KDAAMAMAICA) : Mathf.Repeat(KDAAMAMAICA, 1f));
		float num = KDAAMAMAICA * (float)KDHMKDKBGIH;
		int num2 = Mathf.FloorToInt(num);
		float pPDLJJFAFBK = num - (float)num2;
		if (num2 >= KDHMKDKBGIH)
		{
			num2 = KDHMKDKBGIH - 1;
			pPDLJJFAFBK = 1f;
		}
		KKOBJKGNBKG(num2, pPDLJJFAFBK, out OPADFCOKLIM, out OKNEOPAPHGO);
	}

	private void FBINOPFKEIO(int LGNNNAHDDKO, Vector3 AIKBEILBMJH, out float PPDLJJFAFBK, out Vector3 OPADFCOKLIM, out Vector3 OKNEOPAPHGO, out float DFFCOOBJIPL)
	{
		int index = JBCCPINAEKL(LGNNNAHDDKO);
		Vector3 position = m_Knots.get_Item(LGNNNAHDDKO).position;
		Vector3 position2 = m_Knots.get_Item(index).position;
		Vector3 rhs = position2 - position;
		float sqrMagnitude = rhs.sqrMagnitude;
		if (sqrMagnitude <= 0.0001f)
		{
			PPDLJJFAFBK = 0f;
			OPADFCOKLIM = position;
			OKNEOPAPHGO = Vector3.right;
			DFFCOOBJIPL = (AIKBEILBMJH - position).sqrMagnitude;
		}
		else
		{
			PPDLJJFAFBK = Mathf.Clamp01(Vector3.Dot(AIKBEILBMJH - position, rhs) / sqrMagnitude);
			OPADFCOKLIM = Vector3.Lerp(position, position2, PPDLJJFAFBK);
			OKNEOPAPHGO = rhs.normalized;
			DFFCOOBJIPL = (OPADFCOKLIM - AIKBEILBMJH).sqrMagnitude;
		}
	}

	public int FBOCDCKDPAP()
	{
		Vector3 oPADFCOKLIM = Vector3.zero;
		Vector3 mAFGBGEHLBJ = Vector3.right;
		if (m_Knots.Count > 0)
		{
			SplineKnot splineKnot = m_Knots.get_Item(m_Knots.Count - 1);
			Vector3 tangentOut = splineKnot.tangentOut;
			if (tangentOut.sqrMagnitude >= 0.0001f)
			{
				mAFGBGEHLBJ = tangentOut.normalized;
				oPADFCOKLIM = splineKnot.position + tangentOut;
			}
			else if (m_Knots.Count == 1)
			{
				oPADFCOKLIM = splineKnot.position + Vector3.right * 2f;
			}
			else
			{
				Vector3 vector = splineKnot.position - m_Knots.get_Item(m_Knots.Count - 2).position;
				if (vector.sqrMagnitude < 0.0001f)
				{
					vector = Vector3.right;
				}
				mAFGBGEHLBJ = vector.normalized;
				oPADFCOKLIM = splineKnot.position + vector;
			}
		}
		m_Knots.Add(CHEAKHNHDKK(oPADFCOKLIM, mAFGBGEHLBJ));
		if (m_Closed && m_Knots.Count < 3)
		{
			m_Closed = false;
		}
		EFNKABBDJLN();
		return m_Knots.Count - 1;
	}

	private float NOIEAIHMNGO(int LGNNNAHDDKO, float MEEPBPJJGMN)
	{
		DistanceSample[] array = MIMJHODCGCE[LGNNNAHDDKO];
		if (array == null || array.Length == 0)
		{
			return 0f;
		}
		if (MEEPBPJJGMN <= 0f)
		{
			return 0f;
		}
		int num = array.Length - 1;
		if (MEEPBPJJGMN >= array[num].distance)
		{
			return 1f;
		}
		for (int i = 1; i < array.Length; i++)
		{
			if (!(MEEPBPJJGMN > array[i].distance))
			{
				DistanceSample distanceSample = array[i - 1];
				DistanceSample distanceSample2 = array[i];
				float num2 = distanceSample2.distance - distanceSample.distance;
				if (num2 <= 0.0001f)
				{
					return distanceSample2.time;
				}
				float t = (MEEPBPJJGMN - distanceSample.distance) / num2;
				return Mathf.Lerp(distanceSample.time, distanceSample2.time, t);
			}
		}
		return 1f;
	}

	public Vector3 GNGLOGNENCG(float KDAAMAMAICA)
	{
		NNANHFAGKBI(KDAAMAMAICA, out var OPADFCOKLIM, out var _);
		return OPADFCOKLIM;
	}

	public SplineKnot JLEGNFINDGP(int JFDBEBMJNEE)
	{
		return m_Knots.get_Item(JFDBEBMJNEE);
	}

	private Bounds CHDMDNIFIAB(List<PEBPMIKCEND> MGGAMAAKFEI)
	{
		if (MGGAMAAKFEI == null || MGGAMAAKFEI.Count == 0)
		{
			return new Bounds(Vector3.zero, Vector3.zero);
		}
		Bounds result = new Bounds(MGGAMAAKFEI.get_Item(0).OPADFCOKLIM, Vector3.zero);
		float num = 0f;
		for (int i = 1; i < MGGAMAAKFEI.Count; i++)
		{
			result.Encapsulate(MGGAMAAKFEI.get_Item(i).OPADFCOKLIM);
			float num2 = Vector3.Distance(MGGAMAAKFEI.get_Item(i - 1).OPADFCOKLIM, MGGAMAAKFEI.get_Item(i).OPADFCOKLIM);
			float num3 = Mathf.Max(0.01f, num2 * 0.0025f);
			if (num3 > num)
			{
				num = num3;
			}
		}
		if (num > 0f)
		{
			result.Expand(num * 2f);
		}
		return result;
	}

	private void HGBHNIMBOGB(int LGNNNAHDDKO, float LMPKNNDBFFF, out Vector3 OPADFCOKLIM, out Vector3 OKNEOPAPHGO)
	{
		Vector3 vector = JLPLDFHCLPG(LGNNNAHDDKO - 1);
		Vector3 vector2 = JLPLDFHCLPG(LGNNNAHDDKO);
		Vector3 vector3 = JLPLDFHCLPG(LGNNNAHDDKO + 1);
		Vector3 vector4 = JLPLDFHCLPG(LGNNNAHDDKO + 2);
		float num = LMPKNNDBFFF * LMPKNNDBFFF;
		float num2 = num * LMPKNNDBFFF;
		OPADFCOKLIM = 0.5f * (2f * vector2 + (-vector + vector3) * LMPKNNDBFFF + (2f * vector - 5f * vector2 + 4f * vector3 - vector4) * num + (-vector + 3f * vector2 - 3f * vector3 + vector4) * num2);
		OKNEOPAPHGO = 0.5f * (-vector + vector3 + 2f * (2f * vector - 5f * vector2 + 4f * vector3 - vector4) * LMPKNNDBFFF + 3f * (-vector + 3f * vector2 - 3f * vector3 + vector4) * num);
		if (OKNEOPAPHGO.sqrMagnitude < 0.0001f)
		{
			OKNEOPAPHGO = (vector3 - vector2).normalized;
		}
		else
		{
			OKNEOPAPHGO.Normalize();
		}
	}

	public Bounds JJONKGGKLEB(int LGNNNAHDDKO)
	{
		LMHIFOFFFDH();
		if (LGNNNAHDDKO < 0 || LGNNNAHDDKO >= KDHMKDKBGIH || DLJOLHAGPJK == null)
		{
			return new Bounds(Vector3.zero, Vector3.zero);
		}
		return DLJOLHAGPJK[LGNNNAHDDKO];
	}

	private static double CBMMNJHIOLH(Vector3 ACCGGGPIHAM, Vector3 FMDHHEJLPML)
	{
		return Math.Sqrt(AECICLFIDNO(ACCGGGPIHAM, FMDHHEJLPML));
	}

	public bool OHHOMPLIHEK(int LGNNNAHDDKO, int MGPBJLOKLKA, out float LMPKNNDBFFF, out float MEEPBPJJGMN, out Vector3 OPADFCOKLIM, out Vector3 OKNEOPAPHGO)
	{
		LMPKNNDBFFF = 0f;
		MEEPBPJJGMN = 0f;
		OPADFCOKLIM = Vector3.zero;
		OKNEOPAPHGO = Vector3.right;
		LMHIFOFFFDH();
		if (LGNNNAHDDKO < 0 || LGNNNAHDDKO >= KDHMKDKBGIH || MIMJHODCGCE == null)
		{
			return false;
		}
		DistanceSample[] array = MIMJHODCGCE[LGNNNAHDDKO];
		if (array == null || MGPBJLOKLKA < 0 || MGPBJLOKLKA >= array.Length)
		{
			return false;
		}
		DistanceSample distanceSample = array[MGPBJLOKLKA];
		LMPKNNDBFFF = distanceSample.time;
		MEEPBPJJGMN = distanceSample.distance;
		KKOBJKGNBKG(LGNNNAHDDKO, LMPKNNDBFFF, out OPADFCOKLIM, out OKNEOPAPHGO);
		return true;
	}

	private void LMHIFOFFFDH()
	{
		if (!IPMOEKJNBNN)
		{
			return;
		}
		int num = KDHMKDKBGIH;
		if (num <= 0)
		{
			DLOOECOBGDA = 0f;
			GNHKKJFEPOB = null;
			MIMJHODCGCE = null;
			DLJOLHAGPJK = null;
			KMCIGGBAIDO = new Bounds(Vector3.zero, Vector3.zero);
			IPMOEKJNBNN = false;
			return;
		}
		if (GNHKKJFEPOB == null || GNHKKJFEPOB.Length != num)
		{
			GNHKKJFEPOB = new float[num];
		}
		if (MIMJHODCGCE == null || MIMJHODCGCE.Length != num)
		{
			MIMJHODCGCE = new DistanceSample[num][];
		}
		if (DLJOLHAGPJK == null || DLJOLHAGPJK.Length != num)
		{
			DLJOLHAGPJK = new Bounds[num];
		}
		int num2 = 0;
		double num3 = 0.0;
		Bounds bounds = default;
		bool flag = false;
		for (int i = 0; i < num; i++)
		{
			MIMJHODCGCE[i] = OFKKJONOOOH(i, out var DIDGGOPGKLJ, out var HGMPMHGOEIA);
			GNHKKJFEPOB[i] = BPDDLAIPGOK(DIDGGOPGKLJ);
			DLJOLHAGPJK[i] = HGMPMHGOEIA;
			num3 += (double)GNHKKJFEPOB[i];
			num2 += MIMJHODCGCE[i]?.Length ?? 0;
			if (!flag)
			{
				bounds = HGMPMHGOEIA;
				flag = true;
			}
			else
			{
				bounds.Encapsulate(HGMPMHGOEIA.min);
				bounds.Encapsulate(HGMPMHGOEIA.max);
			}
		}
		DLOOECOBGDA = BPDDLAIPGOK(num3);
		PNGCACNAAKM = num2;
		KMCIGGBAIDO = (flag ? bounds : new Bounds(Vector3.zero, Vector3.zero));
		IPMOEKJNBNN = false;
	}
}
