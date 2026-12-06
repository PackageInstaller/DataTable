using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using GF2.Message;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Minigame.PlatformJump;

public class PlatformJumpGameController : MonoSingleton<PlatformJumpGameController>
{
	[CompilerGenerated]
	private sealed class NHKEFCGGOMG : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PlatformJumpGameController _003C_003E4__this;

		unsafe object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ < (int)(*(ushort*)5))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		unsafe object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ < (int)(*(ushort*)5))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public NHKEFCGGOMG(int _003C_003E1__state)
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
			PlatformJumpGameController platformJumpGameController = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = new WaitForSeconds(platformJumpGameController.失败演出持续时间);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				Singleton<MessageSystemEx>.Instance.SendMessage(JPPHILIDLOJ.doodleFinishLevel, platformJumpGameController.CFPDINLKEEA, null);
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
	private sealed class MGFLKIINLML : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PlatformJumpGameController _003C_003E4__this;

		unsafe object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ < (int)(*(ushort*)8))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		unsafe object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ < (int)(*(ushort*)8))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public MGFLKIINLML(int _003C_003E1__state)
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
			PlatformJumpGameController platformJumpGameController = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = new WaitForSeconds(platformJumpGameController.boss胜利转场时间);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				Singleton<MessageSystemEx>.Instance.SendMessage(JPPHILIDLOJ.doodleFinishLevel, platformJumpGameController.CFPDINLKEEA, null);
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
	private sealed class FOFHHKMONIH : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PlatformJumpGameController _003C_003E4__this;

		unsafe object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*OpCode not supported: DebugBreak*/;
				if ((int)/*Error near IL_0006: Stack underflow*/ < (int)(*(ushort*)(nint)/*Error near IL_0004: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		unsafe object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*OpCode not supported: DebugBreak*/;
				if ((int)/*Error near IL_0006: Stack underflow*/ < (int)(*(ushort*)(nint)/*Error near IL_0004: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public FOFHHKMONIH(int _003C_003E1__state)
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
			PlatformJumpGameController platformJumpGameController = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				int num2 = platformJumpGameController.初始生成跳板数量 - platformJumpGameController.listPlatforms.Count - platformJumpGameController.listEnemy.Count;
				for (int i = 0; i < num2; i++)
				{
					MonoSingleton<PlatformJumpGenerator>.IMEHFOJFKKB.GNEPCPGMMEH(i == 0, i <= 5);
				}
				_003C_003E2__current = new WaitForSeconds(0.5f);
				_003C_003E1__state = 1;
				return true;
			}
			case 1:
				_003C_003E1__state = -1;
				platformJumpGameController.KMAFDAPNMEC = false;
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
	private sealed class LEHMMPOABBJ
	{
		public PlatformJumpGameController _003C_003E4__this;

		public bool isRecord;

		internal void LBBBOCAPKNC(int t)
		{
			_003C_003E4__this.DKHJHPCBNON("finishGame");
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(10004, new GOLDJKONGCB.KIMBKCCMALI((int)_003C_003E4__this.CFPDINLKEEA, isRecord));
			if (t == -1000001)
			{
				Singleton<GOLDJKONGCB>.Instance.HMCFIEBKPBA((uint)_003C_003E4__this.CFPDINLKEEA);
			}
		}

		public LEHMMPOABBJ()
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

	public Volume volume;

	[Header("全局配置")]
	public float 左侧边界 = -9f;

	public float 右侧边界 = -9f;

	public float 跳板宽度 = 3f;

	public int 初始生成跳板数量 = 10;

	public float 高度得分 = 10f;

	public int 阶段得分 = 1000;

	public int standardScreenHeight = 1080;

	public int standardScreenWidth = 610;

	[Header("胜利演出")]
	public float boss胜利转场时间 = 1.5f;

	[Header("失败演出")]
	public float 失败演出持续时间 = 2f;

	public float 失败演出镜头速度 = 6f;

	[Header("玩家")]
	public PlatformJumpPlayerController player;

	[HideInInspector]
	public List<PlatformJumpPlatform> listPlatforms;

	private List<PlatformJumpPlatform> JFHNNANBGHB;

	[HideInInspector]
	public List<PlatformJumpEnemy> listEnemy;

	private List<PlatformJumpEnemy> PKGAIAEKGFJ;

	public Dictionary<int, int> dictEnemyCount;

	[HideInInspector]
	public int lastHeight;

	[HideInInspector]
	public int currentHeight;

	public int startingHeight;

	public Camera mainCamera;

	public PlatformJumpBackgroundController backgroundController;

	private float INJOGKKOBAK;

	private bool DLDECACEJLM;

	private bool JNLDFCBEGEA = true;

	private bool IANDABMJLAB;

	private float FHFGPDEEAFJ;

	private float BFPELLHLGIE;

	private PlatformJumpLevelData PGAECNJKEOL;

	private PlatformJumpEnemy LODFBGKBBNA;

	public float bossScreenClampTop = 9999f;

	public float bossScreenClampBottom = -999f;

	private bool JCDAAJOMOEB;

	private bool PHCLGLONGDB;

	private bool KMAFDAPNMEC;

	private float CFPDINLKEEA;

	private bool FDOMJHFGINO;

	public bool moveUp;

	public bool moveDown;

	private bool BFHPNFMMFLN;

	private DNHDPALCKBH FHHFMHNMCJK;

	private bool FHLOPHOBDDD;

	private bool KKGLODAICJM;

	private bool ANNNCADNMCM;

	private bool IDMNBJICGGD;

	public Vector3 shootBulletVector3;

	public List<PlatformJumpLevelData> NDMDIHEJLJG => FHHFMHNMCJK.NDMDIHEJLJG;

	public List<PlatformJumpPlatformData> JALNGFKPLBL => FHHFMHNMCJK.JALNGFKPLBL;

	public List<PlatformJumpItemData> FCKAPEBPDPN => FHHFMHNMCJK.FCKAPEBPDPN;

	public List<PlatformJumpEnemyData> AINOPPLJECJ => FHHFMHNMCJK.AINOPPLJECJ;

	public bool GABIINNFGKN => BFHPNFMMFLN;

	public bool JDGAPECILKB => player.PLICIEIOBBE;

	public bool JKGDNKAHFFM
	{
		get
		{
			if (PGAECNJKEOL.isBossPhase && LODFBGKBBNA != null)
			{
				return LODFBGKBBNA.gameObject.activeSelf;
			}
			return false;
		}
	}

	public bool ENOIKPHAMPL => IANDABMJLAB;

	private void GOOMJBJECGM()
	{
		if (!(volume != null))
		{
			return;
		}
		for (int i = 0; i < volume.profile.components.Count; i++)
		{
			if (volume.profile.components.get_Item(i).GetType() == typeof(TemporalAntiAliasing) && volume.profile.components.get_Item(i).active)
			{
				volume.profile.components.get_Item(i).active = false;
				FDOMJHFGINO = true;
			}
		}
	}

	public void DKHJHPCBNON(string LOFOELMBDBM)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error near IL_0002: Not a type handle*/;
		}
		checked
		{
			_ = (byte)/*Error near IL_0014: Stack underflow*/;
			/*Error near IL_0014: Handle with invalid row number.*/;
		}
	}

	public void KDAEKOFKJBC(Vector3 HIBJHKBGELE)
	{
		IDMNBJICGGD = true;
		shootBulletVector3 = HIBJHKBGELE;
	}

	private void FixedUpdate()
	{
		if (!BFHPNFMMFLN && !KMAFDAPNMEC && !DLDECACEJLM && !JNLDFCBEGEA)
		{
			player.JMGJMEPDLII();
		}
	}

	public void KNIJAEIAICJ(string LOFOELMBDBM)
	{
		//IL_0048: Invalid comparison between Unknown and I4
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			_ = ((ushort[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
			/*Error near IL_0003: Invalid calli metadata token*/;
		}
		if ((int)/*Error near IL_004d: Stack underflow*/ <= 8)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_004f: Not a type handle*/;
	}

	public void JNCFLLOHLFH()
	{
		PHCLGLONGDB = false;
	}

	private void HBLOBPAKOPM()
	{
		FHHFMHNMCJK = new DNHDPALCKBH();
		FHHFMHNMCJK.LPGHBBNLIFA();
		左侧边界 = -FHHFMHNMCJK.AAOHBNFKMJI;
		右侧边界 = FHHFMHNMCJK.AAOHBNFKMJI;
	}

	private void BCKCJFDEPOG()
	{
		if (PGAECNJKEOL.isBossPhase || currentHeight < PGAECNJKEOL.phaseHeight)
		{
			return;
		}
		for (int i = 0; i < NDMDIHEJLJG.Count; i++)
		{
			if (NDMDIHEJLJG.get_Item(i) == PGAECNJKEOL && i != NDMDIHEJLJG.Count - 1)
			{
				PGAECNJKEOL = NDMDIHEJLJG.get_Item(i + 1);
				MonoSingleton<PlatformJumpGenerator>.IMEHFOJFKKB.NEBPBKDEKIM(PGAECNJKEOL);
				break;
			}
		}
	}

	public void FBHKMGDCKKC()
	{
		PGOHMLMACIC();
	}

	private void IBDCOHPBJEK(DNJBEJGCEKM IHIJNGMLPPK)
	{
	}

	public void NLAJPEPBMEL(int IMBDBDFDNLH)
	{
		CFPDINLKEEA += IMBDBDFDNLH;
		Singleton<MessageSystemEx>.Instance.SendMessage(JPPHILIDLOJ.doodleScore, (int)CFPDINLKEEA, null);
		Singleton<MessageSystemEx>.Instance.SendMessage(JPPHILIDLOJ.doodleItem, IMBDBDFDNLH, null);
	}

	private void JODNNFNIEPO()
	{
		if (player != null)
		{
			Vector3 vector = mainCamera.ScreenToWorldPoint(Vector3.zero);
			if (player.transform.position.y < vector.y)
			{
				PGOHMLMACIC();
			}
		}
	}

	public void PMOGJAMIGLD()
	{
		ANNNCADNMCM = false;
	}

	public bool MKKBGFEOMCK(out bool OCIDBBHAIGP)
	{
		OCIDBBHAIGP = FHLOPHOBDDD;
		if (!FHLOPHOBDDD && !KKGLODAICJM)
		{
			return false;
		}
		return true;
	}

	private void KLKIBCBFDBI()
	{
		DLDECACEJLM = true;
		StartCoroutine(IIDMCOCODDB());
	}

	private void IELGCOLLLBM()
	{
		DLDECACEJLM = false;
		JNLDFCBEGEA = false;
		PGAECNJKEOL = NDMDIHEJLJG.get_Item(0);
		startingHeight = 0;
		if (PGAECNJKEOL == null)
		{
			UnityEngine.Debug.LogError("数据错误");
			return;
		}
		MonoSingleton<PlatformJumpGenerator>.IMEHFOJFKKB.LPGHBBNLIFA(PGAECNJKEOL);
		MonoSingleton<PlatformJumpGenerator>.IMEHFOJFKKB.CENIAMCNLJM();
		player.ANAIJEGFJFN();
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDoodleJumpMainPanel);
	}

	private void DFOMJCDCHBO()
	{
		for (int i = 0; i < listPlatforms.Count; i++)
		{
			JFHNNANBGHB.Add(listPlatforms.get_Item(i));
		}
		for (int j = 0; j < JFHNNANBGHB.Count; j++)
		{
			JFHNNANBGHB.get_Item(j).GEGMMJHKJMP(KOIOGLNOFPH: true);
		}
		JFHNNANBGHB.Clear();
		for (int k = 0; k < listEnemy.Count; k++)
		{
			PKGAIAEKGFJ.Add(listEnemy.get_Item(k));
		}
		for (int l = 0; l < PKGAIAEKGFJ.Count; l++)
		{
			PKGAIAEKGFJ.get_Item(l).ICNEAHCIBDP();
		}
		PKGAIAEKGFJ.Clear();
	}

	private void IOENDHCPAAJ()
	{
		float y = player.transform.localPosition.y;
		if (y > bossScreenClampBottom && !JCDAAJOMOEB)
		{
			JCDAAJOMOEB = true;
			DFOMJCDCHBO();
		}
		if (JCDAAJOMOEB)
		{
			if (y > bossScreenClampTop)
			{
				y = bossScreenClampTop;
			}
			if (y < bossScreenClampBottom)
			{
				y = bossScreenClampBottom;
			}
			else
			{
				mainCamera.transform.localPosition = mainCamera.transform.localPosition.CACCMFGNHCK(y);
			}
		}
		else
		{
			JKFJFENPKIE();
		}
	}

	public bool DNOGDCPCFNC()
	{
		return IDMNBJICGGD;
	}

	public void NDKDKNPIMDO(PlatformJumpEnemy LMCLLHKLKJH)
	{
		LODFBGKBBNA = LMCLLHKLKJH;
		Singleton<MessageSystemEx>.Instance.SendMessage(JPPHILIDLOJ.doodleBossApproach, null, null);
		DKHJHPCBNON("bossWarning");
	}

	public void GBBEPMCNJEP(PlatformJumpEnemy LMCLLHKLKJH)
	{
		if (LMCLLHKLKJH == null || LMCLLHKLKJH != LODFBGKBBNA || !PGAECNJKEOL.isBossPhase)
		{
			return;
		}
		if (PGAECNJKEOL == NDMDIHEJLJG.get_Item(NDMDIHEJLJG.Count - 1))
		{
			KLKIBCBFDBI();
			return;
		}
		for (int i = 0; i < NDMDIHEJLJG.Count; i++)
		{
			if (NDMDIHEJLJG.get_Item(i) == PGAECNJKEOL && i != NDMDIHEJLJG.Count - 1)
			{
				PGAECNJKEOL = NDMDIHEJLJG.get_Item(i + 1);
				MonoSingleton<PlatformJumpGenerator>.IMEHFOJFKKB.HCNOEAJFMHO();
				MonoSingleton<PlatformJumpGenerator>.IMEHFOJFKKB.NEBPBKDEKIM(PGAECNJKEOL);
				OCIOFJGKKHL();
				break;
			}
		}
	}

	private void PGOHMLMACIC()
	{
		if (!JNLDFCBEGEA)
		{
			JNLDFCBEGEA = true;
			IANDABMJLAB = true;
			mainCamera.transform.DOLocalMoveY(mainCamera.transform.localPosition.y - 失败演出镜头速度 * 失败演出持续时间, 失败演出持续时间);
			StartCoroutine(MGLIGANEKBH());
		}
	}

	public bool NANOAAGFEDJ()
	{
		return ANNNCADNMCM;
	}

	public void BCADCFKMANG()
	{
		KKGLODAICJM = false;
	}

	[IteratorStateMachine(typeof(NHKEFCGGOMG))]
	private IEnumerator MGLIGANEKBH()
	{
		//yield-return decompiler failed: Could not find currentField
		return new NHKEFCGGOMG(0)
		{
			_003C_003E4__this = this
		};
	}

	private void Start()
	{
		mainCamera = Camera.main;
		HBLOBPAKOPM();
		listPlatforms = new List<PlatformJumpPlatform>();
		listEnemy = new List<PlatformJumpEnemy>();
		PKGAIAEKGFJ = new List<PlatformJumpEnemy>();
		JFHNNANBGHB = new List<PlatformJumpPlatform>();
		dictEnemyCount = new Dictionary<int, int>();
		backgroundController.LPGHBBNLIFA();
		Singleton<MessageSystemEx>.Instance.AddListener(JPPHILIDLOJ.doodlePause, HJKBGIBHMPG);
		Singleton<MessageSystemEx>.Instance.AddListener(JPPHILIDLOJ.doodleFinishLevel, PGOHMLMACIC);
		Singleton<MessageSystemEx>.Instance.AddListener(1152u, IBDCOHPBJEK);
		player.NFABDGOPEDC(FHHFMHNMCJK);
		IELGCOLLLBM();
	}

	public void NAPJPMMFFEP()
	{
		FHLOPHOBDDD = true;
		KKGLODAICJM = false;
	}

	public void OKHLBHHHKOH()
	{
		OJJEANNOLNF();
		BCKCJFDEPOG();
	}

	private void HJKBGIBHMPG(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if ((bool)IHIJNGMLPPK.PGLIFEADPLM)
		{
			BFHPNFMMFLN = true;
		}
		else
		{
			BFHPNFMMFLN = false;
		}
	}

	public void EKBNBEAODNN()
	{
		ANNNCADNMCM = true;
	}

	private void LMCDCHPMPGE()
	{
		if (!PHCLGLONGDB)
		{
			float axisRaw = GFInput.GetAxisRaw("Horizontal");
			if (axisRaw > 0f)
			{
				DHAGIPEBMCK();
			}
			else
			{
				BCADCFKMANG();
			}
			if (axisRaw < 0f)
			{
				NAPJPMMFFEP();
			}
			else
			{
				ODOOMGNLDHG();
			}
			moveUp = false;
			moveDown = false;
			float axisRaw2 = GFInput.GetAxisRaw("Vertical");
			if (axisRaw2 > 0f)
			{
				moveUp = true;
			}
			if (axisRaw2 < 0f)
			{
				moveDown = true;
			}
			if (Input.GetKeyDown(KeyCode.Space))
			{
				ANNNCADNMCM = true;
			}
			if (Input.GetKeyUp(KeyCode.Space))
			{
				ANNNCADNMCM = false;
			}
		}
	}

	private void JKFJFENPKIE()
	{
		if (player.transform.position.y > mainCamera.transform.position.y)
		{
			mainCamera.transform.localPosition = mainCamera.transform.localPosition.CACCMFGNHCK(player.transform.position.y);
		}
	}

	public void ODOOMGNLDHG()
	{
		FHLOPHOBDDD = false;
	}

	[IteratorStateMachine(typeof(MGFLKIINLML))]
	private IEnumerator IIDMCOCODDB()
	{
		//yield-return decompiler failed: Could not find currentField
		return new MGFLKIINLML(0)
		{
			_003C_003E4__this = this
		};
	}

	public void DHMJEHGFGEF(Vector3 HIBJHKBGELE)
	{
		IDMNBJICGGD = false;
		shootBulletVector3 = default;
	}

	public void OCIOFJGKKHL()
	{
		KMAFDAPNMEC = true;
		player.MLIBHMINKJF();
		JCDAAJOMOEB = false;
		StartCoroutine(EJDNNJKNGAO());
	}

	public List<PlatformJumpPlatform> AKAHDBIILLL(int BGIDBEKAOGA)
	{
		List<PlatformJumpPlatform> list = new List<PlatformJumpPlatform>();
		for (int i = 0; i < listPlatforms.Count; i++)
		{
			if (listPlatforms.get_Item(i) != null && listPlatforms.get_Item(i).gameObject.activeSelf && listPlatforms.get_Item(i).data.type == BGIDBEKAOGA)
			{
				list.Add(listPlatforms.get_Item(i));
			}
		}
		return list;
	}

	public void MEOCHCLGACI(float PGJPKFFCIDB = 1f)
	{
		player.HBJNDJMDLIM(PGJPKFFCIDB);
	}

	public void DHAGIPEBMCK()
	{
		KKGLODAICJM = true;
		FHLOPHOBDDD = false;
	}

	public bool GAOCCNMCOEP()
	{
		return JNLDFCBEGEA;
	}

	private void NLAJPEPBMEL()
	{
		CFPDINLKEEA += (float)(currentHeight - lastHeight) * 高度得分;
		Singleton<MessageSystemEx>.Instance.SendMessage(JPPHILIDLOJ.doodleScore, (int)CFPDINLKEEA, null);
	}

	private void PGOHMLMACIC(DNJBEJGCEKM IHIJNGMLPPK)
	{
		LEHMMPOABBJ CS_0024_003C_003E8__locals6 = new LEHMMPOABBJ();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		Singleton<JKEBLMMGBBP>.Instance.COLOLCODGED();
		CS_0024_003C_003E8__locals6.isRecord = Singleton<GOLDJKONGCB>.Instance.MGOPBLGIHCE != 0 && (float)Singleton<GOLDJKONGCB>.Instance.MGOPBLGIHCE < CFPDINLKEEA;
		Singleton<JBNKCOEAHKC>.Instance.GCPBJEHIDJA((uint)CFPDINLKEEA, (int t) =>
		{
			CS_0024_003C_003E8__locals6._003C_003E4__this.DKHJHPCBNON("finishGame");
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(10004, new GOLDJKONGCB.KIMBKCCMALI((int)CS_0024_003C_003E8__locals6._003C_003E4__this.CFPDINLKEEA, CS_0024_003C_003E8__locals6.isRecord));
			if (t == -1000001)
			{
				Singleton<GOLDJKONGCB>.Instance.HMCFIEBKPBA((uint)CS_0024_003C_003E8__locals6._003C_003E4__this.CFPDINLKEEA);
			}
		});
	}

	public void GIKHJAFFMAE(PlatformJumpItem OIAPNLFMIFI)
	{
		player.effectItem.transform.position = OIAPNLFMIFI.transform.position;
		player.effectItem.gameObject.SetActive(value: false);
		player.effectItem.gameObject.SetActive(value: true);
	}

	public void EBFOMAAHKMO()
	{
		PHCLGLONGDB = true;
	}

	private void Update()
	{
		if (!FDOMJHFGINO)
		{
			GOOMJBJECGM();
		}
		if (BFHPNFMMFLN)
		{
			return;
		}
		if (KMAFDAPNMEC)
		{
			player.KDHGKJHDPLI();
		}
		else
		{
			if (DLDECACEJLM)
			{
				return;
			}
			if (!JNLDFCBEGEA)
			{
				LMCDCHPMPGE();
				player.KDHGKJHDPLI();
				JODNNFNIEPO();
				if (player.transform.position.y > (float)currentHeight)
				{
					lastHeight = currentHeight;
					currentHeight = (int)player.transform.position.y;
					NLAJPEPBMEL();
				}
				if (JKGDNKAHFFM)
				{
					IOENDHCPAAJ();
				}
				else
				{
					JKFJFENPKIE();
				}
			}
			else
			{
				player.transform.Translate(Vector3.down * Time.deltaTime * 失败演出镜头速度 * 0.85f);
			}
			if (player.immuneUntilFall)
			{
				BFPELLHLGIE += Time.deltaTime;
				if (BFPELLHLGIE > 0.1f)
				{
					OKHLBHHHKOH();
					BFPELLHLGIE = 0f;
				}
			}
			else if (!player.PLICIEIOBBE)
			{
				BFPELLHLGIE += Time.deltaTime;
				if (BFPELLHLGIE > 0.1f)
				{
					OKHLBHHHKOH();
					BFPELLHLGIE = 0f;
				}
			}
			backgroundController.ODKLNBBGFJN(mainCamera);
		}
	}

	public override void OnDestroy()
	{
		if (player != null)
		{
			player.OnDestroy();
		}
		Singleton<GOLDJKONGCB>.Instance.HIEEPMPIBJD();
		Singleton<MessageSystemEx>.Instance.RemoveListener(JPPHILIDLOJ.doodlePause, HJKBGIBHMPG);
		Singleton<MessageSystemEx>.Instance.RemoveListener(JPPHILIDLOJ.doodleFinishLevel, PGOHMLMACIC);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1152u, IBDCOHPBJEK);
		base.OnDestroy();
	}

	[IteratorStateMachine(typeof(FOFHHKMONIH))]
	private IEnumerator EJDNNJKNGAO()
	{
		//yield-return decompiler failed: Could not find currentField
		return new FOFHHKMONIH(0)
		{
			_003C_003E4__this = this
		};
	}

	private void OJJEANNOLNF()
	{
		Vector3 vector = mainCamera.ScreenToWorldPoint(Vector3.zero);
		for (int i = 0; i < listPlatforms.Count; i++)
		{
			if (listPlatforms.get_Item(i).transform.position.y < vector.y)
			{
				JFHNNANBGHB.Add(listPlatforms.get_Item(i));
			}
		}
		for (int j = 0; j < JFHNNANBGHB.Count; j++)
		{
			JFHNNANBGHB.get_Item(j).GEGMMJHKJMP(KOIOGLNOFPH: true);
		}
		JFHNNANBGHB.Clear();
		for (int k = 0; k < listEnemy.Count; k++)
		{
			if (listEnemy.get_Item(k).transform.position.y < vector.y)
			{
				PKGAIAEKGFJ.Add(listEnemy.get_Item(k));
			}
		}
		for (int l = 0; l < PKGAIAEKGFJ.Count; l++)
		{
			PKGAIAEKGFJ.get_Item(l).ICNEAHCIBDP();
		}
		PKGAIAEKGFJ.Clear();
	}
}
