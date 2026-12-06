using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CommonFrameWork;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using LogEngine;
using Playstation.SDKBridge;
using Sirenix.Utilities;
using UI.MultiPlatform;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public static class HNPDKPBBNJF
{
	[LCKEAHJOPBF(ONHPIAFNBKA.No)]
	public delegate void EBDIIBOBAGN(Texture2D AJFJAIAOOCK);

	[CompilerGenerated]
	private sealed class OBDKLPEEFAC<T1, T2>
	{
		public Dictionary<T1, T2> resultDictionary;

		public OBDKLPEEFAC()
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

		internal void IPOJFAKAKDF(T1 key, T2 value)
		{
			resultDictionary.set_Item(key, value);
		}
	}

	[CompilerGenerated]
	private sealed class HIEOJALPFMN<T1, T2>
	{
		public Dictionary<T1, T2> tempDictionary;

		public HIEOJALPFMN()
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

		internal void JMHPDIJPPDJ(T1 key, T2 value)
		{
			tempDictionary.set_Item(key, value);
		}
	}

	[CompilerGenerated]
	private sealed class CEHCBELODJC : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public string url;

		public EBDIIBOBAGN callback;

		private UnityWebRequest _003Crequest_003E5__2;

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
				if ((int)/*Error near IL_0006: Stack underflow*/ >= -3)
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
				if ((int)/*Error near IL_0006: Stack underflow*/ >= -3)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public CEHCBELODJC(int _003C_003E1__state)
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
				_003Crequest_003E5__2 = UnityWebRequest.Get(url);
				_003Crequest_003E5__2.downloadHandler = new DownloadHandlerTexture();
				_003C_003E2__current = _003Crequest_003E5__2.SendWebRequest();
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				if (_003Crequest_003E5__2.isHttpError || _003Crequest_003E5__2.isNetworkError)
				{
					UnityEngine.Debug.LogError(_003Crequest_003E5__2.error);
				}
				else
				{
					Texture2D content = DownloadHandlerTexture.GetContent(_003Crequest_003E5__2);
					callback(content);
				}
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
	private sealed class GADMNAFGNGJ
	{
		public List<uint> result;

		public GADMNAFGNGJ()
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

		internal void IEHDNHEOJIG(int index, object data)
		{
			if (data == null)
			{
				return;
			}
			if (!(data is EOICOPLMKAL eOICOPLMKAL))
			{
				if (!(data is CCLIEPEBJPB cCLIEPEBJPB))
				{
					if (!(data is PACDLCIAFCK pACDLCIAFCK))
					{
						if (!(data is BBIPLPPPFFN bBIPLPPPFFN))
						{
							if (data is PBABGDFGAPJ pBABGDFGAPJ)
							{
								PBABGDFGAPJ pBABGDFGAPJ2 = pBABGDFGAPJ;
								result.Add(pBABGDFGAPJ2.KOKKEMABOMA);
							}
						}
						else
						{
							BBIPLPPPFFN bBIPLPPPFFN2 = bBIPLPPPFFN;
							result.Add(bBIPLPPPFFN2.CICBJAGANKJ);
						}
					}
					else
					{
						PACDLCIAFCK pACDLCIAFCK2 = pACDLCIAFCK;
						result.Add(pACDLCIAFCK2.HLBEMDFFEFE.IHCHOJFOAAJ);
					}
				}
				else
				{
					CCLIEPEBJPB cCLIEPEBJPB2 = cCLIEPEBJPB;
					result.Add(cCLIEPEBJPB2.CMJCEJMNODO);
				}
			}
			else
			{
				EOICOPLMKAL eOICOPLMKAL2 = eOICOPLMKAL;
				result.Add(eOICOPLMKAL2.OMPKIALFHKL);
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct IGIJNDEGJEJ : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public ScrollRect scrollRect;

		public RectTransform cell;

		public float spacing;

		public int visibleCountOffset;

		public float duration;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			try
			{
				UniTask.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ea;
				}
				if (scrollRect == null)
				{
					LoggerHelper.Error("scrollRect is null!");
				}
				else if (scrollRect.content == null)
				{
					LoggerHelper.Error("scrollRect.content is null!");
				}
				else
				{
					if (!(cell == null))
					{
						if (scrollRect.content.sizeDelta.y == 0f)
						{
							awaiter = UniTask.DelayFrame(4).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_00ea;
						}
						goto IL_00f1;
					}
					LoggerHelper.Error("cell is null!");
				}
				goto end_IL_0007;
				IL_01c6:
				RectTransform rectTransform = AHGEMECGDPD(scrollRect.content, cell);
				float num3;
				if ((bool)rectTransform)
				{
					if (!OJPEIPDKEPC(scrollRect.viewport, rectTransform))
					{
						float num2 = 0f;
						GJJPDMAGDOC(NOMMNKGMPMK: (!((double)num3 > 0.75)) ? Mathf.Clamp01(scrollRect.verticalNormalizedPosition + num3) : 1f, DGDEAALIDFK: scrollRect, MKLGCENPBKL: duration);
					}
				}
				else
				{
					scrollRect.verticalNormalizedPosition = 1f;
				}
				goto end_IL_0007;
				IL_00f1:
				num3 = Mathf.Clamp01(Mathf.Abs((spacing + cell.rect.height) / scrollRect.content.sizeDelta.y)) * (float)visibleCountOffset;
				if (!scrollRect.horizontal && scrollRect.vertical)
				{
					RectTransform rectTransform2 = CAIHCDLGJPI(scrollRect.content, cell);
					if (!rectTransform2)
					{
						scrollRect.verticalNormalizedPosition = 0f;
						goto IL_01c6;
					}
					if (OJPEIPDKEPC(scrollRect.viewport, rectTransform2))
					{
						goto IL_01c6;
					}
					float nOMMNKGMPMK = Mathf.Clamp01(scrollRect.verticalNormalizedPosition - num3);
					GJJPDMAGDOC(scrollRect, nOMMNKGMPMK, duration);
				}
				goto end_IL_0007;
				IL_00ea:
				awaiter.GetResult();
				goto IL_00f1;
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[CompilerGenerated]
	private sealed class JMBPJFKNGOP
	{
		public ScrollRect scrollRect;

		internal float NAAPFNGDAFJ()
		{
			return scrollRect.verticalNormalizedPosition;
		}

		public JMBPJFKNGOP()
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

		internal void FMLMBGNGGIA(float value)
		{
			scrollRect.verticalNormalizedPosition = value;
		}
	}

	[CompilerGenerated]
	private sealed class NGINAOEMICM
	{
		public float timer;

		public Action<bool> callback;

		internal void KPMCMCDECHC()
		{
			callback?.Invoke(obj: true);
		}

		internal void IJHFALPGOGK(float x)
		{
			timer = x;
		}

		public NGINAOEMICM()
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

		internal float HCBLCAAGKJE()
		{
			return timer;
		}
	}

	[CompilerGenerated]
	private sealed class GCFKIBOOFFD
	{
		public Text mText_Num;

		public GCFKIBOOFFD()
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

		internal void CBAJLIOOMJL()
		{
			mText_Num.gameObject.SetActive(value: false);
		}

		internal void FMJGKBPCCEE(float value)
		{
			mText_Num.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(271095), Mathf.FloorToInt(value));
		}
	}

	[CompilerGenerated]
	private sealed class AGCAIKLBDPC
	{
		public Action sucCallback;

		public Action failedCallback;

		public bool showLoading;

		internal void ENNJECLIHCN(PlaystationSDKBridge.CIGDAPFDIIF state)
		{
			if (state == PlaystationSDKBridge.CIGDAPFDIIF.Success)
			{
				sucCallback?.Invoke();
			}
			else
			{
				failedCallback?.Invoke();
			}
			if (showLoading)
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIComWaitDialog, KOOODOBOGBA.OFPKOLFGBEM.SystemInfo, KOIOGLNOFPH: true);
			}
		}

		public AGCAIKLBDPC()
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

	private static Tweener EHKIOBOKOFN;

	public static bool HCFFOKPHEBK()
	{
		return Application.platform == RuntimePlatform.IPhonePlayer;
	}

	public static Tweener AMLHOPDCKDC(float DCLDILKNMOM, Action<bool> JJKNCOLEFOO)
	{
		NGINAOEMICM CS_0024_003C_003E8__locals5 = new NGINAOEMICM();
		CS_0024_003C_003E8__locals5.callback = JJKNCOLEFOO;
		CS_0024_003C_003E8__locals5.timer = 0f;
		return DOTween.To(() => CS_0024_003C_003E8__locals5.timer, (float x) =>
		{
			CS_0024_003C_003E8__locals5.timer = x;
		}, 1f, DCLDILKNMOM).OnComplete(() =>
		{
			CS_0024_003C_003E8__locals5.callback?.Invoke(obj: true);
		});
	}

	public static void GNFCOGGNDKE(string IHIJNGMLPPK)
	{
		LoggerHelper.Info(IHIJNGMLPPK + "   Frame:" + Time.frameCount);
	}

	public static void CFNPGNKOOJG(GameObject BPNAMLNEDMJ)
	{
		if (!(BPNAMLNEDMJ == null))
		{
			CFNPGNKOOJG(BPNAMLNEDMJ.transform);
		}
	}

	private static void GJJPDMAGDOC(ScrollRect DGDEAALIDFK, float NOMMNKGMPMK, float MKLGCENPBKL)
	{
		JMBPJFKNGOP CS_0024_003C_003E8__locals4 = new JMBPJFKNGOP();
		CS_0024_003C_003E8__locals4.scrollRect = DGDEAALIDFK;
		DOTween.Kill(EHKIOBOKOFN);
		if (Mathf.Approximately(MKLGCENPBKL, 0f))
		{
			CS_0024_003C_003E8__locals4.scrollRect.verticalNormalizedPosition = NOMMNKGMPMK;
			return;
		}
		EHKIOBOKOFN = FLDPHCBCHLC.HDHFAJCHJHK(() => CS_0024_003C_003E8__locals4.scrollRect.verticalNormalizedPosition, (float value) =>
		{
			CS_0024_003C_003E8__locals4.scrollRect.verticalNormalizedPosition = value;
		}, NOMMNKGMPMK, MKLGCENPBKL);
	}

	public static Vector3 KLECCKIPPNK(Vector3 MJKKFAGFKPA)
	{
		Camera main = Camera.main;
		if (main != null)
		{
			return main.WorldToScreenPoint(MJKKFAGFKPA);
		}
		return Vector3.zero;
	}

	public static void BGEOHDGJPOC(GameObject FCPHELHEKAD)
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0005: Stack underflow*/ < (int)(ushort)/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public static Vector2 MCFLPDCOAHE(GameObject LLJMDMEOLKJ)
	{
		if (LLJMDMEOLKJ == null)
		{
			return Vector2.zero;
		}
		RectTransform component = LLJMDMEOLKJ.GetComponent<RectTransform>();
		if (component != null)
		{
			return component.sizeDelta;
		}
		return Vector2.zero;
	}

	public static void LDDAGPILMGO(GameObject IIHMKDNGOAA, Quaternion LLKOLAIIBDB)
	{
		IIHMKDNGOAA.transform.localRotation = LLKOLAIIBDB;
	}

	public static Component HFDJAMHIMAA(GameObject IIHMKDNGOAA, Type PAPJDGEPNMB)
	{
		return IIHMKDNGOAA.GetComponent(PAPJDGEPNMB);
	}

	public static double JKJOPJLNFIP(Animator JODIKCJCEIP, string EFGBOBEHCGC)
	{
		if (JODIKCJCEIP == null)
		{
			return 0.0;
		}
		AnimationClip[] animationClips = JODIKCJCEIP.runtimeAnimatorController.animationClips;
		foreach (AnimationClip animationClip in animationClips)
		{
			if ((bool)animationClip && animationClip.name.Contains(EFGBOBEHCGC))
			{
				return animationClip.length;
			}
		}
		LoggerHelper.Error(JODIKCJCEIP.gameObject.name + " " + EFGBOBEHCGC + "动画没有找到!!");
		return 0.0;
	}

	public static int NJMILNDFLHO(float INBEPFFJIJG)
	{
		if (INBEPFFJIJG <= 0f)
		{
			return 0;
		}
		float num = Mathf.Floor(INBEPFFJIJG);
		if (INBEPFFJIJG - num > 0f)
		{
			return Mathf.RoundToInt(INBEPFFJIJG);
		}
		return Mathf.RoundToInt(num);
	}

	public static void CDGBJPIFIIN(GameObject NMMILDIJDLE, Transform IIFNEBFEMAN)
	{
		IIFNEBFEMAN.SetParent(NMMILDIJDLE.transform);
	}

	public static void IBHLNCGFODE(GameObject BPNAMLNEDMJ, int MOOIAKONNFG, bool EBFLDEKGNHP)
	{
		BPNAMLNEDMJ.layer = MOOIAKONNFG;
		if (EBFLDEKGNHP)
		{
			Transform[] componentsInChildren = BPNAMLNEDMJ.transform.GetComponentsInChildren<Transform>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].gameObject.layer = MOOIAKONNFG;
			}
		}
	}

	public static void CKHGCCLDHFA(string IHIJNGMLPPK)
	{
	}

	public static void EJIOKCJNFOL(Component AAKDAINNPBB, bool JLDANEKNAAH, bool PBNOFEBBOGG = true)
	{
		if (AAKDAINNPBB == null || AAKDAINNPBB.gameObject == null)
		{
			return;
		}
		if (PBNOFEBBOGG && AAKDAINNPBB is GFPSHintContainer gFPSHintContainer)
		{
			if (JLDANEKNAAH)
			{
				gFPSHintContainer.FODDKIJLOPH(NLANONOBGJO.CrossPlatform);
				gFPSHintContainer.IgnoreAttachBind = true;
			}
			else
			{
				gFPSHintContainer.EJCDAKPPOKM(NLANONOBGJO.CrossPlatform);
				gFPSHintContainer.IgnoreAttachBind = false;
			}
		}
		UIElementSwitch.FPNPPHIPMGF(AAKDAINNPBB.gameObject, JLDANEKNAAH);
	}

	public static uint JKLGIBFBNNC(object BPNAMLNEDMJ, uint DCDNNMAFIEN = 0u)
	{
		if (BPNAMLNEDMJ == null)
		{
			return DCDNNMAFIEN;
		}
		return (uint)BPNAMLNEDMJ;
	}

	public static List<KeyValuePair<uint, uint>> FIDGINLLBEO(IDictionary<uint, uint> KKNNCJPPGCP)
	{
		if (KKNNCJPPGCP == null)
		{
			return null;
		}
		List<KeyValuePair<uint, uint>> list = KKNNCJPPGCP.ToList();
		list.Sort((KeyValuePair<uint, uint> l, KeyValuePair<uint, uint> r) =>
		{
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(l.Key);
			OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(r.Key);
			return (dataById.LLHOLOLDGHL == dataById2.LLHOLOLDGHL) ? ((int)(dataById.IHCHOJFOAAJ - dataById2.IHCHOJFOAAJ)) : (dataById.LLHOLOLDGHL - dataById2.LLHOLOLDGHL);
		});
		return list;
	}

	public static void EMMKENJHCLG(string FMBBPDFFBOA, EBDIIBOBAGN JJKNCOLEFOO)
	{
		GameRoot.Instance.StartCoroutineSys(MKDICDIKDME(FMBBPDFFBOA, JJKNCOLEFOO));
	}

	public static bool JFPOPMMFDDA(Component AAKDAINNPBB)
	{
		if (AAKDAINNPBB == null)
		{
			return false;
		}
		return UIElementSwitch.MAHJDEDCDLO(AAKDAINNPBB);
	}

	public static bool EJPJFEAICKE(this UnityEngine.Object BPHHALPPCME)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ < 99)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ != /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public static long PHIHIGNAELM(object BPNAMLNEDMJ, long DCDNNMAFIEN = -1L)
	{
		if (BPNAMLNEDMJ == null)
		{
			return DCDNNMAFIEN;
		}
		return (long)BPNAMLNEDMJ;
	}

	public static int HOHCEPMGJMG(object BPNAMLNEDMJ, int DCDNNMAFIEN = -1)
	{
		if (BPNAMLNEDMJ == null)
		{
			return DCDNNMAFIEN;
		}
		return (int)BPNAMLNEDMJ;
	}

	public static void IGBFNBBEDJH(RolePublicCmdData IJADJAEMHJE)
	{
		if (IJADJAEMHJE != null)
		{
			BEOOOJEHFDD.OJAEMJINOLK lCHDHKPOFMB = new BEOOOJEHFDD.OJAEMJINOLK(IJADJAEMHJE);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommanderInfoCardDialogV2, lCHDHKPOFMB);
		}
	}

	public static string MBLFEFDBCOH(string EFBNCCHMFCE, int MCDAKDBJJPP = 7)
	{
		return EFBNCCHMFCE.Substring(0, MCDAKDBJJPP);
	}

	public static void FPNPPHIPMGF(RectTransform EPCMFJADIGC, bool ECACABAAFDJ)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected I4, but got Unknown
		if ((int)/*Error near IL_0005: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (-1 == 0)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_000c: Stack underflow*/)[/*Error near IL_000c: Stack underflow*/] = (short)(/*Error near IL_000b: Stack underflow*/ % /*Error near IL_000b: Stack underflow*/);
		/*Error near IL_000c: Invalid branch target*/;
	}

	public static void FPNPPHIPMGF(Transform EPCMFJADIGC, bool ECACABAAFDJ)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected I4, but got Unknown
		if ((int)/*Error near IL_0005: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (-1 == 0)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_000c: Stack underflow*/)[/*Error near IL_000c: Stack underflow*/] = (short)(/*Error near IL_000b: Stack underflow*/ % /*Error near IL_000b: Stack underflow*/);
		/*Error near IL_000c: Invalid branch target*/;
	}

	public static Type JMDNCKBLBIC(Type PAPJDGEPNMB)
	{
		return typeof(List<>).MakeGenericType(PAPJDGEPNMB);
	}

	public static void CDGBJPIFIIN(GameObject NMMILDIJDLE, GameObject IIFNEBFEMAN)
	{
		IIFNEBFEMAN.transform.SetParent(NMMILDIJDLE.transform);
	}

	public static void BLLBNFNCDLH()
	{
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(208), HOMJKCMHFCE.OEFJKLGKDEC(105), null, (object o) =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xAC*/;
		});
	}

	public static List<uint> CGNGGDFNEIJ(IList<PACDLCIAFCK> BBDDJFOGABC)
	{
		List<uint> list = new List<uint>();
		foreach (PACDLCIAFCK item in BBDDJFOGABC)
		{
			list.Add(item.HLBEMDFFEFE.IHCHOJFOAAJ);
		}
		return list;
	}

	public static void CFNPGNKOOJG(Transform PPJGFEAOAKE)
	{
		if (!(PPJGFEAOAKE == null))
		{
			for (int i = 0; i < PPJGFEAOAKE.childCount; i++)
			{
				UnityEngine.Object.Destroy(PPJGFEAOAKE.GetChild(i).gameObject);
			}
			PPJGFEAOAKE.DetachChildren();
		}
	}

	public static void FEKOJFEJNMA(Camera CHDILGJOOFN, Vector3 MJKKFAGFKPA, RectTransform DINGIBIDNNF, RectTransform IEJKEFNCMNK, Camera NKAPEHMHMDB)
	{
		if (NKAPEHMHMDB != null && CHDILGJOOFN != null && DINGIBIDNNF != null && IEJKEFNCMNK != null)
		{
			Vector3 vector = NKAPEHMHMDB.WorldToScreenPoint(MJKKFAGFKPA);
			RectTransformUtility.ScreenPointToWorldPointInRectangle(DINGIBIDNNF, vector, CHDILGJOOFN, out var worldPoint);
			IEJKEFNCMNK.transform.position = worldPoint;
		}
	}

	public static void DAHPOLIBLNN(Transform IIHMKDNGOAA, Vector3 DHGMFPJDFNG)
	{
		IIHMKDNGOAA.localEulerAngles = DHGMFPJDFNG;
	}

	public static void CJJKNLKELKA(IList<uint> JPFCMHEDDEJ)
	{
		JPFCMHEDDEJ.Sort((uint l, uint r) =>
		{
			CPCBPKGPFOG dataById = LKPKEOCIFAI.NLLBDMOIFII.GetDataById(l);
			return LKPKEOCIFAI.NLLBDMOIFII.GetDataById(r).JBLOGINNHDA - dataById.JBLOGINNHDA;
		});
	}

	public static bool HKAJBNMPFNJ(object IMBDBDFDNLH)
	{
		return IMBDBDFDNLH?.Equals(null) ?? true;
	}

	public static void CDCMOABGELG(Action DONGMHBBBCK, Action PFLAOJHPFJJ = null, bool PAGEGJIGKOP = false)
	{
		AGCAIKLBDPC CS_0024_003C_003E8__locals8 = new AGCAIKLBDPC();
		CS_0024_003C_003E8__locals8.sucCallback = DONGMHBBBCK;
		CS_0024_003C_003E8__locals8.failedCallback = PFLAOJHPFJJ;
		CS_0024_003C_003E8__locals8.showLoading = PAGEGJIGKOP;
		if (KBEBLHEANKM.JMCMDBIOGOP())
		{
			if (CS_0024_003C_003E8__locals8.showLoading)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComWaitDialog, null, 0u, KOOODOBOGBA.OFPKOLFGBEM.SystemInfo);
			}
			PlaystationSDKBridge.IMEHFOJFKKB.CDCMOABGELG((PlaystationSDKBridge.CIGDAPFDIIF state) =>
			{
				if (state == PlaystationSDKBridge.CIGDAPFDIIF.Success)
				{
					CS_0024_003C_003E8__locals8.sucCallback?.Invoke();
				}
				else
				{
					CS_0024_003C_003E8__locals8.failedCallback?.Invoke();
				}
				if (CS_0024_003C_003E8__locals8.showLoading)
				{
					Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIComWaitDialog, KOOODOBOGBA.OFPKOLFGBEM.SystemInfo, KOIOGLNOFPH: true);
				}
			});
		}
		else
		{
			CS_0024_003C_003E8__locals8.sucCallback?.Invoke();
		}
	}

	public static Tweener KHNLHIDGOKB(Text ALECGJNLLNK, float GAOEDBGECMK, float LJDHPEAGAHK, int CPCJLELACPA)
	{
		GCFKIBOOFFD CS_0024_003C_003E8__locals3 = new GCFKIBOOFFD();
		CS_0024_003C_003E8__locals3.mText_Num = ALECGJNLLNK;
		return DOTween.To((float value) =>
		{
			CS_0024_003C_003E8__locals3.mText_Num.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(271095), Mathf.FloorToInt(value));
		}, GAOEDBGECMK, LJDHPEAGAHK, 1f).SetAutoKill(autoKillOnCompletion: true).Play()
			.OnComplete(() =>
			{
				CS_0024_003C_003E8__locals3.mText_Num.gameObject.SetActive(value: false);
			});
	}

	public static void BACMOOGONIK(Component AAKDAINNPBB, bool JLDANEKNAAH)
	{
		if (!(AAKDAINNPBB == null) && !(AAKDAINNPBB.gameObject == null))
		{
			UIElementSwitch.LHOJMEIKEBA(AAKDAINNPBB, JLDANEKNAAH);
		}
	}

	public static void BGEOHDGJPOC(GameObject FCPHELHEKAD, float LDFDKFBCNIF)
	{
		if (LDFDKFBCNIF > 0f)
		{
			UnityEngine.Object.Destroy(FCPHELHEKAD, LDFDKFBCNIF);
		}
		else
		{
			UnityEngine.Object.Destroy(FCPHELHEKAD);
		}
	}

	public static bool JFJACGAEODM()
	{
		//IL_0001: Invalid comparison between Unknown and I4
		if ((int)/*Error near IL_0003: Stack underflow*/ <= 4)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ <= /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000c: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000e: Stack underflow*/ != /*Error near IL_000e: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public static void JBILCBECIBG(Camera CHDILGJOOFN, Vector3 MJKKFAGFKPA, RectTransform DINGIBIDNNF, RectTransform IEJKEFNCMNK, Camera NKAPEHMHMDB, Vector2 MKEMAJFGGCH)
	{
		if (NKAPEHMHMDB != null && CHDILGJOOFN != null && DINGIBIDNNF != null && IEJKEFNCMNK != null)
		{
			Vector3 vector = NKAPEHMHMDB.WorldToScreenPoint(MJKKFAGFKPA);
			RectTransformUtility.ScreenPointToLocalPointInRectangle(DINGIBIDNNF, vector, CHDILGJOOFN, out var localPoint);
			IEJKEFNCMNK.anchoredPosition = localPoint + MKEMAJFGGCH;
		}
	}

	public static double HPINLOFAHFH(Animation NGGAGLCLPCC, string EFGBOBEHCGC)
	{
		if (NGGAGLCLPCC == null)
		{
			return 0.0;
		}
		AnimationClip clip = NGGAGLCLPCC.GetClip(EFGBOBEHCGC);
		if (clip != null)
		{
			return clip.length;
		}
		LoggerHelper.Error(NGGAGLCLPCC.gameObject.name + " " + EFGBOBEHCGC + "动画没有找到!!");
		return 0.0;
	}

	public static Vector2 IGKJFKCLKMK(Camera CHDILGJOOFN, Vector3 MJKKFAGFKPA, RectTransform DINGIBIDNNF, Camera NKAPEHMHMDB)
	{
		Vector3 vector = NKAPEHMHMDB.WorldToScreenPoint(MJKKFAGFKPA);
		RectTransformUtility.ScreenPointToLocalPointInRectangle(DINGIBIDNNF, vector, CHDILGJOOFN, out var localPoint);
		return localPoint;
	}

	public static void DAHPOLIBLNN(GameObject IIHMKDNGOAA, Vector3 DHGMFPJDFNG)
	{
		IIHMKDNGOAA.transform.localEulerAngles = DHGMFPJDFNG;
	}

	public static List<Dictionary<T1, T2>> JAGLKDNKNOJ<T1, T2>(object BPNAMLNEDMJ)
	{
		List<Dictionary<T1, T2>> list = null;
		LACJHPEEBJD lACJHPEEBJD = (LACJHPEEBJD)BPNAMLNEDMJ;
		if (lACJHPEEBJD != null)
		{
			list = new List<Dictionary<T1, T2>>();
			for (int i = 1; i <= lACJHPEEBJD.LFBGOBBCKDE; i++)
			{
				LACJHPEEBJD lACJHPEEBJD2 = (LACJHPEEBJD)lACJHPEEBJD.JOKJKBCBJAG((object)i);
				if (lACJHPEEBJD2 != null)
				{
					HIEOJALPFMN<T1, T2> CS_0024_003C_003E8__locals3 = new HIEOJALPFMN<T1, T2>();
					CS_0024_003C_003E8__locals3.tempDictionary = new Dictionary<T1, T2>();
					lACJHPEEBJD2.HJKKADLIFFF((T1 key, T2 value) =>
					{
						CS_0024_003C_003E8__locals3.tempDictionary.set_Item(key, value);
					});
					list.Add(CS_0024_003C_003E8__locals3.tempDictionary);
				}
			}
		}
		return list;
	}

	public static Type HOMAPEGPGEP(Type IHFLACKNAPD, Type HMMJBEPLKEG)
	{
		return typeof(Dictionary<, >).MakeGenericType(IHFLACKNAPD, HMMJBEPLKEG);
	}

	public static void IKFEKJOELCN(GameObject IIHMKDNGOAA, Vector3 HIBJHKBGELE)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF1*/;
	}

	public static void FPNPPHIPMGF(GameObject EPCMFJADIGC, bool ECACABAAFDJ)
	{
		FPNPPHIPMGF(EPCMFJADIGC?.transform, ECACABAAFDJ);
	}

	public static void CKBFGMIMCPB(Transform EPCMFJADIGC, int CHJBMNKFFHG, bool ECACABAAFDJ)
	{
		if (EPCMFJADIGC != null)
		{
			Transform child = EPCMFJADIGC.GetChild(CHJBMNKFFHG);
			if (child != null)
			{
				child.gameObject.SetActive(ECACABAAFDJ);
				return;
			}
			LoggerHelper.Error("找不到对象" + EPCMFJADIGC.name + "的子物体:" + CHJBMNKFFHG);
		}
		else
		{
			LoggerHelper.Error("设置active对象为空！");
		}
	}

	public static void NMJBENFMHEF(GameObject IIHMKDNGOAA, Vector3 NLEPJEHDPIN)
	{
		IIHMKDNGOAA.transform.localScale = NLEPJEHDPIN;
	}

	public static void LDDAGPILMGO(Transform IIHMKDNGOAA, Quaternion LLKOLAIIBDB)
	{
		IIHMKDNGOAA.localRotation = LLKOLAIIBDB;
	}

	public static List<uint> CGNGGDFNEIJ(IList<object> BBDDJFOGABC)
	{
		if (BBDDJFOGABC != null)
		{
			if (BBDDJFOGABC is IList<EOICOPLMKAL> cCIHMFCHFHP)
			{
				return CGNGGDFNEIJ(cCIHMFCHFHP);
			}
			if (BBDDJFOGABC is IList<CCLIEPEBJPB> bBDDJFOGABC)
			{
				return CGNGGDFNEIJ(bBDDJFOGABC);
			}
			if (BBDDJFOGABC is IList<PACDLCIAFCK> bBDDJFOGABC2)
			{
				return CGNGGDFNEIJ(bBDDJFOGABC2);
			}
			if (BBDDJFOGABC is IList<BBIPLPPPFFN> bBDDJFOGABC3)
			{
				return CGNGGDFNEIJ(bBDDJFOGABC3);
			}
			if (BBDDJFOGABC is IList<PBABGDFGAPJ> bBDDJFOGABC4)
			{
				return CGNGGDFNEIJ(bBDDJFOGABC4);
			}
		}
		LoggerHelper.Error("ConvertToItemIdList未适配的类型!");
		return null;
	}

	public static Component HFMEFJCGCLA(Transform IIHMKDNGOAA, string IIFNEBFEMAN, Type PAPJDGEPNMB)
	{
		Transform transform = IIHMKDNGOAA.Find(IIFNEBFEMAN);
		if (!(transform == null))
		{
			return transform.GetComponent(PAPJDGEPNMB);
		}
		return null;
	}

	public static void CDGBJPIFIIN(Transform NMMILDIJDLE, GameObject IIFNEBFEMAN)
	{
		IIFNEBFEMAN.transform.SetParent(NMMILDIJDLE);
	}

	public static Component EDKDAPFBELC(Transform IIHMKDNGOAA, Type PAPJDGEPNMB)
	{
		return IIHMKDNGOAA.GetComponentInChildren(PAPJDGEPNMB);
	}

	public static bool HPMPMEAOIDN(object BPNAMLNEDMJ, bool DCDNNMAFIEN = false)
	{
		if (BPNAMLNEDMJ == null)
		{
			return DCDNNMAFIEN;
		}
		return (bool)BPNAMLNEDMJ;
	}

	public static void BGEOHDGJPOC(Transform PPJGFEAOAKE, float LDFDKFBCNIF)
	{
		if (PPJGFEAOAKE != null)
		{
			if (LDFDKFBCNIF > 0f)
			{
				UnityEngine.Object.Destroy(PPJGFEAOAKE.gameObject, LDFDKFBCNIF);
			}
			else
			{
				UnityEngine.Object.Destroy(PPJGFEAOAKE.gameObject);
			}
		}
	}

	public static void LPENKHBLPIK(string IEELGIJIDAL, Action<bool, string> JJKNCOLEFOO)
	{
		JJKNCOLEFOO?.Invoke(arg1: true, IEELGIJIDAL);
	}

	public static List<uint> FDFMNAFFGIA(IList<uint> ANGPADBCDFA)
	{
		if (ANGPADBCDFA == null)
		{
			return null;
		}
		List<uint> list = ANGPADBCDFA.ToList();
		list.Sort((uint l, uint r) =>
		{
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(l);
			OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(r);
			return (dataById.LLHOLOLDGHL == dataById2.LLHOLOLDGHL) ? ((int)(dataById.IHCHOJFOAAJ - dataById2.IHCHOJFOAAJ)) : (dataById.LLHOLOLDGHL - dataById2.LLHOLOLDGHL);
		});
		return list;
	}

	public static Component KDKIIMDDIBM(Transform IIHMKDNGOAA, Type PAPJDGEPNMB)
	{
		return IIHMKDNGOAA.gameObject.AddComponent(PAPJDGEPNMB);
	}

	public static bool GFJAHKLEODB(string EFBNCCHMFCE, int MCDAKDBJJPP = 7)
	{
		return EFBNCCHMFCE.Length > MCDAKDBJJPP;
	}

	public static void BGEOHDGJPOC(Transform PPJGFEAOAKE)
	{
		if (PPJGFEAOAKE != null)
		{
			UnityEngine.Object.Destroy(PPJGFEAOAKE.gameObject);
		}
	}

	public static void KIGGLBFMIML(Tween NPCHHNHDMCO, bool PNPKGJGDIMB = false)
	{
		if (NPCHHNHDMCO == null)
		{
			LoggerHelper.Error("tween is null!");
		}
		else
		{
			NPCHHNHDMCO.Kill(PNPKGJGDIMB);
		}
	}

	public static List<uint> CGNGGDFNEIJ(LACJHPEEBJD KCFPHCCKLHD)
	{
		GADMNAFGNGJ CS_0024_003C_003E8__locals7 = new GADMNAFGNGJ();
		CS_0024_003C_003E8__locals7.result = new List<uint>();
		KCFPHCCKLHD.HJKKADLIFFF((int index, object data) =>
		{
			if (data != null)
			{
				if (!(data is EOICOPLMKAL eOICOPLMKAL))
				{
					if (!(data is CCLIEPEBJPB cCLIEPEBJPB))
					{
						if (!(data is PACDLCIAFCK pACDLCIAFCK))
						{
							if (!(data is BBIPLPPPFFN bBIPLPPPFFN))
							{
								if (data is PBABGDFGAPJ pBABGDFGAPJ)
								{
									PBABGDFGAPJ pBABGDFGAPJ2 = pBABGDFGAPJ;
									CS_0024_003C_003E8__locals7.result.Add(pBABGDFGAPJ2.KOKKEMABOMA);
								}
							}
							else
							{
								BBIPLPPPFFN bBIPLPPPFFN2 = bBIPLPPPFFN;
								CS_0024_003C_003E8__locals7.result.Add(bBIPLPPPFFN2.CICBJAGANKJ);
							}
						}
						else
						{
							PACDLCIAFCK pACDLCIAFCK2 = pACDLCIAFCK;
							CS_0024_003C_003E8__locals7.result.Add(pACDLCIAFCK2.HLBEMDFFEFE.IHCHOJFOAAJ);
						}
					}
					else
					{
						CCLIEPEBJPB cCLIEPEBJPB2 = cCLIEPEBJPB;
						CS_0024_003C_003E8__locals7.result.Add(cCLIEPEBJPB2.CMJCEJMNODO);
					}
				}
				else
				{
					EOICOPLMKAL eOICOPLMKAL2 = eOICOPLMKAL;
					CS_0024_003C_003E8__locals7.result.Add(eOICOPLMKAL2.OMPKIALFHKL);
				}
			}
		});
		return CS_0024_003C_003E8__locals7.result;
	}

	public static void EJIOKCJNFOL(GameObject AAKDAINNPBB, bool JLDANEKNAAH, bool PBNOFEBBOGG = true)
	{
		if (AAKDAINNPBB == null)
		{
			return;
		}
		if (PBNOFEBBOGG && UIElementSwitch.showPlatformHook.TryGetValue(AAKDAINNPBB, out var value))
		{
			Component component = value.DHAHANAGPJP(JNPNBDMGFKB.JEJPLLIPMBJ.PlayStation);
			if (component != null && component.gameObject == AAKDAINNPBB && component is GFPSHintContainer gFPSHintContainer)
			{
				if (JLDANEKNAAH)
				{
					gFPSHintContainer.FODDKIJLOPH(NLANONOBGJO.CrossPlatform);
				}
				else
				{
					gFPSHintContainer.EJCDAKPPOKM(NLANONOBGJO.CrossPlatform);
				}
			}
		}
		UIElementSwitch.FPNPPHIPMGF(AAKDAINNPBB, JLDANEKNAAH);
	}

	public static List<uint> CGNGGDFNEIJ(IList<EOICOPLMKAL> CCIHMFCHFHP)
	{
		List<uint> list = new List<uint>();
		foreach (EOICOPLMKAL item in CCIHMFCHFHP)
		{
			list.Add(item.OMPKIALFHKL);
		}
		return list;
	}

	public static bool INEEMCOPPKJ(Component AAKDAINNPBB)
	{
		if (AAKDAINNPBB == null)
		{
			return false;
		}
		if (!UIElementSwitch.IKLJGGMOBJA(AAKDAINNPBB, JNPNBDMGFKB.JEJPLLIPMBJ.PC))
		{
			return UIElementSwitch.IKLJGGMOBJA(AAKDAINNPBB, JNPNBDMGFKB.JEJPLLIPMBJ.Mobile);
		}
		return true;
	}

	public static Component KDKIIMDDIBM(GameObject IIHMKDNGOAA, Type PAPJDGEPNMB)
	{
		return IIHMKDNGOAA.AddComponent(PAPJDGEPNMB);
	}

	public static bool JONMPDBOIKA(Component AAKDAINNPBB)
	{
		if (AAKDAINNPBB == null)
		{
			return false;
		}
		return UIElementSwitch.MNJLGKIMIGP(AAKDAINNPBB);
	}

	public static IDictionary DIKJJBHOPLA(Type IHFLACKNAPD, Type HMMJBEPLKEG)
	{
		return (IDictionary)Activator.CreateInstance(HOMAPEGPGEP(IHFLACKNAPD, HMMJBEPLKEG));
	}

	public static void HCACLDKOOCC(string IHIJNGMLPPK)
	{
		LoggerHelper.Error(IHIJNGMLPPK);
	}

	public static void CDGBJPIFIIN(Transform NMMILDIJDLE, Transform IIFNEBFEMAN)
	{
		IIFNEBFEMAN.SetParent(NMMILDIJDLE);
	}

	public static double PEEJCHDHGOK(object BPNAMLNEDMJ, double DCDNNMAFIEN = -1.0)
	{
		if (BPNAMLNEDMJ == null)
		{
			return DCDNNMAFIEN;
		}
		return (double)BPNAMLNEDMJ;
	}

	public static void ABABFFDGNDJ(Transform EPCMFJADIGC, bool ECACABAAFDJ)
	{
		if (EPCMFJADIGC != null)
		{
			for (int i = 0; i < EPCMFJADIGC.childCount; i++)
			{
				EPCMFJADIGC.GetChild(i).KJKHOEOBEPE(ECACABAAFDJ);
			}
		}
		else
		{
			LoggerHelper.Error("设置active对象为空！");
		}
	}

	public static void BOCNBCKMHOI(GameObject LLJMDMEOLKJ, bool ECACABAAFDJ)
	{
		if (LLJMDMEOLKJ == null)
		{
			LoggerHelper.Error("设置gameObject对象为空！");
		}
		else
		{
			LLJMDMEOLKJ.BOCNBCKMHOI(ECACABAAFDJ);
		}
	}

	public static void NMJBENFMHEF(Transform IIHMKDNGOAA, Vector3 NLEPJEHDPIN)
	{
		IIHMKDNGOAA.localScale = NLEPJEHDPIN;
	}

	public static List<uint> CGNGGDFNEIJ(IList<BBIPLPPPFFN> BBDDJFOGABC)
	{
		List<uint> list = new List<uint>();
		foreach (BBIPLPPPFFN item in BBDDJFOGABC)
		{
			list.Add(item.CICBJAGANKJ);
		}
		return list;
	}

	public static Action PIANMPLONCF(object BPNAMLNEDMJ)
	{
		HEMOFEBKPBA hEMOFEBKPBA = (HEMOFEBKPBA)BPNAMLNEDMJ;
		if (hEMOFEBKPBA == null)
		{
			return null;
		}
		return hEMOFEBKPBA.BHHGAOODPKH;
	}

	public static int PKJPHFKJKFG(Enum ILCDDLDDHCM)
	{
		return (int)(object)ILCDDLDDHCM;
	}

	public static void BOCNBCKMHOI(List<Component> ILMGCCFPDEN, bool ECACABAAFDJ)
	{
		if (ILMGCCFPDEN != null)
		{
			for (int i = 0; i < ILMGCCFPDEN.Count; i++)
			{
				BOCNBCKMHOI(ILMGCCFPDEN.get_Item(i), ECACABAAFDJ);
			}
		}
	}

	public static void DILJFABMIPI(this GameObject AAKDAINNPBB, bool JLDANEKNAAH)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Read out of bounds.*/;
	}

	public static void JDBICMFCDPD(string IHIJNGMLPPK)
	{
	}

	public static void BOCNBCKMHOI(Component[] ILMGCCFPDEN, bool ECACABAAFDJ)
	{
		if (ILMGCCFPDEN != null)
		{
			for (int i = 0; i < ILMGCCFPDEN.Length; i++)
			{
				BOCNBCKMHOI(ILMGCCFPDEN[i], ECACABAAFDJ);
			}
		}
	}

	public static Component[] DFGEHJCBKOF(Transform IIHMKDNGOAA, Type PAPJDGEPNMB)
	{
		return IIHMKDNGOAA.GetComponentsInChildren(PAPJDGEPNMB);
	}

	public static List<uint> CGNGGDFNEIJ(IList<PBABGDFGAPJ> BBDDJFOGABC)
	{
		List<uint> list = new List<uint>();
		foreach (PBABGDFGAPJ item in BBDDJFOGABC)
		{
			list.Add(item.KOKKEMABOMA);
		}
		return list;
	}

	public static List<T> EOLMDKKLNLC<T>(object BPNAMLNEDMJ)
	{
		List<T> list = null;
		LACJHPEEBJD lACJHPEEBJD = (LACJHPEEBJD)BPNAMLNEDMJ;
		if (lACJHPEEBJD != null)
		{
			list = new List<T>();
			for (int i = 1; i <= lACJHPEEBJD.LFBGOBBCKDE; i++)
			{
				list.Add((T)lACJHPEEBJD.JOKJKBCBJAG((object)i));
			}
		}
		return list;
	}

	public static void IHNJBBGADJC(Camera CHDILGJOOFN, Vector3 MJKKFAGFKPA, RectTransform DINGIBIDNNF, RectTransform IEJKEFNCMNK, Camera NKAPEHMHMDB)
	{
		if (NKAPEHMHMDB != null && CHDILGJOOFN != null && DINGIBIDNNF != null && IEJKEFNCMNK != null)
		{
			Vector3 vector = NKAPEHMHMDB.WorldToScreenPoint(MJKKFAGFKPA);
			RectTransformUtility.ScreenPointToLocalPointInRectangle(DINGIBIDNNF, vector, CHDILGJOOFN, out var localPoint);
			IEJKEFNCMNK.anchoredPosition = localPoint;
		}
	}

	public static bool FFAMNNKKNJD()
	{
		return Application.platform == RuntimePlatform.Android;
	}

	public static void CKBFGMIMCPB(Component EPCMFJADIGC, int CHJBMNKFFHG, bool ECACABAAFDJ)
	{
		CKBFGMIMCPB(EPCMFJADIGC.transform, CHJBMNKFFHG, ECACABAAFDJ);
	}

	public static float BNNEALFNMGH(object BPNAMLNEDMJ, float DCDNNMAFIEN = -1f)
	{
		if (BPNAMLNEDMJ == null)
		{
			return DCDNNMAFIEN;
		}
		return (float)BPNAMLNEDMJ;
	}

	public static AMDEFBFAKCJ.MCCINIILHMP MOBJEDBHJHD(long GLMHFKJLMDP, uint OAELGBLPDHM = 140046u)
	{
		return new AMDEFBFAKCJ.MCCINIILHMP(GLMHFKJLMDP, (AMDEFBFAKCJ.NIOHONHKAHH)OAELGBLPDHM);
	}

	public static Dictionary<T1, T2> JENAPGABBHO<T1, T2>(object BPNAMLNEDMJ)
	{
		OBDKLPEEFAC<T1, T2> CS_0024_003C_003E8__locals4 = new OBDKLPEEFAC<T1, T2>();
		CS_0024_003C_003E8__locals4.resultDictionary = null;
		LACJHPEEBJD lACJHPEEBJD = (LACJHPEEBJD)BPNAMLNEDMJ;
		if (lACJHPEEBJD != null)
		{
			CS_0024_003C_003E8__locals4.resultDictionary = new Dictionary<T1, T2>();
			lACJHPEEBJD.HJKKADLIFFF((T1 key, T2 value) =>
			{
				CS_0024_003C_003E8__locals4.resultDictionary.set_Item(key, value);
			});
		}
		return CS_0024_003C_003E8__locals4.resultDictionary;
	}

	public static void IKFEKJOELCN(Transform IIHMKDNGOAA, Vector3 HIBJHKBGELE)
	{
		IIHMKDNGOAA.localPosition = HIBJHKBGELE;
	}

	public static Vector2 LMCJEDNDHFI(GameObject LLJMDMEOLKJ)
	{
		if (LLJMDMEOLKJ == null)
		{
			return Vector2.zero;
		}
		RectTransform component = LLJMDMEOLKJ.GetComponent<RectTransform>();
		if (component != null)
		{
			return component.rect.size;
		}
		return Vector2.zero;
	}

	public static void IGBFNBBEDJH(FAKAOGGEFPN OOOGHJHIOOK)
	{
		if (OOOGHJHIOOK != null)
		{
			BEOOOJEHFDD.OJAEMJINOLK lCHDHKPOFMB = new BEOOOJEHFDD.OJAEMJINOLK(new RolePublicCmdData(OOOGHJHIOOK, 0L));
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommanderInfoCardDialogV2, lCHDHKPOFMB);
		}
	}

	public static Array ONIHAKIHCKM(Type CDIPFANGEPI, int ODCLEJNOGJF)
	{
		return Array.CreateInstance(CDIPFANGEPI, ODCLEJNOGJF);
	}

	private static bool OJPEIPDKEPC(RectTransform KFDHPCJLIPL, RectTransform HPFIIAAENEO)
	{
		if (HPFIIAAENEO == null)
		{
			throw new ArgumentException();
		}
		Camera camera = Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA;
		Vector3 vector = camera.WorldToScreenPoint(HPFIIAAENEO.position);
		return RectTransformUtility.RectangleContainsScreenPoint(KFDHPCJLIPL, vector, camera);
	}

	public static Component HFDJAMHIMAA(Transform IIHMKDNGOAA, Type PAPJDGEPNMB)
	{
		return IIHMKDNGOAA.GetComponent(PAPJDGEPNMB);
	}

	public static void CKBFGMIMCPB(GameObject EPCMFJADIGC, int CHJBMNKFFHG, bool ECACABAAFDJ)
	{
		CKBFGMIMCPB(EPCMFJADIGC.transform, CHJBMNKFFHG, ECACABAAFDJ);
	}

	public static List<uint> CGNGGDFNEIJ(IList<CCLIEPEBJPB> BBDDJFOGABC)
	{
		List<uint> list = new List<uint>();
		foreach (CCLIEPEBJPB item in BBDDJFOGABC)
		{
			list.Add(item.CMJCEJMNODO);
		}
		return list;
	}

	public static Component HFMEFJCGCLA(GameObject IIHMKDNGOAA, string IIFNEBFEMAN, Type PAPJDGEPNMB)
	{
		Transform transform = IIHMKDNGOAA.transform.Find(IIFNEBFEMAN);
		if (!(transform == null))
		{
			return transform.GetComponent(PAPJDGEPNMB);
		}
		return null;
	}

	public static IList LBHKBGOHNAB(Type PAPJDGEPNMB)
	{
		return (IList)Activator.CreateInstance(JMDNCKBLBIC(PAPJDGEPNMB));
	}

	public static void FPNPPHIPMGF(Component EPCMFJADIGC, bool ECACABAAFDJ)
	{
		FPNPPHIPMGF(EPCMFJADIGC?.transform, ECACABAAFDJ);
	}

	private static RectTransform CAIHCDLGJPI(RectTransform FCMKJABEDAA, RectTransform HPFIIAAENEO)
	{
		Transform transform = null;
		for (int i = 0; i < FCMKJABEDAA.childCount; i++)
		{
			if (FCMKJABEDAA.GetChild(i) == HPFIIAAENEO)
			{
				if (i < FCMKJABEDAA.childCount - 1)
				{
					transform = FCMKJABEDAA.GetChild(i + 1);
				}
				break;
			}
		}
		if (!(transform == null))
		{
			return transform.GetComponent<RectTransform>();
		}
		return null;
	}

	private static RectTransform AHGEMECGDPD(RectTransform FCMKJABEDAA, RectTransform HPFIIAAENEO)
	{
		Transform transform = null;
		for (int i = 0; i < FCMKJABEDAA.childCount; i++)
		{
			if (FCMKJABEDAA.GetChild(i) == HPFIIAAENEO)
			{
				if (i > 0)
				{
					transform = FCMKJABEDAA.GetChild(i - 1);
				}
				break;
			}
		}
		if (!(transform == null))
		{
			return transform.GetComponent<RectTransform>();
		}
		return null;
	}

	public static T FJPIPGCNEAJ<T>(object BPNAMLNEDMJ, T DCDNNMAFIEN)
	{
		if (BPNAMLNEDMJ == null)
		{
			return DCDNNMAFIEN;
		}
		return (T)BPNAMLNEDMJ;
	}

	[IteratorStateMachine(typeof(CEHCBELODJC))]
	private static IEnumerator MKDICDIKDME(string FMBBPDFFBOA, EBDIIBOBAGN JJKNCOLEFOO)
	{
		//yield-return decompiler failed: Could not find currentField
		return new CEHCBELODJC(0)
		{
			url = FMBBPDFFBOA,
			callback = JJKNCOLEFOO
		};
	}

	public static void BGEOHDGJPOC(Sprite IFECOKPIPNB)
	{
		UnityEngine.Object.Destroy(IFECOKPIPNB.texture);
		UnityEngine.Object.Destroy(IFECOKPIPNB);
	}

	public static List<uint> KEDMOBMBEED()
	{
		return new List<uint>();
	}

	public static char JJAPGCKLAME(string HKALECDKCIC, int GBFDGLCHEBG, char OFFDPOOEMOO)
	{
		return char.GetUnicodeCategory(OFFDPOOEMOO) switch
		{
			UnicodeCategory.UppercaseLetter => OFFDPOOEMOO, 
			UnicodeCategory.LowercaseLetter => OFFDPOOEMOO, 
			UnicodeCategory.ModifierLetter => OFFDPOOEMOO, 
			UnicodeCategory.OtherLetter => OFFDPOOEMOO, 
			UnicodeCategory.NonSpacingMark => OFFDPOOEMOO, 
			UnicodeCategory.DecimalDigitNumber => OFFDPOOEMOO, 
			UnicodeCategory.SpaceSeparator => OFFDPOOEMOO, 
			UnicodeCategory.DashPunctuation => OFFDPOOEMOO, 
			UnicodeCategory.FinalQuotePunctuation => OFFDPOOEMOO, 
			UnicodeCategory.OtherPunctuation => OFFDPOOEMOO, 
			UnicodeCategory.MathSymbol => OFFDPOOEMOO, 
			UnicodeCategory.ModifierSymbol => OFFDPOOEMOO, 
			_ => '\0', 
		};
	}

	public static ParticleSystem[] DJMPOBLMHAE(GameObject IIHMKDNGOAA)
	{
		return IIHMKDNGOAA.GetComponentsInChildren<ParticleSystem>();
	}

	public static void BOCNBCKMHOI(Component AAKDAINNPBB, bool ECACABAAFDJ)
	{
		if (AAKDAINNPBB == null)
		{
			LoggerHelper.Error("设置component对象为空！");
		}
		else
		{
			BOCNBCKMHOI(AAKDAINNPBB.gameObject, ECACABAAFDJ);
		}
	}

	public static void CDGBJPIFIIN(Transform NMMILDIJDLE, Transform IIFNEBFEMAN, bool DEOFNMNBAKN)
	{
		IIFNEBFEMAN.SetParent(NMMILDIJDLE, DEOFNMNBAKN);
	}

	[AsyncStateMachine(typeof(IGIJNDEGJEJ))]
	public static UniTaskVoid HDEDIAFPEKN(ScrollRect DGDEAALIDFK, RectTransform HPFIIAAENEO, float BIOCKGJNEOP = 0f, int EFAPDDJHCIG = 1, float LMPJEBJIPKF = 0.5f, float MKLGCENPBKL = 0f)
	{
		IGIJNDEGJEJ stateMachine = default;
		stateMachine.scrollRect = DGDEAALIDFK;
		stateMachine.cell = HPFIIAAENEO;
		stateMachine.spacing = BIOCKGJNEOP;
		stateMachine.visibleCountOffset = EFAPDDJHCIG;
		stateMachine.duration = MKLGCENPBKL;
		stateMachine._003C_003Et__builder = AsyncUniTaskVoidMethodBuilder.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = stateMachine._003C_003Et__builder;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}
}
