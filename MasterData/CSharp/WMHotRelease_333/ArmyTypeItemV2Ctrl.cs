using UnityEngine;
using UnityEngine.UI;

public class ArmyTypeItemV2Ctrl : HotBehaviour
{
	public GameObject BG1;

	public GameObject BG2;

	public Text Name;

	public Button Btn;

	private int _armyType;

	private CallBackInt _onClick;

	private string[] _armyTypeName = new string[3] { "Key15", "Key13", "Key14" };

	private bool _available;

	public static ArmyTypeItemV2Ctrl GetArmyTypeItem(Transform parent)
	{
		return LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/CardGroupV2/CardGroupArmyType.prefab", -1, string.Empty).GetHotComponent<ArmyTypeItemV2Ctrl>();
	}

	public void Show(int armyType, bool available, CallBackInt onClick)
	{
		_armyType = armyType;
		Btn.onClick.AddListener(OnClick);
		Name.text = WMClientLanguage.GetString(_armyTypeName[armyType]);
		Name.color = ((!available) ? new Color(167f / 255f, 164f / 255f, 0.6196079f) : new Color(0.1215686f, 0.1176471f, 0.1098039f));
		_onClick = onClick;
		_available = available;
		if (available)
		{
			BG1.SetActive(value: true);
		}
		else
		{
			BG2.SetActive(value: true);
		}
	}

	public void OnClick()
	{
		if (_available)
		{
			if (_onClick != null)
			{
				_onClick(_armyType);
			}
		}
		else
		{
			AlertManager.ShowMini(HotBehaviour.LANG("413"));
		}
	}
}
