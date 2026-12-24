namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	internal class IRenderGraphResource
	{
		public bool imported;

		public bool shared;

		public bool sharedExplicitRelease;

		public bool requestFallBack;

		public uint writeCount;

		public int cachedHash;

		public int transientPassIndex;

		public int sharedResourceLastFrameUsed;

		protected IRenderGraphResourcePool m_Pool;

		public virtual void Reset(IRenderGraphResourcePool pool)
		{
			if (WrappersManagerImpl.IsPatched(292))
			{
				WrappersManagerImpl.GetPatch(292).__Gen_Wrap_7(this, pool);
				return;
			}
			imported = false;
			shared = false;
			sharedExplicitRelease = false;
			cachedHash = -1;
			transientPassIndex = -1;
			sharedResourceLastFrameUsed = -1;
			requestFallBack = false;
			writeCount = 0u;
			m_Pool = pool;
		}

		public virtual string GetName()
		{
			if (WrappersManagerImpl.IsPatched(154))
			{
				return WrappersManagerImpl.GetPatch(154).__Gen_Wrap_70(this);
			}
			return "";
		}

		public virtual bool IsCreated()
		{
			if (WrappersManagerImpl.IsPatched(166))
			{
				return WrappersManagerImpl.GetPatch(166).__Gen_Wrap_17(this);
			}
			return false;
		}

		public virtual void IncrementWriteCount()
		{
			if (WrappersManagerImpl.IsPatched(360))
			{
				WrappersManagerImpl.GetPatch(360).__Gen_Wrap_12(this);
			}
			else
			{
				writeCount++;
			}
		}

		public virtual bool NeedsFallBack()
		{
			if (WrappersManagerImpl.IsPatched(366))
			{
				return WrappersManagerImpl.GetPatch(366).__Gen_Wrap_17(this);
			}
			if (requestFallBack)
			{
				return writeCount == 0;
			}
			return false;
		}

		public virtual void CreatePooledGraphicsResource()
		{
			if (WrappersManagerImpl.IsPatched(176))
			{
				WrappersManagerImpl.GetPatch(176).__Gen_Wrap_12(this);
			}
		}

		public virtual void CreateGraphicsResource(string name = "")
		{
			if (WrappersManagerImpl.IsPatched(167))
			{
				WrappersManagerImpl.GetPatch(167).__Gen_Wrap_7(this, name);
			}
		}

		public virtual void ReleasePooledGraphicsResource(int frameIndex)
		{
			if (WrappersManagerImpl.IsPatched(209))
			{
				WrappersManagerImpl.GetPatch(209).__Gen_Wrap_53(this, frameIndex);
			}
		}

		public virtual void ReleaseGraphicsResource()
		{
			if (WrappersManagerImpl.IsPatched(168))
			{
				WrappersManagerImpl.GetPatch(168).__Gen_Wrap_12(this);
			}
		}

		public virtual void LogCreation(RenderGraphLogger logger)
		{
			if (WrappersManagerImpl.IsPatched(177))
			{
				WrappersManagerImpl.GetPatch(177).__Gen_Wrap_7(this, logger);
			}
		}

		public virtual void LogRelease(RenderGraphLogger logger)
		{
			if (WrappersManagerImpl.IsPatched(208))
			{
				WrappersManagerImpl.GetPatch(208).__Gen_Wrap_7(this, logger);
			}
		}

		public virtual int GetSortIndex()
		{
			if (WrappersManagerImpl.IsPatched(425))
			{
				return WrappersManagerImpl.GetPatch(425).__Gen_Wrap_18(this);
			}
			return 0;
		}
	}
}
