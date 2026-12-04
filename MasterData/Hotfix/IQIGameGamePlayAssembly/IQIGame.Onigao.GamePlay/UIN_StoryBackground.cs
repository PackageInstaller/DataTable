using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_StoryBackground : UIBaseNode
{
	protected class UIB_UIN_SpeakerItem
	{
		public GameObject rollBg { get; protected set; }

		public ExRawImage img_bg { get; protected set; }

		public ExRawImage rollBG_1 { get; protected set; }

		public ExRawImage rollBG_2 { get; protected set; }

		public CanvasGroup uIN_StoryBackground { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("rollBg", out var value);
			rollBg = value;
			__binding.TryGetVariableValue<ExRawImage>("img_bg", out var value2);
			img_bg = value2;
			__binding.TryGetVariableValue<ExRawImage>("rollBG_1", out var value3);
			rollBG_1 = value3;
			__binding.TryGetVariableValue<ExRawImage>("rollBG_2", out var value4);
			rollBG_2 = value4;
			__binding.TryGetVariableValue<CanvasGroup>("uIN_StoryBackground", out var value5);
			uIN_StoryBackground = value5;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CShowBackground_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public UIN_StoryBackground _003C_003E4__this;

		public EStoryBackGroundType backGroundType;

		public string imagePath;

		private int _003CnVersion_003E5__2;

		private Cysharp.Threading.Tasks.YieldAwaitable.Awaiter _003C_003Eu__1;

		private UniTask<Texture>.Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			UIN_StoryBackground uIN_StoryBackground = _003C_003E4__this;
			bool result;
			try
			{
				Cysharp.Threading.Tasks.YieldAwaitable.Awaiter awaiter2;
				UniTask<Texture>.Awaiter awaiter;
				Texture result2;
				Texture result3;
				switch (num)
				{
				default:
					_003CnVersion_003E5__2 = ++uIN_StoryBackground._loadVersion;
					uIN_StoryBackground._backGroundType = backGroundType;
					uIN_StoryBackground._imagePath = imagePath;
					awaiter2 = UniTask.Yield().GetAwaiter();
					if (!awaiter2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
						return;
					}
					goto IL_00a9;
				case 0:
					awaiter2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a9;
				case 1:
					awaiter = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_017d;
				case 2:
					{
						awaiter = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0239;
					}
					IL_01d8:
					awaiter = uIN_StoryBackground.LoadTexture(imagePath).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__2 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0239;
					IL_00a9:
					awaiter2.GetResult();
					if (_003CnVersion_003E5__2 == uIN_StoryBackground._loadVersion && uIN_StoryBackground.isActive && !uIN_StoryBackground.isDisposed)
					{
						switch (backGroundType)
						{
						case EStoryBackGroundType.Delete:
							uIN_StoryBackground.ui.img_bg.gameObject.SetActive(value: false);
							result = false;
							goto end_IL_000e;
						case EStoryBackGroundType.Asset:
							break;
						case EStoryBackGroundType.Roll:
							goto IL_01d8;
						default:
							goto end_IL_000f;
						}
						awaiter = uIN_StoryBackground.LoadTexture(imagePath).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_017d;
					}
					result = false;
					goto end_IL_000e;
					IL_017d:
					result2 = awaiter.GetResult();
					if (_003CnVersion_003E5__2 == uIN_StoryBackground._loadVersion && uIN_StoryBackground.isActive && !uIN_StoryBackground.isDisposed)
					{
						uIN_StoryBackground.ui.img_bg.texture = result2;
						uIN_StoryBackground.ui.img_bg.gameObject.SetActive(value: true);
						break;
					}
					result = false;
					goto end_IL_000e;
					IL_0239:
					result3 = awaiter.GetResult();
					if (_003CnVersion_003E5__2 == uIN_StoryBackground._loadVersion && uIN_StoryBackground.isActive && !uIN_StoryBackground.isDisposed)
					{
						uIN_StoryBackground.ui.rollBG_1.texture = result3;
						uIN_StoryBackground.ui.rollBG_2.texture = result3;
						uIN_StoryBackground.ui.rollBg.gameObject.SetActive(value: true);
						uIN_StoryBackground.StartBgRoll();
						break;
					}
					result = false;
					goto end_IL_000e;
					end_IL_000f:
					break;
				}
				result = true;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadTexture_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<Texture> _003C_003Et__builder;

		public UIN_StoryBackground _003C_003E4__this;

		public string path;

		private UniTask<Texture>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			UIN_StoryBackground uIN_StoryBackground = _003C_003E4__this;
			Texture result;
			try
			{
				UniTask<Texture>.Awaiter awaiter;
				if (num != 0)
				{
					awaiter = uIN_StoryBackground.resLoader.LoadABAssetAwait<Texture>(path).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = awaiter.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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

	private EStoryBackGroundType _backGroundType;

	private RenderTexture _blackGroundRT;

	private string _imagePath;

	private int _loadVersion;

	private Tweener _rollBg;

	public bool autoDelete;

	protected UIB_UIN_SpeakerItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_SpeakerItem();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		isUpdate = true;
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		Reset();
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public bool Equals(EStoryBackGroundType backGroundType, string imagePath)
	{
		switch (backGroundType)
		{
		default:
			if (backGroundType == _backGroundType)
			{
				return imagePath == _imagePath;
			}
			return false;
		case EStoryBackGroundType.None:
			return true;
		case EStoryBackGroundType.Delete:
			return false;
		}
	}

	[AsyncStateMachine(typeof(_003CShowBackground_003Ed__21))]
	public UniTask<bool> ShowBackground(EStoryBackGroundType backGroundType, string imagePath)
	{
		_003CShowBackground_003Ed__21 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.backGroundType = backGroundType;
		stateMachine.imagePath = imagePath;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private void StartBgRoll()
	{
		StopBgRoll();
		float x = ui.rollBG_1.rectTransform.sizeDelta.x;
		Vector3 rStartPos = new Vector3(x, 0f, 0f);
		_rollBg = DOTween.To(endValue: new Vector3(0f - x, 0f, 0f), getter: () => ui.rollBG_1.rectTransform.localPosition, setter: (Vector3 vector) =>
		{
			ui.rollBG_1.rectTransform.localPosition = vector;
			ui.rollBG_2.rectTransform.localPosition = vector + rStartPos;
		}, duration: 2f).SetEase(Ease.Linear).SetLoops(-1);
	}

	private void StopBgRoll()
	{
		_rollBg?.Kill();
		_rollBg = null;
		float x = ui.rollBG_1.rectTransform.sizeDelta.x;
		Vector3 localPosition = new Vector3(x, 0f, 0f);
		ui.rollBG_1.rectTransform.localPosition = Vector3.zero;
		ui.rollBG_2.rectTransform.localPosition = localPosition;
	}

	[AsyncStateMachine(typeof(_003CLoadTexture_003Ed__24))]
	private UniTask<Texture> LoadTexture(string path)
	{
		_003CLoadTexture_003Ed__24 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<Texture>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.path = path;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private void Reset()
	{
		transform.localPosition = Vector3.zero;
		transform.localScale = Vector3.one;
		_loadVersion++;
		ui.img_bg.gameObject.SetActive(value: false);
		ui.img_bg.texture = null;
		ui.rollBg.gameObject.SetActive(value: false);
		ui.uIN_StoryBackground.alpha = 1f;
		StopBgRoll();
		_backGroundType = EStoryBackGroundType.None;
		autoDelete = false;
		if (belongWindow is UIStory uIStory)
		{
			uIStory.HideEffect(gameObject);
		}
	}

	public float GetAlpha()
	{
		return ui.uIN_StoryBackground.alpha;
	}

	public void SetAlpha(float alpha)
	{
		ui.uIN_StoryBackground.alpha = alpha;
	}
}
