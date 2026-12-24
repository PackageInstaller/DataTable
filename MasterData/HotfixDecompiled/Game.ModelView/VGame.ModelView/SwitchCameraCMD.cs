namespace VGame.ModelView
{
	public struct SwitchCameraCMD
	{
		public ECamCMDType CMDType;

		public NoramlSwitchCMD normalCmd;

		public AnimeSwitchCMD amimeCmd;

		public SwitchCameraCMD(AnimeSwitchCMD cmd)
		{
			amimeCmd = cmd;
			CMDType = (ECamCMDType)(1);
			normalCmd = default;
		}

		public SwitchCameraCMD(NoramlSwitchCMD cmd)
		{
			normalCmd = cmd;
			CMDType = (ECamCMDType)ExprUtility.Multiply((-1691519837), (0));
			amimeCmd = default;
		}
	}
}
