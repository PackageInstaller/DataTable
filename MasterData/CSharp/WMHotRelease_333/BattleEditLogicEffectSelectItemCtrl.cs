using UnityEngine;
using UnityEngine.UI;

public class BattleEditLogicEffectSelectItemCtrl : HotBehaviour
{
	public Text nameText;

	public Text descText;

	private BattleEditLogicEffectData _data;

	private WMCallBackobject _callBack;

	public static void Create(Transform parent, BattleEditLogicEffectData data, WMCallBackobject callBack)
	{
		BattleEditLogicEffectSelectItemCtrl battleEditLogicEffectSelectItemCtrl = LogicUtils.AddChild<BattleEditLogicEffectSelectItemCtrl>(parent, "UIPrefabsScenes/BattleEditScene/BattleEditLogicEffectSelectItem", -1, string.Empty);
		battleEditLogicEffectSelectItemCtrl.Init(data, callBack);
	}

	private void Init(BattleEditLogicEffectData data, WMCallBackobject callBack)
	{
		_data = data;
		_callBack = callBack;
		nameText.text = "[" + data.id + "]";
		descText.text = data.name;
		transform.Find("btnSelect").GetComponent<Button>().onClick.AddListener(OnClickSelect);
		transform.Find("btnDetail").GetComponent<Button>().onClick.AddListener(OnClickDetail);
	}

	public void OnClickDetail()
	{
		AlertManager.Show(_data.desc);
	}

	public void OnClickSelect()
	{
		if (_callBack != null)
		{
			_callBack(_data);
		}
	}
}
