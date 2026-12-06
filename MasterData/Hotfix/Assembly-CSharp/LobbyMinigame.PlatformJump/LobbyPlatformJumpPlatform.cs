using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using LogEngine;
using UnityEngine;

namespace LobbyMinigame.PlatformJump;

public class LobbyPlatformJumpPlatform : LobbyPlatformJumpObjBase
{
	public enum ONFOOMKLPFJ
	{
		crush = 2,
		explode = 4,
		stretch = 5,
		thorn = 6
	}

	[CompilerGenerated]
	private sealed class CLMHEMBLDEL
	{
		public List<LobbyPlatformJumpPlatform> resList;

		public LobbyPlatformJumpPlatform _003C_003E4__this;

		internal void HOOIBLJDOGG(object o)
		{
			resList = MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.AKAHDBIILLL(_003C_003E4__this.data.type);
			foreach (LobbyPlatformJumpPlatform item in resList)
			{
				item.platformSprite.sprite = _003C_003E4__this.senseSprites[0];
			}
		}

		public CLMHEMBLDEL()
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
	private sealed class GDFJJDHAFIE : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xEF*/;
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
				/*Error near IL_0002: Unknown opcode: 0xEF*/;
			}
		}

		[DebuggerHidden]
		public GDFJJDHAFIE(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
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
	private sealed class COADNOCLJBA : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public LobbyPlatformJumpPlatform _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = (ushort)/*Error near IL_0003: Stack underflow*/;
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
				_ = (ushort)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Read out of bounds.*/;
			}
		}

		[DebuggerHidden]
		public COADNOCLJBA(int _003C_003E1__state)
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
			LobbyPlatformJumpPlatform lobbyPlatformJumpPlatform = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				goto IL_003d;
			case 1:
				_003C_003E1__state = -1;
				lobbyPlatformJumpPlatform.platformSprite.sprite = lobbyPlatformJumpPlatform.springSprites[1];
				_003C_003E2__current = new WaitForSeconds(lobbyPlatformJumpPlatform.data.transferTime / (float)(lobbyPlatformJumpPlatform.springSprites.Length + 5));
				_003C_003E1__state = 2;
				return true;
			case 2:
				_003C_003E1__state = -1;
				lobbyPlatformJumpPlatform.platformSprite.sprite = lobbyPlatformJumpPlatform.springSprites[2];
				_003C_003E2__current = new WaitForSeconds(lobbyPlatformJumpPlatform.data.transferTime / (float)(lobbyPlatformJumpPlatform.springSprites.Length + 5));
				_003C_003E1__state = 3;
				return true;
			case 3:
				_003C_003E1__state = -1;
				lobbyPlatformJumpPlatform.platformSprite.sprite = lobbyPlatformJumpPlatform.springSprites[3];
				_003C_003E2__current = new WaitForSeconds(lobbyPlatformJumpPlatform.data.transferTime / (float)(lobbyPlatformJumpPlatform.springSprites.Length + 5));
				_003C_003E1__state = 4;
				return true;
			case 4:
				_003C_003E1__state = -1;
				lobbyPlatformJumpPlatform.platformSprite.sprite = lobbyPlatformJumpPlatform.springSprites[4];
				lobbyPlatformJumpPlatform.CLBBPFEEMJJ(0f);
				lobbyPlatformJumpPlatform.effectBoardStretch.SetActive(value: false);
				lobbyPlatformJumpPlatform.effectBoardStretch.SetActive(value: true);
				_003C_003E2__current = new WaitForSeconds(lobbyPlatformJumpPlatform.data.transferTime / (float)(lobbyPlatformJumpPlatform.springSprites.Length + 5) * 10f);
				_003C_003E1__state = 5;
				return true;
			case 5:
				_003C_003E1__state = -1;
				lobbyPlatformJumpPlatform.platformSprite.sprite = lobbyPlatformJumpPlatform.springSprites[5];
				_003C_003E2__current = new WaitForSeconds(lobbyPlatformJumpPlatform.data.transferTime / (float)(lobbyPlatformJumpPlatform.springSprites.Length + 5));
				_003C_003E1__state = 6;
				return true;
			case 6:
				_003C_003E1__state = -1;
				lobbyPlatformJumpPlatform.platformSprite.sprite = lobbyPlatformJumpPlatform.springSprites[6];
				_003C_003E2__current = new WaitForSeconds(lobbyPlatformJumpPlatform.data.transferTime / (float)(lobbyPlatformJumpPlatform.springSprites.Length + 5));
				_003C_003E1__state = 7;
				return true;
			case 7:
				{
					_003C_003E1__state = -1;
					goto IL_003d;
				}
				IL_003d:
				lobbyPlatformJumpPlatform.CLBBPFEEMJJ(1f);
				lobbyPlatformJumpPlatform.platformSprite.sprite = lobbyPlatformJumpPlatform.springSprites[0];
				_003C_003E2__current = new WaitForSeconds(lobbyPlatformJumpPlatform.data.transferTime / (float)(lobbyPlatformJumpPlatform.springSprites.Length + 5));
				_003C_003E1__state = 1;
				return true;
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
	private sealed class FMPCNINCOKM : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public LobbyPlatformJumpPlatform _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				checked
				{
					_ = (nint)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: Read out of bounds.*/;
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
				checked
				{
					_ = (nint)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: Read out of bounds.*/;
				}
			}
		}

		[DebuggerHidden]
		public FMPCNINCOKM(int _003C_003E1__state)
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
			LobbyPlatformJumpPlatform lobbyPlatformJumpPlatform = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				goto IL_003d;
			case 1:
				_003C_003E1__state = -1;
				lobbyPlatformJumpPlatform.platformSprite.sprite = lobbyPlatformJumpPlatform.spikesSprites[1];
				_003C_003E2__current = new WaitForSeconds(lobbyPlatformJumpPlatform.IMFEBMKINDC);
				_003C_003E1__state = 2;
				return true;
			case 2:
				_003C_003E1__state = -1;
				lobbyPlatformJumpPlatform.KACOOLJECID(MNOPPGFHMGM: true);
				lobbyPlatformJumpPlatform.spikesThorn.transform.localPosition = lobbyPlatformJumpPlatform.spikesThorn.transform.localPosition.CACCMFGNHCK(0.5f);
				_003C_003E2__current = new WaitForSeconds(lobbyPlatformJumpPlatform.IMFEBMKINDC);
				_003C_003E1__state = 3;
				return true;
			case 3:
				_003C_003E1__state = -1;
				lobbyPlatformJumpPlatform.spikesThorn.transform.localPosition = lobbyPlatformJumpPlatform.spikesThorn.transform.localPosition.CACCMFGNHCK(0.375f);
				_003C_003E2__current = new WaitForSeconds(lobbyPlatformJumpPlatform.IMFEBMKINDC);
				_003C_003E1__state = 4;
				return true;
			case 4:
				_003C_003E1__state = -1;
				lobbyPlatformJumpPlatform.KACOOLJECID(MNOPPGFHMGM: false);
				lobbyPlatformJumpPlatform.spikesThorn.transform.localPosition = lobbyPlatformJumpPlatform.spikesThorn.transform.localPosition.CACCMFGNHCK(0.25f);
				_003C_003E2__current = new WaitForSeconds(lobbyPlatformJumpPlatform.IMFEBMKINDC);
				_003C_003E1__state = 5;
				return true;
			case 5:
				_003C_003E1__state = -1;
				lobbyPlatformJumpPlatform.spikesThorn.transform.localPosition = lobbyPlatformJumpPlatform.spikesThorn.transform.localPosition.CACCMFGNHCK(0.125f);
				_003C_003E2__current = new WaitForSeconds(lobbyPlatformJumpPlatform.IMFEBMKINDC);
				_003C_003E1__state = 6;
				return true;
			case 6:
				_003C_003E1__state = -1;
				lobbyPlatformJumpPlatform.spikesThorn.transform.localPosition.CACCMFGNHCK(0f);
				_003C_003E2__current = new WaitForSeconds(lobbyPlatformJumpPlatform.IMFEBMKINDC);
				_003C_003E1__state = 7;
				return true;
			case 7:
				{
					_003C_003E1__state = -1;
					goto IL_003d;
				}
				IL_003d:
				lobbyPlatformJumpPlatform.KACOOLJECID(MNOPPGFHMGM: false);
				lobbyPlatformJumpPlatform.platformSprite.sprite = lobbyPlatformJumpPlatform.spikesSprites[0];
				_003C_003E2__current = new WaitForSeconds(lobbyPlatformJumpPlatform.IMFEBMKINDC);
				_003C_003E1__state = 1;
				return true;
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

	private int LOCFPIANEAB = -1;

	private float PKABEIEEPDG = -1f;

	private int KBPLMIKJKBH;

	public int type;

	public Sprite[] sprites;

	public Sprite[] senseSprites;

	public Sprite[] spikesSprites;

	public GameObject spikesThorn;

	public Sprite[] springSprites;

	public GameObject effectBoardFire;

	public GameObject effectBoardStretch;

	public SpriteRenderer platformSprite;

	public PlatformJumpPlatformData data;

	public LobbyPlatformJumpItem item;

	private bool FNENPMIHDKH;

	private bool BBBHHFHPGEK;

	private bool EDOGDGGBIOI = true;

	private float AKCLENMNPLF;

	private float LGLPLHPFHCM = 0.5f;

	private bool HJKKMHAPLAN;

	private bool OJMBNIEPHOE;

	private float FOAFELJDNIJ = 3f;

	private Coroutine FMJNAOEBCAP;

	private Coroutine NECCIIELLAJ;

	private Coroutine HEAALJLDAJO;

	private bool FBKFMMFMADG;

	private LobbyPlatformJumpGameController KAJNJMNGCPN;

	private Sequence ECBCNGFNLMP;

	private Vector3 IJLJIMGDAAB = new Vector3(0f, 0.4f, 0f);

	private AJKNCHEJGEA LHDMHDACDKM = new AJKNCHEJGEA();

	private float IMFEBMKINDC;

	private AJKNCHEJGEA OEJIHAAMEMF = new AJKNCHEJGEA();

	public float JCAPBMJKLKM => data.jumpHeight;

	private float JOJMFPMBFAA => MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.跳板宽度 * data.size;

	public void EANFJGHKCNK()
	{
		if (item != null)
		{
			item.KKOIANBFKKA();
		}
		if (OEJIHAAMEMF != null)
		{
			OEJIHAAMEMF.OFCHJEBIIKP();
			OEJIHAAMEMF = null;
		}
		if (LHDMHDACDKM != null)
		{
			LHDMHDACDKM.OFCHJEBIIKP();
			LHDMHDACDKM = null;
		}
		if (FMJNAOEBCAP != null)
		{
			StopCoroutine(FMJNAOEBCAP);
			FMJNAOEBCAP = null;
		}
		if (NECCIIELLAJ != null)
		{
			StopCoroutine(NECCIIELLAJ);
			NECCIIELLAJ = null;
		}
		if (HEAALJLDAJO != null)
		{
			StopCoroutine(HEAALJLDAJO);
			HEAALJLDAJO = null;
		}
		gameObject.SetActive(value: false);
		if (!GJICDIIEFCL)
		{
			MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.listPlatforms.Remove(this);
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (data.duration > 0f && PKABEIEEPDG <= 0f)
		{
			GEGMMJHKJMP();
		}
		if (data.duration > 0f && GMLEDLBNMCH())
		{
			PKABEIEEPDG -= Time.deltaTime;
			if (!OJMBNIEPHOE && PKABEIEEPDG <= 2f && data.type == 3)
			{
				PIIHMFLLJDC();
				OJMBNIEPHOE = true;
			}
		}
		if (!BBBHHFHPGEK)
		{
			return;
		}
		if (EDOGDGGBIOI)
		{
			if (transform.position.x - AKCLENMNPLF * Time.deltaTime <= MEMAMOCDFMM + JOJMFPMBFAA / 2f)
			{
				EDOGDGGBIOI = false;
			}
		}
		else if (transform.position.x + AKCLENMNPLF * Time.deltaTime >= GICHIAPJKOB - JOJMFPMBFAA / 2f)
		{
			EDOGDGGBIOI = true;
		}
		if (EDOGDGGBIOI)
		{
			transform.Translate(Vector3.left * AKCLENMNPLF * Time.deltaTime);
			if (item != null)
			{
				item.transform.Translate(Vector3.left * AKCLENMNPLF * Time.deltaTime);
			}
		}
		else
		{
			transform.Translate(Vector3.right * AKCLENMNPLF * Time.deltaTime);
			if (item != null)
			{
				item.transform.Translate(Vector3.right * AKCLENMNPLF * Time.deltaTime);
			}
		}
	}

	[IteratorStateMachine(typeof(FMPCNINCOKM))]
	private IEnumerator EDCENPFHLIL()
	{
		//yield-return decompiler failed: Could not find currentField
		return new FMPCNINCOKM(0)
		{
			_003C_003E4__this = this
		};
	}

	private void JGGBEMMAELK()
	{
		KAJNJMNGCPN.MEOCHCLGACI();
		if (data.type == 6 && FBKFMMFMADG)
		{
			LoggerHelper.Info("LobbyPlatformJumpGameController player Hurt: " + data.attackPoint);
			MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.player.GBFAPAPNLGG(data.attackPoint);
		}
		if (data.type == 7)
		{
			CLMHEMBLDEL CS_0024_003C_003E8__locals7 = new CLMHEMBLDEL();
			CS_0024_003C_003E8__locals7._003C_003E4__this = this;
			if (LHDMHDACDKM != null)
			{
				LHDMHDACDKM.OFCHJEBIIKP();
				LHDMHDACDKM = null;
			}
			CS_0024_003C_003E8__locals7.resList = MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.AKAHDBIILLL(data.type);
			foreach (LobbyPlatformJumpPlatform item in CS_0024_003C_003E8__locals7.resList)
			{
				item.IKFEKJOELCN(MonoSingleton<LobbyPlatformJumpGenerator>.IMEHFOJFKKB.INHFJGFIPAP(item.transform.localPosition));
				item.platformSprite.sprite = senseSprites[1];
			}
			LHDMHDACDKM = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object o) =>
			{
				CS_0024_003C_003E8__locals7.resList = MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.AKAHDBIILLL(CS_0024_003C_003E8__locals7._003C_003E4__this.data.type);
				foreach (LobbyPlatformJumpPlatform item2 in CS_0024_003C_003E8__locals7.resList)
				{
					item2.platformSprite.sprite = CS_0024_003C_003E8__locals7._003C_003E4__this.senseSprites[0];
				}
			});
		}
		KBPLMIKJKBH++;
		if (LOCFPIANEAB > 0 && LOCFPIANEAB <= KBPLMIKJKBH)
		{
			GEGMMJHKJMP();
		}
	}

	[IteratorStateMachine(typeof(GDFJJDHAFIE))]
	private IEnumerator LJCLNEPFIOD()
	{
		//yield-return decompiler failed: Could not find currentField
		return new GDFJJDHAFIE(0);
	}

	public void CIIMHLLKFHD(Vector3 HIBJHKBGELE)
	{
		transform.localPosition += HIBJHKBGELE;
		if (item != null)
		{
			item.transform.localPosition += HIBJHKBGELE;
		}
	}

	private void PIIHMFLLJDC()
	{
		ECBCNGFNLMP = DOTween.Sequence();
		ECBCNGFNLMP.Append(platformSprite.DOFade(0f, 0.25f));
		ECBCNGFNLMP.Append(platformSprite.DOFade(1f, 0.25f));
		ECBCNGFNLMP.Append(platformSprite.DOFade(0f, 0.25f));
		ECBCNGFNLMP.Append(platformSprite.DOFade(1f, 0.25f));
		ECBCNGFNLMP.Append(platformSprite.DOFade(0f, 2f));
		ECBCNGFNLMP.PlayForward();
	}

	public void IKFEKJOELCN(Vector3 HIBJHKBGELE)
	{
		Vector3 vector = HIBJHKBGELE - transform.localPosition;
		transform.localPosition = HIBJHKBGELE;
		if (item != null)
		{
			item.transform.localPosition += vector;
		}
	}

	private bool GMLEDLBNMCH()
	{
		Vector3 position = KAJNJMNGCPN.player.transform.position;
		return transform.position.y - position.y <= data.durationDistance;
	}

	private void KACOOLJECID(bool MNOPPGFHMGM)
	{
		FBKFMMFMADG = MNOPPGFHMGM;
	}

	[IteratorStateMachine(typeof(COADNOCLJBA))]
	private IEnumerator MDDGPAGFAAD()
	{
		//yield-return decompiler failed: Could not find currentField
		return new COADNOCLJBA(0)
		{
			_003C_003E4__this = this
		};
	}

	protected override void MOGPIFJAKJG()
	{
		base.MOGPIFJAKJG();
		if (KAJNJMNGCPN.JDGAPECILKB)
		{
			JGGBEMMAELK();
		}
	}

	public void GEGMMJHKJMP(bool KOIOGLNOFPH = false)
	{
		if (!gameObject.activeSelf)
		{
			return;
		}
		if (FMJNAOEBCAP != null)
		{
			StopCoroutine(FMJNAOEBCAP);
			FMJNAOEBCAP = null;
		}
		if (NECCIIELLAJ != null)
		{
			StopCoroutine(NECCIIELLAJ);
			NECCIIELLAJ = null;
		}
		if (HEAALJLDAJO != null)
		{
			StopCoroutine(HEAALJLDAJO);
			HEAALJLDAJO = null;
		}
		if (OEJIHAAMEMF != null)
		{
			OEJIHAAMEMF.OFCHJEBIIKP();
			OEJIHAAMEMF = null;
		}
		if (LHDMHDACDKM != null)
		{
			LHDMHDACDKM.OFCHJEBIIKP();
			LHDMHDACDKM = null;
		}
		effectBoardFire.KJKHOEOBEPE(JLDANEKNAAH: false);
		effectBoardStretch.KJKHOEOBEPE(JLDANEKNAAH: false);
		MonoSingleton<LobbyPlatformJumpGenerator>.IMEHFOJFKKB.NJNHDKOAACI(this);
		if (!KOIOGLNOFPH && data.explodeRadius > 0f)
		{
			MonoSingleton<LobbyPlatformJumpGenerator>.IMEHFOJFKKB.OMLLFHLKPIF(transform.position, data.explodeRadius, data.attackPoint);
		}
		if (!KOIOGLNOFPH && (data.type == 2 || data.type == 4))
		{
			MonoSingleton<LobbyPlatformJumpGenerator>.IMEHFOJFKKB.HLBLKNNOKOO(transform.position, data.type, data.size);
		}
		if (!KOIOGLNOFPH)
		{
			if (data.type == 2)
			{
				MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.DKHJHPCBNON("platformBreak");
			}
			if (data.type == 3)
			{
				MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.DKHJHPCBNON("platformVanish");
			}
			if (data.type == 4)
			{
				MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.DKHJHPCBNON("platformBomb");
			}
		}
		if (!FNENPMIHDKH && !GJICDIIEFCL)
		{
			MonoSingleton<LobbyPlatformJumpGenerator>.IMEHFOJFKKB.GNEPCPGMMEH();
		}
	}

	public void EGKMEFNCLEK(Vector3 OKHEJJMLHFA, PlatformJumpPlatformData DMLAAAJAFLL, bool FNENPMIHDKH = false, bool MGNILGCBLJM = false)
	{
		if (!HJKKMHAPLAN)
		{
			LGLPLHPFHCM = transform.localScale.x;
			KAJNJMNGCPN = MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB;
			HJKKMHAPLAN = true;
		}
		item = null;
		this.FNENPMIHDKH = FNENPMIHDKH;
		base.OKHEJJMLHFA = OKHEJJMLHFA;
		GJICDIIEFCL = MGNILGCBLJM;
		type = DMLAAAJAFLL.id;
		data = DMLAAAJAFLL;
		IMFEBMKINDC = DMLAAAJAFLL.transferTime / 7f;
		transform.localPosition = OKHEJJMLHFA;
		gameObject.SetActive(value: true);
		spikesThorn.SetActive(value: false);
		if (!MGNILGCBLJM)
		{
			MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.listPlatforms.Add(this);
		}
		if (DMLAAAJAFLL.type == 4 && FMJNAOEBCAP == null)
		{
			FMJNAOEBCAP = StartCoroutine(LJCLNEPFIOD());
		}
		if (DMLAAAJAFLL.transferTime > 0f)
		{
			if (DMLAAAJAFLL.type == 5)
			{
				if (NECCIIELLAJ != null)
				{
					StopCoroutine(NECCIIELLAJ);
					NECCIIELLAJ = null;
				}
				NECCIIELLAJ = StartCoroutine(MDDGPAGFAAD());
			}
			if (DMLAAAJAFLL.type == 6)
			{
				if (HEAALJLDAJO != null)
				{
					StopCoroutine(HEAALJLDAJO);
					HEAALJLDAJO = null;
				}
				spikesThorn.SetActive(value: true);
				HEAALJLDAJO = StartCoroutine(EDCENPFHLIL());
			}
		}
		if (DMLAAAJAFLL.type == 4)
		{
			effectBoardFire.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		LOCFPIANEAB = DMLAAAJAFLL.jumpTime;
		PKABEIEEPDG = DMLAAAJAFLL.duration;
		KBPLMIKJKBH = 0;
		transform.localScale = transform.localScale.KCLNMEODEMN(JOJMFPMBFAA * LGLPLHPFHCM);
		platformSprite.sprite = sprites[DMLAAAJAFLL.type - 1];
		BBBHHFHPGEK = false;
		OJMBNIEPHOE = false;
		if (ECBCNGFNLMP != null)
		{
			ECBCNGFNLMP.Kill();
		}
		platformSprite.color = Color.white;
	}

	public void COHNCCDFMHO(float AKCLENMNPLF, float CJPPBGOLICJ)
	{
		BBBHHFHPGEK = true;
		this.AKCLENMNPLF = AKCLENMNPLF;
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

	private void CLBBPFEEMJJ(float IMBDBDFDNLH)
	{
		if (IMBDBDFDNLH == 0f)
		{
			MOEMLEJGACD.size = new Vector2(MOEMLEJGACD.size.x * 2f, MOEMLEJGACD.size.y);
		}
		else if (IMBDBDFDNLH == 1f)
		{
			MOEMLEJGACD.size = new Vector2(MOEMLEJGACD.size.x / 2f, MOEMLEJGACD.size.y);
		}
	}

	public void PNNEKGCJJBJ(LobbyPlatformJumpItem OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI == null)
		{
			item = null;
			return;
		}
		item = OIAPNLFMIFI;
		OIAPNLFMIFI.transform.position = transform.position + IJLJIMGDAAB + new Vector3(UnityEngine.Random.Range((0f - JOJMFPMBFAA) / 2f, JOJMFPMBFAA / 2f), 0f, 0f);
	}

	public void MJCPIONMKEH()
	{
		if (item != null)
		{
			item = null;
		}
	}
}
