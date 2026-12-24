namespace Spine
{
	public class PosedData<P> : IPosedData where P : IPose<P>
	{
		internal readonly string name;

		internal readonly P setupPose;

		internal bool skinRequired;

		public string Name => name;

		public bool SkinRequired
		{
			get
			{
				return skinRequired;
			}
			set
			{
				skinRequired = value;
			}
		}

		protected PosedData(string name, P setupPose)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name", "name cannot be null.");
			}
			this.name = name;
			this.setupPose = setupPose;
		}

		public P GetSetupPose()
		{
			return setupPose;
		}

		public override string ToString()
		{
			return name;
		}
	}
}
