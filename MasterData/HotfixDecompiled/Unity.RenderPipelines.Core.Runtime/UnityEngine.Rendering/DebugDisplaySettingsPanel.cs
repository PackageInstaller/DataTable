namespace UnityEngine.Rendering
{
	public abstract class DebugDisplaySettingsPanel : IDebugDisplaySettingsPanelDisposable, IDebugDisplaySettingsPanel, IDisposable
	{
		private readonly List<DebugUI.Widget> m_Widgets = new List<DebugUI.Widget>();

		private readonly DisplayInfoAttribute m_DisplayInfo;

		public virtual string PanelName
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(548))
				{
					return WrappersManagerImpl.GetPatch(548).__Gen_Wrap_70(this);
				}
				return m_DisplayInfo?.name ?? string.Empty;
			}
		}

		public virtual int Order
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(549))
				{
					return WrappersManagerImpl.GetPatch(549).__Gen_Wrap_18(this);
				}
				return m_DisplayInfo?.order ?? 0;
			}
		}

		public DebugUI.Widget[] Widgets
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(550))
				{
					return WrappersManagerImpl.GetPatch(550).__Gen_Wrap_226(this);
				}
				return m_Widgets.ToArray();
			}
		}

		public virtual DebugUI.Flags Flags
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(551))
				{
					return WrappersManagerImpl.GetPatch(551).__Gen_Wrap_227(this);
				}
				return DebugUI.Flags.None;
			}
		}

		protected void AddWidget(DebugUI.Widget widget)
		{
			if (WrappersManagerImpl.IsPatched(552))
			{
				WrappersManagerImpl.GetPatch(552).__Gen_Wrap_7(this, widget);
				return;
			}
			if (widget == null)
			{
				throw new ArgumentNullException("widget");
			}
			m_Widgets.Add(widget);
		}

		protected void Clear()
		{
			if (WrappersManagerImpl.IsPatched(553))
			{
				WrappersManagerImpl.GetPatch(553).__Gen_Wrap_12(this);
			}
			else
			{
				m_Widgets.Clear();
			}
		}

		public void Dispose()
		{
			if (WrappersManagerImpl.IsPatched(554))
			{
				WrappersManagerImpl.GetPatch(554).__Gen_Wrap_12(this);
			}
			else
			{
				Clear();
			}
		}

		protected DebugDisplaySettingsPanel()
		{
			m_DisplayInfo = GetType().GetCustomAttribute<DisplayInfoAttribute>();
			if (m_DisplayInfo == null)
			{
				Debug.Log(string.Format("Type {0} should specify the attribute {1}", GetType(), "DisplayInfoAttribute"));
			}
		}
	}
}
