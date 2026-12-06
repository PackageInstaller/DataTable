namespace GameLogic.GameModules.CombatModule;

public delegate void Combat_FireBullet(string bulletName, string alias, string bindPoint, bool endWithAction, bool followPos, bool followRot, int bulletID, BulletEffectType bulletType, string effName, string effAlias, string effectBindPoint, float speed, int skillId, int actionId);
