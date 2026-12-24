namespace UnityEngine
{
	[UsedByNativeCode]
	[NativeHeader("Runtime/GfxDevice/HDROutputSettings.h")]
	public class HDROutputSettings
	{
		private int m_DisplayIndex;

		public static HDROutputSettings[] displays = new HDROutputSettings[1]
		{
			new HDROutputSettings()
		};

		private static HDROutputSettings _mainDisplay = displays[0];

		public static HDROutputSettings main => _mainDisplay;

		public bool active => GetActive(m_DisplayIndex);

		public bool available => GetAvailable(m_DisplayIndex);

		public bool automaticHDRTonemapping
		{
			set
			{
				SetAutomaticHDRTonemapping(m_DisplayIndex, value);
			}
		}

		public ColorGamut displayColorGamut => GetDisplayColorGamut(m_DisplayIndex);

		public float paperWhiteNits => GetPaperWhiteNits(m_DisplayIndex);

		public int maxFullFrameToneMapLuminance => GetMaxFullFrameToneMapLuminance(m_DisplayIndex);

		public int maxToneMapLuminance => GetMaxToneMapLuminance(m_DisplayIndex);

		public int minToneMapLuminance => GetMinToneMapLuminance(m_DisplayIndex);

		[VisibleToOtherModules(new string[] { "UnityEngine.XRModule" })]
		internal HDROutputSettings()
		{
			m_DisplayIndex = 0;
		}

		public void RequestHDRModeChange(bool enabled)
		{
			RequestHDRModeChangeInternal(m_DisplayIndex, enabled);
		}

		[MethodImpl((MethodImplOptions)4096)]
		[FreeFunction("HDROutputSettingsBindings::GetActive", HasExplicitThis = false, ThrowsException = true)]
		private static extern bool GetActive(int displayIndex);

		[MethodImpl((MethodImplOptions)4096)]
		[FreeFunction("HDROutputSettingsBindings::GetAvailable", HasExplicitThis = false, ThrowsException = true)]
		private static extern bool GetAvailable(int displayIndex);

		[MethodImpl((MethodImplOptions)4096)]
		[FreeFunction("HDROutputSettingsBindings::SetAutomaticHDRTonemapping", HasExplicitThis = false, ThrowsException = true)]
		private static extern void SetAutomaticHDRTonemapping(int displayIndex, bool scripted);

		[MethodImpl((MethodImplOptions)4096)]
		[FreeFunction("HDROutputSettingsBindings::GetDisplayColorGamut", HasExplicitThis = false, ThrowsException = true)]
		private static extern ColorGamut GetDisplayColorGamut(int displayIndex);

		[MethodImpl((MethodImplOptions)4096)]
		[FreeFunction("HDROutputSettingsBindings::GetPaperWhiteNits", HasExplicitThis = false, ThrowsException = true)]
		private static extern float GetPaperWhiteNits(int displayIndex);

		[MethodImpl((MethodImplOptions)4096)]
		[FreeFunction("HDROutputSettingsBindings::GetMaxFullFrameToneMapLuminance", HasExplicitThis = false, ThrowsException = true)]
		private static extern int GetMaxFullFrameToneMapLuminance(int displayIndex);

		[MethodImpl((MethodImplOptions)4096)]
		[FreeFunction("HDROutputSettingsBindings::GetMaxToneMapLuminance", HasExplicitThis = false, ThrowsException = true)]
		private static extern int GetMaxToneMapLuminance(int displayIndex);

		[MethodImpl((MethodImplOptions)4096)]
		[FreeFunction("HDROutputSettingsBindings::GetMinToneMapLuminance", HasExplicitThis = false, ThrowsException = true)]
		private static extern int GetMinToneMapLuminance(int displayIndex);

		[MethodImpl((MethodImplOptions)4096)]
		[FreeFunction("HDROutputSettingsBindings::RequestHDRModeChange", HasExplicitThis = false, ThrowsException = true)]
		private static extern void RequestHDRModeChangeInternal(int displayIndex, bool enabled);
	}
}
