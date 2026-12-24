namespace UnityEngine.UI.ProceduralImage
{
	[AttributeUsage(AttributeTargets.Class)]
	public class ModifierID : Attribute
	{
		private string name;

		public string Name
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(21))
				{
					return WrappersManagerImpl.GetPatch(21).__Gen_Wrap_13(this);
				}
				return name;
			}
		}

		public ModifierID(string name)
		{
			this.name = name;
		}
	}
}
