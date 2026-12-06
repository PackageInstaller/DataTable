using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using UnityEngine;

namespace LobbyMinigame.PlatformJump;

public class LobbyPlatformJumpItem : LobbyPlatformJumpObjBase
{
	[CompilerGenerated]
	private sealed class IBCBPGCDNEJ : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public LobbyPlatformJumpItem _003C_003E4__this;

		public bool isShow;

		public LobbyPlatformJumpItemData data;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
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

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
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

		[DebuggerHidden]
		public IBCBPGCDNEJ(int _003C_003E1__state)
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
			LobbyPlatformJumpItem lobbyPlatformJumpItem = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				lobbyPlatformJumpItem.effectTrap.SetActive(value: false);
				lobbyPlatformJumpItem.effectCoin.SetActive(value: false);
				lobbyPlatformJumpItem.effectCoinCollect.SetActive(value: false);
				lobbyPlatformJumpItem.effectThornStart.SetActive(value: false);
				lobbyPlatformJumpItem.effectThornOver.SetActive(value: false);
				if (isShow)
				{
					lobbyPlatformJumpItem.effectTrap.SetActive(data.name == "item_random" || data.name == "item_trap");
					lobbyPlatformJumpItem.effectCoin.SetActive(data.name == "item_coin");
					break;
				}
				if (data.name == "item_coin")
				{
					lobbyPlatformJumpItem.effectCoin.SetActive(value: false);
					lobbyPlatformJumpItem.effectCoinCollect.SetActive(value: true);
					CGBMGEDJEOK.HOJGFFBKCPA(1020588);
					if (data.name == "item_coin" && !MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.player.CHCIHPGGIOJ)
					{
						MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.player.ONFABODHNDI();
					}
					lobbyPlatformJumpItem.KKOIANBFKKA();
					break;
				}
				if (data.name == "item_trap")
				{
					if (lobbyPlatformJumpItem.itemSprite != null)
					{
						lobbyPlatformJumpItem.itemSprite.sprite = null;
					}
					lobbyPlatformJumpItem.effectThornStart.SetActive(value: false);
					lobbyPlatformJumpItem.effectThornOver.SetActive(value: true);
					_003C_003E2__current = new WaitForSeconds(1f);
					_003C_003E1__state = 1;
					return true;
				}
				lobbyPlatformJumpItem.KKOIANBFKKA(JBJGCAABFIN: true);
				break;
			case 1:
				_003C_003E1__state = -1;
				lobbyPlatformJumpItem.KKOIANBFKKA();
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
	private sealed class PGEOENMLOAH : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public LobbyPlatformJumpItem _003C_003E4__this;

		public Transform targetTransform;

		private Vector3 _003CstartPosition_003E5__2;

		private float _003CelapsedTime_003E5__3;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				switch ((int)/*Error near IL_0007: Stack underflow*/)
				{
				default:
					/*Error: End of method reached without returning.*/;
				}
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
				switch ((int)/*Error near IL_0007: Stack underflow*/)
				{
				default:
					/*Error: End of method reached without returning.*/;
				}
			}
		}

		[DebuggerHidden]
		public PGEOENMLOAH(int _003C_003E1__state)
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
			LobbyPlatformJumpItem lobbyPlatformJumpItem = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				lobbyPlatformJumpItem.ALPMAKPEBCO = true;
				if (lobbyPlatformJumpItem.DMLAAAJAFLL.name == "item_coin")
				{
					lobbyPlatformJumpItem.effectCoin.SetActive(value: false);
					lobbyPlatformJumpItem.effectCoinCollect.SetActive(value: true);
				}
				_003CstartPosition_003E5__2 = lobbyPlatformJumpItem.transform.position;
				_003CelapsedTime_003E5__3 = 0f;
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (_003CelapsedTime_003E5__3 < 0.5f)
			{
				lobbyPlatformJumpItem.transform.position = Vector3.Lerp(_003CstartPosition_003E5__2, targetTransform.position, _003CelapsedTime_003E5__3 / 0.5f);
				_003CelapsedTime_003E5__3 += Time.deltaTime;
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			lobbyPlatformJumpItem.transform.position = targetTransform.position;
			lobbyPlatformJumpItem.FMGADGOEIGD();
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

	public Sprite[] sprites;

	public SpriteRenderer itemSprite;

	[Header("特效")]
	public GameObject effectTrap;

	public GameObject effectCoin;

	public GameObject effectCoinCollect;

	public GameObject effectThornStart;

	public GameObject effectThornOver;

	private LobbyPlatformJumpItemData DMDHNFMPFJG;

	private HAEAMGPOLGF HCPOADIFHII;

	private LobbyPlatformJumpPlatform NMMILDIJDLE;

	private bool JLDANEKNAAH;

	private bool PGOFDIGMGAF;

	public bool isRandomBuff;

	private bool NKDOGDLLCNP;

	private bool ALPMAKPEBCO;

	private LobbyPlatformJumpItemData DMLAAAJAFLL;

	private Coroutine LNLGGJCAMAI;

	internal void AGBIEHDPONB(LobbyPlatformJumpPlatform NMMILDIJDLE, LobbyPlatformJumpItemData OEDJAIAEONJ)
	{
		this.NMMILDIJDLE = NMMILDIJDLE;
		JLDANEKNAAH = true;
		gameObject.SetActive(value: true);
		DMLAAAJAFLL = OEDJAIAEONJ;
		AAJALCNGMLK(OEDJAIAEONJ);
	}

	[IteratorStateMachine(typeof(PGEOENMLOAH))]
	private IEnumerator EGOOAKCIDPM(Transform PHNHENOECNH)
	{
		//yield-return decompiler failed: Could not find currentField
		return new PGEOENMLOAH(0)
		{
			_003C_003E4__this = this,
			targetTransform = PHNHENOECNH
		};
	}

	public void KKOIANBFKKA(bool JBJGCAABFIN = false)
	{
		if (LNLGGJCAMAI != null)
		{
			StopCoroutine(LNLGGJCAMAI);
			LNLGGJCAMAI = null;
		}
		ALPMAKPEBCO = false;
		PGOFDIGMGAF = false;
		isRandomBuff = false;
		NKDOGDLLCNP = false;
		NMMILDIJDLE.PNNEKGCJJBJ(null);
		JLDANEKNAAH = false;
		effectTrap.SetActive(value: false);
		effectCoin.SetActive(value: false);
		effectCoinCollect.SetActive(value: false);
		effectThornStart.SetActive(value: false);
		effectThornOver.SetActive(value: false);
		gameObject.SetActive(value: false);
		if (JBJGCAABFIN)
		{
			MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.GIKHJAFFMAE(this);
		}
		MonoSingleton<LobbyPlatformJumpGenerator>.IMEHFOJFKKB.BCBFIPBDBGO("item", gameObject);
	}

	public void MIJIAMFGIAD(Transform PHNHENOECNH)
	{
		ALPMAKPEBCO = true;
		DOTween.To(() =>
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xBB*/;
		}, (Vector3 MDLJCPCEJCM) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xBE*/;
		}, PHNHENOECNH.position, 0.5f).onComplete = () =>
		{
			FMGADGOEIGD();
		};
	}

	private bool MCFLHKMELIN()
	{
		Vector3 position = MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.player.transform.position;
		float num = HCPOADIFHII.LLIOGNBOHNG * HCPOADIFHII.LLIOGNBOHNG;
		if ((transform.position - position).sqrMagnitude <= num)
		{
			return true;
		}
		return false;
	}

	public void DJDBEGBMINA(Transform PHNHENOECNH)
	{
		if (LNLGGJCAMAI != null)
		{
			StopCoroutine(LNLGGJCAMAI);
			LNLGGJCAMAI = null;
		}
		LNLGGJCAMAI = StartCoroutine(EGOOAKCIDPM(PHNHENOECNH));
	}

	public bool ONLLMFIIIIN()
	{
		return DMDHNFMPFJG.id == 10106;
	}

	[CompilerGenerated]
	private Vector3 JEGMBOOIMOH()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xBB*/;
	}

	private void FMGADGOEIGD()
	{
		if (JLDANEKNAAH)
		{
			JLDANEKNAAH = false;
			Singleton<CELCHKNHOEB>.Instance.NHEBMJCDOLP(MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.BHNPCHELIPH(), (uint)DMDHNFMPFJG.id, 1u);
			MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.player.DCKOBNKKBMK(DMDHNFMPFJG);
			LJAFABMFNCA();
			StartCoroutine(DAKFNAOEPEO(DMLAAAJAFLL, JMIBAFKJDJF: false));
		}
	}

	[CompilerGenerated]
	private void CKGCOFELLEM()
	{
		FMGADGOEIGD();
	}

	protected override void LKOLLIOIEBI()
	{
		if (!isRandomBuff && !NKDOGDLLCNP)
		{
			return;
		}
		base.LKOLLIOIEBI();
		if (DMLAAAJAFLL.name == "item_random" && MCFLHKMELIN())
		{
			isRandomBuff = false;
			LobbyPlatformJumpItemData dMLAAAJAFLL = MonoSingleton<LobbyPlatformJumpGenerator>.IMEHFOJFKKB.AINIABHIFIP(new List<uint> { 7u, 6u });
			AAJALCNGMLK(dMLAAAJAFLL);
		}
		if (DMLAAAJAFLL.name == "item_trap" && MCFLHKMELIN())
		{
			NKDOGDLLCNP = false;
			if (itemSprite != null)
			{
				itemSprite.sprite = sprites[11];
			}
			effectTrap.SetActive(value: false);
			effectTrap.SetActive(value: false);
			effectThornStart.SetActive(value: true);
		}
	}

	protected override void LPGHBBNLIFA()
	{
		base.LPGHBBNLIFA();
	}

	protected override void MOGPIFJAKJG()
	{
		base.MOGPIFJAKJG();
		if (!ALPMAKPEBCO)
		{
			if (PGOFDIGMGAF && MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.JDGAPECILKB)
			{
				FMGADGOEIGD();
			}
			else if (!PGOFDIGMGAF)
			{
				FMGADGOEIGD();
			}
		}
	}

	private void AAJALCNGMLK(LobbyPlatformJumpItemData DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL == null)
		{
			return;
		}
		ALPMAKPEBCO = false;
		DMDHNFMPFJG = DMLAAAJAFLL;
		if (DMDHNFMPFJG.buffId == 0)
		{
			HCPOADIFHII = null;
		}
		else
		{
			HCPOADIFHII = LKPKEOCIFAI.NIHCJMBOGJN.GetDataById(DMDHNFMPFJG.buffId);
		}
		isRandomBuff = false;
		NKDOGDLLCNP = false;
		if (HCPOADIFHII != null && HCPOADIFHII.BJHIGAPDGBP == 7)
		{
			isRandomBuff = true;
		}
		if (HCPOADIFHII != null && HCPOADIFHII.BJHIGAPDGBP == 6)
		{
			NKDOGDLLCNP = true;
		}
		if (itemSprite != null)
		{
			if (OBGAFFFDNKF(DMLAAAJAFLL.name) != -1)
			{
				itemSprite.sprite = sprites[OBGAFFFDNKF(DMLAAAJAFLL.name)];
			}
			else
			{
				itemSprite.sprite = null;
			}
		}
		PGOFDIGMGAF = DMLAAAJAFLL.decendOnly;
		StartCoroutine(DAKFNAOEPEO(DMLAAAJAFLL, JMIBAFKJDJF: true));
	}

	public int OBGAFFFDNKF(string LOFOELMBDBM)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			if (checked((uint)/*Error near IL_0003: Stack underflow*/) == 0)
			{
				if (/*Error near IL_000a: Stack underflow*/ <= /*Error near IL_000a: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = /*Error near IL_000b: Stack underflow*/| /*Error near IL_000b: Stack underflow*/;
				/*Error near IL_000b: Unknown opcode: 0xF6*/;
			}
			_003F val = /*Error near IL_0037: Stack underflow*/% /*Error near IL_0037: Stack underflow*/;
			_ = null;
			/*Error near IL_0038: stloc 1 (out-of-bounds)*/;
			((object[])/*Error near IL_003a: Stack underflow*/)[/*Error near IL_003a: Stack underflow*/] = (object)val;
			/*Error near IL_003a: Invalid branch target*/;
		}
		/*Error near IL_0012: Unknown opcode: 0xF1*/;
	}

	private void LJAFABMFNCA()
	{
		if (DMLAAAJAFLL.name == "item_sensor")
		{
			CGBMGEDJEOK.HOJGFFBKCPA(1020592);
		}
	}

	[IteratorStateMachine(typeof(IBCBPGCDNEJ))]
	private IEnumerator DAKFNAOEPEO(LobbyPlatformJumpItemData DMLAAAJAFLL, bool JMIBAFKJDJF)
	{
		//yield-return decompiler failed: Could not find currentField
		return new IBCBPGCDNEJ(0)
		{
			_003C_003E4__this = this,
			data = DMLAAAJAFLL,
			isShow = JMIBAFKJDJF
		};
	}

	[CompilerGenerated]
	private void FCFIMLIFDNK(Vector3 MDLJCPCEJCM)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xBE*/;
	}
}
