namespace System.Diagnostics
{
	[InstallerType("System.Diagnostics.PerformanceCounterInstaller,System.Configuration.Install, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public sealed class PerformanceCounter : Component, ISupportInitialize
	{
		public long RawValue
		{
			get
			{
				ThrowStub.ThrowNotSupportedException();
				return default;
			}
		}

		public PerformanceCounter(string categoryName, string counterName)
		{
			ThrowStub.ThrowNotSupportedException();
		}
	}
}
