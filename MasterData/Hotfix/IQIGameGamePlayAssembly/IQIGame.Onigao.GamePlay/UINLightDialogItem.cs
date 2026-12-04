using CfgTable;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UINLightDialogItem : UIBaseNode
{
	private enum ContentType
	{
		None,
		Text,
		ImageStatic,
		ImageDynamic
	}

	protected class UIB_UINLightDialogItem
	{
		public VerticalLayoutGroup mainLayout { get; protected set; }

		public ExText tex_Content { get; protected set; }

		public ExImage image { get; protected set; }

		public ExText txt_Name { get; protected set; }

		public VerticalLayoutGroup textContentView { get; protected set; }

		public GameObject imgContentView { get; protected set; }

		public GameObject emoteContentView { get; protected set; }

		public RectTransform emoteRoot { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<VerticalLayoutGroup>("mainLayout", out var value);
			mainLayout = value;
			__binding.TryGetVariableValue<ExText>("tex_Content", out var value2);
			tex_Content = value2;
			__binding.TryGetVariableValue<ExImage>("image", out var value3);
			image = value3;
			__binding.TryGetVariableValue<ExText>("txt_Name", out var value4);
			txt_Name = value4;
			__binding.TryGetVariableValue<VerticalLayoutGroup>("textContentView", out var value5);
			textContentView = value5;
			__binding.TryGetVariableValue<GameObject>("imgContentView", out var value6);
			imgContentView = value6;
			__binding.TryGetVariableValue<GameObject>("emoteContentView", out var value7);
			emoteContentView = value7;
			__binding.TryGetVariableValue<RectTransform>("emoteRoot", out var value8);
			emoteRoot = value8;
		}

		public virtual void StartBinding(GameObject __go)
		{
			ObjectBinding component = __go.GetComponent<ObjectBinding>();
			if (component != null)
			{
				InitBinding(component);
			}
		}
	}

	private Transform _followTarget;

	private Vector3 _offsetWorld;

	private Vector2 _uiOffset;

	private LayoutElement _textContentLayoutElement;

	private GameObject _emoteGo;

	private ResLoader _emoteLoader;

	protected UIB_UINLightDialogItem ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UINLightDialogItem();
		ui.StartBinding(gameObject);
	}

	protected override void OnInit()
	{
		_textContentLayoutElement = ui.textContentView.GetComponent<LayoutElement>();
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		ResetItem();
	}

	public async UniTask StartDialog(CfgEntityBubble cfgBubble, string speakerName)
	{
		ContentType contentType = ContentType.None;
		if (!string.IsNullOrEmpty(cfgBubble.Desc))
		{
			contentType = ContentType.Text;
		}
		else if (!string.IsNullOrEmpty(cfgBubble.ImageContent))
		{
			contentType = ContentType.ImageStatic;
		}
		else if (!string.IsNullOrEmpty(cfgBubble.AnimatedIcon))
		{
			contentType = ContentType.ImageDynamic;
		}
		ResetRes();
		float lifeTime = cfgBubble.BubbleLifeTime.MillisecToSec();
		switch (contentType)
		{
		case ContentType.Text:
			await StartTextDialog(speakerName, cfgBubble.Desc, cfgBubble.DisplaySpeed, lifeTime);
			break;
		case ContentType.ImageStatic:
			await StartImageDialog(cfgBubble.ImageContent_fullPath, lifeTime);
			break;
		case ContentType.ImageDynamic:
			await StartAnimatedImageDialog(cfgBubble.AnimatedIcon_fullPath, lifeTime);
			break;
		default:
			LogGame.LogError($"不支持的类型{contentType}");
			break;
		}
	}

	private void SwitchToType(ContentType type)
	{
		ui.tex_Content.text = string.Empty;
		KillTween();
		ui.txt_Name.transform.parent.gameObject.SetActive(type == ContentType.Text);
		ui.textContentView.gameObject.SetActive(type == ContentType.Text);
		ui.imgContentView.SetActive(type == ContentType.ImageStatic);
		ui.emoteContentView.SetActive(type == ContentType.ImageDynamic);
	}

	public async UniTask StartTextDialog(string speakerName, string text, float speed, float lifeTime)
	{
		SwitchToType(ContentType.Text);
		ResetTextLayout();
		GameObject gameObject = ui.txt_Name.transform.parent.gameObject;
		if (string.IsNullOrEmpty(speakerName))
		{
			gameObject.SetActive(value: false);
		}
		else
		{
			gameObject.SetActive(value: true);
			ui.txt_Name.text = speakerName;
		}
		if (!((double)speed <= 1E-06))
		{
			await TweenDialogTypewriter(text, speed, lifeTime);
		}
		else
		{
			await TweenDialog(text, lifeTime);
		}
		RefreshPositionAndSize();
	}

	private void ResetTextLayout()
	{
		ui.mainLayout.childControlWidth = true;
		RectTransform rectTransform = ui.textContentView.transform as RectTransform;
		Vector2 sizeDelta = rectTransform.sizeDelta;
		if (sizeDelta.x != rectTransform.rect.width)
		{
			LogGame.LogError("气泡UI的TextContent_MinWidth节点只能选择锚点对齐，不能选择拉伸。");
			return;
		}
		sizeDelta.x = _textContentLayoutElement.minWidth;
		rectTransform.sizeDelta = sizeDelta;
	}

	private async UniTask TweenDialog(string text, float lifeTime)
	{
		ui.tex_Content.text = text;
		Canvas.ForceUpdateCanvases();
		LayoutRebuilder.ForceRebuildLayoutImmediate(ui.textContentView.transform as RectTransform);
		RefreshPositionAndSize();
		LayoutRebuilder.ForceRebuildLayoutImmediate(ui.textContentView.transform as RectTransform);
		await DOTween.Sequence().SetLink(gameObject).SetTarget(ui.tex_Content)
			.AppendInterval(lifeTime)
			.OnUpdate(OnUpdate)
			.AwaitForComplete();
	}

	private async UniTask TweenDialogTypewriter(string text, float speed, float lifeTime)
	{
		float num = (float)text.Length / speed;
		float num2 = lifeTime - num;
		if (num2 < 0f)
		{
			num2 = 0f;
		}
		await DOTween.Sequence().SetLink(gameObject).SetTarget(ui.tex_Content)
			.Append(ui.tex_Content.DOText(text, num).SetEase(Ease.Linear))
			.AppendInterval(num2)
			.OnUpdate(OnUpdate)
			.AwaitForComplete();
	}

	public async UniTask StartImageDialog(string path, float lifeTime)
	{
		SwitchToType(ContentType.ImageStatic);
		SetImageSprite(ui.image, path);
		RefreshPositionAndSize();
		await DOTween.Sequence().SetLink(gameObject).SetTarget(ui.image)
			.AppendInterval(lifeTime)
			.OnUpdate(OnUpdate)
			.AwaitForComplete();
	}

	private async UniTask StartAnimatedImageDialog(string path, float lifeTime)
	{
		SwitchToType(ContentType.ImageDynamic);
		ReplaceEmote(path).Forget();
		RefreshPositionAndSize();
		await DOTween.Sequence().SetLink(gameObject).SetTarget(ui.emoteRoot)
			.AppendInterval(lifeTime)
			.OnUpdate(OnUpdate)
			.AwaitForComplete();
	}

	private async UniTask ReplaceEmote(string path)
	{
		ReleaseEmote();
		_emoteLoader = ResLoader.Create();
		GameObject go = await _emoteLoader.LoadABAssetAwait<GameObject>(path);
		if (_emoteLoader != null)
		{
			_emoteGo = UnityExtension.Instantiate(go, ui.emoteRoot);
		}
	}

	public void SetFllowTarget(Transform follow, Vector3 offsetWorld, Vector2 uiOffset)
	{
		_followTarget = follow;
		_offsetWorld = offsetWorld;
		_uiOffset = uiOffset;
	}

	protected void RefreshPositionAndSize()
	{
		if (_followTarget == null)
		{
			return;
		}
		Vector2 vector = ManagerCenter.UI.World2UIPosition(_followTarget.position + _offsetWorld, out var _);
		transform.anchoredPosition = vector + _uiOffset;
		if (!string.IsNullOrEmpty(ui.tex_Content.text))
		{
			RectTransform rectTransform = ui.textContentView.transform as RectTransform;
			bool flag = rectTransform.rect.width >= 400f;
			ui.mainLayout.childControlWidth = !flag;
			if (flag)
			{
				Vector2 sizeDelta = rectTransform.sizeDelta;
				sizeDelta.x = 400f;
				rectTransform.sizeDelta = sizeDelta;
			}
		}
	}

	private void ResetItem()
	{
		KillTween();
		_followTarget = null;
		_offsetWorld = default;
		_uiOffset = default;
		ResetRes();
	}

	private void KillTween()
	{
		ui.tex_Content.DOKill(complete: true);
		ui.image.DOKill(complete: true);
		ui.emoteRoot.DOKill(complete: true);
	}

	private void ResetRes()
	{
		ReleaseEmote();
	}

	private void ReleaseEmote()
	{
		if (_emoteGo != null)
		{
			Object.Destroy(_emoteGo);
			_emoteGo = null;
		}
		if (_emoteLoader != null)
		{
			ResLoader emoteLoader = _emoteLoader;
			_emoteLoader = null;
			emoteLoader.Put2Pool();
		}
	}

	public void OnUpdate()
	{
		RefreshPositionAndSize();
	}

	protected override void OnDispose()
	{
		_textContentLayoutElement = null;
	}
}
