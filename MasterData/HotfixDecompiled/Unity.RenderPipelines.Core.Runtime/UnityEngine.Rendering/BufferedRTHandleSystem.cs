namespace UnityEngine.Rendering
{
	public class BufferedRTHandleSystem : IDisposable
	{
		private Dictionary<int, RTHandle[]> m_RTHandles = new Dictionary<int, RTHandle[]>();

		private RTHandleSystem m_RTHandleSystem = new RTHandleSystem();

		private bool m_DisposedValue;

		public int maxWidth
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1248))
				{
					return WrappersManagerImpl.GetPatch(1248).__Gen_Wrap_18(this);
				}
				return m_RTHandleSystem.GetMaxWidth();
			}
		}

		public int maxHeight
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1249))
				{
					return WrappersManagerImpl.GetPatch(1249).__Gen_Wrap_18(this);
				}
				return m_RTHandleSystem.GetMaxHeight();
			}
		}

		public RTHandleProperties rtHandleProperties
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1250))
				{
					return WrappersManagerImpl.GetPatch(1250).__Gen_Wrap_83(this);
				}
				return m_RTHandleSystem.rtHandleProperties;
			}
		}

		public RTHandle GetFrameRT(int bufferId, int frameIndex)
		{
			if (WrappersManagerImpl.IsPatched(1251))
			{
				return WrappersManagerImpl.GetPatch(1251).__Gen_Wrap_403(this, bufferId, frameIndex);
			}
			if (!m_RTHandles.ContainsKey(bufferId))
			{
				return null;
			}
			return m_RTHandles[bufferId][frameIndex];
		}

		public void AllocBuffer(int bufferId, Func<RTHandleSystem, int, RTHandle> allocator, int bufferCount)
		{
			if (WrappersManagerImpl.IsPatched(1252))
			{
				WrappersManagerImpl.GetPatch(1252).__Gen_Wrap_405(this, bufferId, allocator, bufferCount);
				return;
			}
			RTHandle[] array = new RTHandle[bufferCount];
			m_RTHandles.Add(bufferId, array);
			array[0] = allocator(m_RTHandleSystem, 0);
			int i = 1;
			for (int num = array.Length; i < num; i++)
			{
				array[i] = allocator(m_RTHandleSystem, i);
				m_RTHandleSystem.SwitchResizeMode(array[i], RTHandleSystem.ResizeMode.OnDemand);
			}
		}

		public void ReleaseBuffer(int bufferId)
		{
			if (WrappersManagerImpl.IsPatched(1256))
			{
				WrappersManagerImpl.GetPatch(1256).__Gen_Wrap_53(this, bufferId);
				return;
			}
			if (m_RTHandles.TryGetValue(bufferId, out var value))
			{
				RTHandle[] array = value;
				foreach (RTHandle rth in array)
				{
					m_RTHandleSystem.Release(rth);
				}
			}
			m_RTHandles.Remove(bufferId);
		}

		public void SwapAndSetReferenceSize(int width, int height)
		{
			if (WrappersManagerImpl.IsPatched(1257))
			{
				WrappersManagerImpl.GetPatch(1257).__Gen_Wrap_77(this, width, height);
				return;
			}
			Swap();
			m_RTHandleSystem.SetReferenceSize(width, height);
		}

		public void ResetReferenceSize(int width, int height)
		{
			if (WrappersManagerImpl.IsPatched(1264))
			{
				WrappersManagerImpl.GetPatch(1264).__Gen_Wrap_77(this, width, height);
			}
			else
			{
				m_RTHandleSystem.ResetReferenceSize(width, height);
			}
		}

		public int GetNumFramesAllocated(int bufferId)
		{
			if (WrappersManagerImpl.IsPatched(1266))
			{
				return WrappersManagerImpl.GetPatch(1266).__Gen_Wrap_24(this, bufferId);
			}
			if (!m_RTHandles.ContainsKey(bufferId))
			{
				return 0;
			}
			return m_RTHandles[bufferId].Length;
		}

		public Vector2 CalculateRatioAgainstMaxSize(int width, int height)
		{
			if (WrappersManagerImpl.IsPatched(1267))
			{
				return WrappersManagerImpl.GetPatch(1267).__Gen_Wrap_408(this, width, height);
			}
			return m_RTHandleSystem.CalculateRatioAgainstMaxSize(new Vector2Int(width, height));
		}

		private void Swap()
		{
			if (WrappersManagerImpl.IsPatched(1258))
			{
				WrappersManagerImpl.GetPatch(1258).__Gen_Wrap_12(this);
				return;
			}
			foreach (KeyValuePair<int, RTHandle[]> rTHandle2 in m_RTHandles)
			{
				if (rTHandle2.Value.Length > 1)
				{
					RTHandle rTHandle = rTHandle2.Value[rTHandle2.Value.Length - 1];
					int i = 0;
					for (int num = rTHandle2.Value.Length - 1; i < num; i++)
					{
						rTHandle2.Value[i + 1] = rTHandle2.Value[i];
					}
					rTHandle2.Value[0] = rTHandle;
					m_RTHandleSystem.SwitchResizeMode(rTHandle2.Value[0], RTHandleSystem.ResizeMode.Auto);
					m_RTHandleSystem.SwitchResizeMode(rTHandle2.Value[1], RTHandleSystem.ResizeMode.OnDemand);
				}
				else
				{
					m_RTHandleSystem.SwitchResizeMode(rTHandle2.Value[0], RTHandleSystem.ResizeMode.Auto);
				}
			}
		}

		[IDTag(0)]
		private void Dispose(bool disposing)
		{
			if (WrappersManagerImpl.IsPatched(1268))
			{
				WrappersManagerImpl.GetPatch(1268).__Gen_Wrap_101(this, disposing);
			}
			else if (!m_DisposedValue)
			{
				if (disposing)
				{
					ReleaseAll();
					m_RTHandleSystem.Dispose();
					m_RTHandleSystem = null;
				}
				m_DisposedValue = true;
			}
		}

		[IDTag(1)]
		public void Dispose()
		{
			if (WrappersManagerImpl.IsPatched(1272))
			{
				WrappersManagerImpl.GetPatch(1272).__Gen_Wrap_12(this);
			}
			else
			{
				Dispose(disposing: true);
			}
		}

		public void ReleaseAll()
		{
			if (WrappersManagerImpl.IsPatched(1269))
			{
				WrappersManagerImpl.GetPatch(1269).__Gen_Wrap_12(this);
				return;
			}
			foreach (KeyValuePair<int, RTHandle[]> rTHandle in m_RTHandles)
			{
				int i = 0;
				for (int num = rTHandle.Value.Length; i < num; i++)
				{
					m_RTHandleSystem.Release(rTHandle.Value[i]);
				}
			}
			m_RTHandles.Clear();
		}
	}
}
