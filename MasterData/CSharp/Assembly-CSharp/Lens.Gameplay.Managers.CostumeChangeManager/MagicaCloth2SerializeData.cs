using System;
using System.Collections.Generic;
using System.Linq;
using Lens.Gameplay.Modules.BigWorld;
using MagicaCloth2;
using Unity.Mathematics;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public class MagicaCloth2SerializeData
{
	public bool isActive = true;

	public MagicaCloth2ColliderHashList colliderMap = new MagicaCloth2ColliderHashList();

	public MagicaCloth2DataHashList clothMap = new MagicaCloth2DataHashList();

	public MagicaCloth2AvatarPartHashList clothPartMap = new MagicaCloth2AvatarPartHashList();

	[NonSerialized]
	private int m_pendingAssembleCount;

	[NonSerialized]
	private int m_assembleVersion;

	private float m_blendWeight = 1f;

	public bool IsAssembling => m_pendingAssembleCount > 0;

	private Dictionary<int, float> typeWeights { get; } = UEnum.GetEnums<EMagicClothType>().ToDictionary((EMagicClothType item) => (int)item, (EMagicClothType item) => 1f);

	public float blendWeight
	{
		get
		{
			return m_blendWeight;
		}
		set
		{
			m_blendWeight = math.clamp(value, 0f, 1f);
			ApplyWeights();
		}
	}

	public event Action AllAssembled;

	public void BeginAssemble()
	{
		m_pendingAssembleCount++;
		m_assembleVersion++;
	}

	public void EndAssemble()
	{
		if (m_pendingAssembleCount > 0)
		{
			m_pendingAssembleCount--;
			if (m_pendingAssembleCount == 0)
			{
				AllAssembled?.Invoke();
			}
		}
	}

	public void Reset()
	{
		colliderMap.Clear();
		clothMap.Clear();
		clothPartMap.Clear();
		m_pendingAssembleCount = 0;
		m_assembleVersion++;
	}

	public void SetTypeWeights(float[] weights)
	{
		EMagicClothType[] enums = UEnum.GetEnums<EMagicClothType>();
		for (int i = 0; i < enums.Length; i++)
		{
			int num = (int)enums[i];
			typeWeights.set_Item(num, (weights != null && num >= 0 && num < weights.Length) ? weights[num] : 1f);
		}
		ApplyWeights();
	}

	public void ApplyWeights()
	{
		foreach (MagicaCloth2Data value in clothMap.Values)
		{
			MagicaCloth component = value.component;
			if (!component.isUIParameterOverride)
			{
				component.SerializeData.blendWeight = m_blendWeight * value.defBlendWeight * typeWeights.get_Item((int)component.magicClothType);
				component.SetParameterChange();
			}
		}
	}

	public void SetDefaultBlendWeight(int nameHash, float weight)
	{
		if (clothMap.TryGetValue(nameHash, out var value))
		{
			value.defBlendWeight = weight;
		}
	}

	public MagicaCloth GetMagicaCloth2Component(int nameHash)
	{
		clothMap.TryGetValue(nameHash, out var value);
		return value?.component;
	}
}
