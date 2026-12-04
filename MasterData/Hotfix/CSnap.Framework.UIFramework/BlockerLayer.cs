using UnityEngine;

public class BlockerLayer : MonoBehaviour
{
	[SerializeField]
	private CanvasGroup _canvasGroup;

	private int _blockerCount;

	public int blockerCount => _blockerCount;

	public CanvasGroup canvasGroup
	{
		get
		{
			if (_canvasGroup == null)
			{
				_canvasGroup = GetComponent<CanvasGroup>();
			}
			return _canvasGroup;
		}
	}

	public void Reset()
	{
		_blockerCount = 0;
		_canvasGroup.alpha = 0f;
		_canvasGroup.blocksRaycasts = false;
	}

	public void LockUITouch()
	{
		if (_blockerCount == 0 && _canvasGroup != null)
		{
			_canvasGroup.blocksRaycasts = true;
		}
		_blockerCount++;
	}

	public void UnLockUITouch()
	{
		if (_blockerCount > 0)
		{
			_blockerCount--;
			if (_blockerCount == 0 && _canvasGroup != null)
			{
				_canvasGroup.blocksRaycasts = false;
			}
		}
		else
		{
			_blockerCount = 0;
			_canvasGroup.blocksRaycasts = false;
		}
	}

	public void UnLockAllUITouch()
	{
		if (_blockerCount > 0)
		{
			_blockerCount = 0;
		}
		if (_canvasGroup != null)
		{
			_canvasGroup.blocksRaycasts = false;
		}
	}
}
