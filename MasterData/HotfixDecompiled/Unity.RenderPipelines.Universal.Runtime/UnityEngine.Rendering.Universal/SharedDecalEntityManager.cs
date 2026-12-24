namespace UnityEngine.Rendering.Universal
{
	internal class SharedDecalEntityManager : IDisposable
	{
		private DecalEntityManager m_DecalEntityManager;

		private int m_ReferenceCounter;

		public DecalEntityManager Get()
		{
			if (WrappersManagerImpl.IsPatched(2101))
			{
				return WrappersManagerImpl.GetPatch(2101).__Gen_Wrap_685(this);
			}
			if (m_DecalEntityManager == null)
			{
				m_DecalEntityManager = new DecalEntityManager();
				DecalProjector[] array = Object.FindObjectsOfType<DecalProjector>();
				foreach (DecalProjector decalProjector in array)
				{
					if (decalProjector.isActiveAndEnabled && !m_DecalEntityManager.IsValid(decalProjector.decalEntity))
					{
						decalProjector.decalEntity = m_DecalEntityManager.CreateDecalEntity(decalProjector);
					}
				}
				DecalProjector.onDecalAdd += OnDecalAdd;
				DecalProjector.onDecalRemove += OnDecalRemove;
				DecalProjector.onDecalPropertyChange += OnDecalPropertyChange;
				DecalProjector.onDecalMaterialChange += OnDecalMaterialChange;
				DecalProjector.onAllDecalPropertyChange += OnAllDecalPropertyChange;
			}
			m_ReferenceCounter++;
			return m_DecalEntityManager;
		}

		public void Release(DecalEntityManager decalEntityManager)
		{
			if (WrappersManagerImpl.IsPatched(2114))
			{
				WrappersManagerImpl.GetPatch(2114).__Gen_Wrap_38(this, decalEntityManager);
			}
			else if (m_ReferenceCounter != 0)
			{
				m_ReferenceCounter--;
				if (m_ReferenceCounter == 0)
				{
					Dispose();
				}
			}
		}

		public void Dispose()
		{
			if (WrappersManagerImpl.IsPatched(2115))
			{
				WrappersManagerImpl.GetPatch(2115).__Gen_Wrap_1(this);
				return;
			}
			m_DecalEntityManager.Dispose();
			m_DecalEntityManager = null;
			m_ReferenceCounter = 0;
			DecalProjector.onDecalAdd -= OnDecalAdd;
			DecalProjector.onDecalRemove -= OnDecalRemove;
			DecalProjector.onDecalPropertyChange -= OnDecalPropertyChange;
			DecalProjector.onDecalMaterialChange -= OnDecalMaterialChange;
			DecalProjector.onAllDecalPropertyChange -= OnAllDecalPropertyChange;
		}

		private void OnDecalAdd(DecalProjector decalProjector)
		{
			if (WrappersManagerImpl.IsPatched(2104))
			{
				WrappersManagerImpl.GetPatch(2104).__Gen_Wrap_38(this, decalProjector);
			}
			else if (!m_DecalEntityManager.IsValid(decalProjector.decalEntity))
			{
				decalProjector.decalEntity = m_DecalEntityManager.CreateDecalEntity(decalProjector);
			}
		}

		private void OnDecalRemove(DecalProjector decalProjector)
		{
			if (WrappersManagerImpl.IsPatched(2106))
			{
				WrappersManagerImpl.GetPatch(2106).__Gen_Wrap_38(this, decalProjector);
			}
			else
			{
				m_DecalEntityManager.DestroyDecalEntity(decalProjector.decalEntity);
			}
		}

		private void OnDecalPropertyChange(DecalProjector decalProjector)
		{
			if (WrappersManagerImpl.IsPatched(2108))
			{
				WrappersManagerImpl.GetPatch(2108).__Gen_Wrap_38(this, decalProjector);
			}
			else if (m_DecalEntityManager.IsValid(decalProjector.decalEntity))
			{
				m_DecalEntityManager.UpdateDecalEntityData(decalProjector.decalEntity, decalProjector);
			}
		}

		private void OnAllDecalPropertyChange()
		{
			if (WrappersManagerImpl.IsPatched(2112))
			{
				WrappersManagerImpl.GetPatch(2112).__Gen_Wrap_1(this);
			}
			else
			{
				m_DecalEntityManager.UpdateAllDecalEntitiesData();
			}
		}

		private void OnDecalMaterialChange(DecalProjector decalProjector)
		{
			if (WrappersManagerImpl.IsPatched(2110))
			{
				WrappersManagerImpl.GetPatch(2110).__Gen_Wrap_38(this, decalProjector);
				return;
			}
			OnDecalRemove(decalProjector);
			OnDecalAdd(decalProjector);
		}
	}
}
