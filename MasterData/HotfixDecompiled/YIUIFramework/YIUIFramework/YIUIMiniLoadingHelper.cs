namespace YIUIFramework
{
	public abstract class YIUIMiniLoadingHelper
	{
		public sealed class YIUIMiniLoadingTimeoutHandler : IRefPool
		{
			private int m_LastCountDownGuid;

			private int m_Code;

			public void StartTimer(int code, float timeout)
			{
				if (WrappersManagerImpl.IsPatched(2631))
				{
					WrappersManagerImpl.GetPatch(2631).__Gen_Wrap_210(this, code, timeout);
					return;
				}
				m_Code = code;
				Singleton<CountDownMgr>.Inst?.Add(ref m_LastCountDownGuid, timeout, OnCountDown);
			}

			private void OnCountDown(double residuetime, double elapsetime, double totaltime)
			{
				if (WrappersManagerImpl.IsPatched(2632))
				{
					WrappersManagerImpl.GetPatch(2632).__Gen_Wrap_372(this, residuetime, elapsetime, totaltime);
				}
				else if (residuetime <= 0.0)
				{
					m_LastCountDownGuid = 0;
					Instance.Hide(m_Code);
					RefPool.Put(this);
				}
			}

			public void Recycle()
			{
				if (WrappersManagerImpl.IsPatched(2637))
				{
					WrappersManagerImpl.GetPatch(2637).__Gen_Wrap_11(this);
				}
			}
		}

		public static YIUIMiniLoadingHelper Instance;

		private HashSet<int> m_AllForeverBlockCode = new HashSet<int>();

		protected abstract void ShowMiniLoading();

		protected abstract void HideMiniLoading();

		[IDTag(0)]
		protected virtual void ShowMiniLoadingWitParam(bool showMask, string content)
		{
			if (WrappersManagerImpl.IsPatched(2627))
			{
				WrappersManagerImpl.GetPatch(2627).__Gen_Wrap_526(this, showMask, content);
			}
			else
			{
				ShowMiniLoading();
			}
		}

		[IDTag(1)]
		protected virtual void ShowMiniLoadingWitParam(bool showMask, string content, bool showLoad)
		{
			if (WrappersManagerImpl.IsPatched(2628))
			{
				WrappersManagerImpl.GetPatch(2628).__Gen_Wrap_527(this, showMask, content, showLoad);
			}
			else
			{
				ShowMiniLoadingWitParam(showMask, content);
			}
		}

		[IDTag(1)]
		public int Show(float timeout = 5f)
		{
			if (WrappersManagerImpl.IsPatched(2629))
			{
				return WrappersManagerImpl.GetPatch(2629).__Gen_Wrap_493(this, timeout);
			}
			int guid = IDHelper.GetGuid();
			return Show(guid, timeout);
		}

		[IDTag(0)]
		public int Show(int code, float timeout = 5f)
		{
			if (WrappersManagerImpl.IsPatched(2630))
			{
				return WrappersManagerImpl.GetPatch(2630).__Gen_Wrap_528(this, code, timeout);
			}
			m_AllForeverBlockCode.Add(code);
			if (timeout > 0f)
			{
				RefPool.Get<YIUIMiniLoadingTimeoutHandler>().StartTimer(code, timeout);
			}
			ShowMiniLoading();
			return code;
		}

		[IDTag(3)]
		public int Show(bool showMask, string content = "", float timeout = 0f)
		{
			if (WrappersManagerImpl.IsPatched(2634))
			{
				return WrappersManagerImpl.GetPatch(2634).__Gen_Wrap_530(this, showMask, content, timeout);
			}
			int guid = IDHelper.GetGuid();
			return Show(guid, showMask, content, timeout);
		}

		[IDTag(2)]
		public int Show(int code, bool showMask, string content = "", float timeout = 0f)
		{
			if (WrappersManagerImpl.IsPatched(2635))
			{
				return WrappersManagerImpl.GetPatch(2635).__Gen_Wrap_529(this, code, showMask, content, timeout);
			}
			m_AllForeverBlockCode.Add(code);
			if (timeout > 0f)
			{
				RefPool.Get<YIUIMiniLoadingTimeoutHandler>().StartTimer(code, timeout);
			}
			ShowMiniLoadingWitParam(showMask, content);
			return code;
		}

		[IDTag(4)]
		public int Show(int code, bool showMask, string content, bool showLoad, float timeout = 0f)
		{
			if (WrappersManagerImpl.IsPatched(2636))
			{
				return WrappersManagerImpl.GetPatch(2636).__Gen_Wrap_531(this, code, showMask, content, showLoad, timeout);
			}
			m_AllForeverBlockCode.Add(code);
			if (timeout > 0f)
			{
				RefPool.Get<YIUIMiniLoadingTimeoutHandler>().StartTimer(code, timeout);
			}
			ShowMiniLoadingWitParam(showMask, content, showLoad);
			return code;
		}

		public void Hide(int code)
		{
			if (WrappersManagerImpl.IsPatched(2633))
			{
				WrappersManagerImpl.GetPatch(2633).__Gen_Wrap_18(this, code);
			}
			else if (m_AllForeverBlockCode.Contains(code))
			{
				m_AllForeverBlockCode.Remove(code);
				if (m_AllForeverBlockCode.Count < 1)
				{
					HideMiniLoading();
				}
			}
		}
	}
}
