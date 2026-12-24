public class VolumetricLightManager
{
	public static VolumetricLightManager Instance;

	public static bool DebugForceDisableStaticFrameOptimize;

	private List<FrustumMeshVolumetricLightWithShadow> volumetricLight = new List<FrustumMeshVolumetricLightWithShadow>();

	private int m_DirtyVersion;

	public int DirtyVersion => m_DirtyVersion;

	static VolumetricLightManager()
	{
		if (Instance == null)
		{
			Instance = new VolumetricLightManager();
		}
	}

	public void SetDirty()
	{
		m_DirtyVersion = ExprUtility.Add((m_DirtyVersion), (1));
	}

	public void AddVolumetricLight(FrustumMeshVolumetricLightWithShadow item)
	{
		int num = 1;
		while (true)
		{
			switch (num)
			{
			default:
				if (volumetricLight.Contains(item))
				{
					return;
				}
				break;
			case 0:
				volumetricLight.Add(item);
				((VolumetricLightManager)(this)).SetDirty();
				return;
			}
			num = 0;
		}
	}

	public void RemoveVolumetricLight(FrustumMeshVolumetricLightWithShadow item)
	{
		int num = 0;
		while (true)
		{
			switch (num)
			{
			default:
				if (volumetricLight.Remove(item))
				{
					break;
				}
				return;
			case 1:
				((VolumetricLightManager)(this)).SetDirty();
				return;
			}
			num = 1;
		}
	}

	public int GetVolumetricLightCount()
	{
		return volumetricLight.Count;
	}

	internal void SyncBeforeCull(int cullingMask)
	{
		if (cullingMask == 0)
		{
			return;
		}
		switch (0)
		{
		default:
		{
			List<FrustumMeshVolumetricLightWithShadow>.Enumerator enumerator = volumetricLight.GetEnumerator();
			try
			{
				FrustumMeshVolumetricLightWithShadow current = default;
				while (true)
				{
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 3:
							if (((Behaviour)(current)).isActiveAndEnabled)
							{
								num = 2;
								continue;
							}
							break;
						case 1:
							((FrustumMeshVolumetricLightWithShadow)(current)).SyncBeforeCull();
							break;
						case 0:
							if (enumerator.MoveNext())
							{
								num = 4;
								continue;
							}
							return;
						case 2:
							if (cullingMask != -1)
							{
								num = 5;
								continue;
							}
							goto IL_0056;
						default:
							current = enumerator.Current;
							if (!(UnityEngine.Object)(current) == (UnityEngine.Object)(null))
							{
								num = 3;
								continue;
							}
							break;
						case 5:
							{
								if ((cullingMask & ExprUtility.ShiftLeft((1), (ExprUtility.And((((GameObject)(((UnityEngine.Component)(current)).gameObject)).layer), (ExprUtility.Add((-883016648), (883016679))))))) == 0)
								{
									break;
								}
								goto IL_0056;
							}
							IL_0056:
							num = 1;
							continue;
						}
						break;
					}
				}
			}
			finally
			{
				switch (0)
				{
				default:
					((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					break;
				}
			}
		}
		}
	}
}
