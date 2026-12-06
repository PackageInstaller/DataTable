using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class LobbyOutlineEffectController : MonoBehaviour
{
	public enum HIDFBKMHOLG
	{
		Locked,
		Unlockable,
		Outline,
		Scan,
		Dissolve
	}

	public sealed class HDJEOFMOAME
	{
		private LobbyOutlineEffectController DNCPDCJEAIG;

		[CompilerGenerated]
		private float AFLKGPCMMBH__BackingField;

		public float FHGFCABIMMN
		{
			[CompilerGenerated]
			get
			{
				return AFLKGPCMMBH__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				AFLKGPCMMBH__BackingField = value;
			}
		}

		public bool GCKEKIHDCJN
		{
			get
			{
				if (DNCPDCJEAIG != null)
				{
					return DNCPDCJEAIG.LFPNFILNJJI.ContainsKey(this);
				}
				return false;
			}
		}

		public void OFCHJEBIIKP()
		{
			if (DNCPDCJEAIG != null)
			{
				DNCPDCJEAIG.HKFKJDGGMLI(this, KHJGNCFHDKG: false);
			}
		}

		internal void MHMNHHGDGPL()
		{
			DNCPDCJEAIG = null;
		}

		internal HDJEOFMOAME(LobbyOutlineEffectController AGFOOEIJDHF, float MKLGCENPBKL)
		{
			DNCPDCJEAIG = AGFOOEIJDHF;
			FHGFCABIMMN = MKLGCENPBKL;
		}
	}

	private sealed class AKDFCMKDKPE
	{
		public readonly string MKOAPFHOOAG;

		public readonly bool GIPCCLCBNMK;

		public readonly bool HDNDPHBFHLN;

		public readonly bool OIGHFALDGAK;

		public readonly string[] OHHBGCCGFAI;

		public AKDFCMKDKPE(string OEGJLBAHNMI, bool MAJGNCIICKE, bool OAMDABBFCGA = false, params string[] EHPAHOLKGMG)
			: this(OEGJLBAHNMI, MAJGNCIICKE, OAMDABBFCGA, OAMDABBFCGA, EHPAHOLKGMG)
		{
		}

		public AKDFCMKDKPE(string OEGJLBAHNMI, bool MAJGNCIICKE, bool OAMDABBFCGA, bool KMJMHJIMLEI, params string[] EHPAHOLKGMG)
		{
			MKOAPFHOOAG = "Assets/ArtsResource/Effect/Effect_sum/Aimo_Lobby/Lobby_scene/" + OEGJLBAHNMI;
			GIPCCLCBNMK = MAJGNCIICKE;
			HDNDPHBFHLN = OAMDABBFCGA;
			OIGHFALDGAK = KMJMHJIMLEI;
			OHHBGCCGFAI = EHPAHOLKGMG;
		}
	}

	private sealed class EJNKKJOFDEB
	{
		public readonly string MKOAPFHOOAG;

		public readonly GameObject IMEHFOJFKKB;

		public readonly ScreenSpaceOutline CDMJDHGJKLE;

		public readonly List<Transform> CPKAEMIMMKK = new List<Transform>();

		public ScreenSpaceOutline.MaterialAnimation GLANFLBDOMN;

		public Action<string> POAMFGHELIL;

		public bool NCFMOPJEFDD;

		public EJNKKJOFDEB(GameObject BJNGHCLFJAL, ScreenSpaceOutline EICEKGEDHDH, string IPHKEPIABKB)
		{
			MKOAPFHOOAG = IPHKEPIABKB;
			IMEHFOJFKKB = BJNGHCLFJAL;
			CDMJDHGJKLE = EICEKGEDHDH;
		}
	}

	private sealed class DIJEAJLDALJ
	{
		public EJNKKJOFDEB OJBADDCFKGM;

		public Coroutine JGAIDGKODOK;

		public DIJEAJLDALJ()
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

	private sealed class PPMGBJAHPBN
	{
		public readonly EJNKKJOFDEB OJBADDCFKGM;

		public readonly Transform KKGEHCPMFDC;

		public readonly ScreenSpaceOutline.MaterialAnimation MBCCGBJCCKM;

		public readonly Action LCJPHCHEHGO;

		public Action<string> HGOLLIJAOMA;

		public bool IGEOKNILOCF;

		public bool JMBDGHLPNJP;

		public PPMGBJAHPBN(EJNKKJOFDEB OEHBJHOIKDN, Transform IEELGIJIDAL, ScreenSpaceOutline.MaterialAnimation NGGAGLCLPCC, Action NBMEINEPCOJ)
		{
			OJBADDCFKGM = OEHBJHOIKDN;
			KKGEHCPMFDC = IEELGIJIDAL;
			MBCCGBJCCKM = NGGAGLCLPCC;
			LCJPHCHEHGO = NBMEINEPCOJ;
		}
	}

	[CompilerGenerated]
	private sealed class OPEPFBMHKMB
	{
		public LobbyOutlineEffectController _003C_003E4__this;

		public AKDFCMKDKPE definition;

		public DIJEAJLDALJ preload;

		internal void EDFFLBLDFBM(string path, UnityEngine.Object instance, object userData)
		{
			GameObject gameObject = instance as GameObject;
			if (_003C_003E4__this == null || !_003C_003E4__this.isActiveAndEnabled || !_003C_003E4__this.HMPINCCFPCK.TryGetValue(definition.MKOAPFHOOAG, out var value) || value != preload)
			{
				if (gameObject != null)
				{
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
				}
				return;
			}
			if (preload.OJBADDCFKGM != null)
			{
				if (gameObject != null)
				{
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
				}
				return;
			}
			preload.OJBADDCFKGM = _003C_003E4__this.DKCLBLOLLNN(gameObject, definition.MKOAPFHOOAG);
			if (preload.OJBADDCFKGM == null)
			{
				_003C_003E4__this.HMPINCCFPCK.Remove(definition.MKOAPFHOOAG);
				return;
			}
			preload.OJBADDCFKGM.IMEHFOJFKKB.SetActive(value: false);
			preload.JGAIDGKODOK = _003C_003E4__this.StartCoroutine(_003C_003E4__this.JGBDEMNBKMP(preload));
		}

		public OPEPFBMHKMB()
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
	private sealed class PLELKJKIJGE : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DIJEAJLDALJ preload;

		private HashSet<Material>.Enumerator _003C_003E7__wrap1;

		private Material _003Cmaterial_003E5__3;

		private int _003Cpass_003E5__4;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ < (int)checked((short)(sbyte)/*Error near IL_0003: Stack underflow*/))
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
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ < (int)checked((short)(sbyte)/*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if (num == -3 || num == 2)
			{
				try
				{
				}
				finally
				{
					CFLOAMBEKHM();
				}
			}
		}

		[DebuggerHidden]
		public PLELKJKIJGE(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		private void CFLOAMBEKHM()
		{
			_003C_003E1__state = -1;
			((IDisposable)_003C_003E7__wrap1/*cast due to constrained. prefix*/).Dispose();
		}

		private bool MoveNext()
		{
			try
			{
				switch (_003C_003E1__state)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				case 1:
				{
					_003C_003E1__state = -1;
					ScreenSpaceOutline cDMJDHGJKLE = preload.OJBADDCFKGM.CDMJDHGJKLE;
					HashSet<Material> hashSet = new HashSet<Material> { cDMJDHGJKLE.innerMaterial, cDMJDHGJKLE.maskMaterial, cDMJDHGJKLE.compositeMaterial };
					_003C_003E7__wrap1 = hashSet.GetEnumerator();
					_003C_003E1__state = -3;
					goto IL_0131;
				}
				case 2:
					{
						_003C_003E1__state = -3;
						_003Cpass_003E5__4++;
						goto IL_0117;
					}
					IL_0131:
					do
					{
						if (_003C_003E7__wrap1.MoveNext())
						{
							_003Cmaterial_003E5__3 = _003C_003E7__wrap1.Current;
							continue;
						}
						CFLOAMBEKHM();
						_003C_003E7__wrap1 = default;
						preload.JGAIDGKODOK = null;
						return false;
					}
					while (_003Cmaterial_003E5__3 == null || _003Cmaterial_003E5__3.shader == null);
					_003Cpass_003E5__4 = 0;
					goto IL_0117;
					IL_0117:
					if (_003Cpass_003E5__4 < _003Cmaterial_003E5__3.passCount)
					{
						try
						{
							_003Cmaterial_003E5__3.SetPass(_003Cpass_003E5__4);
						}
						finally
						{
						}
						_003C_003E2__current = null;
						_003C_003E1__state = 2;
						return true;
					}
					_003Cmaterial_003E5__3 = null;
					goto IL_0131;
				}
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

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class OCIAFLNPJOL
	{
		public EJNKKJOFDEB entry;

		public LobbyOutlineEffectController _003C_003E4__this;

		public OCIAFLNPJOL()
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

		internal void OKLHOGHOAAB(string name)
		{
			if (name == entry.GLANFLBDOMN.animName)
			{
				_003C_003E4__this.HNCGNABDNEP(entry, KHJGNCFHDKG: true);
			}
		}
	}

	[CompilerGenerated]
	private sealed class JACMPLNNMNE
	{
		public ScreenSpaceOutline.MaterialAnimation animation;

		public LobbyOutlineEffectController _003C_003E4__this;

		public HDJEOFMOAME playback;

		public JACMPLNNMNE()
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

		internal void OADFALHFDBB(string name)
		{
			if (name == animation.animName)
			{
				_003C_003E4__this.HKFKJDGGMLI(playback, KHJGNCFHDKG: true);
			}
		}
	}

	[CompilerGenerated]
	private sealed class AGGNALELNMM
	{
		public string name;

		public AGGNALELNMM()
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

		internal bool DDPPPOIPHGD(ScreenSpaceOutline.MaterialAnimation item)
		{
			if (item != null)
			{
				return item.animName == name;
			}
			return false;
		}
	}

	public const float MaxPlaybackDeltaTime = 0.1f;

	private static readonly Dictionary<HIDFBKMHOLG, AKDFCMKDKPE> JGDNKMEEHAL = new Dictionary<HIDFBKMHOLG, AKDFCMKDKPE>
	{
		{
			HIDFBKMHOLG.Locked,
			new AKDFCMKDKPE("FX_Lobby_EcoGarden_Outline_1.prefab", true, false)
		},
		{
			HIDFBKMHOLG.Unlockable,
			new AKDFCMKDKPE("FX_Lobby_EcoGarden_Outline_2.prefab", true, false)
		},
		{
			HIDFBKMHOLG.Outline,
			new AKDFCMKDKPE("FX_Lobby_EcoGarden_Outline_Interaction.prefab", true, false, true)
		},
		{
			HIDFBKMHOLG.Scan,
			new AKDFCMKDKPE("FX_Lobby_EcoGarden_Outline_Scan.prefab", true, true, "Scan", "Outline")
		},
		{
			HIDFBKMHOLG.Dissolve,
			new AKDFCMKDKPE("FX_Lobby_EcoGarden_Outline_Disolve.prefab", false, false, "Disovle")
		}
	};

	private const HIDFBKMHOLG ILJCCPGGAIJ = HIDFBKMHOLG.Dissolve;

	private readonly Dictionary<HIDFBKMHOLG, EJNKKJOFDEB> HKKDDNDJAIM = new Dictionary<HIDFBKMHOLG, EJNKKJOFDEB>();

	private readonly Dictionary<HDJEOFMOAME, PPMGBJAHPBN> LFPNFILNJJI = new Dictionary<HDJEOFMOAME, PPMGBJAHPBN>();

	private readonly Dictionary<string, DIJEAJLDALJ> HMPINCCFPCK = new Dictionary<string, DIJEAJLDALJ>();

	private readonly List<HDJEOFMOAME> FMEMIOAECJB = new List<HDJEOFMOAME>();

	private readonly List<Transform> FDPPENOCDHK = new List<Transform>();

	private readonly List<HIDFBKMHOLG> NPCAHKCIDPL = new List<HIDFBKMHOLG>();

	public HDJEOFMOAME INLIIPKOMLN(string IPHKEPIABKB, string LFGOCJJOAIB, Transform IEELGIJIDAL, Action NBMEINEPCOJ = null)
	{
		return PEKDNNNDCGE(IPHKEPIABKB, new string[1] { LFGOCJJOAIB }, IEELGIJIDAL, NBMEINEPCOJ);
	}

	public HDJEOFMOAME PEKDNNNDCGE(string IPHKEPIABKB, string[] EHPAHOLKGMG, Transform IEELGIJIDAL, Action NBMEINEPCOJ = null)
	{
		JACMPLNNMNE CS_0024_003C_003E8__locals12 = new JACMPLNNMNE();
		CS_0024_003C_003E8__locals12._003C_003E4__this = this;
		if (!isActiveAndEnabled || IEELGIJIDAL == null || !IEELGIJIDAL.gameObject.activeInHierarchy)
		{
			NBMEINEPCOJ?.Invoke();
			return null;
		}
		EJNKKJOFDEB eJNKKJOFDEB = MAGALKNMLEJ(IPHKEPIABKB);
		if (eJNKKJOFDEB == null)
		{
			NBMEINEPCOJ?.Invoke();
			return null;
		}
		CS_0024_003C_003E8__locals12.animation = DDODCIMGDFM(eJNKKJOFDEB.CDMJDHGJKLE, EHPAHOLKGMG);
		if (CS_0024_003C_003E8__locals12.animation == null)
		{
			UnityEngine.Debug.LogError("ScreenSpaceOutline effect " + IPHKEPIABKB + " has missing or invalid animations: " + string.Join(", ", EHPAHOLKGMG ?? Array.Empty<string>()) + ".", this);
			GCOIBHGFMOC(eJNKKJOFDEB);
			NBMEINEPCOJ?.Invoke();
			return null;
		}
		if (eJNKKJOFDEB.CDMJDHGJKLE.innerRenderingMode == ScreenSpaceOutline.InnerRenderingMode.ReplaceShader)
		{
			NDBIKOJCMIK(IEELGIJIDAL);
		}
		CS_0024_003C_003E8__locals12.playback = new HDJEOFMOAME(this, Mathf.Max(0.01f, CS_0024_003C_003E8__locals12.animation.duration));
		PPMGBJAHPBN pPMGBJAHPBN = new PPMGBJAHPBN(eJNKKJOFDEB, IEELGIJIDAL, CS_0024_003C_003E8__locals12.animation, NBMEINEPCOJ);
		pPMGBJAHPBN.HGOLLIJAOMA = (string name) =>
		{
			if (name == CS_0024_003C_003E8__locals12.animation.animName)
			{
				CS_0024_003C_003E8__locals12._003C_003E4__this.HKFKJDGGMLI(CS_0024_003C_003E8__locals12.playback, KHJGNCFHDKG: true);
			}
		};
		LFPNFILNJJI.Add(CS_0024_003C_003E8__locals12.playback, pPMGBJAHPBN);
		eJNKKJOFDEB.CDMJDHGJKLE.OnAnimationFinished += pPMGBJAHPBN.HGOLLIJAOMA;
		try
		{
			eJNKKJOFDEB.CDMJDHGJKLE.SetTargetRoot(IEELGIJIDAL);
			eJNKKJOFDEB.CDMJDHGJKLE.useUnscaledTime = true;
			eJNKKJOFDEB.CDMJDHGJKLE.maxAnimationDeltaTime = 0.1f;
			foreach (ScreenSpaceOutline.MaterialAnimation animation in eJNKKJOFDEB.CDMJDHGJKLE.animations)
			{
				if (animation != null)
				{
					animation.playOnEnable = false;
				}
			}
			eJNKKJOFDEB.CDMJDHGJKLE.enabled = true;
			eJNKKJOFDEB.CDMJDHGJKLE.Play(CS_0024_003C_003E8__locals12.animation.animName, false);
		}
		finally
		{
		}
		return CS_0024_003C_003E8__locals12.playback;
	}

	public HDJEOFMOAME INLIIPKOMLN(HIDFBKMHOLG PAPJDGEPNMB, Transform IEELGIJIDAL, Action NBMEINEPCOJ = null)
	{
		if (!JGDNKMEEHAL.TryGetValue(PAPJDGEPNMB, out var value) || value.OHHBGCCGFAI.Length == 0)
		{
			UnityEngine.Debug.LogError($"ScreenSpaceOutline effect {PAPJDGEPNMB} has no one-shot animation.", this);
			NBMEINEPCOJ?.Invoke();
			return null;
		}
		if (value.HDNDPHBFHLN)
		{
			return JNHGKLOGIJA(PAPJDGEPNMB, value, IEELGIJIDAL, NBMEINEPCOJ);
		}
		return PEKDNNNDCGE(value.MKOAPFHOOAG, value.OHHBGCCGFAI, IEELGIJIDAL, NBMEINEPCOJ);
	}

	private void HNCGNABDNEP(EJNKKJOFDEB OEHBJHOIKDN, bool KHJGNCFHDKG)
	{
		if (!MJANEIEMELG(OEHBJHOIKDN))
		{
			return;
		}
		List<KeyValuePair<HDJEOFMOAME, PPMGBJAHPBN>> list = new List<KeyValuePair<HDJEOFMOAME, PPMGBJAHPBN>>();
		foreach (KeyValuePair<HDJEOFMOAME, PPMGBJAHPBN> item in LFPNFILNJJI)
		{
			if (item.Value.OJBADDCFKGM == OEHBJHOIKDN)
			{
				list.Add(item);
			}
		}
		foreach (KeyValuePair<HDJEOFMOAME, PPMGBJAHPBN> item2 in list)
		{
			HKFKJDGGMLI(item2.Key, KHJGNCFHDKG: false);
		}
		if (!KHJGNCFHDKG)
		{
			return;
		}
		foreach (KeyValuePair<HDJEOFMOAME, PPMGBJAHPBN> item3 in list)
		{
			item3.Value.LCJPHCHEHGO?.Invoke();
		}
	}

	private static void NBDIBENMLOH(EJNKKJOFDEB AKOPIEPIMGE)
	{
		if (AKOPIEPIMGE.CDMJDHGJKLE != null)
		{
			AKOPIEPIMGE.CDMJDHGJKLE.enabled = false;
			AKOPIEPIMGE.CDMJDHGJKLE.Stop();
			AKOPIEPIMGE.CDMJDHGJKLE.ClearTargets();
		}
		if (AKOPIEPIMGE.IMEHFOJFKKB != null)
		{
			AKOPIEPIMGE.IMEHFOJFKKB.SetActive(value: false);
		}
	}

	public void CKJMPBMDOBD(HIDFBKMHOLG PAPJDGEPNMB)
	{
		OPEPFBMHKMB CS_0024_003C_003E8__locals24 = new OPEPFBMHKMB();
		CS_0024_003C_003E8__locals24._003C_003E4__this = this;
		if (!isActiveAndEnabled || !JGDNKMEEHAL.TryGetValue(PAPJDGEPNMB, out CS_0024_003C_003E8__locals24.definition) || HMPINCCFPCK.ContainsKey(CS_0024_003C_003E8__locals24.definition.MKOAPFHOOAG))
		{
			return;
		}
		CS_0024_003C_003E8__locals24.preload = new DIJEAJLDALJ();
		HMPINCCFPCK.Add(CS_0024_003C_003E8__locals24.definition.MKOAPFHOOAG, CS_0024_003C_003E8__locals24.preload);
		Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(CS_0024_003C_003E8__locals24.definition.MKOAPFHOOAG, (string path, UnityEngine.Object instance, object userData) =>
		{
			GameObject gameObject = instance as GameObject;
			if (CS_0024_003C_003E8__locals24._003C_003E4__this == null || !CS_0024_003C_003E8__locals24._003C_003E4__this.isActiveAndEnabled || !CS_0024_003C_003E8__locals24._003C_003E4__this.HMPINCCFPCK.TryGetValue(CS_0024_003C_003E8__locals24.definition.MKOAPFHOOAG, out var value) || value != CS_0024_003C_003E8__locals24.preload)
			{
				if (gameObject != null)
				{
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
				}
			}
			else if (CS_0024_003C_003E8__locals24.preload.OJBADDCFKGM != null)
			{
				if (gameObject != null)
				{
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
				}
			}
			else
			{
				CS_0024_003C_003E8__locals24.preload.OJBADDCFKGM = CS_0024_003C_003E8__locals24._003C_003E4__this.DKCLBLOLLNN(gameObject, CS_0024_003C_003E8__locals24.definition.MKOAPFHOOAG);
				if (CS_0024_003C_003E8__locals24.preload.OJBADDCFKGM == null)
				{
					CS_0024_003C_003E8__locals24._003C_003E4__this.HMPINCCFPCK.Remove(CS_0024_003C_003E8__locals24.definition.MKOAPFHOOAG);
				}
				else
				{
					CS_0024_003C_003E8__locals24.preload.OJBADDCFKGM.IMEHFOJFKKB.SetActive(value: false);
					CS_0024_003C_003E8__locals24.preload.JGAIDGKODOK = CS_0024_003C_003E8__locals24._003C_003E4__this.StartCoroutine(CS_0024_003C_003E8__locals24._003C_003E4__this.JGBDEMNBKMP(CS_0024_003C_003E8__locals24.preload));
				}
			}
		});
	}

	private void JAMEJIBMIPC(EJNKKJOFDEB OEHBJHOIKDN)
	{
		if (!MJANEIEMELG(OEHBJHOIKDN))
		{
			OEHBJHOIKDN.NCFMOPJEFDD = false;
			if (OEHBJHOIKDN.CDMJDHGJKLE != null)
			{
				OEHBJHOIKDN.CDMJDHGJKLE.Stop();
				OEHBJHOIKDN.CDMJDHGJKLE.enabled = OEHBJHOIKDN.CPKAEMIMMKK.Count > 0;
			}
			if (OEHBJHOIKDN.IMEHFOJFKKB != null)
			{
				OEHBJHOIKDN.IMEHFOJFKKB.SetActive(OEHBJHOIKDN.CPKAEMIMMKK.Count > 0);
			}
		}
	}

	private void Update()
	{
		FMEMIOAECJB.Clear();
		foreach (KeyValuePair<HDJEOFMOAME, PPMGBJAHPBN> item in LFPNFILNJJI)
		{
			PPMGBJAHPBN value = item.Value;
			if (value.KKGEHCPMFDC == null || !value.KKGEHCPMFDC.gameObject.activeInHierarchy || value.OJBADDCFKGM.CDMJDHGJKLE == null || !value.OJBADDCFKGM.CDMJDHGJKLE.isActiveAndEnabled || (!value.OJBADDCFKGM.NCFMOPJEFDD && !value.OJBADDCFKGM.CDMJDHGJKLE.IsPlaying()))
			{
				FMEMIOAECJB.Add(item.Key);
			}
		}
		foreach (HDJEOFMOAME item2 in FMEMIOAECJB)
		{
			item2.OFCHJEBIIKP();
		}
		FMEMIOAECJB.Clear();
		NPCAHKCIDPL.Clear();
		foreach (KeyValuePair<HIDFBKMHOLG, EJNKKJOFDEB> item3 in HKKDDNDJAIM)
		{
			EJNKKJOFDEB value2 = item3.Value;
			FDPPENOCDHK.Clear();
			foreach (Transform item4 in value2.CPKAEMIMMKK)
			{
				if (item4 == null)
				{
					FDPPENOCDHK.Add(item4);
				}
			}
			foreach (Transform item5 in FDPPENOCDHK)
			{
				value2.CPKAEMIMMKK.Remove(item5);
				if (value2.CDMJDHGJKLE != null)
				{
					value2.CDMJDHGJKLE.RemoveTargetRoot(item5);
				}
			}
			if (value2.CDMJDHGJKLE == null)
			{
				NPCAHKCIDPL.Add(item3.Key);
			}
			else if (JGDNKMEEHAL.get_Item(item3.Key).OIGHFALDGAK)
			{
				JAMEJIBMIPC(value2);
			}
			else if (value2.CPKAEMIMMKK.Count == 0)
			{
				NPCAHKCIDPL.Add(item3.Key);
			}
		}
		foreach (HIDFBKMHOLG item6 in NPCAHKCIDPL)
		{
			GCOIBHGFMOC(HKKDDNDJAIM.get_Item(item6));
			HKKDDNDJAIM.Remove(item6);
		}
		FDPPENOCDHK.Clear();
		NPCAHKCIDPL.Clear();
	}

	private bool DIKGENMMMOO(Transform IEELGIJIDAL)
	{
		foreach (PPMGBJAHPBN value in LFPNFILNJJI.Values)
		{
			if (value.IGEOKNILOCF && value.KKGEHCPMFDC == IEELGIJIDAL)
			{
				return true;
			}
		}
		return false;
	}

	private static AnimationCurve FKDCJODJKIG(AnimationCurve PGOKBCDFBNF, float NLEPJEHDPIN)
	{
		if (PGOKBCDFBNF == null)
		{
			return null;
		}
		Keyframe[] keys = PGOKBCDFBNF.keys;
		for (int i = 0; i < keys.Length; i++)
		{
			keys[i].time *= NLEPJEHDPIN;
			keys[i].inTangent /= NLEPJEHDPIN;
			keys[i].outTangent /= NLEPJEHDPIN;
		}
		return new AnimationCurve(keys)
		{
			preWrapMode = WrapMode.ClampForever,
			postWrapMode = WrapMode.ClampForever
		};
	}

	private static ScreenSpaceOutline.MaterialAnimation DDODCIMGDFM(ScreenSpaceOutline EICEKGEDHDH, string[] KBDNCBAAOBL)
	{
		if (KBDNCBAAOBL == null || KBDNCBAAOBL.Length == 0 || EICEKGEDHDH.animations == null)
		{
			return null;
		}
		List<ScreenSpaceOutline.MaterialAnimation> list = new List<ScreenSpaceOutline.MaterialAnimation>(KBDNCBAAOBL.Length);
		float num = 0.01f;
		for (int i = 0; i < KBDNCBAAOBL.Length; i++)
		{
			AGGNALELNMM CS_0024_003C_003E8__locals3 = new AGGNALELNMM();
			CS_0024_003C_003E8__locals3.name = KBDNCBAAOBL[i];
			if (string.IsNullOrEmpty(CS_0024_003C_003E8__locals3.name))
			{
				return null;
			}
			ScreenSpaceOutline.MaterialAnimation materialAnimation = EICEKGEDHDH.animations.Find((ScreenSpaceOutline.MaterialAnimation item) => item != null && item.animName == CS_0024_003C_003E8__locals3.name);
			if (materialAnimation == null || float.IsNaN(materialAnimation.duration) || float.IsInfinity(materialAnimation.duration))
			{
				return null;
			}
			if (!list.Contains(materialAnimation))
			{
				list.Add(materialAnimation);
			}
			num = Mathf.Max(num, materialAnimation.duration);
		}
		if (list.Count == 1)
		{
			return list.get_Item(0);
		}
		ScreenSpaceOutline.MaterialAnimation materialAnimation2 = new ScreenSpaceOutline.MaterialAnimation
		{
			animName = "__LobbyCombined_" + Guid.NewGuid().ToString("N"),
			duration = num
		};
		foreach (ScreenSpaceOutline.MaterialAnimation item in list)
		{
			float num2 = Mathf.Max(0.01f, item.duration) / num;
			if (item.tracks != null)
			{
				foreach (ScreenSpaceOutline.MaterialTrack track in item.tracks)
				{
					if (track != null)
					{
						materialAnimation2.tracks.Add(PBPHMBEHLBP(track, num2));
					}
				}
			}
			if (item.keywordTracks == null)
			{
				continue;
			}
			foreach (ScreenSpaceOutline.KeywordTrack keywordTrack2 in item.keywordTracks)
			{
				if (keywordTrack2 == null)
				{
					continue;
				}
				ScreenSpaceOutline.KeywordTrack keywordTrack = new ScreenSpaceOutline.KeywordTrack
				{
					keyword = keywordTrack2.keyword,
					shader = keywordTrack2.shader
				};
				if (keywordTrack2.keys != null)
				{
					foreach (ScreenSpaceOutline.KeywordKey key in keywordTrack2.keys)
					{
						if (key != null)
						{
							keywordTrack.keys.Add(new ScreenSpaceOutline.KeywordKey
							{
								time = Mathf.Clamp01(key.time) * num2,
								enabled = key.enabled
							});
						}
					}
				}
				materialAnimation2.keywordTracks.Add(keywordTrack);
			}
		}
		EICEKGEDHDH.animations.Add(materialAnimation2);
		return materialAnimation2;
	}

	private EJNKKJOFDEB MAGALKNMLEJ(string IPHKEPIABKB)
	{
		if (string.IsNullOrEmpty(IPHKEPIABKB))
		{
			UnityEngine.Debug.LogError("ScreenSpaceOutline effect path is empty.", this);
			return null;
		}
		if (HMPINCCFPCK.TryGetValue(IPHKEPIABKB, out var value) && value.OJBADDCFKGM != null)
		{
			if (value.JGAIDGKODOK != null)
			{
				StopCoroutine(value.JGAIDGKODOK);
			}
			EJNKKJOFDEB oJBADDCFKGM = value.OJBADDCFKGM;
			value.OJBADDCFKGM = null;
			value.JGAIDGKODOK = null;
			oJBADDCFKGM.IMEHFOJFKKB.SetActive(value: true);
			return oJBADDCFKGM;
		}
		return DKCLBLOLLNN(Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(IPHKEPIABKB), IPHKEPIABKB);
	}

	public void KGMHJINBNED(bool PMEJBFJKOLB = true)
	{
		if (PMEJBFJKOLB)
		{
			StopAllCoroutines();
			foreach (DIJEAJLDALJ value2 in HMPINCCFPCK.Values)
			{
				if (value2.OJBADDCFKGM != null)
				{
					GCOIBHGFMOC(value2.OJBADDCFKGM);
				}
			}
			HMPINCCFPCK.Clear();
		}
		FMEMIOAECJB.Clear();
		FMEMIOAECJB.AddRange(LFPNFILNJJI.Keys);
		foreach (HDJEOFMOAME item in FMEMIOAECJB)
		{
			item.OFCHJEBIIKP();
		}
		FMEMIOAECJB.Clear();
		NPCAHKCIDPL.Clear();
		foreach (KeyValuePair<HIDFBKMHOLG, EJNKKJOFDEB> item2 in HKKDDNDJAIM)
		{
			EJNKKJOFDEB value = item2.Value;
			if (!PMEJBFJKOLB && JGDNKMEEHAL.get_Item(item2.Key).OIGHFALDGAK)
			{
				value.CPKAEMIMMKK.Clear();
				value.NCFMOPJEFDD = false;
				NBDIBENMLOH(value);
			}
			else
			{
				GCOIBHGFMOC(value);
				NPCAHKCIDPL.Add(item2.Key);
			}
		}
		foreach (HIDFBKMHOLG item3 in NPCAHKCIDPL)
		{
			HKKDDNDJAIM.Remove(item3);
		}
		NPCAHKCIDPL.Clear();
	}

	private bool MJANEIEMELG(EJNKKJOFDEB OEHBJHOIKDN, Transform IEELGIJIDAL = null)
	{
		foreach (PPMGBJAHPBN value in LFPNFILNJJI.Values)
		{
			if (value.OJBADDCFKGM == OEHBJHOIKDN && (IEELGIJIDAL == null || value.KKGEHCPMFDC == IEELGIJIDAL))
			{
				return true;
			}
		}
		return false;
	}

	private void NDBIKOJCMIK(Transform IEELGIJIDAL)
	{
		FMEMIOAECJB.Clear();
		foreach (KeyValuePair<HDJEOFMOAME, PPMGBJAHPBN> item in LFPNFILNJJI)
		{
			if (item.Value.KKGEHCPMFDC == IEELGIJIDAL && item.Value.OJBADDCFKGM.CDMJDHGJKLE != null && item.Value.OJBADDCFKGM.CDMJDHGJKLE.innerRenderingMode == ScreenSpaceOutline.InnerRenderingMode.ReplaceShader)
			{
				FMEMIOAECJB.Add(item.Key);
			}
		}
		foreach (HDJEOFMOAME item2 in FMEMIOAECJB)
		{
			item2.OFCHJEBIIKP();
		}
		FMEMIOAECJB.Clear();
	}

	private HDJEOFMOAME JNHGKLOGIJA(HIDFBKMHOLG PAPJDGEPNMB, AKDFCMKDKPE LPKBAELNKLH, Transform IEELGIJIDAL, Action NBMEINEPCOJ)
	{
		if (!isActiveAndEnabled || IEELGIJIDAL == null || !IEELGIJIDAL.gameObject.activeInHierarchy)
		{
			NBMEINEPCOJ?.Invoke();
			return null;
		}
		EJNKKJOFDEB eJNKKJOFDEB = BLNIDFNGLEP(PAPJDGEPNMB, LPKBAELNKLH);
		if (eJNKKJOFDEB == null)
		{
			NBMEINEPCOJ?.Invoke();
			return null;
		}
		if (!eJNKKJOFDEB.NCFMOPJEFDD)
		{
			HNCGNABDNEP(eJNKKJOFDEB, KHJGNCFHDKG: false);
		}
		HDJEOFMOAME hDJEOFMOAME = new HDJEOFMOAME(this, eJNKKJOFDEB.GLANFLBDOMN.duration);
		LFPNFILNJJI.Add(hDJEOFMOAME, new PPMGBJAHPBN(eJNKKJOFDEB, IEELGIJIDAL, eJNKKJOFDEB.GLANFLBDOMN, NBMEINEPCOJ)
		{
			JMBDGHLPNJP = true
		});
		eJNKKJOFDEB.IMEHFOJFKKB.SetActive(value: true);
		eJNKKJOFDEB.CDMJDHGJKLE.AddTargetRoot(IEELGIJIDAL);
		eJNKKJOFDEB.CDMJDHGJKLE.enabled = true;
		eJNKKJOFDEB.NCFMOPJEFDD = true;
		return hDJEOFMOAME;
	}

	private void HKFKJDGGMLI(HDJEOFMOAME HLAIJFCOGBM, bool KHJGNCFHDKG)
	{
		if (!LFPNFILNJJI.TryGetValue(HLAIJFCOGBM, out var value))
		{
			return;
		}
		LFPNFILNJJI.Remove(HLAIJFCOGBM);
		HLAIJFCOGBM.MHMNHHGDGPL();
		if (value.JMBDGHLPNJP)
		{
			if (!value.OJBADDCFKGM.CPKAEMIMMKK.Contains(value.KKGEHCPMFDC) && !MJANEIEMELG(value.OJBADDCFKGM, value.KKGEHCPMFDC) && value.OJBADDCFKGM.CDMJDHGJKLE != null)
			{
				value.OJBADDCFKGM.CDMJDHGJKLE.RemoveTargetRoot(value.KKGEHCPMFDC);
			}
			JAMEJIBMIPC(value.OJBADDCFKGM);
			if (KHJGNCFHDKG)
			{
				value.LCJPHCHEHGO?.Invoke();
			}
			return;
		}
		if (value.OJBADDCFKGM.CDMJDHGJKLE != null)
		{
			value.OJBADDCFKGM.CDMJDHGJKLE.OnAnimationFinished -= value.HGOLLIJAOMA;
			if (value.MBCCGBJCCKM.animName.StartsWith("__LobbyCombined_", StringComparison.Ordinal))
			{
				value.OJBADDCFKGM.CDMJDHGJKLE.animations.Remove(value.MBCCGBJCCKM);
			}
		}
		if (HMPINCCFPCK.TryGetValue(value.OJBADDCFKGM.MKOAPFHOOAG, out var value2) && value2.OJBADDCFKGM == null)
		{
			NBDIBENMLOH(value.OJBADDCFKGM);
			value2.OJBADDCFKGM = value.OJBADDCFKGM;
		}
		else
		{
			GCOIBHGFMOC(value.OJBADDCFKGM);
		}
		if (KHJGNCFHDKG)
		{
			value.LCJPHCHEHGO?.Invoke();
		}
	}

	public void MLCBIPNBJLE(HIDFBKMHOLG PAPJDGEPNMB, Transform IEELGIJIDAL)
	{
		if (!isActiveAndEnabled || IEELGIJIDAL == null || DIKGENMMMOO(IEELGIJIDAL))
		{
			return;
		}
		if (!JGDNKMEEHAL.TryGetValue(PAPJDGEPNMB, out var value) || !value.GIPCCLCBNMK)
		{
			UnityEngine.Debug.LogError($"ScreenSpaceOutline effect {PAPJDGEPNMB} is not a persistent effect. Use PlayOnce.", this);
			return;
		}
		EJNKKJOFDEB eJNKKJOFDEB = BLNIDFNGLEP(PAPJDGEPNMB, value);
		if (eJNKKJOFDEB != null && !eJNKKJOFDEB.CPKAEMIMMKK.Contains(IEELGIJIDAL))
		{
			if (value.HDNDPHBFHLN)
			{
				HNCGNABDNEP(eJNKKJOFDEB, KHJGNCFHDKG: false);
			}
			eJNKKJOFDEB.CPKAEMIMMKK.Add(IEELGIJIDAL);
			eJNKKJOFDEB.IMEHFOJFKKB.SetActive(value: true);
			eJNKKJOFDEB.CDMJDHGJKLE.AddTargetRoot(IEELGIJIDAL);
			eJNKKJOFDEB.CDMJDHGJKLE.enabled = true;
		}
	}

	public void CICMOFAGFOI(HIDFBKMHOLG PAPJDGEPNMB, Transform IEELGIJIDAL)
	{
		if ((object)IEELGIJIDAL == null || !HKKDDNDJAIM.TryGetValue(PAPJDGEPNMB, out var value) || !value.CPKAEMIMMKK.Remove(IEELGIJIDAL))
		{
			return;
		}
		if (JGDNKMEEHAL.get_Item(PAPJDGEPNMB).OIGHFALDGAK)
		{
			if (!MJANEIEMELG(value, IEELGIJIDAL) && value.CDMJDHGJKLE != null)
			{
				value.CDMJDHGJKLE.RemoveTargetRoot(IEELGIJIDAL);
			}
			JAMEJIBMIPC(value);
		}
		else if (value.CPKAEMIMMKK.Count == 0)
		{
			HKKDDNDJAIM.Remove(PAPJDGEPNMB);
			GCOIBHGFMOC(value);
		}
		else if (value.CDMJDHGJKLE != null)
		{
			value.CDMJDHGJKLE.RemoveTargetRoot(IEELGIJIDAL);
		}
	}

	private EJNKKJOFDEB DKCLBLOLLNN(GameObject BJNGHCLFJAL, string IPHKEPIABKB)
	{
		if (BJNGHCLFJAL == null)
		{
			UnityEngine.Debug.LogError("ScreenSpaceOutline effect " + IPHKEPIABKB + " failed to load.", this);
			return null;
		}
		ScreenSpaceOutline[] componentsInChildren = BJNGHCLFJAL.GetComponentsInChildren<ScreenSpaceOutline>(includeInactive: true);
		if (componentsInChildren.Length != 1)
		{
			UnityEngine.Debug.LogError("ScreenSpaceOutline effect " + IPHKEPIABKB + " requires exactly one ScreenSpaceOutline.", BJNGHCLFJAL);
			BJNGHCLFJAL.SetActive(value: false);
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(BJNGHCLFJAL);
			return null;
		}
		ScreenSpaceOutline screenSpaceOutline = componentsInChildren[0];
		screenSpaceOutline.enabled = false;
		screenSpaceOutline.Stop();
		screenSpaceOutline.ClearTargets();
		BJNGHCLFJAL.SetActive(value: true);
		if (!screenSpaceOutline.gameObject.activeInHierarchy)
		{
			UnityEngine.Debug.LogError("ScreenSpaceOutline effect " + IPHKEPIABKB + " has an inactive effect node.", BJNGHCLFJAL);
			BJNGHCLFJAL.SetActive(value: false);
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(BJNGHCLFJAL);
			return null;
		}
		return new EJNKKJOFDEB(BJNGHCLFJAL, screenSpaceOutline, IPHKEPIABKB);
	}

	private static ScreenSpaceOutline.MaterialTrack PBPHMBEHLBP(ScreenSpaceOutline.MaterialTrack ELNHEKLHDIE, float NLEPJEHDPIN)
	{
		Gradient gradient = null;
		if (ELNHEKLHDIE.colorGradient != null)
		{
			GradientColorKey[] colorKeys = ELNHEKLHDIE.colorGradient.colorKeys;
			GradientAlphaKey[] alphaKeys = ELNHEKLHDIE.colorGradient.alphaKeys;
			for (int i = 0; i < colorKeys.Length; i++)
			{
				colorKeys[i].time *= NLEPJEHDPIN;
			}
			for (int j = 0; j < alphaKeys.Length; j++)
			{
				alphaKeys[j].time *= NLEPJEHDPIN;
			}
			gradient = new Gradient
			{
				mode = ELNHEKLHDIE.colorGradient.mode
			};
			gradient.SetKeys(colorKeys, alphaKeys);
		}
		return new ScreenSpaceOutline.MaterialTrack
		{
			target = ELNHEKLHDIE.target,
			propertyName = ELNHEKLHDIE.propertyName,
			type = ELNHEKLHDIE.type,
			useColorGradient = ELNHEKLHDIE.useColorGradient,
			colorGradient = gradient,
			curve = FKDCJODJKIG(ELNHEKLHDIE.curve, NLEPJEHDPIN),
			r = FKDCJODJKIG(ELNHEKLHDIE.r, NLEPJEHDPIN),
			g = FKDCJODJKIG(ELNHEKLHDIE.g, NLEPJEHDPIN),
			b = FKDCJODJKIG(ELNHEKLHDIE.b, NLEPJEHDPIN),
			a = FKDCJODJKIG(ELNHEKLHDIE.a, NLEPJEHDPIN),
			x = FKDCJODJKIG(ELNHEKLHDIE.x, NLEPJEHDPIN),
			y = FKDCJODJKIG(ELNHEKLHDIE.y, NLEPJEHDPIN),
			z = FKDCJODJKIG(ELNHEKLHDIE.z, NLEPJEHDPIN),
			w = FKDCJODJKIG(ELNHEKLHDIE.w, NLEPJEHDPIN)
		};
	}

	public HDJEOFMOAME IAFGKOCDKNF(Transform IEELGIJIDAL, Action NBMEINEPCOJ)
	{
		EEJHMLMEDON(IEELGIJIDAL);
		CICMOFAGFOI(HIDFBKMHOLG.Locked, IEELGIJIDAL);
		CICMOFAGFOI(HIDFBKMHOLG.Unlockable, IEELGIJIDAL);
		HDJEOFMOAME hDJEOFMOAME = INLIIPKOMLN(HIDFBKMHOLG.Dissolve, IEELGIJIDAL, NBMEINEPCOJ);
		if (hDJEOFMOAME != null && LFPNFILNJJI.TryGetValue(hDJEOFMOAME, out var value))
		{
			value.IGEOKNILOCF = true;
		}
		return hDJEOFMOAME;
	}

	private static void GCOIBHGFMOC(EJNKKJOFDEB AKOPIEPIMGE)
	{
		if (AKOPIEPIMGE.CDMJDHGJKLE != null && AKOPIEPIMGE.POAMFGHELIL != null)
		{
			AKOPIEPIMGE.CDMJDHGJKLE.OnAnimationFinished -= AKOPIEPIMGE.POAMFGHELIL;
		}
		NBDIBENMLOH(AKOPIEPIMGE);
		if (AKOPIEPIMGE.IMEHFOJFKKB != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(AKOPIEPIMGE.IMEHFOJFKKB);
		}
	}

	[IteratorStateMachine(typeof(PLELKJKIJGE))]
	private IEnumerator JGBDEMNBKMP(DIJEAJLDALJ GKNAHGEEGIG)
	{
		//yield-return decompiler failed: Could not find currentField
		return new PLELKJKIJGE(0)
		{
			preload = GKNAHGEEGIG
		};
	}

	private void OnDisable()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ > 102)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}

	private EJNKKJOFDEB BLNIDFNGLEP(HIDFBKMHOLG PAPJDGEPNMB, AKDFCMKDKPE LPKBAELNKLH)
	{
		OCIAFLNPJOL CS_0024_003C_003E8__locals21 = new OCIAFLNPJOL();
		CS_0024_003C_003E8__locals21._003C_003E4__this = this;
		if (HKKDDNDJAIM.TryGetValue(PAPJDGEPNMB, out CS_0024_003C_003E8__locals21.entry) && CS_0024_003C_003E8__locals21.entry.CDMJDHGJKLE == null)
		{
			HKKDDNDJAIM.Remove(PAPJDGEPNMB);
			GCOIBHGFMOC(CS_0024_003C_003E8__locals21.entry);
		}
		if (!HKKDDNDJAIM.TryGetValue(PAPJDGEPNMB, out CS_0024_003C_003E8__locals21.entry))
		{
			CS_0024_003C_003E8__locals21.entry = MAGALKNMLEJ(LPKBAELNKLH.MKOAPFHOOAG);
			if (CS_0024_003C_003E8__locals21.entry == null)
			{
				return null;
			}
			if (LPKBAELNKLH.OHHBGCCGFAI.Length != 0 && CS_0024_003C_003E8__locals21.entry.CDMJDHGJKLE.animations != null)
			{
				foreach (ScreenSpaceOutline.MaterialAnimation animation in CS_0024_003C_003E8__locals21.entry.CDMJDHGJKLE.animations)
				{
					if (animation != null)
					{
						animation.playOnEnable = false;
					}
				}
			}
			HKKDDNDJAIM.Add(PAPJDGEPNMB, CS_0024_003C_003E8__locals21.entry);
			if (LPKBAELNKLH.HDNDPHBFHLN)
			{
				CS_0024_003C_003E8__locals21.entry.GLANFLBDOMN = DDODCIMGDFM(CS_0024_003C_003E8__locals21.entry.CDMJDHGJKLE, LPKBAELNKLH.OHHBGCCGFAI);
				if (CS_0024_003C_003E8__locals21.entry.GLANFLBDOMN == null)
				{
					UnityEngine.Debug.LogError($"ScreenSpaceOutline effect {PAPJDGEPNMB} has missing shared animations.", this);
					HKKDDNDJAIM.Remove(PAPJDGEPNMB);
					GCOIBHGFMOC(CS_0024_003C_003E8__locals21.entry);
					return null;
				}
				CS_0024_003C_003E8__locals21.entry.POAMFGHELIL = (string name) =>
				{
					if (name == CS_0024_003C_003E8__locals21.entry.GLANFLBDOMN.animName)
					{
						CS_0024_003C_003E8__locals21._003C_003E4__this.HNCGNABDNEP(CS_0024_003C_003E8__locals21.entry, KHJGNCFHDKG: true);
					}
				};
				CS_0024_003C_003E8__locals21.entry.CDMJDHGJKLE.OnAnimationFinished += CS_0024_003C_003E8__locals21.entry.POAMFGHELIL;
			}
		}
		return CS_0024_003C_003E8__locals21.entry;
	}

	public void EEJHMLMEDON(Transform IEELGIJIDAL)
	{
		FMEMIOAECJB.Clear();
		foreach (KeyValuePair<HDJEOFMOAME, PPMGBJAHPBN> item in LFPNFILNJJI)
		{
			if (item.Value.IGEOKNILOCF && item.Value.KKGEHCPMFDC == IEELGIJIDAL)
			{
				FMEMIOAECJB.Add(item.Key);
			}
		}
		foreach (HDJEOFMOAME item2 in FMEMIOAECJB)
		{
			item2.OFCHJEBIIKP();
		}
		FMEMIOAECJB.Clear();
	}

	private void LateUpdate()
	{
		foreach (EJNKKJOFDEB value in HKKDDNDJAIM.Values)
		{
			if (value.NCFMOPJEFDD && !(value.CDMJDHGJKLE == null))
			{
				value.NCFMOPJEFDD = false;
				value.CDMJDHGJKLE.useUnscaledTime = true;
				value.CDMJDHGJKLE.maxAnimationDeltaTime = 0.1f;
				value.CDMJDHGJKLE.Play(value.GLANFLBDOMN.animName, false);
			}
		}
	}

	private void OnDestroy()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ > 102)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}
}
