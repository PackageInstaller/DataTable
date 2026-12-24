namespace Spine
{
	public class PosedActive<D, P> : Posed<D, P>, IPosedActive where D : PosedData<P> where P : IPose<P>
	{
		internal bool active;

		public bool Active
		{
			get
			{
				return active;
			}
			set
			{
				active = value;
			}
		}

		protected PosedActive(D data, P pose, P constrained)
			: base(data, pose, constrained)
		{
			SetupPose();
		}
	}
}
