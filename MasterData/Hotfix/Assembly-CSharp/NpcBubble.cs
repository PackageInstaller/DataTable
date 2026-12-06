using Framework.Helper;
using Framework.Resource;
using GameLogic.GameModules.StoryModule;
using UnityEngine;
using behaviac;

public class NpcBubble : DramaAgent
{
	public string Behaviac = "";

	private EBTStatus _status = EBTStatus.BT_RUNNING;

	private GameObject _nowBubble;

	private string _nowBubbleName = "";

	public void ClearBubble()
	{
		clearBubble();
	}

	public void ShowBubble(string name)
	{
		createBubble(name);
	}

	private void Awake()
	{
		if (!string.IsNullOrEmpty(Behaviac))
		{
			btsetcurrent(Behaviac);
		}
	}

	private void Update()
	{
		if (_status == EBTStatus.BT_RUNNING)
		{
			_status = btexec();
		}
	}

	private void createBubble(string in_bubbleName)
	{
		if (!string.IsNullOrEmpty(in_bubbleName) && !(_nowBubbleName == in_bubbleName))
		{
			clearBubble();
			string path = "Prefab/SceneUI/" + in_bubbleName;
			GameObject gameObject = Singleton<AssetsManager>.Get().Load<GameObject>(path);
			if (gameObject != null)
			{
				_nowBubble = Object.Instantiate(gameObject);
				Vector3 localScale = _nowBubble.transform.localScale;
				Vector3 localPosition = _nowBubble.transform.localPosition;
				Quaternion localRotation = _nowBubble.transform.localRotation;
				_nowBubble.transform.parent = transform;
				_nowBubble.transform.localScale = localScale;
				_nowBubble.transform.localRotation = localRotation;
				_nowBubble.transform.localPosition = localPosition;
				_nowBubbleName = in_bubbleName;
			}
		}
	}

	private void clearBubble()
	{
		if (_nowBubble != null)
		{
			Object.Destroy(_nowBubble);
			_nowBubble = null;
			_nowBubbleName = "";
		}
	}
}
