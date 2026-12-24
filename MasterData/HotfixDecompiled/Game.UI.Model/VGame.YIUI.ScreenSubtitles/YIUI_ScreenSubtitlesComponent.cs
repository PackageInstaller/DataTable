namespace VGame.YIUI.ScreenSubtitles
{
	public class YIUI_ScreenSubtitlesComponent : Entity, IAwake, IDestroy
	{
		public bool showing;

		public BindableProperty<Evt_ShowScreenSubtitlesText> Evt_ShowScreenSubtitlesTextProperty = new BindableProperty<Evt_ShowScreenSubtitlesText>();
	}
}
