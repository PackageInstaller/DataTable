using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cinemachine;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace SceneProfiler;

public class AutoSceneAnalyzer : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class PBDANMAILMC : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AutoSceneAnalyzer _003C_003E4__this;

		unsafe object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0xE2*/;
			}
		}

		unsafe object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0xE2*/;
			}
		}

		[DebuggerHidden]
		public PBDANMAILMC(int _003C_003E1__state)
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
			AutoSceneAnalyzer autoSceneAnalyzer = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = new WaitForSeconds(10f);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				autoSceneAnalyzer.OIOCGKNJBOG();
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
	private sealed class PONHLBFFJNM : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AutoSceneAnalyzer _003C_003E4__this;

		private float _003Ctimer_003E5__2;

		private Vector3 _003CcenterPoint_003E5__3;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = /*Error near IL_0003: Stack underflow*/* /*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0xE2*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = /*Error near IL_0003: Stack underflow*/* /*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0xE2*/;
			}
		}

		[DebuggerHidden]
		public PONHLBFFJNM(int _003C_003E1__state)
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
			AutoSceneAnalyzer autoSceneAnalyzer = _003C_003E4__this;
			string[] array;
			float x;
			float y;
			float z;
			float w;
			Vector4 vector;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				Singleton<KCKFAOPPOGK>.Instance.EHDPOBBHDML(-100f);
				autoSceneAnalyzer.HMLKGIHMNHP = autoSceneAnalyzer.KPADMDOFCMJ.transform.position;
				autoSceneAnalyzer.KJDEKKCEFFF = autoSceneAnalyzer.KPADMDOFCMJ.transform.eulerAngles;
				_003Ctimer_003E5__2 = 0f;
				goto IL_009e;
			case 1:
				_003C_003E1__state = -1;
				goto IL_009e;
			case 2:
				_003C_003E1__state = -1;
				goto IL_02e9;
			case 3:
				{
					_003C_003E1__state = -1;
					break;
				}
				IL_009e:
				if (_003Ctimer_003E5__2 < 5f)
				{
					_003Ctimer_003E5__2 += Time.deltaTime;
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				UnityEngine.Debug.Log("---Start Scene Analysis---");
				UnityEngine.Debug.Log("Current Analyzing Scene: " + autoSceneAnalyzer.HCAAMLNOKJA.BJHIGAPDGBP + " " + JPKBLHJDOAI.MEKONCAOKFG(autoSceneAnalyzer.HCAAMLNOKJA.MOLMKCBPIAH) + " " + autoSceneAnalyzer.HCAAMLNOKJA.DMMMCJNEBOB);
				array = autoSceneAnalyzer.HCAAMLNOKJA.ELCJMHEJFIJ.Split(',');
				x = float.Parse(array[0]);
				y = float.Parse(array[1]);
				z = float.Parse(array[2]);
				w = float.Parse(array[3]);
				vector = new Vector4(x, y, z, w);
				_003CcenterPoint_003E5__3 = new Vector3((vector.y + vector.x) / 2f, autoSceneAnalyzer.HMLKGIHMNHP.y / 2f, (vector.w + vector.z) / 2f);
				autoSceneAnalyzer.JOINKKKHMJA(DOPNDNCHIAB: false);
				autoSceneAnalyzer.KPADMDOFCMJ.transform.position = autoSceneAnalyzer.HMLKGIHMNHP;
				autoSceneAnalyzer.KPADMDOFCMJ.transform.eulerAngles = autoSceneAnalyzer.KJDEKKCEFFF;
				goto IL_02e9;
				IL_02e9:
				if (_003Ctimer_003E5__2 * 60f < 1440f)
				{
					_003Ctimer_003E5__2 += Time.deltaTime;
					float t = _003Ctimer_003E5__2 * 60f / 4f / 360f;
					Vector3 localEulerAngles = autoSceneAnalyzer.KPADMDOFCMJ.transform.localEulerAngles;
					Vector3 position = autoSceneAnalyzer.KPADMDOFCMJ.transform.position;
					autoSceneAnalyzer.KPADMDOFCMJ.transform.eulerAngles = new Vector3(Mathf.Lerp(autoSceneAnalyzer.KJDEKKCEFFF.x, 0f, t), localEulerAngles.y, localEulerAngles.z);
					autoSceneAnalyzer.KPADMDOFCMJ.transform.position = new Vector3(position.x, Mathf.Lerp(autoSceneAnalyzer.HMLKGIHMNHP.y, autoSceneAnalyzer.HMLKGIHMNHP.y / 2f, t), position.z);
					autoSceneAnalyzer.KPADMDOFCMJ.transform.RotateAround(_003CcenterPoint_003E5__3, Vector3.up, 60f * Time.deltaTime);
					_003C_003E2__current = null;
					_003C_003E1__state = 2;
					return true;
				}
				UnityEngine.Debug.Log("Profiling Over");
				autoSceneAnalyzer.HKILCHFOJNL = 0f;
				autoSceneAnalyzer.AFLAIJDEMMD = Vector3.zero;
				autoSceneAnalyzer.BLAKLEPCMPD = Vector3.zero;
				autoSceneAnalyzer.JOINKKKHMJA(DOPNDNCHIAB: true);
				_003Ctimer_003E5__2 = 0f;
				break;
			}
			if (_003Ctimer_003E5__2 * 60f < 720f)
			{
				_003Ctimer_003E5__2 += Time.deltaTime;
				float t2 = _003Ctimer_003E5__2 * 60f / 2f / 360f;
				Vector3 localEulerAngles2 = autoSceneAnalyzer.KPADMDOFCMJ.transform.localEulerAngles;
				Vector3 position2 = autoSceneAnalyzer.KPADMDOFCMJ.transform.position;
				autoSceneAnalyzer.KPADMDOFCMJ.transform.eulerAngles = new Vector3(Mathf.Lerp(autoSceneAnalyzer.KJDEKKCEFFF.x, 0f, t2), localEulerAngles2.y, localEulerAngles2.z);
				autoSceneAnalyzer.KPADMDOFCMJ.transform.position = new Vector3(position2.x, Mathf.Lerp(autoSceneAnalyzer.HMLKGIHMNHP.y, autoSceneAnalyzer.HMLKGIHMNHP.y / 2f, t2), position2.z);
				autoSceneAnalyzer.KPADMDOFCMJ.transform.RotateAround(_003CcenterPoint_003E5__3, Vector3.up, 60f * Time.deltaTime);
				if (autoSceneAnalyzer.HKILCHFOJNL < autoSceneAnalyzer.BGPKNJFHMHP)
				{
					autoSceneAnalyzer.HKILCHFOJNL = autoSceneAnalyzer.BGPKNJFHMHP;
					autoSceneAnalyzer.AFLAIJDEMMD = position2;
					autoSceneAnalyzer.BLAKLEPCMPD = localEulerAngles2;
				}
				_003C_003E2__current = null;
				_003C_003E1__state = 3;
				return true;
			}
			autoSceneAnalyzer.JOINKKKHMJA(DOPNDNCHIAB: false);
			UnityEngine.Debug.Log("Overdraw Over" + autoSceneAnalyzer.HKILCHFOJNL + ";" + autoSceneAnalyzer.MBJKOOLKKMC(autoSceneAnalyzer.AFLAIJDEMMD) + ";" + autoSceneAnalyzer.MBJKOOLKKMC(autoSceneAnalyzer.BLAKLEPCMPD));
			autoSceneAnalyzer.CPADFGFHIOD();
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
	private sealed class BICCILHIDEO : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AutoSceneAnalyzer _003C_003E4__this;

		private int _003Ci_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = /*Error near IL_0003: Stack underflow*/& /*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0xE2*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = /*Error near IL_0003: Stack underflow*/& /*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0xE2*/;
			}
		}

		[DebuggerHidden]
		public BICCILHIDEO(int _003C_003E1__state)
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
			AutoSceneAnalyzer autoSceneAnalyzer = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003Ci_003E5__2 = 0;
				break;
			case 1:
				_003C_003E1__state = -1;
				_003Ci_003E5__2++;
				break;
			}
			if (_003Ci_003E5__2 < autoSceneAnalyzer.JECJFAHIGGC.Count)
			{
				uint num2 = autoSceneAnalyzer.JECJFAHIGGC.get_Item(_003Ci_003E5__2).AKLDKDNDKIP;
				HNOIJIAPLAD hNOIJIAPLAD = (autoSceneAnalyzer.HCAAMLNOKJA = HOMJKCMHFCE.AFEFBLCNOHI(num2));
				new OJKLJBHFLLF(num2);
				autoSceneAnalyzer.MOILBKIELBB = hNOIJIAPLAD.EMGFJFNMNGB;
				_003C_003E2__current = new WaitForSeconds(80f);
				_003C_003E1__state = 1;
				return true;
			}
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

	private bool IHAOJPKGKND;

	private bool PMOEIMBNIDA;

	private Camera KPADMDOFCMJ;

	private Camera EACOILHKGIO;

	private bool JGCKHCAGDCC;

	private Vector3 HMLKGIHMNHP;

	private Vector3 KJDEKKCEFFF;

	private string MOILBKIELBB;

	private List<CNIHEGJDDHA> JECJFAHIGGC = new List<CNIHEGJDDHA>();

	private HNOIJIAPLAD HCAAMLNOKJA;

	private List<GameObject> IEJBJJIJHHH = new List<GameObject>();

	private bool OMEEKBGCANI;

	private EAEEMGOIGOJ FEOLGKOPMPP;

	private float BGPKNJFHMHP;

	private GUIStyle ENNLFPEPABA = new GUIStyle();

	private float HKILCHFOJNL;

	private Vector3 AFLAIJDEMMD;

	private Vector3 BLAKLEPCMPD;

	private const int JNIEEKJACHG = 1920;

	private const int GCDEPJDHCPB = 1080;

	private const float AOLHGMMOFAL = 45f;

	private const float OGLDFCNEIKE = 60f;

	private const float KLMBHALCGKM = 5f;

	private const int AKPGGCADIPO = 4;

	private const int NBGKAJABMED = 2;

	private const float DPILKFKKBNO = 10f;

	private const float EIDBOMNKKAI = 80f;

	public const string START_ANALYSIS = "---Start Scene Analysis---";

	public const string ANALYZING_SCENE_NAME = "Current Analyzing Scene: ";

	public const string PROFILING_OVER = "Profiling Over";

	public const string OVERDRAW_OVER = "Overdraw Over";

	public const string END_ANALYSIS = "---End Scene Analysis---";

	public const string OUTPUT_PROFILER_LOG = "---Generate Profiler Log---";

	public const string CLEAR_PROFILER_DATA = "---Clear Profiler Data---";

	[IteratorStateMachine(typeof(PBDANMAILMC))]
	private IEnumerator EEDKPGOAHOC()
	{
		//yield-return decompiler failed: Could not find currentField
		return new PBDANMAILMC(0)
		{
			_003C_003E4__this = this
		};
	}

	private void LLCFANKGCNH()
	{
		UnityEngine.Debug.Log("---Clear Profiler Data---");
	}

	private void INFLLHBPEHE()
	{
		if (KPADMDOFCMJ == null)
		{
			KPADMDOFCMJ = Camera.main;
		}
		if (EACOILHKGIO == null)
		{
			EACOILHKGIO = Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA;
		}
	}

	private void Start()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1026u, CKFNHCLHGPO);
	}

	private void JJBLFEBIPFO()
	{
		JECJFAHIGGC.Clear();
		foreach (AAINJJBBNDM item in HOMJKCMHFCE.HDKMJEACGKO())
		{
			List<CNIHEGJDDHA> collection = HOMJKCMHFCE.DDIKJJEAFPH(item.IHCHOJFOAAJ);
			JECJFAHIGGC.AddRange(collection);
		}
		StartCoroutine(FNMHKNAJIKG());
	}

	private void OnGUI()
	{
	}

	private void ADFLJLNCCCF()
	{
	}

	[IteratorStateMachine(typeof(BICCILHIDEO))]
	private IEnumerator FNMHKNAJIKG()
	{
		//yield-return decompiler failed: Could not find currentField
		return new BICCILHIDEO(0)
		{
			_003C_003E4__this = this
		};
	}

	private string MBJKOOLKKMC(Vector3 OMFJJHKHKNC)
	{
		return OMFJJHKHKNC.x + "," + OMFJJHKHKNC.y + "," + OMFJJHKHKNC.z;
	}

	private void CKFNHCLHGPO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if ((string)DKMPBDOFJNA.PGLIFEADPLM == MOILBKIELBB + KAOFLFGGEPF.CJFACLOEAON() + ".unity")
		{
			StartCoroutine(EEDKPGOAHOC());
		}
	}

	private void CPADFGFHIOD()
	{
		UnityEngine.Debug.Log("---End Scene Analysis---");
		if (EACOILHKGIO != null)
		{
			EACOILHKGIO.enabled = JGCKHCAGDCC;
		}
		if (KPADMDOFCMJ != null)
		{
			CinemachineBrain component = KPADMDOFCMJ.GetComponent<CinemachineBrain>();
			if (component != null)
			{
				component.enabled = true;
			}
			KPADMDOFCMJ.transform.position = HMLKGIHMNHP;
			KPADMDOFCMJ.transform.eulerAngles = KJDEKKCEFFF;
		}
		if (IEJBJJIJHHH.Count > 0)
		{
			foreach (GameObject item in IEJBJJIJHHH)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item);
			}
			IEJBJJIJHHH.Clear();
		}
		IHAOJPKGKND = false;
		HCAAMLNOKJA = null;
		if (PMOEIMBNIDA)
		{
			if (JECJFAHIGGC.Count == 0)
			{
				PMEBMOHEEOF();
			}
		}
		else
		{
			PMEBMOHEEOF();
		}
	}

	[IteratorStateMachine(typeof(PONHLBFFJNM))]
	private IEnumerator OCLAKJGNIME()
	{
		//yield-return decompiler failed: Could not find currentField
		return new PONHLBFFJNM(0)
		{
			_003C_003E4__this = this
		};
	}

	private void LateUpdate()
	{
		if (OMEEKBGCANI && FEOLGKOPMPP != null)
		{
			BGPKNJFHMHP = FEOLGKOPMPP.FFJAPMOKCHA();
		}
	}

	private void PMEBMOHEEOF()
	{
		JECJFAHIGGC.Clear();
		UnityEngine.Debug.Log("---Generate Profiler Log---");
	}

	private void JOINKKKHMJA(bool DOPNDNCHIAB)
	{
		if (OMEEKBGCANI == DOPNDNCHIAB)
		{
			return;
		}
		INFLLHBPEHE();
		if (KPADMDOFCMJ == null)
		{
			UnityEngine.Debug.LogError("检测失败，未找到场景主相机！");
			return;
		}
		OMEEKBGCANI = DOPNDNCHIAB;
		UniversalAdditionalCameraData universalAdditionalCameraData = KPADMDOFCMJ.GetUniversalAdditionalCameraData();
		if (OMEEKBGCANI)
		{
			universalAdditionalCameraData.SetRenderer(4);
			FEOLGKOPMPP = universalAdditionalCameraData.scriptableRenderer as EAEEMGOIGOJ;
			if (FEOLGKOPMPP != null)
			{
				BGPKNJFHMHP = FEOLGKOPMPP.FFJAPMOKCHA();
			}
		}
		else
		{
			FEOLGKOPMPP = null;
			universalAdditionalCameraData.SetRenderer(0);
		}
	}

	private void OnDestroy()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1026u, CKFNHCLHGPO);
	}

	private void OIOCGKNJBOG()
	{
		if (HCAAMLNOKJA == null)
		{
			if (!(Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is NPJHBDMNFLC))
			{
				UnityEngine.Debug.LogError("检测失败，无法获取当前关卡数据");
				return;
			}
			if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is NPJHBDMNFLC nPJHBDMNFLC)
			{
				HCAAMLNOKJA = nPJHBDMNFLC.PLIAKPIMEOB;
			}
		}
		INFLLHBPEHE();
		if (KPADMDOFCMJ == null)
		{
			UnityEngine.Debug.LogError("检测失败，未找到场景主相机！");
			return;
		}
		CinemachineBrain component = KPADMDOFCMJ.GetComponent<CinemachineBrain>();
		if (component != null)
		{
			component.enabled = false;
		}
		JGCKHCAGDCC = false;
		if (EACOILHKGIO != null)
		{
			JGCKHCAGDCC = EACOILHKGIO.enabled;
			EACOILHKGIO.enabled = false;
		}
		IHAOJPKGKND = true;
		HBNAENDIDKG hBNAENDIDKG = HOMJKCMHFCE.NMLFEMACNPN(1004L);
		int num = 0;
		if (hBNAENDIDKG != null)
		{
			PJMCJFAEDFP pJMCJFAEDFP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.KEAOCKHLLPJ();
			foreach (LMCGCNEBIEH item in pJMCJFAEDFP.EHHKJHOGEEC)
			{
				GameObject gameObject = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FLIJFAFOMKP(new OHMJJOBIMHE(hBNAENDIDKG, 0u, new HGMCBKNLAEM(50004u)));
				num++;
				HHJMIOFNAOC hHJMIOFNAOC = HOMJKCMHFCE.JPIBJONFMDH(HCAAMLNOKJA.DABMILPHGHA);
				if (gameObject == null || num > hHJMIOFNAOC.BMHPKCIODBM)
				{
					break;
				}
				LODCustomGroup lODCustomGroup = gameObject.GetComponent<LODCustomGroup>();
				if (lODCustomGroup == null)
				{
					lODCustomGroup = gameObject.AddComponent<LODCustomGroup>();
				}
				lODCustomGroup.MLMEEEDKBPA();
				lODCustomGroup.FMIGCLBEFLP(1, BOGLNCMNGGG: false);
				lODCustomGroup.FOILKELLMPC(1);
				NCNLJOAEJGK nCNLJOAEJGK = pJMCJFAEDFP.EFNOKNLJFLE((uint)item.OGCDMPENHOI);
				gameObject.transform.position = new Vector3(nCNLJOAEJGK.DNDDFBCEICN.x, 0.05f, nCNLJOAEJGK.DNDDFBCEICN.z);
				IEJBJJIJHHH.Add(gameObject);
			}
		}
		StartCoroutine(OCLAKJGNIME());
	}
}
