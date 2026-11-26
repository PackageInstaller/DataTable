using System;
using System.Collections.Generic;
using System.Linq;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Tools.MagicaCloth;
using Unity.Mathematics;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public class MagicaClothSerializeData
{
	public bool isActive = true;

	public MagicaClothColliderHashList colliderMap = new MagicaClothColliderHashList();

	public MagicaClothDataHashList clothMap = new MagicaClothDataHashList();

	public MagicaClothAvatarPartHashList clothPartMap = new MagicaClothAvatarPartHashList();

	private float m_blendWeight = 1f;

	public Dictionary<int, float> typeWeights { get; } = Enum.GetValues(typeof(EMagicClothType)).Cast<EMagicClothType>().ToDictionary((EMagicClothType item) => (int)item, (EMagicClothType item) => 1f);

	public float blendWeight
	{
		get
		{
			return m_blendWeight;
		}
		set
		{
			m_blendWeight = math.clamp(value, 0f, 1f);
			foreach (MagicaClothData value2 in clothMap.Values)
			{
				BaseCloth component = value2.component;
				component.BlendWeight = m_blendWeight * value2.defBlendWeight * typeWeights.get_Item((int)component.magicClothType);
			}
		}
	}

	public ColliderComponent[] GetMagicaClothColliders(int[] nameHashs)
	{
		ColliderComponent[] array = new ColliderComponent[nameHashs.Length];
		for (int i = 0; i < nameHashs.Length; i++)
		{
			array[i] = GetMagicaClothCollider(nameHashs[i]);
		}
		return array;
	}

	public ColliderComponent GetMagicaClothCollider(int nameHash)
	{
		colliderMap.TryGetValue(nameHash, out var value);
		return value?.component;
	}

	public T GetMagicaClothCollider<T>(int nameHash) where T : ColliderComponent
	{
		colliderMap.TryGetValue(nameHash, out var value);
		return value?.component as T;
	}

	public BaseCloth GetMagicaClothComponent(int nameHash)
	{
		clothMap.TryGetValue(nameHash, out var value);
		return value?.component;
	}

	public T GetMagicaClothComponent<T>(int nameHash) where T : BaseCloth
	{
		clothMap.TryGetValue(nameHash, out var value);
		return value?.component as T;
	}

	public void Reset()
	{
		clothMap.Clear();
		clothPartMap.Clear();
	}
}
