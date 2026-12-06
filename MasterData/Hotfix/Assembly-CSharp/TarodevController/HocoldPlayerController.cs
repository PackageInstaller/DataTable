using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using Cinemachine;
using CommonFrameWork;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GF2.Message;
using UnityEngine;

namespace TarodevController;

public class HocoldPlayerController : MonoBehaviour, EAAEPGMAFLC
{
	[Serializable]
	public struct CollisionInfo
	{
		public bool up;

		public bool down;

		public bool left;

		public bool right;

		public bool KOBMOFCIPGB(JBGHDJKOPEN ACCPPFCJFKG)
		{
			return ACCPPFCJFKG switch
			{
				JBGHDJKOPEN.down => down, 
				JBGHDJKOPEN.left => left, 
				JBGHDJKOPEN.up => up, 
				JBGHDJKOPEN.right => right, 
				_ => false, 
			};
		}
	}

	public enum JBGHDJKOPEN
	{
		left = 1,
		right,
		up,
		down
	}

	[CompilerGenerated]
	private sealed class HHDNPHMHKGN
	{
		public DKIMGHEHPFM range;

		public HocoldPlayerController _003C_003E4__this;

		internal bool MKGGKFCHAMF(Vector2 point)
		{
			return Physics2D.Raycast(point, range.JBAADMBMJJE, _003C_003E4__this._detectionRayLength, _003C_003E4__this._groundLayer);
		}

		public HHDNPHMHKGN()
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
	private sealed class OFLEIMLOGBM
	{
		public HocoldPlayerController _003C_003E4__this;

		public DKIMGHEHPFM range;

		public LayerMask layer;

		public string colliderTag;

		public GameObject go;

		public OFLEIMLOGBM()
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

		internal bool OPPGNBGLPOO(Vector2 point)
		{
			return _003C_003E4__this.CDBLHHBNMEE(point, range, layer, colliderTag, go);
		}
	}

	[CompilerGenerated]
	private sealed class GGMMJHEEDGL
	{
		public HocoldPlayerController _003C_003E4__this;

		public DKIMGHEHPFM range;

		public LayerMask layer;

		public Type T;

		public GameObject go;

		internal bool OPPGNBGLPOO(Vector2 point)
		{
			return _003C_003E4__this.CDBLHHBNMEE(point, range, layer, T, go);
		}

		public GGMMJHEEDGL()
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
	private sealed class IIJHJBHBLHJ : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public HocoldPlayerController _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 8;
				/*Error near IL_0003: Unknown opcode: 0xFF*/;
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
				_ = 8;
				/*Error near IL_0003: Unknown opcode: 0xFF*/;
			}
		}

		[DebuggerHidden]
		public IIJHJBHBLHJ(int _003C_003E1__state)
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
			HocoldPlayerController hocoldPlayerController = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				hocoldPlayerController.OKDLCBLFDEB.enabled = false;
				hocoldPlayerController.StartCoroutine(hocoldPlayerController.MCGOEDEIPNM());
				_003C_003E2__current = hocoldPlayerController.JMABNEGFAOL.NFGADICJHDC();
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				hocoldPlayerController.GBHHJDCNCLH.DisableKeyword("FADE_ON");
				hocoldPlayerController.GBHHJDCNCLH.SetFloat("_FadeAmount", 0f);
				MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.BMDCAAENLAH();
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
	private sealed class OGFAGNCHFJL : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public HocoldPlayerController _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*OpCode not supported: DebugBreak*/;
				/*Error near IL_0003: Unknown opcode: 0xFF*/;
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
				/*OpCode not supported: DebugBreak*/;
				/*Error near IL_0003: Unknown opcode: 0xFF*/;
			}
		}

		[DebuggerHidden]
		public OGFAGNCHFJL(int _003C_003E1__state)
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
			HocoldPlayerController hocoldPlayerController = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = hocoldPlayerController.JMABNEGFAOL.NFGADICJHDC(2f);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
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
	private sealed class HPEMFNGNGIO : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public HocoldPlayerController _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: ldarg 2 (out-of-bounds)*/;
				/*Error near IL_0003: Unknown opcode: 0xFF*/;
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
				/*Error near IL_0002: ldarg 2 (out-of-bounds)*/;
				/*Error near IL_0003: Unknown opcode: 0xFF*/;
			}
		}

		[DebuggerHidden]
		public HPEMFNGNGIO(int _003C_003E1__state)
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
			HocoldPlayerController CS_0024_003C_003E8__locals3 = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				CS_0024_003C_003E8__locals3.GBHHJDCNCLH.EnableKeyword("FADE_ON");
				CS_0024_003C_003E8__locals3.GBHHJDCNCLH.SetFloat("_FadeAmount", 0f);
				TweenerCore<float, float, FloatOptions> tweenerCore = DOTween.To(() =>
				{
					if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Unknown opcode: 0xF3*/;
				}, (float MDLJCPCEJCM) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Unknown opcode: 0xF8*/;
				}, 1f, 1f);
				tweenerCore.onComplete = (TweenCallback)Delegate.Combine(tweenerCore.onComplete, (TweenCallback)(() =>
				{
					CS_0024_003C_003E8__locals3.BNMIMODLHDJ();
				}));
				_003C_003E2__current = new WaitForSeconds(1f);
				_003C_003E1__state = 1;
				return true;
			}
			case 1:
				_003C_003E1__state = -1;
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

	public float dashAngle = 0.4f;

	[CompilerGenerated]
	private Vector3 IAFJBBBBEOE__BackingField;

	[CompilerGenerated]
	private GPLPDHCMEIE KMJLACDMNJB__BackingField;

	[CompilerGenerated]
	private bool BGONJBBHNOH__BackingField;

	[CompilerGenerated]
	private bool CIHJJPKFDGE__BackingField;

	private bool FCOCCFLFMJE;

	[CompilerGenerated]
	private bool JGBNMLCDFLA__BackingField;

	[CompilerGenerated]
	private bool LHHNMFCLAKD__BackingField;

	[CompilerGenerated]
	private Vector3 GODPGLKKLAO__BackingField;

	[CompilerGenerated]
	private Vector3 PBCNOGAEOOF__BackingField;

	private PlayerAnimator FPFBLNPBBPA;

	[CompilerGenerated]
	private Vector3 KFFHHNCMDHF__BackingField;

	[CompilerGenerated]
	private Vector3 HDPHMMPECKK__BackingField;

	[CompilerGenerated]
	private Vector3 LLIIOANMGAE__BackingField;

	[CompilerGenerated]
	private Vector3 PLKMGKFGPJG__BackingField;

	[CompilerGenerated]
	private bool PKOBNFDNKAL__BackingField;

	private Vector3 KCHHIPIJCKM;

	public float _currentHorizontalSpeed;

	public float _currentVerticalSpeed;

	private bool APIGPEMABDD;

	public float thresHold = 0.1f;

	public bool isDashing;

	private bool IPBMHMFKJDA = true;

	private DashWave NOAPEJLFFPH;

	private DeathCircle JMABNEGFAOL;

	private TrailRenderer OKDLCBLFDEB;

	private GameObject NICBJGBJLKH;

	private GameObject OKMJHNFOGEN;

	public bool isTalking;

	public float endTimer = 1f;

	public float endTimer_2;

	public bool isAdvancedEnd;

	public bool CanReverse;

	public bool gainReverse;

	public CinemachineImpulseSource impulseSourceXY;

	public CinemachineImpulseSource impulseSourceX;

	public CinemachineImpulseSource impulseSourceY;

	public Animator anim;

	public Animation_Event animation_Event;

	public SpriteRenderer Sp;

	private Material GBHHJDCNCLH;

	public bool isSound = true;

	public GameObject MovingGround;

	private Transform MJKGBIBNEHC;

	private GameObject CBAEALJCBEO;

	public GameObject Cake;

	[Header("COLLISION")]
	[SerializeField]
	private Bounds _characterBounds;

	[SerializeField]
	private LayerMask _groundLayer;

	[SerializeField]
	private LayerMask _cakeLayer;

	[SerializeField]
	private int _detectorCount = 3;

	[SerializeField]
	private float _detectionRayLength = 0.1f;

	[SerializeField]
	[Range(0.1f, 0.3f)]
	private float _rayBuffer = 0.1f;

	private DKIMGHEHPFM HECKJJDEIJD;

	private DKIMGHEHPFM EGDMHDPHBNA;

	private DKIMGHEHPFM PHBOFIFBGBK;

	private DKIMGHEHPFM NFKKIAEDDIJ;

	[SerializeField]
	private CollisionInfo _colObstacle;

	[SerializeField]
	private CollisionInfo _colIce;

	[SerializeField]
	public bool _colUp;

	[SerializeField]
	public bool _colRight;

	[SerializeField]
	public bool _colDown;

	[SerializeField]
	public bool _colLeft;

	[SerializeField]
	public bool _colUP_Ice;

	[SerializeField]
	public bool _colRight_Ice;

	[SerializeField]
	public bool _colDown_Ice;

	[SerializeField]
	public bool _colLeft_Ice;

	[SerializeField]
	private bool _colUP_Cake;

	[SerializeField]
	private bool _colRight_Cake;

	[SerializeField]
	private bool _colDown_Cake;

	[SerializeField]
	private bool _colLeft_Cake;

	private float MLOHNFBEKPF;

	[Header("DASH")]
	[SerializeField]
	private float dashSpeed = 40f;

	[SerializeField]
	public float duration_1 = 0.2f;

	[SerializeField]
	public float duration_2 = 0.05f;

	[SerializeField]
	private float dashCount = 1f;

	[SerializeField]
	private float dashMaxCount = 1f;

	private float FDKOLDHNKIE;

	private float ABOAAEPFECJ;

	private float JLHLAHPPCFE;

	public float Dashdir;

	[Header("WALKING")]
	[SerializeField]
	private float _acceleration = 90f;

	[SerializeField]
	private float _moveClamp = 13f;

	[SerializeField]
	private float _deAcceleration = 60f;

	[SerializeField]
	[Header("GRAVITY")]
	private float _fallClamp = -40f;

	[SerializeField]
	private float _fallClampReverse = 40f;

	[SerializeField]
	private float _minFallSpeed = 80f;

	[SerializeField]
	private float _maxFallSpeed = 120f;

	private float GGACPJFEOBM;

	[SerializeField]
	[Header("JUMPING")]
	private float _jumpHeight = 10f;

	[SerializeField]
	private float _jumpApexThreshold = 10f;

	[SerializeField]
	private float _coyoteTimeThreshold = 0.1f;

	[SerializeField]
	private float _jumpBuffer = 0.1f;

	[SerializeField]
	private float _jumpEndEarlyGravityModifier = 3f;

	[SerializeField]
	private bool _coyoteUsable;

	[SerializeField]
	private bool _endedJumpEarly = true;

	[SerializeField]
	private float _apexPoint;

	[SerializeField]
	private float _lastJumpPressed;

	[SerializeField]
	[Header("REVERSE")]
	private float Re_HoSpeed = 1f;

	private float OCFKCFFKDCK = 1f;

	private bool MOGDCJCAIHI;

	[Tooltip("Raising this value increases collision accuracy at the cost of performance.")]
	[SerializeField]
	[Header("MOVE")]
	private int _freeColliderIterations = 10;

	[Header("Enchant")]
	public float enchant_Value;

	public bool is_Enchant;

	[SerializeField]
	private float enchant_Time;

	[SerializeField]
	private float enchant_Time_Stay = 5f;

	[SerializeField]
	public bool enchant_hot;

	[SerializeField]
	public bool enchant_cold;

	[SerializeField]
	public int enchant_charcter_effect_value = 10;

	[SerializeField]
	public int enchant_screen_effect_value = 30;

	[SerializeField]
	public int enchant_limit = 60;

	[SerializeField]
	public int enchant_add_rate = 60;

	public GameObject Boss;

	public float Boss_min;

	public float Boss_max;

	[Header("Death")]
	public bool isDead;

	public bool isDeathAnimFinish;

	public Transform rebirth;

	private float EIFMBEJJHPO;

	[Header("Show and Hide sprite")]
	public bool isPaused;

	[CompilerGenerated]
	private bool GOHNHEOMNME__BackingField;

	public Vector3 HKFIPCBELCF
	{
		[CompilerGenerated]
		get
		{
			return IAFJBBBBEOE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IAFJBBBBEOE__BackingField = value;
		}
	}

	public GPLPDHCMEIE MFNIMLPMJMJ
	{
		[CompilerGenerated]
		get
		{
			return KMJLACDMNJB__BackingField;
		}
		[CompilerGenerated]
		set
		{
			KMJLACDMNJB__BackingField = value;
		}
	}

	public bool BDKLFDGMKDJ
	{
		[CompilerGenerated]
		get
		{
			return BGONJBBHNOH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BGONJBBHNOH__BackingField = value;
		}
	}

	public bool OHMEJACBLNF
	{
		[CompilerGenerated]
		get
		{
			return CIHJJPKFDGE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CIHJJPKFDGE__BackingField = value;
		}
	}

	public bool HAFDBGFHFHF
	{
		[CompilerGenerated]
		get
		{
			return JGBNMLCDFLA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JGBNMLCDFLA__BackingField = value;
		}
	}

	public bool JKOCEBEHFHH
	{
		[CompilerGenerated]
		get
		{
			return LHHNMFCLAKD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LHHNMFCLAKD__BackingField = value;
		}
	}

	public Vector3 LLOBKOGNKEN
	{
		[CompilerGenerated]
		get
		{
			return GODPGLKKLAO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GODPGLKKLAO__BackingField = value;
		}
	}

	public Vector3 MCMGDAOIIOG
	{
		[CompilerGenerated]
		get
		{
			return PBCNOGAEOOF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PBCNOGAEOOF__BackingField = value;
		}
	}

	public Vector3 HFOPFBKKOFI
	{
		[CompilerGenerated]
		get
		{
			return KFFHHNCMDHF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KFFHHNCMDHF__BackingField = value;
		}
	}

	public Vector3 ENDCAJMJALL
	{
		[CompilerGenerated]
		get
		{
			return HDPHMMPECKK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HDPHMMPECKK__BackingField = value;
		}
	}

	public Vector3 INEFCDHNNDM
	{
		[CompilerGenerated]
		get
		{
			return LLIIOANMGAE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LLIIOANMGAE__BackingField = value;
		}
	}

	public Vector3 IACCDMHFGNC
	{
		[CompilerGenerated]
		get
		{
			return PLKMGKFGPJG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PLKMGKFGPJG__BackingField = value;
		}
	}

	public bool JFDHJFKMDEA => _colDown;

	public bool PKIHBGJAECH
	{
		[CompilerGenerated]
		get
		{
			return PKOBNFDNKAL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PKOBNFDNKAL__BackingField = value;
		}
	}

	private bool ABLCLDDEMAP
	{
		get
		{
			if (_coyoteUsable && !_colDown)
			{
				return MLOHNFBEKPF + _coyoteTimeThreshold > Time.time;
			}
			return false;
		}
	}

	private bool DJAKCCCFHAI
	{
		get
		{
			if (_coyoteUsable && !_colUp)
			{
				return MLOHNFBEKPF + _coyoteTimeThreshold > Time.time;
			}
			return false;
		}
	}

	private bool NNDPPNJGJCL
	{
		get
		{
			if (_colDown)
			{
				return _lastJumpPressed + _jumpBuffer > Time.time;
			}
			return false;
		}
	}

	private bool NKAPMFNMKDH
	{
		get
		{
			if (_colUp)
			{
				return _lastJumpPressed + _jumpBuffer > Time.time;
			}
			return false;
		}
	}

	public bool DHHIDLABOGO
	{
		[CompilerGenerated]
		get
		{
			return GOHNHEOMNME__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GOHNHEOMNME__BackingField = value;
		}
	}

	[IteratorStateMachine(typeof(OGFAGNCHFJL))]
	public IEnumerator ILKEBPMGNGP()
	{
		//yield-return decompiler failed: Could not find currentField
		return new OGFAGNCHFJL(0)
		{
			_003C_003E4__this = this
		};
	}

	public bool NLOFGLDMHNG()
	{
		if (dashCount > 0f)
		{
			return !isDashing;
		}
		return false;
	}

	private void GPIJEPMACPH()
	{
		APIGPEMABDD = true;
		isDead = false;
	}

	private void PFLAILEGOKN()
	{
		Vector3 position = transform.position;
		LLOBKOGNKEN = new Vector3(_currentHorizontalSpeed, _currentVerticalSpeed);
		Vector3 vector = LLOBKOGNKEN * Time.deltaTime;
		Vector3 vector2 = position + vector + vector;
		Collider2D collider2D = Physics2D.OverlapBox(vector2, _characterBounds.size, 0f, _groundLayer);
		if (!collider2D && !Physics2D.Raycast(position, vector.normalized, vector.magnitude * 2f, _groundLayer).collider)
		{
			transform.position += vector;
			return;
		}
		Vector3 position2 = transform.position;
		for (int i = 1; i <= _freeColliderIterations; i++)
		{
			float t = (float)i / (float)_freeColliderIterations;
			Vector2 vector3 = Vector2.Lerp(position, vector2, t);
			if ((bool)Physics2D.OverlapBox(vector3, _characterBounds.size, 0f, _groundLayer))
			{
				transform.position = position2;
				if (i != 1)
				{
					break;
				}
				if (!MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.isReverse)
				{
					if (_currentVerticalSpeed < 0f && !_colUp)
					{
						_currentVerticalSpeed = 0f;
					}
					Vector3 vector4 = transform.position - collider2D.transform.position;
					transform.position += vector4.normalized * vector.magnitude;
				}
				else
				{
					if (_currentVerticalSpeed > 0f && !_colDown)
					{
						_currentVerticalSpeed = 0f;
					}
					Vector3 vector5 = transform.position - collider2D.transform.position;
					transform.position += vector5.normalized * vector.magnitude;
				}
				break;
			}
			position2 = vector3;
		}
	}

	public void IAKAPKJFOJJ()
	{
		FJCKNDEFDKB();
		Invoke("ADINMPJLIGI", 0.5f);
		Invoke("GPIJEPMACPH", 0.75f);
		if (Singleton<JIMGANIOJPP>.Instance.EBAJGOJHMNB(out var MJKKFAGFKPA, out var BDHLAMIINID))
		{
			transform.position = MJKKFAGFKPA;
			MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.isReverse = BDHLAMIINID;
			if (BDHLAMIINID)
			{
				animation_Event.OHNHKHPEPGO();
			}
			else
			{
				animation_Event.NDEBJLEGBBB();
			}
		}
		CFLNOOADALO();
		PCLONPDDKEH();
		Singleton<MessageSystemEx>.Instance.SendMessage(GMFEMMMMMKG.hocoldQuickFade, null, null);
		OKDLCBLFDEB.enabled = true;
		JMABNEGFAOL.CAGNCOKLOIN();
		Invoke("OFGBNBDECBN", 0.5f);
		if (NOAPEJLFFPH != null)
		{
			NOAPEJLFFPH.FLKHFKCODLD();
		}
	}

	public void IJOMGJCNKMK(bool LDIKKALICGJ)
	{
		if (Boss == null)
		{
			return;
		}
		if (Boss.GetComponent<HocoldBoss_1>() != null)
		{
			Boss.GetComponent<HocoldBoss_1>().minX = Boss_min;
			Boss.GetComponent<HocoldBoss_1>().maxX = Boss_max;
			if (LDIKKALICGJ)
			{
				Singleton<BIBCPMMNDLB>.Instance.AMKNLFKIFDO("bossapproach");
			}
		}
		if (Boss.GetComponent<HocoldBoss_2>() != null)
		{
			Boss.GetComponent<HocoldBoss_2>().minX = Boss_min;
			Boss.GetComponent<HocoldBoss_2>().maxX = Boss_max;
			if (LDIKKALICGJ)
			{
				Singleton<BIBCPMMNDLB>.Instance.AMKNLFKIFDO("bossapproach");
			}
		}
	}

	private void PCELEMPDEKD()
	{
		CPPKHIDOCIP();
		CFLNOOADALO();
		JKOCEBEHFHH = false;
		OHMEJACBLNF = false;
		bool flag = EFNGMGLJMEB(PHBOFIFBGBK);
		bool flag2 = EFNGMGLJMEB(HECKJJDEIJD);
		if ((!MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.isReverse & flag) || (MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.isReverse & flag2))
		{
			CanReverse = true;
			dashCount = dashMaxCount;
			OCFKCFFKDCK = 1f;
		}
		if (!MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.isReverse)
		{
			if (_colDown && !flag)
			{
				MLOHNFBEKPF = Time.time;
			}
			else if (!_colDown & flag)
			{
				_coyoteUsable = true;
				JKOCEBEHFHH = true;
				FCOCCFLFMJE = false;
			}
		}
		else if (_colUp && !flag2)
		{
			MLOHNFBEKPF = Time.time;
		}
		else if (!_colUp & flag2)
		{
			_coyoteUsable = true;
			JKOCEBEHFHH = true;
			FCOCCFLFMJE = false;
		}
		MPCMAMMGEDH(ref _colObstacle, _groundLayer, string.Empty);
		_colDown = _colObstacle.KOBMOFCIPGB(JBGHDJKOPEN.down);
		_colUp = _colObstacle.KOBMOFCIPGB(JBGHDJKOPEN.up);
		_colLeft = _colObstacle.KOBMOFCIPGB(JBGHDJKOPEN.left);
		_colRight = _colObstacle.KOBMOFCIPGB(JBGHDJKOPEN.right);
		MPCMAMMGEDH(ref _colIce, _groundLayer, typeof(Env_Ice), CBAEALJCBEO);
		_colDown_Ice = _colIce.KOBMOFCIPGB(JBGHDJKOPEN.down);
		_colLeft_Ice = _colIce.KOBMOFCIPGB(JBGHDJKOPEN.left);
		_colRight_Ice = _colIce.KOBMOFCIPGB(JBGHDJKOPEN.right);
		_colUP_Ice = _colIce.KOBMOFCIPGB(JBGHDJKOPEN.up);
		FHHBEIFGPFP(_colUP_Ice, _colDown_Ice, _colLeft_Ice, _colRight_Ice);
	}

	public void ICNEAHCIBDP(bool OKLAGMDNAGO = false)
	{
		if (!isDead)
		{
			isDead = true;
			Singleton<BIBCPMMNDLB>.Instance.AMKNLFKIFDO("dead");
			Singleton<PDKHHKAIFPJ>.Instance.PCBFDHPABKD();
			Singleton<MessageSystemEx>.Instance.SendMessage(GMFEMMMMMKG.hocoldForceRelease, null, null);
			impulseSourceXY.GenerateImpulse();
			NICBJGBJLKH.SetActive(value: false);
			OKMJHNFOGEN.SetActive(value: false);
			StartCoroutine(KPMNJDCGJBP());
		}
	}

	public void BNMIMODLHDJ()
	{
		if (!DHHIDLABOGO)
		{
			SpriteRenderer[] componentsInChildren = GetComponentsInChildren<SpriteRenderer>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].enabled = false;
			}
			isPaused = true;
			DHHIDLABOGO = true;
		}
	}

	public void HKJEDEALACE()
	{
		FJCKNDEFDKB();
		isDead = false;
		isDeathAnimFinish = false;
	}

	public void EAJFDAHHBBH()
	{
		NFIECBMFHEL();
		HKJEDEALACE();
	}

	public void NFIECBMFHEL()
	{
		transform.position = rebirth.position;
		isDeathAnimFinish = true;
	}

	private bool IGJCEDOJAKC(DKIMGHEHPFM FMDDONDECMJ, LayerMask MOOIAKONNFG, Type FGHOGOPGPKH, GameObject PJIBLJBPEAO = null)
	{
		GGMMJHEEDGL CS_0024_003C_003E8__locals11 = new GGMMJHEEDGL();
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		CS_0024_003C_003E8__locals11.range = FMDDONDECMJ;
		CS_0024_003C_003E8__locals11.layer = MOOIAKONNFG;
		CS_0024_003C_003E8__locals11.T = FGHOGOPGPKH;
		CS_0024_003C_003E8__locals11.go = PJIBLJBPEAO;
		return GGLGFDIHMAF(CS_0024_003C_003E8__locals11.range).Any((Vector2 point) => CS_0024_003C_003E8__locals11._003C_003E4__this.CDBLHHBNMEE(point, CS_0024_003C_003E8__locals11.range, CS_0024_003C_003E8__locals11.layer, CS_0024_003C_003E8__locals11.T, CS_0024_003C_003E8__locals11.go));
	}

	private bool CDBLHHBNMEE(Vector2 PLBJLNMMDCI, DKIMGHEHPFM FMDDONDECMJ, LayerMask MOOIAKONNFG, Type FGHOGOPGPKH, GameObject HBMKJKBJPKD)
	{
		RaycastHit2D raycastHit2D;
		if ((bool)(raycastHit2D = Physics2D.Raycast(PLBJLNMMDCI, FMDDONDECMJ.JBAADMBMJJE, _detectionRayLength, MOOIAKONNFG)))
		{
			if (raycastHit2D.collider != null)
			{
				if (raycastHit2D.collider.gameObject.GetComponent(FGHOGOPGPKH) != null)
				{
					CBAEALJCBEO = raycastHit2D.collider.gameObject;
					return true;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	private void MPCMAMMGEDH(ref CollisionInfo CBJNHMPKKCN, LayerMask MOOIAKONNFG, Type FGHOGOPGPKH, GameObject PJIBLJBPEAO = null)
	{
		CBJNHMPKKCN.left = IGJCEDOJAKC(NFKKIAEDDIJ, MOOIAKONNFG, FGHOGOPGPKH, PJIBLJBPEAO);
		CBJNHMPKKCN.right = IGJCEDOJAKC(EGDMHDPHBNA, MOOIAKONNFG, FGHOGOPGPKH, PJIBLJBPEAO);
		CBJNHMPKKCN.up = IGJCEDOJAKC(HECKJJDEIJD, MOOIAKONNFG, FGHOGOPGPKH, PJIBLJBPEAO);
		CBJNHMPKKCN.down = IGJCEDOJAKC(PHBOFIFBGBK, MOOIAKONNFG, FGHOGOPGPKH, PJIBLJBPEAO);
	}

	[CompilerGenerated]
	private void JBCFNFKEKGF()
	{
		GBHHJDCNCLH.DisableKeyword("FADE_ON");
	}

	private void LNNOJBKAPLE()
	{
		if (!is_Enchant)
		{
			if (enchant_Value != 0f)
			{
				enchant_Time += Time.deltaTime;
				if (enchant_Time >= enchant_Time_Stay)
				{
					enchant_Value = 0f;
					enchant_Time = 0f;
					Singleton<MessageSystemEx>.Instance.SendMessage(GMFEMMMMMKG.hocoldQuickFade, null, null);
				}
			}
		}
		else
		{
			enchant_Time = 0f;
		}
		if (enchant_Value >= (float)enchant_limit || enchant_Value <= (float)(-enchant_limit))
		{
			ICNEAHCIBDP();
		}
		enchant_hot = ((enchant_Value >= (float)enchant_charcter_effect_value) ? true : false);
		enchant_cold = ((enchant_Value <= (float)(-enchant_charcter_effect_value)) ? true : false);
		if (enchant_hot)
		{
			GBHHJDCNCLH.EnableKeyword("OUTBASE_ON");
			GBHHJDCNCLH.DisableKeyword("ALPHAOUTLINE_ON");
		}
		else if (enchant_cold)
		{
			GBHHJDCNCLH.EnableKeyword("ALPHAOUTLINE_ON");
			GBHHJDCNCLH.DisableKeyword("OUTBASE_ON");
		}
		else
		{
			GBHHJDCNCLH.DisableKeyword("ALPHAOUTLINE_ON");
			GBHHJDCNCLH.DisableKeyword("OUTBASE_ON");
		}
		if (!isDead)
		{
			NICBJGBJLKH.SetActive(enchant_cold);
			OKMJHNFOGEN.SetActive(enchant_hot);
		}
	}

	private void IEFIDPMDICK()
	{
		if (!MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.isReverse)
		{
			if (!_colDown)
			{
				_apexPoint = Mathf.InverseLerp(_jumpApexThreshold, 0f, Mathf.Abs(HKFIPCBELCF.y));
				GGACPJFEOBM = Mathf.Lerp(_minFallSpeed, _maxFallSpeed, _apexPoint);
			}
			else
			{
				_apexPoint = 0f;
			}
		}
		else if (!_colUp)
		{
			_apexPoint = Mathf.InverseLerp(_jumpApexThreshold, 0f, Mathf.Abs(HKFIPCBELCF.y));
			GGACPJFEOBM = Mathf.Lerp(_minFallSpeed, _maxFallSpeed, _apexPoint);
		}
		else
		{
			_apexPoint = 0f;
		}
	}

	public void PEFBAJGGJCJ()
	{
		StartCoroutine(ILKEBPMGNGP());
	}

	[IteratorStateMachine(typeof(IIJHJBHBLHJ))]
	public IEnumerator KPMNJDCGJBP()
	{
		//yield-return decompiler failed: Could not find currentField
		return new IIJHJBHBLHJ(0)
		{
			_003C_003E4__this = this
		};
	}

	private void NMDEAGFFKAP(bool PDOJHIHOJKC, bool MKFBKAAKLNP, bool MDANKFBCFDK, bool KOKKONFAHHP)
	{
		if (PDOJHIHOJKC | MKFBKAAKLNP | MDANKFBCFDK | KOKKONFAHHP)
		{
			transform.parent = MovingGround.transform;
		}
		else
		{
			transform.parent = MJKGBIBNEHC;
		}
	}

	private void OnDrawGizmos()
	{
		Gizmos.color = Color.yellow;
		Gizmos.DrawWireCube(transform.position + _characterBounds.center, _characterBounds.size);
		if (!Application.isPlaying)
		{
			CPPKHIDOCIP();
			Gizmos.color = Color.blue;
			foreach (DKIMGHEHPFM item in new List<DKIMGHEHPFM> { HECKJJDEIJD, EGDMHDPHBNA, PHBOFIFBGBK, NFKKIAEDDIJ })
			{
				foreach (Vector2 item2 in GGLGFDIHMAF(item))
				{
					Gizmos.DrawRay(item2, item.JBAADMBMJJE * _detectionRayLength);
				}
			}
		}
		if (Application.isPlaying)
		{
			Gizmos.color = Color.red;
			Vector3 vector = new Vector3(_currentHorizontalSpeed, _currentVerticalSpeed) * Time.deltaTime;
			Gizmos.DrawWireCube(transform.position + vector, _characterBounds.size);
		}
	}

	private void LMCDCHPMPGE()
	{
		MFNIMLPMJMJ = Singleton<PDKHHKAIFPJ>.Instance.MKKBGFEOMCK();
		if (MFNIMLPMJMJ.MGANMPKPBDP)
		{
			_lastJumpPressed = Time.time;
		}
	}

	private void Start()
	{
		IAKAPKJFOJJ();
	}

	private void Update()
	{
		if (APIGPEMABDD && !isPaused)
		{
			if (isDead)
			{
				Singleton<PDKHHKAIFPJ>.Instance.PCBFDHPABKD();
				return;
			}
			HKFIPCBELCF = (transform.position - KCHHIPIJCKM) / Time.deltaTime;
			KCHHIPIJCKM = transform.position;
			LMCDCHPMPGE();
			PCELEMPDEKD();
			CJCLNPFNGLI();
			LNCEMJLKDPN();
			DNNPFLPPFPM();
			IEFIDPMDICK();
			DJONKLOIGPD();
			HBJNDJMDLIM();
			PFLAILEGOKN();
			LNNOJBKAPLE();
		}
	}

	private void MPCMAMMGEDH(ref CollisionInfo CBJNHMPKKCN, LayerMask MOOIAKONNFG, string IHLLGHIPPHM, GameObject PJIBLJBPEAO = null)
	{
		CBJNHMPKKCN.left = IGJCEDOJAKC(NFKKIAEDDIJ, MOOIAKONNFG, IHLLGHIPPHM, PJIBLJBPEAO);
		CBJNHMPKKCN.right = IGJCEDOJAKC(EGDMHDPHBNA, MOOIAKONNFG, IHLLGHIPPHM, PJIBLJBPEAO);
		CBJNHMPKKCN.up = IGJCEDOJAKC(HECKJJDEIJD, MOOIAKONNFG, IHLLGHIPPHM, PJIBLJBPEAO);
		CBJNHMPKKCN.down = IGJCEDOJAKC(PHBOFIFBGBK, MOOIAKONNFG, IHLLGHIPPHM, PJIBLJBPEAO);
	}

	private void PPJCJACBIIF(bool PDOJHIHOJKC, bool MKFBKAAKLNP, bool MDANKFBCFDK, bool KOKKONFAHHP)
	{
		if ((PDOJHIHOJKC && _colDown) || (MKFBKAAKLNP && _colUp))
		{
			ICNEAHCIBDP();
		}
	}

	private bool CDBLHHBNMEE(Vector2 PLBJLNMMDCI, DKIMGHEHPFM FMDDONDECMJ, LayerMask MOOIAKONNFG, string IHLLGHIPPHM, GameObject HBMKJKBJPKD)
	{
		RaycastHit2D raycastHit2D;
		if (MFOJJCADFLK.FNGCCMMKDEK(IHLLGHIPPHM))
		{
			if ((bool)(raycastHit2D = Physics2D.Raycast(PLBJLNMMDCI, FMDDONDECMJ.JBAADMBMJJE, _detectionRayLength, MOOIAKONNFG)))
			{
				if (raycastHit2D.collider != null && HBMKJKBJPKD != null)
				{
					HBMKJKBJPKD = raycastHit2D.collider.gameObject;
				}
				return true;
			}
			return false;
		}
		if ((bool)(raycastHit2D = Physics2D.Raycast(PLBJLNMMDCI, FMDDONDECMJ.JBAADMBMJJE, _detectionRayLength, MOOIAKONNFG)))
		{
			if (raycastHit2D.collider != null)
			{
				if (raycastHit2D.collider.gameObject.CompareTag(IHLLGHIPPHM))
				{
					HBMKJKBJPKD = raycastHit2D.collider.gameObject;
					return true;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	private void Awake()
	{
		FPFBLNPBBPA = GetComponentInChildren<PlayerAnimator>();
		NOAPEJLFFPH = GetComponentInChildren<DashWave>();
		JMABNEGFAOL = GetComponentInChildren<DeathCircle>();
		MJKGBIBNEHC = transform.parent;
		OKDLCBLFDEB = GetComponentInChildren<TrailRenderer>();
		OKDLCBLFDEB.enabled = false;
		GBHHJDCNCLH = Sp.material;
		NICBJGBJLKH = transform.Find("Visual/Particles/MN_IceRobot").gameObject;
		OKMJHNFOGEN = transform.Find("Visual/Particles/MN_FireRobot").gameObject;
		gainReverse = true;
	}

	[CompilerGenerated]
	private bool EFNGMGLJMEB(DKIMGHEHPFM FMDDONDECMJ)
	{
		HHDNPHMHKGN CS_0024_003C_003E8__locals6 = new HHDNPHMHKGN();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.range = FMDDONDECMJ;
		return GGLGFDIHMAF(CS_0024_003C_003E8__locals6.range).Any((Vector2 point) => Physics2D.Raycast(point, CS_0024_003C_003E8__locals6.range.JBAADMBMJJE, CS_0024_003C_003E8__locals6._003C_003E4__this._detectionRayLength, CS_0024_003C_003E8__locals6._003C_003E4__this._groundLayer));
	}

	public void ADINMPJLIGI()
	{
		GBHHJDCNCLH.EnableKeyword("FADE_ON");
		GBHHJDCNCLH.SetFloat("_FadeAmount", 1f);
		TweenerCore<float, float, FloatOptions> tweenerCore = DOTween.To(() =>
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xF3*/;
		}, (float MDLJCPCEJCM) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xF8*/;
		}, 0f, 1f);
		tweenerCore.onComplete = (TweenCallback)Delegate.Combine(tweenerCore.onComplete, (TweenCallback)(() =>
		{
			GBHHJDCNCLH.DisableKeyword("FADE_ON");
		}));
	}

	public void FJCKNDEFDKB()
	{
		if (DHHIDLABOGO)
		{
			SpriteRenderer[] componentsInChildren = GetComponentsInChildren<SpriteRenderer>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].enabled = true;
			}
			isPaused = false;
			DHHIDLABOGO = false;
		}
	}

	private void DNNPFLPPFPM()
	{
		if ((MFNIMLPMJMJ.MGHPALGAPKG && CanReverse && !isDashing) || (MOGDCJCAIHI && CanReverse))
		{
			if (FCOCCFLFMJE)
			{
				FCOCCFLFMJE = false;
			}
			OCFKCFFKDCK = Re_HoSpeed;
			MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.isReverse = !MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.isReverse;
			CanReverse = false;
			HAFDBGFHFHF = true;
			MOGDCJCAIHI = false;
			if (MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.isReverse)
			{
				animation_Event.OHNHKHPEPGO();
			}
			else
			{
				animation_Event.NDEBJLEGBBB();
			}
		}
		else
		{
			HAFDBGFHFHF = false;
		}
		if (HAFDBGFHFHF)
		{
			Singleton<BIBCPMMNDLB>.Instance.AMKNLFKIFDO("reverse");
		}
	}

	public void NBNHFNGIMAF()
	{
		if (!isDeathAnimFinish)
		{
			NFIECBMFHEL();
		}
		else
		{
			HKJEDEALACE();
		}
	}

	private void CFLNOOADALO()
	{
		Bounds bounds = new Bounds(transform.position, _characterBounds.size);
		HFOPFBKKOFI = new Vector3(bounds.min.x, bounds.max.y, 0f);
		ENDCAJMJALL = new Vector3(bounds.min.x, bounds.min.y, 0f);
		INEFCDHNNDM = new Vector3(bounds.max.x, bounds.max.y, 0f);
		IACCDMHFGNC = new Vector3(bounds.max.x, bounds.min.y, 0f);
	}

	[CompilerGenerated]
	private void APDDFCDMJMD()
	{
		BNMIMODLHDJ();
	}

	private void CPPKHIDOCIP()
	{
		Bounds bounds = new Bounds(transform.position, _characterBounds.size);
		PHBOFIFBGBK = new DKIMGHEHPFM(bounds.min.x + _rayBuffer, bounds.min.y, bounds.max.x - _rayBuffer, bounds.min.y, Vector2.down);
		HECKJJDEIJD = new DKIMGHEHPFM(bounds.min.x + _rayBuffer, bounds.max.y, bounds.max.x - _rayBuffer, bounds.max.y, Vector2.up);
		NFKKIAEDDIJ = new DKIMGHEHPFM(bounds.min.x, bounds.min.y + _rayBuffer, bounds.min.x, bounds.max.y - _rayBuffer, Vector2.left);
		EGDMHDPHBNA = new DKIMGHEHPFM(bounds.max.x, bounds.min.y + _rayBuffer, bounds.max.x, bounds.max.y - _rayBuffer, Vector2.right);
	}

	private void FHHBEIFGPFP(bool PDOJHIHOJKC, bool MKFBKAAKLNP, bool MDANKFBCFDK, bool KOKKONFAHHP)
	{
		if (!enchant_hot || !isDashing)
		{
			return;
		}
		if (PDOJHIHOJKC)
		{
			if (ABOAAEPFECJ > 0f)
			{
				LLNEHBGHFIF();
			}
		}
		else if (MKFBKAAKLNP)
		{
			if (ABOAAEPFECJ < 0f)
			{
				LLNEHBGHFIF();
			}
		}
		else if (MDANKFBCFDK)
		{
			if (FDKOLDHNKIE < 0f)
			{
				LLNEHBGHFIF();
			}
		}
		else if (KOKKONFAHHP && FDKOLDHNKIE > 0f)
		{
			LLNEHBGHFIF();
		}
	}

	private void LNCEMJLKDPN()
	{
		if (MFNIMLPMJMJ.BDFDDDMNJBL != 0f)
		{
			if (IPBMHMFKJDA)
			{
				_currentHorizontalSpeed += MFNIMLPMJMJ.BDFDDDMNJBL * _acceleration * Time.deltaTime;
				_currentHorizontalSpeed = Mathf.Clamp(_currentHorizontalSpeed, (0f - _moveClamp) * OCFKCFFKDCK, _moveClamp * OCFKCFFKDCK);
			}
			if (isSound)
			{
				if ((_colDown && !MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.isReverse) || (_colUp && MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.isReverse))
				{
					Singleton<BIBCPMMNDLB>.Instance.AMKNLFKIFDO("player_walk_loop");
				}
				else
				{
					Singleton<BIBCPMMNDLB>.Instance.MADMEJOPFPF("player_walk_loop");
				}
			}
		}
		else if (!isDashing)
		{
			_currentHorizontalSpeed = Mathf.MoveTowards(_currentHorizontalSpeed, 0f, _deAcceleration * Time.deltaTime);
		}
		if ((_currentHorizontalSpeed > 0f && _colRight) || (_currentHorizontalSpeed < 0f && _colLeft))
		{
			_currentHorizontalSpeed = 0f;
		}
	}

	private void HBJNDJMDLIM()
	{
		if (!MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.isReverse)
		{
			if ((MFNIMLPMJMJ.MGANMPKPBDP && ABLCLDDEMAP) || NNDPPNJGJCL)
			{
				_currentVerticalSpeed = _jumpHeight;
				_endedJumpEarly = false;
				_coyoteUsable = false;
				MLOHNFBEKPF = float.MinValue;
				BDKLFDGMKDJ = true;
			}
			else
			{
				BDKLFDGMKDJ = false;
			}
			if (!_colDown && MFNIMLPMJMJ.KHALGKCIKBD && !_endedJumpEarly && HKFIPCBELCF.y > 0f)
			{
				_endedJumpEarly = true;
			}
			if (_colUp && _currentVerticalSpeed > 0f)
			{
				_currentVerticalSpeed = 0f;
			}
		}
		else
		{
			if ((MFNIMLPMJMJ.MGANMPKPBDP && DJAKCCCFHAI) || NKAPMFNMKDH)
			{
				_currentVerticalSpeed = _jumpHeight * -1f;
				_endedJumpEarly = false;
				_coyoteUsable = false;
				MLOHNFBEKPF = float.MinValue;
				BDKLFDGMKDJ = true;
			}
			else
			{
				BDKLFDGMKDJ = false;
			}
			if (!_colUp && MFNIMLPMJMJ.KHALGKCIKBD && !_endedJumpEarly && HKFIPCBELCF.y < 0f)
			{
				_endedJumpEarly = true;
			}
			if (_colDown && _currentVerticalSpeed < 0f)
			{
				_currentVerticalSpeed = 0f;
			}
		}
		if (BDKLFDGMKDJ)
		{
			Singleton<BIBCPMMNDLB>.Instance.AMKNLFKIFDO("jump");
		}
	}

	private void FEFMIFPCOJG(bool PDOJHIHOJKC, bool MKFBKAAKLNP, bool MDANKFBCFDK, bool KOKKONFAHHP)
	{
		if (PDOJHIHOJKC | MKFBKAAKLNP | MDANKFBCFDK | KOKKONFAHHP)
		{
			Cake.GetComponent<Env_Cake>().isOn = true;
		}
	}

	[CompilerGenerated]
	private float NOOBBEOEILP()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF3*/;
	}

	private float BBPMBHGJOCO(float MDLJCPCEJCM, float JNMGEKPDOCF)
	{
		if (MDLJCPCEJCM != 0f)
		{
			return 0.5f + JNMGEKPDOCF * -0.25f;
		}
		if (JNMGEKPDOCF > 0f)
		{
			return 0f;
		}
		return 1f;
	}

	public bool MNMLEFDFBNM()
	{
		if (!MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.isReverse)
		{
			if (!ABLCLDDEMAP)
			{
				return _colDown;
			}
			return true;
		}
		if (!DJAKCCCFHAI)
		{
			return _colUp;
		}
		return true;
	}

	public void FKBEHNIDJED()
	{
	}

	private void LLNEHBGHFIF()
	{
		CBAEALJCBEO.GetComponent<Env_Ice>().LFLBPGBIHEP();
	}

	private IEnumerable<Vector2> GGLGFDIHMAF(DKIMGHEHPFM FMDDONDECMJ)
	{
		for (int i = 0; i < _detectorCount; i++)
		{
			float t = (float)i / (float)(_detectorCount - 1);
			yield return Vector2.Lerp(FMDDONDECMJ.GKAJGGPDEPI, FMDDONDECMJ.CIHOBLAFLGL, t);
		}
	}

	[CompilerGenerated]
	private void EKMBNGPKKNK(float MDLJCPCEJCM)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF8*/;
	}

	[IteratorStateMachine(typeof(HPEMFNGNGIO))]
	public IEnumerator MCGOEDEIPNM()
	{
		//yield-return decompiler failed: Could not find currentField
		return new HPEMFNGNGIO(0)
		{
			_003C_003E4__this = this
		};
	}

	private void INPBOALHPGI(bool PDOJHIHOJKC, bool MKFBKAAKLNP, bool MDANKFBCFDK, bool KOKKONFAHHP)
	{
		if (PDOJHIHOJKC | MKFBKAAKLNP | MDANKFBCFDK | KOKKONFAHHP)
		{
			ICNEAHCIBDP();
		}
	}

	[CompilerGenerated]
	private float ALKPCCELKPC()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF3*/;
	}

	private bool IGJCEDOJAKC(DKIMGHEHPFM FMDDONDECMJ, LayerMask MOOIAKONNFG, string IHLLGHIPPHM, GameObject PJIBLJBPEAO = null)
	{
		OFLEIMLOGBM CS_0024_003C_003E8__locals11 = new OFLEIMLOGBM();
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		CS_0024_003C_003E8__locals11.range = FMDDONDECMJ;
		CS_0024_003C_003E8__locals11.layer = MOOIAKONNFG;
		CS_0024_003C_003E8__locals11.colliderTag = IHLLGHIPPHM;
		CS_0024_003C_003E8__locals11.go = PJIBLJBPEAO;
		return GGLGFDIHMAF(CS_0024_003C_003E8__locals11.range).Any((Vector2 point) => CS_0024_003C_003E8__locals11._003C_003E4__this.CDBLHHBNMEE(point, CS_0024_003C_003E8__locals11.range, CS_0024_003C_003E8__locals11.layer, CS_0024_003C_003E8__locals11.colliderTag, CS_0024_003C_003E8__locals11.go));
	}

	private Vector2Int EBGIDPDEJLK()
	{
		int x = 0;
		int y = 0;
		if (MFNIMLPMJMJ.BDFDDDMNJBL != 0f && Mathf.Abs(MFNIMLPMJMJ.BDFDDDMNJBL) > thresHold)
		{
			x = ((MFNIMLPMJMJ.BDFDDDMNJBL > 0f) ? 1 : (-1));
		}
		if (MFNIMLPMJMJ.BOMFNOBHNJA != 0f && Mathf.Abs(MFNIMLPMJMJ.BOMFNOBHNJA) > thresHold)
		{
			y = ((MFNIMLPMJMJ.BOMFNOBHNJA > 0f) ? 1 : (-1));
		}
		if (Mathf.Abs(MFNIMLPMJMJ.BDFDDDMNJBL * dashAngle) > Mathf.Abs(MFNIMLPMJMJ.BOMFNOBHNJA))
		{
			y = 0;
		}
		if (Mathf.Abs(MFNIMLPMJMJ.BOMFNOBHNJA * dashAngle) > Mathf.Abs(MFNIMLPMJMJ.BDFDDDMNJBL))
		{
			x = 0;
		}
		return new Vector2Int(x, y);
	}

	public bool ECFPPLGJPHD()
	{
		if (!CanReverse || isDashing)
		{
			if (MOGDCJCAIHI)
			{
				return CanReverse;
			}
			return false;
		}
		return true;
	}

	private void CJCLNPFNGLI()
	{
		if (isDashing)
		{
			endTimer += Time.deltaTime;
			JKOCEBEHFHH = true;
		}
		if (endTimer > 0.1f && MFNIMLPMJMJ.MGHPALGAPKG)
		{
			MOGDCJCAIHI = true;
		}
		if (endTimer > duration_1 - duration_2)
		{
			endTimer_2 += Time.deltaTime;
			IPBMHMFKJDA = true;
			_currentHorizontalSpeed -= JLHLAHPPCFE * FDKOLDHNKIE * Time.deltaTime;
			_currentVerticalSpeed -= JLHLAHPPCFE * ABOAAEPFECJ * Time.deltaTime;
		}
		if (endTimer >= duration_1 && isDashing)
		{
			isAdvancedEnd = false;
			_currentHorizontalSpeed = 0f;
			_currentVerticalSpeed = 0f;
			isDashing = false;
			PKIHBGJAECH = false;
			FCOCCFLFMJE = false;
			endTimer = 0f;
			if (MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.isReverse)
			{
				animation_Event.OHNHKHPEPGO();
			}
			else
			{
				animation_Event.NDEBJLEGBBB();
			}
		}
		if (!MFNIMLPMJMJ.IJJLPDILNMB || dashCount <= 0f || isDashing)
		{
			NOAPEJLFFPH.OIOBICFOPDB(GINFEKABFFF: false);
			return;
		}
		PKIHBGJAECH = true;
		isDashing = true;
		IPBMHMFKJDA = false;
		dashCount--;
		endTimer = 0f;
		endTimer_2 = 0f;
		isAdvancedEnd = false;
		FDKOLDHNKIE = 0f;
		ABOAAEPFECJ = 0f;
		JLHLAHPPCFE = dashSpeed;
		Vector2 vector = EBGIDPDEJLK();
		if (vector.Equals(Vector2Int.zero))
		{
			vector = Vector2Int.right * (int)FPFBLNPBBPA.transform.localScale.x;
		}
		FDKOLDHNKIE = vector.x;
		ABOAAEPFECJ = vector.y;
		Dashdir = BBPMBHGJOCO(FDKOLDHNKIE, ABOAAEPFECJ);
		if (FDKOLDHNKIE != 0f && ABOAAEPFECJ != 0f)
		{
			impulseSourceXY.GenerateImpulse();
		}
		else if (FDKOLDHNKIE != 0f && ABOAAEPFECJ == 0f)
		{
			impulseSourceX.GenerateImpulse();
		}
		else if (FDKOLDHNKIE == 0f && ABOAAEPFECJ != 0f)
		{
			impulseSourceY.GenerateImpulse();
		}
		_currentHorizontalSpeed = JLHLAHPPCFE * vector.x;
		_currentVerticalSpeed = JLHLAHPPCFE * vector.y;
		NOAPEJLFFPH.OIOBICFOPDB(GINFEKABFFF: true);
		Singleton<BIBCPMMNDLB>.Instance.AMKNLFKIFDO("dash");
	}

	public void NEHLBPDOPMF()
	{
		if (!(Boss == null))
		{
			Boss.SetActive(value: false);
		}
	}

	private void DJONKLOIGPD()
	{
		if (!MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.isReverse)
		{
			if (_colDown)
			{
				if (_currentVerticalSpeed < 0f)
				{
					_currentVerticalSpeed = 0f;
				}
				return;
			}
			if (isDashing)
			{
				GGACPJFEOBM = 0f;
			}
			else
			{
				float num = ((_endedJumpEarly && _currentVerticalSpeed > 0f) ? (GGACPJFEOBM * _jumpEndEarlyGravityModifier) : GGACPJFEOBM);
				_currentVerticalSpeed -= num * Time.deltaTime;
				if (_currentVerticalSpeed < 0f && !FCOCCFLFMJE)
				{
					OHMEJACBLNF = true;
					FCOCCFLFMJE = true;
				}
			}
			if (_currentVerticalSpeed < _fallClamp)
			{
				_currentVerticalSpeed = _fallClamp;
			}
			return;
		}
		if (_colUp)
		{
			if (_currentVerticalSpeed > 0f)
			{
				_currentVerticalSpeed = 0f;
			}
			return;
		}
		if (!isDashing)
		{
			float num2 = ((_endedJumpEarly && _currentVerticalSpeed < 0f) ? (GGACPJFEOBM * _jumpEndEarlyGravityModifier) : GGACPJFEOBM);
			_currentVerticalSpeed += num2 * Time.deltaTime;
			if (_currentVerticalSpeed > 0f && !FCOCCFLFMJE && !isDashing)
			{
				OHMEJACBLNF = true;
				FCOCCFLFMJE = true;
			}
		}
		if (_currentVerticalSpeed > _fallClampReverse)
		{
			_currentVerticalSpeed = _fallClampReverse;
		}
	}

	private void PCLONPDDKEH()
	{
		HKFIPCBELCF = Vector3.zero;
		_currentHorizontalSpeed = 0f;
		_currentVerticalSpeed = 0f;
		MFNIMLPMJMJ = default;
		BDKLFDGMKDJ = false;
		HAFDBGFHFHF = false;
		OHMEJACBLNF = false;
		FCOCCFLFMJE = false;
		JKOCEBEHFHH = false;
		isAdvancedEnd = false;
		endTimer_2 = 0f;
		isDashing = false;
		IPBMHMFKJDA = true;
		PKIHBGJAECH = false;
		enchant_Value = 0f;
		enchant_Time = enchant_Time_Stay;
		LNNOJBKAPLE();
	}

	private void OFGBNBDECBN()
	{
		StartCoroutine(JMABNEGFAOL.OFGBNBDECBN());
	}

	[CompilerGenerated]
	private void MJOLPPICNNI(float MDLJCPCEJCM)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF8*/;
	}
}
