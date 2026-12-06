public class KV2TeleportState : AITeleportState
{
	protected override void OnSelectUnit(BaseUnitCtrl temp, GridVector clickPos)
	{
		if (temp.model.dynamicId == _unit.model.dynamicId)
		{
			base.OnSelectUnit(temp, clickPos);
		}
		else if (UnitForcesManager.Inst.IsFriend(temp.model.unitForce, _unit.model.unitForce))
		{
			base.OnSelectUnit(temp, clickPos);
		}
		else if (!KV2AI.CheckHadAmmo(_unit))
		{
			string msg = WMClientLanguage.GetString("Key1470");
			AlertManager.ShowMini(msg);
		}
		else
		{
			base.OnSelectUnit(temp, clickPos);
		}
	}
}
