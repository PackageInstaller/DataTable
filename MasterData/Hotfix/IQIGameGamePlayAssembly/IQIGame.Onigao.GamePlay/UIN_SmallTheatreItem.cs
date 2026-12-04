using CfgTable;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_SmallTheatreItem : UIBaseNode
{
	protected class UIB_UIN_SmallTheatreItem
	{
		public ExImage characterIcon { get; protected set; }

		public RectTransform textView { get; protected set; }

		public ExText text { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("characterIcon", out var value);
			characterIcon = value;
			__binding.TryGetVariableValue<RectTransform>("textView", out var value2);
			textView = value2;
			__binding.TryGetVariableValue<ExText>("text", out var value3);
			text = value3;
		}
	}

	private AutoResetUniTaskCompletionSource _rollTs;

	private AutoResetUniTaskCompletionSource _showTs;

	private TweenCallback onRollTweenComplete;

	private TweenCallback onShowTweenComplete;

	private object _rollTweenTarget = new object();

	private object _showTweenTarget = new object();

	protected UIB_UIN_SmallTheatreItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_SmallTheatreItem();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		onRollTweenComplete = OnRollTweenComplete;
		onShowTweenComplete = OnShowTweenComplete;
	}

	protected override void OnShow()
	{
		ui.textView.localScale = Vector3.zero;
		ui.characterIcon.gameObject.SetActive(value: false);
		transform.anchoredPosition = Vector2.zero;
	}

	protected override void OnHide()
	{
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

	public void Show(CfgSmallTheaterDialog cfgSmallTheaterDialog)
	{
		SetImageSprite(ui.characterIcon, cfgSmallTheaterDialog.Character_fullPath);
		ui.text.text = cfgSmallTheaterDialog.Desc;
	}

	public async UniTask Roll(float offset)
	{
		Vector2 anchoredPosition = transform.anchoredPosition;
		anchoredPosition.y += offset;
		CancelRollTween();
		_rollTs = AutoResetUniTaskCompletionSource.Create();
		DOTween.Sequence().SetLink(gameObject).SetTarget(_rollTweenTarget)
			.Append(transform.DOAnchorPos(anchoredPosition, 0.5f).SetEase(Ease.Linear))
			.OnComplete(onRollTweenComplete);
		await _rollTs.Task;
	}

	public async UniTask PlayShow()
	{
		ui.characterIcon.gameObject.SetActive(value: true);
		CancelShowTween();
		_showTs = AutoResetUniTaskCompletionSource.Create();
		DOTween.Sequence().SetLink(gameObject).SetTarget(_showTweenTarget)
			.Append(ui.textView.DOScale(Vector3.one, 0.5f).SetEase(Ease.OutBack))
			.OnComplete(onShowTweenComplete);
		await _showTs.Task;
	}

	private void OnShowTweenComplete()
	{
		if (_showTs != null)
		{
			AutoResetUniTaskCompletionSource showTs = _showTs;
			_showTs = null;
			showTs.TrySetResult();
		}
	}

	private void OnRollTweenComplete()
	{
		if (_rollTs != null)
		{
			AutoResetUniTaskCompletionSource rollTs = _rollTs;
			_rollTs = null;
			rollTs.TrySetResult();
		}
	}

	private void CancelShowTween()
	{
		DOTween.Kill(_showTweenTarget);
		if (_showTs != null)
		{
			AutoResetUniTaskCompletionSource showTs = _showTs;
			_showTs = null;
			showTs.TrySetCanceled();
		}
	}

	private void CancelRollTween()
	{
		DOTween.Kill(_rollTweenTarget);
		if (_rollTs != null)
		{
			AutoResetUniTaskCompletionSource rollTs = _rollTs;
			_rollTs = null;
			rollTs.TrySetCanceled();
		}
	}

	public void Kill()
	{
		CancelShowTween();
		CancelRollTween();
	}

	public bool OutOfRange(Rect parentRect)
	{
		return transform.anchoredPosition.y > parentRect.height;
	}
}
