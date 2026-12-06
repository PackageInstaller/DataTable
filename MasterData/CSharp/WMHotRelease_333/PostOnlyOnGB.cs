using UnityEngine;

public class PostOnlyOnGB : HotBehaviour
{
	private StoryDialogCtrl _storyDialogCtrl;

	private void OnEnable()
	{
		MoveNormalAnchor();
		if (_storyDialogCtrl == null)
		{
			WMTimer.WaitForSeveralFrame(1, () =>
			{
				MoveNormalAnchor();
			});
		}
	}

	private void MoveNormalAnchor()
	{
		_storyDialogCtrl = gameObject.GetHotComponentInParent<StoryDialogCtrl>();
		if (_storyDialogCtrl != null)
		{
			_storyDialogCtrl.MoveNormalAnchorToDontPost();
		}
	}

	private void OnDisable()
	{
		Debug.LogError("OnDisable " + (_storyDialogCtrl != null));
		if (_storyDialogCtrl != null)
		{
			_storyDialogCtrl.RevertNormalAnchor();
		}
	}
}
