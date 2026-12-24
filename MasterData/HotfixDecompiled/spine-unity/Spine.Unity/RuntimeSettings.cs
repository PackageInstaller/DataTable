namespace Spine.Unity
{
	public class RuntimeSettings : ScriptableObject
	{
		public bool useThreadedMeshGeneration;

		public bool useThreadedAnimation;

		public const string ResourcePath = "SpineRuntimeSettings";

		private static RuntimeSettings singletonInstance;

		public static bool UseThreadedMeshGeneration
		{
			get
			{
				return Instance.useThreadedMeshGeneration;
			}
			set
			{
				Instance.useThreadedMeshGeneration = value;
			}
		}

		public static bool UseThreadedAnimation
		{
			get
			{
				return Instance.useThreadedAnimation;
			}
			set
			{
				Instance.useThreadedAnimation = value;
			}
		}

		public static RuntimeSettings Instance
		{
			get
			{
				if (singletonInstance == null)
				{
					singletonInstance = Resources.Load<RuntimeSettings>("SpineRuntimeSettings");
				}
				if (singletonInstance == null)
				{
					singletonInstance = ScriptableObject.CreateInstance<RuntimeSettings>();
				}
				return singletonInstance;
			}
		}
	}
}
