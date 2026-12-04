using Cysharp.Threading.Tasks;
using DG.Tweening;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

[ExecuteAlways]
public class StoryLightDialog : MonoBehaviour
{
	[SerializeField]
	private ExText tex_Content;

	[SerializeField]
	private ExImage image;

	[SerializeField]
	private ExText txt_Name;

	[SerializeField]
	private ContentSizeFitter _contentSizeFitter;

	[SerializeField]
	private RectTransform _rectTransform;

	private const int MaxWidth = 450;

	private Transform _followTarget;

	private Vector3 _offsetWorld;

	private Vector2 _uiOffset;

	private TextGenerator _textGen;

	private TextGenerationSettings _textGenSetting;

	private RectTransform _selfRect;

	private void Start()
	{
		_textGen = tex_Content.cachedTextGenerator;
		_textGenSetting = tex_Content.GetGenerationSettings(Vector2.zero);
		_textGenSetting.horizontalOverflow = HorizontalWrapMode.Overflow;
		_selfRect = (RectTransform)transform;
	}

	public async UniTask StartTextDialog(string speakerName, string text, float speed)
	{
		SwitchToType(isText: true);
		GameObject gameObject = txt_Name.transform.parent.gameObject;
		if (string.IsNullOrEmpty(speakerName))
		{
			gameObject.SetActive(value: false);
		}
		else
		{
			gameObject.SetActive(value: true);
			txt_Name.text = speakerName;
		}
		if (!((double)speed <= 1E-06))
		{
			await TweenDialogTypewriter(text, speed);
		}
		else
		{
			Dialog(text);
		}
		RefreshPositionAndSize();
	}

	private void SwitchToType(bool isText)
	{
		tex_Content.text = string.Empty;
		tex_Content.DOKill();
		image.DOKill();
		txt_Name.transform.parent.gameObject.SetActive(isText);
		tex_Content.SetActive(isText);
		image.SetActive(!isText);
	}

	private void Dialog(string text)
	{
		tex_Content.text = text;
	}

	private async UniTask TweenDialogTypewriter(string text, float speed)
	{
		float duration = (float)text.Length / speed;
		await DOTween.Sequence().SetLink(gameObject).SetTarget(tex_Content)
			.Append(tex_Content.DOText(text, duration).SetEase(Ease.Linear))
			.AwaitForComplete();
	}

	public void SetFllowTarget(Transform follow, Vector3 offsetWorld, Vector2 uiOffset)
	{
		_followTarget = follow;
		_offsetWorld = offsetWorld;
		_uiOffset = uiOffset;
	}

	private void RefreshPositionAndSize()
	{
		if (_followTarget == null)
		{
			return;
		}
		Vector3 worldPosition = _followTarget.position + _offsetWorld;
		Vector2 vector = ManagerCenter.UI.World2UIPosition(worldPosition, _selfRect);
		_rectTransform.anchoredPosition = vector + _uiOffset;
		if (!string.IsNullOrEmpty(tex_Content.text) && _textGen != null)
		{
			float preferredWidth = _textGen.GetPreferredWidth(tex_Content.text, _textGenSetting);
			RectTransform rectTransform = gameObject.transform as RectTransform;
			if (preferredWidth >= 450f && rectTransform.sizeDelta.x != 450f)
			{
				Vector2 sizeDelta = rectTransform.sizeDelta;
				sizeDelta.x = 450f;
				rectTransform.sizeDelta = sizeDelta;
				_contentSizeFitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
			}
			else if (preferredWidth < 450f)
			{
				_contentSizeFitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
			}
		}
	}

	public void ResetItem()
	{
		tex_Content.DOKill();
		image.DOKill();
		_followTarget = null;
		_offsetWorld = default;
		_uiOffset = default;
	}

	public void Update()
	{
		RefreshPositionAndSize();
	}
}
