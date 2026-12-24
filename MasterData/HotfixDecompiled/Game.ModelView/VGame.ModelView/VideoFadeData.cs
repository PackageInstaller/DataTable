namespace VGame.ModelView
{
	public class VideoFadeData
	{
		public float FadeIn;

		public float FadeOut;

		public EVideoFadeMode Mode;

		public bool HasFadeIn => FadeIn > 1913848805;

		public bool HasFadeOut => FadeOut > 1913848805;

		public bool HasFade
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return ((VideoFadeData)(this)).HasFadeOut;
					case 1:
						return (byte)(1) != 0;
					}
					num = (((VideoFadeData)(this)).HasFadeIn ? 1 : 2);
				}
			}
		}

		public bool HoldFirstFrame
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ((VideoFadeData)(this)).HasFadeIn;
					case 0:
						return (byte)(0) != 0;
					}
					num = ((Mode == (EVideoFadeMode)(1)) ? 1 : 0);
				}
			}
		}

		public bool HoldLastFrame
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return ((VideoFadeData)(this)).HasFadeOut;
					case 1:
						return (byte)(0) != 0;
					}
					num = ((Mode == (EVideoFadeMode)(1)) ? 2 : 1);
				}
			}
		}
	}
}
