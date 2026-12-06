using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.AI;

namespace GF.DarKov;

[DisallowMultipleComponent]
public sealed class DarKovRuntimeNavMeshRegion : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class MDBIGGJCJHE : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DarKovRuntimeNavMeshRegion _003C_003E4__this;

		public int generation;

		private NavMeshData _003CstagingData_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0003: Invalid comparison between Unknown and F8
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((double)/*Error near IL_0005: Stack underflow*/ > ((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/])
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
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
				//IL_0003: Invalid comparison between Unknown and F8
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((double)/*Error near IL_0005: Stack underflow*/ > ((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/])
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public MDBIGGJCJHE(int _003C_003E1__state)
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
			DarKovRuntimeNavMeshRegion darKovRuntimeNavMeshRegion = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				bool flag = darKovRuntimeNavMeshRegion.GLJMIKCKBDL.AGOMJJPIGOP != null;
				darKovRuntimeNavMeshRegion.BFNMHCFDELN = ((!flag) ? LJAPCIFBJGK.Building : LJAPCIFBJGK.Rebuilding);
				if (!flag)
				{
					darKovRuntimeNavMeshRegion.FFOHPKIKDCM(DOPNDNCHIAB: false);
				}
				_003CstagingData_003E5__2 = new NavMeshData(darKovRuntimeNavMeshRegion.GLJMIKCKBDL.JBMKPLJNBDA)
				{
					name = darKovRuntimeNavMeshRegion.gameObject.name + "_Runtime",
					position = darKovRuntimeNavMeshRegion.GLJMIKCKBDL.transform.position,
					rotation = darKovRuntimeNavMeshRegion.GLJMIKCKBDL.transform.rotation
				};
				darKovRuntimeNavMeshRegion.NOHKJMPCLJL = _003CstagingData_003E5__2;
				AsyncOperation asyncOperation = null;
				try
				{
					asyncOperation = darKovRuntimeNavMeshRegion.GLJMIKCKBDL.CKAOJPBOECF(_003CstagingData_003E5__2);
				}
				catch (Exception ex)
				{
					UnityEngine.Object.Destroy(_003CstagingData_003E5__2);
					darKovRuntimeNavMeshRegion.LNNOLOEDJAN(ex.Message);
					return false;
				}
				if (asyncOperation == null)
				{
					UnityEngine.Object.Destroy(_003CstagingData_003E5__2);
					darKovRuntimeNavMeshRegion.LNNOLOEDJAN("NavMeshSurface.UpdateNavMesh 未返回异步操作");
					return false;
				}
				_003C_003E2__current = asyncOperation;
				_003C_003E1__state = 1;
				return true;
			}
			case 1:
			{
				_003C_003E1__state = -1;
				darKovRuntimeNavMeshRegion.BNKOHCAMCIO = null;
				darKovRuntimeNavMeshRegion.NOHKJMPCLJL = null;
				if (generation != darKovRuntimeNavMeshRegion.CFKCGHHGHHE || !darKovRuntimeNavMeshRegion || !darKovRuntimeNavMeshRegion.isActiveAndEnabled)
				{
					UnityEngine.Object.Destroy(_003CstagingData_003E5__2);
					return false;
				}
				NavMeshData navMeshData = darKovRuntimeNavMeshRegion.GLJMIKCKBDL.AGOMJJPIGOP;
				NavMeshData kPNIBOADKFF = darKovRuntimeNavMeshRegion.KPNIBOADKFF;
				if (darKovRuntimeNavMeshRegion.FFNKEICNBLN && DMAIBPDOCDD.PHJDODJPJOB != null)
				{
					darKovRuntimeNavMeshRegion.FFOHPKIKDCM(DOPNDNCHIAB: false);
					DMAIBPDOCDD.PHJDODJPJOB.GADBEDGFBJA(darKovRuntimeNavMeshRegion.PBKALMJHNED, darKovRuntimeNavMeshRegion.GLJMIKCKBDL);
					darKovRuntimeNavMeshRegion.FFNKEICNBLN = false;
				}
				darKovRuntimeNavMeshRegion.GLJMIKCKBDL.DAOJPPHNMNE();
				darKovRuntimeNavMeshRegion.GLJMIKCKBDL.AGOMJJPIGOP = _003CstagingData_003E5__2;
				darKovRuntimeNavMeshRegion.GLJMIKCKBDL.AKHINCPIMIJ();
				darKovRuntimeNavMeshRegion.KPNIBOADKFF = _003CstagingData_003E5__2;
				if (!darKovRuntimeNavMeshRegion.COCANDOIOMH())
				{
					darKovRuntimeNavMeshRegion.GLJMIKCKBDL.DAOJPPHNMNE();
					darKovRuntimeNavMeshRegion.GLJMIKCKBDL.AGOMJJPIGOP = navMeshData;
					if (navMeshData != null)
					{
						darKovRuntimeNavMeshRegion.GLJMIKCKBDL.AKHINCPIMIJ();
					}
					darKovRuntimeNavMeshRegion.KPNIBOADKFF = kPNIBOADKFF;
					UnityEngine.Object.Destroy(_003CstagingData_003E5__2);
					darKovRuntimeNavMeshRegion.LNNOLOEDJAN("运行时地块注册失败");
					return false;
				}
				if (kPNIBOADKFF != null && kPNIBOADKFF != _003CstagingData_003E5__2)
				{
					UnityEngine.Object.Destroy(kPNIBOADKFF);
				}
				if (darKovRuntimeNavMeshRegion.AGICPADJGGH)
				{
					darKovRuntimeNavMeshRegion.MLHGBLNDFJI();
				}
				darKovRuntimeNavMeshRegion.BFNMHCFDELN = LJAPCIFBJGK.Loaded;
				return false;
			}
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
	private sealed class JBIDBMJMFHL : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DarKovRuntimeNavMeshRegion _003C_003E4__this;

		public Bounds bounds;

		private HashSet<NOIBENINIII> _003Centities_003E5__2;

		private Dictionary<NOIBENINIII, Vector3> _003Cpositions_003E5__3;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((int[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (int)/*Error near IL_0003: Stack underflow*/;
				if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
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
				((int[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (int)/*Error near IL_0003: Stack underflow*/;
				if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public JBIDBMJMFHL(int _003C_003E1__state)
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
			DarKovRuntimeNavMeshRegion darKovRuntimeNavMeshRegion = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				_003Centities_003E5__2 = new HashSet<NOIBENINIII>();
				bool flag = darKovRuntimeNavMeshRegion.NLPHPAHNIGC && darKovRuntimeNavMeshRegion.enemyDetectionDepth > 0f;
				if (flag)
				{
					DMAIBPDOCDD.DDIEJIKCEEN?.CNLPBBCAOFO(GAOIAFMJJNA.EnemyEntity, ref _003Centities_003E5__2);
				}
				NOIBENINIII nOIBENINIII = DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.AGKLHECLKBL;
				if ((nOIBENINIII != null) & flag)
				{
					_003Centities_003E5__2.Add(nOIBENINIII);
				}
				_003Cpositions_003E5__3 = new Dictionary<NOIBENINIII, Vector3>();
				foreach (NOIBENINIII item in _003Centities_003E5__2)
				{
					if (item != null && !item.PCEENLDJAOB && !item.CLGIGBJFFBF && item.IGIGMFBACPM && !item.COAJIAIFHLN.FJNNLOIDOAN)
					{
						Vector3 vector = item.COAJIAIFHLN.NNIKPDKALCI;
						if (MBCDGFBNCFK(bounds, vector))
						{
							_003Cpositions_003E5__3.Add(item, vector);
						}
					}
				}
				if (nOIBENINIII != null && MBCDGFBNCFK(bounds, nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI))
				{
					nOIBENINIII.FLOFFJEJKGL?.GLJFIMJLCNH(darKovRuntimeNavMeshRegion);
				}
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			case 1:
				_003C_003E1__state = -1;
				_003C_003E2__current = null;
				_003C_003E1__state = 2;
				return true;
			case 2:
			{
				_003C_003E1__state = -1;
				darKovRuntimeNavMeshRegion.DLDHGMFCAKM = null;
				if (!darKovRuntimeNavMeshRegion.FFNKEICNBLN || darKovRuntimeNavMeshRegion.GLJMIKCKBDL == null)
				{
					return false;
				}
				NavMeshQueryFilter mODJLNFBHEH = new NavMeshQueryFilter
				{
					agentTypeID = darKovRuntimeNavMeshRegion.GLJMIKCKBDL.JBMKPLJNBDA,
					areaMask = -1
				};
				int num2 = 0;
				foreach (KeyValuePair<NOIBENINIII, Vector3> item2 in _003Cpositions_003E5__3)
				{
					NOIBENINIII key = item2.Key;
					if (key == null || key.PCEENLDJAOB || key.CLGIGBJFFBF || !key.IGIGMFBACPM || key.COAJIAIFHLN.FJNNLOIDOAN)
					{
						continue;
					}
					Vector3 value = item2.Value;
					if (!darKovRuntimeNavMeshRegion.MPENNMHHLAP(value, bounds, mODJLNFBHEH, out var IEELGIJIDAL))
					{
						UnityEngine.Debug.LogWarning($"[RuntimeNavMesh] Cannot relocate entity {key.EJNJEKKMDMC} below region {darKovRuntimeNavMeshRegion.PBKALMJHNED} at {value}", darKovRuntimeNavMeshRegion);
					}
					else if (darKovRuntimeNavMeshRegion.EKCJNFLOOMG(value, IEELGIJIDAL))
					{
						Vector3 IEELGIJIDAL2 = IEELGIJIDAL;
						if (!darKovRuntimeNavMeshRegion.relocateEnemiesToCurrentNavMesh && !MOJIACJJNHA(value, bounds, mODJLNFBHEH, out IEELGIJIDAL2))
						{
							UnityEngine.Debug.LogWarning($"[RuntimeNavMesh] Cannot find nearby NavMesh for entity {key.EJNJEKKMDMC} at {value}", darKovRuntimeNavMeshRegion);
						}
						else if (key.FLOFFJEJKGL == null || !key.FLOFFJEJKGL.PHBJPBCNANB(IEELGIJIDAL2, 0.1f))
						{
							UnityEngine.Debug.LogWarning($"[RuntimeNavMesh] Cannot rebind entity {key.EJNJEKKMDMC} to {IEELGIJIDAL2}", darKovRuntimeNavMeshRegion);
						}
						else
						{
							num2++;
						}
					}
				}
				UnityEngine.Debug.Log($"[RuntimeNavMesh] Entity relocation region={darKovRuntimeNavMeshRegion.PBKALMJHNED}, toCurrent={darKovRuntimeNavMeshRegion.relocateEnemiesToCurrentNavMesh}, entities={_003Centities_003E5__2.Count}, candidates={_003Cpositions_003E5__3.Count}, relocated={num2}, bounds={bounds}", darKovRuntimeNavMeshRegion);
				darKovRuntimeNavMeshRegion.MKILNKFLJMN = true;
				DMAIBPDOCDD.PHJDODJPJOB?.BPEGOHGHJIO.KPOBJBNKLJP();
				return false;
			}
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
	private NavMeshLink[] authoredLinks;

	private readonly Dictionary<NavMeshLink, Vector3[]> GMNCIOIHINE = new Dictionary<NavMeshLink, Vector3[]>();

	[SerializeField]
	private NavMeshSurface surface;

	[SerializeField]
	private GameObject[] bakeSourceObjects;

	[SerializeField]
	[Tooltip("开启：将玩家和怪物拉到当前区域 NavMesh；关闭：移到附近可行走的 NavMesh。")]
	private bool relocateEnemiesToCurrentNavMesh = true;

	[SerializeField]
	[Min(0f)]
	private float enemyDetectionDepth = 5f;

	private uint PBKALMJHNED;

	private bool BNIDCBOEDBD = true;

	private bool NLPHPAHNIGC = true;

	private bool CMHFEGKENMA;

	private bool OAGBDKININH = true;

	private bool CIPGOHOCHPI;

	private bool JMIENIPDMAI = true;

	private Bounds CLIOIGBEMGL = new Bounds(Vector3.zero, new Vector3(10f, 5f, 10f));

	private bool AGICPADJGGH = true;

	private LayerMask CJACDGLMIGL = -1;

	private float NFHELPJOJGF = 1f;

	private float OKNJGFIOHEP = 2f;

	private float CNKPNDFACNE = 0.5f;

	private int IIFEGJGOCJM = -1;

	private NavMeshData KPNIBOADKFF;

	private ADKKBAEMDBP IGNDOOKMBIF;

	private NavMeshData NOHKJMPCLJL;

	private Coroutine BNKOHCAMCIO;

	private int CFKCGHHGHHE;

	private bool FFNKEICNBLN;

	private bool MAAFPINHOPD;

	private bool JFGAKJIGOLD;

	private bool JLFFBHDLGLP;

	private EMKDCEAOPID KDFOEEGPDIE;

	private Coroutine DLDHGMFCAKM;

	private bool MKILNKFLJMN;

	private const float GFJAFKKJJKO = 0.1f;

	private const float KOBEEDPCNDM = 5000f;

	[CompilerGenerated]
	private LJAPCIFBJGK FFOFOBKPMKD__BackingField;

	[CompilerGenerated]
	private Action GEPONEKIJGB__BackingField;

	[CompilerGenerated]
	private bool PMHDNOMJDJH__BackingField;

	public LJAPCIFBJGK BFNMHCFDELN
	{
		[CompilerGenerated]
		get
		{
			return FFOFOBKPMKD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FFOFOBKPMKD__BackingField = value;
		}
	}

	public NavMeshSurface GLJMIKCKBDL
	{
		get
		{
			if (!(surface != null))
			{
				return surface = GetComponentInChildren<NavMeshSurface>(includeInactive: true);
			}
			return surface;
		}
	}

	public bool PJFOKNPFLKF
	{
		get
		{
			return CIPGOHOCHPI;
		}
		set
		{
			CIPGOHOCHPI = value;
		}
	}

	public bool JDPEEEHNBAI
	{
		get
		{
			return AGICPADJGGH;
		}
		set
		{
			AGICPADJGGH = value;
		}
	}

	public bool HKEHOLENDNK
	{
		get
		{
			return BNIDCBOEDBD;
		}
		set
		{
			BNIDCBOEDBD = value;
		}
	}

	public bool FAIEDPIBLML
	{
		get
		{
			return NLPHPAHNIGC;
		}
		set
		{
			NLPHPAHNIGC = value;
		}
	}

	public Action CGMECBHEBPH
	{
		[CompilerGenerated]
		get
		{
			return GEPONEKIJGB__BackingField;
		}
		[CompilerGenerated]
		set
		{
			GEPONEKIJGB__BackingField = value;
		}
	}

	public bool BINJHGPIMCI => FFNKEICNBLN;

	public bool MPKKMGGENOG
	{
		[CompilerGenerated]
		get
		{
			return PMHDNOMJDJH__BackingField;
		}
		[CompilerGenerated]
		set
		{
			PMHDNOMJDJH__BackingField = value;
		}
	}

	public bool KNHDOPKMDLM
	{
		get
		{
			return relocateEnemiesToCurrentNavMesh;
		}
		set
		{
			relocateEnemiesToCurrentNavMesh = value;
		}
	}

	internal OBAMLPPEGNF FJIDCOKDAKK
	{
		get
		{
			if (BFNMHCFDELN != LJAPCIFBJGK.Failed)
			{
				if (BFNMHCFDELN != LJAPCIFBJGK.Unloaded)
				{
					if (BFNMHCFDELN != LJAPCIFBJGK.Loaded || !FFNKEICNBLN || !MKILNKFLJMN)
					{
						return OBAMLPPEGNF.Pending;
					}
					return OBAMLPPEGNF.Ready;
				}
				return OBAMLPPEGNF.Cancelled;
			}
			return OBAMLPPEGNF.Failed;
		}
	}

	private void EMJFHMEFBKO()
	{
		if (CGMECBHEBPH != null)
		{
			CGMECBHEBPH();
		}
		else
		{
			if (authoredLinks == null || authoredLinks.Length == 0)
			{
				return;
			}
			NavMeshLink[] array = authoredLinks;
			foreach (NavMeshLink navMeshLink in array)
			{
				if (!(navMeshLink == null))
				{
					if (!GMNCIOIHINE.TryGetValue(navMeshLink, out var value))
					{
						value = new Vector3[2] { navMeshLink.JNLDMJGCKEP, navMeshLink.EGOOMCHELHO };
						GMNCIOIHINE.Add(navMeshLink, value);
					}
					if (OLBHDCODNLG(navMeshLink, value[0], out var KGAEJDIDLME))
					{
						navMeshLink.JNLDMJGCKEP = FKCJCFEFOBJ(navMeshLink, KGAEJDIDLME);
					}
					if (OLBHDCODNLG(navMeshLink, value[1], out var KGAEJDIDLME2))
					{
						navMeshLink.EGOOMCHELHO = FKCJCFEFOBJ(navMeshLink, KGAEJDIDLME2);
					}
				}
			}
		}
	}

	private void DJOCEBBDABE()
	{
		CFKCGHHGHHE++;
		if (BNKOHCAMCIO != null)
		{
			StopCoroutine(BNKOHCAMCIO);
			BNKOHCAMCIO = null;
		}
		if (NOHKJMPCLJL != null)
		{
			UnityEngine.Object.Destroy(NOHKJMPCLJL);
			NOHKJMPCLJL = null;
		}
	}

	private static bool MBCDGFBNCFK(Bounds DFADCJIPDON, Vector3 OPADFCOKLIM)
	{
		if (OPADFCOKLIM.x >= DFADCJIPDON.min.x && OPADFCOKLIM.x <= DFADCJIPDON.max.x && OPADFCOKLIM.z >= DFADCJIPDON.min.z)
		{
			return OPADFCOKLIM.z <= DFADCJIPDON.max.z;
		}
		return false;
	}

	private void AEJBDGMJDCP()
	{
		if (authoredLinks == null || authoredLinks.Length == 0)
		{
			authoredLinks = GetComponentsInChildren<NavMeshLink>(includeInactive: true);
		}
	}

	private bool EKCJNFLOOMG(Vector3 OPADFCOKLIM, Vector3 DHMMLMONFGL)
	{
		float num = DHMMLMONFGL.y - OPADFCOKLIM.y;
		if (num > 0.1f)
		{
			return num <= Mathf.Max(0f, enemyDetectionDepth);
		}
		return false;
	}

	[IteratorStateMachine(typeof(MDBIGGJCJHE))]
	private IEnumerator NOHMOMFILKL(int AFPNBBOHOEO)
	{
		//yield-return decompiler failed: Could not find currentField
		return new MDBIGGJCJHE(0)
		{
			_003C_003E4__this = this,
			generation = AFPNBBOHOEO
		};
	}

	public void OIABGGFHNCL()
	{
		IGNDOOKMBIF = null;
		IDJIBAKHKNL();
		EMKDCEAOPID eMKDCEAOPID = DMAIBPDOCDD.PHJDODJPJOB;
		if (KPNIBOADKFF != null)
		{
			NavMeshSurface navMeshSurface = GLJMIKCKBDL;
			if (navMeshSurface != null)
			{
				navMeshSurface.DAOJPPHNMNE();
				if (navMeshSurface.AGOMJJPIGOP == KPNIBOADKFF)
				{
					navMeshSurface.AGOMJJPIGOP = null;
				}
			}
			UnityEngine.Object.Destroy(KPNIBOADKFF);
			KPNIBOADKFF = null;
		}
		if (JLFFBHDLGLP)
		{
			KDFOEEGPDIE?.PIPLMGGOBLK(PBKALMJHNED);
			PBKALMJHNED = 0u;
			JLFFBHDLGLP = false;
			KDFOEEGPDIE = null;
		}
		eMKDCEAOPID?.FAJCGCOEAEF();
		BFNMHCFDELN = LJAPCIFBJGK.Unloaded;
	}

	private bool COCANDOIOMH()
	{
		if (GLJMIKCKBDL == null || GLJMIKCKBDL.AGOMJJPIGOP == null || !EDFDPDPBBFK(out var PGJKIKKCAPJ) || !NGMDPOIGFNE(out PGJKIKKCAPJ) || !IBGDNNDHBFJ(out var DFADCJIPDON))
		{
			return false;
		}
		if (IGNDOOKMBIF == null || IGNDOOKMBIF.MDOEPDEILIN != GLJMIKCKBDL.AGOMJJPIGOP || IGNDOOKMBIF.PGCAFIHFCDD != GLJMIKCKBDL.JBMKPLJNBDA)
		{
			IGNDOOKMBIF = LKDNGLIEFPB.FMGMCEJGNEJ(GLJMIKCKBDL.AGOMJJPIGOP, GLJMIKCKBDL.JBMKPLJNBDA);
		}
		if (IGNDOOKMBIF == null)
		{
			UnityEngine.Debug.LogWarning("[RuntimeNavMeshRegion] Data '" + GLJMIKCKBDL.AGOMJJPIGOP.name + "' has no polygons for " + $"Agent Type {GLJMIKCKBDL.JBMKPLJNBDA}; rebake the data before registering the region.", this);
			return false;
		}
		AEJBDGMJDCP();
		FFOHPKIKDCM(DOPNDNCHIAB: false);
		if (CGMECBHEBPH == null)
		{
			EMJFHMEFBKO();
		}
		FFNKEICNBLN = DMAIBPDOCDD.PHJDODJPJOB.FCAKPBHEEDD(PBKALMJHNED, GLJMIKCKBDL, DFADCJIPDON, CIPGOHOCHPI, authoredLinks, IGNDOOKMBIF);
		if (!FFNKEICNBLN)
		{
			FFOHPKIKDCM(DOPNDNCHIAB: false);
		}
		if (FFNKEICNBLN)
		{
			if (CGMECBHEBPH == null)
			{
				FFOHPKIKDCM(DOPNDNCHIAB: true);
			}
			BFNMHCFDELN = LJAPCIFBJGK.Loaded;
			LIPGADGOIFA();
			JJKNDJOIGMD(DFADCJIPDON);
		}
		return FFNKEICNBLN;
	}

	private void OnDisable()
	{
		bool mAAFPINHOPD = FFNKEICNBLN || BNKOHCAMCIO != null;
		IDJIBAKHKNL();
		MAAFPINHOPD = mAAFPINHOPD;
	}

	private bool NGMDPOIGFNE(out string PGJKIKKCAPJ)
	{
		PGJKIKKCAPJ = null;
		if (PBKALMJHNED == uint.MaxValue)
		{
			PGJKIKKCAPJ = "regionId cannot use the reserved uint.MaxValue";
			return false;
		}
		EMKDCEAOPID eMKDCEAOPID = DMAIBPDOCDD.PHJDODJPJOB;
		if (eMKDCEAOPID == null)
		{
			PGJKIKKCAPJ = "DarKovPathFindManager is not initialized";
			return false;
		}
		if (PBKALMJHNED != 0)
		{
			return true;
		}
		PBKALMJHNED = eMKDCEAOPID.OMCACEJEEJI();
		if (PBKALMJHNED == 0)
		{
			PGJKIKKCAPJ = "No runtime regionId is available";
			return false;
		}
		JLFFBHDLGLP = true;
		KDFOEEGPDIE = eMKDCEAOPID;
		return true;
	}

	private void FFOHPKIKDCM(bool DOPNDNCHIAB)
	{
		AEJBDGMJDCP();
		if (authoredLinks == null)
		{
			return;
		}
		NavMeshLink[] array = authoredLinks;
		foreach (NavMeshLink navMeshLink in array)
		{
			if (navMeshLink != null)
			{
				navMeshLink.enabled = DOPNDNCHIAB;
			}
		}
	}

	private void OnDestroy()
	{
		OIABGGFHNCL();
	}

	private void LNNOLOEDJAN(string PGJKIKKCAPJ)
	{
		BNKOHCAMCIO = null;
		NOHKJMPCLJL = null;
		UnityEngine.Debug.LogWarning($"[RuntimeNavMeshRegion] Build failed: region={PBKALMJHNED}, error={PGJKIKKCAPJ}", this);
		if (GLJMIKCKBDL == null || GLJMIKCKBDL.AGOMJJPIGOP == null || !COCANDOIOMH())
		{
			BFNMHCFDELN = LJAPCIFBJGK.Failed;
		}
	}

	private static bool MOJIACJJNHA(Vector3 OPADFCOKLIM, Bounds DFADCJIPDON, NavMeshQueryFilter MODJLNFBHEH, out Vector3 IEELGIJIDAL)
	{
		IEELGIJIDAL = default;
		float maxDistance = Mathf.Max(5f, new Vector2(DFADCJIPDON.size.x, DFADCJIPDON.size.z).magnitude + 1f);
		if (!NavMesh.SamplePosition(OPADFCOKLIM, out var hit, maxDistance, MODJLNFBHEH))
		{
			return false;
		}
		Vector3 position = hit.position;
		if (position.y < DFADCJIPDON.min.y && position.x >= DFADCJIPDON.min.x && position.x <= DFADCJIPDON.max.x && position.z >= DFADCJIPDON.min.z && position.z <= DFADCJIPDON.max.z)
		{
			return false;
		}
		IEELGIJIDAL = position;
		return true;
	}

	private void MLHGBLNDFJI()
	{
		if (bakeSourceObjects == null)
		{
			return;
		}
		GameObject[] array = bakeSourceObjects;
		foreach (GameObject gameObject in array)
		{
			if (gameObject != null && gameObject != base.gameObject && gameObject != GLJMIKCKBDL.gameObject)
			{
				gameObject.SetActive(value: false);
				UnityEngine.Object.Destroy(gameObject);
			}
		}
		bakeSourceObjects = Array.Empty<GameObject>();
		JFGAKJIGOLD = true;
	}

	private void LPLCHIOCCJH()
	{
		if (DLDHGMFCAKM != null)
		{
			StopCoroutine(DLDHGMFCAKM);
			DLDHGMFCAKM = null;
		}
	}

	internal bool IBGDNNDHBFJ(out Bounds DFADCJIPDON)
	{
		DFADCJIPDON = default;
		NavMeshSurface navMeshSurface = (JMIENIPDMAI ? GLJMIKCKBDL : null);
		if (JMIENIPDMAI && navMeshSurface == null)
		{
			return false;
		}
		NavMeshData navMeshData = ((navMeshSurface != null) ? navMeshSurface.AGOMJJPIGOP : null);
		int num;
		Bounds bounds;
		if (navMeshData != null)
		{
			num = ((navMeshData.sourceBounds.size.sqrMagnitude > Mathf.Epsilon) ? 1 : 0);
			if (num != 0)
			{
				bounds = navMeshData.sourceBounds;
				goto IL_0096;
			}
		}
		else
		{
			num = 0;
		}
		bounds = (JMIENIPDMAI ? new Bounds(navMeshSurface.OEKBDIEELED, navMeshSurface.MICLJJNHJEA) : CLIOIGBEMGL);
		goto IL_0096;
		IL_0096:
		Bounds bounds2 = bounds;
		Transform transform = (JMIENIPDMAI ? navMeshSurface.transform : base.transform);
		Vector3 center = ((num != 0) ? (transform.position + transform.rotation * bounds2.center) : transform.TransformPoint(bounds2.center));
		Vector3 b = ((num != 0) ? Vector3.one : GILFOBPFLDA(transform.lossyScale));
		Vector3 vector = Vector3.Scale(bounds2.extents, b);
		Vector3 vector2 = GILFOBPFLDA(transform.rotation * Vector3.right) * vector.x;
		Vector3 vector3 = GILFOBPFLDA(transform.rotation * Vector3.up) * vector.y;
		Vector3 vector4 = GILFOBPFLDA(transform.rotation * Vector3.forward) * vector.z;
		Vector3 size = (vector2 + vector3 + vector4) * 2f;
		DFADCJIPDON = new Bounds(center, size);
		return true;
	}

	private static Vector3 GILFOBPFLDA(Vector3 IMBDBDFDNLH)
	{
		return new Vector3(Mathf.Abs(IMBDBDFDNLH.x), Mathf.Abs(IMBDBDFDNLH.y), Mathf.Abs(IMBDBDFDNLH.z));
	}

	private void OnEnable()
	{
		if (MAAFPINHOPD || (CMHFEGKENMA && GLJMIKCKBDL != null && GLJMIKCKBDL.AGOMJJPIGOP != null))
		{
			MAAFPINHOPD = false;
			MBJEFIAFNJN();
		}
		else if (BNIDCBOEDBD && Application.isPlaying)
		{
			PHLAOMIDJEB();
		}
	}

	private bool NFGHHIOIDGP(Vector3 HLGOMBEFJGN, out Vector3 KGAEJDIDLME)
	{
		KGAEJDIDLME = default;
		if (!IBGDNNDHBFJ(out var DFADCJIPDON))
		{
			return false;
		}
		float num = Mathf.Max(DFADCJIPDON.max.y, HLGOMBEFJGN.y) + NFHELPJOJGF;
		RaycastHit[] array = Physics.RaycastAll(new Vector3(HLGOMBEFJGN.x, num, HLGOMBEFJGN.z), maxDistance: num - DFADCJIPDON.min.y + OKNJGFIOHEP, direction: Vector3.down, layerMask: CJACDGLMIGL, queryTriggerInteraction: QueryTriggerInteraction.Ignore);
		Array.Sort(array, (RaycastHit left, RaycastHit right) => left.distance.CompareTo(right.distance));
		RaycastHit[] array2 = array;
		foreach (RaycastHit raycastHit in array2)
		{
			if (NavMesh.SamplePosition(raycastHit.point, out var hit, CNKPNDFACNE, IIFEGJGOCJM))
			{
				KGAEJDIDLME = hit.position;
				return true;
			}
		}
		return false;
	}

	public void IDJIBAKHKNL()
	{
		MAAFPINHOPD = false;
		DJOCEBBDABE();
		LPLCHIOCCJH();
		MKILNKFLJMN = false;
		FFOHPKIKDCM(DOPNDNCHIAB: false);
		if (FFNKEICNBLN)
		{
			DMAIBPDOCDD.PHJDODJPJOB?.GADBEDGFBJA(PBKALMJHNED, GLJMIKCKBDL);
			FFNKEICNBLN = false;
		}
		if (GLJMIKCKBDL != null)
		{
			GLJMIKCKBDL.enabled = false;
		}
		BFNMHCFDELN = LJAPCIFBJGK.Unloaded;
	}

	public bool HBHOMCCOEBL()
	{
		return PHLAOMIDJEB();
	}

	public bool PHLAOMIDJEB()
	{
		if (!isActiveAndEnabled || GLJMIKCKBDL == null)
		{
			if (isActiveAndEnabled)
			{
				BFNMHCFDELN = LJAPCIFBJGK.Failed;
			}
			return false;
		}
		if (JFGAKJIGOLD)
		{
			return false;
		}
		if (!EDFDPDPBBFK(out var _))
		{
			if (!FFNKEICNBLN)
			{
				BFNMHCFDELN = LJAPCIFBJGK.Failed;
			}
			return false;
		}
		if (!NGMDPOIGFNE(out var _))
		{
			if (!FFNKEICNBLN)
			{
				BFNMHCFDELN = LJAPCIFBJGK.Failed;
			}
			return false;
		}
		if (BNKOHCAMCIO != null)
		{
			return false;
		}
		MBAPNHGFDJM();
		CFKCGHHGHHE++;
		Coroutine coroutine = StartCoroutine(NOHMOMFILKL(CFKCGHHGHHE));
		BNKOHCAMCIO = ((BFNMHCFDELN == LJAPCIFBJGK.Building || BFNMHCFDELN == LJAPCIFBJGK.Rebuilding) ? coroutine : null);
		return true;
	}

	private void MBAPNHGFDJM()
	{
		if ((bakeSourceObjects != null && bakeSourceObjects.Length != 0) || GLJMIKCKBDL == null)
		{
			return;
		}
		Transform transform = GLJMIKCKBDL.transform;
		List<GameObject> list = new List<GameObject>(transform.childCount);
		for (int i = 0; i < transform.childCount; i++)
		{
			GameObject gameObject = transform.GetChild(i).gameObject;
			if ((gameObject.GetComponentInChildren<MeshFilter>(includeInactive: true) != null || gameObject.GetComponentInChildren<SkinnedMeshRenderer>(includeInactive: true) != null) && gameObject.GetComponentInChildren<NavMeshLink>(includeInactive: true) == null)
			{
				list.Add(gameObject);
			}
		}
		bakeSourceObjects = list.ToArray();
	}

	private bool OLBHDCODNLG(NavMeshLink HDJGHIGNODI, Vector3 IFGJNIKONIP, out Vector3 KGAEJDIDLME)
	{
		Vector3 hLGOMBEFJGN = DDIIMAAMEIJ(HDJGHIGNODI, IFGJNIKONIP);
		return NFGHHIOIDGP(hLGOMBEFJGN, out KGAEJDIDLME);
	}

	public bool MBJEFIAFNJN()
	{
		if (GLJMIKCKBDL == null || !isActiveAndEnabled)
		{
			return false;
		}
		if (!GLJMIKCKBDL.enabled)
		{
			GLJMIKCKBDL.enabled = true;
		}
		if (GLJMIKCKBDL.AGOMJJPIGOP == null)
		{
			return PHLAOMIDJEB();
		}
		if (FFNKEICNBLN)
		{
			return true;
		}
		GLJMIKCKBDL.DAOJPPHNMNE();
		GLJMIKCKBDL.AKHINCPIMIJ();
		if (!COCANDOIOMH())
		{
			GLJMIKCKBDL.DAOJPPHNMNE();
			BFNMHCFDELN = LJAPCIFBJGK.Failed;
			return false;
		}
		return true;
	}

	private static Vector3 DDIIMAAMEIJ(NavMeshLink HDJGHIGNODI, Vector3 IFGJNIKONIP)
	{
		//IL_0003: Invalid comparison between Unknown and I8
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0005: Stack underflow*/ > checked((long)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ < /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ != /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0010: Stack underflow*/ > (int)checked((short)unchecked(/*Error near IL_000d: Stack underflow*/ * /*Error near IL_000d: Stack underflow*/)))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0015: Stack underflow*/ == /*Error near IL_0015: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_001a: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_001c: Stack underflow*/ >= /*Error near IL_001c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (3u < 4u)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0020: Invalid branch target*/;
	}

	private void Awake()
	{
		surface = GLJMIKCKBDL;
		AEJBDGMJDCP();
		MBAPNHGFDJM();
	}

	private static Vector3 FKCJCFEFOBJ(NavMeshLink HDJGHIGNODI, Vector3 HLGOMBEFJGN)
	{
		return Quaternion.Inverse(HDJGHIGNODI.transform.rotation) * (HLGOMBEFJGN - HDJGHIGNODI.transform.position);
	}

	private void JJKNDJOIGMD(Bounds DFADCJIPDON)
	{
		LPLCHIOCCJH();
		MKILNKFLJMN = false;
		DLDHGMFCAKM = StartCoroutine(ECAAONKINIL(DFADCJIPDON));
	}

	private static void LIPGADGOIFA()
	{
		DarKovRuntimeNavMeshRegion[] array = UnityEngine.Object.FindObjectsOfType<DarKovRuntimeNavMeshRegion>();
		foreach (DarKovRuntimeNavMeshRegion darKovRuntimeNavMeshRegion in array)
		{
			if (!(darKovRuntimeNavMeshRegion == null) && darKovRuntimeNavMeshRegion.FFNKEICNBLN)
			{
				darKovRuntimeNavMeshRegion.EMJFHMEFBKO();
			}
		}
		DMAIBPDOCDD.PHJDODJPJOB?.FAJCGCOEAEF();
	}

	public void NOOALLPFKHM()
	{
		CMHFEGKENMA = true;
		if (!COCANDOIOMH())
		{
			BFNMHCFDELN = LJAPCIFBJGK.Failed;
		}
	}

	private bool MPENNMHHLAP(Vector3 OPADFCOKLIM, Bounds DFADCJIPDON, NavMeshQueryFilter MODJLNFBHEH, out Vector3 IEELGIJIDAL)
	{
		IEELGIJIDAL = default;
		if (GLJMIKCKBDL == null || GLJMIKCKBDL.AGOMJJPIGOP == null)
		{
			return false;
		}
		Vector3 vector = Vector3.up * 5000f;
		NavMeshDataInstance navMeshDataInstance = NavMesh.AddNavMeshData(GLJMIKCKBDL.AGOMJJPIGOP, GLJMIKCKBDL.transform.position + vector, GLJMIKCKBDL.transform.rotation);
		if (!navMeshDataInstance.valid)
		{
			return false;
		}
		try
		{
			float maxDistance = Mathf.Max(1f, DFADCJIPDON.size.magnitude);
			if (!NavMesh.SamplePosition(new Vector3(OPADFCOKLIM.x, DFADCJIPDON.max.y, OPADFCOKLIM.z) + vector, out var hit, maxDistance, MODJLNFBHEH) && !NavMesh.SamplePosition(new Vector3(DFADCJIPDON.center.x, DFADCJIPDON.max.y, DFADCJIPDON.center.z) + vector, out hit, maxDistance, MODJLNFBHEH))
			{
				return false;
			}
			IEELGIJIDAL = hit.position - vector;
			return MBCDGFBNCFK(DFADCJIPDON, IEELGIJIDAL);
		}
		finally
		{
			navMeshDataInstance.Remove();
		}
	}

	[IteratorStateMachine(typeof(JBIDBMJMFHL))]
	private IEnumerator ECAAONKINIL(Bounds DFADCJIPDON)
	{
		//yield-return decompiler failed: Could not find currentField
		return new JBIDBMJMFHL(0)
		{
			_003C_003E4__this = this,
			bounds = DFADCJIPDON
		};
	}

	private bool EDFDPDPBBFK(out string PGJKIKKCAPJ)
	{
		PGJKIKKCAPJ = null;
		if (!OAGBDKININH)
		{
			return true;
		}
		string settingsNameFromID = NavMesh.GetSettingsNameFromID(GLJMIKCKBDL.JBMKPLJNBDA);
		if (string.Equals(settingsNameFromID, "Humanoid", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		PGJKIKKCAPJ = $"NavMeshSurface Agent Type 必须为 Humanoid，当前为 {settingsNameFromID}({GLJMIKCKBDL.JBMKPLJNBDA})";
		return false;
	}
}
