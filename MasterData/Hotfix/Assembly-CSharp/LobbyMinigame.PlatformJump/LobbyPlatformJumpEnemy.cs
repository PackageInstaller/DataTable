using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

namespace LobbyMinigame.PlatformJump;

public class LobbyPlatformJumpEnemy : LobbyPlatformJumpObjBase
{
	[CompilerGenerated]
	private sealed class CLEPGECCLCP : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float duration;

		public LobbyPlatformJumpEnemy _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xE1*/;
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
				/*Error near IL_0002: Unknown opcode: 0xE1*/;
			}
		}

		[DebuggerHidden]
		public CLEPGECCLCP(int _003C_003E1__state)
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
			LobbyPlatformJumpEnemy lobbyPlatformJumpEnemy = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = new WaitForSeconds(duration);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				lobbyPlatformJumpEnemy.MOLDHHKLINH();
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
	private sealed class HKCICBAFLAP : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public LobbyPlatformJumpEnemy _003C_003E4__this;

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
				/*Error near IL_0002: Unknown opcode: 0xE5*/;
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
				/*Error near IL_0002: Unknown opcode: 0xE5*/;
			}
		}

		[DebuggerHidden]
		public HKCICBAFLAP(int _003C_003E1__state)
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
			LobbyPlatformJumpEnemy lobbyPlatformJumpEnemy = _003C_003E4__this;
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
				_003C_003E2__current = lobbyPlatformJumpEnemy.EPDBMNNLAAB;
				_003C_003E1__state = 1;
				return true;
			}
			MonoSingleton<LobbyPlatformJumpGenerator>.IMEHFOJFKKB.CPCJGCGJNAI().LAIIOADNGGC(lobbyPlatformJumpEnemy.enemyData.isBoss, lobbyPlatformJumpEnemy.FOKCCMBPPMC.transform.position, lobbyPlatformJumpEnemy.attackPos.position, lobbyPlatformJumpEnemy.enemyData.bulletAttackPoint, lobbyPlatformJumpEnemy.PDJBOBHOFDO);
			if (lobbyPlatformJumpEnemy.barrelAnimation != null)
			{
				lobbyPlatformJumpEnemy.barrelAnimation.ResetTrigger(BCDFLPAKEAL);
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
	private sealed class EDAJHFKIHPH : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public LobbyPlatformJumpEnemy _003C_003E4__this;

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
				/*Error near IL_0002: Unknown opcode: 0xEA*/;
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
				/*Error near IL_0002: Unknown opcode: 0xEA*/;
			}
		}

		[DebuggerHidden]
		public EDAJHFKIHPH(int _003C_003E1__state)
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
			LobbyPlatformJumpEnemy lobbyPlatformJumpEnemy = _003C_003E4__this;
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
				_003C_003E2__current = lobbyPlatformJumpEnemy.EPDBMNNLAAB;
				_003C_003E1__state = 1;
				return true;
			}
			if (lobbyPlatformJumpEnemy.gunFire != null)
			{
				lobbyPlatformJumpEnemy.gunFire.SetActive(value: false);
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

	public LobbyPlatformJumpEnemyData enemyData;

	public Animator enemyAnimation;

	public Animator barrelAnimation;

	public GameObject barrel;

	public GameObject gunFire;

	public Transform attackPos;

	public GameObject lookEffect;

	public bool isMove;

	private float AKCLENMNPLF;

	private float CCNDEMMOMFK;

	private int IEIGJJAKJKF;

	private bool EDOGDGGBIOI = true;

	private float DCGAKPOIOGH = 1f;

	private float ALEOAKEJMFE = 7.5f;

	private LobbyPlatformJumpPlayerController FOKCCMBPPMC;

	private bool MHMFKJFEHDG;

	private bool FPOFPPJLDEC;

	private WaitForEndOfFrame EPDBMNNLAAB;

	private bool LGGLNMIMNAF;

	private bool LOLOFGOLCLA;

	private bool FFIFNLBBGGH;

	private float PONKIHDLKMF;

	private static readonly int HBBPIMIINCG = Animator.StringToHash("isDie");

	private static readonly int BCDFLPAKEAL = Animator.StringToHash("isAttack");

	public bool PFHIENGBDJC => enemyData.isBoss;

	private float FPCCKMEFCAI => enemyData.attackRadius;

	private float JLGMALMNJBI => enemyData.attackCD;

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

	public float JCAPBMJKLKM => enemyData.jumpHeight;

	protected override void MHOBNMPGEOE()
	{
		FPOFPPJLDEC = false;
	}

	[IteratorStateMachine(typeof(CLEPGECCLCP))]
	private IEnumerator NALMLFBHNBK(float MKLGCENPBKL)
	{
		//yield-return decompiler failed: Could not find currentField
		return new CLEPGECCLCP(0)
		{
			_003C_003E4__this = this,
			duration = MKLGCENPBKL
		};
	}

	public void IDCLAJBHBGD(bool IPLGDPGMMPH)
	{
		if (IPLGDPGMMPH)
		{
			lookEffect.KJKHOEOBEPE(JLDANEKNAAH: false);
			lookEffect.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else
		{
			lookEffect.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	public void PHOBANMDEPG(int AFMDNNKBPDO, bool FJLFIANPFOD)
	{
		IEIGJJAKJKF -= AFMDNNKBPDO;
		if (IEIGJJAKJKF <= 0)
		{
			if (FJLFIANPFOD)
			{
				MonoSingleton<LobbyPlatformJumpGenerator>.IMEHFOJFKKB.HLBLKNNOKOO(transform.position, 7, 1f);
			}
			if (enemyData.enermyScore > 0)
			{
				MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.NLAJPEPBMEL(enemyData.enermyScore);
			}
			Singleton<CELCHKNHOEB>.Instance.ABBMDOEBGNE(MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.BHNPCHELIPH(), (uint)enemyData.id, 1u);
			ICNEAHCIBDP(CAIHPBAGPOP: true);
		}
	}

	protected override void MOGPIFJAKJG()
	{
		if (!FPOFPPJLDEC)
		{
			FPOFPPJLDEC = true;
			base.MOGPIFJAKJG();
			MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.player.BBGNPLHACDB(this);
		}
	}

	private bool PDFGDMDNOMP()
	{
		if (transform.position.y > (float)MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.currentHeight)
		{
			return false;
		}
		return true;
	}

	private void FHNOPIJEJMA()
	{
		if (barrelAnimation != null)
		{
			barrelAnimation.SetTrigger(BCDFLPAKEAL);
		}
		if (gunFire != null)
		{
			gunFire.SetActive(value: true);
		}
		if (PFHIENGBDJC)
		{
			MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.DKHJHPCBNON("bossShot");
		}
		else
		{
			MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.DKHJHPCBNON("pawnShot");
		}
		StartCoroutine(DICOLBPGIPC(20));
		StartCoroutine(EJAOHOEGHAO(80));
	}

	protected override void LKOLLIOIEBI()
	{
		if (MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.GAOCCNMCOEP())
		{
			return;
		}
		base.LKOLLIOIEBI();
		KKFMGBPCNCL();
		if (isMove)
		{
			if (AKCLENMNPLF > 0f)
			{
				if (!LGGLNMIMNAF)
				{
					if (PFHIENGBDJC)
					{
						MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.DKHJHPCBNON("bossMove");
					}
					else
					{
						MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.DKHJHPCBNON("pawnMove");
					}
					LGGLNMIMNAF = true;
				}
				if (EDOGDGGBIOI)
				{
					if (transform.position.x - AKCLENMNPLF * Time.deltaTime <= MEMAMOCDFMM + DCGAKPOIOGH / 2f)
					{
						EDOGDGGBIOI = false;
					}
				}
				else if (transform.position.x + AKCLENMNPLF * Time.deltaTime >= GICHIAPJKOB - DCGAKPOIOGH / 2f)
				{
					EDOGDGGBIOI = true;
				}
				if (EDOGDGGBIOI)
				{
					transform.Translate(Vector3.left * AKCLENMNPLF * Time.deltaTime);
				}
				else
				{
					transform.Translate(Vector3.right * AKCLENMNPLF * Time.deltaTime);
				}
			}
			if (CCNDEMMOMFK > 0f && PDFGDMDNOMP())
			{
				transform.Translate(Vector3.up * CCNDEMMOMFK * Time.deltaTime);
			}
		}
		else if (!LOLOFGOLCLA)
		{
			if (PFHIENGBDJC)
			{
				MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.DKHJHPCBNON("bossLoop");
			}
			else
			{
				MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.DKHJHPCBNON("pawnLoop");
			}
			LOLOFGOLCLA = true;
		}
	}

	[IteratorStateMachine(typeof(HKCICBAFLAP))]
	private IEnumerator DICOLBPGIPC(int PMPFKPHJBBP)
	{
		//yield-return decompiler failed: Could not find currentField
		return new HKCICBAFLAP(0)
		{
			_003C_003E4__this = this,
			frame = PMPFKPHJBBP
		};
	}

	public void JGGBEMMAELK()
	{
		MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.MEOCHCLGACI();
		PHOBANMDEPG(MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.player.attackPoint, FJLFIANPFOD: false);
	}

	private void KKFMGBPCNCL()
	{
		if (FFIFNLBBGGH)
		{
			if (barrel != null)
			{
				Vector3 toDirection = barrel.transform.position - FOKCCMBPPMC.transform.position;
				barrel.transform.rotation = Quaternion.FromToRotation(Vector3.right, toDirection);
			}
			PONKIHDLKMF += Time.deltaTime;
			if (PONKIHDLKMF >= JLGMALMNJBI && Vector3.Distance(transform.position, FOKCCMBPPMC.transform.position) <= FPCCKMEFCAI)
			{
				PONKIHDLKMF = 0f;
				FHNOPIJEJMA();
			}
		}
	}

	public void MPCNKJNKGOL(Vector3 OKHEJJMLHFA, LobbyPlatformJumpEnemyData MHOMGIADNBB, bool MGNILGCBLJM = false)
	{
		EPDBMNNLAAB = new WaitForEndOfFrame();
		if (enemyAnimation != null)
		{
			enemyAnimation.ResetTrigger(HBBPIMIINCG);
		}
		if (barrel != null)
		{
			barrel.gameObject.SetActive(value: true);
		}
		GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 1f);
		isMove = false;
		FPOFPPJLDEC = false;
		base.OKHEJJMLHFA = OKHEJJMLHFA;
		transform.localPosition = OKHEJJMLHFA;
		if (MHOMGIADNBB.NFOHNMBCPAM() == "atkswap" || MHOMGIADNBB.NFOHNMBCPAM() == "swap")
		{
			transform.localPosition -= new Vector3(0f, -0.3f, 0f);
		}
		gameObject.SetActive(value: true);
		enemyData = MHOMGIADNBB;
		IEIGJJAKJKF = MHOMGIADNBB.health;
		if (!MGNILGCBLJM)
		{
			MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.listEnemy.Add(this);
			if (MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.dictEnemyCount.ContainsKey(MHOMGIADNBB.id))
			{
				MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.dictEnemyCount.get_Item(MHOMGIADNBB.id)++;
			}
			else
			{
				MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.dictEnemyCount.Add(MHOMGIADNBB.id, 1);
			}
		}
		if (FOKCCMBPPMC == null)
		{
			FOKCCMBPPMC = MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.player;
		}
		FFIFNLBBGGH = MHOMGIADNBB.enemyType == 2 || MHOMGIADNBB.enemyType == 4;
		PONKIHDLKMF = 0f;
		GJICDIIEFCL = MGNILGCBLJM;
	}

	public void CIIMHLLKFHD(Vector3 HIBJHKBGELE)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xBF*/;
	}

	public void EIADGGCAKNE(float CJPPBGOLICJ)
	{
		isMove = true;
		AKCLENMNPLF = enemyData.moveSpeed;
		if (CJPPBGOLICJ == 0f)
		{
			MEMAMOCDFMM = DDHHHGAFCJN;
			GICHIAPJKOB = PAJBDOAGNLG;
		}
		else
		{
			CJPPBGOLICJ = Mathf.Abs(CJPPBGOLICJ);
			MEMAMOCDFMM = Mathf.Max(DDHHHGAFCJN, OKHEJJMLHFA.x - CJPPBGOLICJ);
			GICHIAPJKOB = Mathf.Min(PAJBDOAGNLG, OKHEJJMLHFA.x + CJPPBGOLICJ);
		}
	}

	public void ICNEAHCIBDP(bool CAIHPBAGPOP = false)
	{
		if (!GJICDIIEFCL)
		{
			MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.listEnemy.Remove(this);
			if (MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.dictEnemyCount.ContainsKey(enemyData.id))
			{
				MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.dictEnemyCount.get_Item(enemyData.id)--;
			}
		}
		if (barrel != null)
		{
			barrel.gameObject.SetActive(value: false);
		}
		if (enemyAnimation != null)
		{
			enemyAnimation.SetTrigger(HBBPIMIINCG);
		}
		if (PFHIENGBDJC)
		{
			if (LOLOFGOLCLA)
			{
				MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.KNIJAEIAICJ("bossLoop");
			}
			if (LGGLNMIMNAF)
			{
				MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.KNIJAEIAICJ("bossMove");
			}
		}
		else
		{
			if (LOLOFGOLCLA)
			{
				MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.KNIJAEIAICJ("pawnLoop");
			}
			if (LGGLNMIMNAF)
			{
				MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.KNIJAEIAICJ("pawnMove");
			}
		}
		LOLOFGOLCLA = false;
		LGGLNMIMNAF = false;
		if (CAIHPBAGPOP)
		{
			LEKFLLLOMLD(0.2f);
		}
		else
		{
			MOLDHHKLINH();
		}
	}

	private void MOLDHHKLINH()
	{
		lookEffect.KJKHOEOBEPE(JLDANEKNAAH: false);
		MonoSingleton<LobbyPlatformJumpGenerator>.IMEHFOJFKKB.BCBFIPBDBGO(enemyData.NFOHNMBCPAM(), gameObject);
		if (!GJICDIIEFCL)
		{
			MonoSingleton<LobbyPlatformJumpGenerator>.IMEHFOJFKKB.GNEPCPGMMEH();
		}
		else
		{
			MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.GBBEPMCNJEP(this);
		}
	}

	private void LEKFLLLOMLD(float MKLGCENPBKL)
	{
		StartCoroutine(NALMLFBHNBK(MKLGCENPBKL));
	}

	[IteratorStateMachine(typeof(EDAJHFKIHPH))]
	private IEnumerator EJAOHOEGHAO(int PMPFKPHJBBP)
	{
		//yield-return decompiler failed: Could not find currentField
		return new EDAJHFKIHPH(0)
		{
			_003C_003E4__this = this,
			frame = PMPFKPHJBBP
		};
	}
}
