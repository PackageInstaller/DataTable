using UnityEngine;

namespace GameLogic.UI;

public class UIFollowObject : MonoBehaviour
{
	private GameObject _followedObj;

	private Camera _followedObjCam;

	private Camera _uiCam;

	public void Init(GameObject in_followObj, Camera in_followObjCam, Camera in_uiCam)
	{
		_followedObj = in_followObj;
		_followedObjCam = in_followObjCam;
		_uiCam = in_uiCam;
	}

	private void Update()
	{
		if (!(_uiCam == null) && !(_followedObjCam == null) && !(_followedObj == null))
		{
			Vector3 position = _followedObjCam.WorldToViewportPoint(_followedObj.transform.position + new Vector3(0f, 0f, 0f));
			transform.position = _uiCam.ViewportToWorldPoint(position);
			transform.localPosition = new Vector3(Mathf.RoundToInt(transform.localPosition.x), Mathf.RoundToInt(transform.localPosition.y), 0f);
		}
	}
}
