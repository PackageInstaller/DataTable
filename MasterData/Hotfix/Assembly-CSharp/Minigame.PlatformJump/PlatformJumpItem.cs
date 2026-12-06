using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using UnityEngine;

namespace Minigame.PlatformJump;

public class PlatformJumpItem : PlatformJumpObjBase
{
	[CompilerGenerated]
	private sealed class EIOAIEJHJCD : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PlatformJumpItem _003C_003E4__this;

		public bool isShow;

		public PlatformJumpItemData data;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Invalid branch target*/;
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
				/*Error near IL_0002: Invalid branch target*/;
			}
		}

		[DebuggerHidden]
		public EIOAIEJHJCD(int _003C_003E1__state)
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
			PlatformJumpItem platformJumpItem = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				platformJumpItem.effectTrap.SetActive(value: false);
				platformJumpItem.effectCoin.SetActive(value: false);
				platformJumpItem.effectCoinCollect.SetActive(value: false);
				platformJumpItem.effectThornStart.SetActive(value: false);
				platformJumpItem.effectThornOver.SetActive(value: false);
				if (isShow)
				{
					platformJumpItem.effectTrap.SetActive(data.name == "item_random" || data.name == "item_trap");
					platformJumpItem.effectCoin.SetActive(data.name == "item_coin");
					break;
				}
				if (data.name == "item_coin")
				{
					platformJumpItem.effectCoin.SetActive(value: false);
					platformJumpItem.effectCoinCollect.SetActive(value: true);
					CGBMGEDJEOK.HOJGFFBKCPA(1020588);
					if (data.name == "item_coin" && !MonoSingleton<PlatformJumpGameController>.IMEHFOJFKKB.player.CHCIHPGGIOJ)
					{
						MonoSingleton<PlatformJumpGameController>.IMEHFOJFKKB.player.ONFABODHNDI();
					}
					platformJumpItem.KKOIANBFKKA();
					break;
				}
				if (data.name == "item_trap")
				{
					if (platformJumpItem.itemSprite != null)
					{
						platformJumpItem.itemSprite.sprite = null;
					}
					platformJumpItem.effectThornStart.SetActive(value: false);
					platformJumpItem.effectThornOver.SetActive(value: true);
					_003C_003E2__current = new WaitForSeconds(1f);
					_003C_003E1__state = 1;
					return true;
				}
				platformJumpItem.KKOIANBFKKA(JBJGCAABFIN: true);
				break;
			case 1:
				_003C_003E1__state = -1;
				platformJumpItem.KKOIANBFKKA();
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
	private sealed class NPJBCGFFHFB : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PlatformJumpItem _003C_003E4__this;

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
				if (!float.IsFinite(/*Error near IL_0003: Stack underflow*/))
				{
					throw new ArithmeticException();
				}
				/*Error near IL_0003: Read out of bounds.*/;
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
				if (!float.IsFinite(/*Error near IL_0003: Stack underflow*/))
				{
					throw new ArithmeticException();
				}
				/*Error near IL_0003: Read out of bounds.*/;
			}
		}

		[DebuggerHidden]
		public NPJBCGFFHFB(int _003C_003E1__state)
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
			PlatformJumpItem platformJumpItem = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				platformJumpItem.ALPMAKPEBCO = true;
				if (platformJumpItem.DMLAAAJAFLL.name == "item_coin")
				{
					platformJumpItem.effectCoin.SetActive(value: false);
					platformJumpItem.effectCoinCollect.SetActive(value: true);
				}
				_003CstartPosition_003E5__2 = platformJumpItem.transform.position;
				_003CelapsedTime_003E5__3 = 0f;
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (_003CelapsedTime_003E5__3 < 0.5f)
			{
				platformJumpItem.transform.position = Vector3.Lerp(_003CstartPosition_003E5__2, targetTransform.position, _003CelapsedTime_003E5__3 / 0.5f);
				_003CelapsedTime_003E5__3 += Time.deltaTime;
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			platformJumpItem.transform.position = targetTransform.position;
			platformJumpItem.FMGADGOEIGD();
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

	private PlatformJumpItemData DMDHNFMPFJG;

	private LJNCHKEKLEG HCPOADIFHII;

	private PlatformJumpPlatform NMMILDIJDLE;

	private bool JLDANEKNAAH;

	private bool PGOFDIGMGAF;

	public bool isRandomBuff;

	private bool NKDOGDLLCNP;

	private bool ALPMAKPEBCO;

	private PlatformJumpItemData DMLAAAJAFLL;

	private Coroutine LNLGGJCAMAI;

	internal void AGBIEHDPONB(PlatformJumpPlatform NMMILDIJDLE, PlatformJumpItemData OEDJAIAEONJ)
	{
		this.NMMILDIJDLE = NMMILDIJDLE;
		JLDANEKNAAH = true;
		gameObject.SetActive(value: true);
		DMLAAAJAFLL = OEDJAIAEONJ;
		AAJALCNGMLK(OEDJAIAEONJ);
	}

	[IteratorStateMachine(typeof(EIOAIEJHJCD))]
	private IEnumerator DAKFNAOEPEO(PlatformJumpItemData DMLAAAJAFLL, bool JMIBAFKJDJF)
	{
		//yield-return decompiler failed: Could not find currentField
		return new EIOAIEJHJCD(0)
		{
			_003C_003E4__this = this,
			data = DMLAAAJAFLL,
			isShow = JMIBAFKJDJF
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
			MonoSingleton<PlatformJumpGameController>.IMEHFOJFKKB.GIKHJAFFMAE(this);
		}
		MonoSingleton<PlatformJumpGenerator>.IMEHFOJFKKB.BCBFIPBDBGO("item", gameObject);
	}

	private bool MCFLHKMELIN()
	{
		Vector3 position = MonoSingleton<PlatformJumpGameController>.IMEHFOJFKKB.player.transform.position;
		float num = HCPOADIFHII.LLIOGNBOHNG * HCPOADIFHII.LLIOGNBOHNG;
		if ((transform.position - position).sqrMagnitude <= num)
		{
			return true;
		}
		return false;
	}

	private void LJAFABMFNCA()
	{
		if (DMLAAAJAFLL.name == "item_sensor")
		{
			CGBMGEDJEOK.HOJGFFBKCPA(1020592);
		}
	}

	protected override void MOGPIFJAKJG()
	{
		base.MOGPIFJAKJG();
		if (!ALPMAKPEBCO)
		{
			if (PGOFDIGMGAF && MonoSingleton<PlatformJumpGameController>.IMEHFOJFKKB.JDGAPECILKB)
			{
				FMGADGOEIGD();
			}
			else if (!PGOFDIGMGAF)
			{
				FMGADGOEIGD();
			}
		}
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

	private void AAJALCNGMLK(PlatformJumpItemData DMLAAAJAFLL)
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
			HCPOADIFHII = LKPKEOCIFAI.OEMFKMDNNHM.GetDataById(DMDHNFMPFJG.buffId);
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

	[CompilerGenerated]
	private Vector3 JEGMBOOIMOH()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xBB*/;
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

	private void FMGADGOEIGD()
	{
		if (JLDANEKNAAH)
		{
			JLDANEKNAAH = false;
			if (Singleton<GOLDJKONGCB>.Instance.DNIFBOPGFDC.ContainsKey((uint)DMDHNFMPFJG.id))
			{
				Singleton<GOLDJKONGCB>.Instance.DNIFBOPGFDC[(uint)DMDHNFMPFJG.id]++;
			}
			else
			{
				Singleton<GOLDJKONGCB>.Instance.DNIFBOPGFDC.Add((uint)DMDHNFMPFJG.id, 1u);
			}
			MonoSingleton<PlatformJumpGameController>.IMEHFOJFKKB.player.DCKOBNKKBMK(DMDHNFMPFJG);
			LJAFABMFNCA();
			StartCoroutine(DAKFNAOEPEO(DMLAAAJAFLL, JMIBAFKJDJF: false));
		}
	}

	protected override void LPGHBBNLIFA()
	{
		base.LPGHBBNLIFA();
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
			PlatformJumpItemData dMLAAAJAFLL = MonoSingleton<PlatformJumpGenerator>.IMEHFOJFKKB.AINIABHIFIP(new List<uint> { 7u, 6u });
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

	public bool ONLLMFIIIIN()
	{
		return DMDHNFMPFJG.id == 10106;
	}

	[IteratorStateMachine(typeof(NPJBCGFFHFB))]
	private IEnumerator EGOOAKCIDPM(Transform PHNHENOECNH)
	{
		//yield-return decompiler failed: Could not find currentField
		return new NPJBCGFFHFB(0)
		{
			_003C_003E4__this = this,
			targetTransform = PHNHENOECNH
		};
	}

	[CompilerGenerated]
	private void CKGCOFELLEM()
	{
		FMGADGOEIGD();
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
}
