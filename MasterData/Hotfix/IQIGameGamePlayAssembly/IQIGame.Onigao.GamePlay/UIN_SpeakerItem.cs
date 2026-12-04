using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CfgTable;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_SpeakerItem : UIBaseNode
{
	protected class UIB_UIN_SpeakerItem
	{
		public Transform live2DParent { get; protected set; }

		public GameObject live2D { get; protected set; }

		public ExRawImage image { get; protected set; }

		public GameObject spine { get; protected set; }

		public RectTransform spineParent { get; protected set; }

		public CanvasGroup uIN_SpeakerItem { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<Transform>("live2DParent", out var value);
			live2DParent = value;
			__binding.TryGetVariableValue<GameObject>("live2D", out var value2);
			live2D = value2;
			__binding.TryGetVariableValue<ExRawImage>("image", out var value3);
			image = value3;
			__binding.TryGetVariableValue<GameObject>("spine", out var value4);
			spine = value4;
			__binding.TryGetVariableValue<RectTransform>("spineParent", out var value5);
			spineParent = value5;
			__binding.TryGetVariableValue<CanvasGroup>("uIN_SpeakerItem", out var value6);
			uIN_SpeakerItem = value6;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshInternal_003Ed__48 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public UIN_SpeakerItem _003C_003E4__this;

		public int npcID;

		public StorySpeakerConfig.EStorySpeakerType speakerType;

		public ExCanvas sortingCanvas;

		private int _003CnVersion_003E5__2;

		private int _003CnUniAnim_003E5__3;

		private UniTask.Awaiter _003C_003Eu__1;

		private UniTask<int>.Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			UIN_SpeakerItem uIN_SpeakerItem = _003C_003E4__this;
			bool result;
			try
			{
				UniTask.Awaiter awaiter2;
				UniTask<int>.Awaiter awaiter;
				int result2;
				switch (num)
				{
				default:
					uIN_SpeakerItem.Clear();
					_003CnVersion_003E5__2 = uIN_SpeakerItem._refreshVersion;
					uIN_SpeakerItem.npcID = npcID;
					uIN_SpeakerItem.speakerType = speakerType;
					uIN_SpeakerItem.ui.image.gameObject.SetActive(speakerType == StorySpeakerConfig.EStorySpeakerType.Image);
					uIN_SpeakerItem.ui.live2D.SetActive(speakerType == StorySpeakerConfig.EStorySpeakerType.Live2D);
					uIN_SpeakerItem.ui.spine.SetActive(speakerType == StorySpeakerConfig.EStorySpeakerType.Spine);
					uIN_SpeakerItem.transform.localScale = Vector3.one;
					if (npcID <= 0)
					{
						result = false;
					}
					else
					{
						CfgStoryNpc cfgStoryNpc = TableCenter.storyNpc.Get(npcID);
						if (cfgStoryNpc != null)
						{
							if (uIN_SpeakerItem.uniAnim > 0)
							{
								Singleton<UniAnimModule>.Instance.Remove(uIN_SpeakerItem.uniAnim);
								uIN_SpeakerItem.uniAnim = 0;
							}
							string bodyPrefab_fullPath = cfgStoryNpc.BodyPrefab_fullPath;
							string live2D = cfgStoryNpc.Live2D;
							string spine = cfgStoryNpc.Spine;
							uIN_SpeakerItem.sortingCanvas = sortingCanvas;
							_003CnUniAnim_003E5__3 = 0;
							if (speakerType == StorySpeakerConfig.EStorySpeakerType.Image)
							{
								awaiter2 = uIN_SpeakerItem.ShowModel(bodyPrefab_fullPath, uIN_SpeakerItem.ui.image.gameObject).GetAwaiter();
								if (!awaiter2.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = awaiter2;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
									return;
								}
								goto IL_0195;
							}
							if (speakerType == StorySpeakerConfig.EStorySpeakerType.Live2D)
							{
								awaiter = Singleton<UniAnimModule>.Instance.CreateAsync(UniAnimType.Live2D, live2D, uIN_SpeakerItem.ui.live2DParent, uIN_SpeakerItem.sortingCanvas.currCav.sortingLayerName, uIN_SpeakerItem.sortingCanvas.currCav.sortingOrder, isInteractive: false).GetAwaiter();
								if (!awaiter.IsCompleted)
								{
									num = (_003C_003E1__state = 1);
									_003C_003Eu__2 = awaiter;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
									return;
								}
								goto IL_023b;
							}
							if (speakerType != StorySpeakerConfig.EStorySpeakerType.Spine)
							{
								break;
							}
							awaiter = Singleton<UniAnimModule>.Instance.CreateAsync(UniAnimType.Spine, spine, uIN_SpeakerItem.ui.spineParent, string.Empty, 0, isInteractive: false).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__2 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_02d1;
						}
						result = false;
					}
					goto end_IL_000e;
				case 0:
					awaiter2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0195;
				case 1:
					awaiter = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_023b;
				case 2:
					{
						awaiter = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_02d1;
					}
					IL_023b:
					result2 = awaiter.GetResult();
					_003CnUniAnim_003E5__3 = result2;
					break;
					IL_0195:
					awaiter2.GetResult();
					break;
					IL_02d1:
					result2 = awaiter.GetResult();
					_003CnUniAnim_003E5__3 = result2;
					break;
				}
				if (_003CnVersion_003E5__2 != uIN_SpeakerItem._refreshVersion || !uIN_SpeakerItem.isActive || uIN_SpeakerItem.isDisposed)
				{
					if (_003CnUniAnim_003E5__3 > 0)
					{
						Singleton<UniAnimModule>.Instance.Remove(_003CnUniAnim_003E5__3);
					}
					result = false;
				}
				else
				{
					uIN_SpeakerItem.uniAnim = _003CnUniAnim_003E5__3;
					uIN_SpeakerItem._renderers.Clear();
					if (uIN_SpeakerItem.gameObject == null || (speakerType != StorySpeakerConfig.EStorySpeakerType.Image && uIN_SpeakerItem.uniAnim == 0))
					{
						result = false;
					}
					else
					{
						ParticleSystemRenderer[] componentsInChildren = uIN_SpeakerItem.gameObject.GetComponentsInChildren<ParticleSystemRenderer>();
						for (int i = 0; i < componentsInChildren.Length; i++)
						{
							if (componentsInChildren[i].enabled)
							{
								uIN_SpeakerItem._renderers.Add(componentsInChildren[i]);
							}
						}
						result = true;
					}
				}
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

	private UIEntityViewHelper _entityHelper;

	private int _refreshVersion;

	private static readonly Color activeColor = Color.white;

	private static readonly Color deactiveColor = new Color(79f / 255f, 79f / 255f, 79f / 255f, 1f);

	private List<ParticleSystemRenderer> _renderers = new List<ParticleSystemRenderer>();

	private Dictionary<Renderer, Color> _particleDefaultColor = new Dictionary<Renderer, Color>();

	public int uniAnim { get; private set; }

	public int npcID { get; private set; }

	public StorySpeakerConfig.EStorySpeakerType speakerType { get; set; }

	public GameObject imageModel { get; private set; }

	protected UIB_UIN_SpeakerItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	public ExCanvas sortingCanvas { get; private set; }

	public UniTask<bool> refreshTask { get; private set; } = UniTask.FromResult(value: true);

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
		Clear();
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		Clear();
	}

	public void Active()
	{
		UniAnim uniAnim = Singleton<UniAnimModule>.Instance.Get(this.uniAnim);
		if (uniAnim is Live2D live2D)
		{
			if (live2D.render != null)
			{
				live2D.render.ModelMultiplyColor = activeColor;
			}
		}
		else if (uniAnim is Spine spine)
		{
			if (spine.graphic != null)
			{
				spine.graphic.color = activeColor;
			}
		}
		else
		{
			SetImageColor(activeColor);
		}
		if (belongWindow is UIStory uIStory)
		{
			uIStory.ResetEffectIntensity(gameObject);
		}
		foreach (ParticleSystemRenderer renderer in _renderers)
		{
			if ((bool)renderer)
			{
				ResetRenderColor(renderer);
			}
		}
	}

	public void DeActive()
	{
		UniAnim uniAnim = Singleton<UniAnimModule>.Instance.Get(this.uniAnim);
		if (uniAnim is Live2D live2D)
		{
			if (live2D.render != null)
			{
				live2D.render.ModelMultiplyColor = deactiveColor;
			}
		}
		else if (uniAnim is Spine spine)
		{
			if ((bool)spine.graphic)
			{
				spine.graphic.color = deactiveColor;
			}
		}
		else
		{
			SetImageColor(deactiveColor);
		}
		if (belongWindow is UIStory uIStory)
		{
			uIStory.SetEffectIntensity(gameObject, 0.2f);
		}
		foreach (ParticleSystemRenderer renderer in _renderers)
		{
			if ((bool)renderer)
			{
				Material sharedMaterial = renderer.sharedMaterial;
				if (sharedMaterial == null || !sharedMaterial.HasProperty("_MainColor"))
				{
					(belongWindow as UIStory)?.LogUnsupportedParticleMaterial(renderer, sharedMaterial);
					continue;
				}
				Color.RGBToHSV(GetRenderDefaultColorWithCache(renderer), out var H, out var S, out var _);
				Color value = Color.HSVToRGB(H, S, 0.2f);
				renderer.material.SetColor("_MainColor", value);
			}
		}
	}

	public UniTask<bool> Refresh(StorySpeakerConfig.EStorySpeakerType speakerType, int npcID, ExCanvas sortingCanvas)
	{
		UniTaskCompletionSource<bool> uniTaskCompletionSource = new UniTaskCompletionSource<bool>();
		refreshTask = uniTaskCompletionSource.Task;
		CompleteRefresh(speakerType, npcID, sortingCanvas, uniTaskCompletionSource).Forget();
		return refreshTask;
	}

	private async UniTaskVoid CompleteRefresh(StorySpeakerConfig.EStorySpeakerType speakerType, int npcID, ExCanvas sortingCanvas, UniTaskCompletionSource<bool> source)
	{
		try
		{
			source.TrySetResult(await RefreshInternal(speakerType, npcID, sortingCanvas));
		}
		catch (OperationCanceledException ex)
		{
			source.TrySetCanceled(ex.CancellationToken);
		}
		catch (Exception exception)
		{
			source.TrySetException(exception);
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshInternal_003Ed__48))]
	private UniTask<bool> RefreshInternal(StorySpeakerConfig.EStorySpeakerType speakerType, int npcID, ExCanvas sortingCanvas)
	{
		_003CRefreshInternal_003Ed__48 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.speakerType = speakerType;
		stateMachine.npcID = npcID;
		stateMachine.sortingCanvas = sortingCanvas;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public float GetAlpha()
	{
		if (Singleton<UniAnimModule>.Instance.Get(uniAnim) is Live2D live2D)
		{
			return live2D.render.Opacity;
		}
		return ui.uIN_SpeakerItem.alpha;
	}

	public void SetAlpha(float alpha)
	{
		if (Singleton<UniAnimModule>.Instance.Get(uniAnim) is Live2D live2D)
		{
			live2D.render.Opacity = alpha;
		}
		else
		{
			ui.uIN_SpeakerItem.alpha = alpha;
		}
	}

	public void PlayAnimation(string animation, bool isLoop)
	{
		Singleton<UniAnimModule>.Instance.Get(uniAnim)?.PlayAnimation(animation, isLoop);
	}

	private UniTask ShowModel(string assetPath, GameObject parent)
	{
		if (_entityHelper == null)
		{
			_entityHelper = UIEntityViewHelper.NewFromPool();
			_entityHelper.Sync(OnModelLoaded);
		}
		return _entityHelper.ShowModelAsync(assetPath, parent.transform);
	}

	private void OnModelLoaded(UIEntityView entity)
	{
		imageModel = entity.gameObject;
	}

	private void SetImageColor(Color color)
	{
		_entityHelper?.SetRawImageColor(color);
		ui.image.color = color;
	}

	private void ResetRenderColor(Renderer render)
	{
		if (!(render == null) && _particleDefaultColor.Remove(render, out var value))
		{
			Material sharedMaterial = render.sharedMaterial;
			if (sharedMaterial != null && sharedMaterial.HasProperty("_MainColor"))
			{
				render.material.SetColor("_MainColor", value);
			}
		}
	}

	private Color GetRenderDefaultColorWithCache(Renderer render)
	{
		if (render == null)
		{
			return Color.white;
		}
		if (_particleDefaultColor.TryGetValue(render, out var value))
		{
			return value;
		}
		value = render.material.GetColor("_MainColor");
		_particleDefaultColor.set_Item(render, value);
		return value;
	}

	private void Clear()
	{
		_refreshVersion++;
		foreach (KeyValuePair<Renderer, Color> item in _particleDefaultColor)
		{
			if ((bool)item.Key)
			{
				Material sharedMaterial = item.Key.sharedMaterial;
				if (sharedMaterial != null && sharedMaterial.HasProperty("_MainColor"))
				{
					item.Key.material.SetColor("_MainColor", item.Value);
				}
			}
		}
		_particleDefaultColor.Clear();
		_renderers.Clear();
		if (belongWindow is UIStory uIStory)
		{
			uIStory.HideEffect(gameObject);
		}
		if (uniAnim > 0)
		{
			int id = uniAnim;
			uniAnim = 0;
			Singleton<UniAnimModule>.Instance.Remove(id);
		}
		UIEntityViewHelper entityHelper = _entityHelper;
		_entityHelper = null;
		imageModel = null;
		sortingCanvas = null;
		npcID = 0;
		entityHelper?.Put2Pool();
	}
}
