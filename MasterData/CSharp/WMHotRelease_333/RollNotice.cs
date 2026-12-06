using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class RollNotice : HotBehaviour
{
	public RectTransform NoticeRect;

	public Text Content;

	private static RollNotice _Instance;

	private static Queue<string> _msgQueue = new Queue<string>();

	private bool isScrolling;

	public static RollNotice GetInstance(Transform parent)
	{
		if (_Instance == null)
		{
			_Instance = LogicUtils.AddChild<RollNotice>(parent, "ScenePrefabs/RollNotice/RollNotice.prefab", -1, string.Empty, isSetSizeZero: false);
			_Instance.transform.localPosition = new Vector3(0f, -150f, 0f);
		}
		return _Instance;
	}

	public void Show()
	{
		if (_msgQueue.Count <= 0)
		{
			gameObject.SetActive(value: false);
		}
		else
		{
			StartCoroutine(Scrolling());
		}
	}

	public static void AddMsg(string msg)
	{
		if (_msgQueue.Count < 2)
		{
			_msgQueue.Enqueue(msg);
			if (_Instance != null && !_Instance.gameObject.activeSelf)
			{
				_Instance.gameObject.SetActive(value: true);
				_Instance.Show();
			}
		}
	}

	public IEnumerator Scrolling()
	{
		while (_msgQueue.Count > 0)
		{
			float duration = 10f;
			float speed = 200f;
			string msg = _msgQueue.Dequeue();
			Content.text = msg;
			float txtWidth = Content.preferredWidth;
			Content.rectTransform.localPosition = new Vector3(NoticeRect.sizeDelta.x / 2f + txtWidth / 2f, 0f, 0f);
			float distance = (txtWidth + NoticeRect.sizeDelta.x) / 2f;
			duration = distance * 2f / speed;
			isScrolling = true;
			Content.rectTransform.DOLocalMoveX(0f - distance, duration).SetEase(Ease.Linear);
			yield return new WaitForSeconds(duration);
			yield return null;
		}
		isScrolling = false;
		gameObject.SetActive(value: false);
	}

	public static void ClearRollNotice()
	{
		_msgQueue.Clear();
	}
}
