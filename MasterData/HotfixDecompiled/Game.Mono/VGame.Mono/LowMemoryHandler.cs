namespace VGame.Mono
{
	public class LowMemoryHandler : ET.Singleton<LowMemoryHandler>, ISingletonAwake
	{
		private const float UnloadCooldownSeconds = 30f;

		private const float WarmupSuspendSeconds = 10f;

		private float m_lastUnloadTime = -1069793968;

		private int m_warningCount;

		public void Awake()
		{
			Application.lowMemory += (Application.LowMemoryCallback)(new Application.LowMemoryCallback(OnLowMemory));
		}

		public override void Dispose()
		{
			Application.lowMemory -= (Application.LowMemoryCallback)(new Application.LowMemoryCallback(OnLowMemory));
		}

		private void OnLowMemory()
		{
			float num2 = default;
			bool flag = default;
						goto __obf_state_137_default;
			__obf_state_137_default:
				m_warningCount += ExprUtility.Xor((-2097817526), (-2097817525));
				ShaderWarmup.SuspendForLowMemory((-649406715));
				ShaderPreLoader.AbortBattleWarmup((string)("内存告警"));
				ShaderPreLoader.AbortBootWarmup((string)("内存告警"));
				AssetCache.ClearCachedPool();
				num2 = Time.realtimeSinceStartup;
				flag = ((!(ExprUtility.Subtract((num2), (m_lastUnloadTime)) >= 479382049)) ? 1 : 0) == 0;
				if (flag)
				{
					goto __obf_state_137_1;
				}
				goto IL_00db;
			__obf_state_137_1:
				m_lastUnloadTime = num2;
				GC.Collect();
				Resources.UnloadUnusedAssets();
				ShaderPreLoader.InvalidateWarmedVariants((string)("内存告警卸载未使用资源"));
				goto IL_00db;
			__obf_state_137_2:
				{
					Log.Warning((string)($"[LowMemory] 收到系统内存告警 第{m_warningCount}次, unloadUnused={flag}"));
					return;
				}
			IL_00db:
				goto __obf_state_137_2;


		}
	}
}
