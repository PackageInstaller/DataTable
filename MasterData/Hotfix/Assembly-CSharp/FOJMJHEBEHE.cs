using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cinemachine;
using CommonFrameWork;
using DynamicWorld;
using Sirenix.Utilities;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FOJMJHEBEHE : HHGIGFIEDNI
{
	[CompilerGenerated]
	private sealed class FHOAOGAJOBC : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public FOJMJHEBEHE _003C_003E4__this;

		private CinemachineVirtualCamera _003CvirtualCam_003E5__2;

		private CinemachineFramingTransposer _003CframingTransposer_003E5__3;

		private Vector3 _003CoriginPlayerPos_003E5__4;

		private int _003CinfoCount_003E5__5;

		private List<Vector3>.Enumerator _003C_003E7__wrap5;

		private List<Vector3> _003CbattleFloorGridPosList_003E5__7;

		private Dictionary<uint, Material>.KeyCollection.Enumerator _003C_003E7__wrap7;

		private Vector3 _003CgridPos_003E5__9;

		private int _003Ci_003E5__10;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xCF*/;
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
				/*Error near IL_0002: Unknown opcode: 0xCF*/;
			}
		}

		private void LPPHLEGPGFA()
		{
			_003C_003E1__state = -1;
			((IDisposable)_003C_003E7__wrap7/*cast due to constrained. prefix*/).Dispose();
		}

		private void HLPHENMKAMD()
		{
			_003C_003E1__state = -4;
			((IDisposable)_003C_003E7__wrap5/*cast due to constrained. prefix*/).Dispose();
		}

		[DebuggerHidden]
		public FHOAOGAJOBC(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			switch (num)
			{
			case -3:
			case 2:
				try
				{
					break;
				}
				finally
				{
					CFLOAMBEKHM();
				}
			case -5:
			case -4:
			case 3:
				try
				{
					if (num != -5 && num != 3)
					{
						break;
					}
					try
					{
						break;
					}
					finally
					{
						HLPHENMKAMD();
					}
				}
				finally
				{
					LPPHLEGPGFA();
				}
			case -2:
			case -1:
			case 0:
			case 1:
				break;
			}
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		private bool MoveNext()
		{
			try
			{
				int num = _003C_003E1__state;
				FOJMJHEBEHE fOJMJHEBEHE = _003C_003E4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					_ = SceneManager.GetActiveScene().name;
					fOJMJHEBEHE.JEHMFBKPAGG.m_TargetPlayer.SetActive(value: false);
					fOJMJHEBEHE.DKOEHDKEKHO = new List<DZDynamicSceneProfilerData>();
					if (fOJMJHEBEHE.PKJDJGOFAAD)
					{
						fOJMJHEBEHE.JANCABFFFID(NMBFAHLNFFF: false);
					}
					_003C_003E2__current = new WaitForSeconds(5f);
					_003C_003E1__state = 1;
					return true;
				case 1:
					_003C_003E1__state = -1;
					fOJMJHEBEHE.MNLFMPNAMEG = true;
					if (fOJMJHEBEHE.MIDHAEKDOPL == null)
					{
						break;
					}
					_003CvirtualCam_003E5__2 = fOJMJHEBEHE.JEHMFBKPAGG.m_CinemachineVirtualCamera;
					_003CframingTransposer_003E5__3 = _003CvirtualCam_003E5__2.GetCinemachineComponent<CinemachineFramingTransposer>();
					_003CframingTransposer_003E5__3.m_XDamping = 0f;
					_003CframingTransposer_003E5__3.m_YDamping = 0f;
					_003CframingTransposer_003E5__3.m_ZDamping = 0f;
					_003CoriginPlayerPos_003E5__4 = fOJMJHEBEHE.JEHMFBKPAGG.m_TargetPlayer.transform.position;
					new DZDynamicSceneOverviewProfilerData();
					_003CinfoCount_003E5__5 = 0;
					_003C_003E7__wrap5 = fOJMJHEBEHE.MIDHAEKDOPL.GetEnumerator();
					_003C_003E1__state = -3;
					goto IL_01c6;
				case 2:
					_003C_003E1__state = -3;
					_003CinfoCount_003E5__5++;
					goto IL_01c6;
				case 3:
					{
						_003C_003E1__state = -5;
						_003CinfoCount_003E5__5++;
						_003Ci_003E5__10++;
						goto IL_0435;
					}
					IL_0498:
					_003CframingTransposer_003E5__3.m_CameraDistance = fOJMJHEBEHE.HKIJNGDFHLG;
					_003CvirtualCam_003E5__2.transform.eulerAngles = fOJMJHEBEHE.NLMNGPBCKDN;
					fOJMJHEBEHE.JEHMFBKPAGG.m_TargetPlayer.transform.position = _003CoriginPlayerPos_003E5__4;
					fOJMJHEBEHE.DKOEHDKEKHO.Sort((DZDynamicSceneProfilerData a, DZDynamicSceneProfilerData b) => b.triangles - a.triangles);
					_003CvirtualCam_003E5__2 = null;
					_003CframingTransposer_003E5__3 = null;
					_003CoriginPlayerPos_003E5__4 = default;
					break;
					IL_01c6:
					if (_003C_003E7__wrap5.MoveNext())
					{
						Vector3 current = _003C_003E7__wrap5.Current;
						fOJMJHEBEHE.JEHMFBKPAGG.m_TargetPlayer.transform.position = current;
						_003CvirtualCam_003E5__2.transform.eulerAngles = fOJMJHEBEHE.NLMNGPBCKDN;
						_003CframingTransposer_003E5__3.m_CameraDistance = fOJMJHEBEHE.HKIJNGDFHLG;
						fOJMJHEBEHE.IGMGNMDIEJG(current);
						_003C_003E2__current = new WaitForSeconds(fOJMJHEBEHE.EHLLOCEEEDA);
						_003C_003E1__state = 2;
						return true;
					}
					CFLOAMBEKHM();
					_003C_003E7__wrap5 = default;
					if (fOJMJHEBEHE.NNEFDNCFCGO.Count > 0)
					{
						_003CbattleFloorGridPosList_003E5__7 = new List<Vector3>();
						_003C_003E7__wrap7 = fOJMJHEBEHE.NNEFDNCFCGO.Keys.GetEnumerator();
						_003C_003E1__state = -4;
						goto IL_046f;
					}
					goto IL_0498;
					IL_044d:
					if (_003C_003E7__wrap5.MoveNext())
					{
						_003CgridPos_003E5__9 = _003C_003E7__wrap5.Current;
						_003Ci_003E5__10 = 0;
						goto IL_0435;
					}
					HLPHENMKAMD();
					_003C_003E7__wrap5 = default;
					goto IL_046f;
					IL_046f:
					if (_003C_003E7__wrap7.MoveNext())
					{
						uint current2 = _003C_003E7__wrap7.Current;
						_003CbattleFloorGridPosList_003E5__7.Clear();
						Bounds bounds = fOJMJHEBEHE.IAFDJEGAPCB.FMKMFPKDJBJ[current2].AJCECMHHPDG.bounds;
						bounds.Expand(new Vector3(0f, 100f, 0f));
						foreach (Vector3 item in fOJMJHEBEHE.MIDHAEKDOPL)
						{
							if (bounds.Contains(item))
							{
								_003CbattleFloorGridPosList_003E5__7.Add(item);
							}
						}
						Rect mEJAOOLKOLC = new Rect(bounds.min.x, bounds.min.z, bounds.size.x, bounds.size.z);
						fOJMJHEBEHE.JEHMFBKPAGG.m_TargetPlayer.transform.position = new Vector3(bounds.center.x, 0f, bounds.center.z);
						fOJMJHEBEHE.LCLGKELMBHF(mEJAOOLKOLC);
						_003C_003E7__wrap5 = _003CbattleFloorGridPosList_003E5__7.GetEnumerator();
						_003C_003E1__state = -5;
						goto IL_044d;
					}
					LPPHLEGPGFA();
					_003C_003E7__wrap7 = default;
					_003CbattleFloorGridPosList_003E5__7 = null;
					goto IL_0498;
					IL_0435:
					if (_003Ci_003E5__10 < 4)
					{
						Vector3 position = _003CgridPos_003E5__9 + new Vector3(0f, 1.5f, 0f);
						Vector3 eulerAngles = new Vector3(0f, (float)_003Ci_003E5__10 * 90f, 0f);
						float cameraDistance = 2f;
						fOJMJHEBEHE.JEHMFBKPAGG.m_TargetPlayer.transform.position = position;
						_003CvirtualCam_003E5__2.transform.eulerAngles = eulerAngles;
						_003CframingTransposer_003E5__3.m_CameraDistance = cameraDistance;
						_003C_003E2__current = new WaitForSeconds(fOJMJHEBEHE.EHLLOCEEEDA);
						_003C_003E1__state = 3;
						return true;
					}
					_003CgridPos_003E5__9 = default;
					goto IL_044d;
				}
				fOJMJHEBEHE.JEHMFBKPAGG.m_TargetPlayer.SetActive(value: true);
				fOJMJHEBEHE.CMDCGPPEIIO(IMBDBDFDNLH: true);
				fOJMJHEBEHE.OPABFAFDPHG = false;
				fOJMJHEBEHE.MNLFMPNAMEG = false;
				fOJMJHEBEHE.DEOICCNGNGA();
				if (fOJMJHEBEHE.PKJDJGOFAAD)
				{
					fOJMJHEBEHE.JANCABFFFID(NMBFAHLNFFF: true);
				}
				if (DzDynamicAutoProfiler.IMEHFOJFKKB != null)
				{
					DzDynamicAutoProfiler.IMEHFOJFKKB.IKPCGODMAHG();
				}
				return false;
			}
			catch
			{
				//try-fault
				((IDisposable)this).Dispose();
				throw;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void CFLOAMBEKHM()
		{
			_003C_003E1__state = -1;
			((IDisposable)_003C_003E7__wrap5/*cast due to constrained. prefix*/).Dispose();
		}
	}

	public List<Vector3> MIDHAEKDOPL;

	public DarkSingleTestHouseBlank JEHMFBKPAGG;

	public int KIMNLOAJIHN;

	public int KEJMEPJOBPI;

	public int ABFOOPEPHEK;

	public int CADFJPPOGDI;

	public float NDMLCAEHJAE;

	public string IMMEDCKEIIP;

	public Vector3 NLMNGPBCKDN;

	public float HKIJNGDFHLG;

	public bool PKJDJGOFAAD;

	public DzDynamicProfilerMapData GBIPNBPMAGK;

	public float EHLLOCEEEDA;

	private List<DZDynamicSceneProfilerData> DKOEHDKEKHO;

	private bool OPABFAFDPHG;

	private bool MNLFMPNAMEG;

	private const float MHPACOAEGAP = 1.8f;

	public bool ILEMKBHGPBP => OPABFAFDPHG;

	protected override Coroutine IKHAPCFFJFC(IEnumerator EEPBANFOHEC)
	{
		return DzDynamicLoaderDebug._ins.StartCoroutine(EEPBANFOHEC);
	}

	public void HEONHFPLLPL()
	{
		List<Bounds> list = JJCAGLCODNN();
		MIDHAEKDOPL = new List<Vector3>();
		foreach (Bounds item2 in list)
		{
			for (float num = item2.min.x + 0.9f; num < item2.max.x; num += 1.8f)
			{
				for (float num2 = item2.min.z + 0.9f; num2 < item2.max.z; num2 += 1.8f)
				{
					Vector3 item = AHAJLCGKFAN(new Vector3(num, 0f, num2), item2.max.y, 1.8f);
					MIDHAEKDOPL.Add(item);
				}
			}
		}
	}

	protected override void EBKCHBPHJAJ(DynamicWorldSceneObject AJCECMHHPDG, uint BEENALNFGJN, Dictionary<int, int> BLIDOPKGHDK)
	{
		base.EBKCHBPHJAJ(AJCECMHHPDG, BEENALNFGJN, BLIDOPKGHDK);
		if (DzDynamicLoaderDebug._ins != null && DzDynamicLoaderDebug._ins.overrideSceneObjectLoadingDistance)
		{
			AJCECMHHPDG.loadingDistance = ODCHLODIJKE.DGDAICPKAEP(AJCECMHHPDG.bounds.size, DzDynamicLoaderDebug._ins.fov, DzDynamicLoaderDebug._ins.error);
		}
	}

	protected override void DEAGFOOGAHP(UnityEngine.Object BPNAMLNEDMJ)
	{
		_ = 4;
		/*Error near IL_0001: Unknown opcode: 0xEF*/;
	}

	public static Vector3 AHAJLCGKFAN(Vector3 CDDENBGIPKG, float DICDPMKDPDN, float JAOFECPBHIP)
	{
		float num = JAOFECPBHIP / 2f;
		float num2 = CDDENBGIPKG.x % JAOFECPBHIP;
		float x = CDDENBGIPKG.x + ((num2 > num) ? (JAOFECPBHIP - num2 - num) : (0f - num2 + num));
		float num3 = CDDENBGIPKG.z % JAOFECPBHIP;
		float z = CDDENBGIPKG.z + ((num3 > num) ? (JAOFECPBHIP - num3 - num) : (0f - num3 + num));
		return new Vector3(x, DICDPMKDPDN, z);
	}

	public override void LCLGKELMBHF(Rect MEJAOOLKOLC)
	{
		JKBAEEENGOE = false;
		LHIDMENLKPN = true;
		MOLOEFIHDEK = MEJAOOLKOLC;
		NKHHAOFACFD(MEJAOOLKOLC.Expand(LEBNFCGOCKL));
		ANCGCOHBNLA(MOLOEFIHDEK.Expand(LEBNFCGOCKL));
		if (OPABFAFDPHG)
		{
			IGMGNMDIEJG(new Vector3(MOLOEFIHDEK.center.x, 0f, MOLOEFIHDEK.center.y));
			return;
		}
		LCHEIBOFNMP();
		APFHKNALDKG();
	}

	private void IGMGNMDIEJG(Vector3 OGLFKDNGCMG)
	{
		foreach (JPDFAHJLJFM item in IAFDJEGAPCB.HBCJPILKCEA)
		{
			bool flag = HAACOBKDNBL.IFJABGMAMOB(item.IHCHOJFOAAJ);
			foreach (uint item2 in item.PPNBPKJIDPK)
			{
				IKNOCIGCPDI iKNOCIGCPDI = IAFDJEGAPCB.FMKMFPKDJBJ[item2];
				GameObject bJNGHCLFJAL = iKNOCIGCPDI.BJNGHCLFJAL;
				if (bJNGHCLFJAL != null)
				{
					bool flag2 = flag && JGHJELEKCBD(OGLFKDNGCMG, iKNOCIGCPDI);
					bJNGHCLFJAL.SetActive(flag & flag2);
				}
			}
		}
	}

	[IteratorStateMachine(typeof(FHOAOGAJOBC))]
	private IEnumerator HEEHGDJLMPP()
	{
		//yield-return decompiler failed: Could not find currentField
		return new FHOAOGAJOBC(0)
		{
			_003C_003E4__this = this
		};
	}

	protected override void GAJCAICABIB<T>(string LJOKKHADJFE, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB = null)
	{
		Singleton<AHLDGDCHIPA>.Instance.GAJCAICABIB<T>(LJOKKHADJFE, JJKNCOLEFOO, LCHDHKPOFMB);
	}

	public void JMFMDKAKCKL(DZDynamicSceneProfilerData FODKCGBBLKG)
	{
	}

	protected override T EOOJPPCBNLE<T>(string LJOKKHADJFE)
	{
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<T>(LJOKKHADJFE);
	}

	public void ILIFGLNPOJF()
	{
		if (!(DzDynamicLoaderDebug._ins == null) && !OPABFAFDPHG)
		{
			if (JEHMFBKPAGG == null)
			{
				JEHMFBKPAGG = UnityEngine.Object.FindObjectOfType<DarkSingleTestHouseBlank>();
			}
			GFGEFAHJNID();
			DzDynamicLoaderDebug._ins.StartCoroutine(HEEHGDJLMPP());
		}
	}

	public override Vector3 HNGMNJAEIEH()
	{
		if (JEHMFBKPAGG != null && JEHMFBKPAGG.m_TargetPlayer != null)
		{
			return JEHMFBKPAGG.m_TargetPlayer.transform.position;
		}
		return base.HNGMNJAEIEH();
	}

	private void CMDCGPPEIIO(bool IMBDBDFDNLH)
	{
		foreach (JPDFAHJLJFM item in IAFDJEGAPCB.HBCJPILKCEA)
		{
			foreach (uint item2 in item.PPNBPKJIDPK)
			{
				GameObject bJNGHCLFJAL = IAFDJEGAPCB.FMKMFPKDJBJ[item2].BJNGHCLFJAL;
				if (bJNGHCLFJAL != null)
				{
					bJNGHCLFJAL.SetActive(IMBDBDFDNLH);
				}
			}
		}
	}

	protected override bool JGHJELEKCBD(Vector3 OGLFKDNGCMG, IKNOCIGCPDI OEOKDLCHBEC)
	{
		if (OPABFAFDPHG && !MNLFMPNAMEG)
		{
			return true;
		}
		return base.JGHJELEKCBD(OGLFKDNGCMG, OEOKDLCHBEC);
	}

	private void JANCABFFFID(bool NMBFAHLNFFF)
	{
		Scene activeScene = SceneManager.GetActiveScene();
		string[] array = activeScene.name.Split(FOLNGIKNDAM.LBPMBKDOPID);
		string text = string.Empty;
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			if (text2.StartsWith("yd"))
			{
				text = text2;
				break;
			}
		}
		GameObject[] rootGameObjects = activeScene.GetRootGameObjects();
		foreach (GameObject gameObject in rootGameObjects)
		{
			if (!(gameObject.name == "_ArtNode"))
			{
				continue;
			}
			{
				foreach (Transform item in gameObject.transform)
				{
					if (!item.name.StartsWith("_Environment"))
					{
						continue;
					}
					foreach (Transform item2 in item)
					{
						if (item2.name != text)
						{
							item2.gameObject.SetActive(NMBFAHLNFFF);
						}
					}
				}
				break;
			}
		}
	}

	private List<Bounds> JJCAGLCODNN()
	{
		List<Bounds> list = new List<Bounds>();
		foreach (uint key in NNEFDNCFCGO.Keys)
		{
			IKNOCIGCPDI iKNOCIGCPDI = IAFDJEGAPCB.FMKMFPKDJBJ[key];
			list.Add(iKNOCIGCPDI.AJCECMHHPDG.bounds);
		}
		return list;
	}

	protected override void OMLLIAFNJAH(Coroutine EEPBANFOHEC)
	{
		DzDynamicLoaderDebug._ins.StopCoroutine(EEPBANFOHEC);
	}

	public void GFGEFAHJNID()
	{
		JKBAEEENGOE = false;
		OPABFAFDPHG = true;
		MNLFMPNAMEG = false;
		HAACOBKDNBL.NIJCKENBIHJ();
		foreach (JPDFAHJLJFM item in IAFDJEGAPCB.HBCJPILKCEA)
		{
			HAACOBKDNBL.LDLOOKIHCMO(item.IHCHOJFOAAJ);
		}
		LCHEIBOFNMP();
	}

	protected override long BCPJIAGNIPB()
	{
		if (!DzDynamicLoaderDebug._ins.overrideSceneObjectCacheTime)
		{
			return base.BCPJIAGNIPB();
		}
		return (long)(DzDynamicLoaderDebug._ins.sceneObjectCacheTime * 10000000f);
	}
}
