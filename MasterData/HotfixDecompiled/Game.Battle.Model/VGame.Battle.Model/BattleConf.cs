namespace VGame.Battle.Model
{
	[Serializable]
	public struct BattleConf
	{
		[fsSerializeAs("bDeveloperMode")]
		public bool bDeveloperMode;

		[fsSerializeAs("GlobalChangeCD")]
		public int GlobalChangeCD;

		[fsSerializeAs("TeamChangeCD")]
		public int TeamChangeCD;

		public void DefaultInit()
		{
			bDeveloperMode = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			GlobalChangeCD = 2;
			TeamChangeCD = 0;
		}
	}
}
