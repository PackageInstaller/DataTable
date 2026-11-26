namespace Lens.Gameplay.Modules.Azur;

public class DynamicAreaCheckWorldAreaUnitCfgEntity : AreaCheckWorldAreaUnitCfg
{
	private IDynamicAreaUpdatePos updatePosFunc;

	private int m_OverrideTriggerActionId;

	public void InitData(AreaCheckArg arg)
	{
		InitData(arg.dyArg.cfgId);
		updatePosFunc = arg.dyArg.IUpdatePos;
		areaPos = arg.dyArg.areaPos;
		m_OverrideTriggerActionId = arg.dyArg.overrideAreaTriggerId;
	}

	public override void UpdateAreaPos()
	{
		if (updatePosFunc != null)
		{
			areaPos = updatePosFunc.UpdatePos();
		}
	}

	public override bool GetAreaUnitActionCfgId(out int cfgId)
	{
		if (m_OverrideTriggerActionId > 0)
		{
			cfgId = m_OverrideTriggerActionId;
			return true;
		}
		return base.GetAreaUnitActionCfgId(out cfgId);
	}
}
