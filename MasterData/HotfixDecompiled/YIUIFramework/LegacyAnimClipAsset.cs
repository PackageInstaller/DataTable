[Serializable]
public class LegacyAnimClipAsset : PlayableAsset
{
	public AnimationClip clip;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		if (WrappersManagerImpl.IsPatched(12))
		{
			return WrappersManagerImpl.GetPatch(12).__Gen_Wrap_8(this, graph, owner);
		}
		ScriptPlayable<LegacyAnimPlayable> scriptPlayable = ScriptPlayable<LegacyAnimPlayable>.Create(graph);
		scriptPlayable.GetBehaviour().clip = clip;
		return scriptPlayable;
	}
}
