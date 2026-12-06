using Game.Render.Object;

public class ShowSublineData : BattlePerformData
{
	private BaseUnitCtrl _caster;

	private BaseUnitCtrl _target;

	private ImgTipType _type;

	private int _lineId;

	public void Init(BaseUnitCtrl caster, BaseUnitCtrl target, ImgTipType type)
	{
		_caster = caster;
		_target = target;
		_type = type;
	}

	public override void PreExcute()
	{
		ShowLine();
	}

	public override void OnPerform()
	{
		HideLine();
	}

	public override void Undo()
	{
		HideLine();
	}

	public override void Clear()
	{
		base.Clear();
		_caster = null;
		_target = null;
		_type = ImgTipType.None;
		_lineId = 0;
	}

	private void ShowLine()
	{
		if (RoundManager.inst.IsPlayerTurn)
		{
			_lineId = UnitsIndicatorLine.inst.ShowSpecialLine(_caster, _target, IndicatorType.AidDefend, null);
			_caster.view.ShowOutline(Define.AidDefendOutlineColor);
			_caster.view.SetFlashColor(Define.AidDefendFlashStartColor, Define.AidDefendFlashEndColor);
			_caster.view.ShowSelectLit();
		}
	}

	private void HideLine()
	{
		if (_lineId != 0 && UnitsIndicatorLine.inst.Recycle(_lineId))
		{
			_caster.view.RevertColor();
			_caster.view.HideOutline();
			_lineId = 0;
		}
	}
}
