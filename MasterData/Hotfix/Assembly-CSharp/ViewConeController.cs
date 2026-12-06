using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using DG.Tweening;
using FogOfWarRenderer;
using UnityEngine;

public class ViewConeController : MonoBehaviour
{
	public enum LAMHGCIHFPG
	{
		Standard,
		Alert
	}

	[CompilerGenerated]
	private sealed class NIAJECBGECH
	{
		public float intensity;

		public ViewConeController _003C_003E4__this;

		internal void FEGEKNPPDCB()
		{
			_003C_003E4__this.BGIMEOIEOCB.SetFloat(JAJMPEFEFIO, intensity);
			_003C_003E4__this.CIGNDKLODPN.SetFloat(JAJMPEFEFIO, intensity);
		}

		internal float ADENJBKHHKK()
		{
			return intensity;
		}

		public NIAJECBGECH()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void ONNECFKJENF(float x)
		{
			intensity = x;
		}
	}

	[CompilerGenerated]
	private sealed class PFILINEOABC
	{
		public float angle;

		public ViewConeController _003C_003E4__this;

		internal void KCANAOBMBPK()
		{
			_003C_003E4__this.BGIMEOIEOCB.SetFloat(PCAAFFDLIIB, angle);
			_003C_003E4__this.CIGNDKLODPN.SetFloat(PCAAFFDLIIB, angle);
		}

		internal void ENFDKGCBJPC(float x)
		{
			angle = x;
		}

		internal float OEDNOMACANG()
		{
			return angle;
		}

		public PFILINEOABC()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	[CompilerGenerated]
	private sealed class CCEFBCKGOMP
	{
		public float angle;

		public ViewConeController _003C_003E4__this;

		public CCEFBCKGOMP()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void EAHPOPMIJOA(float x)
		{
			angle = x;
		}

		internal float POCEEGCNPHI()
		{
			return angle;
		}

		internal void JCEGJACJIKC()
		{
			_003C_003E4__this.BGIMEOIEOCB.SetFloat(PCAAFFDLIIB, angle);
			_003C_003E4__this.CIGNDKLODPN.SetFloat(PCAAFFDLIIB, angle);
			float value = (1f - angle) * 0.3f + 1f;
			_003C_003E4__this.BGIMEOIEOCB.SetFloat(JAJMPEFEFIO, value);
			_003C_003E4__this.CIGNDKLODPN.SetFloat(JAJMPEFEFIO, value);
		}
	}

	[CompilerGenerated]
	private sealed class MMFGPIIAHLM : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ViewConeController _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public MMFGPIIAHLM(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			ViewConeController viewConeController = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				viewConeController.GICHBKLAIOE = true;
				return false;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[SerializeField]
	private float m_Radius;

	[Range(1f, 360f)]
	public float m_MeshAngle;

	private float BHJBCKEOBEN;

	public float m_Resolution;

	public float m_Height;

	private int MMLAEKGIBHM;

	private bool GICHBKLAIOE;

	private SectorFieldOfViewData DNBJDNHILOC;

	private MeshFilter EBGPNMOJGMC;

	private Mesh NGBJOKLFCDG;

	private Mesh GAJJANJIOOG;

	private Mesh NPMEMEFHPMP;

	private Mesh FGAJJDGGGIL;

	private MeshRenderer LJNHDOOCNNK;

	private Material BGIMEOIEOCB;

	private Material CIGNDKLODPN;

	private Transform ANHHPMBKOPN;

	private float IEMDDDEGAAP;

	private List<TileEdge> AMAJMOAPPKJ;

	private SortedList<float, Vector2> FLMHLMIJBFF;

	private List<Vector3> HGCAFIMJFKF;

	private bool DFNMOOEKFEK;

	private Vector2 ELMGIONGCIE;

	private Vector3 NIAKMLFMAPG;

	private float ABOLBFKLNJJ;

	private static int DAJOIAOJIDF = Shader.PropertyToID("_AlertNum");

	private static int PCAAFFDLIIB = Shader.PropertyToID("_ConeLerp");

	private static int OOLPOBFOOLH = Shader.PropertyToID("_ConeMax");

	private static int OJLCFJIFIGC = Shader.PropertyToID("_ConeAngle");

	private static int EOELIOOCAAO = Shader.PropertyToID("_Forward");

	private static int JAJMPEFEFIO = Shader.PropertyToID("_AttackColorIntensity");

	private static int LLNJNFDNBGA = Shader.PropertyToID("_StencilMask");

	private static int HILMJMBJFCA = Shader.PropertyToID("_StencilRef");

	private static int FIEKDECHBGA = Shader.PropertyToID("_BaseColor");

	private static int JNOHKLLOCJN = Shader.PropertyToID("_BorderColor");

	private bool DMEGMLIDEOP;

	private bool FFDJKLBCKPK;

	private bool OMFACNLIBLI;

	private List<Vector2> IPFMAEBPKIL;

	private List<bool> BBCLNCHEAEH;

	private SortedList<float, List<IMCPGEEEGPK>> PNKPALPPABM;

	private Dictionary<BoxCollider2D, float> MFLCFIBEKLC;

	private List<SortedList<float, Vector2>> GPFCBOECNCC;

	private List<SortedList<float, Vector2>> APNFBCGOINH;

	private static IKJNLJPBELE FNJFHPOIICG = new IKJNLJPBELE(BCDLNCIFJNA.Half, 63, 61);

	private static IKJNLJPBELE KFAOLICJEGB = new IKJNLJPBELE((BCDLNCIFJNA)5, 37, 32);

	private static IKJNLJPBELE HHLGJIECFKK = new IKJNLJPBELE(BCDLNCIFJNA.HighlandHalf, 56, 40);

	public static int m_PoolCapacity = 64;

	public static global::CBJBMMNFNCJ<SortedList<float, Vector2>> m_Vector2FloatDicPool = new global::CBJBMMNFNCJ<SortedList<float, Vector2>>(m_PoolCapacity);

	private LAMHGCIHFPG DELECJICAMJ;

	private Color DGHGHCHGFKP;

	private Color NMCNIOCNANI;

	public Color m_AlertTypeColor;

	public Color m_AlertTypeBorderColor;

	private Plane[] LJKLEEINJKC = new Plane[6];

	private Camera NKAPEHMHMDB;

	private int FPPHKDONOOD;

	private float NBJPBHMJMPO = 1f;

	private bool OCOLFHMCPGD;

	private bool HPMCPMEHLBE;

	private List<int> PCEIOIMBHOJ = new List<int>(1024);

	private List<Vector3> LMKLHJIPCCJ = new List<Vector3>(512);

	private Vector2 FKBMOEGDCBJ = new Vector2(0f, 0f);

	private Vector2 GFMBHEKOAPO = new Vector2(1f, 1f);

	public float EAEOCKOMKAO
	{
		get
		{
			return m_Radius;
		}
		set
		{
			if (m_Radius != value && DMEGMLIDEOP)
			{
				if (!(ANHHPMBKOPN == null))
				{
					m_Radius = value;
					Vector3 vector = new Vector3(transform.position.x, 0f, transform.position.z);
					Vector2 vector2 = new Vector2(ANHHPMBKOPN.forward.x, ANHHPMBKOPN.forward.z);
					IKAMGBJGDDH(vector2);
					FFDJKLBCKPK = ANHHPMBKOPN.position.y > 2.9f;
					DNBJDNHILOC.position = vector;
					DNBJDNHILOC.forward = vector2;
					DNBJDNHILOC.degrees = m_MeshAngle;
					DNBJDNHILOC.radius = m_Radius;
					CHJPHCPOKLO(vector, vector2);
				}
			}
			else
			{
				m_Radius = value;
			}
		}
	}

	public float FLLJHEEJKEK
	{
		get
		{
			return BHJBCKEOBEN;
		}
		set
		{
			if (BHJBCKEOBEN != value && DMEGMLIDEOP)
			{
				if (!(ANHHPMBKOPN == null))
				{
					BHJBCKEOBEN = value;
					Vector3 vector = new Vector3(transform.position.x, 0f, transform.position.z);
					Vector2 vector2 = new Vector2(ANHHPMBKOPN.forward.x, ANHHPMBKOPN.forward.z);
					IKAMGBJGDDH(vector2);
					FFDJKLBCKPK = ANHHPMBKOPN.position.y > 2.9f;
					DNBJDNHILOC.position = vector;
					DNBJDNHILOC.forward = vector2;
					DNBJDNHILOC.degrees = m_MeshAngle;
					DNBJDNHILOC.radius = m_Radius;
					CHJPHCPOKLO(vector, vector2);
				}
			}
			else
			{
				BHJBCKEOBEN = value;
			}
		}
	}

	public void LPGHBBNLIFA(Transform LMCLLHKLKJH)
	{
		if (LMCLLHKLKJH == null)
		{
			UnityEngine.Debug.LogError("视锥初始化失败(1.传入Trans为空, 2.未传入/传入manager为空)");
			return;
		}
		ANHHPMBKOPN = LMCLLHKLKJH;
		Vector2 forward = new Vector2(ANHHPMBKOPN.forward.x, ANHHPMBKOPN.forward.z);
		if (!DMEGMLIDEOP)
		{
			if (!TryGetComponent<MeshFilter>(out EBGPNMOJGMC))
			{
				EBGPNMOJGMC = gameObject.AddComponent<MeshFilter>();
			}
			NGBJOKLFCDG = new Mesh();
			NGBJOKLFCDG.name = "ViewCone";
			EBGPNMOJGMC.mesh = NGBJOKLFCDG;
			GAJJANJIOOG = new Mesh();
			GAJJANJIOOG.name = "HalfVisiable";
			NPMEMEFHPMP = new Mesh();
			NPMEMEFHPMP.name = "Highland";
			FGAJJDGGGIL = new Mesh();
			FGAJJDGGGIL.name = "HighlandHalf";
			transform.GetChild(0).GetComponent<MeshFilter>().mesh = GAJJANJIOOG;
			transform.GetChild(1).GetComponent<MeshFilter>().mesh = NPMEMEFHPMP;
			transform.GetChild(2).GetComponent<MeshFilter>().mesh = FGAJJDGGGIL;
			GICHBKLAIOE = false;
			TryGetComponent<MeshRenderer>(out LJNHDOOCNNK);
			BGIMEOIEOCB = LJNHDOOCNNK.material;
			CIGNDKLODPN = transform.GetChild(0).GetComponent<MeshRenderer>().material;
			transform.GetChild(1).GetComponent<MeshRenderer>().material = BGIMEOIEOCB;
			transform.GetChild(2).GetComponent<MeshRenderer>().material = CIGNDKLODPN;
			DGHGHCHGFKP = BGIMEOIEOCB.GetColor(FIEKDECHBGA);
			NMCNIOCNANI = BGIMEOIEOCB.GetColor(JNOHKLLOCJN);
			AMAJMOAPPKJ = new List<TileEdge>(512);
			HGCAFIMJFKF = new List<Vector3>(512);
			FLMHLMIJBFF = new SortedList<float, Vector2>(512);
			DMEGMLIDEOP = true;
			DNBJDNHILOC = new SectorFieldOfViewData(new Vector3(transform.position.x, 0f, transform.position.z), m_Radius, 175f, forward);
			PNKPALPPABM = new SortedList<float, List<IMCPGEEEGPK>>(512);
			MFLCFIBEKLC = new Dictionary<BoxCollider2D, float>(16);
			GPFCBOECNCC = new List<SortedList<float, Vector2>>(512);
			APNFBCGOINH = new List<SortedList<float, Vector2>>(512);
			IPFMAEBPKIL = new List<Vector2>(256);
			BBCLNCHEAEH = new List<bool>(128);
			NKAPEHMHMDB = Camera.main;
			FPPHKDONOOD = 0;
			NBJPBHMJMPO = 1f;
			OCOLFHMCPGD = false;
		}
		else
		{
			DNBJDNHILOC.position = new Vector3(transform.position.x, 0f, transform.position.z);
			DNBJDNHILOC.radius = m_Radius;
			DNBJDNHILOC.degrees = m_MeshAngle;
			DNBJDNHILOC.forward = forward;
		}
		NIAKMLFMAPG = Vector3.down * 3f;
		ELMGIONGCIE = Vector2.zero;
	}

	[IteratorStateMachine(typeof(MMFGPIIAHLM))]
	private IEnumerator HLPFJPFDPNB()
	{
		//yield-return decompiler failed: Could not find currentField
		return new MMFGPIIAHLM(0)
		{
			_003C_003E4__this = this
		};
	}

	private void CHJPHCPOKLO(Vector3 KBMIOPOODDH, Vector2 KJHBGFCCFCE)
	{
		if (!(m_Radius < 0.01f))
		{
			ABOLBFKLNJJ = m_Radius;
			ELMGIONGCIE = KJHBGFCCFCE;
			NIAKMLFMAPG = KBMIOPOODDH;
			IEMDDDEGAAP = Mathf.Atan2(ELMGIONGCIE.y, ELMGIONGCIE.x);
			DFNMOOEKFEK = false;
			FGLFIKNKIOL(DNBJDNHILOC.degrees);
			float num = Mathf.Sin((180f - DNBJDNHILOC.degrees) * 0.5f * ((float)Math.PI / 180f));
			DFNMOOEKFEK = Mathf.Abs(KJHBGFCCFCE.y) > num;
			NGBJOKLFCDG.Clear();
			GAJJANJIOOG.Clear();
			NPMEMEFHPMP.Clear();
			FGAJJDGGGIL.Clear();
			if (FFDJKLBCKPK)
			{
				PBNNEPJBKJN(KBMIOPOODDH, KFAOLICJEGB, NPMEMEFHPMP, FGAJJDGGGIL);
				PBNNEPJBKJN(KBMIOPOODDH, HHLGJIECFKK, NGBJOKLFCDG, GAJJANJIOOG, 3f);
			}
			else
			{
				PBNNEPJBKJN(KBMIOPOODDH, FNJFHPOIICG, NGBJOKLFCDG, GAJJANJIOOG);
			}
		}
	}

	private bool EJKHHEEKOGL(float BEHMKEPMCJI)
	{
		if (HGCAFIMJFKF.Count != 0)
		{
			for (int i = 0; i < HGCAFIMJFKF.Count; i++)
			{
				if (HGCAFIMJFKF.get_Item(i).z > 0f)
				{
					if (BEHMKEPMCJI > HGCAFIMJFKF.get_Item(i).x || BEHMKEPMCJI < HGCAFIMJFKF.get_Item(i).y)
					{
						return true;
					}
				}
				else if (BEHMKEPMCJI < HGCAFIMJFKF.get_Item(i).x && BEHMKEPMCJI > HGCAFIMJFKF.get_Item(i).y)
				{
					return true;
				}
			}
		}
		return false;
	}

	private void IKAMGBJGDDH(Vector2 KJHBGFCCFCE)
	{
		BGIMEOIEOCB.SetFloat(OJLCFJIFIGC, BHJBCKEOBEN);
		CIGNDKLODPN.SetFloat(OJLCFJIFIGC, BHJBCKEOBEN);
		BGIMEOIEOCB.SetFloat(OOLPOBFOOLH, m_Radius);
		CIGNDKLODPN.SetFloat(OOLPOBFOOLH, m_Radius);
		BGIMEOIEOCB.SetVector(EOELIOOCAAO, KJHBGFCCFCE);
		CIGNDKLODPN.SetVector(EOELIOOCAAO, KJHBGFCCFCE);
	}

	private Vector2 LIIBHGOKEOG(Vector3 DPAELDAPDIF)
	{
		return new Vector2(DPAELDAPDIF.x, DPAELDAPDIF.z);
	}

	private void PBNNEPJBKJN(Vector3 KBMIOPOODDH, IKJNLJPBELE DCNCKLOKFJM, Mesh CEMFPDKCEDH, Mesh FCOIBEODECM, float KLCPEBDGJAM = 0f)
	{
		foreach (KeyValuePair<float, List<IMCPGEEEGPK>> item3 in PNKPALPPABM)
		{
			BBAGBMPPMHN.CELBFAJHPFO.GCOIBHGFMOC(item3.Value);
		}
		PNKPALPPABM.Clear();
		FLMHLMIJBFF.Clear();
		OCOLFHMCPGD = !OCOLFHMCPGD;
		DMAIBPDOCDD.ECDIGPCFGFD.PMPMMIOBJKJ(FLMHLMIJBFF, IPFMAEBPKIL, DNBJDNHILOC, PNKPALPPABM, MFLCFIBEKLC, DCNCKLOKFJM, IEMDDDEGAAP, BBCLNCHEAEH, OCOLFHMCPGD);
		foreach (SortedList<float, Vector2> item4 in GPFCBOECNCC)
		{
			m_Vector2FloatDicPool.GCOIBHGFMOC(item4);
		}
		foreach (SortedList<float, Vector2> item5 in APNFBCGOINH)
		{
			m_Vector2FloatDicPool.GCOIBHGFMOC(item5);
		}
		MFLCFIBEKLC.Clear();
		GPFCBOECNCC.Clear();
		APNFBCGOINH.Clear();
		SortedList<float, Vector2> item = null;
		SortedList<float, Vector2> item2 = null;
		OMFACNLIBLI = false;
		for (int i = 0; i < PNKPALPPABM.Count; i++)
		{
			List<IMCPGEEEGPK> list = PNKPALPPABM.Values.get_Item(i);
			SortedList<float, Vector2> sortedList = m_Vector2FloatDicPool.KIOMHMGBHLJ();
			SortedList<float, Vector2> sortedList2 = m_Vector2FloatDicPool.KIOMHMGBHLJ();
			bool flag = false;
			foreach (IMCPGEEEGPK item6 in list)
			{
				if (!sortedList.ContainsKey(item6.PDEGCNKGNBH))
				{
					if (sortedList.Count == 0 || item6.PDEGCNKGNBH - sortedList.First().Key < (float)Math.PI)
					{
						sortedList.Add(item6.PDEGCNKGNBH, item6.IKCBLHCEDCG);
						sortedList2.Add(item6.PDEGCNKGNBH, item6.MAMPKFLKPEB);
						continue;
					}
					GPFCBOECNCC.Add(sortedList);
					APNFBCGOINH.Add(sortedList2);
					sortedList = m_Vector2FloatDicPool.KIOMHMGBHLJ();
					sortedList2 = m_Vector2FloatDicPool.KIOMHMGBHLJ();
					item = sortedList;
					item2 = sortedList2;
					sortedList.Add(item6.PDEGCNKGNBH, item6.IKCBLHCEDCG);
					sortedList2.Add(item6.PDEGCNKGNBH, item6.MAMPKFLKPEB);
					flag = true;
					OMFACNLIBLI = true;
				}
			}
			if (!flag)
			{
				GPFCBOECNCC.Add(sortedList);
				APNFBCGOINH.Add(sortedList2);
			}
		}
		if (OMFACNLIBLI)
		{
			GPFCBOECNCC.Add(item);
			APNFBCGOINH.Add(item2);
		}
		FMDELILNLAE(KBMIOPOODDH, m_Height + KLCPEBDGJAM, CEMFPDKCEDH);
		AJAACINOBPB(KBMIOPOODDH, m_Height + KLCPEBDGJAM, FCOIBEODECM);
	}

	private void FGLFIKNKIOL(float PHJLPJCKEIB)
	{
		float num = 1f;
		num *= Mathf.Min(m_Radius * 0.25f, 1f);
		NBJPBHMJMPO = num;
		int num2 = Mathf.RoundToInt(PHJLPJCKEIB * m_Resolution * NBJPBHMJMPO);
		float num3 = PHJLPJCKEIB / (float)num2;
		float y = ANHHPMBKOPN.eulerAngles.y;
		IPFMAEBPKIL.Clear();
		for (int i = 0; i < num2 + 1; i++)
		{
			IPFMAEBPKIL.Add(IJMEADNDOBL(y + PHJLPJCKEIB / 2f - num3 * (float)i, OBHLBJGAKFG: true) * m_Radius);
		}
		if (FPPHKDONOOD != num2 + 1)
		{
			FPPHKDONOOD = num2 + 1;
			BBCLNCHEAEH.Clear();
			for (int j = 0; j < FPPHKDONOOD; j++)
			{
				BBCLNCHEAEH.Add(item: false);
			}
		}
	}

	private void AJAACINOBPB(Vector3 JNLDMJGCKEP, float KLCPEBDGJAM, Mesh CEMFPDKCEDH)
	{
		if (GPFCBOECNCC.Count == 0)
		{
			return;
		}
		int num = 0;
		float num2 = 10f;
		float num3 = m_MeshAngle * ((float)Math.PI / 180f) * 1.1f / (float)Mathf.RoundToInt(m_MeshAngle * m_Resolution * NBJPBHMJMPO);
		for (int i = 0; i < GPFCBOECNCC.Count; i++)
		{
			SortedList<float, Vector2> sortedList = GPFCBOECNCC.get_Item(i);
			if (sortedList.Count < 2)
			{
				continue;
			}
			SortedList<float, Vector2> sortedList2 = APNFBCGOINH.get_Item(i);
			int num4 = sortedList.Count * 2;
			if (i > 0 && Mathf.Abs(sortedList.Keys.get_Item(0) - num2) < num3)
			{
				PCEIOIMBHOJ.Add(num);
				PCEIOIMBHOJ.Add(num - 1);
				PCEIOIMBHOJ.Add(num - 2);
				PCEIOIMBHOJ.Add(num + 1);
				PCEIOIMBHOJ.Add(num - 1);
				PCEIOIMBHOJ.Add(num);
			}
			for (int j = 0; j < num4; j += 2)
			{
				LMKLHJIPCCJ.Add(transform.InverseTransformPoint(BEJCBOBNMIF(sortedList.Values.get_Item(j / 2))) + Vector3.up * KLCPEBDGJAM);
				LMKLHJIPCCJ.Add(transform.InverseTransformPoint(BEJCBOBNMIF(sortedList2.Values.get_Item(j / 2))) + Vector3.up * KLCPEBDGJAM);
				if (j != 0 && sortedList.Keys.get_Item(j / 2) - num2 > num3)
				{
					num2 = sortedList.Keys.get_Item(j / 2);
					continue;
				}
				num2 = sortedList.Keys.get_Item(j / 2);
				if (j > 1)
				{
					PCEIOIMBHOJ.Add(j + num);
					PCEIOIMBHOJ.Add(j - 1 + num);
					PCEIOIMBHOJ.Add(j - 2 + num);
					PCEIOIMBHOJ.Add(j + 1 + num);
					PCEIOIMBHOJ.Add(j - 1 + num);
					PCEIOIMBHOJ.Add(j + num);
				}
			}
			num += num4;
		}
		if (OMFACNLIBLI && m_MeshAngle > 359.999f)
		{
			PCEIOIMBHOJ.Add(0);
			PCEIOIMBHOJ.Add(num - 1);
			PCEIOIMBHOJ.Add(num - 2);
			PCEIOIMBHOJ.Add(1);
			PCEIOIMBHOJ.Add(num - 1);
			PCEIOIMBHOJ.Add(0);
		}
		if (LMKLHJIPCCJ.Count > 0)
		{
			CEMFPDKCEDH.SetVertices(LMKLHJIPCCJ);
			CEMFPDKCEDH.SetTriangles(PCEIOIMBHOJ, 0);
			CEMFPDKCEDH.RecalculateNormals();
		}
		LMKLHJIPCCJ.Clear();
		PCEIOIMBHOJ.Clear();
	}

	private void LFMHOHKKGAF(Vector2 JNLDMJGCKEP, Vector2 KJHBGFCCFCE, float LMELMCFLCHB, float CNNHCBEIJFK)
	{
		if (!EJKHHEEKOGL(LMELMCFLCHB) && !FLMHLMIJBFF.ContainsKey(LMELMCFLCHB))
		{
			float num = Mathf.Atan(CNNHCBEIJFK);
			Vector2 vector = new Vector2(Mathf.Cos(num), Mathf.Sin(num));
			if (Vector2.Dot(vector, KJHBGFCCFCE) > 0f)
			{
				FLMHLMIJBFF.Add(LMELMCFLCHB, vector * m_Radius + JNLDMJGCKEP);
				return;
			}
			num += (float)Math.PI;
			vector = new Vector2(Mathf.Cos(num), Mathf.Sin(num));
			FLMHLMIJBFF.Add(LMELMCFLCHB, vector * m_Radius + JNLDMJGCKEP);
		}
	}

	public void MOADPFEGFNL(LAMHGCIHFPG PAPJDGEPNMB, float HNKEGGPLFMF)
	{
		if (DELECJICAMJ == PAPJDGEPNMB)
		{
			return;
		}
		if (!DMEGMLIDEOP)
		{
			UnityEngine.Debug.LogError("视锥未进行初始化,无法变色!");
			return;
		}
		DELECJICAMJ = PAPJDGEPNMB;
		Color endValue;
		Color endValue2;
		if (DELECJICAMJ == LAMHGCIHFPG.Standard)
		{
			endValue = DGHGHCHGFKP;
			endValue2 = NMCNIOCNANI;
		}
		else
		{
			endValue = m_AlertTypeColor;
			endValue2 = m_AlertTypeBorderColor;
		}
		BGIMEOIEOCB.DOColor(endValue, FIEKDECHBGA, HNKEGGPLFMF);
		CIGNDKLODPN.DOColor(endValue, FIEKDECHBGA, HNKEGGPLFMF);
		BGIMEOIEOCB.DOColor(endValue2, JNOHKLLOCJN, HNKEGGPLFMF);
		CIGNDKLODPN.DOColor(endValue2, JNOHKLLOCJN, HNKEGGPLFMF);
	}

	public void HHJGCPCJEAD(float EHIOHCCOIKB = 1f)
	{
		CCEFBCKGOMP CS_0024_003C_003E8__locals11 = new CCEFBCKGOMP();
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		if (!(BGIMEOIEOCB == null) && !(CIGNDKLODPN == null))
		{
			CS_0024_003C_003E8__locals11.angle = 1f;
			DOTween.To(() => CS_0024_003C_003E8__locals11.angle, (float x) =>
			{
				CS_0024_003C_003E8__locals11.angle = x;
			}, BHJBCKEOBEN * 7E-06f, EHIOHCCOIKB).OnUpdate(() =>
			{
				CS_0024_003C_003E8__locals11._003C_003E4__this.BGIMEOIEOCB.SetFloat(PCAAFFDLIIB, CS_0024_003C_003E8__locals11.angle);
				CS_0024_003C_003E8__locals11._003C_003E4__this.CIGNDKLODPN.SetFloat(PCAAFFDLIIB, CS_0024_003C_003E8__locals11.angle);
				float value = (1f - CS_0024_003C_003E8__locals11.angle) * 0.3f + 1f;
				CS_0024_003C_003E8__locals11._003C_003E4__this.BGIMEOIEOCB.SetFloat(JAJMPEFEFIO, value);
				CS_0024_003C_003E8__locals11._003C_003E4__this.CIGNDKLODPN.SetFloat(JAJMPEFEFIO, value);
			});
		}
	}

	private void FKGFFCFBGND(Vector3 JNLDMJGCKEP, float KLCPEBDGJAM, Mesh CEMFPDKCEDH)
	{
		if (FLMHLMIJBFF.Count == 0)
		{
			return;
		}
		int num = FLMHLMIJBFF.Count + 1;
		KLCPEBDGJAM += 0.6f;
		LMKLHJIPCCJ.Add(transform.InverseTransformPoint(JNLDMJGCKEP) + Vector3.up * KLCPEBDGJAM);
		for (int i = 0; i < num - 1; i++)
		{
			LMKLHJIPCCJ.Add(transform.InverseTransformPoint(BEJCBOBNMIF(FLMHLMIJBFF.Values.get_Item(num - 2 - i))) + Vector3.up * KLCPEBDGJAM);
			if (i < num - 2)
			{
				PCEIOIMBHOJ.Add(0);
				PCEIOIMBHOJ.Add(i + 1);
				PCEIOIMBHOJ.Add(i + 2);
				if (m_MeshAngle <= 359.999f && i == 0)
				{
					PCEIOIMBHOJ.Add(0);
					PCEIOIMBHOJ.Add(i + 1 + num);
					PCEIOIMBHOJ.Add(i + 1);
					PCEIOIMBHOJ.Add(0);
					PCEIOIMBHOJ.Add(num);
					PCEIOIMBHOJ.Add(i + 1 + num);
				}
				if (m_MeshAngle <= 359.999f && i == num - 3)
				{
					PCEIOIMBHOJ.Add(0);
					PCEIOIMBHOJ.Add(i + 2);
					PCEIOIMBHOJ.Add(i + 2 + num);
					PCEIOIMBHOJ.Add(0);
					PCEIOIMBHOJ.Add(i + 2 + num);
					PCEIOIMBHOJ.Add(num);
				}
				PCEIOIMBHOJ.Add(i + 1);
				PCEIOIMBHOJ.Add(i + 1 + num);
				PCEIOIMBHOJ.Add(i + 2 + num);
				PCEIOIMBHOJ.Add(i + 1);
				PCEIOIMBHOJ.Add(i + 2 + num);
				PCEIOIMBHOJ.Add(i + 2);
			}
		}
		if (m_MeshAngle > 359.999f)
		{
			PCEIOIMBHOJ.Add(0);
			PCEIOIMBHOJ.Add(num - 1);
			PCEIOIMBHOJ.Add(1);
			PCEIOIMBHOJ.Add(1);
			PCEIOIMBHOJ.Add(num - 1);
			PCEIOIMBHOJ.Add(2 * num - 1);
			PCEIOIMBHOJ.Add(1);
			PCEIOIMBHOJ.Add(2 * num - 1);
			PCEIOIMBHOJ.Add(num + 1);
		}
		LMKLHJIPCCJ.Add(transform.InverseTransformPoint(JNLDMJGCKEP) + Vector3.up * (KLCPEBDGJAM - 0.6f));
		for (int j = 0; j < num - 1; j++)
		{
			LMKLHJIPCCJ.Add(transform.InverseTransformPoint(BEJCBOBNMIF(FLMHLMIJBFF.Values.get_Item(num - 2 - j))) + Vector3.up * (KLCPEBDGJAM - 0.6f));
		}
		CEMFPDKCEDH.SetVertices(LMKLHJIPCCJ);
		CEMFPDKCEDH.SetTriangles(PCEIOIMBHOJ, 0);
		CEMFPDKCEDH.RecalculateNormals();
		LMKLHJIPCCJ.Clear();
		PCEIOIMBHOJ.Clear();
	}

	public void CEFGOBIHJEA(float HHHDIFJDAFM)
	{
		if (!(BGIMEOIEOCB == null) && !(CIGNDKLODPN == null))
		{
			BGIMEOIEOCB.SetFloat(DAJOIAOJIDF, HHHDIFJDAFM);
			CIGNDKLODPN.SetFloat(DAJOIAOJIDF, HHHDIFJDAFM);
		}
	}

	private Vector3 BEJCBOBNMIF(Vector2 AOFBMHNMJHP)
	{
		return new Vector3(AOFBMHNMJHP.x, 0f, AOFBMHNMJHP.y);
	}

	private void BCFFHNBMMBD(Vector3 JNLDMJGCKEP, Vector2 KJHBGFCCFCE)
	{
		float num = 0.0001f;
		Vector2 jNLDMJGCKEP = LIIBHGOKEOG(JNLDMJGCKEP);
		foreach (Vector3 item in HGCAFIMJFKF)
		{
			if (item.z > 0f)
			{
				LFMHOHKKGAF(jNLDMJGCKEP, KJHBGFCCFCE, item.x - num, item.x);
				LFMHOHKKGAF(jNLDMJGCKEP, KJHBGFCCFCE, item.y + num, item.y);
			}
			else
			{
				LFMHOHKKGAF(jNLDMJGCKEP, KJHBGFCCFCE, item.x + num, item.x);
				LFMHOHKKGAF(jNLDMJGCKEP, KJHBGFCCFCE, item.y - num, item.y);
			}
		}
	}

	private void AGEHKLCLAPC(Vector3 JNLDMJGCKEP)
	{
		float num = 0f;
		for (int i = -1; i < IPFMAEBPKIL.Count - 1; i++)
		{
			int index = ((i != -1) ? i : (IPFMAEBPKIL.Count - 1));
			Vector2 vector = IPFMAEBPKIL.get_Item(index);
			Vector2 value = LIIBHGOKEOG(JNLDMJGCKEP) + vector;
			float num2 = (value.y - JNLDMJGCKEP.z) / (value.x - JNLDMJGCKEP.x);
			if (num * num2 < 0f)
			{
				DFNMOOEKFEK = true;
			}
			num = num2;
			if (!EJKHHEEKOGL(num2) && !FLMHLMIJBFF.ContainsKey(num2))
			{
				FLMHLMIJBFF.Add(num2, value);
			}
		}
	}

	public void OHIPJMGCOBA(Vector3 OEKBDIEELED)
	{
		OEKBDIEELED.y = 0f;
		if ((DNBJDNHILOC.position - OEKBDIEELED).sqrMagnitude < DNBJDNHILOC.radius * DNBJDNHILOC.radius)
		{
			GameRoot.Instance.StartCoroutineSys(HLPFJPFDPNB());
		}
	}

	public void ECCFKMNKGBG(float ACCEFADOMBH = 1f)
	{
		PFILINEOABC CS_0024_003C_003E8__locals8 = new PFILINEOABC();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		if (!(BGIMEOIEOCB == null) && !(CIGNDKLODPN == null))
		{
			CS_0024_003C_003E8__locals8.angle = 0f;
			DOTween.To(() => CS_0024_003C_003E8__locals8.angle, (float x) =>
			{
				CS_0024_003C_003E8__locals8.angle = x;
			}, 1f, ACCEFADOMBH).OnUpdate(() =>
			{
				CS_0024_003C_003E8__locals8._003C_003E4__this.BGIMEOIEOCB.SetFloat(PCAAFFDLIIB, CS_0024_003C_003E8__locals8.angle);
				CS_0024_003C_003E8__locals8._003C_003E4__this.CIGNDKLODPN.SetFloat(PCAAFFDLIIB, CS_0024_003C_003E8__locals8.angle);
			});
		}
	}

	private void OnEnable()
	{
		DMAIBPDOCDD.ECDIGPCFGFD.IMKPMMMANNF(this);
		NKAPEHMHMDB = Camera.main;
		FPPHKDONOOD = 0;
		NBJPBHMJMPO = 1f;
		OCOLFHMCPGD = false;
		HPMCPMEHLBE = false;
	}

	private void KCEMPILBGIO(Vector3 JNLDMJGCKEP, float KLCPEBDGJAM, Mesh CEMFPDKCEDH)
	{
		if (GPFCBOECNCC.Count == 0)
		{
			return;
		}
		int num = 0;
		float num2 = 10f;
		float num3 = m_MeshAngle * ((float)Math.PI / 180f) * 1.01f / (float)Mathf.RoundToInt(m_MeshAngle * m_Resolution * NBJPBHMJMPO);
		for (int i = 0; i < GPFCBOECNCC.Count; i++)
		{
			SortedList<float, Vector2> sortedList = GPFCBOECNCC.get_Item(i);
			if (sortedList.Count < 2)
			{
				continue;
			}
			SortedList<float, Vector2> sortedList2 = APNFBCGOINH.get_Item(i);
			int num4 = sortedList.Count * 4;
			bool flag = false;
			if (i > 0 && Mathf.Abs(sortedList.Keys.get_Item(0) - num2) < num3)
			{
				PCEIOIMBHOJ.RemoveRange(PCEIOIMBHOJ.Count - 6, 6);
				PCEIOIMBHOJ.Add(num);
				PCEIOIMBHOJ.Add(num - 3);
				PCEIOIMBHOJ.Add(num - 4);
				PCEIOIMBHOJ.Add(num + 1);
				PCEIOIMBHOJ.Add(num - 3);
				PCEIOIMBHOJ.Add(num);
				PCEIOIMBHOJ.Add(num + 1);
				PCEIOIMBHOJ.Add(num + 3);
				PCEIOIMBHOJ.Add(num - 3);
				PCEIOIMBHOJ.Add(num - 1);
				PCEIOIMBHOJ.Add(num - 3);
				PCEIOIMBHOJ.Add(num + 3);
				PCEIOIMBHOJ.Add(num - 4);
				PCEIOIMBHOJ.Add(num - 2);
				PCEIOIMBHOJ.Add(num + 2);
				PCEIOIMBHOJ.Add(num);
				PCEIOIMBHOJ.Add(num - 4);
				PCEIOIMBHOJ.Add(num + 2);
				flag = true;
			}
			for (int j = 0; j < num4; j += 4)
			{
				LMKLHJIPCCJ.Add(transform.InverseTransformPoint(BEJCBOBNMIF(sortedList.Values.get_Item(j / 4))) + Vector3.up * (KLCPEBDGJAM + 1.15f));
				LMKLHJIPCCJ.Add(transform.InverseTransformPoint(BEJCBOBNMIF(sortedList2.Values.get_Item(j / 4))) + Vector3.up * (KLCPEBDGJAM + 1.15f));
				LMKLHJIPCCJ.Add(transform.InverseTransformPoint(BEJCBOBNMIF(sortedList.Values.get_Item(j / 4))) + Vector3.up * KLCPEBDGJAM);
				LMKLHJIPCCJ.Add(transform.InverseTransformPoint(BEJCBOBNMIF(sortedList2.Values.get_Item(j / 4))) + Vector3.up * KLCPEBDGJAM);
				if (j != 0 && sortedList.Keys.get_Item(j / 4) - num2 > num3)
				{
					num2 = sortedList.Keys.get_Item(j / 4);
					continue;
				}
				num2 = sortedList.Keys.get_Item(j / 4);
				if (j == 0 && !flag)
				{
					PCEIOIMBHOJ.Add(num);
					PCEIOIMBHOJ.Add(1 + num);
					PCEIOIMBHOJ.Add(2 + num);
					PCEIOIMBHOJ.Add(1 + num);
					PCEIOIMBHOJ.Add(3 + num);
					PCEIOIMBHOJ.Add(2 + num);
				}
				if (j > 1)
				{
					PCEIOIMBHOJ.Add(j + num);
					PCEIOIMBHOJ.Add(j - 3 + num);
					PCEIOIMBHOJ.Add(j - 4 + num);
					PCEIOIMBHOJ.Add(j + 1 + num);
					PCEIOIMBHOJ.Add(j - 3 + num);
					PCEIOIMBHOJ.Add(j + num);
					PCEIOIMBHOJ.Add(j - 1 + num);
					PCEIOIMBHOJ.Add(j - 3 + num);
					PCEIOIMBHOJ.Add(j + 3 + num);
					PCEIOIMBHOJ.Add(j + 3 + num);
					PCEIOIMBHOJ.Add(j - 3 + num);
					PCEIOIMBHOJ.Add(j + 1 + num);
					PCEIOIMBHOJ.Add(j - 4 + num);
					PCEIOIMBHOJ.Add(j - 2 + num);
					PCEIOIMBHOJ.Add(j + 2 + num);
					PCEIOIMBHOJ.Add(j + num);
					PCEIOIMBHOJ.Add(j - 4 + num);
					PCEIOIMBHOJ.Add(j + 2 + num);
				}
			}
			PCEIOIMBHOJ.Add(num + num4 - 1);
			PCEIOIMBHOJ.Add(num + num4 - 4);
			PCEIOIMBHOJ.Add(num + num4 - 2);
			PCEIOIMBHOJ.Add(num + num4 - 1);
			PCEIOIMBHOJ.Add(num + num4 - 3);
			PCEIOIMBHOJ.Add(num + num4 - 4);
			num += num4;
		}
		if (OMFACNLIBLI && m_MeshAngle > 359.999f)
		{
			PCEIOIMBHOJ.RemoveRange(PCEIOIMBHOJ.Count - 6, 6);
			PCEIOIMBHOJ.RemoveRange(0, 6);
			PCEIOIMBHOJ.Add(0);
			PCEIOIMBHOJ.Add(1);
			PCEIOIMBHOJ.Add(num - 4);
			PCEIOIMBHOJ.Add(1);
			PCEIOIMBHOJ.Add(num - 3);
			PCEIOIMBHOJ.Add(num - 4);
			PCEIOIMBHOJ.Add(0);
			PCEIOIMBHOJ.Add(num - 4);
			PCEIOIMBHOJ.Add(2);
			PCEIOIMBHOJ.Add(2);
			PCEIOIMBHOJ.Add(num - 4);
			PCEIOIMBHOJ.Add(num - 2);
			PCEIOIMBHOJ.Add(1);
			PCEIOIMBHOJ.Add(3);
			PCEIOIMBHOJ.Add(num - 3);
			PCEIOIMBHOJ.Add(3);
			PCEIOIMBHOJ.Add(num - 1);
			PCEIOIMBHOJ.Add(num - 3);
		}
		CEMFPDKCEDH.SetVertices(LMKLHJIPCCJ);
		CEMFPDKCEDH.SetTriangles(PCEIOIMBHOJ, 0);
		CEMFPDKCEDH.RecalculateNormals();
		LMKLHJIPCCJ.Clear();
		PCEIOIMBHOJ.Clear();
	}

	private void JIOBDPLJEBO()
	{
		NIAJECBGECH CS_0024_003C_003E8__locals8 = new NIAJECBGECH();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.intensity = 5f;
		DOTween.To(() => CS_0024_003C_003E8__locals8.intensity, (float x) =>
		{
			CS_0024_003C_003E8__locals8.intensity = x;
		}, 1.3f, 0.75f).OnUpdate(() =>
		{
			CS_0024_003C_003E8__locals8._003C_003E4__this.BGIMEOIEOCB.SetFloat(JAJMPEFEFIO, CS_0024_003C_003E8__locals8.intensity);
			CS_0024_003C_003E8__locals8._003C_003E4__this.CIGNDKLODPN.SetFloat(JAJMPEFEFIO, CS_0024_003C_003E8__locals8.intensity);
		});
	}

	public void HMLHJPGAOIF()
	{
	}

	private void OnDisable()
	{
		DMAIBPDOCDD.ECDIGPCFGFD.HHHHPEIDBFM(this);
	}

	private Vector2 IJMEADNDOBL(float DJDHECIDACN, bool OBHLBJGAKFG)
	{
		if (!OBHLBJGAKFG)
		{
			DJDHECIDACN += transform.eulerAngles.y;
		}
		return new Vector2(Mathf.Sin(DJDHECIDACN * ((float)Math.PI / 180f)), Mathf.Cos(DJDHECIDACN * ((float)Math.PI / 180f)));
	}

	private void FixedUpdate()
	{
		if (!DMEGMLIDEOP)
		{
			return;
		}
		Vector3 vector = new Vector3(transform.position.x, 0f, transform.position.z);
		Vector2 vector2 = new Vector2(ANHHPMBKOPN.forward.x, ANHHPMBKOPN.forward.z);
		if (FLLJHEEJKEK > m_MeshAngle)
		{
			FLLJHEEJKEK = m_MeshAngle - 1f;
		}
		IKAMGBJGDDH(vector2);
		DNBJDNHILOC.position = vector;
		DNBJDNHILOC.forward = vector2;
		DNBJDNHILOC.degrees = m_MeshAngle;
		DNBJDNHILOC.radius = m_Radius;
		GeometryUtility.CalculateFrustumPlanes(Camera.main, LJKLEEINJKC);
		if (!GeometryUtility.TestPlanesAABB(bounds: new Bounds(vector, new Vector3(m_Radius * 2f, 0.5f, m_Radius * 2f)), planes: LJKLEEINJKC))
		{
			if (HPMCPMEHLBE)
			{
				NGBJOKLFCDG.Clear();
				GAJJANJIOOG.Clear();
				NPMEMEFHPMP.Clear();
				FGAJJDGGGIL.Clear();
				HPMCPMEHLBE = false;
			}
			return;
		}
		if (!HPMCPMEHLBE)
		{
			GICHBKLAIOE = true;
			HPMCPMEHLBE = true;
		}
		if (m_Radius != ABOLBFKLNJJ || GICHBKLAIOE)
		{
			FFDJKLBCKPK = ANHHPMBKOPN.position.y > 2.9f;
			CHJPHCPOKLO(vector, vector2);
			GICHBKLAIOE = false;
		}
		else if (!((vector - NIAKMLFMAPG).magnitude < 0.02f) || (m_MeshAngle < 360f && !(Vector2.Dot(vector2, ELMGIONGCIE) > Mathf.Cos((m_MeshAngle - BHJBCKEOBEN) * 0.5f * ((float)Math.PI / 180f)))))
		{
			FFDJKLBCKPK = ANHHPMBKOPN.position.y > 2.9f;
			CHJPHCPOKLO(vector, vector2);
		}
	}

	private void FMDELILNLAE(Vector3 JNLDMJGCKEP, float KLCPEBDGJAM, Mesh CEMFPDKCEDH)
	{
		if (FLMHLMIJBFF.Count == 0)
		{
			return;
		}
		int num = FLMHLMIJBFF.Count + 1;
		LMKLHJIPCCJ.Add(transform.InverseTransformPoint(JNLDMJGCKEP) + Vector3.up * KLCPEBDGJAM);
		for (int i = 0; i < num - 1; i++)
		{
			LMKLHJIPCCJ.Add(transform.InverseTransformPoint(BEJCBOBNMIF(FLMHLMIJBFF.Values.get_Item(num - 2 - i))) + Vector3.up * KLCPEBDGJAM);
			if (i < num - 2)
			{
				PCEIOIMBHOJ.Add(0);
				PCEIOIMBHOJ.Add(i + 1);
				PCEIOIMBHOJ.Add(i + 2);
			}
		}
		if (m_MeshAngle > 359.999f)
		{
			PCEIOIMBHOJ.Add(0);
			PCEIOIMBHOJ.Add(num - 1);
			PCEIOIMBHOJ.Add(1);
		}
		CEMFPDKCEDH.SetVertices(LMKLHJIPCCJ);
		CEMFPDKCEDH.SetTriangles(PCEIOIMBHOJ, 0);
		CEMFPDKCEDH.RecalculateNormals();
		LMKLHJIPCCJ.Clear();
		PCEIOIMBHOJ.Clear();
	}
}
