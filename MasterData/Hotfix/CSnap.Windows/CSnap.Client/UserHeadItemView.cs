using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using UnityEngine;
using UnityEngine.Events;

namespace CSnap.Client;

public class UserHeadItemView : AUIItemView
{
	[SerializeField]
	public UIButton button;

	[SerializeField]
	public Transform transHead;

	[SerializeField]
	public Transform transDecoration;

	[SerializeField]
	public GameObject goLevel;

	[SerializeField]
	public UITextMeshPro txtLevel;

	private LobbyUserDecorationInfo _headDecoration;

	private LobbyUserDecorationInfo _frameDecoration;

	private int _headId;

	private int _frameId;

	private int _level = 1;

	private bool _bLateUpdate;

	private UnityAction _action;

	private const float DefSize = 268f;

	private void OnValidate()
	{
		RectTransform rectTransform = transform as RectTransform;
		if (!(rectTransform == null) && transform.localScale.x > 0.99f)
		{
			float num = rectTransform.rect.width / 268f;
			float num2 = num * 0.8f;
			if (transHead != null)
			{
				transHead.localScale = new Vector3(num2, num2, num2);
			}
			if (transDecoration != null)
			{
				transDecoration.localScale = new Vector3(num, num, num);
			}
		}
	}

	protected override void OnOpen()
	{
	}

	protected override void OnClose()
	{
		MonoSingleton<LobbyFactory>.Instance.RecycleUserDecoration(_headDecoration);
		MonoSingleton<LobbyFactory>.Instance.RecycleUserDecoration(_frameDecoration);
		_headDecoration = (_frameDecoration = default);
		_headId = (_frameId = (_level = 0));
	}

	public void RefreshHead(int headId)
	{
		Refresh(headId, _frameId, _level);
	}

	public void RefreshFrameId(int frameId)
	{
		Refresh(_headId, frameId, _level);
	}

	public void Refresh(int headId, int frameId)
	{
		UIUtils.SetActive(goLevel, flag: false);
		Refresh(headId, frameId, 0);
	}

	public void Refresh(int headId, int frameId, int level)
	{
		_headId = headId;
		_frameId = frameId;
		_level = level;
		if (_headId != 0)
		{
			MonoSingleton<LobbyFactory>.Instance.RecycleUserDecoration(_headDecoration);
			_headDecoration = AddDecorationInfo(_headId, Vector3.zero, Vector3.zero, transHead);
		}
		if (_frameId != 0)
		{
			MonoSingleton<LobbyFactory>.Instance.RecycleUserDecoration(_frameDecoration);
			_frameDecoration = AddDecorationInfo(_frameId, Vector3.zero, Vector3.zero, transDecoration);
		}
		txtLevel.SetText(IntToStringCache.ToStringCached(_level));
	}

	public void LateRefreshHead(int headId)
	{
		_headId = headId;
		_bLateUpdate = true;
	}

	public void LateRefreshFrame(int frameId)
	{
		_frameId = frameId;
		_bLateUpdate = true;
	}

	public void LateRefresh(int headId, int frameId)
	{
		_headId = headId;
		_frameId = frameId;
		_bLateUpdate = true;
	}

	public void LateRefresh(int headId, int frameId, int level)
	{
		_headId = headId;
		_frameId = frameId;
		_level = level;
		_bLateUpdate = true;
	}

	private LobbyUserDecorationInfo AddDecorationInfo(int id, Vector3 pos, Vector3 rot, Transform parent)
	{
		LobbyUserDecorationInfo result = MonoSingleton<LobbyFactory>.Instance.PopUserDecoration(id, parent, pos, rot, Vector3.one);
		if (result.gObj != null)
		{
			RectTransform rectTransform = result.gObj.transform as RectTransform;
			if (rectTransform != null)
			{
				rectTransform.anchorMin = Vector2.zero;
				rectTransform.anchorMax = Vector2.one;
				rectTransform.offsetMin = Vector2.zero;
				rectTransform.offsetMax = Vector2.zero;
			}
		}
		return result;
	}

	private void LateUpdate()
	{
		if (_bLateUpdate)
		{
			_bLateUpdate = false;
			Refresh(_headId, _frameId, _level);
		}
	}

	public void SetButtonAction(UnityAction action)
	{
		_action = action;
		button.onClick.AddListener(_action);
	}

	public void RemoveButtonAction()
	{
		if (_action != null)
		{
			button.onClick.RemoveListener(_action);
		}
		_action = null;
	}
}
