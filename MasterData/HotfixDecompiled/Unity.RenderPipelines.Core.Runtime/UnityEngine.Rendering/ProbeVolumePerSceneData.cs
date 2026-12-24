namespace UnityEngine.Rendering
{
	[AddComponentMenu("")]
	[ExecuteAlways]
	public class ProbeVolumePerSceneData : MonoBehaviour, ISerializationCallbackReceiver
	{
		[Serializable]
		internal struct PerScenarioData
		{
			public int sceneHash;

			public TextAsset cellDataAsset;

			public TextAsset cellOptionalDataAsset;
		}

		[Serializable]
		private struct SerializablePerScenarioDataItem
		{
			public string scenario;

			public PerScenarioData data;
		}

		[SerializeField]
		internal ProbeVolumeAsset asset;

		[SerializeField]
		internal TextAsset cellSharedDataAsset;

		[SerializeField]
		internal TextAsset cellSupportDataAsset;

		[SerializeField]
		private List<SerializablePerScenarioDataItem> serializedScenarios = new List<SerializablePerScenarioDataItem>();

		internal Dictionary<string, PerScenarioData> scenarios = new Dictionary<string, PerScenarioData>();

		private bool assetLoaded;

		private string activeScenario;

		private string otherScenario;

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
			if (WrappersManagerImpl.IsPatched(1149))
			{
				WrappersManagerImpl.GetPatch(1149).__Gen_Wrap_12(this);
				return;
			}
			scenarios.Clear();
			foreach (SerializablePerScenarioDataItem serializedScenario in serializedScenarios)
			{
				scenarios.Add(serializedScenario.scenario, serializedScenario.data);
			}
		}

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
			if (WrappersManagerImpl.IsPatched(1150))
			{
				WrappersManagerImpl.GetPatch(1150).__Gen_Wrap_12(this);
				return;
			}
			serializedScenarios.Clear();
			foreach (KeyValuePair<string, PerScenarioData> scenario in scenarios)
			{
				serializedScenarios.Add(new SerializablePerScenarioDataItem
				{
					scenario = scenario.Key,
					data = scenario.Value
				});
			}
		}

		internal void Clear()
		{
			if (WrappersManagerImpl.IsPatched(1151))
			{
				WrappersManagerImpl.GetPatch(1151).__Gen_Wrap_12(this);
				return;
			}
			QueueAssetRemoval();
			scenarios.Clear();
		}

		internal void RemoveScenario(string scenario)
		{
			if (WrappersManagerImpl.IsPatched(1152))
			{
				WrappersManagerImpl.GetPatch(1152).__Gen_Wrap_7(this, scenario);
			}
			else
			{
				scenarios.Remove(scenario);
			}
		}

		internal void RenameScenario(string scenario, string newName)
		{
			PerScenarioData value;
			if (WrappersManagerImpl.IsPatched(1153))
			{
				WrappersManagerImpl.GetPatch(1153).__Gen_Wrap_21(this, scenario, newName);
			}
			else if (scenarios.TryGetValue(scenario, out value))
			{
				scenarios.Remove(scenario);
				scenarios.Add(newName, value);
			}
		}

		internal bool ResolveCells()
		{
			if (WrappersManagerImpl.IsPatched(1154))
			{
				return WrappersManagerImpl.GetPatch(1154).__Gen_Wrap_17(this);
			}
			if (ResolveSharedCellData())
			{
				return ResolvePerScenarioCellData();
			}
			return false;
		}

		internal bool ResolveSharedCellData()
		{
			if (WrappersManagerImpl.IsPatched(1037))
			{
				return WrappersManagerImpl.GetPatch(1037).__Gen_Wrap_17(this);
			}
			if (asset != null)
			{
				return asset.ResolveSharedCellData(cellSharedDataAsset, cellSupportDataAsset);
			}
			return false;
		}

		private bool ResolvePerScenarioCellData()
		{
			if (WrappersManagerImpl.IsPatched(992))
			{
				return WrappersManagerImpl.GetPatch(992).__Gen_Wrap_17(this);
			}
			int num = 0;
			int num2 = ((otherScenario == null) ? 1 : 2);
			if (activeScenario != null && scenarios.TryGetValue(activeScenario, out var value) && asset.ResolvePerScenarioCellData(value.cellDataAsset, value.cellOptionalDataAsset, 0))
			{
				num++;
			}
			if (otherScenario != null && scenarios.TryGetValue(otherScenario, out var value2) && asset.ResolvePerScenarioCellData(value2.cellDataAsset, value2.cellOptionalDataAsset, num))
			{
				num++;
			}
			for (int i = 0; i < asset.cells.Length; i++)
			{
				asset.cells[i].hasTwoScenarios = num == 2;
			}
			return num == num2;
		}

		internal void QueueAssetLoading()
		{
			if (WrappersManagerImpl.IsPatched(990))
			{
				WrappersManagerImpl.GetPatch(990).__Gen_Wrap_12(this);
			}
			else if (!(asset == null) && !asset.IsInvalid() && ResolvePerScenarioCellData())
			{
				ProbeReferenceVolume.instance.AddPendingAssetLoading(asset);
				assetLoaded = true;
			}
		}

		internal void QueueAssetRemoval()
		{
			if (WrappersManagerImpl.IsPatched(1009))
			{
				WrappersManagerImpl.GetPatch(1009).__Gen_Wrap_12(this);
				return;
			}
			if (asset != null)
			{
				ProbeReferenceVolume.instance.AddPendingAssetRemoval(asset);
			}
			assetLoaded = false;
		}

		private void OnEnable()
		{
			if (WrappersManagerImpl.IsPatched(1155))
			{
				WrappersManagerImpl.GetPatch(1155).__Gen_Wrap_12(this);
				return;
			}
			ProbeReferenceVolume.instance.RegisterPerSceneData(this);
			if (ProbeReferenceVolume.instance.sceneData != null)
			{
				Initialize();
			}
		}

		private void OnDisable()
		{
			if (WrappersManagerImpl.IsPatched(1156))
			{
				WrappersManagerImpl.GetPatch(1156).__Gen_Wrap_12(this);
				return;
			}
			QueueAssetRemoval();
			activeScenario = (otherScenario = null);
			ProbeReferenceVolume.instance.UnregisterPerSceneData(this);
		}

		internal void Initialize()
		{
			if (WrappersManagerImpl.IsPatched(1036))
			{
				WrappersManagerImpl.GetPatch(1036).__Gen_Wrap_12(this);
				return;
			}
			ResolveSharedCellData();
			QueueAssetRemoval();
			activeScenario = ProbeReferenceVolume.instance.sceneData.lightingScenario;
			otherScenario = ProbeReferenceVolume.instance.sceneData.otherScenario;
			QueueAssetLoading();
		}

		internal void UpdateActiveScenario(string activeScenario, string otherScenario)
		{
			if (WrappersManagerImpl.IsPatched(989))
			{
				WrappersManagerImpl.GetPatch(989).__Gen_Wrap_21(this, activeScenario, otherScenario);
			}
			else if (!(asset == null))
			{
				this.activeScenario = activeScenario;
				this.otherScenario = otherScenario;
				if (!assetLoaded)
				{
					QueueAssetLoading();
				}
				else if (!ResolvePerScenarioCellData())
				{
					QueueAssetRemoval();
				}
			}
		}
	}
}
