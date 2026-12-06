using System;
using System.Collections.Generic;
using UnityEngine;

namespace Utage;

public class AdvAnimationData : IAdvSettingData
{
	private enum PropertyType
	{
		Custom,
		X,
		Y,
		Z,
		Scale,
		ScaleX,
		ScaleY,
		ScaleZ,
		Angle,
		AngleX,
		AngleY,
		AngleZ,
		Alpha,
		R,
		G,
		B,
		Texture,
		Pattern
	}

	public AnimationClip Clip { get; set; }

	public AdvAnimationData(StringGrid grid, ref int index, bool legacy)
	{
		Clip = new AnimationClip();
		Clip.legacy = legacy;
		ParseHeader(grid.Rows.get_Item(index++));
		List<float> timeTbl = ParseTimeTbl(grid.Rows.get_Item(index++));
		if (!Clip.legacy)
		{
			AddDummyCurve(timeTbl);
		}
		while (index < grid.Rows.Count)
		{
			StringGridRow stringGridRow = grid.Rows.get_Item(index);
			try
			{
				if (stringGridRow.IsEmptyOrCommantOut)
				{
					index++;
					continue;
				}
				if (IsHeader(stringGridRow))
				{
					break;
				}
				if (!stringGridRow.TryParseCellTypeOptional(0, PropertyType.Custom, out var val))
				{
					LHNGKALMHLN.NGHCOPKNOAO(stringGridRow.ParseCell<string>(0), '.', LDIKKALICGJ: false, out var JCFCHJDBMGL, out var MOEKBCLKNBO);
					Type type = Type.GetType(JCFCHJDBMGL);
					if (type == null)
					{
						Debug.LogError(JCFCHJDBMGL + "is not class name");
					}
					Clip.SetCurve("", type, MOEKBCLKNBO, ParseCurve(timeTbl, stringGridRow));
				}
				else if (IsEvent(val))
				{
					AddEvent(val, timeTbl, stringGridRow);
				}
				else
				{
					AddCurve(val, ParseCurve(timeTbl, stringGridRow));
				}
				index++;
			}
			catch (Exception ex)
			{
				Debug.LogError(stringGridRow.ToErrorString(ex.Message));
			}
		}
	}

	private bool IsHeader(StringGridRow row)
	{
		return row.ParseCell<string>(0).get_Chars(0) == '*';
	}

	private void ParseHeader(StringGridRow row)
	{
		Clip.name = row.ParseCell<string>(0).Substring(1);
		Clip.wrapMode = row.ParseCellOptional(1, WrapMode.Default);
	}

	private List<float> ParseTimeTbl(StringGridRow row)
	{
		List<float> list = new List<float>();
		for (int i = 1; i < row.Strings.Length; i++)
		{
			if (!row.TryParseCell<float>(i, out var val))
			{
				string msg = $"TimeTbl parse error. The cell \" {row.Strings[i]} \" in the {i} column cannot be parsed into numbers. is ";
				Debug.LogError(row.ToErrorString(msg));
			}
			list.Add(val);
		}
		return list;
	}

	private bool IsEvent(PropertyType type)
	{
		return type switch
		{
			PropertyType.Texture => true, 
			PropertyType.Pattern => true, 
			_ => false, 
		};
	}

	private bool IsCustomProperty(PropertyType type)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 47;
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void AddEvent(PropertyType propertyType, List<float> timeTbl, StringGridRow row)
	{
		for (int i = 0; i < row.Strings.Length; i++)
		{
			if (i == 0 || row.IsEmptyCell(i))
			{
				continue;
			}
			AnimationEvent animationEvent = new AnimationEvent();
			switch (propertyType)
			{
			case PropertyType.Texture:
			{
				if (!row.TryParseCell<string>(i, out var val2))
				{
					continue;
				}
				animationEvent.functionName = "ChangePattern";
				animationEvent.stringParameter = val2;
				animationEvent.time = timeTbl.get_Item(i - 1);
				break;
			}
			case PropertyType.Pattern:
			{
				if (!row.TryParseCell<string>(i, out var val))
				{
					continue;
				}
				animationEvent.functionName = "ChangePatternAnimation";
				animationEvent.stringParameter = val;
				animationEvent.time = timeTbl.get_Item(i - 1);
				break;
			}
			}
			if (Application.isPlaying)
			{
				Clip.AddEvent(animationEvent);
			}
		}
	}

	private AnimationCurve ParseCurve(List<float> timeTbl, StringGridRow row)
	{
		AnimationCurve animationCurve = new AnimationCurve();
		for (int i = 0; i < row.Strings.Length; i++)
		{
			if (i != 0 && !row.IsEmptyCell(i) && row.TryParseCell<float>(i, out var val))
			{
				animationCurve.AddKey(new Keyframe(timeTbl.get_Item(i - 1), val));
			}
		}
		_ = animationCurve.keys.Length;
		_ = 1;
		return animationCurve;
	}

	private void AddDummyCurve(List<float> timeTbl)
	{
		AnimationCurve curve = AnimationCurve.Linear(timeTbl.get_Item(0), 0f, timeTbl.get_Item(timeTbl.Count - 1), 1f);
		Clip.SetCurve("", typeof(UnityEngine.Object), "", curve);
	}

	private void AddCurve(PropertyType type, AnimationCurve curve)
	{
		if (curve.keys.Length != 0)
		{
			switch (type)
			{
			case PropertyType.X:
				Clip.SetCurve("", typeof(Transform), "localPosition.x", curve);
				break;
			case PropertyType.Y:
				Clip.SetCurve("", typeof(Transform), "localPosition.y", curve);
				break;
			case PropertyType.Z:
				Clip.SetCurve("", typeof(Transform), "localPosition.z", curve);
				break;
			case PropertyType.ScaleX:
				Clip.SetCurve("", typeof(Transform), "localScale.x", curve);
				break;
			case PropertyType.ScaleY:
				Clip.SetCurve("", typeof(Transform), "localScale.y", curve);
				break;
			case PropertyType.ScaleZ:
				Clip.SetCurve("", typeof(Transform), "localScale.z", curve);
				break;
			case PropertyType.Scale:
				Clip.SetCurve("", typeof(Transform), "localScale.x", curve);
				Clip.SetCurve("", typeof(Transform), "localScale.y", curve);
				Clip.SetCurve("", typeof(Transform), "localScale.z", curve);
				break;
			case PropertyType.AngleX:
				Clip.SetCurve("", typeof(Transform), "localEulerAngles.x", curve);
				break;
			case PropertyType.AngleY:
				Clip.SetCurve("", typeof(Transform), "localEulerAngles.y", curve);
				break;
			case PropertyType.Angle:
			case PropertyType.AngleZ:
				Clip.SetCurve("", typeof(Transform), "localEulerAngles.z", curve);
				break;
			case PropertyType.Alpha:
				Clip.SetCurve("", typeof(AdvEffectColor), "animationColor.a", curve);
				break;
			case PropertyType.R:
				Clip.SetCurve("", typeof(AdvEffectColor), "animationColor.r", curve);
				break;
			case PropertyType.G:
				Clip.SetCurve("", typeof(AdvEffectColor), "animationColor.g", curve);
				break;
			case PropertyType.B:
				Clip.SetCurve("", typeof(AdvEffectColor), "animationColor.b", curve);
				break;
			default:
				Debug.LogError("UnknownType");
				break;
			}
		}
	}
}
