using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Gameplay.Utility;
using Lens.Framework;
using UnityEngine;
using UnityEngine.Pool;

namespace Lens.Gameplay.Managers;

public static class RendererMaterialInstanceManager
{
	private enum EMaterialState : byte
	{
		ExternalOwnedShared,
		ManagedInstance
	}

	private sealed class Entry : IClass
	{
		public Renderer renderer;

		public string owner;

		public EMaterialState state;

		public int scanIndex = -1;

		public List<Material> materials;

		public uint objIndex { get; set; }

		public int version { get; set; }

		public void Init(Renderer renderer, string owner, EMaterialState state)
		{
			this.renderer = renderer;
			this.owner = owner;
			this.state = state;
			if (state == EMaterialState.ExternalOwnedShared)
			{
				ReleaseMaterialsList();
			}
			else
			{
				materials?.Clear();
			}
		}

		public void OnReset()
		{
			renderer = null;
			owner = null;
			state = EMaterialState.ExternalOwnedShared;
			scanIndex = -1;
			ReleaseMaterialsList();
		}

		private void ReleaseMaterialsList()
		{
			if (materials != null)
			{
				materials.Clear();
				CollectionPool<List<Material>, Material>.Release(materials);
				materials = null;
			}
		}
	}

	private const int ScanBatchCount = 100;

	private static readonly Dictionary<Renderer, Entry> s_entries;

	private static readonly List<Entry> s_scanEntries;

	private static readonly List<Material> s_sharedMaterials;

	private static int s_scanIndex;

	static RendererMaterialInstanceManager()
	{
		s_entries = new Dictionary<Renderer, Entry>();
		s_scanEntries = new List<Entry>();
		s_sharedMaterials = new List<Material>();
		if (Application.isPlaying)
		{
			AutoFree().Forget();
		}
	}

	public static void RegisterExternalOwned(Renderer renderer, string owner)
	{
		if (!renderer)
		{
			return;
		}
		if (s_entries.TryGetValue(renderer, out var value))
		{
			if (value.state == EMaterialState.ManagedInstance)
			{
				ReleaseDetachedManagedMaterials(renderer, value);
			}
			RemoveScanEntry(value);
			value.Init(renderer, owner, EMaterialState.ExternalOwnedShared);
		}
		else
		{
			value = CreateEntry(renderer, owner, EMaterialState.ExternalOwnedShared);
			AddEntry(renderer, value);
		}
	}

	public static void UnregisterExternalOwned(Renderer renderer)
	{
		if ((bool)renderer && s_entries.TryGetValue(renderer, out var value) && value.state == EMaterialState.ExternalOwnedShared)
		{
			RemoveEntry(renderer, destroyManaged: false);
		}
	}

	public static bool TryGetWritableMaterials(Renderer renderer, string owner, List<Material> outMaterials)
	{
		outMaterials.Clear();
		if (!renderer)
		{
			return false;
		}
		if (s_entries.TryGetValue(renderer, out var value))
		{
			value.owner = owner;
			if (value.state == EMaterialState.ExternalOwnedShared)
			{
				renderer.GetSharedMaterials(outMaterials);
				return outMaterials.Count > 0;
			}
			if (!IsManagedBindingValid(renderer, value))
			{
				RefreshManagedMaterials(renderer, value, outMaterials);
				return outMaterials.Count > 0;
			}
			AddManagedMaterials(value, outMaterials);
			return outMaterials.Count > 0;
		}
		renderer.GetMaterials(outMaterials);
		if (outMaterials.Count == 0)
		{
			return false;
		}
		value = CreateEntry(renderer, owner, EMaterialState.ManagedInstance);
		CopyMaterials(outMaterials, value);
		AddEntry(renderer, value);
		AddScanEntry(value);
		return true;
	}

	private static async UniTaskVoid AutoFree()
	{
		while (true)
		{
			await UniTask.Delay(1000);
			Scan();
		}
	}

	private static void Scan()
	{
		if (s_scanEntries.Count == 0)
		{
			return;
		}
		using (new ProfilerScopeName("RendererMaterialInstanceManager.Scan"))
		{
			int count = s_scanEntries.Count;
			int num = 0;
			while (num < 100 && num < count && s_scanEntries.Count > 0)
			{
				if (s_scanIndex >= s_scanEntries.Count)
				{
					s_scanIndex = 0;
				}
				if (!s_scanEntries.get_Item(s_scanIndex).renderer)
				{
					RemoveEntryAt(s_scanIndex, destroyManaged: true);
					num++;
				}
				else
				{
					s_scanIndex++;
					num++;
				}
			}
			if (s_scanIndex >= s_scanEntries.Count)
			{
				s_scanIndex = 0;
			}
		}
	}

	private static void RefreshManagedMaterials(Renderer renderer, Entry entry, List<Material> outMaterials)
	{
		ReleaseDetachedManagedMaterials(renderer, entry);
		outMaterials.Clear();
		renderer.GetMaterials(outMaterials);
		CopyMaterials(outMaterials, entry);
		entry.state = EMaterialState.ManagedInstance;
		AddScanEntry(entry);
	}

	private static bool IsManagedBindingValid(Renderer renderer, Entry entry)
	{
		if (entry.materials == null)
		{
			return false;
		}
		s_sharedMaterials.Clear();
		renderer.GetSharedMaterials(s_sharedMaterials);
		bool flag = s_sharedMaterials.Count == entry.materials.Count;
		if (flag)
		{
			for (int i = 0; i < s_sharedMaterials.Count; i++)
			{
				if ((object)s_sharedMaterials.get_Item(i) != entry.materials.get_Item(i))
				{
					flag = false;
					break;
				}
			}
		}
		s_sharedMaterials.Clear();
		return flag;
	}

	private static void ReleaseDetachedManagedMaterials(Renderer renderer, Entry entry)
	{
		if (entry.materials == null)
		{
			return;
		}
		s_sharedMaterials.Clear();
		renderer.GetSharedMaterials(s_sharedMaterials);
		for (int num = entry.materials.Count - 1; num >= 0; num--)
		{
			Material material = entry.materials.get_Item(num);
			if (!material || !ContainsReference(s_sharedMaterials, material))
			{
				DestroyMaterial(material);
				entry.materials.RemoveAt(num);
			}
		}
		s_sharedMaterials.Clear();
	}

	private static void ReleaseManagedMaterials(Entry entry)
	{
		if (entry.materials != null)
		{
			for (int num = entry.materials.Count - 1; num >= 0; num--)
			{
				DestroyMaterial(entry.materials.get_Item(num));
			}
			entry.materials.Clear();
		}
	}

	private static void RemoveEntry(Renderer renderer, bool destroyManaged)
	{
		if (s_entries.TryGetValue(renderer, out var value))
		{
			if (destroyManaged && value.state == EMaterialState.ManagedInstance)
			{
				ReleaseManagedMaterials(value);
			}
			s_entries.Remove(renderer);
			RemoveScanEntry(value);
			ReleaseEntry(value);
		}
	}

	private static void RemoveEntryAt(int index, bool destroyManaged)
	{
		Entry entry = s_scanEntries.get_Item(index);
		Renderer renderer = entry.renderer;
		if (destroyManaged && entry.state == EMaterialState.ManagedInstance)
		{
			ReleaseManagedMaterials(entry);
		}
		if ((object)renderer != null)
		{
			s_entries.Remove(renderer);
		}
		RemoveScanEntryAt(index);
		ReleaseEntry(entry);
	}

	private static void RemoveScanEntry(Entry entry)
	{
		int scanIndex = entry.scanIndex;
		if (scanIndex >= 0 && scanIndex < s_scanEntries.Count && s_scanEntries.get_Item(scanIndex) == entry)
		{
			RemoveScanEntryAt(scanIndex);
		}
	}

	private static void RemoveScanEntryAt(int index)
	{
		int num = s_scanEntries.Count - 1;
		Entry entry = s_scanEntries.get_Item(index);
		if (index != num)
		{
			Entry entry2 = s_scanEntries.get_Item(num);
			s_scanEntries.set_Item(index, entry2);
			entry2.scanIndex = index;
		}
		s_scanEntries.RemoveAt(num);
		entry.scanIndex = -1;
		if (s_scanIndex > index)
		{
			s_scanIndex--;
		}
		if (s_scanIndex < 0 || s_scanIndex >= s_scanEntries.Count)
		{
			s_scanIndex = 0;
		}
	}

	private static void AddManagedMaterials(Entry entry, List<Material> outMaterials)
	{
		if (entry.materials != null)
		{
			outMaterials.AddRange(entry.materials);
		}
	}

	private static void CopyMaterials(List<Material> source, Entry entry)
	{
		List<Material> materialsList = GetMaterialsList(entry);
		materialsList.Clear();
		materialsList.AddRange(source);
	}

	private static List<Material> GetMaterialsList(Entry entry)
	{
		if (entry.materials == null)
		{
			entry.materials = CollectionPool<List<Material>, Material>.Get();
		}
		return entry.materials;
	}

	private static Entry CreateEntry(Renderer renderer, string owner, EMaterialState state)
	{
		Entry entry = ClassManager.Get<Entry>();
		entry.Init(renderer, owner, state);
		return entry;
	}

	private static void AddEntry(Renderer renderer, Entry entry)
	{
		s_entries.Add(renderer, entry);
	}

	private static void AddScanEntry(Entry entry)
	{
		if (entry.state == EMaterialState.ManagedInstance && entry.scanIndex < 0)
		{
			entry.scanIndex = s_scanEntries.Count;
			s_scanEntries.Add(entry);
		}
	}

	private static void ReleaseEntry(Entry entry)
	{
		if (Application.isPlaying)
		{
			ClassManager.Free(entry);
		}
		else
		{
			entry.OnReset();
		}
	}

	private static bool ContainsReference(List<Material> materials, Material material)
	{
		for (int i = 0; i < materials.Count; i++)
		{
			if ((object)materials.get_Item(i) == material)
			{
				return true;
			}
		}
		return false;
	}

	private static void DestroyMaterial(Material material)
	{
		if ((bool)material)
		{
			if (Application.isPlaying)
			{
				Object.Destroy(material);
			}
			else
			{
				Object.DestroyImmediate(material);
			}
		}
	}
}
