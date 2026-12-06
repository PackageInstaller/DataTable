using System.Collections.Generic;
using UnityEngine;

public class ShowWarningGridsData : BattlePerformData
{
	private BaseUnitCtrl _unit;

	private SkillInfo _skillInfo;

	private List<Transform> _skillWarningGrids;

	private PreWarningSkillCtrl _preWarningSkillCtrl;

	public void Init(BaseUnitCtrl unit, SkillInfo skillInfo, PreWarningSkillCtrl preWarningSkillCtrl)
	{
		_unit = unit;
		_skillInfo = skillInfo;
		_preWarningSkillCtrl = preWarningSkillCtrl;
	}

	public override void OnPerform()
	{
		ShowWarningGrids(show: true);
	}

	public void ShowWarningGrids(bool show)
	{
		if (!show)
		{
			if (_skillWarningGrids != null)
			{
				for (int i = 0; i < _skillWarningGrids.Count; i++)
				{
					_skillWarningGrids.get_Item(i).position = Define.HIDE_POS;
					_skillWarningGrids.get_Item(i).gameObject.SetActive(value: false);
				}
			}
		}
		else
		{
			ShowWarningGrids(_preWarningSkillCtrl.CalcWarningGrids());
		}
	}

	protected void ShowWarningGrids(List<GridVector> range)
	{
		range.Except(_unit.model.GetOccupyGrids());
		if (_skillWarningGrids == null)
		{
			_skillWarningGrids = new List<Transform>();
		}
		Transform markGridsAnchor = MapCtrl.inst.MarkGridsAnchor;
		for (int i = 0; i < range.Count; i++)
		{
			MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(range.get_Item(i));
			if (byPos != null)
			{
				while (_skillWarningGrids.Count <= i)
				{
					GameObject gameObject = Object.Instantiate(WMResources.Load(_skillInfo.skBase.warningGrid) as GameObject);
					Transform transform = gameObject.transform;
					transform.SetParent(markGridsAnchor);
					transform.localScale = Vector3.one;
					_skillWarningGrids.Add(transform);
				}
				Transform transform2 = _skillWarningGrids.get_Item(i);
				transform2.gameObject.SetActive(value: true);
				transform2.position = MapGridLayout.inst.ToWorldPosWithHeight(range.get_Item(i), offsetForZFight: true);
			}
		}
	}

	public override void Clear()
	{
		base.Clear();
		_unit = null;
		_skillInfo = null;
		_preWarningSkillCtrl = null;
	}

	public static ShowWarningGridsData RawShowWarningGridsData(PerformData data, BaseUnitCtrl unit, SkillInfo skillInfo, PreWarningSkillCtrl preWarningSkillCtrl)
	{
		ShowWarningGridsData showWarningGridsData = new ShowWarningGridsData();
		showWarningGridsData.Init(unit, skillInfo, preWarningSkillCtrl);
		data.AppendPerform(showWarningGridsData);
		return showWarningGridsData;
	}
}
