using System.Collections.Generic;

public class BallisticCurveData : BattlePerformData
{
	public List<BaseUnitCtrl> Targets = new List<BaseUnitCtrl>();

	public List<string> Effect = new List<string>();

	public void AddEffect(BaseUnitCtrl target, string effect)
	{
		Targets.Add(target);
		Effect.Add(effect);
	}

	public override void OnPerform()
	{
		for (int i = 0; i < Targets.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = Targets.get_Item(i);
			string effectName = Effect.get_Item(i);
			baseUnitCtrl.view.ShowOneEffect(effectName);
		}
	}

	public override void Clear()
	{
		base.Clear();
		Targets.Clear();
		Effect.Clear();
	}
}
