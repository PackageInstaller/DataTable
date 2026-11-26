using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.PhysicsSimulation;
using Azur.Gameplay.Range;
using UnityEngine;

namespace Azur.Gameplay.Filter;

[Serializable]
public class FilterRegionData
{
	public bool useTemplateWhole = true;

	public bool useAssociatedLogicRegion = true;

	public bool useTemplateRelativePos = true;

	public Vector3 position;

	public bool useTemplateRelativeRot = true;

	public Vector3 rotation;

	public bool useTemplateRange = true;

	public RangeData rangeData = new RangeData(ERangeType.Sphere);

	private readonly bool m_IsTemplate;

	public void Deserialize(string str)
	{
		List<string> list = AzurCollectionPool<List<string>, string>.Get();
		list.Clear();
		str.ToListString(list, ';');
		if (m_IsTemplate)
		{
			switch (list.Count)
			{
			case 1:
			case 2:
			case 3:
			{
				Converter.TryParseInt(list.get_Item(0), out var result7);
				useAssociatedLogicRegion = result7 > 0;
				break;
			}
			case 4:
			case 5:
			case 6:
			{
				Converter.TryParseFloat(list.get_Item(1), out var result4);
				Converter.TryParseFloat(list.get_Item(2), out var result5);
				Converter.TryParseFloat(list.get_Item(3), out var result6);
				position = new Vector3(result4, result5, result6);
				goto case 1;
			}
			case 7:
			{
				Converter.TryParseFloat(list.get_Item(4), out var result);
				Converter.TryParseFloat(list.get_Item(5), out var result2);
				Converter.TryParseFloat(list.get_Item(6), out var result3);
				rotation = new Vector3(result, result2, result3);
				goto case 4;
			}
			default:
				rangeData.Deserialize(list.get_Item(7));
				goto case 7;
			case 0:
				break;
			}
		}
		else if (list.Count == 0)
		{
			useTemplateWhole = true;
		}
		else
		{
			Converter.TryParseInt(list.get_Item(0), out var result8);
			useTemplateWhole = result8 > 0;
			switch (list.Count)
			{
			case 2:
			{
				Converter.TryParseInt(list.get_Item(1), out var result18);
				useAssociatedLogicRegion = result18 > 0;
				break;
			}
			case 3:
			case 4:
			case 5:
			{
				Converter.TryParseInt(list.get_Item(2), out var result17);
				useTemplateRelativePos = result17 > 0;
				goto case 2;
			}
			case 6:
			{
				Converter.TryParseFloat(list.get_Item(3), out var result14);
				Converter.TryParseFloat(list.get_Item(4), out var result15);
				Converter.TryParseFloat(list.get_Item(5), out var result16);
				position = new Vector3(result14, result15, result16);
				goto case 3;
			}
			case 7:
			case 8:
			case 9:
			{
				Converter.TryParseInt(list.get_Item(6), out var result13);
				useTemplateRelativeRot = result13 > 0;
				goto case 6;
			}
			case 10:
			{
				Converter.TryParseFloat(list.get_Item(7), out var result10);
				Converter.TryParseFloat(list.get_Item(8), out var result11);
				Converter.TryParseFloat(list.get_Item(9), out var result12);
				rotation = new Vector3(result10, result11, result12);
				goto case 7;
			}
			case 11:
			{
				Converter.TryParseInt(list.get_Item(10), out var result9);
				useTemplateRange = result9 > 0;
				goto case 10;
			}
			default:
				rangeData.Deserialize(list.get_Item(11));
				goto case 11;
			case 1:
				break;
			}
		}
		list.Clear();
		AzurCollectionPool<List<string>, string>.Release(list);
	}

	public string Serialize()
	{
		if (m_IsTemplate)
		{
			return $"{(useAssociatedLogicRegion ? 1 : 0)};" + StringTool.Format("{0:F3};{1:F3};{2:F3}", position.x, position.y, position.z) + ";" + StringTool.Format("{0:F3};{1:F3};{2:F3}", rotation.x, rotation.y, rotation.z) + ";" + rangeData.Serialize();
		}
		if (useTemplateWhole)
		{
			return "";
		}
		return $"{(useTemplateWhole ? 1 : 0)};{(useAssociatedLogicRegion ? 1 : 0)};" + string.Format("{0};{1};", useTemplateRelativePos ? 1 : 0, StringTool.Format("{0:F3};{1:F3};{2:F3}", position.x, position.y, position.z)) + string.Format("{0};{1};", useTemplateRelativeRot ? 1 : 0, StringTool.Format("{0:F3};{1:F3};{2:F3}", rotation.x, rotation.y, rotation.z)) + $"{(useTemplateRange ? 1 : 0)};{rangeData.Serialize()}";
	}

	public FilterRegionData()
	{
		m_IsTemplate = false;
	}

	public FilterRegionData(bool isTemplate)
	{
		m_IsTemplate = isTemplate;
	}
}
