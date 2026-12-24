namespace VGame.ModelView
{
	public class DisplayCameraContext
	{
		public int CameraIndex { get; }

		public int StationTemplateID { get; set; } = -1;

		public int CamID { get; set; } = -1;

		public string StationTemplatePath { get; set; } = string.Empty;

		public Cutscene Cutscene { get; set; }

		public DisplayCameraContext(int index)
		{
			CameraIndex = index;
		}
	}
}
