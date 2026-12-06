using UnityEngine;
using UnityEngine.UI;

public class BuildEmptyPlatformItemCtrl : HotBehaviour
{
	private string _posString;

	public Toggle BuildToggle;

	private int _newBuildId;

	private CallbackVoid _callback;

	private CallBackDic _refreshBack;

	private CallBackBool _callbackMove;

	public static BuildEmptyPlatformItemCtrl GetItem(GameObject parent, string pos)
	{
		BuildEmptyPlatformItemCtrl hotComponent = LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/BuildBase/BuildEmptyPlatformItem", -1, string.Empty).GetHotComponent<BuildEmptyPlatformItemCtrl>();
		hotComponent._posString = pos;
		return hotComponent;
	}

	public void Init(CallbackVoid callback, CallBackDic refreshBack, CallBackBool callbackMove)
	{
		BuildToggle.onValueChanged.AddListener(BuildNew);
		_callback = callback;
		_refreshBack = refreshBack;
		_callbackMove = callbackMove;
	}

	public string ReturnPos()
	{
		return _posString;
	}

	public void GetPlatformId(int id)
	{
		_newBuildId = id;
	}

	public void BuildNew(bool isChange)
	{
		BuildPlatformItemCtrl item = BuildPlatformItemCtrl.GetItem(gameObject);
		if (_callbackMove != null)
		{
			_callbackMove(value: true);
		}
		item.ShowNewBuild(_newBuildId, _posString, _refreshBack, _callbackMove);
		if (_callback != null)
		{
			_callback();
		}
	}

	public void ChangeBuildToggle(bool canBuild)
	{
		BuildToggle.gameObject.SetActive(canBuild);
	}
}
