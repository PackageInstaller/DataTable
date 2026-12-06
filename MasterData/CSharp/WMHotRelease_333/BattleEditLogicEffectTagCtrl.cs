using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class BattleEditLogicEffectTagCtrl : HotBehaviour
{
	public Text title;

	public InputField paramInput;

	private MapGridItemData _gridItemData;

	private int _index;

	private CallbackVoid _refreshCB;

	private bool _isOrigin;

	public WMCallBackVoid destroyCB;

	public string effectId
	{
		[CompilerGenerated]
		get
		{
			return (!_isOrigin) ? _gridItemData.destroyEffects.get_Item(_index) : _gridItemData.effects.get_Item(_index);
		}
	}

	private void OnEnable()
	{
		paramInput.onEndEdit.AddListener(OnModifyParam);
	}

	private void OnDisable()
	{
		paramInput.onEndEdit.RemoveListener(OnModifyParam);
	}

	public static BattleEditLogicEffectTagCtrl Show(Transform parent, MapGridItemData gridItemData, int index, CallbackVoid refreshCB, bool isOrigin = true)
	{
		BattleEditLogicEffectTagCtrl battleEditLogicEffectTagCtrl = LogicUtils.AddChild<BattleEditLogicEffectTagCtrl>(parent, "UIPrefabsScenes/BattleEditScene/BattleEditLogicEffectTag", -1, string.Empty);
		battleEditLogicEffectTagCtrl.Init(gridItemData, index, refreshCB, isOrigin);
		return battleEditLogicEffectTagCtrl;
	}

	private void Init(MapGridItemData gridItemData, int index, CallbackVoid refreshCB, bool isOrigin)
	{
		_gridItemData = gridItemData;
		_index = index;
		_refreshCB = refreshCB;
		_isOrigin = isOrigin;
		string text = ((!isOrigin) ? gridItemData.destroyEffects.get_Item(index) : gridItemData.effects.get_Item(index));
		title.text = text;
		string text2 = ((!isOrigin) ? gridItemData.destroyEffectsParams.get_Item(index) : gridItemData.effectsParams.get_Item(index));
		if (BattleEditScene.inst.editType == BattleEditScene.EditType.Art)
		{
			transform.Find("art").gameObject.SetActive(value: true);
			transform.Find("logic").gameObject.SetActive(value: false);
			IReadOnlyDictionary<string, string> dicByKey = LogicCache.GetDicByKey(text, LogicCache.DicMapGridEffectConfig);
			transform.Find("art/desc").GetComponent<Text>().text = dicByKey.get_Item("name");
			return;
		}
		transform.Find("art").gameObject.SetActive(value: false);
		transform.Find("logic").gameObject.SetActive(value: true);
		if (string.IsNullOrEmpty(text2))
		{
			paramInput.interactable = false;
			paramInput.text = "不需要参数";
			Button component = transform.Find("logic/btnParamDetail").GetComponent<Button>();
			component.interactable = false;
		}
		else
		{
			paramInput.text = text2;
			transform.Find("logic/btnParamDetail").GetComponent<Button>().onClick.AddListener(OnClickEditParam);
		}
		GameObject gameObject = transform.Find("logic/btnDelete").gameObject;
		gameObject.GetComponent<Button>().onClick.AddListener(OnClickDelete);
		gameObject.SetActive(_gridItemData.elementId == "-1");
	}

	public void OnClickDelete()
	{
		BattleEditScene.inst.MarkBeforeEdit();
		if (_gridItemData.effects.Count != _gridItemData.effectsParams.Count)
		{
			Debug.LogError("2检测到遗漏bug,重新编辑本地格的格子效果即可修复. 格子坐标:" + _gridItemData.pos);
			_gridItemData.effects.Clear();
			_gridItemData.effectsParams.Clear();
		}
		else
		{
			Delete();
		}
		BattleEditScene.inst.gridEffectPreviewCtrl.Refresh();
		_refreshCB();
	}

	private void Delete()
	{
		string text = effectId;
		List<MapPointBlockData> dicBlocksPoints = MapGridLayout.inst.gridData.dicBlocksPoints;
		List<MapGridItemCtrl> items = BattleEditScene.inst.gridSetting.items;
		for (int i = 0; i < items.Count; i++)
		{
			if (MapGridLayout.inst.gridData.HadBlockInBattleEditScene(items.get_Item(i).gridPos))
			{
				continue;
			}
			int num = -1;
			List<string> effects = items.get_Item(i).data.effects;
			for (int j = 0; j < effects.Count; j++)
			{
				if (effects.get_Item(j) == text)
				{
					num = j;
					break;
				}
			}
			if (num != -1)
			{
				items.get_Item(i).data.effects.RemoveAt(num);
				items.get_Item(i).data.effectsParams.RemoveAt(num);
			}
		}
	}

	private void OnModifyParam(string param)
	{
		if (BattleEditScene.inst != null)
		{
			BattleEditScene.inst.MarkBeforeEdit();
		}
		if (_isOrigin)
		{
			_gridItemData.effectsParams.set_Item(_index, param);
		}
		else
		{
			_gridItemData.destroyEffectsParams.set_Item(_index, param);
		}
		if (paramInput != null)
		{
			paramInput.text = param;
		}
	}

	public void OnClickTip()
	{
		IReadOnlyDictionary<string, string> dicByKey = LogicCache.GetDicByKey(effectId, LogicCache.DicMapGridEffectConfig);
		IReadOnlyDictionary<string, string> readOnlyDictionary = dicByKey;
		string msg = readOnlyDictionary.get_Item("id") + "\n" + readOnlyDictionary.get_Item("name") + "\n" + readOnlyDictionary.get_Item("comments");
		AlertManager.Show(msg);
	}

	public void OnClickEditParam()
	{
		BattleEditScene.inst.effectParamEditCtrl.Refresh(OnModifyParam, this, _gridItemData);
	}

	private void OnDestroy()
	{
		if (destroyCB != null)
		{
			destroyCB();
		}
	}
}
