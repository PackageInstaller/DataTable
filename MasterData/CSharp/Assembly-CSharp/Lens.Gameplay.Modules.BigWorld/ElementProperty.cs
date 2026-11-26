using System.Collections.Generic;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Lens.Gameplay.Modules.BigWorld;

public class ElementProperty : BaseProperty
{
	private List<int> toRemoveElement = new List<int>();

	public int entityElementType { get; private set; }

	public int addResonanceId { get; private set; }

	public int minusResonanceId { get; private set; }

	public List<BaseElement> existElements { get; private set; } = new List<BaseElement>(1);

	public List<BaseElement> injectedElements { get; private set; } = new List<BaseElement>(1);

	public bool HasTargetElementType(EDamageElementalType damageElementalType)
	{
		return (entityElementType & (1 << (int)damageElementalType)) != 0;
	}

	public bool HasTargetElementType(EEntityElementalType damageElementalType)
	{
		return ((uint)entityElementType & (uint)damageElementalType) != 0;
	}

	public bool CanCounterDamage(IConfigTDamageElementParams damageElementParams)
	{
		if (!damageElementParams.useCountermeasures)
		{
			return false;
		}
		foreach (BaseElement existElement in existElements)
		{
			if (!existElement.free && existElement is TriggerElement triggerElement && triggerElement.IsCounterTrigger())
			{
				return true;
			}
		}
		return false;
	}

	public ElementProperty()
	{
		entityElementType = 0;
	}

	public BaseElement GetExistElement(int elementId)
	{
		foreach (BaseElement existElement in existElements)
		{
			if (existElement.elementId == elementId)
			{
				return existElement;
			}
		}
		return null;
	}

	public BaseElement GetExistByUniqueId(ulong uniqueId)
	{
		foreach (BaseElement existElement in existElements)
		{
			if (existElement.uniqueId == uniqueId)
			{
				return existElement;
			}
		}
		return null;
	}

	public int GetElementsNum(EElementTag _tag)
	{
		int num = 0;
		foreach (BaseElement existElement in existElements)
		{
			if (existElement.tags.Contains((int)_tag) && num < existElement.numberLayers)
			{
				num = existElement.numberLayers;
			}
		}
		return num;
	}

	public int GetExistElementCount(int elementId)
	{
		int num = 0;
		foreach (BaseElement existElement in existElements)
		{
			if (existElement.elementId == elementId)
			{
				num++;
			}
		}
		return num;
	}

	public bool HasElementTag(EElementTag elementTag)
	{
		foreach (BaseElement existElement in existElements)
		{
			if (existElement.tags.Contains((int)elementTag))
			{
				return true;
			}
		}
		return false;
	}

	public int hasElementTagCount(EElementTag elementTag)
	{
		int num = 0;
		if (HasElementTag(elementTag))
		{
			num++;
		}
		return num;
	}

	public List<int> GetElementIdsByTag(EElementTag elementTag)
	{
		List<int> list = null;
		foreach (BaseElement existElement in existElements)
		{
			if (existElement.tags.Contains((int)elementTag))
			{
				if (list == null)
				{
					list = new List<int>();
				}
				list.Add(existElement.elementId);
			}
		}
		return list;
	}

	public void SetElementType(int elementType)
	{
		entityElementType |= 1 << elementType;
	}

	public void ClearElementType()
	{
		entityElementType = 0;
	}

	public void SetAddResonanceId(int id)
	{
		addResonanceId = id;
	}

	public void SetMinusResonanceId(int id)
	{
		minusResonanceId = id;
	}

	public void Init(List<TElementParams> eles, int configID)
	{
	}

	public void RemoveSkillElement(List<int> toRemoveSkills)
	{
		if (toRemoveSkills == null)
		{
			return;
		}
		toRemoveElement.Clear();
		foreach (BaseElement existElement in existElements)
		{
			if (toRemoveSkills.Contains(existElement.skillId))
			{
				toRemoveElement.Add(existElement.elementConfigId);
			}
		}
		foreach (int item in toRemoveElement)
		{
			using FilterElementTransmitArgs filterElementTransmitArgs = ClassManager.Get<FilterElementTransmitArgs>();
			filterElementTransmitArgs.configId = item;
			entityHandle?.entity?.Transmit(ETransmitType.FreeElementByConfigId, filterElementTransmitArgs);
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		existElements.Clear();
		injectedElements?.Clear();
		toRemoveElement?.Clear();
		entityElementType = 0;
		addResonanceId = 0;
		minusResonanceId = 0;
	}
}
