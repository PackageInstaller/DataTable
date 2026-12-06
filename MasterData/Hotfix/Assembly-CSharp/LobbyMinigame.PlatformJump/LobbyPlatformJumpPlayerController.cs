using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

namespace LobbyMinigame.PlatformJump;

public class LobbyPlatformJumpPlayerController : MonoBehaviour
{
	public enum AAIHMMKFLOF
	{
		None,
		fog
	}

	public struct KPOEHEFFNOC
	{
		public bool PDOJHIHOJKC;

		public bool MKFBKAAKLNP;

		public bool MDANKFBCFDK;

		public bool KOKKONFAHHP;

		public bool KOBMOFCIPGB(KNCGLPONDOB ACCPPFCJFKG)
		{
			return ACCPPFCJFKG switch
			{
				KNCGLPONDOB.down => MKFBKAAKLNP, 
				KNCGLPONDOB.left => MDANKFBCFDK, 
				KNCGLPONDOB.up => PDOJHIHOJKC, 
				KNCGLPONDOB.right => KOKKONFAHHP, 
				_ => false, 
			};
		}
	}

	public enum KNCGLPONDOB
	{
		left = 1,
		right,
		up,
		down
	}

	public struct OJOHPHDOOLJ(float FDNNDMIBFEN, float GEMFDICKGIG, float ENDCMANJNKK, float IFOLFMMCCKO, Vector2 ACCPPFCJFKG)
	{
		public readonly Vector2 GKAJGGPDEPI = new Vector2(FDNNDMIBFEN, GEMFDICKGIG);

		public readonly Vector2 CIHOBLAFLGL = new Vector2(ENDCMANJNKK, IFOLFMMCCKO);

		public readonly Vector2 JBAADMBMJJE = ACCPPFCJFKG;
	}

	[CompilerGenerated]
	private sealed class CEFGIJCCEEF : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public LobbyPlatformJumpPlayerController _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 0;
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
				_ = 0;
				return (object)/*OpCode not supported: Nop*/;
			}
		}

		[DebuggerHidden]
		public CEFGIJCCEEF(int _003C_003E1__state)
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
			LobbyPlatformJumpPlayerController lobbyPlatformJumpPlayerController = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				lobbyPlatformJumpPlayerController.BEEHHKGOOJO();
				_003C_003E2__current = new WaitForSeconds(0.5f);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				lobbyPlatformJumpPlayerController.PIMCOGPELFE();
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
	private sealed class EAMJHILGOGL : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public bool isStart;

		public LobbyPlatformJumpPlayerController _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 3;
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
				_ = 3;
				return (object)/*OpCode not supported: Nop*/;
			}
		}

		[DebuggerHidden]
		public EAMJHILGOGL(int _003C_003E1__state)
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
			LobbyPlatformJumpPlayerController lobbyPlatformJumpPlayerController = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				if (isStart)
				{
					lobbyPlatformJumpPlayerController.effectFogShow.KJKHOEOBEPE(JLDANEKNAAH: true);
					_003C_003E2__current = new WaitForSeconds(1f);
					_003C_003E1__state = 1;
					return true;
				}
				if (lobbyPlatformJumpPlayerController.effectFogLoopCam.activeSelf)
				{
					lobbyPlatformJumpPlayerController.effectFogLoopCam.KJKHOEOBEPE(JLDANEKNAAH: false);
					lobbyPlatformJumpPlayerController.effectFogOver.KJKHOEOBEPE(JLDANEKNAAH: true);
					_003C_003E2__current = new WaitForSeconds(1f);
					_003C_003E1__state = 2;
					return true;
				}
				lobbyPlatformJumpPlayerController.effectFogShow.KJKHOEOBEPE(JLDANEKNAAH: false);
				lobbyPlatformJumpPlayerController.effectFogLoopCam.KJKHOEOBEPE(JLDANEKNAAH: false);
				lobbyPlatformJumpPlayerController.effectFogOver.KJKHOEOBEPE(JLDANEKNAAH: false);
				break;
			case 1:
				_003C_003E1__state = -1;
				lobbyPlatformJumpPlayerController.effectFogShow.KJKHOEOBEPE(JLDANEKNAAH: false);
				lobbyPlatformJumpPlayerController.effectFogLoopCam.KJKHOEOBEPE(JLDANEKNAAH: true);
				break;
			case 2:
				_003C_003E1__state = -1;
				lobbyPlatformJumpPlayerController.effectFogShow.KJKHOEOBEPE(JLDANEKNAAH: false);
				lobbyPlatformJumpPlayerController.effectFogLoopCam.KJKHOEOBEPE(JLDANEKNAAH: false);
				lobbyPlatformJumpPlayerController.effectFogOver.KJKHOEOBEPE(JLDANEKNAAH: false);
				break;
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
	private sealed class LCEAOMJHIHO : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public LobbyPlatformJumpPlayerController _003C_003E4__this;

		public int frame;

		private int _003Ci_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 7;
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
				_ = 7;
				return (object)/*OpCode not supported: Nop*/;
			}
		}

		[DebuggerHidden]
		public LCEAOMJHIHO(int _003C_003E1__state)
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
			LobbyPlatformJumpPlayerController lobbyPlatformJumpPlayerController = _003C_003E4__this;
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
			if (_003Ci_003E5__2 < frame)
			{
				_003C_003E2__current = lobbyPlatformJumpPlayerController.EPDBMNNLAAB;
				_003C_003E1__state = 1;
				return true;
			}
			LobbyPlatformJumpBullet lobbyPlatformJumpBullet = MonoSingleton<LobbyPlatformJumpGenerator>.IMEHFOJFKKB.CPCJGCGJNAI();
			if (lobbyPlatformJumpPlayerController.HGBPOFAFPBN == null)
			{
				if (lobbyPlatformJumpPlayerController.isShootingBulletVector3 && MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.shootBulletVector3 != default(Vector3))
				{
					lobbyPlatformJumpPlayerController.AOBGPNNIGCB(MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.shootBulletVector3);
					if (lobbyPlatformJumpBullet != null)
					{
						lobbyPlatformJumpBullet.ELIOOLBBMAD(MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.shootBulletVector3, lobbyPlatformJumpPlayerController.transform.position, lobbyPlatformJumpPlayerController.NKJBHGGFIDG, lobbyPlatformJumpPlayerController.playerBulletSpeed);
					}
				}
				else
				{
					lobbyPlatformJumpPlayerController.AOBGPNNIGCB(new Vector3(lobbyPlatformJumpPlayerController.transform.position.x, lobbyPlatformJumpPlayerController.transform.position.y + 999f, lobbyPlatformJumpPlayerController.transform.position.z));
					if (lobbyPlatformJumpBullet != null)
					{
						lobbyPlatformJumpBullet.ELIOOLBBMAD(new Vector3(lobbyPlatformJumpPlayerController.transform.position.x, lobbyPlatformJumpPlayerController.transform.position.y + 999f, lobbyPlatformJumpPlayerController.transform.position.z), lobbyPlatformJumpPlayerController.transform.position, lobbyPlatformJumpPlayerController.NKJBHGGFIDG, lobbyPlatformJumpPlayerController.playerBulletSpeed);
					}
				}
			}
			else
			{
				lobbyPlatformJumpPlayerController.AOBGPNNIGCB(lobbyPlatformJumpPlayerController.HGBPOFAFPBN.transform.position);
				lobbyPlatformJumpPlayerController.HGBPOFAFPBN.PHOBANMDEPG(lobbyPlatformJumpPlayerController.NKJBHGGFIDG, FJLFIANPFOD: true);
				lobbyPlatformJumpPlayerController.HGBPOFAFPBN = null;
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
	private sealed class CCDEJOCIGAP
	{
		public LobbyPlatformJumpPlayerController _003C_003E4__this;

		public OJOHPHDOOLJ range;

		public LayerMask layer;

		public GameObject go;

		internal bool OPPGNBGLPOO(Vector2 point)
		{
			return _003C_003E4__this.CDBLHHBNMEE(point, range, layer, go);
		}

		public CCDEJOCIGAP()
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

	[Header("移动")]
	public float moveSpeed;

	public float moveAcc;

	public float moveSpeedMax;

	public float dragMuti = 8f;

	public float dragMinValue = 0.5f;

	[Header("跳跃")]
	public float fallSpeed;

	public float maxFallSpeed;

	public float jumpHeight;

	[Header("火箭跳")]
	public float rocketspeed = 8f;

	public float rocketAcc = 2f;

	[Header("特效")]
	public GameObject effectItem;

	public GameObject effectShield;

	public GameObject effectSpring;

	public GameObject effectRocket;

	public GameObject effectShoes;

	public GameObject effectMagnet;

	public GameObject effectBattery;

	public GameObject effectSensation;

	public GameObject effectBullet;

	public GameObject effectBulletParent;

	[Header("场景特效")]
	public GameObject effectFogShow;

	public GameObject scene;

	private LobbyPlatformJumpWarFogController IMBEPCJKJDH;

	public GameObject effectFogLoopCam;

	public bool _isFogChanged;

	public GameObject effectFogOver;

	public GameObject SpriteGameObject;

	private float EPFPDJHJIKL;

	private float HLAODGMEBPE;

	public bool fallThisFrame;

	public bool jumpThisFrame;

	private bool HKEHMEBJMHI;

	[HideInInspector]
	public bool immuneUntilFall;

	[HideInInspector]
	public bool isRocketing;

	private bool CJJCCLAFCGN;

	private float BFLFBIAAKJN;

	private float JEJIFMLBPHC;

	private float EHBBEBIOEAL;

	private float IHPPOMKDDCI;

	private float LIHKGHGAMAH;

	private float DDHHHGAFCJN;

	private float PAJBDOAGNLG;

	private Vector3 FDNNDMIBFEN = new Vector3(1f, 1f, 1f);

	private Vector3 ENDCMANJNKK = new Vector3(-1f, 1f, 1f);

	private WaitForEndOfFrame EPDBMNNLAAB;

	[Header("子弹速度")]
	public float playerBulletSpeed = 60f;

	private float PONKIHDLKMF;

	private LobbyPlatformJumpEnemy HGBPOFAFPBN;

	[Header("COLLISION")]
	public LayerMask _groundLayer;

	private BoxCollider2D KAKEDDAFKHD;

	[SerializeField]
	private int _detectorCount = 3;

	[SerializeField]
	private float _detectionRayLength = 0.2f;

	private float KPIPPEPLJKC = 0.2f;

	private int NOKKBNOIAJE = 20;

	public bool isGrounded;

	private OJOHPHDOOLJ HECKJJDEIJD;

	private OJOHPHDOOLJ EGDMHDPHBNA;

	private OJOHPHDOOLJ PHBOFIFBGBK;

	private OJOHPHDOOLJ NFKKIAEDDIJ;

	private KPOEHEFFNOC PLLPLNEFGHP;

	private bool NDGDCBBEING;

	private bool DCFALBCGCDK;

	private bool MOCPHDBAFJE;

	private bool HLFAIBEDFAC;

	public int startingLifepoint = 2;

	public int lifeRegen;

	public int attackPoint = 1;

	private float ILPEPNFEDDH;

	[CompilerGenerated]
	private int IGJMMHMIAOL__BackingField;

	private int ACGGKBCLIPB;

	private int MJAIOOFAPNF;

	public bool isMoving;

	public bool isMovingLeft;

	public bool isMovingUp;

	public bool isMovingDown;

	public bool isShootingBullet;

	public bool isShootingBulletVector3;

	public float inputValue;

	private bool GHFKDGGOCPP;

	private uint PGGGFHKMBNO;

	public float PLKCNNOKILD => EPFPDJHJIKL;

	public float AGPEDJHHNDO => HLAODGMEBPE;

	public bool PLICIEIOBBE => HLAODGMEBPE <= 0f;

	public bool NPPCFMBHCJD => immuneUntilFall;

	public bool BLOKFEJNNHO => IHPPOMKDDCI > 0f;

	public bool FBNJIFBAFOK => EHBBEBIOEAL > 0f;

	public uint EJDPDLJHBNN
	{
		get
		{
			if (!Singleton<FLBKGAJOIPH>.Instance.GBBEGEEJPOA("LobbyPlatformJumpAttackBuff"))
			{
				return 0u;
			}
			if (!(Singleton<FLBKGAJOIPH>.Instance.JLDFADONOKJ("LobbyPlatformJumpAttackBuff") is MCAEHEFDFOD mCAEHEFDFOD))
			{
				return 0u;
			}
			return mCAEHEFDFOD.DGJMBBHKNCA;
		}
	}

	public bool LKNPFLPHEMJ
	{
		get
		{
			if (!Singleton<FLBKGAJOIPH>.Instance.GBBEGEEJPOA("LobbyPlatformJumpDispelBuff"))
			{
				return false;
			}
			return true;
		}
	}

	public bool CHCIHPGGIOJ
	{
		get
		{
			if (!Singleton<FLBKGAJOIPH>.Instance.GBBEGEEJPOA("LobbyPlatformJumpMagnetBuff"))
			{
				return false;
			}
			return true;
		}
	}

	public bool MKKJGPJILDD
	{
		get
		{
			if (!Singleton<FLBKGAJOIPH>.Instance.GBBEGEEJPOA("LobbyPlatformJumpSensationBuff"))
			{
				return false;
			}
			return true;
		}
	}

	private float JLGMALMNJBI
	{
		get
		{
			/*Error: stloc 48 (out-of-bounds)*/;
			if (/*Error near IL_0004: Stack underflow*/ != /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0004: Unknown opcode: 0x77*/;
		}
	}

	private float PDJBOBHOFDO
	{
		get
		{
			/*Error: stloc 48 (out-of-bounds)*/;
			if (/*Error near IL_0004: Stack underflow*/ != /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0004: Unknown opcode: 0x77*/;
		}
	}

	private int NKJBHGGFIDG => 1;

	public int JMFBIBHHCGN
	{
		[CompilerGenerated]
		get
		{
			return IGJMMHMIAOL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IGJMMHMIAOL__BackingField = value;
		}
	}

	public int HKGDGJAFDBO => ACGGKBCLIPB;

	public int NCJPKODOGBG => MJAIOOFAPNF;

	private void ILMIIMBEOAF()
	{
		if (!NPPCFMBHCJD)
		{
			MPCMAMMGEDH(ref PLLPLNEFGHP, _groundLayer);
			MOCPHDBAFJE = PLLPLNEFGHP.KOBMOFCIPGB(KNCGLPONDOB.down);
			NDGDCBBEING = PLLPLNEFGHP.KOBMOFCIPGB(KNCGLPONDOB.up);
			HLFAIBEDFAC = PLLPLNEFGHP.KOBMOFCIPGB(KNCGLPONDOB.left);
			DCFALBCGCDK = PLLPLNEFGHP.KOBMOFCIPGB(KNCGLPONDOB.right);
			if (HLFAIBEDFAC && EPFPDJHJIKL < 0f)
			{
				EPFPDJHJIKL = 0.1f;
			}
			if (DCFALBCGCDK && EPFPDJHJIKL > 0f)
			{
				EPFPDJHJIKL = 0.1f;
			}
		}
	}

	internal void IOIHFCAECJB()
	{
		if (effectShield != null)
		{
			effectShield.SetActive(value: false);
		}
	}

	private void CBLLEKOKLPO()
	{
		isShootingBullet = MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.NANOAAGFEDJ();
		isShootingBulletVector3 = MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.DNOGDCPCFNC();
	}

	private void PFLAILEGOKN()
	{
		_ = transform.position;
		Vector3 vector = new Vector3(EPFPDJHJIKL, HLAODGMEBPE);
		Vector3 position = transform.position + vector * Time.fixedDeltaTime;
		transform.position = position;
		if (EPFPDJHJIKL > 0f && transform.position.x > PAJBDOAGNLG)
		{
			transform.position = new Vector3(DDHHHGAFCJN, transform.position.y, transform.position.z);
		}
		if (EPFPDJHJIKL < 0f && transform.position.x < DDHHHGAFCJN)
		{
			transform.position = new Vector3(PAJBDOAGNLG, transform.position.y, transform.position.z);
		}
	}

	[IteratorStateMachine(typeof(LCEAOMJHIHO))]
	private IEnumerator DICOLBPGIPC(int PMPFKPHJBBP)
	{
		//yield-return decompiler failed: Could not find currentField
		return new LCEAOMJHIHO(0)
		{
			_003C_003E4__this = this,
			frame = PMPFKPHJBBP
		};
	}

	public void KDHGKJHDPLI()
	{
		FOKCDDMBEGN();
		CBLLEKOKLPO();
		if (lifeRegen > 0)
		{
			if (ILPEPNFEDDH >= (float)lifeRegen)
			{
				JMFBIBHHCGN++;
				ILPEPNFEDDH = 0f;
			}
			if (JMFBIBHHCGN < startingLifepoint)
			{
				ILPEPNFEDDH += Time.deltaTime;
			}
			else
			{
				ILPEPNFEDDH = 0f;
			}
		}
		if (isRocketing && BFLFBIAAKJN > 0f)
		{
			BFLFBIAAKJN -= Time.deltaTime;
			if (BFLFBIAAKJN <= 0f)
			{
				isRocketing = false;
				CJJCCLAFCGN = true;
				BFLFBIAAKJN = 0f;
				LEDDKCOLKFD();
			}
		}
		if (IHPPOMKDDCI > 0f)
		{
			IHPPOMKDDCI -= Time.deltaTime;
			if (IHPPOMKDDCI <= 0f)
			{
				ACGGKBCLIPB = 0;
			}
			if (ACGGKBCLIPB <= 0)
			{
				IHPPOMKDDCI = 0f;
				IOIHFCAECJB();
			}
		}
		if (EHBBEBIOEAL > 0f)
		{
			EHBBEBIOEAL -= Time.deltaTime;
			if (EHBBEBIOEAL <= 0f)
			{
				JEJIFMLBPHC = 0f;
				ALMOHMMKOHH();
			}
		}
		KKFMGBPCNCL();
		NLEAOAIHMOE();
		FFOJLPABNEP();
		HCGDHAOIGDL();
		Singleton<FLBKGAJOIPH>.Instance.LKOLLIOIEBI();
	}

	internal void BEEHHKGOOJO()
	{
		MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.DKHJHPCBNON("magnet");
		if (effectMagnet != null)
		{
			effectMagnet.SetActive(value: false);
			effectMagnet.SetActive(value: true);
		}
	}

	private bool CDBLHHBNMEE(Vector2 PLBJLNMMDCI, OJOHPHDOOLJ FMDDONDECMJ, LayerMask MOOIAKONNFG, GameObject HBMKJKBJPKD)
	{
		RaycastHit2D raycastHit2D;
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

	public void HEHEHDDODAP(Dictionary<string, FLDAPMKMGAD> IKHPPNJGONP, int NHHAHNCDKLI)
	{
		LobbyPlatformJumpPlayerAnimationEvent component = SpriteGameObject.GetComponent<LobbyPlatformJumpPlayerAnimationEvent>();
		if (NHHAHNCDKLI == 0 && MJAIOOFAPNF != 0)
		{
			component.BMJBCLNKOHL("AntSoldierArmored");
			return;
		}
		switch (NHHAHNCDKLI)
		{
		case 0:
			component.BMJBCLNKOHL("AntSoldier");
			return;
		case 4:
			if (MJAIOOFAPNF != 0)
			{
				component.BMJBCLNKOHL("AntSoldierArmoredBullet");
				return;
			}
			break;
		}
		switch (NHHAHNCDKLI)
		{
		case 4:
			component.BMJBCLNKOHL("AntSoldierBullet");
			return;
		case 8:
			if (MJAIOOFAPNF != 0)
			{
				component.BMJBCLNKOHL("AntSoldierSensorArmored");
				return;
			}
			break;
		}
		switch (NHHAHNCDKLI)
		{
		case 8:
			component.BMJBCLNKOHL("AntSoldierSensor");
			return;
		case 12:
			if (MJAIOOFAPNF != 0)
			{
				component.BMJBCLNKOHL("AntSoldierSensorArmoredBullet");
				return;
			}
			break;
		}
		if (NHHAHNCDKLI == 12)
		{
			component.BMJBCLNKOHL("AntSoldierSensorBullet");
		}
	}

	private void ADBPMJPAKBE()
	{
		if (isRocketing)
		{
			if (HLAODGMEBPE <= 0f)
			{
				HLAODGMEBPE = rocketspeed / 2f;
			}
			if (HLAODGMEBPE <= rocketspeed)
			{
				HLAODGMEBPE += rocketAcc * Time.fixedDeltaTime;
			}
			else
			{
				HLAODGMEBPE = rocketspeed;
			}
		}
	}

	internal void PIMCOGPELFE()
	{
		if (effectMagnet != null)
		{
			effectMagnet.SetActive(value: false);
		}
	}

	public void HBJNDJMDLIM(float PGJPKFFCIDB, bool EMDIPCFAIAG = false)
	{
		if (!isRocketing)
		{
			MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.DKHJHPCBNON("platformJump");
			MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.DKHJHPCBNON("playerJump");
			float num = ((PGJPKFFCIDB > JEJIFMLBPHC) ? PGJPKFFCIDB : JEJIFMLBPHC);
			HLAODGMEBPE = CJMPHBLLDFP(jumpHeight * num);
			jumpThisFrame = true;
		}
	}

	private void Start()
	{
	}

	private bool NDFPDEFOCNE()
	{
		return EJDPDLJHBNN != 0;
	}

	public void GBFAPAPNLGG(int LOKMLJIFKIO)
	{
		if (NPPCFMBHCJD)
		{
			return;
		}
		if (ACGGKBCLIPB == 0 && MJAIOOFAPNF == 0)
		{
			JMFBIBHHCGN -= LOKMLJIFKIO;
		}
		else
		{
			if (LOKMLJIFKIO <= ACGGKBCLIPB)
			{
				ACGGKBCLIPB -= LOKMLJIFKIO;
			}
			else if (LOKMLJIFKIO <= MJAIOOFAPNF)
			{
				MJAIOOFAPNF -= LOKMLJIFKIO;
			}
			else if (LOKMLJIFKIO <= ACGGKBCLIPB + MJAIOOFAPNF)
			{
				ACGGKBCLIPB -= LOKMLJIFKIO;
				MJAIOOFAPNF -= LOKMLJIFKIO - ACGGKBCLIPB;
			}
			else
			{
				JMFBIBHHCGN -= LOKMLJIFKIO - ACGGKBCLIPB - MJAIOOFAPNF;
				ACGGKBCLIPB = 0;
				MJAIOOFAPNF = 0;
			}
			if (MJAIOOFAPNF == 0)
			{
				OHFFGFPMHOF();
			}
		}
		if (JMFBIBHHCGN <= 0)
		{
			MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.FBHKMGDCKKC();
		}
	}

	private void KKFMGBPCNCL()
	{
		PONKIHDLKMF += Time.deltaTime;
		if (NDFPDEFOCNE())
		{
			FDJFOOBGCHL();
			if (PONKIHDLKMF >= JLGMALMNJBI && (isShootingBullet || isShootingBulletVector3))
			{
				PONKIHDLKMF = 0f;
				FHNOPIJEJMA();
			}
		}
		else
		{
			HGBPOFAFPBN = null;
		}
	}

	internal void OHFFGFPMHOF()
	{
		if (effectBattery != null)
		{
			effectBattery.SetActive(value: false);
		}
	}

	internal void FGGOMBKHGPJ()
	{
		MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.DKHJHPCBNON("rocket");
		if (effectRocket != null)
		{
			effectRocket.SetActive(value: false);
			effectRocket.SetActive(value: true);
		}
	}

	private void Awake()
	{
		KAKEDDAFKHD = GetComponent<BoxCollider2D>();
	}

	private void NLEAOAIHMOE()
	{
		if (!effectFogLoopCam.activeSelf)
		{
			return;
		}
		if (IMBEPCJKJDH == null)
		{
			IMBEPCJKJDH = scene.GetComponent<LobbyPlatformJumpWarFogController>();
		}
		if (PGGGFHKMBNO == 0 && Singleton<FLBKGAJOIPH>.Instance.JLDFADONOKJ("LobbyPlatformJumpDispelBuff") is KOFHDCMCGBM kOFHDCMCGBM)
		{
			PGGGFHKMBNO = kOFHDCMCGBM.JAGBPCAJLPM;
		}
		if (LKNPFLPHEMJ && !_isFogChanged)
		{
			_isFogChanged = true;
			foreach (Transform item in effectFogLoopCam.transform)
			{
				foreach (Transform item2 in item.transform)
				{
					item2.localScale = new Vector3(item2.localScale.x * 2f, item2.localScale.y * 2f, item2.localScale.z * 2f);
				}
			}
			if (IMBEPCJKJDH != null)
			{
				IMBEPCJKJDH.OJEFHDLFKOP((float)PGGGFHKMBNO / 10f);
			}
		}
		else
		{
			if (LKNPFLPHEMJ || !_isFogChanged)
			{
				return;
			}
			_isFogChanged = false;
			foreach (Transform item3 in effectFogLoopCam.transform)
			{
				foreach (Transform item4 in item3.transform)
				{
					item4.localScale = new Vector3(item4.localScale.x / 2f, item4.localScale.y / 2f, item4.localScale.z / 2f);
				}
			}
			if (IMBEPCJKJDH != null)
			{
				IMBEPCJKJDH.OJEFHDLFKOP((float)PGGGFHKMBNO / -10f);
			}
		}
	}

	private void LateUpdate()
	{
		if (isMoving)
		{
			if (effectBulletParent != null && effectBullet != null && effectBullet.activeSelf)
			{
				effectBulletParent.transform.localPosition = (isMovingLeft ? new Vector3(Mathf.Abs(effectBulletParent.transform.localPosition.x), effectBulletParent.transform.localPosition.y, effectBulletParent.transform.localPosition.z) : new Vector3(0f - Mathf.Abs(effectBulletParent.transform.localPosition.x), effectBulletParent.transform.localPosition.y, effectBulletParent.transform.localPosition.z));
			}
			if (effectMagnet != null && effectMagnet.activeSelf)
			{
				effectMagnet.transform.localScale = (isMovingLeft ? new Vector3(0f - Mathf.Abs(effectMagnet.transform.localScale.x), effectMagnet.transform.localScale.y, effectMagnet.transform.localScale.z) : new Vector3(Mathf.Abs(effectMagnet.transform.localScale.x), effectMagnet.transform.localScale.y, effectMagnet.transform.localScale.z));
			}
			if (effectBattery != null && effectBattery.activeSelf)
			{
				effectBattery.transform.localScale = (isMovingLeft ? new Vector3(0f - Mathf.Abs(effectBattery.transform.localScale.x), effectBattery.transform.localScale.y, effectBattery.transform.localScale.z) : new Vector3(Mathf.Abs(effectBattery.transform.localScale.x), effectBattery.transform.localScale.y, effectBattery.transform.localScale.z));
			}
		}
	}

	private void HCGDHAOIGDL()
	{
		if (GHFKDGGOCPP != MKKJGPJILDD)
		{
			GHFKDGGOCPP = !GHFKDGGOCPP;
			if ((bool)effectSensation)
			{
				effectSensation.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(JPPHILIDLOJ.doodleShowEnemyPosition, GHFKDGGOCPP, null);
		}
	}

	public void OnDestroy()
	{
	}

	internal void DCKOBNKKBMK(LobbyPlatformJumpItemData OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI.itemtype == 1)
		{
			if (OIAPNLFMIFI.bounceHeight > 0f)
			{
				HBJNDJMDLIM(OIAPNLFMIFI.bounceHeight, OIAPNLFMIFI.isImmune == 1);
				FPHHNDLGJLB();
			}
			else if (OIAPNLFMIFI.ascendHeight > 0f)
			{
				PLIMAKHPOEA(jumpHeight * OIAPNLFMIFI.ascendHeight, OIAPNLFMIFI.duration);
				FGGOMBKHGPJ();
			}
			if (OIAPNLFMIFI.shieldPoint > 0)
			{
				MJAIOOFAPNF = OIAPNLFMIFI.shieldPoint;
				ICLFHDEBIBB();
			}
		}
		else if (OIAPNLFMIFI.itemtype == 2)
		{
			if (OIAPNLFMIFI.bounceHeight > 0f)
			{
				JEJIFMLBPHC = OIAPNLFMIFI.bounceHeight;
				EHBBEBIOEAL = OIAPNLFMIFI.duration;
				NDCBEIEKDKA();
			}
			if (OIAPNLFMIFI.shieldPoint > 0)
			{
				ACGGKBCLIPB = OIAPNLFMIFI.shieldPoint;
				IHPPOMKDDCI = OIAPNLFMIFI.duration;
				DHBGCLDCNDC();
			}
		}
		if (OIAPNLFMIFI.itemScore > 0)
		{
			MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.NLAJPEPBMEL(OIAPNLFMIFI.itemScore);
		}
		if (OIAPNLFMIFI.buffId != 0)
		{
			Singleton<FLBKGAJOIPH>.Instance.MGENFCLAJHM(OIAPNLFMIFI, this);
		}
	}

	private void MPCMAMMGEDH(ref KPOEHEFFNOC CBJNHMPKKCN, LayerMask MOOIAKONNFG, GameObject PJIBLJBPEAO = null)
	{
		CPPKHIDOCIP();
		CBJNHMPKKCN.MDANKFBCFDK = IGJCEDOJAKC(NFKKIAEDDIJ, MOOIAKONNFG, PJIBLJBPEAO);
		CBJNHMPKKCN.KOKKONFAHHP = IGJCEDOJAKC(EGDMHDPHBNA, MOOIAKONNFG, PJIBLJBPEAO);
		CBJNHMPKKCN.PDOJHIHOJKC = IGJCEDOJAKC(HECKJJDEIJD, MOOIAKONNFG, PJIBLJBPEAO);
		CBJNHMPKKCN.MKFBKAAKLNP = IGJCEDOJAKC(PHBOFIFBGBK, MOOIAKONNFG, PJIBLJBPEAO);
	}

	private bool IGJCEDOJAKC(OJOHPHDOOLJ FMDDONDECMJ, LayerMask MOOIAKONNFG, GameObject PJIBLJBPEAO = null)
	{
		CCDEJOCIGAP CS_0024_003C_003E8__locals9 = new CCDEJOCIGAP();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		CS_0024_003C_003E8__locals9.range = FMDDONDECMJ;
		CS_0024_003C_003E8__locals9.layer = MOOIAKONNFG;
		CS_0024_003C_003E8__locals9.go = PJIBLJBPEAO;
		return GGLGFDIHMAF(CS_0024_003C_003E8__locals9.range).Any((Vector2 point) => CS_0024_003C_003E8__locals9._003C_003E4__this.CDBLHHBNMEE(point, CS_0024_003C_003E8__locals9.range, CS_0024_003C_003E8__locals9.layer, CS_0024_003C_003E8__locals9.go));
	}

	internal void BENOFMPPAPK()
	{
		if (effectSpring != null)
		{
			effectSpring.SetActive(value: false);
		}
	}

	private void DJONKLOIGPD()
	{
		if (isRocketing)
		{
			ADBPMJPAKBE();
			return;
		}
		if (CJJCCLAFCGN)
		{
			if (HLAODGMEBPE > 0f)
			{
				HLAODGMEBPE /= 1.1f;
			}
			else
			{
				CJJCCLAFCGN = false;
			}
		}
		HKEHMEBJMHI = PLICIEIOBBE;
		if (isGrounded)
		{
			if (HLAODGMEBPE < 0f)
			{
				HLAODGMEBPE = 0f;
			}
		}
		else
		{
			HLAODGMEBPE -= fallSpeed * Time.fixedDeltaTime;
			if (HLAODGMEBPE < 0f - maxFallSpeed)
			{
				HLAODGMEBPE = 0f - maxFallSpeed;
			}
		}
		if (!HKEHMEBJMHI && PLICIEIOBBE)
		{
			fallThisFrame = true;
			if (immuneUntilFall)
			{
				immuneUntilFall = false;
				BENOFMPPAPK();
			}
			MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.OKHLBHHHKOH();
		}
	}

	internal void LEDDKCOLKFD()
	{
		if (effectRocket != null)
		{
			effectRocket.SetActive(value: false);
		}
	}

	private IEnumerable<Vector2> GGLGFDIHMAF(OJOHPHDOOLJ FMDDONDECMJ)
	{
		for (int i = 0; i < _detectorCount; i++)
		{
			float t = (float)i / (float)(_detectorCount - 1);
			yield return Vector2.Lerp(FMDDONDECMJ.GKAJGGPDEPI, FMDDONDECMJ.CIHOBLAFLGL, t);
		}
	}

	internal void ICLFHDEBIBB()
	{
		MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.DKHJHPCBNON("battery");
		if (effectBattery != null)
		{
			effectBattery.SetActive(value: false);
			effectBattery.SetActive(value: true);
		}
	}

	internal void NDCBEIEKDKA()
	{
		MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.DKHJHPCBNON("spring");
		if (effectShoes != null)
		{
			effectShoes.SetActive(value: false);
			effectShoes.SetActive(value: true);
		}
	}

	private void FFOJLPABNEP()
	{
		if (!CHCIHPGGIOJ)
		{
			return;
		}
		if (MonoSingleton<LobbyPlatformJumpGenerator>.IMEHFOJFKKB.data.isBossPhase)
		{
			foreach (LobbyPlatformJumpPlatform bossLevelPlatform in MonoSingleton<LobbyPlatformJumpGenerator>.IMEHFOJFKKB.bossLevelPlatforms)
			{
				if (bossLevelPlatform != null && bossLevelPlatform.gameObject.activeSelf && bossLevelPlatform.item != null)
				{
					bossLevelPlatform.item.DJDBEGBMINA(transform);
					bossLevelPlatform.MJCPIONMKEH();
				}
			}
			return;
		}
		foreach (LobbyPlatformJumpPlatform listPlatform in MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.listPlatforms)
		{
			if (listPlatform != null && listPlatform.gameObject.activeSelf && listPlatform.item != null && !listPlatform.item.isRandomBuff)
			{
				listPlatform.item.DJDBEGBMINA(transform);
				listPlatform.MJCPIONMKEH();
			}
		}
	}

	internal void DHBGCLDCNDC()
	{
		MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.DKHJHPCBNON("shield");
		if (effectShield != null)
		{
			effectShield.SetActive(value: false);
			effectShield.SetActive(value: true);
		}
	}

	private void BIPFCECEODJ()
	{
		if (isMoving)
		{
			LIHKGHGAMAH = 0f;
			if (EPFPDJHJIKL < 0f)
			{
				EPFPDJHJIKL = 0f - EPFPDJHJIKL;
			}
			if (EPFPDJHJIKL < moveSpeed)
			{
				EPFPDJHJIKL = moveSpeed;
			}
			EPFPDJHJIKL += moveAcc * Time.fixedDeltaTime;
			if (EPFPDJHJIKL > moveSpeedMax)
			{
				EPFPDJHJIKL = moveSpeedMax;
			}
			if (isMovingLeft)
			{
				EPFPDJHJIKL = 0f - EPFPDJHJIKL;
			}
			return;
		}
		if (EPFPDJHJIKL < 0f)
		{
			EPFPDJHJIKL /= 1f + (dragMuti - 1f) * Time.fixedDeltaTime;
			if (EPFPDJHJIKL > 0f - dragMinValue)
			{
				EPFPDJHJIKL = 0f;
			}
		}
		if (EPFPDJHJIKL > 0f)
		{
			EPFPDJHJIKL /= 1f + (dragMuti - 1f) * Time.fixedDeltaTime;
			if (EPFPDJHJIKL < dragMinValue)
			{
				EPFPDJHJIKL = 0f;
			}
		}
	}

	public void JMGJMEPDLII()
	{
		fallThisFrame = false;
		jumpThisFrame = false;
		BIPFCECEODJ();
		DJONKLOIGPD();
		ILMIIMBEOAF();
		PFLAILEGOKN();
	}

	[IteratorStateMachine(typeof(EAMJHILGOGL))]
	private IEnumerator DEOAFNOKFFD(bool LKDOPCMKDKB)
	{
		//yield-return decompiler failed: Could not find currentField
		return new EAMJHILGOGL(0)
		{
			_003C_003E4__this = this,
			isStart = LKDOPCMKDKB
		};
	}

	private void FHNOPIJEJMA()
	{
		if (Singleton<FLBKGAJOIPH>.Instance.GBBEGEEJPOA("LobbyPlatformJumpAttackBuff") && Singleton<FLBKGAJOIPH>.Instance.JLDFADONOKJ("LobbyPlatformJumpAttackBuff") is MCAEHEFDFOD mCAEHEFDFOD)
		{
			mCAEHEFDFOD.JFOKFPNBEGK();
			StartCoroutine(DICOLBPGIPC(1));
		}
	}

	public void ANAIJEGFJFN()
	{
		transform.position += new Vector3(0f, MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.startingHeight, 0f);
		HLAODGMEBPE = CJMPHBLLDFP(4f);
		jumpThisFrame = true;
	}

	internal void FPHHNDLGJLB()
	{
		MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.DKHJHPCBNON("spring");
		if (effectSpring != null)
		{
			effectSpring.SetActive(value: false);
			effectSpring.SetActive(value: true);
		}
	}

	private void CPPKHIDOCIP()
	{
		Bounds bounds = new Bounds(transform.position, KAKEDDAFKHD.size);
		PHBOFIFBGBK = new OJOHPHDOOLJ(bounds.min.x + KPIPPEPLJKC, bounds.min.y, bounds.max.x - KPIPPEPLJKC, bounds.min.y, Vector2.down);
		HECKJJDEIJD = new OJOHPHDOOLJ(bounds.min.x + KPIPPEPLJKC, bounds.max.y, bounds.max.x - KPIPPEPLJKC, bounds.max.y, Vector2.up);
		NFKKIAEDDIJ = new OJOHPHDOOLJ(bounds.min.x, bounds.min.y + KPIPPEPLJKC, bounds.min.x, bounds.max.y - KPIPPEPLJKC, Vector2.left);
		EGDMHDPHBNA = new OJOHPHDOOLJ(bounds.max.x, bounds.min.y + KPIPPEPLJKC, bounds.max.x, bounds.max.y - KPIPPEPLJKC, Vector2.right);
	}

	internal void ALMOHMMKOHH()
	{
		if (effectShoes != null)
		{
			effectShoes.SetActive(value: false);
		}
	}

	private void PLIMAKHPOEA(float KLCPEBDGJAM, float MKLGCENPBKL)
	{
		if (!isRocketing)
		{
			isRocketing = true;
			immuneUntilFall = true;
			rocketspeed = KLCPEBDGJAM / MKLGCENPBKL;
			BFLFBIAAKJN = MKLGCENPBKL;
		}
	}

	[IteratorStateMachine(typeof(CEFGIJCCEEF))]
	public IEnumerator BACFEAGGEPC()
	{
		//yield-return decompiler failed: Could not find currentField
		return new CEFGIJCCEEF(0)
		{
			_003C_003E4__this = this
		};
	}

	public void HMNDEKEHPBD(AAIHMMKFLOF GGIODFGMHJO)
	{
		if (GGIODFGMHJO == AAIHMMKFLOF.fog)
		{
			if (!effectFogLoopCam.activeSelf)
			{
				StartCoroutine(DEOAFNOKFFD(LKDOPCMKDKB: true));
			}
		}
		else
		{
			StartCoroutine(DEOAFNOKFFD(LKDOPCMKDKB: false));
		}
	}

	private void AOBGPNNIGCB(Vector3 IEELGIJIDAL)
	{
		if (effectBullet != null && effectBulletParent != null)
		{
			Vector3 toDirection = IEELGIJIDAL - transform.position;
			effectBulletParent.transform.rotation = Quaternion.FromToRotation(Vector3.left, toDirection);
			effectBulletParent.transform.Rotate(0f, 0f, 180f);
			effectBullet.KJKHOEOBEPE(JLDANEKNAAH: false);
			effectBullet.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	private float CJMPHBLLDFP(float KLCPEBDGJAM)
	{
		return Mathf.Sqrt(2f * fallSpeed * KLCPEBDGJAM);
	}

	public void ONFABODHNDI()
	{
		StartCoroutine(MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.player.BACFEAGGEPC());
	}

	private void FDJFOOBGCHL()
	{
		float num = 9999f;
		HGBPOFAFPBN = null;
		foreach (LobbyPlatformJumpEnemy item in MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.listEnemy)
		{
			item.IDCLAJBHBGD(IPLGDPGMMPH: false);
			if (item.transform.position.y > transform.position.y)
			{
				Vector3 vector = MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.mainCamera.WorldToViewportPoint(item.transform.position);
				if (vector.x >= 0f && vector.x <= 1f && vector.y >= 0f && vector.y <= 1f && vector.z > 0f && num > Vector2.Distance(item.transform.position, transform.position))
				{
					num = Vector2.Distance(item.transform.position, transform.position);
					HGBPOFAFPBN = item;
				}
			}
		}
		if (HGBPOFAFPBN != null)
		{
			HGBPOFAFPBN.IDCLAJBHBGD(IPLGDPGMMPH: true);
		}
	}

	public void MLIBHMINKJF()
	{
		isRocketing = false;
		JEJIFMLBPHC = 0f;
		HLAODGMEBPE = 0f;
	}

	public void NFABDGOPEDC(AOGLCHJDKLP DMLAAAJAFLL)
	{
		moveSpeed = DMLAAAJAFLL.NGJLOIIJJAK;
		moveAcc = DMLAAAJAFLL.INDPIOCIFLH;
		moveSpeedMax = DMLAAAJAFLL.HIAHGNABPJN;
		fallSpeed = DMLAAAJAFLL.AKEGIHJCKAB;
		maxFallSpeed = DMLAAAJAFLL.MPMPMAPIMII;
		startingLifepoint = DMLAAAJAFLL.FCBLKBFHOKC;
		attackPoint = DMLAAAJAFLL.PKMLGFDLMBC;
		lifeRegen = DMLAAAJAFLL.KIILDNCEMJE;
		JMFBIBHHCGN = startingLifepoint;
		DDHHHGAFCJN = MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.左侧边界;
		PAJBDOAGNLG = MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.右侧边界;
	}

	private void FOKCDDMBEGN()
	{
		isMoving = MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.MKKBGFEOMCK(out isMovingLeft);
		isMovingUp = MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.moveUp;
		isMovingDown = MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.moveDown;
		if (isMoving)
		{
			MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.DKHJHPCBNON("playerMove");
		}
	}

	public void BBGNPLHACDB(LobbyPlatformJumpEnemy LMCLLHKLKJH)
	{
		if (MOCPHDBAFJE)
		{
			LMCLLHKLKJH.JGGBEMMAELK();
			return;
		}
		if (HLFAIBEDFAC && EPFPDJHJIKL < 0f)
		{
			EPFPDJHJIKL = 0f;
		}
		if (DCFALBCGCDK && EPFPDJHJIKL > 0f)
		{
			EPFPDJHJIKL = 0f;
		}
		if (NDGDCBBEING && HLAODGMEBPE > 0f)
		{
			HLAODGMEBPE = 0f;
		}
		GBFAPAPNLGG(LMCLLHKLKJH.enemyData.attackPoint);
	}
}
