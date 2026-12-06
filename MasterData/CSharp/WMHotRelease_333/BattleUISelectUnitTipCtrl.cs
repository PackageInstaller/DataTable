using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class BattleUISelectUnitTipCtrl : HotBehaviour
{
	public Text Name;

	public Text Content;

	public RectTransform ContentRect;

	public Selectable UISelectable;

	public RectTransform ScrollContent;

	public CanvasGroup canvasGroup;

	private Vector2 _contentRectSize = Vector2.zero;

	private float _leftOutPosX;

	private float _leftInPosX;

	private float _rightOutPosX;

	private float _rightInPosX;

	private Vector3 _pos = Vector3.zero;

	private bool _inShow;

	private static BattleUISelectUnitTipCtrl inst;

	public static BattleUISelectUnitTipCtrl GetTip(Transform parent)
	{
		if (inst == null)
		{
			inst = LogicUtils.AddChild<BattleUISelectUnitTipCtrl>(parent, "ScenePrefabs/Battle/BattleUI/BattleSelectUnitTip", -1, string.Empty, isSetSizeZero: false);
			inst.Init();
		}
		return inst;
	}

	private void Init()
	{
		_contentRectSize = ContentRect.sizeDelta;
		_rightInPosX = _contentRectSize.x * -0.5f - 60f;
		transform.localScale = Vector3.zero;
		canvasGroup.alpha = 0f;
		_pos.x = _rightInPosX;
		transform.SetParent(BattleUI.inst.RightSelectUnitTipParent.transform);
		transform.localPosition = _pos;
	}

	public void ShowRight(string name, string content)
	{
		if (!_inShow)
		{
			UISelectable.Select();
			Name.text = name;
			Content.text = content;
			FontAreaChanges(Content);
			transform.localScale = Vector3.one;
			_inShow = true;
			canvasGroup.DOFade(1f, 0.2f);
		}
	}

	private void FontAreaChanges(Text text)
	{
		RectTransform component = text.GetComponent<RectTransform>();
		Vector2 size = component.rect.size;
		float num = text.preferredHeight;
		if (num < 85f)
		{
			num = 85f;
		}
		component.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size.x);
		component.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, num);
		FatherAreaChanges(text);
	}

	private void FatherAreaChanges(Text text)
	{
		RectTransform component = gameObject.GetComponent<RectTransform>();
		Vector2 size = component.rect.size;
		float num = text.preferredHeight;
		if (num < 85f)
		{
			num = 85f;
		}
		component.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size.x);
		float size2 = ((!(num + 65f > 640f)) ? (num + 65f) : 640f);
		component.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size2);
		ScrollContent.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, num + 65f);
		ScrollContent.anchoredPosition3D = Vector3.zero;
	}

	public void Hide(BaseEventData data)
	{
		if (_inShow)
		{
			_inShow = false;
			canvasGroup.DOFade(0f, 0.1f).OnComplete(() =>
			{
				transform.localScale = Vector3.zero;
			});
		}
	}

	private void OnDestroy()
	{
		inst = null;
	}
}
