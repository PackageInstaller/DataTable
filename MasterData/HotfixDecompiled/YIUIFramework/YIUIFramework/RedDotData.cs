namespace YIUIFramework
{
	public class RedDotData
	{
		private Action<int, int> m_OnChangedAction;

		private string m_PlayerTipsKey;

		private BoolPrefs m_PlayerTipsKeyBoolPrefs;

		public int Key
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2763))
				{
					return WrappersManagerImpl.GetPatch(2763).__Gen_Wrap_88(this);
				}
				return Config.Key;
			}
		}

		public RedDotConfigData Config { get; private set; }

		public HashSet<RedDotData> ParentList { get; private set; }

		public HashSet<RedDotData> ChildList { get; private set; }

		public bool Tips { get; private set; }

		public int RealCount { get; private set; }

		public bool Suppressed { get; private set; }

		public int Count
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2766))
				{
					return WrappersManagerImpl.GetPatch(2766).__Gen_Wrap_88(this);
				}
				if (!Tips || Suppressed)
				{
					return 0;
				}
				return RealCount;
			}
		}

		private RedDotData()
		{
		}

		public RedDotData(RedDotConfigData config)
		{
			Config = config;
			ParentList = new HashSet<RedDotData>();
			ChildList = new HashSet<RedDotData>();
			InitTips();
		}

		private void InitTips()
		{
			if (WrappersManagerImpl.IsPatched(2770))
			{
				WrappersManagerImpl.GetPatch(2770).__Gen_Wrap_11(this);
				return;
			}
			if (!Config.SwitchTips)
			{
				Tips = true;
				return;
			}
			m_PlayerTipsKey = $"PlayerRedDotTips_{Config.Key}";
			m_PlayerTipsKeyBoolPrefs = new BoolPrefs(m_PlayerTipsKey, null, Config.SwitchTips);
			Tips = m_PlayerTipsKeyBoolPrefs.Value;
		}

		public void DeletePlayerTipsPrefs()
		{
			if (WrappersManagerImpl.IsPatched(2773))
			{
				WrappersManagerImpl.GetPatch(2773).__Gen_Wrap_11(this);
			}
			else
			{
				m_PlayerTipsKeyBoolPrefs.Delete();
			}
		}

		public bool AddParent(RedDotData data)
		{
			if (WrappersManagerImpl.IsPatched(2774))
			{
				return WrappersManagerImpl.GetPatch(2774).__Gen_Wrap_226(this, data);
			}
			ParentList.Add(data);
			return data.AddChild(this);
		}

		private bool AddChild(RedDotData data)
		{
			if (WrappersManagerImpl.IsPatched(2776))
			{
				return WrappersManagerImpl.GetPatch(2776).__Gen_Wrap_226(this, data);
			}
			return ChildList.Add(data);
		}

		public bool TrySetCount(int count)
		{
			if (WrappersManagerImpl.IsPatched(2778))
			{
				return WrappersManagerImpl.GetPatch(2778).__Gen_Wrap_223(this, count);
			}
			if (ChildList.Count <= 0)
			{
				return SetCount(count);
			}
			UnityEngine.Debug.LogError($"{Config.Key} 配置 不是最后一级红点 请不要直接修改");
			return false;
		}

		private bool SetCount(int count)
		{
			if (WrappersManagerImpl.IsPatched(2779))
			{
				return WrappersManagerImpl.GetPatch(2779).__Gen_Wrap_223(this, count);
			}
			if (RealCount == count)
			{
				return false;
			}
			RealCount = count;
			NotifyChange();
			return true;
		}

		private void NotifyChange()
		{
			if (WrappersManagerImpl.IsPatched(2781))
			{
				WrappersManagerImpl.GetPatch(2781).__Gen_Wrap_11(this);
				return;
			}
			InvokeOnChanged();
			foreach (RedDotData parent in ParentList)
			{
				parent.ChildChanged();
			}
		}

		private void ChildChanged()
		{
			if (WrappersManagerImpl.IsPatched(2783))
			{
				WrappersManagerImpl.GetPatch(2783).__Gen_Wrap_11(this);
				return;
			}
			int num = 0;
			foreach (RedDotData child in ChildList)
			{
				num += child.Count;
			}
			SetCount(num);
		}

		public void SetSuppressed(bool suppressed)
		{
			if (WrappersManagerImpl.IsPatched(2784))
			{
				WrappersManagerImpl.GetPatch(2784).__Gen_Wrap_22(this, suppressed);
			}
			else if (Suppressed != suppressed)
			{
				Suppressed = suppressed;
				NotifyChange();
			}
		}

		public bool SetTips(bool tips)
		{
			if (WrappersManagerImpl.IsPatched(2786))
			{
				return WrappersManagerImpl.GetPatch(2786).__Gen_Wrap_239(this, tips);
			}
			if (!Config.SwitchTips)
			{
				UnityEngine.Debug.LogError($"{Config.Key} 配置 关闭了红点的开关提示 目前永久提示  禁止修改 ");
				return false;
			}
			if (Tips == tips)
			{
				return false;
			}
			Tips = tips;
			m_PlayerTipsKeyBoolPrefs.Value = tips;
			NotifyChange();
			return true;
		}

		public void AddOnChanged(Action<int, int> action)
		{
			if (WrappersManagerImpl.IsPatched(2787))
			{
				WrappersManagerImpl.GetPatch(2787).__Gen_Wrap_12(this, action);
				return;
			}
			m_OnChangedAction = (Action<int, int>)Delegate.Combine(m_OnChangedAction, action);
			InvokeOnChanged();
		}

		public void RemoveChanged(Action<int, int> action)
		{
			if (WrappersManagerImpl.IsPatched(2788))
			{
				WrappersManagerImpl.GetPatch(2788).__Gen_Wrap_12(this, action);
			}
			else
			{
				m_OnChangedAction = (Action<int, int>)Delegate.Remove(m_OnChangedAction, action);
			}
		}

		private void InvokeOnChanged()
		{
			if (WrappersManagerImpl.IsPatched(2782))
			{
				WrappersManagerImpl.GetPatch(2782).__Gen_Wrap_11(this);
				return;
			}
			try
			{
				m_OnChangedAction?.Invoke(Key, Count);
			}
			catch (Exception arg)
			{
				UnityEngine.Debug.LogError($"红点改变回调 try报错 请检查原因 {Key}  {arg}");
			}
		}
	}
}
