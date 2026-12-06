using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class iTween : MonoBehaviour
{
	private delegate float HNIPGBNODCN(float CONEILLICCH, float JCECOLIPJCB, float DNKINNAGKKE);

	private delegate void DDGFMLKCLAN();

	public enum NCIPIOHCONP
	{
		easeInQuad,
		easeOutQuad,
		easeInOutQuad,
		easeInCubic,
		easeOutCubic,
		easeInOutCubic,
		easeInQuart,
		easeOutQuart,
		easeInOutQuart,
		easeInQuint,
		easeOutQuint,
		easeInOutQuint,
		easeInSine,
		easeOutSine,
		easeInOutSine,
		easeInExpo,
		easeOutExpo,
		easeInOutExpo,
		easeInCirc,
		easeOutCirc,
		easeInOutCirc,
		linear,
		spring,
		easeInBounce,
		easeOutBounce,
		easeInOutBounce,
		easeInBack,
		easeOutBack,
		easeInOutBack,
		easeInElastic,
		easeOutElastic,
		easeInOutElastic,
		punch
	}

	public enum MNHKIPIEMKF
	{
		none,
		loop,
		pingPong
	}

	public enum FLBNHENFFGE
	{
		_Color,
		_SpecColor,
		_Emission,
		_ReflectColor
	}

	public static class FFMHJCCPHLM
	{
		public static float LMPKNNDBFFF = 1f;

		public static float CONEILLICCH = 0f;

		public static float LDFDKFBCNIF = 0f;

		public static FLBNHENFFGE INCJMJJBGHG = FLBNHENFFGE._Color;

		public static MNHKIPIEMKF DNJJFOGOIBO = MNHKIPIEMKF.none;

		public static NCIPIOHCONP NOCBEINBDDK = NCIPIOHCONP.easeOutExpo;

		public static float GEOKHFNFGNN = 3f;

		public static bool PBGFMCGGHEL = false;

		public static Space PCFMJBDHPJF = Space.Self;

		public static bool NCBONCMMDNA = false;

		public static Color DEMILDDLMBN = Color.white;

		public static float FIIBJKPCKNB = 0.05f;

		public static float KMMAHPNMDBJ = 1f * FIIBJKPCKNB;

		public static int CJJLNBAKKEI = 999999;

		public static float DJHIKFDPBNL = 0.05f;

		public static bool CCMFECJCOBP = false;

		public static Vector3 PDOJHIHOJKC = Vector3.up;
	}

	private class ADJFKHAGFFE
	{
		public Vector3[] NGIFFMKPDGO;

		public Vector3 LGIABKCELPL(float GIANBBJADPH)
		{
			int num = NGIFFMKPDGO.Length - 3;
			int num2 = Mathf.Min(Mathf.FloorToInt(GIANBBJADPH * (float)num), num - 1);
			float num3 = GIANBBJADPH * (float)num - (float)num2;
			Vector3 vector = NGIFFMKPDGO[num2];
			Vector3 vector2 = NGIFFMKPDGO[num2 + 1];
			Vector3 vector3 = NGIFFMKPDGO[num2 + 2];
			Vector3 vector4 = NGIFFMKPDGO[num2 + 3];
			return 0.5f * ((-vector + 3f * vector2 - 3f * vector3 + vector4) * (num3 * num3 * num3) + (2f * vector - 5f * vector2 + 4f * vector3 - vector4) * (num3 * num3) + (-vector + vector3) * num3 + 2f * vector2);
		}

		public ADJFKHAGFFE(params Vector3[] NGIFFMKPDGO)
		{
			this.NGIFFMKPDGO = new Vector3[NGIFFMKPDGO.Length];
			Array.Copy(NGIFFMKPDGO, this.NGIFFMKPDGO, NGIFFMKPDGO.Length);
		}
	}

	[CompilerGenerated]
	private sealed class MJHMBNOFPIL : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public iTween _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Not a type handle*/;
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
				/*Error near IL_0002: Not a type handle*/;
			}
		}

		[DebuggerHidden]
		public MJHMBNOFPIL(int _003C_003E1__state)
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
			iTween iTween2 = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				iTween2.PGDGGNMOGDP = Time.time;
				_003C_003E2__current = new WaitForSeconds(iTween2.start);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				if (iTween2.OJGOOMGKFNP)
				{
					iTween2.OJGOOMGKFNP = false;
					iTween2.HIPKEJLJIEH();
				}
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

	[CompilerGenerated]
	private sealed class AFKFHCOKGML : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public iTween _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xF2*/;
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
				/*Error near IL_0002: Unknown opcode: 0xF2*/;
			}
		}

		[DebuggerHidden]
		public AFKFHCOKGML(int _003C_003E1__state)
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
			iTween iTween2 = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				iTween2.PGDGGNMOGDP = Time.time;
				_003C_003E2__current = new WaitForSeconds(iTween2.delay);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				if (iTween2.OJGOOMGKFNP)
				{
					iTween2.OJGOOMGKFNP = false;
					iTween2.HIPKEJLJIEH();
				}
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

	[CompilerGenerated]
	private sealed class GFDDPKHPFJH : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public iTween _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xF5*/;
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
				/*Error near IL_0002: Unknown opcode: 0xF5*/;
			}
		}

		[DebuggerHidden]
		public GFDDPKHPFJH(int _003C_003E1__state)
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
			iTween iTween2 = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				if (iTween2.delay > 0f)
				{
					iTween2.PGDGGNMOGDP = Time.time;
					_003C_003E2__current = new WaitForSeconds(iTween2.delay);
					_003C_003E1__state = 1;
					return true;
				}
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			iTween2.EIJJJNEBLLN = true;
			iTween2.HIPKEJLJIEH();
			return false;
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

	[CompilerGenerated]
	private sealed class FFLMFAJKBFP : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public iTween _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xF8*/;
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
				/*Error near IL_0002: Unknown opcode: 0xF8*/;
			}
		}

		[DebuggerHidden]
		public FFLMFAJKBFP(int _003C_003E1__state)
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
			iTween iTween2 = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				if (iTween2.start > 0f)
				{
					_003C_003E2__current = iTween2.StartCoroutine("LDNONHIFAFC");
					_003C_003E1__state = 1;
					return true;
				}
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			iTween2.HIPKEJLJIEH();
			return false;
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

	public static List<Hashtable> tweens = new List<Hashtable>();

	private static GameObject DCCNJGMEHLP;

	public string id;

	public string type;

	public string method;

	public NCIPIOHCONP easeType;

	public float time;

	public float start;

	public float delay;

	public MNHKIPIEMKF loopType;

	public bool isRunning;

	public bool isPaused;

	public string _name;

	private float NOHGNBJCLCJ;

	private float NBLBGOJDHKI;

	private float PGDGGNMOGDP;

	private bool PDLHBOKPGJN;

	private bool PBGFMCGGHEL;

	private bool EIJJJNEBLLN;

	private bool OIFIACEEPBO;

	private bool OJGOOMGKFNP;

	private bool NIMPDDBINPK;

	private Hashtable PFKJDOFIELG;

	private Space PCFMJBDHPJF;

	private HNIPGBNODCN IBCPGDGGKBE;

	private DDGFMLKCLAN GHMDDJNJGPG;

	private AudioSource FBFFLABMBKP;

	private Vector3[] PAKJJPFFOKK;

	private Vector2[] GPPOHFOPMPD;

	private Color[][] FCCBAOGFLFI;

	private float[] HANOCALKHDL;

	private Rect[] GLGDOOACBEK;

	private ADJFKHAGFFE LJOKKHADJFE;

	private Vector3 KODPKLHJJEP;

	private Vector3 BDBKKPEDNBH;

	private FLBNHENFFGE JEIMOCOGOAC;

	private float MMDFHOFOJLG;

	private bool CCMFECJCOBP;

	private Transform NHAHNKEHENN;

	public static void EKELMLFAEFL(GameObject IEELGIJIDAL)
	{
		if (!HNPDKPBBNJF.HKAJBNMPFNJ(IEELGIJIDAL))
		{
			Component[] components = IEELGIJIDAL.GetComponents<iTween>();
			components = components;
			for (int i = 0; i < components.Length; i++)
			{
				((iTween)components[i]).enabled = true;
			}
		}
	}

	private void BPNKIHNBAED(string IEODALEJAKA)
	{
		if (PFKJDOFIELG.Contains(IEODALEJAKA) && !PFKJDOFIELG.Contains("ischild"))
		{
			GameObject gameObject = ((!PFKJDOFIELG.Contains(IEODALEJAKA + "target")) ? base.gameObject : ((GameObject)PFKJDOFIELG.get_Item((object)(IEODALEJAKA + "target"))));
			if (PFKJDOFIELG.get_Item((object)IEODALEJAKA).GetType() == typeof(string))
			{
				gameObject.SendMessage((string)PFKJDOFIELG.get_Item((object)IEODALEJAKA), PFKJDOFIELG.get_Item((object)(IEODALEJAKA + "params")), SendMessageOptions.DontRequireReceiver);
				return;
			}
			UnityEngine.Debug.LogError("iTween Error: Callback method references must be passed as a String!");
			UnityEngine.Object.Destroy(this);
		}
	}

	public static void OFCHJEBIIKP(GameObject IEELGIJIDAL, bool DCPJPFOCPKL)
	{
		OFCHJEBIIKP(IEELGIJIDAL);
		if (!DCPJPFOCPKL)
		{
			return;
		}
		foreach (Transform item in IEELGIJIDAL.transform)
		{
			OFCHJEBIIKP(item.gameObject, DCPJPFOCPKL: true);
		}
	}

	private void OnEnable()
	{
		if (isRunning)
		{
			HNIKPHCLNOK();
		}
		if (isPaused)
		{
			isPaused = false;
			if (delay > 0f)
			{
				OJGOOMGKFNP = true;
				JODJLHDDLLN();
			}
		}
	}

	public static void OFCHJEBIIKP(GameObject IEELGIJIDAL)
	{
		Component[] components = IEELGIJIDAL.GetComponents<iTween>();
		components = components;
		for (int i = 0; i < components.Length; i++)
		{
			((iTween)components[i]).FKBEHNIDJED();
		}
	}

	public static void EDBBHPPECCD(Transform[] LJOKKHADJFE)
	{
		//IL_0004: Invalid comparison between I4 and Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (7 >= (int)/*Error near IL_0003: ldarg 3 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0007: Stack underflow*// /*Error near IL_0007: Stack underflow*/;
		/*Error near IL_0007: Unknown opcode: 0xBF*/;
	}

	public static void OGBKKGKEIDO(GameObject IEELGIJIDAL, Hashtable FJOHFBDLKDH)
	{
		FJOHFBDLKDH = ANDDGHLGHHN(FJOHFBDLKDH);
		if (FJOHFBDLKDH.Contains("scale") && FJOHFBDLKDH.get_Item((object)"scale").GetType() == typeof(Transform))
		{
			Transform transform = (Transform)FJOHFBDLKDH.get_Item((object)"scale");
			FJOHFBDLKDH.set_Item((object)"position", (object)new Vector3(transform.position.x, transform.position.y, transform.position.z));
			FJOHFBDLKDH.set_Item((object)"rotation", (object)new Vector3(transform.eulerAngles.x, transform.eulerAngles.y, transform.eulerAngles.z));
			FJOHFBDLKDH.set_Item((object)"scale", (object)new Vector3(transform.localScale.x, transform.localScale.y, transform.localScale.z));
		}
		FJOHFBDLKDH.set_Item((object)"type", (object)"scale");
		FJOHFBDLKDH.set_Item((object)"method", (object)"to");
		EEJBPHLJJAC(IEELGIJIDAL, FJOHFBDLKDH);
	}

	private void NIGGHKOKBIE()
	{
		isRunning = false;
		if (NBLBGOJDHKI > 0.5f)
		{
			NBLBGOJDHKI = 1f;
		}
		else
		{
			NBLBGOJDHKI = 0f;
		}
		GHMDDJNJGPG();
		if (type == "value")
		{
			BPNKIHNBAED("onupdate");
		}
		if (loopType == MNHKIPIEMKF.none)
		{
			FKBEHNIDJED();
		}
		else
		{
			NGALKEHELEN();
		}
		BPNKIHNBAED("oncomplete");
	}

	public static void JJKMFIINDLH(GameObject IEELGIJIDAL, Hashtable FJOHFBDLKDH)
	{
		FJOHFBDLKDH = ANDDGHLGHHN(FJOHFBDLKDH);
		FJOHFBDLKDH.set_Item((object)"type", (object)"scale");
		FJOHFBDLKDH.set_Item((object)"method", (object)"by");
		EEJBPHLJJAC(IEELGIJIDAL, FJOHFBDLKDH);
	}

	public static void APNAEEGMPPN(GameObject IEELGIJIDAL, Vector3 ADJPNLHAAGF, float LMPKNNDBFFF)
	{
		APNAEEGMPPN(IEELGIJIDAL, BICOKLEPKMA("amount", ADJPNLHAAGF, "time", LMPKNNDBFFF));
	}

	private float BAGBKLANBLP(float CONEILLICCH, float JCECOLIPJCB, float IMBDBDFDNLH)
	{
		JCECOLIPJCB -= CONEILLICCH;
		float num = 1f;
		float num2 = num * 0.3f;
		float num3 = 0f;
		float num4 = 0f;
		if (IMBDBDFDNLH == 0f)
		{
			return CONEILLICCH;
		}
		if ((IMBDBDFDNLH /= num) == 1f)
		{
			return CONEILLICCH + JCECOLIPJCB;
		}
		if (num4 == 0f || num4 < Mathf.Abs(JCECOLIPJCB))
		{
			num4 = JCECOLIPJCB;
			num3 = num2 / 4f;
		}
		else
		{
			num3 = num2 / ((float)Math.PI * 2f) * Mathf.Asin(JCECOLIPJCB / num4);
		}
		return 0f - num4 * Mathf.Pow(2f, 10f * --IMBDBDFDNLH) * Mathf.Sin((IMBDBDFDNLH * num - num3) * ((float)Math.PI * 2f) / num2) + CONEILLICCH;
	}

	private static void JDJLGEJOMEB(Vector3[] LJOKKHADJFE, Color DEMILDDLMBN, string FGEAAFIPBCE)
	{
		Vector3[] nGIFFMKPDGO = ALAKOOLLCGF(LJOKKHADJFE);
		Vector3 to = LGIABKCELPL(nGIFFMKPDGO, 0f);
		Gizmos.color = DEMILDDLMBN;
		int num = LJOKKHADJFE.Length * 20;
		for (int i = 1; i <= num; i++)
		{
			float gIANBBJADPH = (float)i / (float)num;
			Vector3 vector = LGIABKCELPL(nGIFFMKPDGO, gIANBBJADPH);
			if (FGEAAFIPBCE == "gizmos")
			{
				Gizmos.DrawLine(vector, to);
			}
			else if (FGEAAFIPBCE == "handles")
			{
				UnityEngine.Debug.LogError("iTween Error: Drawing a path with Handles is temporarily disabled because of compatability issues with Unity 2.6!");
			}
			to = vector;
		}
	}

	private void HNIKPHCLNOK()
	{
	}

	public static void LAPHHJKFLJH(GameObject IEELGIJIDAL, Vector3 ADJPNLHAAGF, float LMPKNNDBFFF)
	{
		LAPHHJKFLJH(IEELGIJIDAL, BICOKLEPKMA("amount", ADJPNLHAAGF, "time", LMPKNNDBFFF));
	}

	public static void MKMPGNINAGM(GameObject IEELGIJIDAL, Vector3 NDPPNNMGGFC, float LMPKNNDBFFF)
	{
		MKMPGNINAGM(IEELGIJIDAL, BICOKLEPKMA("looktarget", NDPPNNMGGFC, "time", LMPKNNDBFFF));
	}

	private float DJPKAHDJOFF(float CONEILLICCH, float JCECOLIPJCB, float IMBDBDFDNLH)
	{
		JCECOLIPJCB -= CONEILLICCH;
		return (0f - JCECOLIPJCB) * 0.5f * (Mathf.Cos((float)Math.PI * IMBDBDFDNLH) - 1f) + CONEILLICCH;
	}

	public static void DMBMGOFAAHK(Vector3[] ODKPJDPIGOE, Color DEMILDDLMBN)
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0008: Stack underflow*/ >= 8)
		{
			/*Error: Invalid branch target*/;
		}
	}

	private void MBPJCOLCMFI()
	{
		if (NBLBGOJDHKI == 0f)
		{
			NHAHNKEHENN.localScale = PAKJJPFFOKK[1];
		}
		NHAHNKEHENN.localScale = PAKJJPFFOKK[0];
		float num = 1f - NBLBGOJDHKI;
		PAKJJPFFOKK[2].x = UnityEngine.Random.Range((0f - PAKJJPFFOKK[1].x) * num, PAKJJPFFOKK[1].x * num);
		PAKJJPFFOKK[2].y = UnityEngine.Random.Range((0f - PAKJJPFFOKK[1].y) * num, PAKJJPFFOKK[1].y * num);
		PAKJJPFFOKK[2].z = UnityEngine.Random.Range((0f - PAKJJPFFOKK[1].z) * num, PAKJJPFFOKK[1].z * num);
		NHAHNKEHENN.localScale += PAKJJPFFOKK[2];
	}

	private float MEGEGBGAEKP(float CONEILLICCH, float JCECOLIPJCB, float IMBDBDFDNLH)
	{
		JCECOLIPJCB -= CONEILLICCH;
		return (0f - JCECOLIPJCB) * IMBDBDFDNLH * (IMBDBDFDNLH - 2f) + CONEILLICCH;
	}

	public static Texture2D GPIEDDDIBNK(Color DEMILDDLMBN)
	{
		Texture2D texture2D = new Texture2D(Screen.width, Screen.height, TextureFormat.ARGB32, mipChain: false);
		Color[] array = new Color[Screen.width * Screen.height];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = DEMILDDLMBN;
		}
		texture2D.SetPixels(array);
		texture2D.Apply();
		return texture2D;
	}

	private void IPFGJMEGGCB()
	{
		PAKJJPFFOKK = new Vector3[3];
		PAKJJPFFOKK[0] = (PAKJJPFFOKK[1] = NHAHNKEHENN.localScale);
		if (PFKJDOFIELG.Contains("amount"))
		{
			PAKJJPFFOKK[1] = Vector3.Scale(PAKJJPFFOKK[1], (Vector3)PFKJDOFIELG.get_Item((object)"amount"));
		}
		else
		{
			if (PFKJDOFIELG.Contains("x"))
			{
				PAKJJPFFOKK[1].x *= (float)PFKJDOFIELG.get_Item((object)"x");
			}
			if (PFKJDOFIELG.Contains("y"))
			{
				PAKJJPFFOKK[1].y *= (float)PFKJDOFIELG.get_Item((object)"y");
			}
			if (PFKJDOFIELG.Contains("z"))
			{
				PAKJJPFFOKK[1].z *= (float)PFKJDOFIELG.get_Item((object)"z");
			}
		}
		if (PFKJDOFIELG.Contains("speed"))
		{
			float num = Math.Abs(Vector3.Distance(PAKJJPFFOKK[0], PAKJJPFFOKK[1]));
			time = num / (float)PFKJDOFIELG.get_Item((object)"speed");
		}
	}

	private void DLDEGACPELC()
	{
		if (CCMFECJCOBP)
		{
			NOHGNBJCLCJ += Time.realtimeSinceStartup - MMDFHOFOJLG;
		}
		else
		{
			NOHGNBJCLCJ += Time.deltaTime;
		}
		if (OIFIACEEPBO)
		{
			NBLBGOJDHKI = 1f - NOHGNBJCLCJ / time;
		}
		else
		{
			NBLBGOJDHKI = NOHGNBJCLCJ / time;
		}
		MMDFHOFOJLG = Time.realtimeSinceStartup;
	}

	private float OPCLCLMFIKM(float CONEILLICCH, float JCECOLIPJCB, float IMBDBDFDNLH)
	{
		IMBDBDFDNLH /= 0.5f;
		JCECOLIPJCB -= CONEILLICCH;
		if (IMBDBDFDNLH < 1f)
		{
			return JCECOLIPJCB * 0.5f * IMBDBDFDNLH * IMBDBDFDNLH * IMBDBDFDNLH * IMBDBDFDNLH + CONEILLICCH;
		}
		IMBDBDFDNLH -= 2f;
		return (0f - JCECOLIPJCB) * 0.5f * (IMBDBDFDNLH * IMBDBDFDNLH * IMBDBDFDNLH * IMBDBDFDNLH - 2f) + CONEILLICCH;
	}

	private void MHINLGMJPLC()
	{
		FCCBAOGFLFI = GJGPDDAFGEK.GMAMFJLPGLD<Color>(1, 3);
		FCCBAOGFLFI[0][0] = (Color)PFKJDOFIELG.get_Item((object)"from");
		FCCBAOGFLFI[0][1] = (Color)PFKJDOFIELG.get_Item((object)"to");
	}

	public static void JHEBDLLAFFJ(GameObject IEELGIJIDAL, Hashtable FJOHFBDLKDH)
	{
		ANDDGHLGHHN(FJOHFBDLKDH);
		Color[] array = new Color[4];
		if (!FJOHFBDLKDH.Contains("includechildren") || (bool)FJOHFBDLKDH.get_Item((object)"includechildren"))
		{
			foreach (Transform item in IEELGIJIDAL.transform)
			{
				JHEBDLLAFFJ(item.gameObject, FJOHFBDLKDH);
			}
		}
		float num;
		if (FJOHFBDLKDH.Contains("time"))
		{
			num = (float)FJOHFBDLKDH.get_Item((object)"time");
			num *= FFMHJCCPHLM.FIIBJKPCKNB;
		}
		else
		{
			num = FFMHJCCPHLM.KMMAHPNMDBJ;
		}
		if ((bool)IEELGIJIDAL.GetComponent<Renderer>())
		{
			array[0] = (array[1] = IEELGIJIDAL.GetComponent<Renderer>().material.color);
		}
		else if ((bool)IEELGIJIDAL.GetComponent<Light>())
		{
			array[0] = (array[1] = IEELGIJIDAL.GetComponent<Light>().color);
		}
		if (FJOHFBDLKDH.Contains("color"))
		{
			array[1] = (Color)FJOHFBDLKDH.get_Item((object)"color");
		}
		else
		{
			if (FJOHFBDLKDH.Contains("r"))
			{
				array[1].r = (float)FJOHFBDLKDH.get_Item((object)"r");
			}
			if (FJOHFBDLKDH.Contains("g"))
			{
				array[1].g = (float)FJOHFBDLKDH.get_Item((object)"g");
			}
			if (FJOHFBDLKDH.Contains("b"))
			{
				array[1].b = (float)FJOHFBDLKDH.get_Item((object)"b");
			}
			if (FJOHFBDLKDH.Contains("a"))
			{
				array[1].a = (float)FJOHFBDLKDH.get_Item((object)"a");
			}
		}
		array[3].r = Mathf.SmoothDamp(array[0].r, array[1].r, ref array[2].r, num);
		array[3].g = Mathf.SmoothDamp(array[0].g, array[1].g, ref array[2].g, num);
		array[3].b = Mathf.SmoothDamp(array[0].b, array[1].b, ref array[2].b, num);
		array[3].a = Mathf.SmoothDamp(array[0].a, array[1].a, ref array[2].a, num);
		if ((bool)IEELGIJIDAL.GetComponent<Renderer>())
		{
			IEELGIJIDAL.GetComponent<Renderer>().material.color = array[3];
		}
		else if ((bool)IEELGIJIDAL.GetComponent<Light>())
		{
			IEELGIJIDAL.GetComponent<Light>().color = array[3];
		}
	}

	public static void FANBMNGPLKC(string PAPJDGEPNMB)
	{
		ArrayList arrayList = new ArrayList();
		for (int i = 0; i < tweens.Count; i++)
		{
			GameObject value = (GameObject)tweens.get_Item(i).get_Item((object)"target");
			arrayList.Insert(arrayList.Count, value);
		}
		for (int j = 0; j < arrayList.Count; j++)
		{
			FANBMNGPLKC((GameObject)arrayList.get_Item(j), PAPJDGEPNMB);
		}
	}

	public static void DKLPPJJHELE(GameObject IEELGIJIDAL, Vector3[] LJOKKHADJFE, float CJKIMHCCNEJ)
	{
		IEELGIJIDAL.transform.position = LGIABKCELPL(ALAKOOLLCGF(LJOKKHADJFE), CJKIMHCCNEJ);
	}

	public static void ALCIMKCMNGC(Transform[] ODKPJDPIGOE, Color DEMILDDLMBN)
	{
		if (ODKPJDPIGOE.Length != 0)
		{
			Vector3[] array = new Vector3[ODKPJDPIGOE.Length];
			for (int i = 0; i < ODKPJDPIGOE.Length; i++)
			{
				array[i] = ODKPJDPIGOE[i].position;
			}
			AKJHLMPJKGL(array, DEMILDDLMBN, "handles");
		}
	}

	public static void PDCGPDCIKPM(Transform[] LJOKKHADJFE, Color DEMILDDLMBN)
	{
		if (LJOKKHADJFE.Length != 0)
		{
			Vector3[] array = new Vector3[LJOKKHADJFE.Length];
			for (int i = 0; i < LJOKKHADJFE.Length; i++)
			{
				array[i] = LJOKKHADJFE[i].position;
			}
			JDJLGEJOMEB(array, DEMILDDLMBN, "handles");
		}
	}

	private unsafe static Vector3 LGIABKCELPL(Vector3[] NGIFFMKPDGO, float GIANBBJADPH)
	{
		//IL_006e: Invalid comparison between Unknown and F8
		//IL_0043: Invalid comparison between Unknown and I4
		//IL_005d: Invalid comparison between Unknown and I4
		//IL_000b: Expected native int or pointer, but got F4
		//IL_007a: Invalid comparison between Unknown and I4
		//IL_0093: Invalid comparison between Unknown and I4
		//IL_00d3: Invalid comparison between Unknown and F4
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and F8
		//IL_00e9: Invalid comparison between Unknown and I4
		//IL_00c0: Invalid comparison between F8 and Unknown
		//IL_004e: Invalid comparison between Unknown and VT
		//IL_0051: Invalid comparison between Unknown and I4
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Invalid comparison between Unknown and I4
		//IL_00dd: Invalid comparison between Unknown and I4
		//IL_002d: Expected I, but got F8
		//IL_00c0: Invalid comparison between F8 and Unknown
		//IL_00b2: Invalid comparison between Unknown and F8
		//IL_00c0: Invalid comparison between F8 and Unknown
		//IL_0038: Invalid comparison between Unknown and I4
		//IL_00c0: Invalid comparison between F8 and Unknown
		//IL_009b: Invalid comparison between Unknown and F4
		//IL_002b->IL0051: Incompatible stack heights: 0 vs 1
		//IL_003a->IL006e: Incompatible stack heights: 0 vs 1
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		Unsafe.Write((void*)(nint)/*Error near IL_0003: Stack underflow*/, /*Error near IL_0003: Stack underflow*/);
		ushort num;
		if ((int)/*Error near IL_0005: Stack underflow*/ != 0)
		{
			if (/*Error near IL_0007: Stack underflow*/ == /*Error near IL_0007: Stack underflow*/)
			{
				if (/*Error near IL_0009: Stack underflow*/ <= /*Error near IL_0009: Stack underflow*/)
				{
					*(short*)(nint)(float)/*Error near IL_000a: Stack underflow*/ = 5;
					if (/*Error near IL_000e: Stack underflow*/ <= /*Error near IL_000e: Stack underflow*/)
					{
						if (/*Error near IL_0013: Stack underflow*/ == /*Error near IL_0013: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						if (/*Error near IL_0018: Stack underflow*/ >= /*Error near IL_0018: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						if (/*Error near IL_001a: Stack underflow*/ <= /*Error near IL_001a: Stack underflow*/)
						{
							if (!((double)/*Error near IL_001e: Stack underflow*/ <= (double)(/*Error near IL_001b: Stack underflow*/ - /*Error near IL_001b: Stack underflow*/)))
							{
								if ((/*Error near IL_001f: Stack underflow*/ ^ /*Error near IL_001f: Stack underflow*/) == 0)
								{
									/*Error: Invalid branch target*/;
								}
								if ((int)/*Error near IL_0029: Stack underflow*/ == 0)
								{
									/*Error: Invalid branch target*/;
								}
								if (/*Error near IL_002b: Stack underflow*/ <= /*Error near IL_002b: Stack underflow*/)
								{
									goto IL_0051;
								}
								((IntPtr[])/*Error near IL_002d: Stack underflow*/)[/*Error near IL_002d: Stack underflow*/] = (IntPtr)(double)/*Error near IL_002c: Stack underflow*/;
								if (/*Error near IL_002f: Stack underflow*/ > /*Error near IL_002f: Stack underflow*/)
								{
									if ((int)/*Error near IL_0034: Stack underflow*/ == 0)
									{
										/*Error: Invalid branch target*/;
									}
									if (/*Error near IL_0036: Stack underflow*/ < /*Error near IL_0036: Stack underflow*/)
									{
										if ((int)/*Error near IL_003a: Stack underflow*/ <= (int)((uint[])/*Error near IL_0038: Stack underflow*/)[(long)/*Error near IL_0037: Stack underflow*/])
										{
											/*Error near IL_003a: Invalid branch target*/;
										}
										goto IL_006e;
									}
									if (/*Error near IL_0060: Stack underflow*/ != /*Error near IL_0060: Stack underflow*/)
									{
										goto IL_009a;
									}
								}
								if (4 != 3)
								{
									if (/*Error near IL_009a: Stack underflow*/ > /*Error near IL_009a: Stack underflow*/)
									{
										goto IL_009a;
									}
									if ((int)/*Error near IL_00bd: Stack underflow*/ == 0)
									{
										/*Error: Invalid branch target*/;
									}
									if (!((double)/*Error near IL_00be: Stack underflow*/ > (double)/*Error near IL_00be: ldloc 141 (out-of-bounds)*/))
									{
										goto IL_00c2;
									}
									goto IL_00f2;
								}
								if (/*Error near IL_0066: Stack underflow*/ >= /*Error near IL_0066: Stack underflow*/)
								{
									goto IL_0066;
								}
							}
							goto IL_007d;
						}
					}
					else
					{
						if (/*Error near IL_0046: Stack underflow*/ < /*Error near IL_0046: Stack underflow*/)
						{
							goto IL_007c;
						}
						if (/*Error near IL_0048: Stack underflow*/ > /*Error near IL_0048: Stack underflow*/)
						{
							if (/*Error near IL_0071: Stack underflow*/ > /*Error near IL_0071: Stack underflow*/)
							{
								/*Error near IL_0072: Not a type handle*/;
							}
							goto IL_00ac;
						}
						if (/*Error near IL_004d: Stack underflow*/ <= /*Error near IL_004d: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						Vector3 vector = default;
						if (Unsafe.As<_003F, UIntPtr>(ref /*Error near IL_0050: Stack underflow*/) > Unsafe.As<Vector3, UIntPtr>(ref vector))
						{
							_ = (double)/*Error near IL_006a: Stack underflow*/;
							/*Error near IL_006a: Metadata token must be either a methoddef, memberref or methodspec*/;
						}
					}
					num = checked((ushort)/*Error near IL_0051: Stack underflow*/);
					goto IL_0051;
				}
				if ((int)/*Error near IL_005f: Stack underflow*/ >= (int)((sbyte[])/*Error near IL_005d: Stack underflow*/)[8])
				{
					if ((int)/*Error near IL_0064: Stack underflow*/ != 0)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0066: Stack underflow*/ >= /*Error near IL_0066: Stack underflow*/)
					{
						goto IL_0066;
					}
					goto IL_007d;
				}
				if ((int)/*Error near IL_0095: Stack underflow*/ > 5)
				{
					_ = ((byte[])/*Error near IL_0096: Stack underflow*/)[/*Error near IL_0096: Stack underflow*/];
					/*Error near IL_0096: Invalid metadata token*/;
				}
				goto IL_00ce;
			}
			if ((int)/*Error near IL_0045: Stack underflow*/ < (int)((sbyte[])/*Error near IL_0043: Stack underflow*/)[(int)/*Error near IL_0042: Stack underflow*/] && /*Error near IL_0047: Stack underflow*/> /*Error near IL_0047: Stack underflow*/)
			{
				/*Error near IL_0047: Metadata token must be either a methoddef, memberref or methodspec*/;
			}
			goto IL_0077;
		}
		double num2 = ((double[])/*Error near IL_006e: Stack underflow*/)[/*Error near IL_006e: Stack underflow*/];
		goto IL_006e;
		IL_009a:
		float num3 = ((float[])/*Error near IL_009b: Stack underflow*/)[/*Error near IL_009b: Stack underflow*/];
		if ((float)/*Error near IL_009d: Stack underflow*/ < num3)
		{
			goto IL_00d5;
		}
		if (/*Error near IL_00a2: Stack underflow*/ < /*Error near IL_00a2: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_00a4: Stack underflow*/ == /*Error near IL_00a4: Stack underflow*/)
		{
			if (/*Error near IL_00a6: Stack underflow*/ == /*Error near IL_00a6: Stack underflow*/)
			{
				goto IL_00a6;
			}
			goto IL_00d6;
		}
		/*Error near IL_00b7: Unknown opcode: 0xA9*/;
		IL_00d6:
		if (3L != 0L)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_00df: Stack underflow*/ < /*Error near IL_00df: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_00e4: Stack underflow*/ >= /*Error near IL_00e4: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_00e4: Invalid metadata token*/;
		IL_007c:
		/*Error near IL_007c: Invalid branch target*/;
		IL_00c2:
		/*Error near IL_00c2: Invalid branch target*/;
		IL_00f2:
		if ((int)((float[])/*Error near IL_00f3: Stack underflow*/)[/*Error near IL_00f3: Stack underflow*/] != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_00f5: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_00f6: Stack underflow*/ >= /*Error near IL_00f6: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_00f6: Read out of bounds.*/;
		IL_0077:
		if (/*Error near IL_0079: Stack underflow*/ <= /*Error near IL_0079: Stack underflow*/)
		{
			if ((int)/*Error near IL_007c: Stack underflow*/ > 8)
			{
				goto IL_007c;
			}
			goto IL_00ac;
		}
		if (/*Error near IL_008c: Stack underflow*/ < /*Error near IL_008c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_008c: Invalid branch target*/;
		IL_0051:
		if ((int)/*Error near IL_0053: Stack underflow*/ > (int)num)
		{
			if (/*Error near IL_0058: Stack underflow*/ >= /*Error near IL_0058: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0058: Invalid metadata token*/;
		}
		if (/*Error near IL_0087: Stack underflow*/ > /*Error near IL_0087: Stack underflow*/)
		{
			/*Error near IL_0087: stloc 51 (out-of-bounds)*/;
			if (/*Error near IL_008b: Stack underflow*/ <= /*Error near IL_008b: Stack underflow*/)
			{
				goto IL_008b;
			}
			goto IL_00bd;
		}
		if (/*Error near IL_00bf: Stack underflow*/ == /*Error near IL_00bf: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_00bf: Not a type handle*/;
		IL_00bd:
		if (!((double)/*Error near IL_00be: Stack underflow*/ > (double)/*Error near IL_00be: ldloc 141 (out-of-bounds)*/))
		{
			goto IL_00c2;
		}
		goto IL_00f2;
		IL_006e:
		if (!((double)/*Error near IL_0070: Stack underflow*/ <= num2))
		{
			if (/*Error near IL_0075: Stack underflow*/ == /*Error near IL_0075: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0077: Stack underflow*/ != /*Error near IL_0077: Stack underflow*/)
			{
				/*Error near IL_009f: Not a type handle*/;
			}
			goto IL_0077;
		}
		goto IL_00a6;
		IL_00a6:
		/*Error near IL_00a6: Unknown opcode: 0xB2*/;
		IL_007d:
		if (/*Error near IL_0082: Stack underflow*/ <= /*Error near IL_0082: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (3L != 0L)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_008b: Stack underflow*/ <= /*Error near IL_008b: Stack underflow*/)
		{
			goto IL_008b;
		}
		goto IL_00bd;
		IL_00ac:
		if (/*Error near IL_00ae: Stack underflow*/ >= /*Error near IL_00ae: Stack underflow*/)
		{
			if (/*Error near IL_00b0: Stack underflow*/ != /*Error near IL_00b0: Stack underflow*/)
			{
				goto IL_00ce;
			}
			if ((int)/*Error near IL_00b3: Stack underflow*/ == 0)
			{
				if ((int)/*Error near IL_00b8: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_00bd: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (!((double)/*Error near IL_00be: Stack underflow*/ > (double)/*Error near IL_00be: ldloc 141 (out-of-bounds)*/))
				{
					goto IL_00c2;
				}
			}
			else
			{
				if (/*Error near IL_00eb: Stack underflow*/ > /*Error near IL_00eb: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_00f0: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_00f2: Stack underflow*/ < /*Error near IL_00f2: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
			}
		}
		else
		{
			if ((int)/*Error near IL_00eb: Stack underflow*/ < (int)((sbyte[])/*Error near IL_00e9: Stack underflow*/)[8])
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_00f0: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_00f2: Stack underflow*/ < /*Error near IL_00f2: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
		}
		goto IL_00f2;
		IL_008b:
		_ = (double)/*Error near IL_008c: Stack underflow*/;
		/*Error near IL_008c: Invalid branch target*/;
		IL_00ce:
		if ((float)/*Error near IL_00d5: Stack underflow*/ >= 3.5646924E-08f)
		{
			/*Error: Invalid branch target*/;
		}
		goto IL_00d5;
		IL_00d5:
		if (/*Error near IL_00da: Stack underflow*/ > /*Error near IL_00da: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_00dc: Stack underflow*/ == /*Error near IL_00dc: Stack underflow*/)
		{
			if ((int)/*Error near IL_00df: Stack underflow*/ < 6)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_00e4: Stack underflow*/ >= /*Error near IL_00e4: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_00e4: Invalid metadata token*/;
		}
		if (/*Error near IL_00f6: Stack underflow*/ >= /*Error near IL_00f6: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_00f6: Read out of bounds.*/;
		IL_0066:
		if (/*Error near IL_0068: Stack underflow*/ > /*Error near IL_0068: Stack underflow*/)
		{
			/*Error near IL_0068: Read out of bounds.*/;
		}
		if (/*Error near IL_00a3: Stack underflow*/ <= /*Error near IL_00a3: Stack underflow*/)
		{
			goto IL_00d6;
		}
		/*Error near IL_00a3: stloc 51 (out-of-bounds)*/;
		if (/*Error near IL_00a7: Stack underflow*/ > /*Error near IL_00a7: Stack underflow*/)
		{
			/*Error near IL_0059: Metadata token must be either a methoddef, memberref or methodspec*/;
		}
		double num4 = (double)/*Error near IL_00a8: Stack underflow*/;
		if (849088561 == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((double)/*Error near IL_00b4: Stack underflow*/ == num4)
		{
			if (!(9.752559373223212E-72 > (double)/*Error near IL_00be: ldloc 141 (out-of-bounds)*/))
			{
				goto IL_00c2;
			}
		}
		else
		{
			if (/*Error near IL_00f0: Stack underflow*/ != /*Error near IL_00f0: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_00f2: Stack underflow*/ < /*Error near IL_00f2: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
		}
		goto IL_00f2;
	}

	public static void MJOGKIPHPHC(GameObject IEELGIJIDAL, float NGIIIJKBPKB, float GHHANENOJKD, float LMPKNNDBFFF)
	{
		MJOGKIPHPHC(IEELGIJIDAL, BICOKLEPKMA("volume", NGIIIJKBPKB, "pitch", GHHANENOJKD, "time", LMPKNNDBFFF));
	}

	private void EOKPGCDKAOF()
	{
		if (PAKJJPFFOKK[1].x > 0f)
		{
			PAKJJPFFOKK[2].x = HJDJNEINBJB(PAKJJPFFOKK[1].x, NBLBGOJDHKI);
		}
		else if (PAKJJPFFOKK[1].x < 0f)
		{
			PAKJJPFFOKK[2].x = 0f - HJDJNEINBJB(Mathf.Abs(PAKJJPFFOKK[1].x), NBLBGOJDHKI);
		}
		if (PAKJJPFFOKK[1].y > 0f)
		{
			PAKJJPFFOKK[2].y = HJDJNEINBJB(PAKJJPFFOKK[1].y, NBLBGOJDHKI);
		}
		else if (PAKJJPFFOKK[1].y < 0f)
		{
			PAKJJPFFOKK[2].y = 0f - HJDJNEINBJB(Mathf.Abs(PAKJJPFFOKK[1].y), NBLBGOJDHKI);
		}
		if (PAKJJPFFOKK[1].z > 0f)
		{
			PAKJJPFFOKK[2].z = HJDJNEINBJB(PAKJJPFFOKK[1].z, NBLBGOJDHKI);
		}
		else if (PAKJJPFFOKK[1].z < 0f)
		{
			PAKJJPFFOKK[2].z = 0f - HJDJNEINBJB(Mathf.Abs(PAKJJPFFOKK[1].z), NBLBGOJDHKI);
		}
		NHAHNKEHENN.localScale = PAKJJPFFOKK[0] + PAKJJPFFOKK[2];
	}

	public static void LICIFBEJFGK(GameObject IEELGIJIDAL, Vector3 ADJPNLHAAGF, float LMPKNNDBFFF)
	{
		LICIFBEJFGK(IEELGIJIDAL, BICOKLEPKMA("amount", ADJPNLHAAGF, "time", LMPKNNDBFFF));
	}

	[IteratorStateMachine(typeof(GFDDPKHPFJH))]
	private IEnumerator ECLKLKPBKJO()
	{
		//yield-return decompiler failed: Could not find currentField
		return new GFDDPKHPFJH(0)
		{
			_003C_003E4__this = this
		};
	}

	private void JEIPMMOLCHJ()
	{
		HANOCALKHDL[2] = IBCPGDGGKBE(HANOCALKHDL[0], HANOCALKHDL[1], NBLBGOJDHKI);
		PFKJDOFIELG.set_Item((object)"onupdateparams", (object)HANOCALKHDL[2]);
		if (NBLBGOJDHKI == 1f)
		{
			PFKJDOFIELG.set_Item((object)"onupdateparams", (object)HANOCALKHDL[1]);
		}
	}

	private void COGJLNHMCKO()
	{
		for (int i = 0; i < FCCBAOGFLFI.GetLength(0); i++)
		{
			FCCBAOGFLFI[i][2].r = IBCPGDGGKBE(FCCBAOGFLFI[i][0].r, FCCBAOGFLFI[i][1].r, NBLBGOJDHKI);
			FCCBAOGFLFI[i][2].g = IBCPGDGGKBE(FCCBAOGFLFI[i][0].g, FCCBAOGFLFI[i][1].g, NBLBGOJDHKI);
			FCCBAOGFLFI[i][2].b = IBCPGDGGKBE(FCCBAOGFLFI[i][0].b, FCCBAOGFLFI[i][1].b, NBLBGOJDHKI);
			FCCBAOGFLFI[i][2].a = IBCPGDGGKBE(FCCBAOGFLFI[i][0].a, FCCBAOGFLFI[i][1].a, NBLBGOJDHKI);
		}
		if ((bool)GetComponent<Renderer>())
		{
			for (int j = 0; j < FCCBAOGFLFI.GetLength(0); j++)
			{
				GetComponent<Renderer>().materials[j].SetColor(JEIMOCOGOAC.ToString(), FCCBAOGFLFI[j][2]);
			}
		}
		else if ((bool)GetComponent<Light>())
		{
			GetComponent<Light>().color = FCCBAOGFLFI[0][2];
		}
		if (NBLBGOJDHKI != 1f)
		{
			return;
		}
		if ((bool)GetComponent<Renderer>())
		{
			for (int k = 0; k < FCCBAOGFLFI.GetLength(0); k++)
			{
				GetComponent<Renderer>().materials[k].SetColor(JEIMOCOGOAC.ToString(), FCCBAOGFLFI[k][1]);
			}
		}
		else if ((bool)GetComponent<Light>())
		{
			GetComponent<Light>().color = FCCBAOGFLFI[0][1];
		}
	}

	public static void HBDFLNIKJNL(int KABDNJFGKME)
	{
		if ((bool)DCCNJGMEHLP)
		{
			DCCNJGMEHLP.transform.position = new Vector3(DCCNJGMEHLP.transform.position.x, DCCNJGMEHLP.transform.position.y, KABDNJFGKME);
		}
	}

	private static string NJDHCGONBCM()
	{
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)/*Error near IL_0004: Stack underflow*/ >= (int)((uint[])/*Error near IL_0002: Stack underflow*/)[3])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ != /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0006: Unknown opcode: 0x24*/;
	}

	public static void EDBBHPPECCD(Transform[] LJOKKHADJFE, Color DEMILDDLMBN)
	{
		if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: Unknown opcode: 0xBC*/;
	}

	public static void FANBMNGPLKC(GameObject IEELGIJIDAL, string PAPJDGEPNMB)
	{
		Component[] components = IEELGIJIDAL.GetComponents<iTween>();
		components = components;
		for (int i = 0; i < components.Length; i++)
		{
			iTween iTween2 = (iTween)components[i];
			if ((iTween2.type + iTween2.method).Substring(0, PAPJDGEPNMB.Length).ToLower() == PAPJDGEPNMB.ToLower())
			{
				if (iTween2.delay > 0f)
				{
					iTween2.delay -= Time.time - iTween2.PGDGGNMOGDP;
					iTween2.StopCoroutine("FDHIGFDEBHH");
				}
				iTween2.isPaused = true;
				iTween2.enabled = false;
			}
		}
	}

	private static void EEJBPHLJJAC(GameObject IEELGIJIDAL, Hashtable FJOHFBDLKDH)
	{
		if (!FJOHFBDLKDH.Contains("id"))
		{
			FJOHFBDLKDH.set_Item((object)"id", (object)NJDHCGONBCM());
		}
		if (!FJOHFBDLKDH.Contains("target"))
		{
			FJOHFBDLKDH.set_Item((object)"target", (object)IEELGIJIDAL);
		}
		tweens.Insert(0, FJOHFBDLKDH);
		IEELGIJIDAL.AddComponent<iTween>();
	}

	private void BHDKIBHJMPF()
	{
		if (PBGFMCGGHEL)
		{
			KODPKLHJJEP = NHAHNKEHENN.localPosition;
		}
		else
		{
			KODPKLHJJEP = NHAHNKEHENN.position;
		}
		Vector3 eulerAngles = default;
		if (PFKJDOFIELG.Contains("looktarget"))
		{
			eulerAngles = NHAHNKEHENN.eulerAngles;
			NHAHNKEHENN.eulerAngles = PAKJJPFFOKK[3];
		}
		if (NBLBGOJDHKI == 0f)
		{
			NHAHNKEHENN.Translate(PAKJJPFFOKK[1], PCFMJBDHPJF);
		}
		if (PBGFMCGGHEL)
		{
			NHAHNKEHENN.localPosition = PAKJJPFFOKK[0];
		}
		else
		{
			NHAHNKEHENN.position = PAKJJPFFOKK[0];
		}
		float num = 1f - NBLBGOJDHKI;
		PAKJJPFFOKK[2].x = UnityEngine.Random.Range((0f - PAKJJPFFOKK[1].x) * num, PAKJJPFFOKK[1].x * num);
		PAKJJPFFOKK[2].y = UnityEngine.Random.Range((0f - PAKJJPFFOKK[1].y) * num, PAKJJPFFOKK[1].y * num);
		PAKJJPFFOKK[2].z = UnityEngine.Random.Range((0f - PAKJJPFFOKK[1].z) * num, PAKJJPFFOKK[1].z * num);
		if (PBGFMCGGHEL)
		{
			NHAHNKEHENN.localPosition += PAKJJPFFOKK[2];
		}
		else
		{
			NHAHNKEHENN.position += PAKJJPFFOKK[2];
		}
		if (PFKJDOFIELG.Contains("looktarget"))
		{
			NHAHNKEHENN.eulerAngles = eulerAngles;
		}
		BDBKKPEDNBH = NHAHNKEHENN.position;
		if (NIMPDDBINPK)
		{
			NHAHNKEHENN.position = KODPKLHJJEP;
			GetComponent<Rigidbody>().MovePosition(BDBKKPEDNBH);
		}
	}

	public static Vector3 APGGMBIGGCI(Transform[] LJOKKHADJFE, float CJKIMHCCNEJ)
	{
		Vector3[] array = new Vector3[LJOKKHADJFE.Length];
		for (int i = 0; i < LJOKKHADJFE.Length; i++)
		{
			array[i] = LJOKKHADJFE[i].position;
		}
		return LGIABKCELPL(ALAKOOLLCGF(array), CJKIMHCCNEJ);
	}

	public static void ALCIMKCMNGC(Transform[] ODKPJDPIGOE)
	{
		if (ODKPJDPIGOE.Length != 0)
		{
			Vector3[] array = new Vector3[ODKPJDPIGOE.Length];
			for (int i = 0; i < ODKPJDPIGOE.Length; i++)
			{
				array[i] = ODKPJDPIGOE[i].position;
			}
			AKJHLMPJKGL(array, FFMHJCCPHLM.DEMILDDLMBN, "handles");
		}
	}

	public static void CDKCNLCIOFP(Hashtable FJOHFBDLKDH)
	{
		if ((bool)DCCNJGMEHLP)
		{
			BKGCAIKFCGC(DCCNJGMEHLP, FJOHFBDLKDH);
		}
		else
		{
			UnityEngine.Debug.LogError("iTween Error: You must first add a camera fade object with CameraFadeAdd() before atttempting to use camera fading.");
		}
	}

	public static float FHOICBFEHEM(Vector3[] LJOKKHADJFE)
	{
		float num = 0f;
		Vector3[] nGIFFMKPDGO = ALAKOOLLCGF(LJOKKHADJFE);
		Vector3 a = LGIABKCELPL(nGIFFMKPDGO, 0f);
		int num2 = LJOKKHADJFE.Length * 20;
		for (int i = 1; i <= num2; i++)
		{
			float gIANBBJADPH = (float)i / (float)num2;
			Vector3 vector = LGIABKCELPL(nGIFFMKPDGO, gIANBBJADPH);
			num += Vector3.Distance(a, vector);
			a = vector;
		}
		return num;
	}

	public static void OGBKKGKEIDO(GameObject IEELGIJIDAL, Vector3 NLEPJEHDPIN, float LMPKNNDBFFF)
	{
		OGBKKGKEIDO(IEELGIJIDAL, BICOKLEPKMA("scale", NLEPJEHDPIN, "time", LMPKNNDBFFF));
	}

	public static void OFCHJEBIIKP(string PAPJDGEPNMB)
	{
		ArrayList arrayList = new ArrayList();
		for (int i = 0; i < tweens.Count; i++)
		{
			GameObject value = (GameObject)tweens.get_Item(i).get_Item((object)"target");
			arrayList.Insert(arrayList.Count, value);
		}
		for (int j = 0; j < arrayList.Count; j++)
		{
			OFCHJEBIIKP((GameObject)arrayList.get_Item(j), PAPJDGEPNMB);
		}
	}

	public static Vector3 APGGMBIGGCI(Vector3[] LJOKKHADJFE, float CJKIMHCCNEJ)
	{
		return LGIABKCELPL(ALAKOOLLCGF(LJOKKHADJFE), CJKIMHCCNEJ);
	}

	private float HJDJNEINBJB(float NJPCFFBMAFP, float IMBDBDFDNLH)
	{
		float num = 9f;
		if (IMBDBDFDNLH == 0f)
		{
			return 0f;
		}
		if (IMBDBDFDNLH == 1f)
		{
			return 0f;
		}
		float num2 = 0.3f;
		num = num2 / ((float)Math.PI * 2f) * Mathf.Asin(0f);
		return NJPCFFBMAFP * Mathf.Pow(2f, -10f * IMBDBDFDNLH) * Mathf.Sin((IMBDBDFDNLH * 1f - num) * ((float)Math.PI * 2f) / num2);
	}

	private float HABHBDBIDBI(float CONEILLICCH, float JCECOLIPJCB, float IMBDBDFDNLH)
	{
		JCECOLIPJCB -= CONEILLICCH;
		IMBDBDFDNLH /= 1f;
		float num = 1.70158f;
		return JCECOLIPJCB * IMBDBDFDNLH * IMBDBDFDNLH * ((num + 1f) * IMBDBDFDNLH - num) + CONEILLICCH;
	}

	public static void MDFKAFCNIGC(Texture2D AOADCNPBNJH)
	{
		_ = (bool)DCCNJGMEHLP;
	}

	public static void KNEADAJNGIN(GameObject IEELGIJIDAL, Vector3 LLKOLAIIBDB, float LMPKNNDBFFF)
	{
		KNEADAJNGIN(IEELGIJIDAL, BICOKLEPKMA("rotation", LLKOLAIIBDB, "time", LMPKNNDBFFF));
	}

	private float GBPKLFFHJNB(float CONEILLICCH, float JCECOLIPJCB, float IMBDBDFDNLH)
	{
		JCECOLIPJCB -= CONEILLICCH;
		return JCECOLIPJCB * IMBDBDFDNLH * IMBDBDFDNLH * IMBDBDFDNLH * IMBDBDFDNLH * IMBDBDFDNLH + CONEILLICCH;
	}

	private void EAHCOCDHHBH()
	{
		GLGDOOACBEK[2].x = IBCPGDGGKBE(GLGDOOACBEK[0].x, GLGDOOACBEK[1].x, NBLBGOJDHKI);
		GLGDOOACBEK[2].y = IBCPGDGGKBE(GLGDOOACBEK[0].y, GLGDOOACBEK[1].y, NBLBGOJDHKI);
		GLGDOOACBEK[2].width = IBCPGDGGKBE(GLGDOOACBEK[0].width, GLGDOOACBEK[1].width, NBLBGOJDHKI);
		GLGDOOACBEK[2].height = IBCPGDGGKBE(GLGDOOACBEK[0].height, GLGDOOACBEK[1].height, NBLBGOJDHKI);
		PFKJDOFIELG.set_Item((object)"onupdateparams", (object)GLGDOOACBEK[2]);
		if (NBLBGOJDHKI == 1f)
		{
			PFKJDOFIELG.set_Item((object)"onupdateparams", (object)GLGDOOACBEK[1]);
		}
	}

	public static void KNNFDNGGBDI(Transform[] ODKPJDPIGOE)
	{
		//IL_0004: Invalid comparison between I4 and Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (7 >= (int)/*Error near IL_0003: ldarg 3 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0007: Stack underflow*// /*Error near IL_0007: Stack underflow*/;
		/*Error near IL_0007: Unknown opcode: 0xBF*/;
	}

	public static void NBLAOFJLOHB(GameObject IEELGIJIDAL, Hashtable FJOHFBDLKDH)
	{
		Color color = default;
		Color color2 = default;
		FJOHFBDLKDH = ANDDGHLGHHN(FJOHFBDLKDH);
		if (!FJOHFBDLKDH.Contains("includechildren") || (bool)FJOHFBDLKDH.get_Item((object)"includechildren"))
		{
			foreach (Transform item in IEELGIJIDAL.transform)
			{
				Hashtable hashtable = (Hashtable)FJOHFBDLKDH.Clone();
				hashtable.set_Item((object)"ischild", (object)true);
				NBLAOFJLOHB(item.gameObject, hashtable);
			}
		}
		if (!FJOHFBDLKDH.Contains("easetype"))
		{
			FJOHFBDLKDH.Add("easetype", NCIPIOHCONP.linear);
		}
		if ((bool)IEELGIJIDAL.GetComponent<Renderer>())
		{
			color2 = (color = IEELGIJIDAL.GetComponent<Renderer>().material.color);
		}
		else if ((bool)IEELGIJIDAL.GetComponent<Light>())
		{
			color2 = (color = IEELGIJIDAL.GetComponent<Light>().color);
		}
		if (FJOHFBDLKDH.Contains("color"))
		{
			color = (Color)FJOHFBDLKDH.get_Item((object)"color");
		}
		else
		{
			if (FJOHFBDLKDH.Contains("r"))
			{
				color.r = (float)FJOHFBDLKDH.get_Item((object)"r");
			}
			if (FJOHFBDLKDH.Contains("g"))
			{
				color.g = (float)FJOHFBDLKDH.get_Item((object)"g");
			}
			if (FJOHFBDLKDH.Contains("b"))
			{
				color.b = (float)FJOHFBDLKDH.get_Item((object)"b");
			}
			if (FJOHFBDLKDH.Contains("a"))
			{
				color.a = (float)FJOHFBDLKDH.get_Item((object)"a");
			}
		}
		if (FJOHFBDLKDH.Contains("amount"))
		{
			color.a = (float)FJOHFBDLKDH.get_Item((object)"amount");
			FJOHFBDLKDH.Remove("amount");
		}
		else if (FJOHFBDLKDH.Contains("alpha"))
		{
			color.a = (float)FJOHFBDLKDH.get_Item((object)"alpha");
			FJOHFBDLKDH.Remove("alpha");
		}
		if ((bool)IEELGIJIDAL.GetComponent<Renderer>())
		{
			IEELGIJIDAL.GetComponent<Renderer>().material.color = color;
		}
		else if ((bool)IEELGIJIDAL.GetComponent<Light>())
		{
			IEELGIJIDAL.GetComponent<Light>().color = color;
		}
		FJOHFBDLKDH.set_Item((object)"color", (object)color2);
		FJOHFBDLKDH.set_Item((object)"type", (object)"color");
		FJOHFBDLKDH.set_Item((object)"method", (object)"to");
		EEJBPHLJJAC(IEELGIJIDAL, FJOHFBDLKDH);
	}

	private void HNOOGODABFK()
	{
		GPPOHFOPMPD = new Vector2[3];
		if (PFKJDOFIELG.Contains("audiosource"))
		{
			FBFFLABMBKP = (AudioSource)PFKJDOFIELG.get_Item((object)"audiosource");
		}
		else if ((bool)GetComponent<AudioSource>())
		{
			FBFFLABMBKP = GetComponent<AudioSource>();
		}
		else
		{
			UnityEngine.Debug.LogError("iTween Error: AudioTo requires an AudioSource.");
			FKBEHNIDJED();
		}
		GPPOHFOPMPD[0] = (GPPOHFOPMPD[1] = new Vector2(FBFFLABMBKP.volume, FBFFLABMBKP.pitch));
		if (PFKJDOFIELG.Contains("volume"))
		{
			GPPOHFOPMPD[1].x = (float)PFKJDOFIELG.get_Item((object)"volume");
		}
		if (PFKJDOFIELG.Contains("pitch"))
		{
			GPPOHFOPMPD[1].y = (float)PFKJDOFIELG.get_Item((object)"pitch");
		}
	}

	public static int PLOJGEPEHHL(GameObject IEELGIJIDAL)
	{
		Component[] components = IEELGIJIDAL.GetComponents<iTween>();
		return components.Length;
	}

	[IteratorStateMachine(typeof(MJHMBNOFPIL))]
	private IEnumerator LDNONHIFAFC()
	{
		//yield-return decompiler failed: Could not find currentField
		return new MJHMBNOFPIL(0)
		{
			_003C_003E4__this = this
		};
	}

	private iTween(Hashtable PMLLAOBEDGB)
	{
		PFKJDOFIELG = PMLLAOBEDGB;
	}

	private void OCFCKEGODPM()
	{
		switch (type)
		{
		case "value":
			switch (method)
			{
			case "float":
				MHDDKMFNMLP();
				GHMDDJNJGPG = JEIPMMOLCHJ;
				break;
			case "vector2":
				PHKCBABAMOG();
				GHMDDJNJGPG = IPHDEJPINPH;
				break;
			case "vector3":
				BBEFPMPJMFM();
				GHMDDJNJGPG = DOPLDKNHKOA;
				break;
			case "color":
				MHINLGMJPLC();
				GHMDDJNJGPG = FMNOMNMBIKG;
				break;
			case "rect":
				EGGMFDGOPHM();
				GHMDDJNJGPG = EAHCOCDHHBH;
				break;
			}
			break;
		case "color":
		{
			string text = method;
			if (text == "to")
			{
				POIDJAMJAKO();
				GHMDDJNJGPG = COGJLNHMCKO;
			}
			break;
		}
		case "audio":
		{
			string text = method;
			if (text == "to")
			{
				HNOOGODABFK();
				GHMDDJNJGPG = APMOKNEGILO;
			}
			break;
		}
		case "move":
			switch (method)
			{
			case "to":
				if (PFKJDOFIELG.Contains("path"))
				{
					FGALGHOMGNK();
					GHMDDJNJGPG = OOIIFKPMIBO;
				}
				else
				{
					OHHNOPHLFEL();
					GHMDDJNJGPG = PGJHEHGOLCB;
				}
				break;
			case "by":
			case "add":
				KNKCFDBDICH();
				GHMDDJNJGPG = PBALHMBCNDK;
				break;
			}
			break;
		case "scale":
			switch (method)
			{
			case "to":
				FIDICFKEFIL();
				GHMDDJNJGPG = BKFLAOKHHKF;
				break;
			case "by":
				IPFGJMEGGCB();
				GHMDDJNJGPG = BKFLAOKHHKF;
				break;
			case "add":
				IEFCHMDGPAF();
				GHMDDJNJGPG = BKFLAOKHHKF;
				break;
			}
			break;
		case "rotate":
			switch (method)
			{
			case "to":
				BNNOAGEEGIN();
				GHMDDJNJGPG = IMKGJJPEEGE;
				break;
			case "add":
				MDINPALEHII();
				GHMDDJNJGPG = JGGBEOHNIED;
				break;
			case "by":
				GKKMGAAGJAC();
				GHMDDJNJGPG = JGGBEOHNIED;
				break;
			}
			break;
		case "shake":
			switch (method)
			{
			case "position":
				HPKBBPDGKNE();
				GHMDDJNJGPG = BHDKIBHJMPF;
				break;
			case "scale":
				JKOBCKFGJJA();
				GHMDDJNJGPG = MBPJCOLCMFI;
				break;
			case "rotation":
				OOJLCPHCNMH();
				GHMDDJNJGPG = FAGKDLOLHEP;
				break;
			}
			break;
		case "punch":
			switch (method)
			{
			case "position":
				IECOCBFPBPI();
				GHMDDJNJGPG = HFAEDLFCJOG;
				break;
			case "rotation":
				EDFLILCIDEM();
				GHMDDJNJGPG = IICDJALHMJP;
				break;
			case "scale":
				CONALCFKKGG();
				GHMDDJNJGPG = EOKPGCDKAOF;
				break;
			}
			break;
		case "look":
		{
			string text = method;
			if (text == "to")
			{
				NOJKEEIBIOF();
				GHMDDJNJGPG = EIGFIOBAPJC;
			}
			break;
		}
		case "stab":
			NFDANGEBJLB();
			GHMDDJNJGPG = KANOONAPJKH;
			break;
		}
	}

	private float LJMHCGOEGBG(float CONEILLICCH, float JCECOLIPJCB, float IMBDBDFDNLH)
	{
		IMBDBDFDNLH = Mathf.Clamp01(IMBDBDFDNLH);
		IMBDBDFDNLH = (Mathf.Sin(IMBDBDFDNLH * (float)Math.PI * (0.2f + 2.5f * IMBDBDFDNLH * IMBDBDFDNLH * IMBDBDFDNLH)) * Mathf.Pow(1f - IMBDBDFDNLH, 2.2f) + IMBDBDFDNLH) * (1f + 1.2f * (1f - IMBDBDFDNLH));
		return CONEILLICCH + (JCECOLIPJCB - CONEILLICCH) * IMBDBDFDNLH;
	}

	private static void AKJHLMPJKGL(Vector3[] ODKPJDPIGOE, Color DEMILDDLMBN, string FGEAAFIPBCE)
	{
		Gizmos.color = DEMILDDLMBN;
		for (int i = 0; i < ODKPJDPIGOE.Length - 1; i++)
		{
			if (FGEAAFIPBCE == "gizmos")
			{
				Gizmos.DrawLine(ODKPJDPIGOE[i], ODKPJDPIGOE[i + 1]);
			}
			else if (FGEAAFIPBCE == "handles")
			{
				UnityEngine.Debug.LogError("iTween Error: Drawing a line with Handles is temporarily disabled because of compatability issues with Unity 2.6!");
			}
		}
	}

	public static int PLOJGEPEHHL(GameObject IEELGIJIDAL, string PAPJDGEPNMB)
	{
		int num = 0;
		Component[] components = IEELGIJIDAL.GetComponents<iTween>();
		components = components;
		for (int i = 0; i < components.Length; i++)
		{
			iTween iTween2 = (iTween)components[i];
			if ((iTween2.type + iTween2.method).Substring(0, PAPJDGEPNMB.Length).ToLower() == PAPJDGEPNMB.ToLower())
			{
				num++;
			}
		}
		return num;
	}

	private void FIDICFKEFIL()
	{
		PAKJJPFFOKK = new Vector3[3];
		PAKJJPFFOKK[0] = (PAKJJPFFOKK[1] = NHAHNKEHENN.localScale);
		if (PFKJDOFIELG.Contains("scale"))
		{
			if (PFKJDOFIELG.get_Item((object)"scale").GetType() == typeof(Transform))
			{
				Transform transform = (Transform)PFKJDOFIELG.get_Item((object)"scale");
				PAKJJPFFOKK[1] = transform.localScale;
			}
			else if (PFKJDOFIELG.get_Item((object)"scale").GetType() == typeof(Vector3))
			{
				PAKJJPFFOKK[1] = (Vector3)PFKJDOFIELG.get_Item((object)"scale");
			}
		}
		else
		{
			if (PFKJDOFIELG.Contains("x"))
			{
				PAKJJPFFOKK[1].x = (float)PFKJDOFIELG.get_Item((object)"x");
			}
			if (PFKJDOFIELG.Contains("y"))
			{
				PAKJJPFFOKK[1].y = (float)PFKJDOFIELG.get_Item((object)"y");
			}
			if (PFKJDOFIELG.Contains("z"))
			{
				PAKJJPFFOKK[1].z = (float)PFKJDOFIELG.get_Item((object)"z");
			}
		}
		if (PFKJDOFIELG.Contains("speed"))
		{
			float num = Math.Abs(Vector3.Distance(PAKJJPFFOKK[0], PAKJJPFFOKK[1]));
			time = num / (float)PFKJDOFIELG.get_Item((object)"speed");
		}
	}

	public static void OKEGCKNFLDL(GameObject IEELGIJIDAL, Hashtable FJOHFBDLKDH)
	{
		FJOHFBDLKDH = ANDDGHLGHHN(FJOHFBDLKDH);
		FJOHFBDLKDH.set_Item((object)"type", (object)"move");
		FJOHFBDLKDH.set_Item((object)"method", (object)"by");
		EEJBPHLJJAC(IEELGIJIDAL, FJOHFBDLKDH);
	}

	private void Awake()
	{
		NHAHNKEHENN = transform;
		POICMCLCIKL();
		MMDFHOFOJLG = Time.realtimeSinceStartup;
	}

	public static void JJKMFIINDLH(GameObject IEELGIJIDAL, Vector3 ADJPNLHAAGF, float LMPKNNDBFFF)
	{
		JJKMFIINDLH(IEELGIJIDAL, BICOKLEPKMA("amount", ADJPNLHAAGF, "time", LMPKNNDBFFF));
	}

	public static void BHMDCJKMCID(GameObject IEELGIJIDAL, Vector3 OPADFCOKLIM, float LMPKNNDBFFF)
	{
		BHMDCJKMCID(IEELGIJIDAL, BICOKLEPKMA("position", OPADFCOKLIM, "time", LMPKNNDBFFF));
	}

	public static void JHEBDLLAFFJ(GameObject IEELGIJIDAL, Color DEMILDDLMBN, float LMPKNNDBFFF)
	{
		JHEBDLLAFFJ(IEELGIJIDAL, BICOKLEPKMA("color", DEMILDDLMBN, "time", LMPKNNDBFFF));
	}

	public static void BEBCNIHBEPL(GameObject IEELGIJIDAL, Hashtable FJOHFBDLKDH)
	{
		FJOHFBDLKDH = ANDDGHLGHHN(FJOHFBDLKDH);
		FJOHFBDLKDH.set_Item((object)"type", (object)"punch");
		FJOHFBDLKDH.set_Item((object)"method", (object)"position");
		FJOHFBDLKDH.set_Item((object)"easetype", (object)NCIPIOHCONP.punch);
		EEJBPHLJJAC(IEELGIJIDAL, FJOHFBDLKDH);
	}

	private void OOIIFKPMIBO()
	{
		KODPKLHJJEP = NHAHNKEHENN.position;
		float value = IBCPGDGGKBE(0f, 1f, NBLBGOJDHKI);
		if (PBGFMCGGHEL)
		{
			NHAHNKEHENN.localPosition = LJOKKHADJFE.LGIABKCELPL(Mathf.Clamp(value, 0f, 1f));
		}
		else
		{
			NHAHNKEHENN.position = LJOKKHADJFE.LGIABKCELPL(Mathf.Clamp(value, 0f, 1f));
		}
		if (PFKJDOFIELG.Contains("orienttopath") && (bool)PFKJDOFIELG.get_Item((object)"orienttopath"))
		{
			float num = ((!PFKJDOFIELG.Contains("lookahead")) ? FFMHJCCPHLM.DJHIKFDPBNL : ((float)PFKJDOFIELG.get_Item((object)"lookahead")));
			float value2 = IBCPGDGGKBE(0f, 1f, Mathf.Min(1f, NBLBGOJDHKI + num));
			PFKJDOFIELG.set_Item((object)"looktarget", (object)LJOKKHADJFE.LGIABKCELPL(Mathf.Clamp(value2, 0f, 1f)));
		}
		BDBKKPEDNBH = NHAHNKEHENN.position;
		if (NIMPDDBINPK)
		{
			NHAHNKEHENN.position = KODPKLHJJEP;
			GetComponent<Rigidbody>().MovePosition(BDBKKPEDNBH);
		}
	}

	private float JGHAMOOOFJK(float CONEILLICCH, float JCECOLIPJCB, float IMBDBDFDNLH)
	{
		JCECOLIPJCB -= CONEILLICCH;
		return (0f - JCECOLIPJCB) * (Mathf.Sqrt(1f - IMBDBDFDNLH * IMBDBDFDNLH) - 1f) + CONEILLICCH;
	}

	private void FMNOMNMBIKG()
	{
		FCCBAOGFLFI[0][2].r = IBCPGDGGKBE(FCCBAOGFLFI[0][0].r, FCCBAOGFLFI[0][1].r, NBLBGOJDHKI);
		FCCBAOGFLFI[0][2].g = IBCPGDGGKBE(FCCBAOGFLFI[0][0].g, FCCBAOGFLFI[0][1].g, NBLBGOJDHKI);
		FCCBAOGFLFI[0][2].b = IBCPGDGGKBE(FCCBAOGFLFI[0][0].b, FCCBAOGFLFI[0][1].b, NBLBGOJDHKI);
		FCCBAOGFLFI[0][2].a = IBCPGDGGKBE(FCCBAOGFLFI[0][0].a, FCCBAOGFLFI[0][1].a, NBLBGOJDHKI);
		PFKJDOFIELG.set_Item((object)"onupdateparams", (object)FCCBAOGFLFI[0][2]);
		if (NBLBGOJDHKI == 1f)
		{
			PFKJDOFIELG.set_Item((object)"onupdateparams", (object)FCCBAOGFLFI[0][1]);
		}
	}

	public static void EOLONOPHFPE(float ADJPNLHAAGF, float LMPKNNDBFFF)
	{
		if ((bool)DCCNJGMEHLP)
		{
			EOLONOPHFPE(BICOKLEPKMA("amount", ADJPNLHAAGF, "time", LMPKNNDBFFF));
		}
		else
		{
			UnityEngine.Debug.LogError("iTween Error: You must first add a camera fade object with CameraFadeAdd() before atttempting to use camera fading.");
		}
	}

	public static void OENNGJFHFEG(GameObject IEELGIJIDAL, Vector3 ADJPNLHAAGF, float LMPKNNDBFFF)
	{
		OENNGJFHFEG(IEELGIJIDAL, BICOKLEPKMA("amount", ADJPNLHAAGF, "time", LMPKNNDBFFF));
	}

	public static void PDCGPDCIKPM(Transform[] LJOKKHADJFE)
	{
		if (LJOKKHADJFE.Length != 0)
		{
			Vector3[] array = new Vector3[LJOKKHADJFE.Length];
			for (int i = 0; i < LJOKKHADJFE.Length; i++)
			{
				array[i] = LJOKKHADJFE[i].position;
			}
			JDJLGEJOMEB(array, FFMHJCCPHLM.DEMILDDLMBN, "handles");
		}
	}

	private void CONALCFKKGG()
	{
		PAKJJPFFOKK = new Vector3[3];
		PAKJJPFFOKK[0] = NHAHNKEHENN.localScale;
		PAKJJPFFOKK[1] = Vector3.zero;
		if (PFKJDOFIELG.Contains("amount"))
		{
			PAKJJPFFOKK[1] = (Vector3)PFKJDOFIELG.get_Item((object)"amount");
			return;
		}
		if (PFKJDOFIELG.Contains("x"))
		{
			PAKJJPFFOKK[1].x = (float)PFKJDOFIELG.get_Item((object)"x");
		}
		if (PFKJDOFIELG.Contains("y"))
		{
			PAKJJPFFOKK[1].y = (float)PFKJDOFIELG.get_Item((object)"y");
		}
		if (PFKJDOFIELG.Contains("z"))
		{
			PAKJJPFFOKK[1].z = (float)PFKJDOFIELG.get_Item((object)"z");
		}
	}

	private float IDOKOIMDANL(float CONEILLICCH, float JCECOLIPJCB, float IMBDBDFDNLH)
	{
		IMBDBDFDNLH--;
		JCECOLIPJCB -= CONEILLICCH;
		return JCECOLIPJCB * (IMBDBDFDNLH * IMBDBDFDNLH * IMBDBDFDNLH * IMBDBDFDNLH * IMBDBDFDNLH + 1f) + CONEILLICCH;
	}

	public static void MKMPGNINAGM(GameObject IEELGIJIDAL, Hashtable FJOHFBDLKDH)
	{
		FJOHFBDLKDH = ANDDGHLGHHN(FJOHFBDLKDH);
		if (FJOHFBDLKDH.Contains("looktarget") && FJOHFBDLKDH.get_Item((object)"looktarget").GetType() == typeof(Transform))
		{
			Transform transform = (Transform)FJOHFBDLKDH.get_Item((object)"looktarget");
			FJOHFBDLKDH.set_Item((object)"position", (object)new Vector3(transform.position.x, transform.position.y, transform.position.z));
			FJOHFBDLKDH.set_Item((object)"rotation", (object)new Vector3(transform.eulerAngles.x, transform.eulerAngles.y, transform.eulerAngles.z));
		}
		FJOHFBDLKDH.set_Item((object)"type", (object)"look");
		FJOHFBDLKDH.set_Item((object)"method", (object)"to");
		EEJBPHLJJAC(IEELGIJIDAL, FJOHFBDLKDH);
	}

	private void LJCNOEBMHBC()
	{
	}

	public static void LICIFBEJFGK(GameObject IEELGIJIDAL, Hashtable FJOHFBDLKDH)
	{
		FJOHFBDLKDH = ANDDGHLGHHN(FJOHFBDLKDH);
		FJOHFBDLKDH.set_Item((object)"type", (object)"scale");
		FJOHFBDLKDH.set_Item((object)"method", (object)"add");
		EEJBPHLJJAC(IEELGIJIDAL, FJOHFBDLKDH);
	}

	private void IICDJALHMJP()
	{
		KODPKLHJJEP = NHAHNKEHENN.eulerAngles;
		if (PAKJJPFFOKK[1].x > 0f)
		{
			PAKJJPFFOKK[2].x = HJDJNEINBJB(PAKJJPFFOKK[1].x, NBLBGOJDHKI);
		}
		else if (PAKJJPFFOKK[1].x < 0f)
		{
			PAKJJPFFOKK[2].x = 0f - HJDJNEINBJB(Mathf.Abs(PAKJJPFFOKK[1].x), NBLBGOJDHKI);
		}
		if (PAKJJPFFOKK[1].y > 0f)
		{
			PAKJJPFFOKK[2].y = HJDJNEINBJB(PAKJJPFFOKK[1].y, NBLBGOJDHKI);
		}
		else if (PAKJJPFFOKK[1].y < 0f)
		{
			PAKJJPFFOKK[2].y = 0f - HJDJNEINBJB(Mathf.Abs(PAKJJPFFOKK[1].y), NBLBGOJDHKI);
		}
		if (PAKJJPFFOKK[1].z > 0f)
		{
			PAKJJPFFOKK[2].z = HJDJNEINBJB(PAKJJPFFOKK[1].z, NBLBGOJDHKI);
		}
		else if (PAKJJPFFOKK[1].z < 0f)
		{
			PAKJJPFFOKK[2].z = 0f - HJDJNEINBJB(Mathf.Abs(PAKJJPFFOKK[1].z), NBLBGOJDHKI);
		}
		NHAHNKEHENN.Rotate(PAKJJPFFOKK[2] - PAKJJPFFOKK[3], PCFMJBDHPJF);
		PAKJJPFFOKK[3] = PAKJJPFFOKK[2];
		BDBKKPEDNBH = NHAHNKEHENN.eulerAngles;
		if (NIMPDDBINPK)
		{
			NHAHNKEHENN.eulerAngles = KODPKLHJJEP;
			GetComponent<Rigidbody>().MoveRotation(Quaternion.Euler(BDBKKPEDNBH));
		}
	}

	public static void OFCHJEBIIKP(GameObject IEELGIJIDAL, string PAPJDGEPNMB, bool DCPJPFOCPKL)
	{
		Component[] components = IEELGIJIDAL.GetComponents<iTween>();
		components = components;
		for (int i = 0; i < components.Length; i++)
		{
			iTween iTween2 = (iTween)components[i];
			if ((iTween2.type + iTween2.method).Substring(0, PAPJDGEPNMB.Length).ToLower() == PAPJDGEPNMB.ToLower())
			{
				iTween2.FKBEHNIDJED();
			}
		}
		if (!DCPJPFOCPKL)
		{
			return;
		}
		foreach (Transform item in IEELGIJIDAL.transform)
		{
			OFCHJEBIIKP(item.gameObject, PAPJDGEPNMB, DCPJPFOCPKL: true);
		}
	}

	private void BNNOAGEEGIN()
	{
		PAKJJPFFOKK = new Vector3[3];
		if (PBGFMCGGHEL)
		{
			PAKJJPFFOKK[0] = (PAKJJPFFOKK[1] = NHAHNKEHENN.localEulerAngles);
		}
		else
		{
			PAKJJPFFOKK[0] = (PAKJJPFFOKK[1] = NHAHNKEHENN.eulerAngles);
		}
		if (PFKJDOFIELG.Contains("rotation"))
		{
			if (PFKJDOFIELG.get_Item((object)"rotation").GetType() == typeof(Transform))
			{
				Transform transform = (Transform)PFKJDOFIELG.get_Item((object)"rotation");
				PAKJJPFFOKK[1] = transform.eulerAngles;
			}
			else if (PFKJDOFIELG.get_Item((object)"rotation").GetType() == typeof(Vector3))
			{
				PAKJJPFFOKK[1] = (Vector3)PFKJDOFIELG.get_Item((object)"rotation");
			}
		}
		else
		{
			if (PFKJDOFIELG.Contains("x"))
			{
				PAKJJPFFOKK[1].x = (float)PFKJDOFIELG.get_Item((object)"x");
			}
			if (PFKJDOFIELG.Contains("y"))
			{
				PAKJJPFFOKK[1].y = (float)PFKJDOFIELG.get_Item((object)"y");
			}
			if (PFKJDOFIELG.Contains("z"))
			{
				PAKJJPFFOKK[1].z = (float)PFKJDOFIELG.get_Item((object)"z");
			}
		}
		PAKJJPFFOKK[1] = new Vector3(NNEBJLGPGOM(PAKJJPFFOKK[0].x, PAKJJPFFOKK[1].x, 1f), NNEBJLGPGOM(PAKJJPFFOKK[0].y, PAKJJPFFOKK[1].y, 1f), NNEBJLGPGOM(PAKJJPFFOKK[0].z, PAKJJPFFOKK[1].z, 1f));
		if (PFKJDOFIELG.Contains("speed"))
		{
			float num = Math.Abs(Vector3.Distance(PAKJJPFFOKK[0], PAKJJPFFOKK[1]));
			time = num / (float)PFKJDOFIELG.get_Item((object)"speed");
		}
	}

	public static void POKJIOIGHCL(GameObject IEELGIJIDAL, Hashtable FJOHFBDLKDH)
	{
		NBLAOFJLOHB(IEELGIJIDAL, FJOHFBDLKDH);
	}

	public static void HBMKOIOOGFH(GameObject IEELGIJIDAL, Hashtable FJOHFBDLKDH)
	{
		FJOHFBDLKDH = ANDDGHLGHHN(FJOHFBDLKDH);
		FJOHFBDLKDH.set_Item((object)"type", (object)"stab");
		EEJBPHLJJAC(IEELGIJIDAL, FJOHFBDLKDH);
	}

	public static void OANBAPJEBDC(Vector3[] LJOKKHADJFE)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error near IL_0003: Invalid metadata token*/;
	}

	public static void EKELMLFAEFL()
	{
		for (int i = 0; i < tweens.Count; i++)
		{
			EKELMLFAEFL((GameObject)tweens.get_Item(i).get_Item((object)"target"));
		}
	}

	public static void ALCIMKCMNGC(Vector3[] ODKPJDPIGOE, Color DEMILDDLMBN)
	{
		if (ODKPJDPIGOE.Length != 0)
		{
			AKJHLMPJKGL(ODKPJDPIGOE, DEMILDDLMBN, "handles");
		}
	}

	public static void OANBAPJEBDC(Transform[] LJOKKHADJFE)
	{
		//IL_0004: Invalid comparison between I4 and Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (7 >= (int)/*Error near IL_0003: ldarg 3 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0007: Stack underflow*// /*Error near IL_0007: Stack underflow*/;
		/*Error near IL_0007: Unknown opcode: 0xBF*/;
	}

	private void MDINPALEHII()
	{
		PAKJJPFFOKK = new Vector3[5];
		PAKJJPFFOKK[0] = (PAKJJPFFOKK[1] = (PAKJJPFFOKK[3] = NHAHNKEHENN.eulerAngles));
		if (PFKJDOFIELG.Contains("amount"))
		{
			PAKJJPFFOKK[1] += (Vector3)PFKJDOFIELG.get_Item((object)"amount");
		}
		else
		{
			if (PFKJDOFIELG.Contains("x"))
			{
				PAKJJPFFOKK[1].x += (float)PFKJDOFIELG.get_Item((object)"x");
			}
			if (PFKJDOFIELG.Contains("y"))
			{
				PAKJJPFFOKK[1].y += (float)PFKJDOFIELG.get_Item((object)"y");
			}
			if (PFKJDOFIELG.Contains("z"))
			{
				PAKJJPFFOKK[1].z += (float)PFKJDOFIELG.get_Item((object)"z");
			}
		}
		if (PFKJDOFIELG.Contains("speed"))
		{
			float num = Math.Abs(Vector3.Distance(PAKJJPFFOKK[0], PAKJJPFFOKK[1]));
			time = num / (float)PFKJDOFIELG.get_Item((object)"speed");
		}
	}

	public static Vector2 MCCOHAAKIGD(Vector2 OPECJMCDENM, Vector2 JDDJFLGAFHK, float GMLNMKJCLGK)
	{
		Vector2 vector = JDDJFLGAFHK - OPECJMCDENM;
		OPECJMCDENM += vector * GMLNMKJCLGK * Time.deltaTime;
		return OPECJMCDENM;
	}

	public static void GBGEMGAOEPI(GameObject IEELGIJIDAL, Hashtable FJOHFBDLKDH)
	{
		ANDDGHLGHHN(FJOHFBDLKDH);
		Vector3[] array = new Vector3[4];
		float num;
		if (FJOHFBDLKDH.Contains("time"))
		{
			num = (float)FJOHFBDLKDH.get_Item((object)"time");
			num *= FFMHJCCPHLM.FIIBJKPCKNB;
		}
		else
		{
			num = FFMHJCCPHLM.KMMAHPNMDBJ;
		}
		array[0] = (array[1] = IEELGIJIDAL.transform.localScale);
		if (FJOHFBDLKDH.Contains("scale"))
		{
			if (FJOHFBDLKDH.get_Item((object)"scale").GetType() == typeof(Transform))
			{
				Transform transform = (Transform)FJOHFBDLKDH.get_Item((object)"scale");
				array[1] = transform.localScale;
			}
			else if (FJOHFBDLKDH.get_Item((object)"scale").GetType() == typeof(Vector3))
			{
				array[1] = (Vector3)FJOHFBDLKDH.get_Item((object)"scale");
			}
		}
		else
		{
			if (FJOHFBDLKDH.Contains("x"))
			{
				array[1].x = (float)FJOHFBDLKDH.get_Item((object)"x");
			}
			if (FJOHFBDLKDH.Contains("y"))
			{
				array[1].y = (float)FJOHFBDLKDH.get_Item((object)"y");
			}
			if (FJOHFBDLKDH.Contains("z"))
			{
				array[1].z = (float)FJOHFBDLKDH.get_Item((object)"z");
			}
		}
		array[3].x = Mathf.SmoothDamp(array[0].x, array[1].x, ref array[2].x, num);
		array[3].y = Mathf.SmoothDamp(array[0].y, array[1].y, ref array[2].y, num);
		array[3].z = Mathf.SmoothDamp(array[0].z, array[1].z, ref array[2].z, num);
		IEELGIJIDAL.transform.localScale = array[3];
	}

	private float HJJICBBIIIL(float CONEILLICCH, float JCECOLIPJCB, float IMBDBDFDNLH)
	{
		JCECOLIPJCB -= CONEILLICCH;
		float num = 1f;
		float num2 = num * 0.3f;
		float num3 = 0f;
		float num4 = 0f;
		if (IMBDBDFDNLH == 0f)
		{
			return CONEILLICCH;
		}
		if ((IMBDBDFDNLH /= num) == 1f)
		{
			return CONEILLICCH + JCECOLIPJCB;
		}
		if (num4 == 0f || num4 < Mathf.Abs(JCECOLIPJCB))
		{
			num4 = JCECOLIPJCB;
			num3 = num2 * 0.25f;
		}
		else
		{
			num3 = num2 / ((float)Math.PI * 2f) * Mathf.Asin(JCECOLIPJCB / num4);
		}
		return num4 * Mathf.Pow(2f, -10f * IMBDBDFDNLH) * Mathf.Sin((IMBDBDFDNLH * num - num3) * ((float)Math.PI * 2f) / num2) + JCECOLIPJCB + CONEILLICCH;
	}

	public static void FKECPGPCFCO(GameObject IEELGIJIDAL, float NCAKKBGLALN, float LMPKNNDBFFF)
	{
		FKECPGPCFCO(IEELGIJIDAL, BICOKLEPKMA("alpha", NCAKKBGLALN, "time", LMPKNNDBFFF));
	}

	public static void BMPODDNDPLO(GameObject IEELGIJIDAL, Hashtable FJOHFBDLKDH)
	{
		FJOHFBDLKDH = ANDDGHLGHHN(FJOHFBDLKDH);
		FJOHFBDLKDH.set_Item((object)"type", (object)"rotate");
		FJOHFBDLKDH.set_Item((object)"method", (object)"add");
		EEJBPHLJJAC(IEELGIJIDAL, FJOHFBDLKDH);
	}

	public static void BKGCAIKFCGC(GameObject IEELGIJIDAL, Color DEMILDDLMBN, float LMPKNNDBFFF)
	{
		BKGCAIKFCGC(IEELGIJIDAL, BICOKLEPKMA("color", DEMILDDLMBN, "time", LMPKNNDBFFF));
	}

	public static void NEKMOIFCNAK()
	{
		if ((bool)DCCNJGMEHLP)
		{
			UnityEngine.Object.Destroy(DCCNJGMEHLP);
		}
	}

	public static void FANBMNGPLKC(GameObject IEELGIJIDAL)
	{
		if (HNPDKPBBNJF.HKAJBNMPFNJ(IEELGIJIDAL))
		{
			return;
		}
		Component[] components = IEELGIJIDAL.GetComponents<iTween>();
		components = components;
		for (int i = 0; i < components.Length; i++)
		{
			iTween iTween2 = (iTween)components[i];
			if (iTween2.delay > 0f)
			{
				iTween2.delay -= Time.time - iTween2.PGDGGNMOGDP;
				iTween2.StopCoroutine("FDHIGFDEBHH");
			}
			if (iTween2.start > 0f)
			{
				iTween2.start -= Time.time - iTween2.PGDGGNMOGDP;
				iTween2.StopCoroutine("LDNONHIFAFC");
			}
			iTween2.isPaused = true;
			iTween2.enabled = false;
		}
	}

	public static void CFLOCANHBAK(string LOFOELMBDBM)
	{
		ArrayList arrayList = new ArrayList();
		for (int i = 0; i < tweens.Count; i++)
		{
			GameObject value = (GameObject)tweens.get_Item(i).get_Item((object)"target");
			arrayList.Insert(arrayList.Count, value);
		}
		for (int j = 0; j < arrayList.Count; j++)
		{
			CFLOCANHBAK((GameObject)arrayList.get_Item(j), LOFOELMBDBM);
		}
	}

	private static Hashtable ANDDGHLGHHN(Hashtable FJOHFBDLKDH)
	{
		Hashtable hashtable = new Hashtable(FJOHFBDLKDH.Count);
		Hashtable hashtable2 = new Hashtable(FJOHFBDLKDH.Count);
		foreach (DictionaryEntry item in FJOHFBDLKDH)
		{
			hashtable.Add(item.Key, item.Value);
		}
		foreach (DictionaryEntry item2 in hashtable)
		{
			if (item2.Value.GetType() == typeof(int))
			{
				float num = (int)item2.Value;
				FJOHFBDLKDH.set_Item(item2.Key, (object)num);
			}
			if (item2.Value.GetType() == typeof(double))
			{
				float num2 = (float)(double)item2.Value;
				FJOHFBDLKDH.set_Item(item2.Key, (object)num2);
			}
		}
		foreach (DictionaryEntry item3 in FJOHFBDLKDH)
		{
			hashtable2.Add(item3.Key.ToString().ToLower(), item3.Value);
		}
		FJOHFBDLKDH = hashtable2;
		return FJOHFBDLKDH;
	}

	public static void BEBCNIHBEPL(GameObject IEELGIJIDAL, Vector3 ADJPNLHAAGF, float LMPKNNDBFFF)
	{
		BEBCNIHBEPL(IEELGIJIDAL, BICOKLEPKMA("amount", ADJPNLHAAGF, "time", LMPKNNDBFFF));
	}

	private float MIFJPIHGFFP(float CONEILLICCH, float JCECOLIPJCB, float IMBDBDFDNLH)
	{
		JCECOLIPJCB -= CONEILLICCH;
		return JCECOLIPJCB * IMBDBDFDNLH * IMBDBDFDNLH * IMBDBDFDNLH * IMBDBDFDNLH + CONEILLICCH;
	}

	private void IPHDEJPINPH()
	{
		GPPOHFOPMPD[2].x = IBCPGDGGKBE(GPPOHFOPMPD[0].x, GPPOHFOPMPD[1].x, NBLBGOJDHKI);
		GPPOHFOPMPD[2].y = IBCPGDGGKBE(GPPOHFOPMPD[0].y, GPPOHFOPMPD[1].y, NBLBGOJDHKI);
		PFKJDOFIELG.set_Item((object)"onupdateparams", (object)GPPOHFOPMPD[2]);
		if (NBLBGOJDHKI == 1f)
		{
			PFKJDOFIELG.set_Item((object)"onupdateparams", (object)GPPOHFOPMPD[1]);
		}
	}

	public static void KNEADAJNGIN(GameObject IEELGIJIDAL, Hashtable FJOHFBDLKDH)
	{
		ANDDGHLGHHN(FJOHFBDLKDH);
		Vector3[] array = new Vector3[4];
		Vector3 eulerAngles = IEELGIJIDAL.transform.eulerAngles;
		float num;
		if (FJOHFBDLKDH.Contains("time"))
		{
			num = (float)FJOHFBDLKDH.get_Item((object)"time");
			num *= FFMHJCCPHLM.FIIBJKPCKNB;
		}
		else
		{
			num = FFMHJCCPHLM.KMMAHPNMDBJ;
		}
		bool flag = ((!FJOHFBDLKDH.Contains("islocal")) ? FFMHJCCPHLM.PBGFMCGGHEL : ((bool)FJOHFBDLKDH.get_Item((object)"islocal")));
		if (flag)
		{
			array[0] = IEELGIJIDAL.transform.localEulerAngles;
		}
		else
		{
			array[0] = IEELGIJIDAL.transform.eulerAngles;
		}
		if (FJOHFBDLKDH.Contains("rotation"))
		{
			if (FJOHFBDLKDH.get_Item((object)"rotation").GetType() == typeof(Transform))
			{
				Transform transform = (Transform)FJOHFBDLKDH.get_Item((object)"rotation");
				array[1] = transform.eulerAngles;
			}
			else if (FJOHFBDLKDH.get_Item((object)"rotation").GetType() == typeof(Vector3))
			{
				array[1] = (Vector3)FJOHFBDLKDH.get_Item((object)"rotation");
			}
		}
		array[3].x = Mathf.SmoothDampAngle(array[0].x, array[1].x, ref array[2].x, num);
		array[3].y = Mathf.SmoothDampAngle(array[0].y, array[1].y, ref array[2].y, num);
		array[3].z = Mathf.SmoothDampAngle(array[0].z, array[1].z, ref array[2].z, num);
		if (flag)
		{
			IEELGIJIDAL.transform.localEulerAngles = array[3];
		}
		else
		{
			IEELGIJIDAL.transform.eulerAngles = array[3];
		}
		if (IEELGIJIDAL.GetComponent<Rigidbody>() != null)
		{
			Vector3 eulerAngles2 = IEELGIJIDAL.transform.eulerAngles;
			IEELGIJIDAL.transform.eulerAngles = eulerAngles;
			IEELGIJIDAL.GetComponent<Rigidbody>().MoveRotation(Quaternion.Euler(eulerAngles2));
		}
	}

	public static void PDPOEGBNICF(GameObject IEELGIJIDAL, Vector3 OPADFCOKLIM, float LMPKNNDBFFF)
	{
		PDPOEGBNICF(IEELGIJIDAL, BICOKLEPKMA("position", OPADFCOKLIM, "time", LMPKNNDBFFF));
	}

	public static void APNAEEGMPPN(GameObject IEELGIJIDAL, Hashtable FJOHFBDLKDH)
	{
		FJOHFBDLKDH = ANDDGHLGHHN(FJOHFBDLKDH);
		FJOHFBDLKDH.set_Item((object)"type", (object)"move");
		FJOHFBDLKDH.set_Item((object)"method", (object)"add");
		EEJBPHLJJAC(IEELGIJIDAL, FJOHFBDLKDH);
	}

	private void JKOBCKFGJJA()
	{
		PAKJJPFFOKK = new Vector3[3];
		PAKJJPFFOKK[0] = NHAHNKEHENN.localScale;
		if (PFKJDOFIELG.Contains("amount"))
		{
			PAKJJPFFOKK[1] = (Vector3)PFKJDOFIELG.get_Item((object)"amount");
			return;
		}
		if (PFKJDOFIELG.Contains("x"))
		{
			PAKJJPFFOKK[1].x = (float)PFKJDOFIELG.get_Item((object)"x");
		}
		if (PFKJDOFIELG.Contains("y"))
		{
			PAKJJPFFOKK[1].y = (float)PFKJDOFIELG.get_Item((object)"y");
		}
		if (PFKJDOFIELG.Contains("z"))
		{
			PAKJJPFFOKK[1].z = (float)PFKJDOFIELG.get_Item((object)"z");
		}
	}

	public static void OKEGCKNFLDL(GameObject IEELGIJIDAL, Vector3 ADJPNLHAAGF, float LMPKNNDBFFF)
	{
		OKEGCKNFLDL(IEELGIJIDAL, BICOKLEPKMA("amount", ADJPNLHAAGF, "time", LMPKNNDBFFF));
	}

	public static void EAMMPLHCNFJ(GameObject IEELGIJIDAL, Hashtable FJOHFBDLKDH)
	{
		FJOHFBDLKDH = ANDDGHLGHHN(FJOHFBDLKDH);
		FJOHFBDLKDH.set_Item((object)"type", (object)"punch");
		FJOHFBDLKDH.set_Item((object)"method", (object)"scale");
		FJOHFBDLKDH.set_Item((object)"easetype", (object)NCIPIOHCONP.punch);
		EEJBPHLJJAC(IEELGIJIDAL, FJOHFBDLKDH);
	}

	private void OHHNOPHLFEL()
	{
		PAKJJPFFOKK = new Vector3[3];
		if (PBGFMCGGHEL)
		{
			PAKJJPFFOKK[0] = (PAKJJPFFOKK[1] = NHAHNKEHENN.localPosition);
		}
		else
		{
			PAKJJPFFOKK[0] = (PAKJJPFFOKK[1] = NHAHNKEHENN.position);
		}
		if (PFKJDOFIELG.Contains("position"))
		{
			if (PFKJDOFIELG.get_Item((object)"position").GetType() == typeof(Transform))
			{
				Transform transform = (Transform)PFKJDOFIELG.get_Item((object)"position");
				PAKJJPFFOKK[1] = transform.position;
			}
			else if (PFKJDOFIELG.get_Item((object)"position").GetType() == typeof(Vector3))
			{
				PAKJJPFFOKK[1] = (Vector3)PFKJDOFIELG.get_Item((object)"position");
			}
		}
		else
		{
			if (PFKJDOFIELG.Contains("x"))
			{
				PAKJJPFFOKK[1].x = (float)PFKJDOFIELG.get_Item((object)"x");
			}
			if (PFKJDOFIELG.Contains("y"))
			{
				PAKJJPFFOKK[1].y = (float)PFKJDOFIELG.get_Item((object)"y");
			}
			if (PFKJDOFIELG.Contains("z"))
			{
				PAKJJPFFOKK[1].z = (float)PFKJDOFIELG.get_Item((object)"z");
			}
		}
		if (PFKJDOFIELG.Contains("orienttopath") && (bool)PFKJDOFIELG.get_Item((object)"orienttopath"))
		{
			PFKJDOFIELG.set_Item((object)"looktarget", (object)PAKJJPFFOKK[1]);
		}
		if (PFKJDOFIELG.Contains("speed"))
		{
			float num = Math.Abs(Vector3.Distance(PAKJJPFFOKK[0], PAKJJPFFOKK[1]));
			time = num / (float)PFKJDOFIELG.get_Item((object)"speed");
		}
	}

	public static void FANBMNGPLKC(GameObject IEELGIJIDAL, bool DCPJPFOCPKL)
	{
		FANBMNGPLKC(IEELGIJIDAL);
		if (!DCPJPFOCPKL)
		{
			return;
		}
		foreach (Transform item in IEELGIJIDAL.transform)
		{
			FANBMNGPLKC(item.gameObject, DCPJPFOCPKL: true);
		}
	}

	private float MFGMHNOHIAJ(float CONEILLICCH, float JCECOLIPJCB, float IMBDBDFDNLH)
	{
		IMBDBDFDNLH /= 0.5f;
		JCECOLIPJCB -= CONEILLICCH;
		if (IMBDBDFDNLH < 1f)
		{
			return JCECOLIPJCB * 0.5f * IMBDBDFDNLH * IMBDBDFDNLH * IMBDBDFDNLH + CONEILLICCH;
		}
		IMBDBDFDNLH -= 2f;
		return JCECOLIPJCB * 0.5f * (IMBDBDFDNLH * IMBDBDFDNLH * IMBDBDFDNLH + 2f) + CONEILLICCH;
	}

	public static Rect DAJDMHPCHND(Rect OPECJMCDENM, Rect JDDJFLGAFHK, float GMLNMKJCLGK)
	{
		return new Rect(KHCPBKEDMAA(OPECJMCDENM.x, JDDJFLGAFHK.x, GMLNMKJCLGK), KHCPBKEDMAA(OPECJMCDENM.y, JDDJFLGAFHK.y, GMLNMKJCLGK), KHCPBKEDMAA(OPECJMCDENM.width, JDDJFLGAFHK.width, GMLNMKJCLGK), KHCPBKEDMAA(OPECJMCDENM.height, JDDJFLGAFHK.height, GMLNMKJCLGK));
	}

	public static void DMBMGOFAAHK(Vector3[] ODKPJDPIGOE)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error near IL_0003: Invalid metadata token*/;
	}

	public static void EDBBHPPECCD(Vector3[] LJOKKHADJFE, Color DEMILDDLMBN)
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0008: Stack underflow*/ >= 8)
		{
			/*Error: Invalid branch target*/;
		}
	}

	public static void CDKCNLCIOFP(float ADJPNLHAAGF, float LMPKNNDBFFF)
	{
		if ((bool)DCCNJGMEHLP)
		{
			CDKCNLCIOFP(BICOKLEPKMA("amount", ADJPNLHAAGF, "time", LMPKNNDBFFF));
		}
		else
		{
			UnityEngine.Debug.LogError("iTween Error: You must first add a camera fade object with CameraFadeAdd() before atttempting to use camera fading.");
		}
	}

	private void POICMCLCIKL()
	{
		foreach (Hashtable tween in tweens)
		{
			if ((GameObject)tween.get_Item((object)"target") == gameObject)
			{
				PFKJDOFIELG = tween;
				break;
			}
		}
		id = (string)PFKJDOFIELG.get_Item((object)"id");
		type = (string)PFKJDOFIELG.get_Item((object)"type");
		_name = (string)PFKJDOFIELG.get_Item((object)"name");
		method = (string)PFKJDOFIELG.get_Item((object)"method");
		if (PFKJDOFIELG.Contains("time"))
		{
			time = (float)PFKJDOFIELG.get_Item((object)"time");
		}
		else
		{
			time = FFMHJCCPHLM.LMPKNNDBFFF;
		}
		if (GetComponent<Rigidbody>() != null)
		{
			NIMPDDBINPK = true;
		}
		if (PFKJDOFIELG.Contains("start"))
		{
			start = (float)PFKJDOFIELG.get_Item((object)"start");
		}
		else
		{
			start = FFMHJCCPHLM.CONEILLICCH;
		}
		if (PFKJDOFIELG.Contains("delay"))
		{
			delay = (float)PFKJDOFIELG.get_Item((object)"delay");
		}
		else
		{
			delay = FFMHJCCPHLM.LDFDKFBCNIF;
		}
		if (PFKJDOFIELG.Contains("namedcolorvalue"))
		{
			if (PFKJDOFIELG.get_Item((object)"namedcolorvalue").GetType() == typeof(FLBNHENFFGE))
			{
				JEIMOCOGOAC = (FLBNHENFFGE)PFKJDOFIELG.get_Item((object)"namedcolorvalue");
			}
			else
			{
				try
				{
					JEIMOCOGOAC = (FLBNHENFFGE)Enum.Parse(typeof(FLBNHENFFGE), (string)PFKJDOFIELG.get_Item((object)"namedcolorvalue"), ignoreCase: true);
				}
				catch
				{
					JEIMOCOGOAC = FLBNHENFFGE._Color;
				}
			}
		}
		else
		{
			JEIMOCOGOAC = FFMHJCCPHLM.INCJMJJBGHG;
		}
		if (PFKJDOFIELG.Contains("looptype"))
		{
			if (PFKJDOFIELG.get_Item((object)"looptype").GetType() == typeof(MNHKIPIEMKF))
			{
				loopType = (MNHKIPIEMKF)PFKJDOFIELG.get_Item((object)"looptype");
			}
			else
			{
				try
				{
					loopType = (MNHKIPIEMKF)Enum.Parse(typeof(MNHKIPIEMKF), (string)PFKJDOFIELG.get_Item((object)"looptype"), ignoreCase: true);
				}
				catch
				{
					loopType = MNHKIPIEMKF.none;
				}
			}
		}
		else
		{
			loopType = MNHKIPIEMKF.none;
		}
		if (PFKJDOFIELG.Contains("easetype"))
		{
			if (PFKJDOFIELG.get_Item((object)"easetype").GetType() == typeof(NCIPIOHCONP))
			{
				easeType = (NCIPIOHCONP)PFKJDOFIELG.get_Item((object)"easetype");
			}
			else
			{
				try
				{
					easeType = (NCIPIOHCONP)Enum.Parse(typeof(NCIPIOHCONP), (string)PFKJDOFIELG.get_Item((object)"easetype"), ignoreCase: true);
				}
				catch
				{
					easeType = FFMHJCCPHLM.NOCBEINBDDK;
				}
			}
		}
		else
		{
			easeType = FFMHJCCPHLM.NOCBEINBDDK;
		}
		if (PFKJDOFIELG.Contains("space"))
		{
			if (PFKJDOFIELG.get_Item((object)"space").GetType() == typeof(Space))
			{
				PCFMJBDHPJF = (Space)PFKJDOFIELG.get_Item((object)"space");
			}
			else
			{
				try
				{
					PCFMJBDHPJF = (Space)Enum.Parse(typeof(Space), (string)PFKJDOFIELG.get_Item((object)"space"), ignoreCase: true);
				}
				catch
				{
					PCFMJBDHPJF = FFMHJCCPHLM.PCFMJBDHPJF;
				}
			}
		}
		else
		{
			PCFMJBDHPJF = FFMHJCCPHLM.PCFMJBDHPJF;
		}
		if (PFKJDOFIELG.Contains("islocal"))
		{
			PBGFMCGGHEL = (bool)PFKJDOFIELG.get_Item((object)"islocal");
		}
		else
		{
			PBGFMCGGHEL = FFMHJCCPHLM.PBGFMCGGHEL;
		}
		if (PFKJDOFIELG.Contains("ignoretimescale"))
		{
			CCMFECJCOBP = (bool)PFKJDOFIELG.get_Item((object)"ignoretimescale");
		}
		else
		{
			CCMFECJCOBP = FFMHJCCPHLM.CCMFECJCOBP;
		}
		GKFPFEGJLNM();
	}

	public static void OENNGJFHFEG(GameObject IEELGIJIDAL, Hashtable FJOHFBDLKDH)
	{
		FJOHFBDLKDH = ANDDGHLGHHN(FJOHFBDLKDH);
		FJOHFBDLKDH.set_Item((object)"type", (object)"shake");
		FJOHFBDLKDH.set_Item((object)"method", (object)"rotation");
		EEJBPHLJJAC(IEELGIJIDAL, FJOHFBDLKDH);
	}

	private void PHKCBABAMOG()
	{
		GPPOHFOPMPD = new Vector2[3];
		GPPOHFOPMPD[0] = (Vector2)PFKJDOFIELG.get_Item((object)"from");
		GPPOHFOPMPD[1] = (Vector2)PFKJDOFIELG.get_Item((object)"to");
		if (PFKJDOFIELG.Contains("speed"))
		{
			Vector3 a = new Vector3(GPPOHFOPMPD[0].x, GPPOHFOPMPD[0].y, 0f);
			Vector3 b = new Vector3(GPPOHFOPMPD[1].x, GPPOHFOPMPD[1].y, 0f);
			float num = Math.Abs(Vector3.Distance(a, b));
			time = num / (float)PFKJDOFIELG.get_Item((object)"speed");
		}
	}

	public static void KNNFDNGGBDI(Transform[] ODKPJDPIGOE, Color DEMILDDLMBN)
	{
		if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: Unknown opcode: 0xBC*/;
	}

	private void EGGMFDGOPHM()
	{
		GLGDOOACBEK = new Rect[3];
		GLGDOOACBEK[0] = (Rect)PFKJDOFIELG.get_Item((object)"from");
		GLGDOOACBEK[1] = (Rect)PFKJDOFIELG.get_Item((object)"to");
	}

	private void Update()
	{
		if (!isRunning || NIMPDDBINPK)
		{
			return;
		}
		if (!OIFIACEEPBO)
		{
			if (NBLBGOJDHKI < 1f)
			{
				LKILLEHKJHO();
			}
			else
			{
				NIGGHKOKBIE();
			}
		}
		else if (NBLBGOJDHKI > 0f)
		{
			LKILLEHKJHO();
		}
		else
		{
			NIGGHKOKBIE();
		}
	}

	private float OHOEFAFGEKL(float CONEILLICCH, float JCECOLIPJCB, float IMBDBDFDNLH)
	{
		JCECOLIPJCB -= CONEILLICCH;
		return JCECOLIPJCB * IMBDBDFDNLH * IMBDBDFDNLH + CONEILLICCH;
	}

	public static void BPDALEJBNMO(GameObject IEELGIJIDAL, Vector3 LLKOLAIIBDB, float LMPKNNDBFFF)
	{
		BPDALEJBNMO(IEELGIJIDAL, BICOKLEPKMA("rotation", LLKOLAIIBDB, "time", LMPKNNDBFFF));
	}

	private void NFDANGEBJLB()
	{
		if (PFKJDOFIELG.Contains("audiosource"))
		{
			FBFFLABMBKP = (AudioSource)PFKJDOFIELG.get_Item((object)"audiosource");
		}
		else if ((bool)GetComponent<AudioSource>())
		{
			FBFFLABMBKP = GetComponent<AudioSource>();
		}
		else
		{
			gameObject.AddComponent<AudioSource>();
			FBFFLABMBKP = GetComponent<AudioSource>();
			FBFFLABMBKP.playOnAwake = false;
		}
		FBFFLABMBKP.clip = (AudioClip)PFKJDOFIELG.get_Item((object)"audioclip");
		if (PFKJDOFIELG.Contains("pitch"))
		{
			FBFFLABMBKP.pitch = (float)PFKJDOFIELG.get_Item((object)"pitch");
		}
		if (PFKJDOFIELG.Contains("volume"))
		{
			FBFFLABMBKP.volume = (float)PFKJDOFIELG.get_Item((object)"volume");
		}
		time = FBFFLABMBKP.clip.length / FBFFLABMBKP.pitch;
	}

	public static void FOFIHOGLHKI(GameObject IEELGIJIDAL, float NGIIIJKBPKB, float GHHANENOJKD, float LMPKNNDBFFF)
	{
		FOFIHOGLHKI(IEELGIJIDAL, BICOKLEPKMA("volume", NGIIIJKBPKB, "pitch", GHHANENOJKD, "time", LMPKNNDBFFF));
	}

	public static void BKGCAIKFCGC(GameObject IEELGIJIDAL, Hashtable FJOHFBDLKDH)
	{
		FJOHFBDLKDH = ANDDGHLGHHN(FJOHFBDLKDH);
		if (!FJOHFBDLKDH.Contains("includechildren") || (bool)FJOHFBDLKDH.get_Item((object)"includechildren"))
		{
			foreach (Transform item in IEELGIJIDAL.transform)
			{
				Hashtable hashtable = (Hashtable)FJOHFBDLKDH.Clone();
				hashtable.set_Item((object)"ischild", (object)true);
				BKGCAIKFCGC(item.gameObject, hashtable);
			}
		}
		if (!FJOHFBDLKDH.Contains("easetype"))
		{
			FJOHFBDLKDH.Add("easetype", NCIPIOHCONP.linear);
		}
		FJOHFBDLKDH.set_Item((object)"type", (object)"color");
		FJOHFBDLKDH.set_Item((object)"method", (object)"to");
		EEJBPHLJJAC(IEELGIJIDAL, FJOHFBDLKDH);
	}

	private void BBEFPMPJMFM()
	{
		PAKJJPFFOKK = new Vector3[3];
		PAKJJPFFOKK[0] = (Vector3)PFKJDOFIELG.get_Item((object)"from");
		PAKJJPFFOKK[1] = (Vector3)PFKJDOFIELG.get_Item((object)"to");
		if (PFKJDOFIELG.Contains("speed"))
		{
			float num = Math.Abs(Vector3.Distance(PAKJJPFFOKK[0], PAKJJPFFOKK[1]));
			time = num / (float)PFKJDOFIELG.get_Item((object)"speed");
		}
	}

	private float APIOJGCKAJK(float CONEILLICCH, float JCECOLIPJCB, float IMBDBDFDNLH)
	{
		IMBDBDFDNLH /= 1f;
		JCECOLIPJCB -= CONEILLICCH;
		if (IMBDBDFDNLH < 372f / 1023f)
		{
			return JCECOLIPJCB * (7.5625f * IMBDBDFDNLH * IMBDBDFDNLH) + CONEILLICCH;
		}
		if (IMBDBDFDNLH < 744f / 1023f)
		{
			IMBDBDFDNLH -= 558f / 1023f;
			return JCECOLIPJCB * (7.5625f * IMBDBDFDNLH * IMBDBDFDNLH + 0.75f) + CONEILLICCH;
		}
		if ((double)IMBDBDFDNLH < 930.0 / 1023.0)
		{
			IMBDBDFDNLH -= 837f / 1023f;
			return JCECOLIPJCB * (7.5625f * IMBDBDFDNLH * IMBDBDFDNLH + 0.9375f) + CONEILLICCH;
		}
		IMBDBDFDNLH -= 21f / 22f;
		return JCECOLIPJCB * (7.5625f * IMBDBDFDNLH * IMBDBDFDNLH + 63f / 64f) + CONEILLICCH;
	}

	public static void LDFJJIPLCKM(GameObject IEELGIJIDAL, Hashtable FJOHFBDLKDH)
	{
		FJOHFBDLKDH = ANDDGHLGHHN(FJOHFBDLKDH);
		if (!FJOHFBDLKDH.Contains("onupdate") || !FJOHFBDLKDH.Contains("from") || !FJOHFBDLKDH.Contains("to"))
		{
			UnityEngine.Debug.LogError("iTween Error: ValueTo() requires an 'onupdate' callback function and a 'from' and 'to' property.  The supplied 'onupdate' callback must accept a single argument that is the same type as the supplied 'from' and 'to' properties!");
			return;
		}
		FJOHFBDLKDH.set_Item((object)"type", (object)"value");
		if (FJOHFBDLKDH.get_Item((object)"from").GetType() == typeof(Vector2))
		{
			FJOHFBDLKDH.set_Item((object)"method", (object)"vector2");
		}
		else if (FJOHFBDLKDH.get_Item((object)"from").GetType() == typeof(Vector3))
		{
			FJOHFBDLKDH.set_Item((object)"method", (object)"vector3");
		}
		else if (FJOHFBDLKDH.get_Item((object)"from").GetType() == typeof(Rect))
		{
			FJOHFBDLKDH.set_Item((object)"method", (object)"rect");
		}
		else if (FJOHFBDLKDH.get_Item((object)"from").GetType() == typeof(float))
		{
			FJOHFBDLKDH.set_Item((object)"method", (object)"float");
		}
		else
		{
			if (!(FJOHFBDLKDH.get_Item((object)"from").GetType() == typeof(Color)))
			{
				UnityEngine.Debug.LogError("iTween Error: ValueTo() only works with interpolating Vector3s, Vector2s, floats, ints, Rects and Colors!");
				return;
			}
			FJOHFBDLKDH.set_Item((object)"method", (object)"color");
		}
		if (!FJOHFBDLKDH.Contains("easetype"))
		{
			FJOHFBDLKDH.Add("easetype", NCIPIOHCONP.linear);
		}
		EEJBPHLJJAC(IEELGIJIDAL, FJOHFBDLKDH);
	}

	private float FFINBIJDKJF(float CONEILLICCH, float JCECOLIPJCB, float IMBDBDFDNLH)
	{
		IMBDBDFDNLH--;
		JCECOLIPJCB -= CONEILLICCH;
		return (0f - JCECOLIPJCB) * (IMBDBDFDNLH * IMBDBDFDNLH * IMBDBDFDNLH * IMBDBDFDNLH - 1f) + CONEILLICCH;
	}

	public static void FANBMNGPLKC()
	{
		for (int i = 0; i < tweens.Count; i++)
		{
			FANBMNGPLKC((GameObject)tweens.get_Item(i).get_Item((object)"target"));
		}
	}

	public static void HODFOHABHAM(GameObject IEELGIJIDAL, float NCAKKBGLALN, float LMPKNNDBFFF)
	{
		HODFOHABHAM(IEELGIJIDAL, BICOKLEPKMA("alpha", NCAKKBGLALN, "time", LMPKNNDBFFF));
	}

	private void FixedUpdate()
	{
		if (!isRunning || !NIMPDDBINPK)
		{
			return;
		}
		if (!OIFIACEEPBO)
		{
			if (NBLBGOJDHKI < 1f)
			{
				LKILLEHKJHO();
			}
			else
			{
				NIGGHKOKBIE();
			}
		}
		else if (NBLBGOJDHKI > 0f)
		{
			LKILLEHKJHO();
		}
		else
		{
			NIGGHKOKBIE();
		}
	}

	public static Vector3 EFLPEGEBOEM(Vector3 OPECJMCDENM, Vector3 JDDJFLGAFHK, float GMLNMKJCLGK)
	{
		Vector3 vector = JDDJFLGAFHK - OPECJMCDENM;
		OPECJMCDENM += vector * GMLNMKJCLGK * Time.deltaTime;
		return OPECJMCDENM;
	}

	public static void CFLOCANHBAK(GameObject IEELGIJIDAL, string LOFOELMBDBM)
	{
		Component[] components = IEELGIJIDAL.GetComponents<iTween>();
		components = components;
		for (int i = 0; i < components.Length; i++)
		{
			iTween iTween2 = (iTween)components[i];
			if (iTween2._name == LOFOELMBDBM)
			{
				iTween2.FKBEHNIDJED();
			}
		}
	}

	public static void MJOGKIPHPHC(GameObject IEELGIJIDAL, Hashtable FJOHFBDLKDH)
	{
		FJOHFBDLKDH = ANDDGHLGHHN(FJOHFBDLKDH);
		if (!FJOHFBDLKDH.Contains("easetype"))
		{
			FJOHFBDLKDH.Add("easetype", NCIPIOHCONP.linear);
		}
		FJOHFBDLKDH.set_Item((object)"type", (object)"audio");
		FJOHFBDLKDH.set_Item((object)"method", (object)"to");
		EEJBPHLJJAC(IEELGIJIDAL, FJOHFBDLKDH);
	}

	public static void BPDALEJBNMO(GameObject IEELGIJIDAL, Hashtable FJOHFBDLKDH)
	{
		FJOHFBDLKDH = ANDDGHLGHHN(FJOHFBDLKDH);
		if (FJOHFBDLKDH.Contains("rotation") && FJOHFBDLKDH.get_Item((object)"rotation").GetType() == typeof(Transform))
		{
			Transform transform = (Transform)FJOHFBDLKDH.get_Item((object)"rotation");
			FJOHFBDLKDH.set_Item((object)"position", (object)new Vector3(transform.position.x, transform.position.y, transform.position.z));
			FJOHFBDLKDH.set_Item((object)"rotation", (object)new Vector3(transform.eulerAngles.x, transform.eulerAngles.y, transform.eulerAngles.z));
			FJOHFBDLKDH.set_Item((object)"scale", (object)new Vector3(transform.localScale.x, transform.localScale.y, transform.localScale.z));
		}
		FJOHFBDLKDH.set_Item((object)"type", (object)"rotate");
		FJOHFBDLKDH.set_Item((object)"method", (object)"to");
		EEJBPHLJJAC(IEELGIJIDAL, FJOHFBDLKDH);
	}

	public static void EAMMPLHCNFJ(GameObject IEELGIJIDAL, Vector3 ADJPNLHAAGF, float LMPKNNDBFFF)
	{
		EAMMPLHCNFJ(IEELGIJIDAL, BICOKLEPKMA("amount", ADJPNLHAAGF, "time", LMPKNNDBFFF));
	}

	private void NGALKEHELEN()
	{
		LJCNOEBMHBC();
		switch (loopType)
		{
		case MNHKIPIEMKF.loop:
			NBLBGOJDHKI = 0f;
			NOHGNBJCLCJ = 0f;
			GHMDDJNJGPG();
			StartCoroutine("ECLKLKPBKJO");
			break;
		case MNHKIPIEMKF.pingPong:
			OIFIACEEPBO = !OIFIACEEPBO;
			NOHGNBJCLCJ = 0f;
			StartCoroutine("ECLKLKPBKJO");
			break;
		}
	}

	public static float KHCPBKEDMAA(float OPECJMCDENM, float JDDJFLGAFHK, float GMLNMKJCLGK)
	{
		float num = JDDJFLGAFHK - OPECJMCDENM;
		OPECJMCDENM += num * GMLNMKJCLGK * Time.deltaTime;
		return OPECJMCDENM;
	}

	public static void FANBMNGPLKC(GameObject IEELGIJIDAL, string PAPJDGEPNMB, bool DCPJPFOCPKL)
	{
		Component[] components = IEELGIJIDAL.GetComponents<iTween>();
		components = components;
		for (int i = 0; i < components.Length; i++)
		{
			iTween iTween2 = (iTween)components[i];
			if ((iTween2.type + iTween2.method).Substring(0, PAPJDGEPNMB.Length).ToLower() == PAPJDGEPNMB.ToLower())
			{
				if (iTween2.delay > 0f)
				{
					iTween2.delay -= Time.time - iTween2.PGDGGNMOGDP;
					iTween2.StopCoroutine("FDHIGFDEBHH");
				}
				iTween2.isPaused = true;
				iTween2.enabled = false;
			}
		}
		if (!DCPJPFOCPKL)
		{
			return;
		}
		foreach (Transform item in IEELGIJIDAL.transform)
		{
			FANBMNGPLKC(item.gameObject, PAPJDGEPNMB, DCPJPFOCPKL: true);
		}
	}

	public static void DMBMGOFAAHK(Transform[] ODKPJDPIGOE)
	{
		//IL_0004: Invalid comparison between I4 and Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (7 >= (int)/*Error near IL_0003: ldarg 3 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0007: Stack underflow*// /*Error near IL_0007: Stack underflow*/;
		/*Error near IL_0007: Unknown opcode: 0xBF*/;
	}

	private void KNKCFDBDICH()
	{
		PAKJJPFFOKK = new Vector3[6];
		PAKJJPFFOKK[4] = NHAHNKEHENN.eulerAngles;
		PAKJJPFFOKK[0] = (PAKJJPFFOKK[1] = (PAKJJPFFOKK[3] = NHAHNKEHENN.position));
		if (PFKJDOFIELG.Contains("amount"))
		{
			PAKJJPFFOKK[1] = PAKJJPFFOKK[0] + (Vector3)PFKJDOFIELG.get_Item((object)"amount");
		}
		else
		{
			if (PFKJDOFIELG.Contains("x"))
			{
				PAKJJPFFOKK[1].x = PAKJJPFFOKK[0].x + (float)PFKJDOFIELG.get_Item((object)"x");
			}
			if (PFKJDOFIELG.Contains("y"))
			{
				PAKJJPFFOKK[1].y = PAKJJPFFOKK[0].y + (float)PFKJDOFIELG.get_Item((object)"y");
			}
			if (PFKJDOFIELG.Contains("z"))
			{
				PAKJJPFFOKK[1].z = PAKJJPFFOKK[0].z + (float)PFKJDOFIELG.get_Item((object)"z");
			}
		}
		NHAHNKEHENN.Translate(PAKJJPFFOKK[1], PCFMJBDHPJF);
		PAKJJPFFOKK[5] = NHAHNKEHENN.position;
		NHAHNKEHENN.position = PAKJJPFFOKK[0];
		if (PFKJDOFIELG.Contains("orienttopath") && (bool)PFKJDOFIELG.get_Item((object)"orienttopath"))
		{
			PFKJDOFIELG.set_Item((object)"looktarget", (object)PAKJJPFFOKK[1]);
		}
		if (PFKJDOFIELG.Contains("speed"))
		{
			float num = Math.Abs(Vector3.Distance(PAKJJPFFOKK[0], PAKJJPFFOKK[1]));
			time = num / (float)PFKJDOFIELG.get_Item((object)"speed");
		}
	}

	private void POIDJAMJAKO()
	{
		if ((bool)GetComponent<Renderer>())
		{
			FCCBAOGFLFI = GJGPDDAFGEK.GMAMFJLPGLD<Color>(GetComponent<Renderer>().materials.Length, 3);
			for (int i = 0; i < GetComponent<Renderer>().materials.Length; i++)
			{
				FCCBAOGFLFI[i][0] = GetComponent<Renderer>().materials[i].GetColor(JEIMOCOGOAC.ToString());
				FCCBAOGFLFI[i][1] = GetComponent<Renderer>().materials[i].GetColor(JEIMOCOGOAC.ToString());
			}
		}
		else if ((bool)GetComponent<Light>())
		{
			FCCBAOGFLFI = GJGPDDAFGEK.GMAMFJLPGLD<Color>(1, 3);
			FCCBAOGFLFI[0][0] = (FCCBAOGFLFI[0][1] = GetComponent<Light>().color);
		}
		else
		{
			FCCBAOGFLFI = GJGPDDAFGEK.GMAMFJLPGLD<Color>(1, 3);
		}
		if (PFKJDOFIELG.Contains("color"))
		{
			for (int j = 0; j < FCCBAOGFLFI.GetLength(0); j++)
			{
				FCCBAOGFLFI[j][1] = (Color)PFKJDOFIELG.get_Item((object)"color");
			}
		}
		else
		{
			if (PFKJDOFIELG.Contains("r"))
			{
				for (int k = 0; k < FCCBAOGFLFI.GetLength(0); k++)
				{
					FCCBAOGFLFI[k][1].r = (float)PFKJDOFIELG.get_Item((object)"r");
				}
			}
			if (PFKJDOFIELG.Contains("g"))
			{
				for (int l = 0; l < FCCBAOGFLFI.GetLength(0); l++)
				{
					FCCBAOGFLFI[l][1].g = (float)PFKJDOFIELG.get_Item((object)"g");
				}
			}
			if (PFKJDOFIELG.Contains("b"))
			{
				for (int m = 0; m < FCCBAOGFLFI.GetLength(0); m++)
				{
					FCCBAOGFLFI[m][1].b = (float)PFKJDOFIELG.get_Item((object)"b");
				}
			}
			if (PFKJDOFIELG.Contains("a"))
			{
				for (int n = 0; n < FCCBAOGFLFI.GetLength(0); n++)
				{
					FCCBAOGFLFI[n][1].a = (float)PFKJDOFIELG.get_Item((object)"a");
				}
			}
		}
		if (PFKJDOFIELG.Contains("amount"))
		{
			for (int num = 0; num < FCCBAOGFLFI.GetLength(0); num++)
			{
				FCCBAOGFLFI[num][1].a = (float)PFKJDOFIELG.get_Item((object)"amount");
			}
		}
		else if (PFKJDOFIELG.Contains("alpha"))
		{
			for (int num2 = 0; num2 < FCCBAOGFLFI.GetLength(0); num2++)
			{
				FCCBAOGFLFI[num2][1].a = (float)PFKJDOFIELG.get_Item((object)"alpha");
			}
		}
	}

	public static void BMIHCKMIAML(GameObject IEELGIJIDAL, Hashtable FJOHFBDLKDH)
	{
		FJOHFBDLKDH = ANDDGHLGHHN(FJOHFBDLKDH);
		FJOHFBDLKDH.set_Item((object)"type", (object)"rotate");
		FJOHFBDLKDH.set_Item((object)"method", (object)"by");
		EEJBPHLJJAC(IEELGIJIDAL, FJOHFBDLKDH);
	}

	private void KANOONAPJKH()
	{
	}

	public static void ELCDEPEFDPN(GameObject IEELGIJIDAL, Hashtable FJOHFBDLKDH)
	{
		FJOHFBDLKDH = ANDDGHLGHHN(FJOHFBDLKDH);
		bool flag = ((!FJOHFBDLKDH.Contains("islocal")) ? FFMHJCCPHLM.PBGFMCGGHEL : ((bool)FJOHFBDLKDH.get_Item((object)"islocal")));
		Vector3 vector2;
		Vector3 vector = ((!flag) ? (vector2 = IEELGIJIDAL.transform.eulerAngles) : (vector2 = IEELGIJIDAL.transform.localEulerAngles));
		if (FJOHFBDLKDH.Contains("rotation"))
		{
			if (FJOHFBDLKDH.get_Item((object)"rotation").GetType() == typeof(Transform))
			{
				vector2 = ((Transform)FJOHFBDLKDH.get_Item((object)"rotation")).eulerAngles;
			}
			else if (FJOHFBDLKDH.get_Item((object)"rotation").GetType() == typeof(Vector3))
			{
				vector2 = (Vector3)FJOHFBDLKDH.get_Item((object)"rotation");
			}
		}
		else
		{
			if (FJOHFBDLKDH.Contains("x"))
			{
				vector2.x = (float)FJOHFBDLKDH.get_Item((object)"x");
			}
			if (FJOHFBDLKDH.Contains("y"))
			{
				vector2.y = (float)FJOHFBDLKDH.get_Item((object)"y");
			}
			if (FJOHFBDLKDH.Contains("z"))
			{
				vector2.z = (float)FJOHFBDLKDH.get_Item((object)"z");
			}
		}
		if (flag)
		{
			IEELGIJIDAL.transform.localEulerAngles = vector2;
		}
		else
		{
			IEELGIJIDAL.transform.eulerAngles = vector2;
		}
		FJOHFBDLKDH.set_Item((object)"rotation", (object)vector);
		FJOHFBDLKDH.set_Item((object)"type", (object)"rotate");
		FJOHFBDLKDH.set_Item((object)"method", (object)"to");
		EEJBPHLJJAC(IEELGIJIDAL, FJOHFBDLKDH);
	}

	public static Hashtable BICOKLEPKMA(params object[] FJOHFBDLKDH)
	{
		Hashtable hashtable = new Hashtable(FJOHFBDLKDH.Length / 2);
		if (FJOHFBDLKDH.Length % 2 != 0)
		{
			UnityEngine.Debug.LogError("Tween Error: Hash requires an even number of arguments!");
			return null;
		}
		for (int i = 0; i < FJOHFBDLKDH.Length - 1; i += 2)
		{
			hashtable.Add(FJOHFBDLKDH[i], FJOHFBDLKDH[i + 1]);
		}
		return hashtable;
	}

	private void NOJKEEIBIOF()
	{
		PAKJJPFFOKK = new Vector3[3];
		PAKJJPFFOKK[0] = NHAHNKEHENN.eulerAngles;
		if (PFKJDOFIELG.Contains("looktarget"))
		{
			if (PFKJDOFIELG.get_Item((object)"looktarget").GetType() == typeof(Transform))
			{
				NHAHNKEHENN.LookAt((Transform)PFKJDOFIELG.get_Item((object)"looktarget"), ((Vector3?)PFKJDOFIELG.get_Item((object)"up")) ?? FFMHJCCPHLM.PDOJHIHOJKC);
			}
			else if (PFKJDOFIELG.get_Item((object)"looktarget").GetType() == typeof(Vector3))
			{
				NHAHNKEHENN.LookAt((Vector3)PFKJDOFIELG.get_Item((object)"looktarget"), ((Vector3?)PFKJDOFIELG.get_Item((object)"up")) ?? FFMHJCCPHLM.PDOJHIHOJKC);
			}
		}
		else
		{
			UnityEngine.Debug.LogError("iTween Error: LookTo needs a 'looktarget' property!");
			FKBEHNIDJED();
		}
		PAKJJPFFOKK[1] = NHAHNKEHENN.eulerAngles;
		NHAHNKEHENN.eulerAngles = PAKJJPFFOKK[0];
		if (PFKJDOFIELG.Contains("axis"))
		{
			switch ((string)PFKJDOFIELG.get_Item((object)"axis"))
			{
			case "x":
				PAKJJPFFOKK[1].y = PAKJJPFFOKK[0].y;
				PAKJJPFFOKK[1].z = PAKJJPFFOKK[0].z;
				break;
			case "y":
				PAKJJPFFOKK[1].x = PAKJJPFFOKK[0].x;
				PAKJJPFFOKK[1].z = PAKJJPFFOKK[0].z;
				break;
			case "z":
				PAKJJPFFOKK[1].x = PAKJJPFFOKK[0].x;
				PAKJJPFFOKK[1].y = PAKJJPFFOKK[0].y;
				break;
			}
		}
		PAKJJPFFOKK[1] = new Vector3(NNEBJLGPGOM(PAKJJPFFOKK[0].x, PAKJJPFFOKK[1].x, 1f), NNEBJLGPGOM(PAKJJPFFOKK[0].y, PAKJJPFFOKK[1].y, 1f), NNEBJLGPGOM(PAKJJPFFOKK[0].z, PAKJJPFFOKK[1].z, 1f));
		if (PFKJDOFIELG.Contains("speed"))
		{
			float num = Math.Abs(Vector3.Distance(PAKJJPFFOKK[0], PAKJJPFFOKK[1]));
			time = num / (float)PFKJDOFIELG.get_Item((object)"speed");
		}
	}

	public static int PLOJGEPEHHL(string PAPJDGEPNMB)
	{
		int num = 0;
		for (int i = 0; i < tweens.Count; i++)
		{
			Hashtable hashtable = tweens.get_Item(i);
			if (((string)hashtable.get_Item((object)"type") + (string)hashtable.get_Item((object)"method")).Substring(0, PAPJDGEPNMB.Length).ToLower() == PAPJDGEPNMB.ToLower())
			{
				num++;
			}
		}
		return num;
	}

	public static void MIAKLEAEMPG(GameObject IEELGIJIDAL, Hashtable FJOHFBDLKDH)
	{
		FJOHFBDLKDH = ANDDGHLGHHN(FJOHFBDLKDH);
		AudioSource audioSource;
		if (FJOHFBDLKDH.Contains("audiosource"))
		{
			audioSource = (AudioSource)FJOHFBDLKDH.get_Item((object)"audiosource");
		}
		else
		{
			if (!IEELGIJIDAL.GetComponent<AudioSource>())
			{
				UnityEngine.Debug.LogError("iTween Error: AudioFrom requires an AudioSource.");
				return;
			}
			audioSource = IEELGIJIDAL.GetComponent<AudioSource>();
		}
		Vector2 vector = default;
		Vector2 vector2 = default;
		vector.x = (vector2.x = audioSource.volume);
		vector.y = (vector2.y = audioSource.pitch);
		if (FJOHFBDLKDH.Contains("volume"))
		{
			vector2.x = (float)FJOHFBDLKDH.get_Item((object)"volume");
		}
		if (FJOHFBDLKDH.Contains("pitch"))
		{
			vector2.y = (float)FJOHFBDLKDH.get_Item((object)"pitch");
		}
		audioSource.volume = vector2.x;
		audioSource.pitch = vector2.y;
		FJOHFBDLKDH.set_Item((object)"volume", (object)vector.x);
		FJOHFBDLKDH.set_Item((object)"pitch", (object)vector.y);
		if (!FJOHFBDLKDH.Contains("easetype"))
		{
			FJOHFBDLKDH.Add("easetype", NCIPIOHCONP.linear);
		}
		FJOHFBDLKDH.set_Item((object)"type", (object)"audio");
		FJOHFBDLKDH.set_Item((object)"method", (object)"to");
		EEJBPHLJJAC(IEELGIJIDAL, FJOHFBDLKDH);
	}

	public static void IJMHDBIJFDK(GameObject IEELGIJIDAL, Hashtable FJOHFBDLKDH)
	{
		FJOHFBDLKDH = ANDDGHLGHHN(FJOHFBDLKDH);
		Vector3 eulerAngles = IEELGIJIDAL.transform.eulerAngles;
		if (FJOHFBDLKDH.get_Item((object)"looktarget").GetType() == typeof(Transform))
		{
			IEELGIJIDAL.transform.LookAt((Transform)FJOHFBDLKDH.get_Item((object)"looktarget"), ((Vector3?)FJOHFBDLKDH.get_Item((object)"up")) ?? FFMHJCCPHLM.PDOJHIHOJKC);
		}
		else if (FJOHFBDLKDH.get_Item((object)"looktarget").GetType() == typeof(Vector3))
		{
			IEELGIJIDAL.transform.LookAt((Vector3)FJOHFBDLKDH.get_Item((object)"looktarget"), ((Vector3?)FJOHFBDLKDH.get_Item((object)"up")) ?? FFMHJCCPHLM.PDOJHIHOJKC);
		}
		if (FJOHFBDLKDH.Contains("axis"))
		{
			Vector3 eulerAngles2 = IEELGIJIDAL.transform.eulerAngles;
			switch ((string)FJOHFBDLKDH.get_Item((object)"axis"))
			{
			case "x":
				eulerAngles2.y = eulerAngles.y;
				eulerAngles2.z = eulerAngles.z;
				break;
			case "y":
				eulerAngles2.x = eulerAngles.x;
				eulerAngles2.z = eulerAngles.z;
				break;
			case "z":
				eulerAngles2.x = eulerAngles.x;
				eulerAngles2.y = eulerAngles.y;
				break;
			}
			IEELGIJIDAL.transform.eulerAngles = eulerAngles2;
		}
		FJOHFBDLKDH.set_Item((object)"rotation", (object)eulerAngles);
		FJOHFBDLKDH.set_Item((object)"type", (object)"rotate");
		FJOHFBDLKDH.set_Item((object)"method", (object)"to");
		EEJBPHLJJAC(IEELGIJIDAL, FJOHFBDLKDH);
	}

	private float JMDDBIMLHNL(float CONEILLICCH, float JCECOLIPJCB, float IMBDBDFDNLH)
	{
		JCECOLIPJCB -= CONEILLICCH;
		return (0f - JCECOLIPJCB) * Mathf.Cos(IMBDBDFDNLH * ((float)Math.PI / 2f)) + JCECOLIPJCB + CONEILLICCH;
	}

	public static void PDCGPDCIKPM(Vector3[] LJOKKHADJFE)
	{
		if (LJOKKHADJFE.Length != 0)
		{
			JDJLGEJOMEB(LJOKKHADJFE, FFMHJCCPHLM.DEMILDDLMBN, "handles");
		}
	}

	private float HHHPGFIMOFH(float CONEILLICCH, float JCECOLIPJCB, float IMBDBDFDNLH)
	{
		IMBDBDFDNLH--;
		JCECOLIPJCB -= CONEILLICCH;
		return JCECOLIPJCB * (IMBDBDFDNLH * IMBDBDFDNLH * IMBDBDFDNLH + 1f) + CONEILLICCH;
	}

	public static void POKJIOIGHCL(GameObject IEELGIJIDAL, float NCAKKBGLALN, float LMPKNNDBFFF)
	{
		POKJIOIGHCL(IEELGIJIDAL, BICOKLEPKMA("alpha", NCAKKBGLALN, "time", LMPKNNDBFFF));
	}

	private void MHDDKMFNMLP()
	{
		HANOCALKHDL = new float[3];
		HANOCALKHDL[0] = (float)PFKJDOFIELG.get_Item((object)"from");
		HANOCALKHDL[1] = (float)PFKJDOFIELG.get_Item((object)"to");
		if (PFKJDOFIELG.Contains("speed"))
		{
			float num = Math.Abs(HANOCALKHDL[0] - HANOCALKHDL[1]);
			time = num / (float)PFKJDOFIELG.get_Item((object)"speed");
		}
	}

	public static void KGNIFFMIJCG(GameObject IEELGIJIDAL, Hashtable FJOHFBDLKDH)
	{
		ANDDGHLGHHN(FJOHFBDLKDH);
		Vector3[] array = new Vector3[4];
		Vector3 position = IEELGIJIDAL.transform.position;
		float num;
		if (FJOHFBDLKDH.Contains("time"))
		{
			num = (float)FJOHFBDLKDH.get_Item((object)"time");
			num *= FFMHJCCPHLM.FIIBJKPCKNB;
		}
		else
		{
			num = FFMHJCCPHLM.KMMAHPNMDBJ;
		}
		bool flag = ((!FJOHFBDLKDH.Contains("islocal")) ? FFMHJCCPHLM.PBGFMCGGHEL : ((bool)FJOHFBDLKDH.get_Item((object)"islocal")));
		if (flag)
		{
			array[0] = (array[1] = IEELGIJIDAL.transform.localPosition);
		}
		else
		{
			array[0] = (array[1] = IEELGIJIDAL.transform.position);
		}
		if (FJOHFBDLKDH.Contains("position"))
		{
			if (FJOHFBDLKDH.get_Item((object)"position").GetType() == typeof(Transform))
			{
				Transform transform = (Transform)FJOHFBDLKDH.get_Item((object)"position");
				array[1] = transform.position;
			}
			else if (FJOHFBDLKDH.get_Item((object)"position").GetType() == typeof(Vector3))
			{
				array[1] = (Vector3)FJOHFBDLKDH.get_Item((object)"position");
			}
		}
		else
		{
			if (FJOHFBDLKDH.Contains("x"))
			{
				array[1].x = (float)FJOHFBDLKDH.get_Item((object)"x");
			}
			if (FJOHFBDLKDH.Contains("y"))
			{
				array[1].y = (float)FJOHFBDLKDH.get_Item((object)"y");
			}
			if (FJOHFBDLKDH.Contains("z"))
			{
				array[1].z = (float)FJOHFBDLKDH.get_Item((object)"z");
			}
		}
		array[3].x = Mathf.SmoothDamp(array[0].x, array[1].x, ref array[2].x, num);
		array[3].y = Mathf.SmoothDamp(array[0].y, array[1].y, ref array[2].y, num);
		array[3].z = Mathf.SmoothDamp(array[0].z, array[1].z, ref array[2].z, num);
		if (FJOHFBDLKDH.Contains("orienttopath") && (bool)FJOHFBDLKDH.get_Item((object)"orienttopath"))
		{
			FJOHFBDLKDH.set_Item((object)"looktarget", (object)array[3]);
		}
		if (FJOHFBDLKDH.Contains("looktarget"))
		{
			GJMDODFDFKM(IEELGIJIDAL, FJOHFBDLKDH);
		}
		if (flag)
		{
			IEELGIJIDAL.transform.localPosition = array[3];
		}
		else
		{
			IEELGIJIDAL.transform.position = array[3];
		}
		if (IEELGIJIDAL.GetComponent<Rigidbody>() != null)
		{
			Vector3 position2 = IEELGIJIDAL.transform.position;
			IEELGIJIDAL.transform.position = position;
			IEELGIJIDAL.GetComponent<Rigidbody>().MovePosition(position2);
		}
	}

	public static void HBMKOIOOGFH(GameObject IEELGIJIDAL, AudioClip CCCPNDKLIML, float LDFDKFBCNIF)
	{
		HBMKOIOOGFH(IEELGIJIDAL, BICOKLEPKMA("audioclip", CCCPNDKLIML, "delay", LDFDKFBCNIF));
	}

	private float PGGIBEHAHCK(float CONEILLICCH, float JCECOLIPJCB, float IMBDBDFDNLH)
	{
		JCECOLIPJCB -= CONEILLICCH;
		float num = 1f;
		float num2 = num * 0.3f;
		float num3 = 0f;
		float num4 = 0f;
		if (IMBDBDFDNLH == 0f)
		{
			return CONEILLICCH;
		}
		if ((IMBDBDFDNLH /= num * 0.5f) == 2f)
		{
			return CONEILLICCH + JCECOLIPJCB;
		}
		if (num4 == 0f || num4 < Mathf.Abs(JCECOLIPJCB))
		{
			num4 = JCECOLIPJCB;
			num3 = num2 / 4f;
		}
		else
		{
			num3 = num2 / ((float)Math.PI * 2f) * Mathf.Asin(JCECOLIPJCB / num4);
		}
		if (IMBDBDFDNLH < 1f)
		{
			return -0.5f * (num4 * Mathf.Pow(2f, 10f * --IMBDBDFDNLH) * Mathf.Sin((IMBDBDFDNLH * num - num3) * ((float)Math.PI * 2f) / num2)) + CONEILLICCH;
		}
		return num4 * Mathf.Pow(2f, -10f * --IMBDBDFDNLH) * Mathf.Sin((IMBDBDFDNLH * num - num3) * ((float)Math.PI * 2f) / num2) * 0.5f + JCECOLIPJCB + CONEILLICCH;
	}

	public static void EKELMLFAEFL(GameObject IEELGIJIDAL, string PAPJDGEPNMB, bool DCPJPFOCPKL)
	{
		Component[] components = IEELGIJIDAL.GetComponents<iTween>();
		components = components;
		for (int i = 0; i < components.Length; i++)
		{
			iTween iTween2 = (iTween)components[i];
			if ((iTween2.type + iTween2.method).Substring(0, PAPJDGEPNMB.Length).ToLower() == PAPJDGEPNMB.ToLower())
			{
				iTween2.enabled = true;
			}
		}
		if (!DCPJPFOCPKL)
		{
			return;
		}
		foreach (Transform item in IEELGIJIDAL.transform)
		{
			EKELMLFAEFL(item.gameObject, PAPJDGEPNMB, DCPJPFOCPKL: true);
		}
	}

	public static void DKLPPJJHELE(Transform IEELGIJIDAL, Vector3[] LJOKKHADJFE, float CJKIMHCCNEJ)
	{
		IEELGIJIDAL.position = LGIABKCELPL(ALAKOOLLCGF(LJOKKHADJFE), CJKIMHCCNEJ);
	}

	public static void KGNIFFMIJCG(GameObject IEELGIJIDAL, Vector3 OPADFCOKLIM, float LMPKNNDBFFF)
	{
		KGNIFFMIJCG(IEELGIJIDAL, BICOKLEPKMA("position", OPADFCOKLIM, "time", LMPKNNDBFFF));
	}

	public static void ELCDEPEFDPN(GameObject IEELGIJIDAL, Vector3 LLKOLAIIBDB, float LMPKNNDBFFF)
	{
		ELCDEPEFDPN(IEELGIJIDAL, BICOKLEPKMA("rotation", LLKOLAIIBDB, "time", LMPKNNDBFFF));
	}

	private float DPMAFMNFLOJ(float CONEILLICCH, float JCECOLIPJCB, float IMBDBDFDNLH)
	{
		IMBDBDFDNLH /= 0.5f;
		JCECOLIPJCB -= CONEILLICCH;
		if (IMBDBDFDNLH < 1f)
		{
			return (0f - JCECOLIPJCB) * 0.5f * (Mathf.Sqrt(1f - IMBDBDFDNLH * IMBDBDFDNLH) - 1f) + CONEILLICCH;
		}
		IMBDBDFDNLH -= 2f;
		return JCECOLIPJCB * 0.5f * (Mathf.Sqrt(1f - IMBDBDFDNLH * IMBDBDFDNLH) + 1f) + CONEILLICCH;
	}

	public static void JFFCBHDCKLD(GameObject IEELGIJIDAL, Vector3 ADJPNLHAAGF, float LMPKNNDBFFF)
	{
		JFFCBHDCKLD(IEELGIJIDAL, BICOKLEPKMA("amount", ADJPNLHAAGF, "time", LMPKNNDBFFF));
	}

	public static void ALCIMKCMNGC(Vector3[] ODKPJDPIGOE)
	{
		if (ODKPJDPIGOE.Length != 0)
		{
			AKJHLMPJKGL(ODKPJDPIGOE, FFMHJCCPHLM.DEMILDDLMBN, "handles");
		}
	}

	public static void OFCHJEBIIKP()
	{
		for (int i = 0; i < tweens.Count; i++)
		{
			OFCHJEBIIKP((GameObject)tweens.get_Item(i).get_Item((object)"target"));
		}
		tweens.Clear();
	}

	public static void MIAKLEAEMPG(GameObject IEELGIJIDAL, float NGIIIJKBPKB, float GHHANENOJKD, float LMPKNNDBFFF)
	{
		MIAKLEAEMPG(IEELGIJIDAL, BICOKLEPKMA("volume", NGIIIJKBPKB, "pitch", GHHANENOJKD, "time", LMPKNNDBFFF));
	}

	public static void BMPODDNDPLO(GameObject IEELGIJIDAL, Vector3 ADJPNLHAAGF, float LMPKNNDBFFF)
	{
		BMPODDNDPLO(IEELGIJIDAL, BICOKLEPKMA("amount", ADJPNLHAAGF, "time", LMPKNNDBFFF));
	}

	private void OnDisable()
	{
		LJCNOEBMHBC();
	}

	private float LEEKEMDIJDG(float CONEILLICCH, float JCECOLIPJCB, float IMBDBDFDNLH)
	{
		IMBDBDFDNLH--;
		JCECOLIPJCB -= CONEILLICCH;
		return JCECOLIPJCB * Mathf.Sqrt(1f - IMBDBDFDNLH * IMBDBDFDNLH) + CONEILLICCH;
	}

	private void GKKMGAAGJAC()
	{
		PAKJJPFFOKK = new Vector3[4];
		PAKJJPFFOKK[0] = (PAKJJPFFOKK[1] = (PAKJJPFFOKK[3] = NHAHNKEHENN.eulerAngles));
		if (PFKJDOFIELG.Contains("amount"))
		{
			PAKJJPFFOKK[1] += Vector3.Scale((Vector3)PFKJDOFIELG.get_Item((object)"amount"), new Vector3(360f, 360f, 360f));
		}
		else
		{
			if (PFKJDOFIELG.Contains("x"))
			{
				PAKJJPFFOKK[1].x += 360f * (float)PFKJDOFIELG.get_Item((object)"x");
			}
			if (PFKJDOFIELG.Contains("y"))
			{
				PAKJJPFFOKK[1].y += 360f * (float)PFKJDOFIELG.get_Item((object)"y");
			}
			if (PFKJDOFIELG.Contains("z"))
			{
				PAKJJPFFOKK[1].z += 360f * (float)PFKJDOFIELG.get_Item((object)"z");
			}
		}
		if (PFKJDOFIELG.Contains("speed"))
		{
			float num = Math.Abs(Vector3.Distance(PAKJJPFFOKK[0], PAKJJPFFOKK[1]));
			time = num / (float)PFKJDOFIELG.get_Item((object)"speed");
		}
	}

	public static void LPGHBBNLIFA(GameObject IEELGIJIDAL)
	{
		OKEGCKNFLDL(IEELGIJIDAL, Vector3.zero, 0f);
	}

	[IteratorStateMachine(typeof(AFKFHCOKGML))]
	private IEnumerator FDHIGFDEBHH()
	{
		//yield-return decompiler failed: Could not find currentField
		return new AFKFHCOKGML(0)
		{
			_003C_003E4__this = this
		};
	}

	public static void GBGEMGAOEPI(GameObject IEELGIJIDAL, Vector3 NLEPJEHDPIN, float LMPKNNDBFFF)
	{
		GBGEMGAOEPI(IEELGIJIDAL, BICOKLEPKMA("scale", NLEPJEHDPIN, "time", LMPKNNDBFFF));
	}

	private void PPLINEILGBD()
	{
		Component[] components = GetComponents<iTween>();
		components = components;
		for (int i = 0; i < components.Length; i++)
		{
			iTween iTween2 = (iTween)components[i];
			if (iTween2.type == "value")
			{
				break;
			}
			if (!iTween2.isRunning || !(iTween2.type == type))
			{
				continue;
			}
			if (iTween2.method != method)
			{
				break;
			}
			if (iTween2.PFKJDOFIELG.Count != PFKJDOFIELG.Count)
			{
				iTween2.FKBEHNIDJED();
				break;
			}
			foreach (DictionaryEntry item in PFKJDOFIELG)
			{
				if (!iTween2.PFKJDOFIELG.Contains(item.Key))
				{
					iTween2.FKBEHNIDJED();
					return;
				}
				if (!iTween2.PFKJDOFIELG.get_Item(item.Key).Equals(PFKJDOFIELG.get_Item(item.Key)) && (string)item.Key != "id")
				{
					iTween2.FKBEHNIDJED();
					return;
				}
			}
			FKBEHNIDJED();
		}
	}

	private void IEFCHMDGPAF()
	{
		PAKJJPFFOKK = new Vector3[3];
		PAKJJPFFOKK[0] = (PAKJJPFFOKK[1] = NHAHNKEHENN.localScale);
		if (PFKJDOFIELG.Contains("amount"))
		{
			PAKJJPFFOKK[1] += (Vector3)PFKJDOFIELG.get_Item((object)"amount");
		}
		else
		{
			if (PFKJDOFIELG.Contains("x"))
			{
				PAKJJPFFOKK[1].x += (float)PFKJDOFIELG.get_Item((object)"x");
			}
			if (PFKJDOFIELG.Contains("y"))
			{
				PAKJJPFFOKK[1].y += (float)PFKJDOFIELG.get_Item((object)"y");
			}
			if (PFKJDOFIELG.Contains("z"))
			{
				PAKJJPFFOKK[1].z += (float)PFKJDOFIELG.get_Item((object)"z");
			}
		}
		if (PFKJDOFIELG.Contains("speed"))
		{
			float num = Math.Abs(Vector3.Distance(PAKJJPFFOKK[0], PAKJJPFFOKK[1]));
			time = num / (float)PFKJDOFIELG.get_Item((object)"speed");
		}
	}

	public static void GJMDODFDFKM(GameObject IEELGIJIDAL, Vector3 NDPPNNMGGFC, float LMPKNNDBFFF)
	{
		GJMDODFDFKM(IEELGIJIDAL, BICOKLEPKMA("looktarget", NDPPNNMGGFC, "time", LMPKNNDBFFF));
	}

	private void HPKBBPDGKNE()
	{
		PAKJJPFFOKK = new Vector3[4];
		PAKJJPFFOKK[3] = NHAHNKEHENN.eulerAngles;
		if (PBGFMCGGHEL)
		{
			PAKJJPFFOKK[0] = transform.localPosition;
		}
		else
		{
			PAKJJPFFOKK[0] = transform.position;
		}
		if (PFKJDOFIELG.Contains("amount"))
		{
			PAKJJPFFOKK[1] = (Vector3)PFKJDOFIELG.get_Item((object)"amount");
			return;
		}
		if (PFKJDOFIELG.Contains("x"))
		{
			PAKJJPFFOKK[1].x = (float)PFKJDOFIELG.get_Item((object)"x");
		}
		if (PFKJDOFIELG.Contains("y"))
		{
			PAKJJPFFOKK[1].y = (float)PFKJDOFIELG.get_Item((object)"y");
		}
		if (PFKJDOFIELG.Contains("z"))
		{
			PAKJJPFFOKK[1].z = (float)PFKJDOFIELG.get_Item((object)"z");
		}
	}

	private float MPCCKLBEEJF(float CONEILLICCH, float JCECOLIPJCB, float IMBDBDFDNLH)
	{
		JCECOLIPJCB -= CONEILLICCH;
		return JCECOLIPJCB * IMBDBDFDNLH * IMBDBDFDNLH * IMBDBDFDNLH + CONEILLICCH;
	}

	public static void EKELMLFAEFL(string PAPJDGEPNMB)
	{
		ArrayList arrayList = new ArrayList();
		for (int i = 0; i < tweens.Count; i++)
		{
			GameObject value = (GameObject)tweens.get_Item(i).get_Item((object)"target");
			arrayList.Insert(arrayList.Count, value);
		}
		for (int j = 0; j < arrayList.Count; j++)
		{
			EKELMLFAEFL((GameObject)arrayList.get_Item(j), PAPJDGEPNMB);
		}
	}

	public static void GJMDODFDFKM(GameObject IEELGIJIDAL, Hashtable FJOHFBDLKDH)
	{
		ANDDGHLGHHN(FJOHFBDLKDH);
		Vector3[] array = new Vector3[5];
		float num;
		if (FJOHFBDLKDH.Contains("looktime"))
		{
			num = (float)FJOHFBDLKDH.get_Item((object)"looktime");
			num *= FFMHJCCPHLM.FIIBJKPCKNB;
		}
		else if (FJOHFBDLKDH.Contains("time"))
		{
			num = (float)FJOHFBDLKDH.get_Item((object)"time") * 0.15f;
			num *= FFMHJCCPHLM.FIIBJKPCKNB;
		}
		else
		{
			num = FFMHJCCPHLM.KMMAHPNMDBJ;
		}
		array[0] = IEELGIJIDAL.transform.eulerAngles;
		if (FJOHFBDLKDH.Contains("looktarget"))
		{
			if (FJOHFBDLKDH.get_Item((object)"looktarget").GetType() == typeof(Transform))
			{
				IEELGIJIDAL.transform.LookAt((Transform)FJOHFBDLKDH.get_Item((object)"looktarget"), ((Vector3?)FJOHFBDLKDH.get_Item((object)"up")) ?? FFMHJCCPHLM.PDOJHIHOJKC);
			}
			else if (FJOHFBDLKDH.get_Item((object)"looktarget").GetType() == typeof(Vector3))
			{
				IEELGIJIDAL.transform.LookAt((Vector3)FJOHFBDLKDH.get_Item((object)"looktarget"), ((Vector3?)FJOHFBDLKDH.get_Item((object)"up")) ?? FFMHJCCPHLM.PDOJHIHOJKC);
			}
			array[1] = IEELGIJIDAL.transform.eulerAngles;
			IEELGIJIDAL.transform.eulerAngles = array[0];
			array[3].x = Mathf.SmoothDampAngle(array[0].x, array[1].x, ref array[2].x, num);
			array[3].y = Mathf.SmoothDampAngle(array[0].y, array[1].y, ref array[2].y, num);
			array[3].z = Mathf.SmoothDampAngle(array[0].z, array[1].z, ref array[2].z, num);
			IEELGIJIDAL.transform.eulerAngles = array[3];
			if (FJOHFBDLKDH.Contains("axis"))
			{
				array[4] = IEELGIJIDAL.transform.eulerAngles;
				switch ((string)FJOHFBDLKDH.get_Item((object)"axis"))
				{
				case "x":
					array[4].y = array[0].y;
					array[4].z = array[0].z;
					break;
				case "y":
					array[4].x = array[0].x;
					array[4].z = array[0].z;
					break;
				case "z":
					array[4].x = array[0].x;
					array[4].y = array[0].y;
					break;
				}
				IEELGIJIDAL.transform.eulerAngles = array[4];
			}
		}
		else
		{
			UnityEngine.Debug.LogError("iTween Error: LookUpdate needs a 'looktarget' property!");
		}
	}

	public static void OANBAPJEBDC(Vector3[] LJOKKHADJFE, Color DEMILDDLMBN)
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0008: Stack underflow*/ >= 8)
		{
			/*Error: Invalid branch target*/;
		}
	}

	public static void KNNFDNGGBDI(Vector3[] ODKPJDPIGOE, Color DEMILDDLMBN)
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0008: Stack underflow*/ >= 8)
		{
			/*Error: Invalid branch target*/;
		}
	}

	private void JODJLHDDLLN()
	{
		StartCoroutine("FDHIGFDEBHH");
	}

	private void HFAEDLFCJOG()
	{
		KODPKLHJJEP = NHAHNKEHENN.position;
		Vector3 eulerAngles = default;
		if (PFKJDOFIELG.Contains("looktarget"))
		{
			eulerAngles = NHAHNKEHENN.eulerAngles;
			NHAHNKEHENN.eulerAngles = PAKJJPFFOKK[4];
		}
		if (PAKJJPFFOKK[1].x > 0f)
		{
			PAKJJPFFOKK[2].x = HJDJNEINBJB(PAKJJPFFOKK[1].x, NBLBGOJDHKI);
		}
		else if (PAKJJPFFOKK[1].x < 0f)
		{
			PAKJJPFFOKK[2].x = 0f - HJDJNEINBJB(Mathf.Abs(PAKJJPFFOKK[1].x), NBLBGOJDHKI);
		}
		if (PAKJJPFFOKK[1].y > 0f)
		{
			PAKJJPFFOKK[2].y = HJDJNEINBJB(PAKJJPFFOKK[1].y, NBLBGOJDHKI);
		}
		else if (PAKJJPFFOKK[1].y < 0f)
		{
			PAKJJPFFOKK[2].y = 0f - HJDJNEINBJB(Mathf.Abs(PAKJJPFFOKK[1].y), NBLBGOJDHKI);
		}
		if (PAKJJPFFOKK[1].z > 0f)
		{
			PAKJJPFFOKK[2].z = HJDJNEINBJB(PAKJJPFFOKK[1].z, NBLBGOJDHKI);
		}
		else if (PAKJJPFFOKK[1].z < 0f)
		{
			PAKJJPFFOKK[2].z = 0f - HJDJNEINBJB(Mathf.Abs(PAKJJPFFOKK[1].z), NBLBGOJDHKI);
		}
		NHAHNKEHENN.Translate(PAKJJPFFOKK[2] - PAKJJPFFOKK[3], PCFMJBDHPJF);
		PAKJJPFFOKK[3] = PAKJJPFFOKK[2];
		if (PFKJDOFIELG.Contains("looktarget"))
		{
			NHAHNKEHENN.eulerAngles = eulerAngles;
		}
		BDBKKPEDNBH = NHAHNKEHENN.position;
		if (NIMPDDBINPK)
		{
			NHAHNKEHENN.position = KODPKLHJJEP;
			GetComponent<Rigidbody>().MovePosition(BDBKKPEDNBH);
		}
	}

	public static void HODFOHABHAM(GameObject IEELGIJIDAL, Hashtable FJOHFBDLKDH)
	{
		BKGCAIKFCGC(IEELGIJIDAL, FJOHFBDLKDH);
	}

	private float EDPGPGKPNGP(float CONEILLICCH, float JCECOLIPJCB, float IMBDBDFDNLH)
	{
		JCECOLIPJCB -= CONEILLICCH;
		float num = 1f;
		if (IMBDBDFDNLH < num * 0.5f)
		{
			return NEKPFDFKMNE(0f, JCECOLIPJCB, IMBDBDFDNLH * 2f) * 0.5f + CONEILLICCH;
		}
		return APIOJGCKAJK(0f, JCECOLIPJCB, IMBDBDFDNLH * 2f - num) * 0.5f + JCECOLIPJCB * 0.5f + CONEILLICCH;
	}

	public static void EOLONOPHFPE(Hashtable FJOHFBDLKDH)
	{
		if ((bool)DCCNJGMEHLP)
		{
			NBLAOFJLOHB(DCCNJGMEHLP, FJOHFBDLKDH);
		}
		else
		{
			UnityEngine.Debug.LogError("iTween Error: You must first add a camera fade object with CameraFadeAdd() before atttempting to use camera fading.");
		}
	}

	private float IHNCFLFCDDO(float CONEILLICCH, float JCECOLIPJCB, float IMBDBDFDNLH)
	{
		IMBDBDFDNLH /= 0.5f;
		JCECOLIPJCB -= CONEILLICCH;
		if (IMBDBDFDNLH < 1f)
		{
			return JCECOLIPJCB * 0.5f * IMBDBDFDNLH * IMBDBDFDNLH * IMBDBDFDNLH * IMBDBDFDNLH * IMBDBDFDNLH + CONEILLICCH;
		}
		IMBDBDFDNLH -= 2f;
		return JCECOLIPJCB * 0.5f * (IMBDBDFDNLH * IMBDBDFDNLH * IMBDBDFDNLH * IMBDBDFDNLH * IMBDBDFDNLH + 2f) + CONEILLICCH;
	}

	public static void DMBMGOFAAHK(Transform[] ODKPJDPIGOE, Color DEMILDDLMBN)
	{
		if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: Unknown opcode: 0xBC*/;
	}

	public static void LAPHHJKFLJH(GameObject IEELGIJIDAL, Hashtable FJOHFBDLKDH)
	{
		FJOHFBDLKDH = ANDDGHLGHHN(FJOHFBDLKDH);
		FJOHFBDLKDH.set_Item((object)"type", (object)"shake");
		FJOHFBDLKDH.set_Item((object)"method", (object)"scale");
		EEJBPHLJJAC(IEELGIJIDAL, FJOHFBDLKDH);
	}

	private void DOPLDKNHKOA()
	{
		PAKJJPFFOKK[2].x = IBCPGDGGKBE(PAKJJPFFOKK[0].x, PAKJJPFFOKK[1].x, NBLBGOJDHKI);
		PAKJJPFFOKK[2].y = IBCPGDGGKBE(PAKJJPFFOKK[0].y, PAKJJPFFOKK[1].y, NBLBGOJDHKI);
		PAKJJPFFOKK[2].z = IBCPGDGGKBE(PAKJJPFFOKK[0].z, PAKJJPFFOKK[1].z, NBLBGOJDHKI);
		PFKJDOFIELG.set_Item((object)"onupdateparams", (object)PAKJJPFFOKK[2]);
		if (NBLBGOJDHKI == 1f)
		{
			PFKJDOFIELG.set_Item((object)"onupdateparams", (object)PAKJJPFFOKK[1]);
		}
	}

	public static void IIMKGCHOMAI(GameObject IEELGIJIDAL, Vector3 NLEPJEHDPIN, float LMPKNNDBFFF)
	{
		IIMKGCHOMAI(IEELGIJIDAL, BICOKLEPKMA("scale", NLEPJEHDPIN, "time", LMPKNNDBFFF));
	}

	public static GameObject LGEFEKANILO(Texture2D AOADCNPBNJH, int KABDNJFGKME)
	{
		if ((bool)DCCNJGMEHLP)
		{
			return null;
		}
		DCCNJGMEHLP = new GameObject("iTween Camera Fade");
		DCCNJGMEHLP.transform.position = new Vector3(0.5f, 0.5f, KABDNJFGKME);
		return DCCNJGMEHLP;
	}

	private float NEKPFDFKMNE(float CONEILLICCH, float JCECOLIPJCB, float IMBDBDFDNLH)
	{
		JCECOLIPJCB -= CONEILLICCH;
		float num = 1f;
		return JCECOLIPJCB - APIOJGCKAJK(0f, JCECOLIPJCB, num - IMBDBDFDNLH) + CONEILLICCH;
	}

	public static void KNNFDNGGBDI(Vector3[] ODKPJDPIGOE)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error near IL_0003: Invalid metadata token*/;
	}

	private void GKFPFEGJLNM()
	{
		switch (easeType)
		{
		case NCIPIOHCONP.easeInQuad:
			IBCPGDGGKBE = OHOEFAFGEKL;
			break;
		case NCIPIOHCONP.easeOutQuad:
			IBCPGDGGKBE = MEGEGBGAEKP;
			break;
		case NCIPIOHCONP.easeInOutQuad:
			IBCPGDGGKBE = GLGAKADIAME;
			break;
		case NCIPIOHCONP.easeInCubic:
			IBCPGDGGKBE = MPCCKLBEEJF;
			break;
		case NCIPIOHCONP.easeOutCubic:
			IBCPGDGGKBE = HHHPGFIMOFH;
			break;
		case NCIPIOHCONP.easeInOutCubic:
			IBCPGDGGKBE = MFGMHNOHIAJ;
			break;
		case NCIPIOHCONP.easeInQuart:
			IBCPGDGGKBE = MIFJPIHGFFP;
			break;
		case NCIPIOHCONP.easeOutQuart:
			IBCPGDGGKBE = FFINBIJDKJF;
			break;
		case NCIPIOHCONP.easeInOutQuart:
			IBCPGDGGKBE = OPCLCLMFIKM;
			break;
		case NCIPIOHCONP.easeInQuint:
			IBCPGDGGKBE = GBPKLFFHJNB;
			break;
		case NCIPIOHCONP.easeOutQuint:
			IBCPGDGGKBE = IDOKOIMDANL;
			break;
		case NCIPIOHCONP.easeInOutQuint:
			IBCPGDGGKBE = IHNCFLFCDDO;
			break;
		case NCIPIOHCONP.easeInSine:
			IBCPGDGGKBE = JMDDBIMLHNL;
			break;
		case NCIPIOHCONP.easeOutSine:
			IBCPGDGGKBE = OGIGONFCPMH;
			break;
		case NCIPIOHCONP.easeInOutSine:
			IBCPGDGGKBE = DJPKAHDJOFF;
			break;
		case NCIPIOHCONP.easeInExpo:
			IBCPGDGGKBE = LBPLOGPBLIK;
			break;
		case NCIPIOHCONP.easeOutExpo:
			IBCPGDGGKBE = GHMFBPECPID;
			break;
		case NCIPIOHCONP.easeInOutExpo:
			IBCPGDGGKBE = MDCECLFFOMC;
			break;
		case NCIPIOHCONP.easeInCirc:
			IBCPGDGGKBE = JGHAMOOOFJK;
			break;
		case NCIPIOHCONP.easeOutCirc:
			IBCPGDGGKBE = LEEKEMDIJDG;
			break;
		case NCIPIOHCONP.easeInOutCirc:
			IBCPGDGGKBE = DPMAFMNFLOJ;
			break;
		case NCIPIOHCONP.linear:
			IBCPGDGGKBE = KAPNKALOIBL;
			break;
		case NCIPIOHCONP.spring:
			IBCPGDGGKBE = LJMHCGOEGBG;
			break;
		case NCIPIOHCONP.easeInBounce:
			IBCPGDGGKBE = NEKPFDFKMNE;
			break;
		case NCIPIOHCONP.easeOutBounce:
			IBCPGDGGKBE = APIOJGCKAJK;
			break;
		case NCIPIOHCONP.easeInOutBounce:
			IBCPGDGGKBE = EDPGPGKPNGP;
			break;
		case NCIPIOHCONP.easeInBack:
			IBCPGDGGKBE = HABHBDBIDBI;
			break;
		case NCIPIOHCONP.easeOutBack:
			IBCPGDGGKBE = JMIGAJLECMD;
			break;
		case NCIPIOHCONP.easeInOutBack:
			IBCPGDGGKBE = NFLGGECHNOJ;
			break;
		case NCIPIOHCONP.easeInElastic:
			IBCPGDGGKBE = BAGBKLANBLP;
			break;
		case NCIPIOHCONP.easeOutElastic:
			IBCPGDGGKBE = HJJICBBIIIL;
			break;
		case NCIPIOHCONP.easeInOutElastic:
			IBCPGDGGKBE = PGGIBEHAHCK;
			break;
		}
	}

	private void JGGBEOHNIED()
	{
		KODPKLHJJEP = NHAHNKEHENN.eulerAngles;
		PAKJJPFFOKK[2].x = IBCPGDGGKBE(PAKJJPFFOKK[0].x, PAKJJPFFOKK[1].x, NBLBGOJDHKI);
		PAKJJPFFOKK[2].y = IBCPGDGGKBE(PAKJJPFFOKK[0].y, PAKJJPFFOKK[1].y, NBLBGOJDHKI);
		PAKJJPFFOKK[2].z = IBCPGDGGKBE(PAKJJPFFOKK[0].z, PAKJJPFFOKK[1].z, NBLBGOJDHKI);
		NHAHNKEHENN.Rotate(PAKJJPFFOKK[2] - PAKJJPFFOKK[3], PCFMJBDHPJF);
		PAKJJPFFOKK[3] = PAKJJPFFOKK[2];
		BDBKKPEDNBH = NHAHNKEHENN.eulerAngles;
		if (NIMPDDBINPK)
		{
			NHAHNKEHENN.eulerAngles = KODPKLHJJEP;
			GetComponent<Rigidbody>().MoveRotation(Quaternion.Euler(BDBKKPEDNBH));
		}
	}

	public static void PDPOEGBNICF(GameObject IEELGIJIDAL, Hashtable FJOHFBDLKDH)
	{
		FJOHFBDLKDH = ANDDGHLGHHN(FJOHFBDLKDH);
		if (FJOHFBDLKDH.Contains("position") && FJOHFBDLKDH.get_Item((object)"position").GetType() == typeof(Transform))
		{
			Transform transform = (Transform)FJOHFBDLKDH.get_Item((object)"position");
			FJOHFBDLKDH.set_Item((object)"position", (object)new Vector3(transform.position.x, transform.position.y, transform.position.z));
			FJOHFBDLKDH.set_Item((object)"rotation", (object)new Vector3(transform.eulerAngles.x, transform.eulerAngles.y, transform.eulerAngles.z));
			FJOHFBDLKDH.set_Item((object)"scale", (object)new Vector3(transform.localScale.x, transform.localScale.y, transform.localScale.z));
		}
		FJOHFBDLKDH.set_Item((object)"type", (object)"move");
		FJOHFBDLKDH.set_Item((object)"method", (object)"to");
		EEJBPHLJJAC(IEELGIJIDAL, FJOHFBDLKDH);
	}

	private void LateUpdate()
	{
		if (PFKJDOFIELG.Contains("looktarget") && isRunning && (type == "move" || type == "shake" || type == "punch"))
		{
			GJMDODFDFKM(gameObject, PFKJDOFIELG);
		}
	}

	public static void FKECPGPCFCO(GameObject IEELGIJIDAL, Hashtable FJOHFBDLKDH)
	{
		FJOHFBDLKDH.set_Item((object)"a", FJOHFBDLKDH.get_Item((object)"alpha"));
		JHEBDLLAFFJ(IEELGIJIDAL, FJOHFBDLKDH);
	}

	private float OGIGONFCPMH(float CONEILLICCH, float JCECOLIPJCB, float IMBDBDFDNLH)
	{
		JCECOLIPJCB -= CONEILLICCH;
		return JCECOLIPJCB * Mathf.Sin(IMBDBDFDNLH * ((float)Math.PI / 2f)) + CONEILLICCH;
	}

	private float GHMFBPECPID(float CONEILLICCH, float JCECOLIPJCB, float IMBDBDFDNLH)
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

	public static void EKELMLFAEFL(GameObject IEELGIJIDAL, string PAPJDGEPNMB)
	{
		Component[] components = IEELGIJIDAL.GetComponents<iTween>();
		components = components;
		for (int i = 0; i < components.Length; i++)
		{
			iTween iTween2 = (iTween)components[i];
			if ((iTween2.type + iTween2.method).Substring(0, PAPJDGEPNMB.Length).ToLower() == PAPJDGEPNMB.ToLower())
			{
				iTween2.enabled = true;
			}
		}
	}

	private float KAPNKALOIBL(float CONEILLICCH, float JCECOLIPJCB, float IMBDBDFDNLH)
	{
		return Mathf.Lerp(CONEILLICCH, JCECOLIPJCB, IMBDBDFDNLH);
	}

	public static float FHOICBFEHEM(Transform[] LJOKKHADJFE)
	{
		Vector3[] array = new Vector3[LJOKKHADJFE.Length];
		float num = 0f;
		for (int i = 0; i < LJOKKHADJFE.Length; i++)
		{
			array[i] = LJOKKHADJFE[i].position;
		}
		Vector3[] nGIFFMKPDGO = ALAKOOLLCGF(array);
		Vector3 a = LGIABKCELPL(nGIFFMKPDGO, 0f);
		int num2 = LJOKKHADJFE.Length * 20;
		for (int j = 1; j <= num2; j++)
		{
			float gIANBBJADPH = (float)j / (float)num2;
			Vector3 vector = LGIABKCELPL(nGIFFMKPDGO, gIANBBJADPH);
			num += Vector3.Distance(a, vector);
			a = vector;
		}
		return num;
	}

	public static void CMKCGCJMCGK(GameObject IEELGIJIDAL, Vector3 ADJPNLHAAGF, float LMPKNNDBFFF)
	{
		CMKCGCJMCGK(IEELGIJIDAL, BICOKLEPKMA("amount", ADJPNLHAAGF, "time", LMPKNNDBFFF));
	}

	private void EDFLILCIDEM()
	{
		PAKJJPFFOKK = new Vector3[4];
		PAKJJPFFOKK[0] = NHAHNKEHENN.eulerAngles;
		PAKJJPFFOKK[1] = (PAKJJPFFOKK[3] = Vector3.zero);
		if (PFKJDOFIELG.Contains("amount"))
		{
			PAKJJPFFOKK[1] = (Vector3)PFKJDOFIELG.get_Item((object)"amount");
			return;
		}
		if (PFKJDOFIELG.Contains("x"))
		{
			PAKJJPFFOKK[1].x = (float)PFKJDOFIELG.get_Item((object)"x");
		}
		if (PFKJDOFIELG.Contains("y"))
		{
			PAKJJPFFOKK[1].y = (float)PFKJDOFIELG.get_Item((object)"y");
		}
		if (PFKJDOFIELG.Contains("z"))
		{
			PAKJJPFFOKK[1].z = (float)PFKJDOFIELG.get_Item((object)"z");
		}
	}

	private void BKFLAOKHHKF()
	{
		PAKJJPFFOKK[2].x = IBCPGDGGKBE(PAKJJPFFOKK[0].x, PAKJJPFFOKK[1].x, NBLBGOJDHKI);
		PAKJJPFFOKK[2].y = IBCPGDGGKBE(PAKJJPFFOKK[0].y, PAKJJPFFOKK[1].y, NBLBGOJDHKI);
		PAKJJPFFOKK[2].z = IBCPGDGGKBE(PAKJJPFFOKK[0].z, PAKJJPFFOKK[1].z, NBLBGOJDHKI);
		NHAHNKEHENN.localScale = PAKJJPFFOKK[2];
		if (NBLBGOJDHKI == 1f)
		{
			NHAHNKEHENN.localScale = PAKJJPFFOKK[1];
		}
	}

	public static void NBLAOFJLOHB(GameObject IEELGIJIDAL, Color DEMILDDLMBN, float LMPKNNDBFFF)
	{
		NBLAOFJLOHB(IEELGIJIDAL, BICOKLEPKMA("color", DEMILDDLMBN, "time", LMPKNNDBFFF));
	}

	private void PBALHMBCNDK()
	{
		KODPKLHJJEP = NHAHNKEHENN.position;
		Vector3 eulerAngles = default;
		if (PFKJDOFIELG.Contains("looktarget"))
		{
			eulerAngles = NHAHNKEHENN.eulerAngles;
			NHAHNKEHENN.eulerAngles = PAKJJPFFOKK[4];
		}
		PAKJJPFFOKK[2].x = IBCPGDGGKBE(PAKJJPFFOKK[0].x, PAKJJPFFOKK[1].x, NBLBGOJDHKI);
		PAKJJPFFOKK[2].y = IBCPGDGGKBE(PAKJJPFFOKK[0].y, PAKJJPFFOKK[1].y, NBLBGOJDHKI);
		PAKJJPFFOKK[2].z = IBCPGDGGKBE(PAKJJPFFOKK[0].z, PAKJJPFFOKK[1].z, NBLBGOJDHKI);
		NHAHNKEHENN.Translate(PAKJJPFFOKK[2] - PAKJJPFFOKK[3], PCFMJBDHPJF);
		PAKJJPFFOKK[3] = PAKJJPFFOKK[2];
		if (PFKJDOFIELG.Contains("looktarget"))
		{
			NHAHNKEHENN.eulerAngles = eulerAngles;
		}
		BDBKKPEDNBH = NHAHNKEHENN.position;
		if (NIMPDDBINPK)
		{
			NHAHNKEHENN.position = KODPKLHJJEP;
			GetComponent<Rigidbody>().MovePosition(BDBKKPEDNBH);
		}
	}

	private void IECOCBFPBPI()
	{
		PAKJJPFFOKK = new Vector3[5];
		PAKJJPFFOKK[4] = NHAHNKEHENN.eulerAngles;
		PAKJJPFFOKK[0] = NHAHNKEHENN.position;
		PAKJJPFFOKK[1] = (PAKJJPFFOKK[3] = Vector3.zero);
		if (PFKJDOFIELG.Contains("amount"))
		{
			PAKJJPFFOKK[1] = (Vector3)PFKJDOFIELG.get_Item((object)"amount");
			return;
		}
		if (PFKJDOFIELG.Contains("x"))
		{
			PAKJJPFFOKK[1].x = (float)PFKJDOFIELG.get_Item((object)"x");
		}
		if (PFKJDOFIELG.Contains("y"))
		{
			PAKJJPFFOKK[1].y = (float)PFKJDOFIELG.get_Item((object)"y");
		}
		if (PFKJDOFIELG.Contains("z"))
		{
			PAKJJPFFOKK[1].z = (float)PFKJDOFIELG.get_Item((object)"z");
		}
	}

	private void PGJHEHGOLCB()
	{
		KODPKLHJJEP = NHAHNKEHENN.position;
		PAKJJPFFOKK[2].x = IBCPGDGGKBE(PAKJJPFFOKK[0].x, PAKJJPFFOKK[1].x, NBLBGOJDHKI);
		PAKJJPFFOKK[2].y = IBCPGDGGKBE(PAKJJPFFOKK[0].y, PAKJJPFFOKK[1].y, NBLBGOJDHKI);
		PAKJJPFFOKK[2].z = IBCPGDGGKBE(PAKJJPFFOKK[0].z, PAKJJPFFOKK[1].z, NBLBGOJDHKI);
		if (PBGFMCGGHEL)
		{
			NHAHNKEHENN.localPosition = PAKJJPFFOKK[2];
		}
		else
		{
			NHAHNKEHENN.position = PAKJJPFFOKK[2];
		}
		if (NBLBGOJDHKI == 1f)
		{
			if (PBGFMCGGHEL)
			{
				NHAHNKEHENN.localPosition = PAKJJPFFOKK[1];
			}
			else
			{
				NHAHNKEHENN.position = PAKJJPFFOKK[1];
			}
		}
		BDBKKPEDNBH = NHAHNKEHENN.position;
		if (NIMPDDBINPK)
		{
			NHAHNKEHENN.position = KODPKLHJJEP;
			GetComponent<Rigidbody>().MovePosition(BDBKKPEDNBH);
		}
	}

	private static Vector3[] ALAKOOLLCGF(Vector3[] LJOKKHADJFE)
	{
		int num = 2;
		Vector3[] array = new Vector3[LJOKKHADJFE.Length + num];
		Array.Copy(LJOKKHADJFE, 0, array, 1, LJOKKHADJFE.Length);
		array[0] = array[1] + (array[1] - array[2]);
		array[array.Length - 1] = array[array.Length - 2] + (array[array.Length - 2] - array[array.Length - 3]);
		if (array[1] == array[array.Length - 2])
		{
			Vector3[] array2 = new Vector3[array.Length];
			Array.Copy(array, array2, array.Length);
			array2[0] = array2[array2.Length - 3];
			array2[array2.Length - 1] = array2[2];
			array = new Vector3[array2.Length];
			Array.Copy(array2, array, array2.Length);
		}
		return array;
	}

	public static void IIMKGCHOMAI(GameObject IEELGIJIDAL, Hashtable FJOHFBDLKDH)
	{
		FJOHFBDLKDH = ANDDGHLGHHN(FJOHFBDLKDH);
		Vector3 localScale;
		Vector3 vector = (localScale = IEELGIJIDAL.transform.localScale);
		if (FJOHFBDLKDH.Contains("scale"))
		{
			if (FJOHFBDLKDH.get_Item((object)"scale").GetType() == typeof(Transform))
			{
				localScale = ((Transform)FJOHFBDLKDH.get_Item((object)"scale")).localScale;
			}
			else if (FJOHFBDLKDH.get_Item((object)"scale").GetType() == typeof(Vector3))
			{
				localScale = (Vector3)FJOHFBDLKDH.get_Item((object)"scale");
			}
		}
		else
		{
			if (FJOHFBDLKDH.Contains("x"))
			{
				localScale.x = (float)FJOHFBDLKDH.get_Item((object)"x");
			}
			if (FJOHFBDLKDH.Contains("y"))
			{
				localScale.y = (float)FJOHFBDLKDH.get_Item((object)"y");
			}
			if (FJOHFBDLKDH.Contains("z"))
			{
				localScale.z = (float)FJOHFBDLKDH.get_Item((object)"z");
			}
		}
		IEELGIJIDAL.transform.localScale = localScale;
		FJOHFBDLKDH.set_Item((object)"scale", (object)vector);
		FJOHFBDLKDH.set_Item((object)"type", (object)"scale");
		FJOHFBDLKDH.set_Item((object)"method", (object)"to");
		EEJBPHLJJAC(IEELGIJIDAL, FJOHFBDLKDH);
	}

	private void FAGKDLOLHEP()
	{
		KODPKLHJJEP = NHAHNKEHENN.eulerAngles;
		if (NBLBGOJDHKI == 0f)
		{
			NHAHNKEHENN.Rotate(PAKJJPFFOKK[1], PCFMJBDHPJF);
		}
		NHAHNKEHENN.eulerAngles = PAKJJPFFOKK[0];
		float num = 1f - NBLBGOJDHKI;
		PAKJJPFFOKK[2].x = UnityEngine.Random.Range((0f - PAKJJPFFOKK[1].x) * num, PAKJJPFFOKK[1].x * num);
		PAKJJPFFOKK[2].y = UnityEngine.Random.Range((0f - PAKJJPFFOKK[1].y) * num, PAKJJPFFOKK[1].y * num);
		PAKJJPFFOKK[2].z = UnityEngine.Random.Range((0f - PAKJJPFFOKK[1].z) * num, PAKJJPFFOKK[1].z * num);
		NHAHNKEHENN.Rotate(PAKJJPFFOKK[2], PCFMJBDHPJF);
		BDBKKPEDNBH = NHAHNKEHENN.eulerAngles;
		if (NIMPDDBINPK)
		{
			NHAHNKEHENN.eulerAngles = KODPKLHJJEP;
			GetComponent<Rigidbody>().MoveRotation(Quaternion.Euler(BDBKKPEDNBH));
		}
	}

	public static void IJMHDBIJFDK(GameObject IEELGIJIDAL, Vector3 NDPPNNMGGFC, float LMPKNNDBFFF)
	{
		IJMHDBIJFDK(IEELGIJIDAL, BICOKLEPKMA("looktarget", NDPPNNMGGFC, "time", LMPKNNDBFFF));
	}

	public static void BHMDCJKMCID(GameObject IEELGIJIDAL, Hashtable FJOHFBDLKDH)
	{
		FJOHFBDLKDH = ANDDGHLGHHN(FJOHFBDLKDH);
		bool flag = ((!FJOHFBDLKDH.Contains("islocal")) ? FFMHJCCPHLM.PBGFMCGGHEL : ((bool)FJOHFBDLKDH.get_Item((object)"islocal")));
		if (FJOHFBDLKDH.Contains("path"))
		{
			Vector3[] array2;
			if (FJOHFBDLKDH.get_Item((object)"path").GetType() == typeof(Vector3[]))
			{
				Vector3[] array = (Vector3[])FJOHFBDLKDH.get_Item((object)"path");
				array2 = new Vector3[array.Length];
				Array.Copy(array, array2, array.Length);
			}
			else
			{
				Transform[] array3 = (Transform[])FJOHFBDLKDH.get_Item((object)"path");
				array2 = new Vector3[array3.Length];
				for (int i = 0; i < array3.Length; i++)
				{
					array2[i] = array3[i].position;
				}
			}
			if (array2[array2.Length - 1] != IEELGIJIDAL.transform.position)
			{
				Vector3[] array4 = new Vector3[array2.Length + 1];
				Array.Copy(array2, array4, array2.Length);
				if (flag)
				{
					array4[array4.Length - 1] = IEELGIJIDAL.transform.localPosition;
					IEELGIJIDAL.transform.localPosition = array4[0];
				}
				else
				{
					array4[array4.Length - 1] = IEELGIJIDAL.transform.position;
					IEELGIJIDAL.transform.position = array4[0];
				}
				FJOHFBDLKDH.set_Item((object)"path", (object)array4);
			}
			else
			{
				if (flag)
				{
					IEELGIJIDAL.transform.localPosition = array2[0];
				}
				else
				{
					IEELGIJIDAL.transform.position = array2[0];
				}
				FJOHFBDLKDH.set_Item((object)"path", (object)array2);
			}
		}
		else
		{
			Vector3 vector2;
			Vector3 vector = ((!flag) ? (vector2 = IEELGIJIDAL.transform.position) : (vector2 = IEELGIJIDAL.transform.localPosition));
			if (FJOHFBDLKDH.Contains("position"))
			{
				if (FJOHFBDLKDH.get_Item((object)"position").GetType() == typeof(Transform))
				{
					vector2 = ((Transform)FJOHFBDLKDH.get_Item((object)"position")).position;
				}
				else if (FJOHFBDLKDH.get_Item((object)"position").GetType() == typeof(Vector3))
				{
					vector2 = (Vector3)FJOHFBDLKDH.get_Item((object)"position");
				}
			}
			else
			{
				if (FJOHFBDLKDH.Contains("x"))
				{
					vector2.x = (float)FJOHFBDLKDH.get_Item((object)"x");
				}
				if (FJOHFBDLKDH.Contains("y"))
				{
					vector2.y = (float)FJOHFBDLKDH.get_Item((object)"y");
				}
				if (FJOHFBDLKDH.Contains("z"))
				{
					vector2.z = (float)FJOHFBDLKDH.get_Item((object)"z");
				}
			}
			if (flag)
			{
				IEELGIJIDAL.transform.localPosition = vector2;
			}
			else
			{
				IEELGIJIDAL.transform.position = vector2;
			}
			FJOHFBDLKDH.set_Item((object)"position", (object)vector);
		}
		FJOHFBDLKDH.set_Item((object)"type", (object)"move");
		FJOHFBDLKDH.set_Item((object)"method", (object)"to");
		EEJBPHLJJAC(IEELGIJIDAL, FJOHFBDLKDH);
	}

	private float JMIGAJLECMD(float CONEILLICCH, float JCECOLIPJCB, float IMBDBDFDNLH)
	{
		float num = 1.70158f;
		JCECOLIPJCB -= CONEILLICCH;
		IMBDBDFDNLH--;
		return JCECOLIPJCB * (IMBDBDFDNLH * IMBDBDFDNLH * ((num + 1f) * IMBDBDFDNLH + num) + 1f) + CONEILLICCH;
	}

	[IteratorStateMachine(typeof(FFLMFAJKBFP))]
	private IEnumerator Start()
	{
		//yield-return decompiler failed: Could not find currentField
		return new FFLMFAJKBFP(0)
		{
			_003C_003E4__this = this
		};
	}

	public static void DKLPPJJHELE(GameObject IEELGIJIDAL, Transform[] LJOKKHADJFE, float CJKIMHCCNEJ)
	{
		Vector3[] array = new Vector3[LJOKKHADJFE.Length];
		for (int i = 0; i < LJOKKHADJFE.Length; i++)
		{
			array[i] = LJOKKHADJFE[i].position;
		}
		IEELGIJIDAL.transform.position = LGIABKCELPL(ALAKOOLLCGF(array), CJKIMHCCNEJ);
	}

	public static void CMKCGCJMCGK(GameObject IEELGIJIDAL, Hashtable FJOHFBDLKDH)
	{
		FJOHFBDLKDH = ANDDGHLGHHN(FJOHFBDLKDH);
		FJOHFBDLKDH.set_Item((object)"type", (object)"shake");
		FJOHFBDLKDH.set_Item((object)"method", (object)"position");
		EEJBPHLJJAC(IEELGIJIDAL, FJOHFBDLKDH);
	}

	private void LKILLEHKJHO()
	{
		GHMDDJNJGPG();
		BPNKIHNBAED("onupdate");
		DLDEGACPELC();
	}

	private float LBPLOGPBLIK(float CONEILLICCH, float JCECOLIPJCB, float IMBDBDFDNLH)
	{
		JCECOLIPJCB -= CONEILLICCH;
		return JCECOLIPJCB * Mathf.Pow(2f, 10f * (IMBDBDFDNLH - 1f)) + CONEILLICCH;
	}

	private void OOJLCPHCNMH()
	{
		PAKJJPFFOKK = new Vector3[3];
		PAKJJPFFOKK[0] = NHAHNKEHENN.eulerAngles;
		if (PFKJDOFIELG.Contains("amount"))
		{
			PAKJJPFFOKK[1] = (Vector3)PFKJDOFIELG.get_Item((object)"amount");
			return;
		}
		if (PFKJDOFIELG.Contains("x"))
		{
			PAKJJPFFOKK[1].x = (float)PFKJDOFIELG.get_Item((object)"x");
		}
		if (PFKJDOFIELG.Contains("y"))
		{
			PAKJJPFFOKK[1].y = (float)PFKJDOFIELG.get_Item((object)"y");
		}
		if (PFKJDOFIELG.Contains("z"))
		{
			PAKJJPFFOKK[1].z = (float)PFKJDOFIELG.get_Item((object)"z");
		}
	}

	public static void JFFCBHDCKLD(GameObject IEELGIJIDAL, Hashtable FJOHFBDLKDH)
	{
		FJOHFBDLKDH = ANDDGHLGHHN(FJOHFBDLKDH);
		FJOHFBDLKDH.set_Item((object)"type", (object)"punch");
		FJOHFBDLKDH.set_Item((object)"method", (object)"rotation");
		FJOHFBDLKDH.set_Item((object)"easetype", (object)NCIPIOHCONP.punch);
		EEJBPHLJJAC(IEELGIJIDAL, FJOHFBDLKDH);
	}

	public static void EKELMLFAEFL(GameObject IEELGIJIDAL, bool DCPJPFOCPKL)
	{
		EKELMLFAEFL(IEELGIJIDAL);
		if (!DCPJPFOCPKL)
		{
			return;
		}
		foreach (Transform item in IEELGIJIDAL.transform)
		{
			EKELMLFAEFL(item.gameObject, DCPJPFOCPKL: true);
		}
	}

	private void HIPKEJLJIEH()
	{
		BPNKIHNBAED("onstart");
		if (!EIJJJNEBLLN)
		{
			PPLINEILGBD();
			OCFCKEGODPM();
		}
		if (type == "stab")
		{
			FBFFLABMBKP.PlayOneShot(FBFFLABMBKP.clip);
		}
		if (type == "move" || type == "scale" || type == "rotate" || type == "punch" || type == "shake" || type == "curve" || type == "look")
		{
			HNIKPHCLNOK();
		}
		isRunning = true;
	}

	private void FKBEHNIDJED()
	{
		for (int i = 0; i < tweens.Count; i++)
		{
			if ((string)tweens.get_Item(i).get_Item((object)"id") == id)
			{
				tweens.RemoveAt(i);
				break;
			}
		}
		UnityEngine.Object.Destroy(this);
	}

	public static void FOFIHOGLHKI(GameObject IEELGIJIDAL, Hashtable FJOHFBDLKDH)
	{
		ANDDGHLGHHN(FJOHFBDLKDH);
		Vector2[] array = new Vector2[4];
		float num;
		if (FJOHFBDLKDH.Contains("time"))
		{
			num = (float)FJOHFBDLKDH.get_Item((object)"time");
			num *= FFMHJCCPHLM.FIIBJKPCKNB;
		}
		else
		{
			num = FFMHJCCPHLM.KMMAHPNMDBJ;
		}
		AudioSource audioSource;
		if (FJOHFBDLKDH.Contains("audiosource"))
		{
			audioSource = (AudioSource)FJOHFBDLKDH.get_Item((object)"audiosource");
		}
		else
		{
			if (!IEELGIJIDAL.GetComponent<AudioSource>())
			{
				UnityEngine.Debug.LogError("iTween Error: AudioUpdate requires an AudioSource.");
				return;
			}
			audioSource = IEELGIJIDAL.GetComponent<AudioSource>();
		}
		array[0] = (array[1] = new Vector2(audioSource.volume, audioSource.pitch));
		if (FJOHFBDLKDH.Contains("volume"))
		{
			array[1].x = (float)FJOHFBDLKDH.get_Item((object)"volume");
		}
		if (FJOHFBDLKDH.Contains("pitch"))
		{
			array[1].y = (float)FJOHFBDLKDH.get_Item((object)"pitch");
		}
		array[3].x = Mathf.SmoothDampAngle(array[0].x, array[1].x, ref array[2].x, num);
		array[3].y = Mathf.SmoothDampAngle(array[0].y, array[1].y, ref array[2].y, num);
		audioSource.volume = array[3].x;
		audioSource.pitch = array[3].y;
	}

	public unsafe static GameObject LGEFEKANILO()
	{
		_ = (int)(*(double*)(nint)/*Error near IL_0001: Stack underflow*/);
		/*Error near IL_0002: Unknown opcode: 0xBB*/;
	}

	public unsafe static GameObject LGEFEKANILO(Texture2D AOADCNPBNJH)
	{
		_ = (int)(*(double*)(nint)/*Error near IL_0001: Stack underflow*/);
		/*Error near IL_0002: Unknown opcode: 0xBB*/;
	}

	public static int PLOJGEPEHHL()
	{
		return tweens.Count;
	}

	public static void BMIHCKMIAML(GameObject IEELGIJIDAL, Vector3 ADJPNLHAAGF, float LMPKNNDBFFF)
	{
		BMIHCKMIAML(IEELGIJIDAL, BICOKLEPKMA("amount", ADJPNLHAAGF, "time", LMPKNNDBFFF));
	}

	private void APMOKNEGILO()
	{
		GPPOHFOPMPD[2].x = IBCPGDGGKBE(GPPOHFOPMPD[0].x, GPPOHFOPMPD[1].x, NBLBGOJDHKI);
		GPPOHFOPMPD[2].y = IBCPGDGGKBE(GPPOHFOPMPD[0].y, GPPOHFOPMPD[1].y, NBLBGOJDHKI);
		FBFFLABMBKP.volume = GPPOHFOPMPD[2].x;
		FBFFLABMBKP.pitch = GPPOHFOPMPD[2].y;
		if (NBLBGOJDHKI == 1f)
		{
			FBFFLABMBKP.volume = GPPOHFOPMPD[1].x;
			FBFFLABMBKP.pitch = GPPOHFOPMPD[1].y;
		}
	}

	public static void OANBAPJEBDC(Transform[] LJOKKHADJFE, Color DEMILDDLMBN)
	{
		if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: Unknown opcode: 0xBC*/;
	}

	public static void DKLPPJJHELE(Transform IEELGIJIDAL, Transform[] LJOKKHADJFE, float CJKIMHCCNEJ)
	{
		Vector3[] array = new Vector3[LJOKKHADJFE.Length];
		for (int i = 0; i < LJOKKHADJFE.Length; i++)
		{
			array[i] = LJOKKHADJFE[i].position;
		}
		IEELGIJIDAL.position = LGIABKCELPL(ALAKOOLLCGF(array), CJKIMHCCNEJ);
	}

	private void FGALGHOMGNK()
	{
		Vector3[] array2;
		if (PFKJDOFIELG.get_Item((object)"path").GetType() == typeof(Vector3[]))
		{
			Vector3[] array = (Vector3[])PFKJDOFIELG.get_Item((object)"path");
			if (array.Length == 1)
			{
				UnityEngine.Debug.LogError("iTween Error: Attempting a path movement with MoveTo requires an array of more than 1 entry!");
				FKBEHNIDJED();
			}
			array2 = new Vector3[array.Length];
			Array.Copy(array, array2, array.Length);
		}
		else
		{
			Transform[] array3 = (Transform[])PFKJDOFIELG.get_Item((object)"path");
			if (array3.Length == 1)
			{
				UnityEngine.Debug.LogError("iTween Error: Attempting a path movement with MoveTo requires an array of more than 1 entry!");
				FKBEHNIDJED();
			}
			array2 = new Vector3[array3.Length];
			for (int i = 0; i < array3.Length; i++)
			{
				array2[i] = array3[i].position;
			}
		}
		bool flag;
		int num;
		if (NHAHNKEHENN.position != array2[0])
		{
			if (!PFKJDOFIELG.Contains("movetopath") || (bool)PFKJDOFIELG.get_Item((object)"movetopath"))
			{
				flag = true;
				num = 3;
			}
			else
			{
				flag = false;
				num = 2;
			}
		}
		else
		{
			flag = false;
			num = 2;
		}
		PAKJJPFFOKK = new Vector3[array2.Length + num];
		if (flag)
		{
			PAKJJPFFOKK[1] = NHAHNKEHENN.position;
			num = 2;
		}
		else
		{
			num = 1;
		}
		Array.Copy(array2, 0, PAKJJPFFOKK, num, array2.Length);
		PAKJJPFFOKK[0] = PAKJJPFFOKK[1] + (PAKJJPFFOKK[1] - PAKJJPFFOKK[2]);
		PAKJJPFFOKK[PAKJJPFFOKK.Length - 1] = PAKJJPFFOKK[PAKJJPFFOKK.Length - 2] + (PAKJJPFFOKK[PAKJJPFFOKK.Length - 2] - PAKJJPFFOKK[PAKJJPFFOKK.Length - 3]);
		if (PAKJJPFFOKK[1] == PAKJJPFFOKK[PAKJJPFFOKK.Length - 2])
		{
			Vector3[] array4 = new Vector3[PAKJJPFFOKK.Length];
			Array.Copy(PAKJJPFFOKK, array4, PAKJJPFFOKK.Length);
			array4[0] = array4[array4.Length - 3];
			array4[array4.Length - 1] = array4[2];
			PAKJJPFFOKK = new Vector3[array4.Length];
			Array.Copy(array4, PAKJJPFFOKK, array4.Length);
		}
		LJOKKHADJFE = new ADJFKHAGFFE(PAKJJPFFOKK);
		if (PFKJDOFIELG.Contains("speed"))
		{
			float num2 = FHOICBFEHEM(PAKJJPFFOKK);
			time = num2 / (float)PFKJDOFIELG.get_Item((object)"speed");
		}
	}

	private float GLGAKADIAME(float CONEILLICCH, float JCECOLIPJCB, float IMBDBDFDNLH)
	{
		IMBDBDFDNLH /= 0.5f;
		JCECOLIPJCB -= CONEILLICCH;
		if (IMBDBDFDNLH < 1f)
		{
			return JCECOLIPJCB * 0.5f * IMBDBDFDNLH * IMBDBDFDNLH + CONEILLICCH;
		}
		IMBDBDFDNLH--;
		return (0f - JCECOLIPJCB) * 0.5f * (IMBDBDFDNLH * (IMBDBDFDNLH - 2f) - 1f) + CONEILLICCH;
	}

	private float NFLGGECHNOJ(float CONEILLICCH, float JCECOLIPJCB, float IMBDBDFDNLH)
	{
		float num = 1.70158f;
		JCECOLIPJCB -= CONEILLICCH;
		IMBDBDFDNLH /= 0.5f;
		if (IMBDBDFDNLH < 1f)
		{
			num *= 1.525f;
			return JCECOLIPJCB * 0.5f * (IMBDBDFDNLH * IMBDBDFDNLH * ((num + 1f) * IMBDBDFDNLH - num)) + CONEILLICCH;
		}
		IMBDBDFDNLH -= 2f;
		num *= 1.525f;
		return JCECOLIPJCB * 0.5f * (IMBDBDFDNLH * IMBDBDFDNLH * ((num + 1f) * IMBDBDFDNLH + num) + 2f) + CONEILLICCH;
	}

	private float NNEBJLGPGOM(float CONEILLICCH, float JCECOLIPJCB, float IMBDBDFDNLH)
	{
		float num = 0f;
		float num2 = 360f;
		float num3 = Mathf.Abs((num2 - num) * 0.5f);
		float num4 = 0f;
		float num5 = 0f;
		if (JCECOLIPJCB - CONEILLICCH < 0f - num3)
		{
			num5 = (num2 - CONEILLICCH + JCECOLIPJCB) * IMBDBDFDNLH;
			return CONEILLICCH + num5;
		}
		if (JCECOLIPJCB - CONEILLICCH > num3)
		{
			num5 = (0f - (num2 - JCECOLIPJCB + CONEILLICCH)) * IMBDBDFDNLH;
			return CONEILLICCH + num5;
		}
		return CONEILLICCH + (JCECOLIPJCB - CONEILLICCH) * IMBDBDFDNLH;
	}

	public static void CFLOCANHBAK(GameObject IEELGIJIDAL, string LOFOELMBDBM, bool DCPJPFOCPKL)
	{
		Component[] components = IEELGIJIDAL.GetComponents<iTween>();
		components = components;
		for (int i = 0; i < components.Length; i++)
		{
			iTween iTween2 = (iTween)components[i];
			if (iTween2._name == LOFOELMBDBM)
			{
				iTween2.FKBEHNIDJED();
			}
		}
		if (!DCPJPFOCPKL)
		{
			return;
		}
		foreach (Transform item in IEELGIJIDAL.transform)
		{
			CFLOCANHBAK(item.gameObject, LOFOELMBDBM, DCPJPFOCPKL: true);
		}
	}

	private float MDCECLFFOMC(float CONEILLICCH, float JCECOLIPJCB, float IMBDBDFDNLH)
	{
		IMBDBDFDNLH /= 0.5f;
		JCECOLIPJCB -= CONEILLICCH;
		if (IMBDBDFDNLH < 1f)
		{
			return JCECOLIPJCB * 0.5f * Mathf.Pow(2f, 10f * (IMBDBDFDNLH - 1f)) + CONEILLICCH;
		}
		IMBDBDFDNLH--;
		return JCECOLIPJCB * 0.5f * (0f - Mathf.Pow(2f, -10f * IMBDBDFDNLH) + 2f) + CONEILLICCH;
	}

	private void IMKGJJPEEGE()
	{
		KODPKLHJJEP = NHAHNKEHENN.eulerAngles;
		PAKJJPFFOKK[2].x = IBCPGDGGKBE(PAKJJPFFOKK[0].x, PAKJJPFFOKK[1].x, NBLBGOJDHKI);
		PAKJJPFFOKK[2].y = IBCPGDGGKBE(PAKJJPFFOKK[0].y, PAKJJPFFOKK[1].y, NBLBGOJDHKI);
		PAKJJPFFOKK[2].z = IBCPGDGGKBE(PAKJJPFFOKK[0].z, PAKJJPFFOKK[1].z, NBLBGOJDHKI);
		if (PBGFMCGGHEL)
		{
			NHAHNKEHENN.localRotation = Quaternion.Euler(PAKJJPFFOKK[2]);
		}
		else
		{
			NHAHNKEHENN.rotation = Quaternion.Euler(PAKJJPFFOKK[2]);
		}
		if (NBLBGOJDHKI == 1f)
		{
			if (PBGFMCGGHEL)
			{
				NHAHNKEHENN.localRotation = Quaternion.Euler(PAKJJPFFOKK[1]);
			}
			else
			{
				NHAHNKEHENN.rotation = Quaternion.Euler(PAKJJPFFOKK[1]);
			}
		}
		BDBKKPEDNBH = NHAHNKEHENN.eulerAngles;
		if (NIMPDDBINPK)
		{
			NHAHNKEHENN.eulerAngles = KODPKLHJJEP;
			GetComponent<Rigidbody>().MoveRotation(Quaternion.Euler(BDBKKPEDNBH));
		}
	}

	private void EIGFIOBAPJC()
	{
		PAKJJPFFOKK[2].x = IBCPGDGGKBE(PAKJJPFFOKK[0].x, PAKJJPFFOKK[1].x, NBLBGOJDHKI);
		PAKJJPFFOKK[2].y = IBCPGDGGKBE(PAKJJPFFOKK[0].y, PAKJJPFFOKK[1].y, NBLBGOJDHKI);
		PAKJJPFFOKK[2].z = IBCPGDGGKBE(PAKJJPFFOKK[0].z, PAKJJPFFOKK[1].z, NBLBGOJDHKI);
		if (PBGFMCGGHEL)
		{
			NHAHNKEHENN.localRotation = Quaternion.Euler(PAKJJPFFOKK[2]);
		}
		else
		{
			NHAHNKEHENN.rotation = Quaternion.Euler(PAKJJPFFOKK[2]);
		}
	}

	public static void OFCHJEBIIKP(GameObject IEELGIJIDAL, string PAPJDGEPNMB)
	{
		Component[] components = IEELGIJIDAL.GetComponents<iTween>();
		components = components;
		for (int i = 0; i < components.Length; i++)
		{
			iTween iTween2 = (iTween)components[i];
			if ((iTween2.type + iTween2.method).Substring(0, PAPJDGEPNMB.Length).ToLower() == PAPJDGEPNMB.ToLower())
			{
				iTween2.FKBEHNIDJED();
			}
		}
	}

	public static void PDCGPDCIKPM(Vector3[] LJOKKHADJFE, Color DEMILDDLMBN)
	{
		if (LJOKKHADJFE.Length != 0)
		{
			JDJLGEJOMEB(LJOKKHADJFE, DEMILDDLMBN, "handles");
		}
	}

	public static void EDBBHPPECCD(Vector3[] LJOKKHADJFE)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error near IL_0003: Invalid metadata token*/;
	}
}
