namespace VGame.RenderCore
{
	public abstract class RenderEnvironmentModule : ScriptableObject
	{
		[SerializeField]
		private bool enabled = (byte)(1) != 0;

		public bool Enabled => enabled;

		public virtual void Initialize(RenderEnvironmentContext context)
		{
		}

		public abstract void Apply(RenderEnvironmentContext context);

		public virtual void Modify(RenderEnvironmentModule module)
		{
		}

		public virtual void Dispose(RenderEnvironmentContext context)
		{
		}
	}
}
