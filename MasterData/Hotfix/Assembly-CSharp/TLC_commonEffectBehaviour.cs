using Framework.Helper;
using UnityEngine.Playables;

public class TLC_commonEffectBehaviour : PlayableBehaviour
{
	public string EffectPath;

	public string BindPoint;

	public bool InScene;

	public CommonModel Model;

	public override void OnBehaviourPlay(Playable playable, FrameData frameData)
	{
		if (MonoSingleton<EffectMgr>.Valid() && !(Model == null) && !EffectPath.IsNullOrEmpty() && !BindPoint.IsNullOrEmpty())
		{
			Model.PlayEffect(EffectPath, BindPoint, InScene);
		}
	}
}
