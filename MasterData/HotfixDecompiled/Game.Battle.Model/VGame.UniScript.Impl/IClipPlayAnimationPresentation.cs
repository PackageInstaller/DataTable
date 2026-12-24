namespace VGame.UniScript.Impl
{
	public interface IClipPlayAnimationPresentation
	{
		bool OnInitialize(CLIP_PlayAnimation clip);

		void OnEnter(CLIP_PlayAnimation clip, string variantEffectKey, FP startPlayTime);

		void OnUpdate(CLIP_PlayAnimation clip, FP time);

		void AnimMetaUpdate(CLIP_PlayAnimation clip, FP time, AnimationMeta meta);

		void OnViewUpdate(CLIP_PlayAnimation clip, FP time);

		void OnExit(CLIP_PlayAnimation clip, FP alignTime);

		void OnRootDestroyed(CLIP_PlayAnimation clip, FP alignTime);

		void OnResume(CLIP_PlayAnimation clip, bool inEditor = false);

		void OnSeek(CLIP_PlayAnimation clip, FP elapsed);
	}
}
