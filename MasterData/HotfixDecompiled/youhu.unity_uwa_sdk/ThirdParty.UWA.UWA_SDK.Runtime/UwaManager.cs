namespace ThirdParty.UWA.UWA_SDK.Runtime
{
	public class UwaManager
	{
		private static string UWA_OPEN_KEY = "UWA_OPEN_KEY";

		private static string UWADefaultConfig = "{\"overview.mode\": 0,\"overview.engine_cpu_stack\": True,\"overview.lua_cpu_stack\": False,\"overview.lua_mem_stack\": False,\"overview.time_line\": True,\"overview.stack_detail\": 1,\"overview.unity_api\": True,\"overview.lua\": False,\"overview.lua_dump_step\":-1,\"overview.resources\": True,\"overview.unity_loading\": True,\"mono.mono_dump_step\": 0,\"resources.unity_loading\": True,\"lua.lua_dump_step\": 0,\"lua.lua_cpu_stack\": True,\"lua.lua_mem_stack\": True,\"gpu.texture_analysis\": True,\"gpu.mesh_analysis\": True,\"screen.enable\": True,\"screen.interval\": 300}";

		public static void StartUWA()
		{
			PlayerPrefs.SetInt(UWA_OPEN_KEY, 1);
		}

		public static void AutoStartupUWA()
		{
			PlayerPrefs.GetInt(UWA_OPEN_KEY, 0);
			_ = 1;
		}

		public static bool GetUwaTestEnabled()
		{
			return PlayerPrefs.GetInt(UWA_OPEN_KEY, 0) == 1;
		}

		public static void SetUwaTestEnabled(bool enable)
		{
			if (enable)
			{
				StartUWA();
			}
			else
			{
				PlayerPrefs.SetInt(UWA_OPEN_KEY, 0);
			}
		}

		public static void HookSample()
		{
			VProfiler.HookBeginSample = PushSample;
			VProfiler.HookEndSample = PopSample;
		}

		private static void PushSample(string sampleName)
		{
		}

		private static void PopSample()
		{
		}
	}
}
