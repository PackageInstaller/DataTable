using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class WorldWarpBubble : MonoBehaviour
{
	public GameObject uiObj_far;

	public GameObject uiObj_near;

	public UILabel uiLabel_text;

	public float SwitchDistance = 3f;

	public int WorldId;

	private void Awake()
	{
		NGUITools.SetActive(uiObj_far, state: false);
		NGUITools.SetActive(uiObj_near, state: false);
		uiLabel_text.text = string.Empty;
		GameData_World data = Singleton<DataHub>.Get().GetData<GameData_World>(WorldId);
		if (data != null)
		{
			uiLabel_text.text = string.Format(Localization.Get("WorldWarpBubble_goto"), data.name);
		}
		updateNodeEnable();
		BillBoardFace billBoardFace = gameObject.SafeAddComponent<BillBoardFace>();
		if (billBoardFace != null)
		{
			billBoardFace.Revert = true;
		}
	}

	private void Update()
	{
		updateNodeEnable();
	}

	private void updateNodeEnable()
	{
		if (MonoSingleton<WorldTargetInput>.Valid())
		{
			Character target = Singleton<CharacterManager>.Get().Target;
			if (!(target == null))
			{
				float num = Vector3.Distance(target.Position, transform.position);
				NGUITools.SetActive(uiObj_far, !(num < SwitchDistance));
				NGUITools.SetActive(uiObj_near, num < SwitchDistance);
			}
		}
	}
}
