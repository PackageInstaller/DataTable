namespace IQIGame.Onigao.GamePlay;

public class SyncAnimatorExceptMove : SyncAnimator
{
	public override void OnSetFloat(int id, float value)
	{
		if (id != AnimationConst.Param_Speed)
		{
			base.OnSetFloat(id, value);
		}
	}
}
