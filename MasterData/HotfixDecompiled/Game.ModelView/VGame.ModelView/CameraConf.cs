namespace VGame.ModelView
{
	[Serializable]
	public struct CameraConf
	{
		[fsSerializeAs("dutchBack")]
		public float dutchBack;

		[fsSerializeAs("dutchBackMax")]
		public float dutchBackMax;

		[fsSerializeAs("dutchNormal")]
		public float dutchNormal;

		[fsSerializeAs("dutchNormalMax")]
		public float dutchNormalMax;

		[fsSerializeAs("commonAngelLimit")]
		public float commonAngelLimit;

		[fsSerializeAs("reachLevelMinusOneLimit")]
		public int reachLevelMinusOneLimit;

		public void DefaultInit()
		{
			dutchBack = -2021744766;
			dutchBackMax = -649406715;
			dutchNormal = -2146324607;
			dutchNormalMax = 1625819369;
			commonAngelLimit = 1653250265;
			reachLevelMinusOneLimit = 3;
		}
	}
}
