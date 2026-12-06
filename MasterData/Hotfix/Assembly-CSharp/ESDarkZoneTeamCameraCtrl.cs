using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cinemachine;
using CommonFrameWork;
using DG.Tweening;
using Google.Protobuf.Collections;
using LogEngine;
using RootMotion.FinalIK;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Events;

public class ESDarkZoneTeamCameraCtrl : MonoBehaviour
{
	private enum KFJOOIOFEIC
	{
		None,
		Preparing,
		Intermediate,
		Final
	}

	public class DEMDECMHONJ : UnityEvent<CinemachineVirtualCameraBase>
	{
	}

	[CompilerGenerated]
	private sealed class AIMLLIOCGBN : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ESDarkZoneTeamCameraCtrl _003C_003E4__this;

		public CinemachineVirtualCameraBase destinationCamera;

		public int revision;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				return (object)/*OpCode not supported: Nop*/;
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
				return (object)/*OpCode not supported: Nop*/;
			}
		}

		[DebuggerHidden]
		public AIMLLIOCGBN(int _003C_003E1__state)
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
			ESDarkZoneTeamCameraCtrl eSDarkZoneTeamCameraCtrl = _003C_003E4__this;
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
				break;
			case 2:
				_003C_003E1__state = -1;
				break;
			}
			if (revision == eSDarkZoneTeamCameraCtrl.CCDHOFKKCCF && eSDarkZoneTeamCameraCtrl.GFDNBPBACHK == destinationCamera)
			{
				if (eSDarkZoneTeamCameraCtrl.PBEJFEMAHBK == null)
				{
					return false;
				}
				if (eSDarkZoneTeamCameraCtrl.BNDMHHFPGIJ == KFJOOIOFEIC.Final && eSDarkZoneTeamCameraCtrl.HMLCKNFDNFE == null && !eSDarkZoneTeamCameraCtrl.PBEJFEMAHBK.IsBlending && eSDarkZoneTeamCameraCtrl.PBEJFEMAHBK.ActiveVirtualCamera == destinationCamera)
				{
					eSDarkZoneTeamCameraCtrl.HBOIDBHJEGD(destinationCamera, revision);
					return false;
				}
				_003C_003E2__current = null;
				_003C_003E1__state = 2;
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

	[CompilerGenerated]
	private sealed class NINHELCCGND : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public int revision;

		public ESDarkZoneTeamCameraCtrl _003C_003E4__this;

		public CinemachineVirtualCameraBase destinationCamera;

		public CinemachineVirtualCamera transitionCamera;

		public CinemachineVirtualCameraBase arrivalCamera;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xC1*/;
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
				/*Error near IL_0002: Unknown opcode: 0xC1*/;
			}
		}

		[DebuggerHidden]
		public NINHELCCGND(int _003C_003E1__state)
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
			ESDarkZoneTeamCameraCtrl eSDarkZoneTeamCameraCtrl = _003C_003E4__this;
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
				goto IL_0061;
			case 2:
				_003C_003E1__state = -1;
				goto IL_0061;
			case 3:
				_003C_003E1__state = -1;
				break;
			case 4:
				{
					_003C_003E1__state = -1;
					break;
				}
				IL_0061:
				if (revision == eSDarkZoneTeamCameraCtrl.HBMCIGBLIGH && eSDarkZoneTeamCameraCtrl.PBEJFEMAHBK != null && eSDarkZoneTeamCameraCtrl.GFDNBPBACHK == destinationCamera && eSDarkZoneTeamCameraCtrl.BNDMHHFPGIJ == KFJOOIOFEIC.Intermediate && (eSDarkZoneTeamCameraCtrl.PBEJFEMAHBK.IsBlending || eSDarkZoneTeamCameraCtrl.PBEJFEMAHBK.ActiveVirtualCamera != transitionCamera))
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 2;
					return true;
				}
				if (revision != eSDarkZoneTeamCameraCtrl.HBMCIGBLIGH || eSDarkZoneTeamCameraCtrl.PBEJFEMAHBK == null || eSDarkZoneTeamCameraCtrl.GFDNBPBACHK != destinationCamera || eSDarkZoneTeamCameraCtrl.BNDMHHFPGIJ != KFJOOIOFEIC.Intermediate)
				{
					return false;
				}
				eSDarkZoneTeamCameraCtrl.FFDIGLIHIFH = 2;
				eSDarkZoneTeamCameraCtrl.BNDMHHFPGIJ = KFJOOIOFEIC.Final;
				eSDarkZoneTeamCameraCtrl.ILFMACAPPKP(eSDarkZoneTeamCameraCtrl.IHCKOOGFKKP, CENHCMODNEM: false);
				eSDarkZoneTeamCameraCtrl.CAKCDOEMBJN(arrivalCamera);
				if (arrivalCamera == destinationCamera)
				{
					eSDarkZoneTeamCameraCtrl.MPHIEDKNBJL = null;
					return false;
				}
				_003C_003E2__current = null;
				_003C_003E1__state = 3;
				return true;
			}
			if (revision == eSDarkZoneTeamCameraCtrl.HBMCIGBLIGH && eSDarkZoneTeamCameraCtrl.PBEJFEMAHBK != null && eSDarkZoneTeamCameraCtrl.GFDNBPBACHK == destinationCamera && eSDarkZoneTeamCameraCtrl.BNDMHHFPGIJ == KFJOOIOFEIC.Final && (eSDarkZoneTeamCameraCtrl.PBEJFEMAHBK.IsBlending || eSDarkZoneTeamCameraCtrl.PBEJFEMAHBK.ActiveVirtualCamera != arrivalCamera))
			{
				_003C_003E2__current = null;
				_003C_003E1__state = 4;
				return true;
			}
			if (revision != eSDarkZoneTeamCameraCtrl.HBMCIGBLIGH || eSDarkZoneTeamCameraCtrl.PBEJFEMAHBK == null || eSDarkZoneTeamCameraCtrl.GFDNBPBACHK != destinationCamera || eSDarkZoneTeamCameraCtrl.BNDMHHFPGIJ != KFJOOIOFEIC.Final)
			{
				return false;
			}
			eSDarkZoneTeamCameraCtrl.FFDIGLIHIFH = 3;
			eSDarkZoneTeamCameraCtrl.APBNIPFFHMH(0f, HKMNAAHGGBM: false);
			eSDarkZoneTeamCameraCtrl.MPHIEDKNBJL = null;
			eSDarkZoneTeamCameraCtrl.CAKCDOEMBJN(destinationCamera);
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
	private sealed class JDPALFPGIKM : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public int revision;

		public ESDarkZoneTeamCameraCtrl _003C_003E4__this;

		public CinemachineVirtualCamera snapshotCamera;

		public uint gunId;

		public FDHHFHFDMNC type;

		public bool useTableOffset;

		public bool useCloseUpTransitionCamera;

		public float transitionTime;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xC8*/;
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
				/*Error near IL_0002: Unknown opcode: 0xC8*/;
			}
		}

		[DebuggerHidden]
		public JDPALFPGIKM(int _003C_003E1__state)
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
			ESDarkZoneTeamCameraCtrl eSDarkZoneTeamCameraCtrl = _003C_003E4__this;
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
				break;
			case 2:
				_003C_003E1__state = -1;
				break;
			}
			if (revision == eSDarkZoneTeamCameraCtrl.EDFAOKJCFOL && eSDarkZoneTeamCameraCtrl.PBEJFEMAHBK != null && (eSDarkZoneTeamCameraCtrl.PBEJFEMAHBK.IsBlending || eSDarkZoneTeamCameraCtrl.PBEJFEMAHBK.ActiveVirtualCamera != snapshotCamera))
			{
				_003C_003E2__current = null;
				_003C_003E1__state = 2;
				return true;
			}
			if (revision != eSDarkZoneTeamCameraCtrl.EDFAOKJCFOL || eSDarkZoneTeamCameraCtrl.PBEJFEMAHBK == null)
			{
				return false;
			}
			if (!eSDarkZoneTeamCameraCtrl.KDDHCBNOPEK(gunId, type, useTableOffset, out var NKAHKKJICGA))
			{
				eSDarkZoneTeamCameraCtrl.HADPFJMNABF(CFCEAJCCJPF: true);
				eSDarkZoneTeamCameraCtrl.HMLCKNFDNFE = null;
				return false;
			}
			if (eSDarkZoneTeamCameraCtrl.GFDNBPBACHK != NKAHKKJICGA)
			{
				eSDarkZoneTeamCameraCtrl.HADPFJMNABF(CFCEAJCCJPF: false);
				eSDarkZoneTeamCameraCtrl.JDHOGGNIPLG(NKAHKKJICGA, KFJOOIOFEIC.Preparing);
			}
			eSDarkZoneTeamCameraCtrl.HMLCKNFDNFE = null;
			if (useCloseUpTransitionCamera && eSDarkZoneTeamCameraCtrl.OLBLFNKENGE(NKAHKKJICGA, transitionTime))
			{
				return false;
			}
			eSDarkZoneTeamCameraCtrl.BNDMHHFPGIJ = KFJOOIOFEIC.Final;
			eSDarkZoneTeamCameraCtrl.APBNIPFFHMH(transitionTime, useCloseUpTransitionCamera);
			eSDarkZoneTeamCameraCtrl.CAKCDOEMBJN(NKAHKKJICGA);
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
	private sealed class IPBINNMMEPC
	{
		public bool needLookAt;

		public ESDarkZoneTeamCameraCtrl _003C_003E4__this;

		internal void MNMNHMEEDDF()
		{
			if (_003C_003E4__this.BAENNCJPODH != null && !needLookAt)
			{
				_003C_003E4__this.BAENNCJPODH.enabled = false;
			}
		}

		public IPBINNMMEPC()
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
	private sealed class PICLILPFPFG
	{
		public float to;

		public IPBINNMMEPC CS_0024_003C_003E8__locals1;

		public PICLILPFPFG()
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

		internal float IJGBKEFJMHP()
		{
			if (CS_0024_003C_003E8__locals1._003C_003E4__this.BAENNCJPODH != null)
			{
				return CS_0024_003C_003E8__locals1._003C_003E4__this.BAENNCJPODH.solver.IKPositionWeight;
			}
			return to;
		}
	}

	public CinemachineVirtualCameraBase captainCamera;

	public CinemachineVirtualCameraBase prepareCamera;

	public CinemachineVirtualCameraBase camera1;

	public CinemachineVirtualCameraBase camera2;

	public CinemachineVirtualCameraBase camera3;

	public CinemachineVirtualCameraBase weaponCamera;

	public float lookAtTransitionTime = 0.5f;

	public float cameraTargetDistance = 1.6f;

	private CinemachineVirtualCameraBase[] NJLEOHMFOEM;

	private CinemachineVirtualCameraBase[] IEOACMJIGIG;

	private GameObject[] GLGAHNKKCIM;

	private Tweener MOHENNJJHLB;

	private LookAtIK BAENNCJPODH;

	private GameObject NBJAKDNBEJJ;

	private Camera KPADMDOFCMJ;

	private CinemachineBrain PBEJFEMAHBK;

	private RotationConstraint CIJMHPALJJK;

	private bool HBEMINHNHFF;

	private bool GOPBEBOGIFF;

	private MCKKOICHNAD HNONANFBGFF;

	private CinemachineVirtualCamera[] ONIEJIGMHNE;

	private readonly List<CinemachineVirtualCamera> PFFLAHODBLN = new List<CinemachineVirtualCamera>();

	private readonly List<GameObject> CAKPGCACPLI = new List<GameObject>();

	private Coroutine HMLCKNFDNFE;

	private int EDFAOKJCFOL;

	private readonly List<CinemachineVirtualCamera> EBDMJGJHOMD = new List<CinemachineVirtualCamera>();

	private readonly List<GameObject> HLEABMNDMGA = new List<GameObject>();

	private Coroutine MPHIEDKNBJL;

	private int HBMCIGBLIGH;

	private int FFDIGLIHIFH;

	private CinemachineVirtualCamera FGHKMIJMPGB;

	private CinemachineVirtualCameraBase DEIMHFHBIGI;

	private float IHCKOOGFKKP;

	private bool DMPOKENJAHF;

	private float EJEAJBAGKFG;

	private float HACENJFMPIN;

	private CinemachineVirtualCameraBase GFDNBPBACHK;

	private int CCDHOFKKCCF;

	private KFJOOIOFEIC BNDMHHFPGIJ;

	private readonly bool[] KJPDFFBMDIE = new bool[3];

	private readonly uint[] NJIPEPOMNPF = new uint[3];

	private readonly bool[] MOAAECINOEI = new bool[3];

	private readonly uint[] HEAEDANGPAK = new uint[3];

	private FDHHFHFDMNC KGGKHHPODHL;

	private bool MCDLMLLFKIA;

	private uint GHHFCOINGNB;

	private bool KBGAPIKDAKF;

	private ESTeamCameraSetting PNOPFDOFOJH;

	private CinemachineBlendDefinition LPOPAPFGAEN;

	private const float NCPKIDCFJDD = 0.6f;

	private const float EJGCJMJHBIC = 1f;

	private const float KEODEAFMKDG = 0.5f;

	private const float DBNPGGKHPKK = 0.3f;

	private const int IOJONLNNKEK = 3;

	private const int BMBKAJKKFOP = 3;

	public bool test;

	public uint testGunId;

	public GameObject testCaptainModel;

	public FDHHFHFDMNC testType;

	private uint AJMPJOKEEOM;

	private FDHHFHFDMNC FMCBHFHLAEP;

	public DEMDECMHONJ cameraBlendFinished;

	public RepeatedField<uint> gunList;

	private static ESDarkZoneTeamCameraCtrl HIBKCGELMJI;

	public float colorDuration = 0.3f;

	public Color darkColor = new Color(0.1f, 0.1f, 0.1f);

	private static readonly int JKDHCKNDHDH = Shader.PropertyToID("_FinalTint");

	private List<Material>[] GCHHKDPLKDL = new List<Material>[3];

	private List<Tweener>[] OMDMACHFKNJ;

	private const int EBBDPBLDCAL = 3;

	private HIABMGLFBIG DMABPAPKDIN = new HIABMGLFBIG();

	private GameObject OAAMBPDCALN;

	private GameObject NAIMALGOMOI;

	private uint OGHBHKIIFNJ;

	private UIWeaponModelParameters AKNHAILPENO;

	private bool CNGNOKLDIFA;

	private bool DFNGOBNHEDP;

	private bool KIDFFKOJLLJ;

	private bool IJGIFLELIJF;

	private bool GCMPLFCKAHB;

	private DitherSetting EABPBAALCCE;

	private int CFAJACIMOMK;

	private bool PMMNMKODPPO;

	private WeaponTouchController DEPEBFMNDGA;

	private GameObject JPFDHHIIJDO;

	private const string BMCGGJDBDKC = "ESWeaponPoint";

	private const string JLFNPDDLALE = "lgp_axis";

	private const string GBOMCGAPKLE = "Effect_sum/Other/BarrackFX_weaponskin_switch001";

	private MCKKOICHNAD FHBKHEMEFII => HNONANFBGFF;

	public static ESDarkZoneTeamCameraCtrl IMEHFOJFKKB => HIBKCGELMJI;

	public Camera EKOCDFKIDLJ => KPADMDOFCMJ;

	public CinemachineBrain JHBDGLAFCGC => PBEJFEMAHBK;

	private void FOOADINHBGI()
	{
		DMABPAPKDIN?.FKBEHNIDJED();
		EABPBAALCCE = null;
		NAIMALGOMOI = null;
		AKNHAILPENO = null;
		OGHBHKIIFNJ = 0u;
	}

	private CinemachineVirtualCamera PFKBPIBHIAO()
	{
		CinemachineBlend cinemachineBlend = ((PBEJFEMAHBK == null) ? null : PBEJFEMAHBK.ActiveBlend);
		foreach (CinemachineVirtualCamera item in EBDMJGJHOMD)
		{
			if (!(item == null) && !item.gameObject.activeSelf && (cinemachineBlend == null || !cinemachineBlend.Uses(item)) && (PBEJFEMAHBK == null || !PBEJFEMAHBK.IsLive(item)))
			{
				return item;
			}
		}
		return PHHIMCGDFDN();
	}

	private bool ADIJNCHCGBJ(uint GLMHFKJLMDP, FDHHFHFDMNC PAPJDGEPNMB, bool MMBMHNJLFFH)
	{
		if (!BJGHNPMBEDJ(PAPJDGEPNMB))
		{
			return false;
		}
		int num = (int)(PAPJDGEPNMB - 2);
		if (num < 0 || num >= 3)
		{
			return false;
		}
		bool flag = !KJPDFFBMDIE[num] || NJIPEPOMNPF[num] != GLMHFKJLMDP;
		if (!MMBMHNJLFFH)
		{
			return flag;
		}
		if (!flag && MOAAECINOEI[num])
		{
			return HEAEDANGPAK[num] != GLMHFKJLMDP;
		}
		return true;
	}

	private void Start()
	{
		if (!GOPBEBOGIFF && gunList != null && gunList.Count > 0)
		{
			uint num = gunList[0];
			if (num != 0)
			{
				PKMCADKMLAF(num, FDHHFHFDMNC.Captain, null);
			}
		}
		if (test)
		{
			PKMCADKMLAF(testGunId, testType, testCaptainModel);
		}
	}

	private bool DFPBOHJMDIO(uint GLMHFKJLMDP, int JFDBEBMJNEE, CinemachineVirtualCameraBase NKAHKKJICGA)
	{
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= 3 || NKAHKKJICGA == null)
		{
			return false;
		}
		EAFJJICBECF();
		JLFJILKFCFN(JFDBEBMJNEE, GLMHFKJLMDP);
		if (MOAAECINOEI[JFDBEBMJNEE] && HEAEDANGPAK[JFDBEBMJNEE] == GLMHFKJLMDP)
		{
			return true;
		}
		string text = LKPKEOCIFAI.JAFAGPANAJJ.PJLJNJMGGJL;
		string text2 = LKPKEOCIFAI.JAFAGPANAJJ.OGECBIMGOBM;
		string[] array = text.Split(',');
		Vector3 vector;
		if (array.Length < 3)
		{
			LoggerHelper.Error("pos Length error...");
			vector = Vector3.zero;
		}
		else
		{
			vector = new Vector3(array[0].PEJFEFKAJNC(), array[1].PEJFEFKAJNC(), array[2].PEJFEFKAJNC());
		}
		string[] array2 = text2.Split(',');
		Vector3 vector2;
		if (array2.Length < 3)
		{
			LoggerHelper.Error("pos Length error...");
			vector2 = Vector3.zero;
		}
		else
		{
			vector2 = new Vector3(array2[0].PEJFEFKAJNC(), array2[1].PEJFEFKAJNC(), array2[2].PEJFEFKAJNC());
		}
		Vector3 vector3 = NKAHKKJICGA.State.FinalPosition + vector;
		Vector3 vector4 = NKAHKKJICGA.State.FinalOrientation.eulerAngles + vector2;
		CinemachineVirtualCamera cinemachineVirtualCamera = NKAHKKJICGA as CinemachineVirtualCamera;
		if (cinemachineVirtualCamera == null)
		{
			return false;
		}
		CinemachineVirtualCamera cinemachineVirtualCamera2 = ONIEJIGMHNE[JFDBEBMJNEE];
		cinemachineVirtualCamera2.Follow = null;
		cinemachineVirtualCamera2.LookAt = null;
		cinemachineVirtualCamera2.m_Lens = cinemachineVirtualCamera.m_Lens;
		BMDACKBIMJD(cinemachineVirtualCamera2, vector3, vector4);
		cinemachineVirtualCamera2.PreviousStateIsValid = false;
		cinemachineVirtualCamera2.ForceCameraPosition(vector3, Quaternion.Euler(vector4));
		MOAAECINOEI[JFDBEBMJNEE] = true;
		HEAEDANGPAK[JFDBEBMJNEE] = GLMHFKJLMDP;
		return true;
	}

	public void GCHNGCCDNDI(Action HKAHEKBJCAI, Action ECEEOMFCHKE)
	{
		if (DEPEBFMNDGA == null)
		{
			DEPEBFMNDGA = WeaponTouchController.GMBACJEEACH(gameObject);
		}
		DEPEBFMNDGA.weaponToucherEventBeginCallback = HKAHEKBJCAI;
		DEPEBFMNDGA.weaponToucherEventEndCallback = ECEEOMFCHKE;
	}

	private void GHEDBGFBELJ()
	{
		HBMCIGBLIGH++;
		if (MPHIEDKNBJL != null)
		{
			StopCoroutine(MPHIEDKNBJL);
			MPHIEDKNBJL = null;
		}
		FFDIGLIHIFH = 0;
		FGHKMIJMPGB = null;
		DEIMHFHBIGI = null;
		IHCKOOGFKKP = 0f;
	}

	private void DCDKFACEFCJ()
	{
		GHEDBGFBELJ();
	}

	private void GIBABOBAOHM(GameObject LGOIFCPHGNC, UIWeaponModelParametersData IDFBMBLBLPB, bool HOOEMEJEBBK = true, bool HJLGCBDDHKM = false, bool DMDLDAAANGE = false, bool BDPDMJCOIMM = false, bool MADMKBNOLPB = false)
	{
		if (OAAMBPDCALN == null)
		{
			OAAMBPDCALN = GameObject.Find("ESWeaponPoint");
		}
		if (!(OAAMBPDCALN == null) && !(LGOIFCPHGNC == null))
		{
			if (IDFBMBLBLPB == null)
			{
				IDFBMBLBLPB = new UIWeaponModelParametersData();
			}
			Vector3 vector = Vector3.zero;
			if (MADMKBNOLPB)
			{
				vector = IDFBMBLBLPB.PJNLENMBHDC();
			}
			else if (BDPDMJCOIMM)
			{
				vector = IDFBMBLBLPB.CDPGHHKIIEG();
			}
			else if (DMDLDAAANGE)
			{
				vector = IDFBMBLBLPB.NLHOJGDOIAK();
			}
			else if (HOOEMEJEBBK | HJLGCBDDHKM)
			{
				vector = IDFBMBLBLPB.OFOJMBCCGJA();
			}
			Vector3 modelPosition = IDFBMBLBLPB.modelPosition;
			if (MADMKBNOLPB | BDPDMJCOIMM | DMDLDAAANGE | HOOEMEJEBBK)
			{
				modelPosition += new Vector3(vector.x, vector.y, 0f);
			}
			float num = IDFBMBLBLPB.modelViewRange + vector.z;
			Vector3 localPosition = weaponCamera.transform.localPosition;
			OAAMBPDCALN.transform.localPosition = new Vector3(localPosition.x + modelPosition.x, localPosition.y + modelPosition.y, localPosition.z + num);
			LGOIFCPHGNC.transform.SetParent(OAAMBPDCALN.transform, worldPositionStays: false);
			LGOIFCPHGNC.transform.localScale = Vector3.one;
			Quaternion quaternion = Quaternion.Euler(IDFBMBLBLPB.modelEuler);
			LGOIFCPHGNC.transform.localRotation = quaternion;
			Transform transform = LGOIFCPHGNC.transform.Find("lgp_axis");
			Vector3 localPosition2 = ((transform == null) ? new Vector3(0f, 0f, modelPosition.z) : (-(quaternion * transform.localPosition) + new Vector3(0f, 0f, modelPosition.z)));
			LGOIFCPHGNC.transform.localPosition = localPosition2;
			DEPEBFMNDGA?.CKMKPIIDJEI(OAAMBPDCALN.transform);
		}
	}

	private bool KDDHCBNOPEK(uint GLMHFKJLMDP, FDHHFHFDMNC PAPJDGEPNMB, bool MMBMHNJLFFH, out CinemachineVirtualCameraBase NKAHKKJICGA)
	{
		NKAHKKJICGA = null;
		int num = PKJGLEDPLDM(PAPJDGEPNMB);
		if (num < 0 || num >= NJLEOHMFOEM.Length)
		{
			return false;
		}
		NKAHKKJICGA = NJLEOHMFOEM[num];
		float fieldOfView = 60f;
		switch (PAPJDGEPNMB)
		{
		case FDHHFHFDMNC.Captain:
		{
			LHADPNKPPBN dataById2 = LKPKEOCIFAI.HLLJDFHBBKI.GetDataById(GLMHFKJLMDP);
			if (dataById2 == null)
			{
				return false;
			}
			GDACGAEBKJM dataById3 = LKPKEOCIFAI.CCMJJFGNCMC.GetDataById(dataById2.FDBEKJELOLI, ignoreEmpty: true);
			if (dataById3 == null)
			{
				return false;
			}
			RepeatedField<double> repeatedField3 = dataById3.LBNFHIHCMEJ;
			RepeatedField<double> repeatedField4 = dataById3.GMIGBGDFGIC;
			BMDACKBIMJD(HIBJHKBGELE: new Vector3((float)repeatedField3[0], (float)repeatedField3[1], (float)repeatedField3[2]), NHLPKFFGLCK: new Vector3((float)repeatedField4[0], (float)repeatedField4[1], (float)repeatedField4[2]), NKAHKKJICGA: NKAHKKJICGA);
			fieldOfView = (float)LKPKEOCIFAI.HJEOEEHIBHG.ONAHCNLNMNP;
			break;
		}
		case FDHHFHFDMNC.TeamPanel:
		{
			Vector3 hIBJHKBGELE = NKAHKKJICGA.transform.position;
			Vector3 nHLPKFFGLCK = NKAHKKJICGA.transform.eulerAngles;
			uint num3 = LKPKEOCIFAI.JAFAGPANAJJ.NMNOIKMOOOB;
			GDACGAEBKJM dataById = LKPKEOCIFAI.CCMJJFGNCMC.GetDataById(num3, ignoreEmpty: true);
			if (dataById != null && dataById.GAGCCBFHEKJ.Count >= 3 && dataById.BIEHCENIDAC.Count >= 3)
			{
				RepeatedField<double> repeatedField = dataById.GAGCCBFHEKJ;
				RepeatedField<double> repeatedField2 = dataById.BIEHCENIDAC;
				hIBJHKBGELE = new Vector3((float)repeatedField[0], (float)repeatedField[1], (float)repeatedField[2]);
				nHLPKFFGLCK = new Vector3((float)repeatedField2[0], (float)repeatedField2[1], (float)repeatedField2[2]);
			}
			BMDACKBIMJD(NKAHKKJICGA, hIBJHKBGELE, nHLPKFFGLCK);
			EMIPNJMDOJG();
			fieldOfView = (float)LKPKEOCIFAI.HJEOEEHIBHG.ONAHCNLNMNP;
			break;
		}
		case FDHHFHFDMNC.Position1:
		case FDHHFHFDMNC.Position2:
		case FDHHFHFDMNC.Position3:
		{
			int num2 = (int)(PAPJDGEPNMB - 2);
			if (MMBMHNJLFFH && DFPBOHJMDIO(GLMHFKJLMDP, num2, NKAHKKJICGA))
			{
				NKAHKKJICGA = ONIEJIGMHNE[num2];
			}
			else
			{
				JLFJILKFCFN(num2, GLMHFKJLMDP);
			}
			fieldOfView = (float)LKPKEOCIFAI.HJEOEEHIBHG.EGJJKPNHEKG;
			break;
		}
		}
		CinemachineVirtualCamera cinemachineVirtualCamera = NKAHKKJICGA as CinemachineVirtualCamera;
		if (cinemachineVirtualCamera == null)
		{
			return false;
		}
		cinemachineVirtualCamera.m_Lens.FieldOfView = fieldOfView;
		return true;
	}

	public void AIFJJKOPINP(CCLIEPEBJPB GCJKPDLBMCJ, UIWeaponModelParameters OIPNMIIEPGM, bool HOOEMEJEBBK = true, bool HJLGCBDDHKM = false, bool DMDLDAAANGE = false, bool BDPDMJCOIMM = false, bool MADMKBNOLPB = false)
	{
		if (GCJKPDLBMCJ != null)
		{
			FOOADINHBGI();
			OGHBHKIIFNJ = GCJKPDLBMCJ.CMJCEJMNODO;
			AKNHAILPENO = OIPNMIIEPGM;
			CNGNOKLDIFA = HOOEMEJEBBK;
			DFNGOBNHEDP = HJLGCBDDHKM;
			KIDFFKOJLLJ = DMDLDAAANGE;
			IJGIFLELIJF = BDPDMJCOIMM;
			GCMPLFCKAHB = MADMKBNOLPB;
			DMABPAPKDIN.IBCBOAOGLLO(GCJKPDLBMCJ.CMJCEJMNODO, GCJKPDLBMCJ);
			DMABPAPKDIN.AJOCDGNEOAL = false;
			DMABPAPKDIN.ANLGMLCFKPE = true;
			DMABPAPKDIN.FLALDOKDFIN = true;
			BBPNDDICLAP bBPNDDICLAP = EKKKPNLJHHA.HKLKNDGMIDF(NGPFJAOCAOD.WeaponShow, null, GCJKPDLBMCJ.HGMCBKNLAEM);
			bBPNDDICLAP.IBDCOGICIAG = 0;
			bBPNDDICLAP.IDNEKIDAJPJ = false;
			bBPNDDICLAP.HKKILDNLJLL = true;
			bBPNDDICLAP.MDAJNLKHONK = true;
			UIWeaponModelParametersData iDFBMBLBLPB = ((OIPNMIIEPGM != null) ? OIPNMIIEPGM.data : new UIWeaponModelParametersData());
			KPBDCIIHDEA(bBPNDDICLAP, GCJKPDLBMCJ, iDFBMBLBLPB, HOOEMEJEBBK, HJLGCBDDHKM, DMDLDAAANGE, BDPDMJCOIMM, MADMKBNOLPB);
		}
	}

	private bool OLBLFNKENGE(CinemachineVirtualCameraBase NDOOBPKOGAI, float HJMKCLFPFAO)
	{
		float num = Mathf.Max(0f, HJMKCLFPFAO);
		float num2 = num * 0.3f;
		float num3 = num - num2;
		if (NDOOBPKOGAI == null || num2 <= 0f || num3 <= 0f)
		{
			return false;
		}
		DCDKFACEFCJ();
		if (!MOKLBGINPBH(NDOOBPKOGAI, out var JPBEJAMOGGP))
		{
			return false;
		}
		CinemachineVirtualCameraBase cinemachineVirtualCameraBase = NDOOBPKOGAI;
		if (!NDOOBPKOGAI.State.HasLookAt)
		{
			if (!BPLAMCGBGBE(NDOOBPKOGAI, out var LPOMJAKGMNF))
			{
				return false;
			}
			cinemachineVirtualCameraBase = LPOMJAKGMNF;
		}
		int cGPDPNMJNGG = ++HBMCIGBLIGH;
		FGHKMIJMPGB = JPBEJAMOGGP;
		DEIMHFHBIGI = cinemachineVirtualCameraBase;
		IHCKOOGFKKP = num3;
		FFDIGLIHIFH = 1;
		BNDMHHFPGIJ = KFJOOIOFEIC.Intermediate;
		ILFMACAPPKP(num2, CENHCMODNEM: true);
		CAKCDOEMBJN(JPBEJAMOGGP);
		MPHIEDKNBJL = StartCoroutine(NEMHPODIBLP(cGPDPNMJNGG, JPBEJAMOGGP, cinemachineVirtualCameraBase, NDOOBPKOGAI));
		return true;
	}

	private void HBOIDBHJEGD(CinemachineVirtualCameraBase NDOOBPKOGAI, int CGPDPNMJNGG)
	{
		if (CGPDPNMJNGG == CCDHOFKKCCF && !(GFDNBPBACHK != NDOOBPKOGAI) && BNDMHHFPGIJ == KFJOOIOFEIC.Final)
		{
			GFDNBPBACHK = null;
			BNDMHHFPGIJ = KFJOOIOFEIC.None;
			CCDHOFKKCCF++;
			DMPOKENJAHF = false;
			GHEDBGFBELJ();
			COLIFOEEGJL();
			NLCBLECHEOL(NDOOBPKOGAI);
		}
	}

	private AnimationCurve PCEFMNEPNOD(bool CENHCMODNEM)
	{
		float num = ((!(PNOPFDOFOJH == null)) ? PNOPFDOFOJH.CloseUpTransitionEase : KKGMODEGBLA.InOutSine) switch
		{
			KKGMODEGBLA.InOutQuad => 2f, 
			KKGMODEGBLA.InOutCubic => 3f, 
			_ => (float)Math.PI / 2f, 
		};
		if (!CENHCMODNEM)
		{
			return new AnimationCurve(new Keyframe(0f, 0f, num, num), new Keyframe(1f, 1f, 0f, 0f));
		}
		return new AnimationCurve(new Keyframe(0f, 0f, 0f, 0f), new Keyframe(1f, 1f, num, num));
	}

	private void OnDisable()
	{
		if (HMLCKNFDNFE != null || MPHIEDKNBJL != null || !(GFDNBPBACHK == null))
		{
			NLLENAFMJAG();
			HADPFJMNABF(CFCEAJCCJPF: true);
			DMPOKENJAHF = false;
			if (KDDHCBNOPEK(GHHFCOINGNB, KGGKHHPODHL, KBGAPIKDAKF, out var NKAHKKJICGA))
			{
				APBNIPFFHMH(0f, HKMNAAHGGBM: false);
				CAKCDOEMBJN(NKAHKKJICGA);
				COLIFOEEGJL();
			}
		}
	}

	private void COLIFOEEGJL()
	{
		if (PBEJFEMAHBK != null)
		{
			PBEJFEMAHBK.m_DefaultBlend = LPOPAPFGAEN;
		}
	}

	private static Vector3 CMFAGKPJGKK(string DILHEMLJNIA)
	{
		if (string.IsNullOrEmpty(DILHEMLJNIA))
		{
			return Vector3.zero;
		}
		string[] array = DILHEMLJNIA.Split(',');
		if (array.Length < 3)
		{
			return Vector3.zero;
		}
		if (float.TryParse(array[0], out var result) && float.TryParse(array[1], out var result2) && float.TryParse(array[2], out var result3))
		{
			return new Vector3(result, result2, result3);
		}
		return Vector3.zero;
	}

	private void ILFMACAPPKP(float MKLGCENPBKL, bool CENHCMODNEM)
	{
		if (!(PBEJFEMAHBK == null))
		{
			CinemachineBlendDefinition lPOPAPFGAEN = LPOPAPFGAEN;
			lPOPAPFGAEN.m_Time = Mathf.Max(0f, MKLGCENPBKL);
			lPOPAPFGAEN.m_Style = CinemachineBlendDefinition.Style.Custom;
			lPOPAPFGAEN.m_CustomCurve = PCEFMNEPNOD(CENHCMODNEM);
			PBEJFEMAHBK.m_DefaultBlend = lPOPAPFGAEN;
		}
	}

	private void FHDALPJIJDI(int JFDBEBMJNEE, bool GLMDACDIOOC = false)
	{
		if (IEOACMJIGIG != null && JFDBEBMJNEE >= 0 && JFDBEBMJNEE < IEOACMJIGIG.Length && !(IEOACMJIGIG[JFDBEBMJNEE] == null))
		{
			CinemachineVirtualCameraBase cinemachineVirtualCameraBase = IEOACMJIGIG[JFDBEBMJNEE];
			if (GLMDACDIOOC || !GOPBEBOGIFF || !CinemachineCore.Instance.IsLive(cinemachineVirtualCameraBase))
			{
				cinemachineVirtualCameraBase.PreviousStateIsValid = false;
				cinemachineVirtualCameraBase.InternalUpdateCameraState(Vector3.up, -1f);
			}
		}
	}

	private void MLEBLLDGCNH()
	{
		if (!(KPADMDOFCMJ == null))
		{
			if (!PMMNMKODPPO)
			{
				CFAJACIMOMK = KPADMDOFCMJ.cullingMask;
				PMMNMKODPPO = true;
			}
			KPADMDOFCMJ.cullingMask = 1 << LayerMask.NameToLayer("Friend");
		}
	}

	public void MJLBJEAIBEP(int JFDBEBMJNEE)
	{
		for (int i = 0; i < 3; i++)
		{
			if (i == JFDBEBMJNEE)
			{
				MJHOOKNFGMM(i);
			}
			else
			{
				MJHOOKNFGMM(i, MCHCBNJDIDL: false);
			}
		}
	}

	public void JBIPKAJILCK()
	{
		for (int i = 0; i < 3; i++)
		{
			MJHOOKNFGMM(i);
		}
	}

	private bool BPLAMCGBGBE(CinemachineVirtualCameraBase NDOOBPKOGAI, out CinemachineVirtualCamera LPOMJAKGMNF)
	{
		LPOMJAKGMNF = null;
		if (NDOOBPKOGAI == null)
		{
			return false;
		}
		LPOMJAKGMNF = GKKDKEBCILA();
		int num = PFFLAHODBLN.IndexOf(LPOMJAKGMNF);
		if (LPOMJAKGMNF == null || num < 0 || num >= CAKPGCACPLI.Count)
		{
			LPOMJAKGMNF = null;
			return false;
		}
		CameraState state = NDOOBPKOGAI.State;
		Vector3 finalPosition = state.FinalPosition;
		Quaternion finalOrientation = state.FinalOrientation;
		GameObject gameObject = CAKPGCACPLI.get_Item(num);
		gameObject.transform.position = NMGDCMGFBCH(state, finalPosition, finalOrientation);
		LPOMJAKGMNF.Follow = null;
		LPOMJAKGMNF.LookAt = gameObject.transform;
		CinemachineVirtualCamera cinemachineVirtualCamera = NDOOBPKOGAI as CinemachineVirtualCamera;
		LPOMJAKGMNF.m_Lens = ((cinemachineVirtualCamera == null) ? state.Lens : cinemachineVirtualCamera.m_Lens);
		LPOMJAKGMNF.transform.SetPositionAndRotation(finalPosition, finalOrientation);
		LPOMJAKGMNF.PreviousStateIsValid = false;
		LPOMJAKGMNF.ForceCameraPosition(finalPosition, finalOrientation);
		return true;
	}

	private void BCDPILCBBCE(int JFDBEBMJNEE)
	{
		if (IEOACMJIGIG != null && GLGAHNKKCIM != null && JFDBEBMJNEE >= 0 && JFDBEBMJNEE < IEOACMJIGIG.Length && JFDBEBMJNEE < GLGAHNKKCIM.Length && !(IEOACMJIGIG[JFDBEBMJNEE] == null) && !(GLGAHNKKCIM[JFDBEBMJNEE] == null))
		{
			IEOACMJIGIG[JFDBEBMJNEE].Follow = GLGAHNKKCIM[JFDBEBMJNEE].transform;
			IEOACMJIGIG[JFDBEBMJNEE].LookAt = GLGAHNKKCIM[JFDBEBMJNEE].transform;
		}
	}

	private float LHBLMBGOFOF()
	{
		float num = ((PNOPFDOFOJH == null) ? 0.5f : PNOPFDOFOJH.CloseUpTransitionPositionRatio);
		if (!KHJMECKLPGG(num))
		{
			return 0.5f;
		}
		return Mathf.Clamp01(num);
	}

	[IteratorStateMachine(typeof(JDPALFPGIKM))]
	private IEnumerator KLILLCIILFN(int CGPDPNMJNGG, CinemachineVirtualCamera KAMKKJJOCEM, uint GLMHFKJLMDP, FDHHFHFDMNC PAPJDGEPNMB, bool MMBMHNJLFFH, float HJMKCLFPFAO, bool GKIJPCNBKCC)
	{
		//yield-return decompiler failed: Could not find currentField
		return new JDPALFPGIKM(0)
		{
			_003C_003E4__this = this,
			revision = CGPDPNMJNGG,
			snapshotCamera = KAMKKJJOCEM,
			gunId = GLMHFKJLMDP,
			type = PAPJDGEPNMB,
			useTableOffset = MMBMHNJLFFH,
			transitionTime = HJMKCLFPFAO,
			useCloseUpTransitionCamera = GKIJPCNBKCC
		};
	}

	public static float LALAILDFBII(float DHGMFPJDFNG)
	{
		if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: Unknown opcode: 0xF0*/;
	}

	private async void KPBDCIIHDEA(BBPNDDICLAP LBAGFFMFJLC, CCLIEPEBJPB GCJKPDLBMCJ, UIWeaponModelParametersData IDFBMBLBLPB, bool HOOEMEJEBBK, bool HJLGCBDDHKM, bool DMDLDAAANGE, bool BDPDMJCOIMM, bool MADMKBNOLPB)
	{
		PFINFPEHDME pFINFPEHDME = await DMABPAPKDIN.MJPFBJJGMND(LBAGFFMFJLC);
		if (pFINFPEHDME.FFLPOHGNOJL && !(pFINFPEHDME.LIAEABPMINF == null))
		{
			GameObject gameObject = (NAIMALGOMOI = pFINFPEHDME.LIAEABPMINF);
			KBEBLHEANKM.CKHENGIOEJI(gameObject.transform, LayerMask.NameToLayer("Friend"));
			EABPBAALCCE = gameObject.GGIKAPJFCNL<DitherSetting>();
			GIBABOBAOHM(gameObject, IDFBMBLBLPB, HOOEMEJEBBK, HJLGCBDDHKM, DMDLDAAANGE, BDPDMJCOIMM, MADMKBNOLPB);
			DMABPAPKDIN.FCHGPGONDMM(JMIBAFKJDJF: true);
		}
	}

	private CinemachineVirtualCamera GKKDKEBCILA()
	{
		CinemachineBlend cinemachineBlend = ((PBEJFEMAHBK == null) ? null : PBEJFEMAHBK.ActiveBlend);
		foreach (CinemachineVirtualCamera item in PFFLAHODBLN)
		{
			if (!(item == null) && !item.gameObject.activeSelf && (cinemachineBlend == null || !cinemachineBlend.Uses(item)) && (PBEJFEMAHBK == null || !PBEJFEMAHBK.IsLive(item)))
			{
				return item;
			}
		}
		return NJCPKAPPCOE();
	}

	public bool FDPEGNDMBKL(uint CLEJHENANDK)
	{
		if (CLEJHENANDK != 0)
		{
			return OGHBHKIIFNJ == CLEJHENANDK;
		}
		return false;
	}

	private bool FLMEFBKKIBC(CinemachineVirtualCamera NBKOHMKKJII)
	{
		if (NBKOHMKKJII == null)
		{
			return false;
		}
		if (ONIEJIGMHNE != null)
		{
			CinemachineVirtualCamera[] oNIEJIGMHNE = ONIEJIGMHNE;
			for (int i = 0; i < oNIEJIGMHNE.Length; i++)
			{
				if (oNIEJIGMHNE[i] == NBKOHMKKJII)
				{
					return true;
				}
			}
		}
		if (!PFFLAHODBLN.Contains(NBKOHMKKJII))
		{
			return EBDMJGJHOMD.Contains(NBKOHMKKJII);
		}
		return true;
	}

	private bool ECPNAHINDHF(CinemachineVirtualCameraBase NDOOBPKOGAI)
	{
		if (NDOOBPKOGAI != null)
		{
			return GFDNBPBACHK == NDOOBPKOGAI;
		}
		return false;
	}

	private CinemachineVirtualCameraBase BHNOEDMPFHL(FDHHFHFDMNC PAPJDGEPNMB, bool MMBMHNJLFFH)
	{
		if (!BJGHNPMBEDJ(PAPJDGEPNMB))
		{
			return null;
		}
		int num = (int)(PAPJDGEPNMB - 2);
		if (num < 0 || num >= 3)
		{
			return null;
		}
		if (!MMBMHNJLFFH)
		{
			return IEOACMJIGIG[num];
		}
		EAFJJICBECF();
		return ONIEJIGMHNE[num];
	}

	[IteratorStateMachine(typeof(AIMLLIOCGBN))]
	private IEnumerator DJOKIKJHDON(int CGPDPNMJNGG, CinemachineVirtualCameraBase NDOOBPKOGAI)
	{
		//yield-return decompiler failed: Could not find currentField
		return new AIMLLIOCGBN(0)
		{
			_003C_003E4__this = this,
			revision = CGPDPNMJNGG,
			destinationCamera = NDOOBPKOGAI
		};
	}

	public void KAIDPLLIMEO(Light PKNAHFFHCKO)
	{
		if (KPADMDOFCMJ == null)
		{
			return;
		}
		float y = PKNAHFFHCKO.transform.eulerAngles.y;
		CIJMHPALJJK = PKNAHFFHCKO.gameObject.GGIKAPJFCNL<RotationConstraint>();
		if (CIJMHPALJJK != null)
		{
			for (int i = 0; i < CIJMHPALJJK.sourceCount; i++)
			{
				CIJMHPALJJK.RemoveSource(0);
			}
			CIJMHPALJJK.AddSource(new ConstraintSource
			{
				sourceTransform = KPADMDOFCMJ.transform,
				weight = 1f
			});
			CIJMHPALJJK.rotationOffset = new Vector3(0f, y - captainCamera.transform.eulerAngles.y, 0f);
			CIJMHPALJJK.constraintActive = true;
			CIJMHPALJJK.rotationAxis = Axis.Y;
		}
	}

	private void BIIDLLMEAFM(uint GLMHFKJLMDP, FDHHFHFDMNC PAPJDGEPNMB, GameObject PLLEJDJOAOE, bool MMBMHNJLFFH)
	{
		GOPBEBOGIFF = true;
		KGGKHHPODHL = PAPJDGEPNMB;
		MCDLMLLFKIA = true;
		GHHFCOINGNB = GLMHFKJLMDP;
		KBGAPIKDAKF = MMBMHNJLFFH;
		NBJAKDNBEJJ = PLLEJDJOAOE;
		if (test)
		{
			FMCBHFHLAEP = testType;
			AJMPJOKEEOM = testGunId;
		}
	}

	private void MJHOOKNFGMM(int LMOJOLOLOCJ, bool MCHCBNJDIDL = true)
	{
		Color dEMILDDLMBN = (MCHCBNJDIDL ? Color.white : darkColor);
		if (GCHHKDPLKDL.Length > LMOJOLOLOCJ && GCHHKDPLKDL[LMOJOLOLOCJ] != null)
		{
			for (int i = 0; i < GCHHKDPLKDL[LMOJOLOLOCJ].Count; i++)
			{
				Material gBHHJDCNCLH = GCHHKDPLKDL[LMOJOLOLOCJ].get_Item(i);
				OMDMACHFKNJ[LMOJOLOLOCJ].get_Item(i)?.Pause();
				OMDMACHFKNJ[LMOJOLOLOCJ].set_Item(i, GCFILGHFDMN.EDOJJKACDAO(gBHHJDCNCLH, dEMILDDLMBN, colorDuration));
			}
		}
	}

	private void EAFJJICBECF()
	{
		if (ONIEJIGMHNE == null)
		{
			Transform parent = ((camera1 == null) ? transform.parent : camera1.transform.parent);
			ONIEJIGMHNE = new CinemachineVirtualCamera[3];
			for (int i = 0; i < ONIEJIGMHNE.Length; i++)
			{
				GameObject gameObject = new GameObject($"CM_OffsetCloseUp_{i + 1}");
				gameObject.layer = ((camera1 == null) ? base.gameObject.layer : camera1.gameObject.layer);
				gameObject.transform.SetParent(parent, worldPositionStays: false);
				CinemachineVirtualCamera cinemachineVirtualCamera = gameObject.AddComponent<CinemachineVirtualCamera>();
				gameObject.SetActive(value: false);
				cinemachineVirtualCamera.Follow = null;
				cinemachineVirtualCamera.LookAt = null;
				ONIEJIGMHNE[i] = cinemachineVirtualCamera;
			}
		}
	}

	private void CELLDFDLCAD(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= 3 || OMDMACHFKNJ == null)
		{
			return;
		}
		List<Tweener> list = OMDMACHFKNJ[JFDBEBMJNEE];
		if (list != null)
		{
			foreach (Tweener item in list)
			{
				item?.Kill();
			}
			list.Clear();
		}
		GCHHKDPLKDL[JFDBEBMJNEE] = null;
	}

	private static void KOBNGNADCCJ(CinemachineVirtualCameraBase NBKOHMKKJII)
	{
		CinemachineVirtualCamera cinemachineVirtualCamera = NBKOHMKKJII as CinemachineVirtualCamera;
		if (cinemachineVirtualCamera != null)
		{
			cinemachineVirtualCamera.m_Transitions.m_BlendHint = CinemachineVirtualCameraBase.BlendHint.CylindricalPosition;
		}
	}

	private void BMDACKBIMJD(CinemachineVirtualCameraBase NKAHKKJICGA, Vector3 HIBJHKBGELE, Vector3 NHLPKFFGLCK)
	{
		//IL_0003: Invalid comparison between Unknown and I4
		//IL_000f: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0005: Stack underflow*/ > (int)checked((byte)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ >= /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ > /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000e: Stack underflow*/ < /*Error near IL_000e: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0011: Stack underflow*/ > (int)checked((byte)/*Error near IL_000f: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0016: Stack underflow*/ >= /*Error near IL_0016: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0018: Stack underflow*/ > /*Error near IL_0018: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	private Vector3 NMGDCMGFBCH(CameraState DCNCKLOKFJM, Vector3 OPADFCOKLIM, Quaternion PLCFFDLGPCK)
	{
		if (DCNCKLOKFJM.HasLookAt)
		{
			return DCNCKLOKFJM.ReferenceLookAt;
		}
		float num = ((KHJMECKLPGG(cameraTargetDistance) && cameraTargetDistance > Mathf.Epsilon) ? cameraTargetDistance : 1.6f);
		return OPADFCOKLIM + PLCFFDLGPCK * Vector3.forward * num;
	}

	private void HADPFJMNABF(bool CFCEAJCCJPF)
	{
		DCDKFACEFCJ();
		CCDHOFKKCCF++;
		GFDNBPBACHK = null;
		BNDMHHFPGIJ = KFJOOIOFEIC.None;
		if (CFCEAJCCJPF)
		{
			COLIFOEEGJL();
		}
	}

	private AnimationCurve NFBKDOEOGGJ()
	{
		float num = ((!(PNOPFDOFOJH == null)) ? PNOPFDOFOJH.CloseUpTransitionEase : KKGMODEGBLA.InOutSine) switch
		{
			KKGMODEGBLA.InOutQuad => 2f, 
			KKGMODEGBLA.InOutCubic => 3f, 
			_ => (float)Math.PI / 2f, 
		};
		return new AnimationCurve(new Keyframe(0f, 0f, 0f, 0f), new Keyframe(0.5f, 0.5f, num, num), new Keyframe(1f, 1f, 0f, 0f));
	}

	public void CBMCAILKABF()
	{
		if (OAAMBPDCALN == null)
		{
			OAAMBPDCALN = GameObject.Find("ESWeaponPoint");
		}
		if (!(OAAMBPDCALN == null))
		{
			if (DEPEBFMNDGA == null)
			{
				DEPEBFMNDGA = WeaponTouchController.GMBACJEEACH(gameObject);
			}
			DEPEBFMNDGA.enabled = true;
			DEPEBFMNDGA.CKMKPIIDJEI(OAAMBPDCALN.transform);
			DEPEBFMNDGA.LJCEGMNMCOC();
			DEPEBFMNDGA.IBGPPGMAJCK(new OCJDOCKBMAA());
		}
	}

	private void ONBLAHKLALO(CinemachineVirtualCameraBase AEILFKFIJHP)
	{
		if (GFDNBPBACHK == AEILFKFIJHP)
		{
			DNGJEEOEGJA(AEILFKFIJHP);
		}
	}

	public void IFPPPPHFMBE()
	{
		if (!(DEPEBFMNDGA == null))
		{
			DEPEBFMNDGA.weaponToucherEventBeginCallback = null;
			DEPEBFMNDGA.weaponToucherEventEndCallback = null;
			DEPEBFMNDGA.enabled = false;
			DEPEBFMNDGA.IFIMHCALEOC();
			DEPEBFMNDGA.IBGPPGMAJCK(null);
		}
	}

	private void GPMAGHGFMNF(GameObject FPGEFLMBLHH, FDHHFHFDMNC PAPJDGEPNMB)
	{
		if (!(FPGEFLMBLHH != null))
		{
			return;
		}
		IPBINNMMEPC iPBINNMMEPC = new IPBINNMMEPC();
		iPBINNMMEPC._003C_003E4__this = this;
		iPBINNMMEPC.needLookAt = PAPJDGEPNMB == FDHHFHFDMNC.Captain || PAPJDGEPNMB == FDHHFHFDMNC.TeamPanel;
		if (BAENNCJPODH == null || NBJAKDNBEJJ != FPGEFLMBLHH)
		{
			BAENNCJPODH = FPGEFLMBLHH.GetComponent<LookAtIK>();
			CinemachineBrain cinemachineBrain = CinemachineCore.Instance.FindPotentialTargetBrain(captainCamera);
			if (cinemachineBrain != null)
			{
				BAENNCJPODH.solver.target = cinemachineBrain.transform;
			}
			BAENNCJPODH.solver.IKPositionWeight = 0f;
			BAENNCJPODH.enabled = true;
		}
		if (!(BAENNCJPODH != null))
		{
			return;
		}
		PICLILPFPFG CS_0024_003C_003E8__locals11 = new PICLILPFPFG();
		CS_0024_003C_003E8__locals11.CS_0024_003C_003E8__locals1 = iPBINNMMEPC;
		MOHENNJJHLB?.Pause();
		CS_0024_003C_003E8__locals11.to = (CS_0024_003C_003E8__locals11.CS_0024_003C_003E8__locals1.needLookAt ? 1 : 0);
		if (CS_0024_003C_003E8__locals11.CS_0024_003C_003E8__locals1.needLookAt)
		{
			BAENNCJPODH.solver.IKPositionWeight = 0f;
		}
		BAENNCJPODH.enabled = true;
		MOHENNJJHLB = DOTween.To(() => (CS_0024_003C_003E8__locals11.CS_0024_003C_003E8__locals1._003C_003E4__this.BAENNCJPODH != null) ? CS_0024_003C_003E8__locals11.CS_0024_003C_003E8__locals1._003C_003E4__this.BAENNCJPODH.solver.IKPositionWeight : CS_0024_003C_003E8__locals11.to, (float NECKPKCEBJM) =>
		{
			if (BAENNCJPODH != null)
			{
				BAENNCJPODH.solver.IKPositionWeight = NECKPKCEBJM;
			}
		}, CS_0024_003C_003E8__locals11.to, lookAtTransitionTime);
		Tweener mOHENNJJHLB = MOHENNJJHLB;
		mOHENNJJHLB.onComplete = (TweenCallback)Delegate.Combine(mOHENNJJHLB.onComplete, (TweenCallback)(() =>
		{
			if (CS_0024_003C_003E8__locals11.CS_0024_003C_003E8__locals1._003C_003E4__this.BAENNCJPODH != null && !CS_0024_003C_003E8__locals11.CS_0024_003C_003E8__locals1.needLookAt)
			{
				CS_0024_003C_003E8__locals11.CS_0024_003C_003E8__locals1._003C_003E4__this.BAENNCJPODH.enabled = false;
			}
		}));
		MOHENNJJHLB.Play();
	}

	public void PMLHPOMFPFA(int LMOJOLOLOCJ, bool BLHOPCOFODM = true)
	{
		Color dEMILDDLMBN = (BLHOPCOFODM ? Color.white : darkColor);
		LDHDCIHLNME(LMOJOLOLOCJ, dEMILDDLMBN);
	}

	private bool LNLDOOJLOAB(CinemachineVirtualCameraBase NBKOHMKKJII)
	{
		if (PBEJFEMAHBK == null || NBKOHMKKJII == null)
		{
			return false;
		}
		if (PBEJFEMAHBK.IsLive(NBKOHMKKJII))
		{
			return true;
		}
		CinemachineBlend activeBlend = PBEJFEMAHBK.ActiveBlend;
		if (activeBlend != null && activeBlend.IsValid)
		{
			return activeBlend.Uses(NBKOHMKKJII);
		}
		return false;
	}

	private CinemachineVirtualCamera NJCPKAPPCOE()
	{
		Transform parent = ((camera1 == null) ? transform.parent : camera1.transform.parent);
		int count = PFFLAHODBLN.Count;
		GameObject gameObject = new GameObject($"CM_CloseUpSnapshotTarget_{count + 1}");
		GameObject gameObject2 = new GameObject($"CM_CloseUpSnapshot_{count + 1}");
		gameObject2.layer = ((camera1 == null) ? base.gameObject.layer : camera1.gameObject.layer);
		gameObject2.transform.SetParent(parent, worldPositionStays: false);
		CinemachineVirtualCamera cinemachineVirtualCamera = gameObject2.AddComponent<CinemachineVirtualCamera>();
		gameObject2.SetActive(value: false);
		cinemachineVirtualCamera.Follow = null;
		cinemachineVirtualCamera.LookAt = gameObject.transform;
		CAKPGCACPLI.Add(gameObject);
		PFFLAHODBLN.Add(cinemachineVirtualCamera);
		return cinemachineVirtualCamera;
	}

	public void FBDHCJNKKOB(GameObject PJIBLJBPEAO, int LMOJOLOLOCJ)
	{
		if (LMOJOLOLOCJ < 0 || LMOJOLOLOCJ >= 3)
		{
			return;
		}
		CELLDFDLCAD(LMOJOLOLOCJ);
		List<Material> list = new List<Material>();
		SkinnedMeshRenderer[] componentsInChildren = PJIBLJBPEAO.GetComponentsInChildren<SkinnedMeshRenderer>();
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in componentsInChildren)
		{
			list.AddRange(skinnedMeshRenderer.materials);
		}
		GCHHKDPLKDL[LMOJOLOLOCJ] = list;
		foreach (Material item in list)
		{
			_ = item;
			OMDMACHFKNJ[LMOJOLOLOCJ].Add(null);
		}
	}

	private void HLONILHDGIL(int BKIIDCLOJHB)
	{
		if (BKIIDCLOJHB != 0 && BKIIDCLOJHB != 2)
		{
			return;
		}
		CinemachineVirtualCameraBase cinemachineVirtualCameraBase = IEOACMJIGIG[0];
		CinemachineVirtualCameraBase cinemachineVirtualCameraBase2 = IEOACMJIGIG[2];
		if (!(cinemachineVirtualCameraBase == null) && !(cinemachineVirtualCameraBase2 == null))
		{
			Vector3 eulerAngles = cinemachineVirtualCameraBase.transform.eulerAngles;
			Vector3 eulerAngles2 = cinemachineVirtualCameraBase2.transform.eulerAngles;
			if (Mathf.Abs(Mathf.Abs(LALAILDFBII(eulerAngles.y) - LALAILDFBII(eulerAngles2.y)) - 180f) < Mathf.Epsilon)
			{
				CinemachineVirtualCameraBase obj = IEOACMJIGIG[BKIIDCLOJHB];
				Vector3 eulerAngles3 = obj.transform.eulerAngles;
				eulerAngles3.y += 0.5f;
				obj.transform.eulerAngles = eulerAngles3;
			}
		}
	}

	public void PLEIAOICELC(MCKKOICHNAD FABDDFLCAPB)
	{
		HNONANFBGFF = FABDDFLCAPB;
	}

	private void FCODNMLDDFM()
	{
		if (!(JPFDHHIIJDO == null))
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(JPFDHHIIJDO);
			JPFDHHIIJDO = null;
		}
	}

	private void OnDestroy()
	{
		if (HIBKCGELMJI == this)
		{
			HIBKCGELMJI = null;
		}
		MOHENNJJHLB?.Pause();
		MOHENNJJHLB = null;
		NLLENAFMJAG();
		HADPFJMNABF(CFCEAJCCJPF: false);
		if (ONIEJIGMHNE != null)
		{
			CinemachineVirtualCamera[] oNIEJIGMHNE = ONIEJIGMHNE;
			foreach (CinemachineVirtualCamera cinemachineVirtualCamera in oNIEJIGMHNE)
			{
				UnityEngine.Object.Destroy((cinemachineVirtualCamera == null) ? null : cinemachineVirtualCamera.gameObject);
			}
		}
		ONIEJIGMHNE = null;
		foreach (CinemachineVirtualCamera item in PFFLAHODBLN)
		{
			UnityEngine.Object.Destroy((item == null) ? null : item.gameObject);
		}
		PFFLAHODBLN.Clear();
		foreach (GameObject item2 in CAKPGCACPLI)
		{
			UnityEngine.Object.Destroy(item2);
		}
		CAKPGCACPLI.Clear();
		foreach (CinemachineVirtualCamera item3 in EBDMJGJHOMD)
		{
			UnityEngine.Object.Destroy((item3 == null) ? null : item3.gameObject);
		}
		EBDMJGJHOMD.Clear();
		foreach (GameObject item4 in HLEABMNDMGA)
		{
			UnityEngine.Object.Destroy(item4);
		}
		HLEABMNDMGA.Clear();
		if (GLGAHNKKCIM != null)
		{
			GameObject[] gLGAHNKKCIM = GLGAHNKKCIM;
			for (int i = 0; i < gLGAHNKKCIM.Length; i++)
			{
				UnityEngine.Object.Destroy(gLGAHNKKCIM[i]);
			}
		}
		GLGAHNKKCIM = null;
		HNONANFBGFF = null;
		if (CIJMHPALJJK != null)
		{
			CIJMHPALJJK.constraintActive = false;
		}
		LDKOOJIPNPH();
	}

	public void LNKJFECAMKJ(UIWeaponModelParameters IMJEPJKHLDA = null)
	{
		if (!(NAIMALGOMOI == null) && (!(IMJEPJKHLDA != null) || !(AKNHAILPENO != null) || !(IMJEPJKHLDA != AKNHAILPENO)))
		{
			UIWeaponModelParametersData iDFBMBLBLPB = ((AKNHAILPENO != null) ? AKNHAILPENO.data : new UIWeaponModelParametersData());
			GIBABOBAOHM(NAIMALGOMOI, iDFBMBLBLPB, CNGNOKLDIFA, DFNGOBNHEDP, KIDFFKOJLLJ, IJGIFLELIJF, GCMPLFCKAHB);
		}
	}

	public void EMNENMJDMDH()
	{
		if (OAAMBPDCALN == null)
		{
			OAAMBPDCALN = GameObject.Find("ESWeaponPoint");
		}
		if (OAAMBPDCALN == null)
		{
			return;
		}
		if (JPFDHHIIJDO == null)
		{
			JPFDHHIIJDO = Singleton<JIHMNDGPNMF>.Instance.IDOCLMMMDFD("Effect_sum/Other/BarrackFX_weaponskin_switch001");
			if (JPFDHHIIJDO == null)
			{
				return;
			}
			JPFDHHIIJDO.transform.SetParent(OAAMBPDCALN.transform);
			JPFDHHIIJDO.transform.localPosition = new Vector3(0f, 0f, -1f);
			JPFDHHIIJDO.SetActive(value: false);
		}
		JPFDHHIIJDO.SetActive(value: false);
		JPFDHHIIJDO.SetActive(value: true);
	}

	private static bool KHJMECKLPGG(float IMBDBDFDNLH)
	{
		if (!float.IsNaN(IMBDBDFDNLH))
		{
			return !float.IsInfinity(IMBDBDFDNLH);
		}
		return false;
	}

	[IteratorStateMachine(typeof(NINHELCCGND))]
	private IEnumerator NEMHPODIBLP(int CGPDPNMJNGG, CinemachineVirtualCamera JPBEJAMOGGP, CinemachineVirtualCameraBase LPOMJAKGMNF, CinemachineVirtualCameraBase NDOOBPKOGAI)
	{
		//yield-return decompiler failed: Could not find currentField
		return new NINHELCCGND(0)
		{
			_003C_003E4__this = this,
			revision = CGPDPNMJNGG,
			transitionCamera = JPBEJAMOGGP,
			arrivalCamera = LPOMJAKGMNF,
			destinationCamera = NDOOBPKOGAI
		};
	}

	private void NLLENAFMJAG()
	{
		EDFAOKJCFOL++;
		if (HMLCKNFDNFE != null)
		{
			StopCoroutine(HMLCKNFDNFE);
			HMLCKNFDNFE = null;
		}
	}

	public void OGNDKDLMOJC()
	{
		for (int i = 0; i < 3; i++)
		{
			CELLDFDLCAD(i);
		}
	}

	public bool JEPAALBBHOC(out float DEFOAMHMDLH)
	{
		DEFOAMHMDLH = 0f;
		if (PBEJFEMAHBK == null || GFDNBPBACHK == null)
		{
			return false;
		}
		if (HMLCKNFDNFE != null)
		{
			return true;
		}
		if (BNDMHHFPGIJ == KFJOOIOFEIC.Intermediate && FFDIGLIHIFH == 1 && FGHKMIJMPGB != null)
		{
			DEFOAMHMDLH = 0.3f * OPHNJMIADAJ(FGHKMIJMPGB);
			return true;
		}
		if (BNDMHHFPGIJ == KFJOOIOFEIC.Final && FFDIGLIHIFH == 2 && DEIMHFHBIGI != null)
		{
			DEFOAMHMDLH = 0.3f + 0.7f * OPHNJMIADAJ(DEIMHFHBIGI);
			return true;
		}
		if (BNDMHHFPGIJ == KFJOOIOFEIC.Final && FFDIGLIHIFH == 3)
		{
			DEFOAMHMDLH = 1f;
			return true;
		}
		if (BNDMHHFPGIJ == KFJOOIOFEIC.Preparing)
		{
			return true;
		}
		DEFOAMHMDLH = OPHNJMIADAJ(GFDNBPBACHK);
		return true;
	}

	private float OPHNJMIADAJ(CinemachineVirtualCameraBase BNEOGIKIBHK)
	{
		if (PBEJFEMAHBK == null || BNEOGIKIBHK == null)
		{
			return 0f;
		}
		CinemachineBlend activeBlend = PBEJFEMAHBK.ActiveBlend;
		if (activeBlend != null && activeBlend.IsValid && activeBlend.CamB == BNEOGIKIBHK)
		{
			return Mathf.Clamp01(activeBlend.BlendWeight);
		}
		if (!PBEJFEMAHBK.IsBlending && PBEJFEMAHBK.ActiveVirtualCamera == BNEOGIKIBHK)
		{
			return 1f;
		}
		return 0f;
	}

	private bool MOKLBGINPBH(CinemachineVirtualCameraBase NDOOBPKOGAI, out CinemachineVirtualCamera JPBEJAMOGGP)
	{
		JPBEJAMOGGP = null;
		if (PBEJFEMAHBK == null || KPADMDOFCMJ == null || NDOOBPKOGAI == null)
		{
			return false;
		}
		JPBEJAMOGGP = PFKBPIBHIAO();
		int num = EBDMJGJHOMD.IndexOf(JPBEJAMOGGP);
		if (JPBEJAMOGGP == null || num < 0 || num >= HLEABMNDMGA.Count)
		{
			JPBEJAMOGGP = null;
			return false;
		}
		Transform transform = KPADMDOFCMJ.transform;
		CameraState currentCameraState = PBEJFEMAHBK.CurrentCameraState;
		CameraState state = NDOOBPKOGAI.State;
		float t = LHBLMBGOFOF();
		Vector3 vector = transform.position - transform.forward * JBENHMMFOAC();
		if (!DMPOKENJAHF)
		{
			EJEAJBAGKFG = transform.position.z;
			HACENJFMPIN = vector.z;
			DMPOKENJAHF = true;
		}
		else if (!Mathf.Approximately(HACENJFMPIN, EJEAJBAGKFG))
		{
			vector.z = ((HACENJFMPIN < EJEAJBAGKFG) ? Mathf.Max(vector.z, HACENJFMPIN) : Mathf.Min(vector.z, HACENJFMPIN));
		}
		vector.x = Mathf.Lerp(transform.position.x, state.FinalPosition.x, t);
		vector.y = Mathf.Lerp(transform.position.y, state.FinalPosition.y, t);
		Quaternion rotation = transform.rotation;
		Vector3 vector2 = NMGDCMGFBCH(currentCameraState, transform.position, rotation);
		Vector3 vector3 = NMGDCMGFBCH(state, state.FinalPosition, state.FinalOrientation);
		Vector3 position = vector2;
		position.x = Mathf.Lerp(vector2.x, vector3.x, t);
		position.y = Mathf.Lerp(vector2.y, vector3.y, t);
		GameObject gameObject = HLEABMNDMGA.get_Item(num);
		gameObject.transform.position = position;
		JPBEJAMOGGP.Follow = null;
		JPBEJAMOGGP.LookAt = gameObject.transform;
		JPBEJAMOGGP.m_Lens = LensSettings.FromCamera(KPADMDOFCMJ);
		KOBNGNADCCJ(JPBEJAMOGGP);
		JPBEJAMOGGP.transform.SetPositionAndRotation(vector, rotation);
		JPBEJAMOGGP.PreviousStateIsValid = false;
		JPBEJAMOGGP.ForceCameraPosition(vector, rotation);
		return true;
	}

	private Vector3 KJFKOLBABJB(int JFDBEBMJNEE)
	{
		string text = string.Empty;
		switch (JFDBEBMJNEE)
		{
		case 0:
			text = LKPKEOCIFAI.JAFAGPANAJJ.HOKHDMNEOPM;
			break;
		case 1:
			text = LKPKEOCIFAI.JAFAGPANAJJ.NCFLAPAJBKE;
			break;
		case 2:
			text = LKPKEOCIFAI.JAFAGPANAJJ.JOKNANAINJC;
			break;
		}
		string[] array = text.Split(',');
		if (array.Length < 3)
		{
			LoggerHelper.Error("Length error...");
			return Vector3.zero;
		}
		if (float.TryParse(array[0], out var result) && float.TryParse(array[1], out var result2) && float.TryParse(array[2], out var result3))
		{
			return new Vector3(result, result2, result3);
		}
		LoggerHelper.ErrorFormat("Parse error,X:{0},Y:{1},Z:{2}...", array[0], array[1], array[2]);
		return Vector3.zero;
	}

	private void NCDBFFJEOKI(int LMOJOLOLOCJ, Vector3 AFEANGCIHIP, Vector3 PGLCAPKNPGF, float KIAGKGPHNBA, float GLIIOGCCCEC, float EMEKJLEKDKN, float OODDKKMIAIL, float JABFAKFAPAF)
	{
		if (IEOACMJIGIG == null || LMOJOLOLOCJ < 0 || LMOJOLOLOCJ >= IEOACMJIGIG.Length)
		{
			return;
		}
		CinemachineVirtualCamera cinemachineVirtualCamera = IEOACMJIGIG[LMOJOLOLOCJ] as CinemachineVirtualCamera;
		if (!(cinemachineVirtualCamera == null) && !(cinemachineVirtualCamera.LookAt == null))
		{
			cinemachineVirtualCamera.LookAt.position = AFEANGCIHIP;
			Vector3 vector = PGLCAPKNPGF;
			vector.y += 180f;
			float x = vector.x + GLIIOGCCCEC;
			float y = vector.y + EMEKJLEKDKN;
			CinemachineFramingTransposer cinemachineComponent = cinemachineVirtualCamera.GetCinemachineComponent<CinemachineFramingTransposer>();
			if (!(cinemachineComponent == null))
			{
				cinemachineComponent.m_CameraDistance = KIAGKGPHNBA;
				cinemachineComponent.m_ScreenX = OODDKKMIAIL;
				cinemachineComponent.m_ScreenY = JABFAKFAPAF;
				Vector3 eulerAngles = new Vector3(x, y, 0f);
				cinemachineVirtualCamera.transform.eulerAngles = eulerAngles;
			}
		}
	}

	private void DNGJEEOEGJA(CinemachineVirtualCameraBase AEILFKFIJHP)
	{
		if (!HDIPMMJFHMH(AEILFKFIJHP) || PBEJFEMAHBK == null || PBEJFEMAHBK.IsBlending || PBEJFEMAHBK.ActiveVirtualCamera != AEILFKFIJHP)
		{
			return;
		}
		if (BJGHNPMBEDJ(KGGKHHPODHL))
		{
			if (!(GFDNBPBACHK != AEILFKFIJHP) && BNDMHHFPGIJ == KFJOOIOFEIC.Final && HMLCKNFDNFE == null)
			{
				HBOIDBHJEGD(AEILFKFIJHP, CCDHOFKKCCF);
			}
		}
		else
		{
			NLCBLECHEOL(AEILFKFIJHP);
		}
	}

	private static int PKJGLEDPLDM(FDHHFHFDMNC PAPJDGEPNMB)
	{
		return PAPJDGEPNMB switch
		{
			FDHHFHFDMNC.Captain => 0, 
			FDHHFHFDMNC.TeamPanel => 1, 
			FDHHFHFDMNC.Position1 => 2, 
			FDHHFHFDMNC.Position2 => 3, 
			FDHHFHFDMNC.Position3 => 4, 
			FDHHFHFDMNC.Weapon => 5, 
			_ => -1, 
		};
	}

	private void Awake()
	{
		NPDMGKJOMDO();
	}

	private CinemachineVirtualCamera PHHIMCGDFDN()
	{
		Transform parent = ((camera1 == null) ? transform.parent : camera1.transform.parent);
		int count = EBDMJGJHOMD.Count;
		GameObject gameObject = new GameObject($"CM_CloseUpTransitionTarget_{count + 1}");
		GameObject gameObject2 = new GameObject($"CM_CloseUpTransition_{count + 1}");
		gameObject2.layer = ((camera1 == null) ? base.gameObject.layer : camera1.gameObject.layer);
		gameObject2.transform.SetParent(parent, worldPositionStays: false);
		CinemachineVirtualCamera cinemachineVirtualCamera = gameObject2.AddComponent<CinemachineVirtualCamera>();
		gameObject2.SetActive(value: false);
		cinemachineVirtualCamera.Follow = null;
		cinemachineVirtualCamera.LookAt = gameObject.transform;
		KOBNGNADCCJ(cinemachineVirtualCamera);
		HLEABMNDMGA.Add(gameObject);
		EBDMJGJHOMD.Add(cinemachineVirtualCamera);
		return cinemachineVirtualCamera;
	}

	private void JDHOGGNIPLG(CinemachineVirtualCameraBase NDOOBPKOGAI, KFJOOIOFEIC GEGHENLENEF = KFJOOIOFEIC.Final)
	{
		if (!(NDOOBPKOGAI == null))
		{
			GFDNBPBACHK = NDOOBPKOGAI;
			BNDMHHFPGIJ = GEGHENLENEF;
			StartCoroutine(DJOKIKJHDON(++CCDHOFKKCCF, NDOOBPKOGAI));
		}
	}

	public bool NPDMGKJOMDO()
	{
		if (HBEMINHNHFF)
		{
			return true;
		}
		KPADMDOFCMJ = GetComponent<Camera>();
		PBEJFEMAHBK = GetComponent<CinemachineBrain>();
		NJLEOHMFOEM = new CinemachineVirtualCameraBase[6] { captainCamera, prepareCamera, camera1, camera2, camera3, weaponCamera };
		if (KPADMDOFCMJ == null || PBEJFEMAHBK == null)
		{
			LoggerHelper.Error("ESDarkZoneTeamCameraCtrl初始化失败：缺少Camera或CinemachineBrain组件。");
			return false;
		}
		CinemachineVirtualCameraBase[] nJLEOHMFOEM = NJLEOHMFOEM;
		for (int i = 0; i < nJLEOHMFOEM.Length; i++)
		{
			if (nJLEOHMFOEM[i] == null)
			{
				LoggerHelper.Error("ESDarkZoneTeamCameraCtrl初始化失败：虚拟相机引用不完整。");
				return false;
			}
		}
		if (HIBKCGELMJI == null)
		{
			HIBKCGELMJI = this;
		}
		cameraBlendFinished = new DEMDECMHONJ();
		OMDMACHFKNJ = new List<Tweener>[3];
		for (int j = 0; j < 3; j++)
		{
			OMDMACHFKNJ[j] = new List<Tweener>();
		}
		IEOACMJIGIG = new CinemachineVirtualCameraBase[3] { camera1, camera2, camera3 };
		GLGAHNKKCIM = new GameObject[IEOACMJIGIG.Length];
		for (int k = 0; k < IEOACMJIGIG.Length; k++)
		{
			GameObject gameObject = new GameObject($"CM_Target_{k + 1}");
			GLGAHNKKCIM[k] = gameObject;
			IEOACMJIGIG[k].Follow = gameObject.transform;
			IEOACMJIGIG[k].LookAt = gameObject.transform;
		}
		EAFJJICBECF();
		for (int l = 0; l < 3; l++)
		{
			NJCPKAPPCOE();
		}
		for (int m = 0; m < 3; m++)
		{
			PHHIMCGDFDN();
		}
		nJLEOHMFOEM = NJLEOHMFOEM;
		foreach (CinemachineVirtualCameraBase nBKOHMKKJII in nJLEOHMFOEM)
		{
			DBICMJHEFKP(nBKOHMKKJII);
		}
		CinemachineVirtualCamera[] oNIEJIGMHNE = ONIEJIGMHNE;
		foreach (CinemachineVirtualCamera nBKOHMKKJII2 in oNIEJIGMHNE)
		{
			DBICMJHEFKP(nBKOHMKKJII2);
		}
		PNOPFDOFOJH = GetComponent<ESTeamCameraSetting>();
		LPOPAPFGAEN = PBEJFEMAHBK.m_DefaultBlend;
		HBEMINHNHFF = true;
		return true;
	}

	private static bool BJGHNPMBEDJ(FDHHFHFDMNC PAPJDGEPNMB)
	{
		if (PAPJDGEPNMB >= FDHHFHFDMNC.Position1)
		{
			return PAPJDGEPNMB <= FDHHFHFDMNC.Position3;
		}
		return false;
	}

	private bool MOOBMDHEICM(uint GLMHFKJLMDP, FDHHFHFDMNC PAPJDGEPNMB, bool MMBMHNJLFFH, float HJMKCLFPFAO, bool GKIJPCNBKCC, CinemachineVirtualCameraBase PGILPJMHDDC)
	{
		if (PBEJFEMAHBK == null || KPADMDOFCMJ == null || PGILPJMHDDC == null)
		{
			return false;
		}
		CinemachineVirtualCamera cinemachineVirtualCamera = GKKDKEBCILA();
		int num = PFFLAHODBLN.IndexOf(cinemachineVirtualCamera);
		if (cinemachineVirtualCamera == null || num < 0 || num >= CAKPGCACPLI.Count)
		{
			return false;
		}
		NNNFFFJNNCF(cinemachineVirtualCamera, CAKPGCACPLI.get_Item(num));
		int cGPDPNMJNGG = ++EDFAOKJCFOL;
		JDHOGGNIPLG(PGILPJMHDDC, KFJOOIOFEIC.Preparing);
		APBNIPFFHMH(0f, HKMNAAHGGBM: false);
		CAKCDOEMBJN(cinemachineVirtualCamera);
		HMLCKNFDNFE = StartCoroutine(KLILLCIILFN(cGPDPNMJNGG, cinemachineVirtualCamera, GLMHFKJLMDP, PAPJDGEPNMB, MMBMHNJLFFH, HJMKCLFPFAO, GKIJPCNBKCC));
		return true;
	}

	private float JBENHMMFOAC()
	{
		float num = ((PNOPFDOFOJH == null) ? 1f : PNOPFDOFOJH.CameraMoveDistance);
		if (!KHJMECKLPGG(num))
		{
			return 1f;
		}
		return Mathf.Max(0f, num);
	}

	private bool AIAOFCGFAFP(uint GLMHFKJLMDP, FDHHFHFDMNC PAPJDGEPNMB, bool MMBMHNJLFFH)
	{
		int num = (int)(PAPJDGEPNMB - 2);
		if (num < 0 || num >= 3)
		{
			return false;
		}
		bool flag = !KJPDFFBMDIE[num] || NJIPEPOMNPF[num] != GLMHFKJLMDP;
		EAFJJICBECF();
		if (flag && (LNLDOOJLOAB(IEOACMJIGIG[num]) || LNLDOOJLOAB(ONIEJIGMHNE[num])))
		{
			return true;
		}
		if (!MMBMHNJLFFH)
		{
			return false;
		}
		if (flag || !MOAAECINOEI[num] || HEAEDANGPAK[num] != GLMHFKJLMDP)
		{
			return LNLDOOJLOAB(ONIEJIGMHNE[num]);
		}
		return false;
	}

	public void BEFIIJOIKCD(bool IKAEMNDBEFF)
	{
	}

	public void CPHKJGGJCAK(uint GLMHFKJLMDP, int JFDBEBMJNEE, bool MMBMHNJLFFH)
	{
		if (NPDMGKJOMDO() && JFDBEBMJNEE >= 0 && JFDBEBMJNEE < 3)
		{
			FDHHFHFDMNC fDHHFHFDMNC = (FDHHFHFDMNC)(2 + JFDBEBMJNEE);
			if (MCDLMLLFKIA && KGGKHHPODHL == fDHHFHFDMNC && GHHFCOINGNB == GLMHFKJLMDP && KBGAPIKDAKF == MMBMHNJLFFH && ADIJNCHCGBJ(GLMHFKJLMDP, fDHHFHFDMNC, MMBMHNJLFFH))
			{
				PKMCADKMLAF(GLMHFKJLMDP, fDHHFHFDMNC, NBJAKDNBEJJ, HPMKKJHLDFO: true, MMBMHNJLFFH);
			}
		}
	}

	private void HKLHKPMIJKD(bool HPMKKJHLDFO)
	{
		if (NPDMGKJOMDO())
		{
			if (!HPMKKJHLDFO)
			{
				PBEJFEMAHBK.enabled = false;
			}
			int num = PKJGLEDPLDM(FDHHFHFDMNC.Weapon);
			CinemachineVirtualCameraBase nKAHKKJICGA = NJLEOHMFOEM[num];
			NLLENAFMJAG();
			HADPFJMNABF(CFCEAJCCJPF: false);
			DMPOKENJAHF = false;
			APBNIPFFHMH(HPMKKJHLDFO ? DEGAAPHDHJC(KLPJMDKKFFB: false) : 0f, HKMNAAHGGBM: false);
			CAKCDOEMBJN(nKAHKKJICGA);
			BIIDLLMEAFM(0u, FDHHFHFDMNC.Weapon, null, MMBMHNJLFFH: false);
			MLEBLLDGCNH();
			if (!HPMKKJHLDFO)
			{
				PBEJFEMAHBK.enabled = true;
			}
		}
	}

	public void PKMCADKMLAF(uint GLMHFKJLMDP, FDHHFHFDMNC PAPJDGEPNMB, GameObject PLLEJDJOAOE, bool HPMKKJHLDFO = true, bool MMBMHNJLFFH = false)
	{
		if (!NPDMGKJOMDO())
		{
			return;
		}
		if (PKJGLEDPLDM(PAPJDGEPNMB) < 0)
		{
			LoggerHelper.ErrorFormat("ES编队不支持的镜头类型:{0}", PAPJDGEPNMB);
			return;
		}
		bool flag = BJGHNPMBEDJ(PAPJDGEPNMB);
		bool flag2 = ((HPMKKJHLDFO && MCDLMLLFKIA && BJGHNPMBEDJ(KGGKHHPODHL)) & flag) && KGGKHHPODHL != PAPJDGEPNMB;
		float num = DEGAAPHDHJC(flag2);
		bool flag3 = flag2 && num > 0f && JBENHMMFOAC() > 0f;
		bool flag4 = flag && ADIJNCHCGBJ(GLMHFKJLMDP, PAPJDGEPNMB, MMBMHNJLFFH);
		CinemachineVirtualCameraBase cinemachineVirtualCameraBase = (flag ? BHNOEDMPFHL(PAPJDGEPNMB, MMBMHNJLFFH) : null);
		bool flag5 = MCDLMLLFKIA && KGGKHHPODHL == PAPJDGEPNMB && GHHFCOINGNB == GLMHFKJLMDP && KBGAPIKDAKF == MMBMHNJLFFH;
		if ((HPMKKJHLDFO & flag & flag5) && cinemachineVirtualCameraBase != null && HMLCKNFDNFE != null && GFDNBPBACHK == cinemachineVirtualCameraBase)
		{
			BIIDLLMEAFM(GLMHFKJLMDP, PAPJDGEPNMB, PLLEJDJOAOE, MMBMHNJLFFH);
			return;
		}
		if ((flag & flag5) && !flag4 && cinemachineVirtualCameraBase != null)
		{
			BIIDLLMEAFM(GLMHFKJLMDP, PAPJDGEPNMB, PLLEJDJOAOE, MMBMHNJLFFH);
			if (HPMKKJHLDFO && ECPNAHINDHF(cinemachineVirtualCameraBase))
			{
				return;
			}
			if (PBEJFEMAHBK != null && !PBEJFEMAHBK.IsBlending && PBEJFEMAHBK.ActiveVirtualCamera == cinemachineVirtualCameraBase)
			{
				NLCBLECHEOL(cinemachineVirtualCameraBase);
				return;
			}
		}
		if (!flag3 || GFDNBPBACHK == null)
		{
			DMPOKENJAHF = false;
		}
		if (!HPMKKJHLDFO)
		{
			PBEJFEMAHBK.enabled = false;
		}
		bool num2 = ((HPMKKJHLDFO && num > 0f) & flag) && ((flag4 && AIAOFCGFAFP(GLMHFKJLMDP, PAPJDGEPNMB, MMBMHNJLFFH)) || (flag3 && !PBEJFEMAHBK.CurrentCameraState.HasLookAt));
		NLLENAFMJAG();
		HADPFJMNABF(CFCEAJCCJPF: false);
		if (num2 && MOOBMDHEICM(GLMHFKJLMDP, PAPJDGEPNMB, MMBMHNJLFFH, num, flag3, cinemachineVirtualCameraBase))
		{
			BIIDLLMEAFM(GLMHFKJLMDP, PAPJDGEPNMB, PLLEJDJOAOE, MMBMHNJLFFH);
			return;
		}
		if (!KDDHCBNOPEK(GLMHFKJLMDP, PAPJDGEPNMB, MMBMHNJLFFH, out var NKAHKKJICGA))
		{
			COLIFOEEGJL();
			if (!HPMKKJHLDFO)
			{
				PBEJFEMAHBK.enabled = true;
			}
			return;
		}
		if (HPMKKJHLDFO & flag)
		{
			JDHOGGNIPLG(NKAHKKJICGA, flag3 ? KFJOOIOFEIC.Preparing : KFJOOIOFEIC.Final);
		}
		if (flag3 && OLBLFNKENGE(NKAHKKJICGA, num))
		{
			BIIDLLMEAFM(GLMHFKJLMDP, PAPJDGEPNMB, PLLEJDJOAOE, MMBMHNJLFFH);
			return;
		}
		if (flag3)
		{
			BNDMHHFPGIJ = KFJOOIOFEIC.Final;
		}
		APBNIPFFHMH(HPMKKJHLDFO ? num : 0f, flag3);
		CAKCDOEMBJN(NKAHKKJICGA);
		BIIDLLMEAFM(GLMHFKJLMDP, PAPJDGEPNMB, PLLEJDJOAOE, MMBMHNJLFFH);
		if (!HPMKKJHLDFO)
		{
			PBEJFEMAHBK.enabled = true;
		}
	}

	private void DBICMJHEFKP(CinemachineVirtualCameraBase NBKOHMKKJII)
	{
		if (!(NBKOHMKKJII == null))
		{
			CmBlendFinishedNotifier cmBlendFinishedNotifier = NBKOHMKKJII.gameObject.GetComponent<CmBlendFinishedNotifier>();
			if (cmBlendFinishedNotifier == null)
			{
				cmBlendFinishedNotifier = NBKOHMKKJII.gameObject.AddComponent<CmBlendFinishedNotifier>();
			}
			if (cmBlendFinishedNotifier.OnBlendFinished == null)
			{
				cmBlendFinishedNotifier.OnBlendFinished = new CmBlendFinishedNotifier.MDKHDNMLILA();
			}
			if (cmBlendFinishedNotifier.OnCameraActiveWithoutBlendingCallback == null)
			{
				cmBlendFinishedNotifier.OnCameraActiveWithoutBlendingCallback = new CmBlendFinishedNotifier.MDKHDNMLILA();
			}
			cmBlendFinishedNotifier.OnBlendFinished.AddListener(DNGJEEOEGJA);
			cmBlendFinishedNotifier.OnCameraActiveWithoutBlendingCallback.AddListener(ONBLAHKLALO);
		}
	}

	private Vector3 OMIGPBFOIEO(int JFDBEBMJNEE)
	{
		string text = string.Empty;
		switch (JFDBEBMJNEE)
		{
		case 0:
			text = LKPKEOCIFAI.JAFAGPANAJJ.PBMFGKOCPAB;
			break;
		case 1:
			text = LKPKEOCIFAI.JAFAGPANAJJ.EGJPNHIHMNK;
			break;
		case 2:
			text = LKPKEOCIFAI.JAFAGPANAJJ.OAAMHDIBHPM;
			break;
		}
		string[] array = text.Split(',');
		if (array.Length < 3)
		{
			LoggerHelper.Error("Length error...");
			return Vector3.zero;
		}
		if (float.TryParse(array[0], out var result) && float.TryParse(array[1], out var result2) && float.TryParse(array[2], out var result3))
		{
			return new Vector3(result, result2, result3);
		}
		LoggerHelper.ErrorFormat("Parse error,X:{0},Y:{1},Z:{2}...", array[0], array[1], array[2]);
		return Vector3.zero;
	}

	private void APBNIPFFHMH(float MKLGCENPBKL, bool HKMNAAHGGBM)
	{
		if (!(PBEJFEMAHBK == null))
		{
			CinemachineBlendDefinition lPOPAPFGAEN = LPOPAPFGAEN;
			lPOPAPFGAEN.m_Time = Mathf.Max(0f, MKLGCENPBKL);
			if (HKMNAAHGGBM)
			{
				lPOPAPFGAEN.m_Style = CinemachineBlendDefinition.Style.Custom;
				lPOPAPFGAEN.m_CustomCurve = NFBKDOEOGGJ();
			}
			PBEJFEMAHBK.m_DefaultBlend = lPOPAPFGAEN;
		}
	}

	public void LDKOOJIPNPH()
	{
		FOOADINHBGI();
		FCODNMLDDFM();
		EMIPNJMDOJG();
	}

	[CompilerGenerated]
	private void EKKLAPAPMCE(float NECKPKCEBJM)
	{
		if (BAENNCJPODH != null)
		{
			BAENNCJPODH.solver.IKPositionWeight = NECKPKCEBJM;
		}
	}

	private void CAKCDOEMBJN(CinemachineVirtualCameraBase NKAHKKJICGA)
	{
		if (NKAHKKJICGA != null)
		{
			CinemachineVirtualCamera cinemachineVirtualCamera = NKAHKKJICGA as CinemachineVirtualCamera;
			if (!NKAHKKJICGA.gameObject.activeSelf && cinemachineVirtualCamera != null && FLMEFBKKIBC(cinemachineVirtualCamera))
			{
				Transform lookAt = cinemachineVirtualCamera.LookAt;
				cinemachineVirtualCamera.LookAt = null;
				NKAHKKJICGA.gameObject.SetActive(value: true);
				cinemachineVirtualCamera.LookAt = lookAt;
			}
			else
			{
				NKAHKKJICGA.gameObject.SetActive(value: true);
			}
		}
		for (int i = 0; i < NJLEOHMFOEM.Length; i++)
		{
			if (!(NJLEOHMFOEM[i] == null))
			{
				NJLEOHMFOEM[i].gameObject.SetActive(NJLEOHMFOEM[i] == NKAHKKJICGA);
			}
		}
		if (ONIEJIGMHNE != null)
		{
			CinemachineVirtualCamera[] oNIEJIGMHNE = ONIEJIGMHNE;
			foreach (CinemachineVirtualCamera cinemachineVirtualCamera2 in oNIEJIGMHNE)
			{
				if (cinemachineVirtualCamera2 != null)
				{
					cinemachineVirtualCamera2.gameObject.SetActive(cinemachineVirtualCamera2 == NKAHKKJICGA);
				}
			}
		}
		foreach (CinemachineVirtualCamera item in PFFLAHODBLN)
		{
			if (item != null)
			{
				item.gameObject.SetActive(item == NKAHKKJICGA);
			}
		}
		foreach (CinemachineVirtualCamera item2 in EBDMJGJHOMD)
		{
			if (item2 != null)
			{
				item2.gameObject.SetActive(item2 == NKAHKKJICGA);
			}
		}
	}

	private float DEGAAPHDHJC(bool KLPJMDKKFFB)
	{
		float num;
		if (PNOPFDOFOJH == null)
		{
			num = 0.6f;
		}
		else
		{
			num = (KLPJMDKKFFB ? PNOPFDOFOJH.LookAtCloseUpTransitionTime : PNOPFDOFOJH.LookAtTransitionTime);
		}
		if (!KHJMECKLPGG(num))
		{
			return 0.6f;
		}
		return Mathf.Max(0f, num);
	}

	public void LDHDCIHLNME(int LMOJOLOLOCJ, Color DEMILDDLMBN)
	{
		if (GCHHKDPLKDL.Length <= LMOJOLOLOCJ || GCHHKDPLKDL[LMOJOLOLOCJ] == null)
		{
			return;
		}
		foreach (Material item in GCHHKDPLKDL[LMOJOLOLOCJ])
		{
			GCFILGHFDMN.ACADNFGLFPG(item, DEMILDDLMBN);
		}
	}

	private void Update()
	{
		if (test && (testGunId != AJMPJOKEEOM || testType != FMCBHFHLAEP))
		{
			PKMCADKMLAF(testGunId, testType, testCaptainModel);
		}
	}

	private bool HDIPMMJFHMH(CinemachineVirtualCameraBase AEILFKFIJHP)
	{
		if (!MCDLMLLFKIA || AEILFKFIJHP == null)
		{
			return false;
		}
		if (BJGHNPMBEDJ(KGGKHHPODHL))
		{
			return BHNOEDMPFHL(KGGKHHPODHL, KBGAPIKDAKF) == AEILFKFIJHP;
		}
		int num = PKJGLEDPLDM(KGGKHHPODHL);
		if (num >= 0 && num < NJLEOHMFOEM.Length)
		{
			return NJLEOHMFOEM[num] == AEILFKFIJHP;
		}
		return false;
	}

	private void JLFJILKFCFN(int JFDBEBMJNEE, uint GLMHFKJLMDP)
	{
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= 3 || (KJPDFFBMDIE[JFDBEBMJNEE] && NJIPEPOMNPF[JFDBEBMJNEE] == GLMHFKJLMDP))
		{
			return;
		}
		BCDPILCBBCE(JFDBEBMJNEE);
		bool flag = true;
		LHADPNKPPBN dataById = LKPKEOCIFAI.HLLJDFHBBKI.GetDataById(GLMHFKJLMDP, ignoreEmpty: true);
		if (dataById != null)
		{
			GDACGAEBKJM dataById2 = LKPKEOCIFAI.CCMJJFGNCMC.GetDataById(dataById.BJBAANGFLPF);
			if (dataById2 != null)
			{
				RepeatedField<double> repeatedField = null;
				RepeatedField<double> repeatedField2 = null;
				switch (JFDBEBMJNEE)
				{
				case 0:
					repeatedField = dataById2.EBLPOCELOEF;
					repeatedField2 = dataById2.MENMHMLFJHJ;
					break;
				case 1:
					repeatedField = dataById2.POOKEPJGEGB;
					repeatedField2 = dataById2.OEBIBOBIFNH;
					break;
				case 2:
					repeatedField = dataById2.BEIEFGMJDLD;
					repeatedField2 = dataById2.CADFBFIPICO;
					break;
				}
				if (repeatedField != null && repeatedField2 != null && repeatedField.Count >= 3 && repeatedField2.Count >= 3)
				{
					Vector3 aFEANGCIHIP = new Vector3((float)repeatedField[0], (float)repeatedField[1], (float)repeatedField[2]);
					Vector3 pGLCAPKNPGF = new Vector3((float)repeatedField2[0], (float)repeatedField2[1], (float)repeatedField2[2]);
					NCDBFFJEOKI(JFDBEBMJNEE, aFEANGCIHIP, pGLCAPKNPGF, 0f, 0f, 0f, 0f, 0f);
					flag = false;
				}
			}
		}
		if (flag)
		{
			NCDBFFJEOKI(JFDBEBMJNEE, OMIGPBFOIEO(JFDBEBMJNEE), KJFKOLBABJB(JFDBEBMJNEE), 0f, 0f, 0f, 0f, 0f);
		}
		HLONILHDGIL(JFDBEBMJNEE);
		FHDALPJIJDI(JFDBEBMJNEE, flag);
		KJPDFFBMDIE[JFDBEBMJNEE] = true;
		NJIPEPOMNPF[JFDBEBMJNEE] = GLMHFKJLMDP;
		MOAAECINOEI[JFDBEBMJNEE] = false;
	}

	public void PFICLEPBOCG(bool HPMKKJHLDFO = false)
	{
		HKLHKPMIJKD(HPMKKJHLDFO);
	}

	private void NLCBLECHEOL(CinemachineVirtualCameraBase AEILFKFIJHP)
	{
		cameraBlendFinished?.Invoke(AEILFKFIJHP);
		cameraBlendFinished.RemoveAllListeners();
	}

	private void EMIPNJMDOJG()
	{
		if (!(KPADMDOFCMJ == null) && PMMNMKODPPO)
		{
			KPADMDOFCMJ.cullingMask = CFAJACIMOMK;
			PMMNMKODPPO = false;
		}
	}

	private void NNNFFFJNNCF(CinemachineVirtualCamera KAMKKJJOCEM, GameObject MGDCJLOOPNK)
	{
		CameraState currentCameraState = PBEJFEMAHBK.CurrentCameraState;
		Transform transform = KPADMDOFCMJ.transform;
		Vector3 position;
		if (currentCameraState.HasLookAt)
		{
			position = currentCameraState.ReferenceLookAt;
		}
		else
		{
			int num = (int)(KGGKHHPODHL - 2);
			position = ((BJGHNPMBEDJ(KGGKHHPODHL) && num >= 0 && num < GLGAHNKKCIM.Length && GLGAHNKKCIM[num] != null) ? GLGAHNKKCIM[num].transform.position : (transform.position + transform.forward * cameraTargetDistance));
		}
		MGDCJLOOPNK.transform.position = position;
		KAMKKJJOCEM.Follow = null;
		KAMKKJJOCEM.LookAt = MGDCJLOOPNK.transform;
		KAMKKJJOCEM.m_Lens = LensSettings.FromCamera(KPADMDOFCMJ);
		KAMKKJJOCEM.transform.SetPositionAndRotation(transform.position, transform.rotation);
		KAMKKJJOCEM.PreviousStateIsValid = false;
		KAMKKJJOCEM.ForceCameraPosition(transform.position, transform.rotation);
	}

	public void ANGBPAOJLPO()
	{
		List<Tweener>[] oMDMACHFKNJ = OMDMACHFKNJ;
		for (int i = 0; i < oMDMACHFKNJ.Length; i++)
		{
			foreach (Tweener item in oMDMACHFKNJ[i])
			{
				item?.Pause();
			}
		}
	}
}
