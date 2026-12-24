namespace VGame.Base.Time
{
	public static class EngineTime
	{
		public const int FPS = 60;

		public static FP logicTimeScale = FP.One;

		public static FP editorTimeScale = FP.One;

		public static readonly FP fixedDeltaTime_Orignal = 0.016667f;

		public static FP timeScale
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(69))
				{
					return WrappersManagerImpl.GetPatch(69).__Gen_Wrap_36();
				}
				return logicTimeScale * editorTimeScale;
			}
		}

		public static FP fixedDeltaTime
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(70))
				{
					return WrappersManagerImpl.GetPatch(70).__Gen_Wrap_36();
				}
				return fixedDeltaTime_Orignal * timeScale;
			}
		}

		public static FP deltaTime
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(71))
				{
					return WrappersManagerImpl.GetPatch(71).__Gen_Wrap_36();
				}
				return ET.Game.deltaTime * timeScale;
			}
		}

		public static FP cameraFixedDeltaTime
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(72))
				{
					return WrappersManagerImpl.GetPatch(72).__Gen_Wrap_36();
				}
				return UnityEngine.Time.unscaledDeltaTime * timeScale;
			}
		}
	}
}
