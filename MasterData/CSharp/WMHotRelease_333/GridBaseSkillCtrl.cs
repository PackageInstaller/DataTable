using System.Text;

public class GridBaseSkillCtrl : BaseSkillCtrl
{
	protected GridVector _pos;

	protected MapGridItemCtrl _gridCtrl;

	protected string _effectId;

	protected string _effectParam;

	public virtual void Start(PerformData performData, GridVector pos, string effectId)
	{
		_pos = pos;
		_gridCtrl = MapGridLayout.inst.GetByPos(pos);
		_sb = new StringBuilder();
		_logTitle = "【" + _effectId + "】";
		if (_gridCtrl != null)
		{
			_effectId = effectId;
			if (_gridCtrl.data.HasEffect(effectId))
			{
				_effectParam = _gridCtrl.data.GetEffectParam(effectId);
			}
			LogState("激活");
		}
	}

	public override void LogState(string log)
	{
		if (HotApp.inst.IsEditor)
		{
			LogStackManager.Log(MapGridLayout.inst.gameObject, LogType.SkillController, _logTitle + log);
		}
	}
}
