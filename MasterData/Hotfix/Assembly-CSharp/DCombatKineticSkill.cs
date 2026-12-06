public class DCombatKineticSkill : DCombatBulletSkill
{
	public override void Init()
	{
		base.Init();
		if (_instigator.combater != null && _instigator.combater.BindChar != null && _instigator.combater.BindChar.ActiveModel != null)
		{
			WorldMarker[] componentsInChildren = GetComponentsInChildren<WorldMarker>(includeInactive: true);
			if (componentsInChildren.Length != 0)
			{
				Character bindChar = _instigator.combater.BindChar;
				bindChar.ActiveModel.Hop(componentsInChildren[0].CachedTrans.position, keepDir: true, rayCheck: true, _instigator.combater.BindChar.ActiveModel.useMonsterBarrier, enableCC: true);
				bindChar.ActiveModel.CachedTrans.rotation = componentsInChildren[0].CachedTrans.rotation;
			}
		}
	}
}
