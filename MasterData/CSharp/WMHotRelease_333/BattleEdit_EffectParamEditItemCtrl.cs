using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BattleEdit_EffectParamEditItemCtrl : HotBehaviour
{
	public GameObject btn;

	public InputField paramInput;

	public Text descText;

	public Text btnText;

	private EffectParamEditItemData _data;

	private bool _focus;

	public static BattleEdit_EffectParamEditItemCtrl Show(Transform parent, EffectParamEditItemData data)
	{
		BattleEdit_EffectParamEditItemCtrl battleEdit_EffectParamEditItemCtrl = LogicUtils.AddChild<BattleEdit_EffectParamEditItemCtrl>(parent, "UIPrefabsScenes/BattleEditScene/BattleEdit_EffectParamEditItem", -1, string.Empty);
		battleEdit_EffectParamEditItemCtrl.Init(data);
		return battleEdit_EffectParamEditItemCtrl;
	}

	private void Init(EffectParamEditItemData data)
	{
		_data = data;
		paramInput.text = data.param;
		descText.text = data.desc;
		SetBtnLabel(data.funType, _focus);
		btn.SetActive(data.funType != EffectParamEditItemData.FunType.None);
		btn.GetComponent<Button>().onClick.AddListener(() =>
		{
			string text = paramInput.text;
			_focus = !_focus;
			SetBtnLabel(data.funType, _focus);
			if (_focus)
			{
				BattleEditUtils.ClearAllColor();
				if (data.funType == EffectParamEditItemData.FunType.HighlightGrid)
				{
					string[] array = text.Split('#');
					for (int i = 0; i < array.Length; i++)
					{
						GridVector gridVector = GridVector.FromString(array[i]);
						BattleEdit_CameraCtrl.LookAt(gridVector);
						BattleEditUtils.SetGridEnableColor(gridVector);
					}
				}
				else if (data.funType == EffectParamEditItemData.FunType.HighlightDecoration)
				{
					string[] array2 = text.Split('#');
					for (int j = 0; j < array2.Length; j++)
					{
						BattleEdit_CameraCtrl.LookAt(data.itemCtrl.data.pos);
						BattleEditUtils.SetDecorationColor(data.itemCtrl.extraDecorations.get_Item(int.Parse(text)));
					}
				}
				else if (data.funType == EffectParamEditItemData.FunType.HighlightCard)
				{
					string[] array3 = text.Split('#');
					for (int k = 0; k < array3.Length; k++)
					{
						int cardId = int.Parse(array3[k]);
						List<BattleEditMapPointUnit> monsterPointByCardId = BattleEditMapGridLayoutExt.inst.GetMonsterPointByCardId(cardId);
						for (int l = 0; l < monsterPointByCardId.Count; l++)
						{
							GridVector pos = monsterPointByCardId.get_Item(l).data.pos;
							BattleEdit_CameraCtrl.LookAt(pos);
							BattleEditUtils.SetGridEnableColor(pos);
						}
					}
				}
				else if (data.funType == EffectParamEditItemData.FunType.UnitParam)
				{
					BattleEditScene.inst.addUnitParamSettingCtrl.Show(data.param, (string s) =>
					{
						data.param = s;
						paramInput.text = s;
					});
				}
			}
			else
			{
				BattleEditUtils.ClearAllColor();
				BattleEdit_CameraCtrl.LookAt(data.itemCtrl.gridPos);
				BattleEditUtils.SetGridEnableColor(data.itemCtrl.gridPos);
				SetBtnLabel(data.funType, focus: false);
				if (data.funType == EffectParamEditItemData.FunType.UnitParam)
				{
					BattleEditScene.inst.addUnitParamSettingCtrl.Hide();
					BattleEdit_EffectParamEditCtrl hotComponentInParent = gameObject.GetHotComponentInParent<BattleEdit_EffectParamEditCtrl>();
					hotComponentInParent.SaveModified();
				}
			}
		});
	}

	private void SetBtnLabel(EffectParamEditItemData.FunType funType, bool focus)
	{
		if (focus)
		{
			btnText.text = ((funType != EffectParamEditItemData.FunType.UnitParam) ? "取消" : "确认");
		}
		else
		{
			btnText.text = ((funType != EffectParamEditItemData.FunType.UnitParam) ? "聚焦" : "参数");
		}
	}
}
