namespace VGame.ModelView
{
	public struct NoramlSwitchCMD
	{
		public ECameraTemplateType CameraPos;

		public int ownerId;

		public ECameraTargetType type;

		public bool bLockPriority;

		public int priority;

		public bool bUseChangeConf;

		public CameraArgvChangeConf changeConf;

		public bool bSetLog;

		public bool bExitAnimCam;

		public bool bMustHorizontal;
	}
}
