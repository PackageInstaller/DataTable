using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.UI;

public class PetAttrContributions
{
	public Dictionary<int, AttrInfo> Attrs { get; } = new Dictionary<int, AttrInfo>();

	public void AddBase(int attrId, float value)
	{
		AttrInfo orCreate = GetOrCreate(attrId);
		orCreate.baseValue += value;
		Attrs.set_Item(attrId, orCreate);
	}

	public void AddExtra(int attrId, float value)
	{
		AttrInfo orCreate = GetOrCreate(attrId);
		orCreate.extraValue += value;
		Attrs.set_Item(attrId, orCreate);
	}

	public void AddPercent(int attrId, float value)
	{
		AttrInfo orCreate = GetOrCreate(attrId);
		orCreate.percent += value;
		Attrs.set_Item(attrId, orCreate);
	}

	public void MultiplyAll(float factor)
	{
		foreach (int item in new List<int>(Attrs.Keys))
		{
			AttrInfo value = Attrs.get_Item(item);
			value.baseValue *= factor;
			value.extraValue *= factor;
			Attrs.set_Item(item, value);
		}
	}

	public void Clear()
	{
		Attrs.Clear();
	}

	private AttrInfo GetOrCreate(int attrId)
	{
		if (Attrs.TryGetValue(attrId, out var value))
		{
			return value;
		}
		return new AttrInfo
		{
			id = attrId
		};
	}
}
