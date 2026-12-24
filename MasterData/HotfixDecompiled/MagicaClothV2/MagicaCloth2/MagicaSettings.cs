namespace MagicaCloth2
{
	[HelpURL("https://magicasoft.jp/en/mc2_settings_component/")]
	[AddComponentMenu("MagicaCloth2/MagicaSettings")]
	public class MagicaSettings : ClothBehaviour
	{
		public enum RefreshMode
		{
			OnAwake,
			EveryFrame,
			OnStart,
			Manual
		}

		public RefreshMode refreshMode;

		public bool simulationEnabled = true;

		[Range(30f, 150f)]
		public int simulationFrequency = 90;

		[Range(1f, 5f)]
		public int maxSimulationCountPerFrame = 3;

		public MagicaManager.InitializationLocation initializationLocation;

		public TimeManager.UpdateLocation updateLocation;

		public bool monitorPlayerLoop;

		[Min(0f)]
		public int splitProxyMeshVertexCount = 300;

		public void Awake()
		{
			if (WrappersManagerImpl.IsPatched(7))
			{
				WrappersManagerImpl.GetPatch(7).__Gen_Wrap_1(this);
			}
			else if (refreshMode == RefreshMode.OnAwake)
			{
				Refresh();
			}
		}

		public void Start()
		{
			if (WrappersManagerImpl.IsPatched(9))
			{
				WrappersManagerImpl.GetPatch(9).__Gen_Wrap_1(this);
			}
			else if (refreshMode == RefreshMode.OnStart)
			{
				Refresh();
			}
		}

		public void Update()
		{
			if (WrappersManagerImpl.IsPatched(10))
			{
				WrappersManagerImpl.GetPatch(10).__Gen_Wrap_1(this);
			}
			else if (refreshMode == RefreshMode.EveryFrame)
			{
				Refresh();
			}
		}

		private void OnValidate()
		{
			if (WrappersManagerImpl.IsPatched(11))
			{
				WrappersManagerImpl.GetPatch(11).__Gen_Wrap_1(this);
			}
			else if (Application.isPlaying)
			{
				Refresh();
			}
		}

		public void Refresh()
		{
			if (WrappersManagerImpl.IsPatched(8))
			{
				WrappersManagerImpl.GetPatch(8).__Gen_Wrap_1(this);
			}
			else if (MagicaManager.IsPlaying())
			{
				simulationFrequency = Mathf.Clamp(simulationFrequency, 30, 150);
				maxSimulationCountPerFrame = Mathf.Clamp(maxSimulationCountPerFrame, 1, 5);
				MagicaManager.simulationEnabled = simulationEnabled;
				MagicaManager.SetSimulationFrequency(simulationFrequency);
				MagicaManager.SetMaxSimulationCountPerFrame(maxSimulationCountPerFrame);
				MagicaManager.SetInitializationLocation(initializationLocation);
				MagicaManager.SetUpdateLocation(updateLocation);
				MagicaManager.SetSplitProxyMeshVertexCount(splitProxyMeshVertexCount);
				if (monitorPlayerLoop)
				{
					MagicaManager.InitCustomGameLoop();
				}
			}
			else
			{
				Develop.LogError((object)"MagicaManager is not starting!");
			}
		}
	}
}
