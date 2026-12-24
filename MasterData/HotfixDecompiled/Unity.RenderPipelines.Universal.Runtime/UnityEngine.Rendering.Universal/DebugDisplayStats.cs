namespace UnityEngine.Rendering.Universal
{
	internal class DebugDisplayStats : IDebugDisplaySettingsData, IDebugDisplaySettingsQuery
	{
		[DisplayInfo(name = "Display Stats", order = int.MinValue)]
		private class StatsPanel : DebugDisplaySettingsPanel
		{
			public override DebugUI.Flags Flags
			{
				get
				{
					if (WrappersManagerImpl.IsPatched(1392))
					{
						return WrappersManagerImpl.GetPatch(1392).__Gen_Wrap_422(this);
					}
					return DebugUI.Flags.RuntimeOnly;
				}
			}

			public StatsPanel(DebugFrameTiming frameTiming)
			{
				List<DebugUI.Widget> list = new List<DebugUI.Widget>();
				frameTiming.RegisterDebugUI(list);
				foreach (DebugUI.Widget item in list)
				{
					AddWidget(item);
				}
			}

			public DebugUI.Flags <>iFixBaseProxy_get_Flags()
			{
				return base.Flags;
			}
		}

		private DebugFrameTiming m_DebugFrameTiming = new DebugFrameTiming();

		public bool AreAnySettingsActive
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1387))
				{
					return WrappersManagerImpl.GetPatch(1387).__Gen_Wrap_0(this);
				}
				return false;
			}
		}

		public bool IsPostProcessingAllowed
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1388))
				{
					return WrappersManagerImpl.GetPatch(1388).__Gen_Wrap_0(this);
				}
				return true;
			}
		}

		public bool IsLightingActive
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1389))
				{
					return WrappersManagerImpl.GetPatch(1389).__Gen_Wrap_0(this);
				}
				return true;
			}
		}

		public void UpdateFrameTiming()
		{
			if (WrappersManagerImpl.IsPatched(1386))
			{
				WrappersManagerImpl.GetPatch(1386).__Gen_Wrap_1(this);
			}
			else
			{
				m_DebugFrameTiming.UpdateFrameTiming();
			}
		}

		public bool TryGetScreenClearColor(ref Color _)
		{
			if (WrappersManagerImpl.IsPatched(1390))
			{
				return WrappersManagerImpl.GetPatch(1390).__Gen_Wrap_419(this, ref _);
			}
			return false;
		}

		public IDebugDisplaySettingsPanelDisposable CreatePanel()
		{
			if (WrappersManagerImpl.IsPatched(1391))
			{
				return WrappersManagerImpl.GetPatch(1391).__Gen_Wrap_420(this);
			}
			return new StatsPanel(m_DebugFrameTiming);
		}
	}
}
