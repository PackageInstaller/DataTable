namespace VGame.Battle.Model
{
	public struct MotionCommand
	{
		public EMotionCommandType Type;

		public EMotionChannel Channel;

		public EMotionOp Op;

		public int Priority;

		public EMotionGroup GroupMask;

		public TSVector Vector;

		public TSQuaternion Quat;
	}
}
