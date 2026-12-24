namespace StoryFlowSys
{
	[ExecuteAlways]
	public class BodyAssetsTableDataStruct
	{
		public int ID;

		public int StoryID;

		public int StoryIndex;

		public string Header;

		public string FileName;

		public string StandardFileName;

		public string Detail;

		public string Personality;

		public string Emotion;

		public bool IsReady;

		public bool IsLoop;

		public BodyPosture Postrue;

		public bool HasPostureChange;

		public bool HasBodyRotate;

		public bool HasBodyMove;

		public float PlayRate;

		public bool CanMirror;

		public AvoidBodyModelGlitchParam AvoidBodyModelGlitchParam;

		public BodyWithCameraParam BodyWithCameraParam;

		public string Avatar;
	}
}
