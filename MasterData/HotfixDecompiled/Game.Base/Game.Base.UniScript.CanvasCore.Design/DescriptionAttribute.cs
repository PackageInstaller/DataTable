namespace Game.Base.UniScript.CanvasCore.Design
{
	[AttributeUsage(AttributeTargets.All)]
	public class DescriptionAttribute : Attribute
	{
		public readonly string description;

		public readonly string docLink;

		public bool HasDoc => (string.IsNullOrEmpty(docLink) ? 1 : 0) == 0;

		public DescriptionAttribute(string description, string docLink = "")
		{
			this.description = description;
			this.docLink = docLink;
		}

		public void TryOpenDoc()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					Process.Start((string)(docLink));
					return;
				}
				if (((Game.Base.UniScript.CanvasCore.Design.DescriptionAttribute)(this)).HasDoc)
				{
					num = 0;
					continue;
				}
				return;
			}
		}
	}
}
