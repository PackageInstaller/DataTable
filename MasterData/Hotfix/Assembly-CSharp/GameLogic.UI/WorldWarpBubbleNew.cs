using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class WorldWarpBubbleNew : MonoBehaviour
{
	public GameObject uiObj_ngui;

	public GameObject uiObj_tween;

	public UILabel uiLabel_text;

	public UICtrl_TweenController[] uiArrTween = new UICtrl_TweenController[1];

	public float SwitchDistance = 3f;

	public int WorldId;

	private bool _hasName;

	private int _lastExpandStatus = -1;

	private void Awake()
	{
		_hasName = false;
		_lastExpandStatus = -1;
		uiLabel_text.text = string.Empty;
		GameData_World data = Singleton<DataHub>.Get().GetData<GameData_World>(WorldId);
		if (data != null)
		{
			uiLabel_text.text = string.Format(Localization.Get("WorldWarpBubble_goto"), data.name);
			_hasName = true;
		}
		NGUITools.SetActive(uiObj_tween, _hasName);
		updateNodeEnable();
		BillBoardFace billBoardFace = uiObj_ngui.SafeAddComponent<BillBoardFace>();
		if (billBoardFace != null)
		{
			billBoardFace.OnlyChangeY = true;
		}
	}

	private void Update()
	{
		updateNodeEnable();
	}

	private void updateNodeEnable()
	{
		if (!_hasName || !MonoSingleton<WorldTargetInput>.Valid())
		{
			return;
		}
		Character target = Singleton<CharacterManager>.Get().Target;
		if (target == null)
		{
			return;
		}
		int num = ((Vector3.Distance(target.Position, transform.position) < SwitchDistance) ? 1 : 0);
		if (num != _lastExpandStatus)
		{
			if (num == 1)
			{
				for (int i = 0; i < uiArrTween.Length; i++)
				{
					uiArrTween[i].duration = 0.2f;
					uiArrTween[i].PlayForward();
					uiArrTween[i].ResetToBeginning();
				}
			}
			else
			{
				for (int j = 0; j < uiArrTween.Length; j++)
				{
					uiArrTween[j].duration = 0.2f;
					uiArrTween[j].PlayReverse();
					uiArrTween[j].ResetToBeginning();
				}
			}
		}
		_lastExpandStatus = num;
	}
}
