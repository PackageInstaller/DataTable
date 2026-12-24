namespace VGame.Battle.Model.EventDef
{
	public struct Evt_ViewUnitCreated
	{
		public int LogicId;

		public int ParentLogicId;

		public int RootLogicId;

		public int ConfigId;

		public EEntityType Type;

		public int Group;

		public int TeamCode;

		public bool SyncTransform;

		public TSVector Position;

		public TSQuaternion Rotation;

		public TSVector Scale;

		public FP FixedTime;
	}
}
