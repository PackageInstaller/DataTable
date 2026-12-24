[TrackBindingType(typeof(Animation))]
[TrackClipType(typeof(LegacyAnimClipAsset))]
[TrackColor(0.2f, 0.8f, 0.3f)]
public class LegacyAnimationTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		if (WrappersManagerImpl.IsPatched(0))
		{
			return WrappersManagerImpl.GetPatch(0).__Gen_Wrap_1(this, graph, go, inputCount);
		}
		ScriptPlayable<LegacyAnimMixer> scriptPlayable = ScriptPlayable<LegacyAnimMixer>.Create(graph, inputCount);
		LegacyAnimMixer behaviour = scriptPlayable.GetBehaviour();
		TimelineClip[] array = GetClips().ToArray();
		double[] array2 = new double[array.Length];
		float[] array3 = new float[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array2[i] = array[i].start;
			LegacyAnimClipAsset legacyAnimClipAsset = array[i].asset as LegacyAnimClipAsset;
			array3[i] = ((legacyAnimClipAsset != null && legacyAnimClipAsset.clip != null) ? legacyAnimClipAsset.clip.length : 0f);
		}
		behaviour.Init(array2, array3);
		return scriptPlayable;
	}

	public Playable <>iFixBaseProxy_CreateTrackMixer(PlayableGraph P0, GameObject P1, int P2)
	{
		return base.CreateTrackMixer(P0, P1, P2);
	}
}
