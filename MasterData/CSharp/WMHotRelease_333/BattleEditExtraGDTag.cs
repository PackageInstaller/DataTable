using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class BattleEditExtraGDTag : HotBehaviour
{
	private BattleEditGridSetting _battleEditGridSetting;

	private BattleEditMapPointExtraGD _item;

	public Text title;

	public Text indexText;

	public Image bg;

	public Toggle unitDecorationToggle;

	private Color _originColor;

	public BattleEditMapPointExtraGD data
	{
		[CompilerGenerated]
		get
		{
			return _item;
		}
	}

	public static BattleEditExtraGDTag Show(BattleEditGridSetting battleEditGridSetting, BattleEditMapPointExtraGD item)
	{
		BattleEditExtraGDTag battleEditExtraGDTag = LogicUtils.AddChild<BattleEditExtraGDTag>(battleEditGridSetting.goContentGrid.transform, "UIPrefabsScenes/BattleEditScene/BattleEditExtraGDTag", -1, string.Empty);
		battleEditExtraGDTag.Init(battleEditGridSetting, item);
		return battleEditExtraGDTag;
	}

	private void Init(BattleEditGridSetting battleEditGridSetting, BattleEditMapPointExtraGD item)
	{
		_battleEditGridSetting = battleEditGridSetting;
		_item = item;
		title.text = item.data.path.Replace("decoration/", string.Empty);
		indexText.text = "物料" + item.data.index;
		transform.Find("content/btnShow").GetComponent<Button>().onClick.AddListener(OnClickShowParams);
		SetBgColor();
		SetUIByEditType();
	}

	private void SetBgColor()
	{
		if (_item.data.path.Contains("decoration/"))
		{
			_originColor = Color.cyan;
		}
		else
		{
			_originColor = Color.white;
		}
		bg.color = _originColor;
	}

	private void SetUIByEditType()
	{
		if (BattleEditScene.inst.editType == BattleEditScene.EditType.Art)
		{
			unitDecorationToggle.gameObject.SetActive(value: false);
			transform.Find("content/btnDelete").GetComponent<Button>().onClick.AddListener(OnClickDelete);
		}
		else
		{
			if (BattleEditScene.inst.editType != BattleEditScene.EditType.Logic)
			{
				return;
			}
			transform.Find("content/btnDelete").gameObject.SetActive(value: false);
			unitDecorationToggle.isOn = _item.data.isLogicDecoration;
			unitDecorationToggle.onValueChanged.AddListener((bool check) =>
			{
				if (check)
				{
					CheckCurExtraGDTag();
				}
				else
				{
					_item.data.isLogicDecoration = false;
				}
			});
		}
	}

	public void OnClickDelete()
	{
		BattleEditScene.inst.MarkBeforeEdit();
		BattleEditMapGridLayoutExt.inst.DeleteExtraGridOrDecoration(_item);
		_battleEditGridSetting.RefreshUI();
	}

	public void CheckCurExtraGDTag()
	{
		List<BattleEditMapPointExtraGD> extraGDByPos = BattleEditMapGridLayoutExt.inst.GetExtraGDByPos(_item.data.gridPos);
		for (int i = 0; i < extraGDByPos.Count; i++)
		{
			extraGDByPos.get_Item(i).data.isLogicDecoration = false;
		}
		_item.data.isLogicDecoration = true;
		_battleEditGridSetting.RefreshExtraGDTag();
	}

	public void LoseFoces()
	{
		if (bg != null)
		{
			bg.color = _originColor;
		}
	}

	public void OnClickShowParams()
	{
		if (BattleEditScene.inst.editType == BattleEditScene.EditType.Art)
		{
			OnClickShowForArt();
		}
		else
		{
			OnClickShowForLogic();
		}
	}

	private void OnClickShowForArt()
	{
		if (_battleEditGridSetting.extraGDSetting.gameObject.activeSelf)
		{
			if (_battleEditGridSetting.extraGDSetting.extraGD == _item)
			{
				_battleEditGridSetting.extraGDSetting.Hide();
				return;
			}
			_battleEditGridSetting.extraGDSetting.Hide();
			_battleEditGridSetting.extraGDSetting.Load(_item, this);
			bg.color = Color.green;
		}
		else
		{
			_battleEditGridSetting.extraGDSetting.Load(_item, this);
			bg.color = Color.green;
		}
	}

	private void OnClickShowForLogic()
	{
		if (_battleEditGridSetting.extraGDSettingForLogic.gameObject.activeSelf)
		{
			if (_battleEditGridSetting.extraGDSettingForLogic.extraGD == _item)
			{
				_battleEditGridSetting.extraGDSettingForLogic.Hide();
				return;
			}
			_battleEditGridSetting.extraGDSettingForLogic.Hide();
			_battleEditGridSetting.extraGDSettingForLogic.Load(_item, this);
			bg.color = Color.green;
		}
		else
		{
			_battleEditGridSetting.extraGDSettingForLogic.Load(_item, this);
			bg.color = Color.green;
		}
	}

	public void OnClickDecoration()
	{
		_battleEditGridSetting.extraGDSetting.Hide();
		_battleEditGridSetting.extraGDSetting.Load(_item, this);
		bg.color = Color.green;
	}

	private void OnDestroy()
	{
		if (_battleEditGridSetting.extraGDSetting.extraGD == _item)
		{
			_battleEditGridSetting.extraGDSetting.Hide();
		}
		if (_battleEditGridSetting.extraGDSettingForLogic.extraGD == _item)
		{
			_battleEditGridSetting.extraGDSettingForLogic.Hide();
		}
		unitDecorationToggle.onValueChanged.RemoveAllListeners();
	}
}
