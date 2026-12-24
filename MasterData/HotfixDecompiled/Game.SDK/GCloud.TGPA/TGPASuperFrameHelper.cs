namespace GCloud.TGPA
{
	public class TGPASuperFrameHelper
	{
		private delegate void SuperFrameCallbackDelegate(string json);

		[MonoPInvokeCallback(typeof(SuperFrameCallbackDelegate))]
		public static void _OnSuperFrameCallback(string json)
		{
			TGPAGameComponent.Instance.notifySuperFrameInfo(json);
		}

		public static void RegisterSuperFrameCallback(ITGPASuperFrameCallback callback)
		{
			TGPAGameComponent.Instance.SetSuperFrameCallback(callback);
			TGPA_VA_RegisterCallbackDelegate(_OnSuperFrameCallback);
		}

		public static int IsSupported(VendorAbilityType abilityType)
		{
			return TGPA_VA_IsSupported((int)abilityType);
		}

		public static int GetAbilityState(VendorAbilityType abilityType)
		{
			return TGPA_VA_GetAbilityState((int)abilityType);
		}

		public static int SetAbilityState(VendorAbilityType abilityType, int state)
		{
			return TGPA_VA_SetAbilityState((int)abilityType, state);
		}

		public static void SetRenderFPS(VendorAbilityType abilityType, int fps)
		{
			TGPA_VA_SetRenderFPS((int)abilityType, fps);
		}

		[DllImport("tgpa", ExactSpelling = true)]
		private static extern void TGPA_VA_RegisterCallback();

		[DllImport("tgpa", ExactSpelling = true)]
		private static extern void TGPA_VA_RegisterCallbackDelegate(SuperFrameCallbackDelegate callback);

		[DllImport("tgpa", ExactSpelling = true)]
		private static extern int TGPA_VA_IsSupported(int abilityType);

		[DllImport("tgpa", ExactSpelling = true)]
		private static extern int TGPA_VA_GetAbilityState(int abilityType);

		[DllImport("tgpa", ExactSpelling = true)]
		private static extern int TGPA_VA_SetAbilityState(int abilityType, int state);

		[DllImport("tgpa", ExactSpelling = true)]
		private static extern void TGPA_VA_SetRenderFPS(int abilityType, int fps);
	}
}
