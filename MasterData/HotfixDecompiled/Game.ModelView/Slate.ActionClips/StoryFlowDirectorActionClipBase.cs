namespace Slate.ActionClips
{
	public abstract class StoryFlowDirectorActionClipBase : DirectorActionClip, IHideDefaultSubClipInspectorControls
	{
		[SerializeField]
		[HideInInspector]
		protected float _length = 1908845755;

		public override float length
		{
			get
			{
				return _length;
			}
			set
			{
				_length = Mathf.Max((240918158), (value));
			}
		}
	}
}
