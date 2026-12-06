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

namespace LobbyMinigame.PlatformJump;

public class LobbyPlatformJumpGameController : MonoSingleton<LobbyPlatformJumpGameController>
{
	[CompilerGenerated]
	private sealed class MGADHENNHAG : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public LobbyPlatformJumpGameController _003C_003E4__this;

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
		public MGADHENNHAG(int _003C_003E1__state)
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
			LobbyPlatformJumpGameController lobbyPlatformJumpGameController = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = new WaitForSeconds(lobbyPlatformJumpGameController.失败演出持续时间);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				Singleton<MessageSystemEx>.Instance.SendMessage(JPPHILIDLOJ.doodleFinishLevel, lobbyPlatformJumpGameController.CFPDINLKEEA, null);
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
	private sealed class AFJJMJFMPMF : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public LobbyPlatformJumpGameController _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xED*/;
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
				/*Error near IL_0002: Unknown opcode: 0xED*/;
			}
		}

		[DebuggerHidden]
		public AFJJMJFMPMF(int _003C_003E1__state)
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
			LobbyPlatformJumpGameController lobbyPlatformJumpGameController = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = new WaitForSeconds(lobbyPlatformJumpGameController.boss胜利转场时间);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				Singleton<MessageSystemEx>.Instance.SendMessage(JPPHILIDLOJ.doodleFinishLevel, lobbyPlatformJumpGameController.CFPDINLKEEA, null);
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
	private sealed class JFHGKMGDALI : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public LobbyPlatformJumpGameController _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Invalid metadata token for ldtoken instruction.*/;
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
				/*Error near IL_0002: Invalid metadata token for ldtoken instruction.*/;
			}
		}

		[DebuggerHidden]
		public JFHGKMGDALI(int _003C_003E1__state)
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
			LobbyPlatformJumpGameController lobbyPlatformJumpGameController = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				int num2 = lobbyPlatformJumpGameController.初始生成跳板数量 - lobbyPlatformJumpGameController.listPlatforms.Count - lobbyPlatformJumpGameController.listEnemy.Count;
				for (int i = 0; i < num2; i++)
				{
					MonoSingleton<LobbyPlatformJumpGenerator>.IMEHFOJFKKB.GNEPCPGMMEH(i == 0, i <= 5);
				}
				_003C_003E2__current = new WaitForSeconds(0.5f);
				_003C_003E1__state = 1;
				return true;
			}
			case 1:
				_003C_003E1__state = -1;
				lobbyPlatformJumpGameController.KMAFDAPNMEC = false;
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
	private sealed class HOEDJEEIBOB
	{
		public LobbyPlatformJumpGameController _003C_003E4__this;

		public bool isRecord;

		internal void LBBBOCAPKNC(int t)
		{
			_003C_003E4__this.DKHJHPCBNON("finishGame");
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(40058, new CELCHKNHOEB.FJKJHKNCNAD((int)_003C_003E4__this.CFPDINLKEEA, isRecord));
			if (t == -1000001)
			{
				Singleton<CELCHKNHOEB>.Instance.HMCFIEBKPBA((uint)_003C_003E4__this.CFPDINLKEEA);
			}
		}

		public HOEDJEEIBOB()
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
	public LobbyPlatformJumpPlayerController player;

	[HideInInspector]
	public List<LobbyPlatformJumpPlatform> listPlatforms;

	private List<LobbyPlatformJumpPlatform> JFHNNANBGHB;

	[HideInInspector]
	public List<LobbyPlatformJumpEnemy> listEnemy;

	private List<LobbyPlatformJumpEnemy> PKGAIAEKGFJ;

	public Dictionary<int, int> dictEnemyCount;

	[HideInInspector]
	public int lastHeight;

	[HideInInspector]
	public int currentHeight;

	public int startingHeight;

	public Camera mainCamera;

	public LobbyPlatformJumpBackgroundController backgroundController;

	private float INJOGKKOBAK;

	private bool DLDECACEJLM;

	private bool JNLDFCBEGEA = true;

	private bool IANDABMJLAB;

	private float FHFGPDEEAFJ;

	private float BFPELLHLGIE;

	private LobbyPlatformJumpLevelData PGAECNJKEOL;

	private LobbyPlatformJumpEnemy LODFBGKBBNA;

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

	private AOGLCHJDKLP FHHFMHNMCJK;

	private bool FHLOPHOBDDD;

	private bool KKGLODAICJM;

	private bool ANNNCADNMCM;

	private bool IDMNBJICGGD;

	public Vector3 shootBulletVector3;

	public List<LobbyPlatformJumpLevelData> NDMDIHEJLJG => FHHFMHNMCJK.NDMDIHEJLJG;

	public List<PlatformJumpPlatformData> JALNGFKPLBL => FHHFMHNMCJK.JALNGFKPLBL;

	public List<LobbyPlatformJumpItemData> FCKAPEBPDPN => FHHFMHNMCJK.FCKAPEBPDPN;

	public List<LobbyPlatformJumpEnemyData> AINOPPLJECJ => FHHFMHNMCJK.AINOPPLJECJ;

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

	[IteratorStateMachine(typeof(MGADHENNHAG))]
	private IEnumerator MGLIGANEKBH()
	{
		//yield-return decompiler failed: Could not find currentField
		return new MGADHENNHAG(0)
		{
			_003C_003E4__this = this
		};
	}

	private void PGOHMLMACIC(DNJBEJGCEKM IHIJNGMLPPK)
	{
		HOEDJEEIBOB CS_0024_003C_003E8__locals6 = new HOEDJEEIBOB();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		Singleton<FLBKGAJOIPH>.Instance.COLOLCODGED();
		CS_0024_003C_003E8__locals6.isRecord = Singleton<CELCHKNHOEB>.Instance.MGOPBLGIHCE != 0 && (float)Singleton<CELCHKNHOEB>.Instance.MGOPBLGIHCE < CFPDINLKEEA;
		Singleton<NBKALKLCGJC>.Instance.GCPBJEHIDJA((uint)CFPDINLKEEA, (int t) =>
		{
			CS_0024_003C_003E8__locals6._003C_003E4__this.DKHJHPCBNON("finishGame");
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(40058, new CELCHKNHOEB.FJKJHKNCNAD((int)CS_0024_003C_003E8__locals6._003C_003E4__this.CFPDINLKEEA, CS_0024_003C_003E8__locals6.isRecord));
			if (t == -1000001)
			{
				Singleton<CELCHKNHOEB>.Instance.HMCFIEBKPBA((uint)CS_0024_003C_003E8__locals6._003C_003E4__this.CFPDINLKEEA);
			}
		});
	}

	public void OCIOFJGKKHL()
	{
		KMAFDAPNMEC = true;
		player.MLIBHMINKJF();
		JCDAAJOMOEB = false;
		StartCoroutine(EJDNNJKNGAO());
	}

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

	public void GIKHJAFFMAE(LobbyPlatformJumpItem OIAPNLFMIFI)
	{
		player.effectItem.transform.position = OIAPNLFMIFI.transform.position;
		player.effectItem.gameObject.SetActive(value: false);
		player.effectItem.gameObject.SetActive(value: true);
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

	[IteratorStateMachine(typeof(AFJJMJFMPMF))]
	private IEnumerator IIDMCOCODDB()
	{
		//yield-return decompiler failed: Could not find currentField
		return new AFJJMJFMPMF(0)
		{
			_003C_003E4__this = this
		};
	}

	public void GBBEPMCNJEP(LobbyPlatformJumpEnemy LMCLLHKLKJH)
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
				MonoSingleton<LobbyPlatformJumpGenerator>.IMEHFOJFKKB.HCNOEAJFMHO();
				MonoSingleton<LobbyPlatformJumpGenerator>.IMEHFOJFKKB.NEBPBKDEKIM(PGAECNJKEOL);
				OCIOFJGKKHL();
				break;
			}
		}
	}

	public void NDKDKNPIMDO(LobbyPlatformJumpEnemy LMCLLHKLKJH)
	{
		LODFBGKBBNA = LMCLLHKLKJH;
		Singleton<MessageSystemEx>.Instance.SendMessage(JPPHILIDLOJ.doodleBossApproach, null, null);
		DKHJHPCBNON("bossWarning");
	}

	public void PMOGJAMIGLD()
	{
		ANNNCADNMCM = false;
	}

	public void DHAGIPEBMCK()
	{
		KKGLODAICJM = true;
		FHLOPHOBDDD = false;
	}

	public void FBHKMGDCKKC()
	{
		PGOHMLMACIC();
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

	public override void OnDestroy()
	{
		if (player != null)
		{
			player.OnDestroy();
		}
		Singleton<CELCHKNHOEB>.Instance.HIEEPMPIBJD();
		Singleton<MessageSystemEx>.Instance.RemoveListener(JPPHILIDLOJ.doodlePause, HJKBGIBHMPG);
		Singleton<MessageSystemEx>.Instance.RemoveListener(JPPHILIDLOJ.doodleFinishLevel, PGOHMLMACIC);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1152u, IBDCOHPBJEK);
		base.OnDestroy();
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

	[IteratorStateMachine(typeof(JFHGKMGDALI))]
	private IEnumerator EJDNNJKNGAO()
	{
		//yield-return decompiler failed: Could not find currentField
		return new JFHGKMGDALI(0)
		{
			_003C_003E4__this = this
		};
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
		MonoSingleton<LobbyPlatformJumpGenerator>.IMEHFOJFKKB.LPGHBBNLIFA(PGAECNJKEOL);
		MonoSingleton<LobbyPlatformJumpGenerator>.IMEHFOJFKKB.CENIAMCNLJM();
		player.ANAIJEGFJFN();
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyDoodleJumpMainPanel);
	}

	private void KLKIBCBFDBI()
	{
		DLDECACEJLM = true;
		StartCoroutine(IIDMCOCODDB());
	}

	private void NLAJPEPBMEL()
	{
		CFPDINLKEEA += (float)(currentHeight - lastHeight) * 高度得分;
		Singleton<MessageSystemEx>.Instance.SendMessage(JPPHILIDLOJ.doodleScore, (int)CFPDINLKEEA, null);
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

	public void NLAJPEPBMEL(int IMBDBDFDNLH)
	{
		CFPDINLKEEA += IMBDBDFDNLH;
		Singleton<MessageSystemEx>.Instance.SendMessage(JPPHILIDLOJ.doodleScore, (int)CFPDINLKEEA, null);
		Singleton<MessageSystemEx>.Instance.SendMessage(JPPHILIDLOJ.doodleItem, IMBDBDFDNLH, null);
	}

	public List<LobbyPlatformJumpPlatform> AKAHDBIILLL(int BGIDBEKAOGA)
	{
		List<LobbyPlatformJumpPlatform> list = new List<LobbyPlatformJumpPlatform>();
		for (int i = 0; i < listPlatforms.Count; i++)
		{
			if (listPlatforms.get_Item(i) != null && listPlatforms.get_Item(i).gameObject.activeSelf && listPlatforms.get_Item(i).data.type == BGIDBEKAOGA)
			{
				list.Add(listPlatforms.get_Item(i));
			}
		}
		return list;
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
				MonoSingleton<LobbyPlatformJumpGenerator>.IMEHFOJFKKB.NEBPBKDEKIM(PGAECNJKEOL);
				break;
			}
		}
	}

	public bool NANOAAGFEDJ()
	{
		return ANNNCADNMCM;
	}

	private void HBLOBPAKOPM()
	{
		FHHFMHNMCJK = new AOGLCHJDKLP();
		FHHFMHNMCJK.LPGHBBNLIFA();
		左侧边界 = -FHHFMHNMCJK.AAOHBNFKMJI;
		右侧边界 = FHHFMHNMCJK.AAOHBNFKMJI;
	}

	public void EKBNBEAODNN()
	{
		ANNNCADNMCM = true;
	}

	private void JKFJFENPKIE()
	{
		if (player.transform.position.y > mainCamera.transform.position.y)
		{
			mainCamera.transform.localPosition = mainCamera.transform.localPosition.CACCMFGNHCK(player.transform.position.y);
		}
	}

	public void NAPJPMMFFEP()
	{
		FHLOPHOBDDD = true;
		KKGLODAICJM = false;
	}

	public void ODOOMGNLDHG()
	{
		FHLOPHOBDDD = false;
	}

	public uint BHNPCHELIPH()
	{
		return PGAECNJKEOL.level_environment;
	}

	public void BCADCFKMANG()
	{
		KKGLODAICJM = false;
	}

	private void Start()
	{
		mainCamera = Camera.main;
		HBLOBPAKOPM();
		listPlatforms = new List<LobbyPlatformJumpPlatform>();
		listEnemy = new List<LobbyPlatformJumpEnemy>();
		PKGAIAEKGFJ = new List<LobbyPlatformJumpEnemy>();
		JFHNNANBGHB = new List<LobbyPlatformJumpPlatform>();
		dictEnemyCount = new Dictionary<int, int>();
		backgroundController.LPGHBBNLIFA();
		Singleton<MessageSystemEx>.Instance.AddListener(JPPHILIDLOJ.doodlePause, HJKBGIBHMPG);
		Singleton<MessageSystemEx>.Instance.AddListener(JPPHILIDLOJ.doodleFinishLevel, PGOHMLMACIC);
		Singleton<MessageSystemEx>.Instance.AddListener(1152u, IBDCOHPBJEK);
		player.NFABDGOPEDC(FHHFMHNMCJK);
		IELGCOLLLBM();
	}

	private void IBDCOHPBJEK(DNJBEJGCEKM IHIJNGMLPPK)
	{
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

	public void JNCFLLOHLFH()
	{
		PHCLGLONGDB = false;
	}

	public void KDAEKOFKJBC(Vector3 HIBJHKBGELE)
	{
		IDMNBJICGGD = true;
		shootBulletVector3 = HIBJHKBGELE;
	}

	public bool GAOCCNMCOEP()
	{
		return JNLDFCBEGEA;
	}

	public void MEOCHCLGACI(float PGJPKFFCIDB = 1f)
	{
		player.HBJNDJMDLIM(PGJPKFFCIDB);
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

	public bool MKKBGFEOMCK(out bool OCIDBBHAIGP)
	{
		OCIDBBHAIGP = FHLOPHOBDDD;
		if (!FHLOPHOBDDD && !KKGLODAICJM)
		{
			return false;
		}
		return true;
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

	public void OKHLBHHHKOH()
	{
		OJJEANNOLNF();
		BCKCJFDEPOG();
	}

	private void FixedUpdate()
	{
		if (!BFHPNFMMFLN && !KMAFDAPNMEC && !DLDECACEJLM && !JNLDFCBEGEA)
		{
			player.JMGJMEPDLII();
		}
	}

	public void EBFOMAAHKMO()
	{
		PHCLGLONGDB = true;
	}

	public void DHMJEHGFGEF(Vector3 HIBJHKBGELE)
	{
		IDMNBJICGGD = false;
		shootBulletVector3 = default;
	}
}
