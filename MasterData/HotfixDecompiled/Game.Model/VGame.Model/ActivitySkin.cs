namespace VGame.Model
{
	public sealed class ActivitySkin
	{
		public int ActId;

		public int NameId;

		public int DescId;

		public int SubDescId;

		public string ImgType;

		public string ImgRaw;

		public static ActivitySkin FromCfg(CActConfig cfg)
		{
			if (cfg == null)
			{
				return null;
			}
			return 0 switch
			{
				_ => new ActivitySkin
				{
					ActId = ((CActConfig)(cfg)).Id,
					NameId = ((CActConfig)(cfg)).Name,
					DescId = ((CActConfig)(cfg)).Desc,
					SubDescId = ((CActConfig)(cfg)).SubDesc,
					ImgType = ((CActConfig)(cfg)).ImgType,
					ImgRaw = ((CActConfig)(cfg)).ImgBackground
				}, 
			};
		}
	}
}
