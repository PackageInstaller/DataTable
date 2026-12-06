using System;
using Framework.Helper;
using Framework.Signal;

[Serializable]
public class ActionEvent_bullet : ActionEvent
{
	public static readonly string BUL_SRC_PATH = "Prefab/Bullet/";

	public static readonly string EFF_SRC_PATH = "Prefab/Effect/";

	public bool UnlockLimit;

	public string UnlockLimitString = "";

	public string EffectName = "";

	public string AliasName = "";

	public EnumEffectBindPoint HostBindPoint;

	public float FlySpeed;

	public int BulletId;

	public int SkillId;

	public bool InScene;

	public BulletEffectType BulletType;

	public EnumEffectEndCondition EndCondition;

	public bool Follow;

	public string BindEffectName = "";

	public string BindEffectAliasName = "";

	public EnumEffectBindPoint EffectBindPoint;

	public bool OnlyPlayerCanPlay;

	public override bool Exec(ActionData in_data)
	{
		string in_unlockLimit = string.Empty;
		if (UnlockLimit)
		{
			in_unlockLimit = UnlockLimitString;
		}
		Singleton<SignalManager>.Get().Find<Signal_ActionEvent_fireBullet>()?.Invoke(in_data, BUL_SRC_PATH + EffectName, AliasName, HostBindPoint, EndCondition, !InScene, Follow, BulletId, in_unlockLimit, BulletType, EFF_SRC_PATH + BindEffectName, BindEffectAliasName, EffectBindPoint, FlySpeed, SkillId, OnlyPlayerCanPlay);
		return true;
	}

	public override void CopyFrom(ActionEvent in_src)
	{
		base.CopyFrom(in_src);
		if (!(in_src == null))
		{
			ActionEvent_bullet actionEvent_bullet = in_src as ActionEvent_bullet;
			if (actionEvent_bullet != null)
			{
				UnlockLimit = actionEvent_bullet.UnlockLimit;
				UnlockLimitString = actionEvent_bullet.UnlockLimitString;
				EffectName = actionEvent_bullet.EffectName;
				AliasName = actionEvent_bullet.AliasName;
				HostBindPoint = actionEvent_bullet.HostBindPoint;
				FlySpeed = actionEvent_bullet.FlySpeed;
				BulletId = actionEvent_bullet.BulletId;
				InScene = actionEvent_bullet.InScene;
				BulletType = actionEvent_bullet.BulletType;
				EndCondition = actionEvent_bullet.EndCondition;
				Follow = actionEvent_bullet.Follow;
				BindEffectName = actionEvent_bullet.BindEffectName;
				BindEffectAliasName = actionEvent_bullet.BindEffectAliasName;
				EffectBindPoint = actionEvent_bullet.EffectBindPoint;
				SkillId = actionEvent_bullet.SkillId;
				OnlyPlayerCanPlay = actionEvent_bullet.OnlyPlayerCanPlay;
			}
		}
	}
}
