using System;
using System.Collections.Generic;
using System.Text;
using Lens.Gameplay.Managers.Avatar;
using UnityEngine;

[Serializable]
public struct AvatarDefinition
{
	public string RaceName;

	public string[] Wardrobe;

	public SharedColorDef[] Colors;

	public DnaDef[] Dna;

	public void SetColors(OverlayColorData[] CurrentColors)
	{
		List<SharedColorDef> list = new List<SharedColorDef>();
		foreach (OverlayColorData overlayColorData in CurrentColors)
		{
			SharedColorDef item = new SharedColorDef(overlayColorData.name, overlayColorData.channelCount);
			List<ColorDef> list2 = new List<ColorDef>();
			for (int j = 0; j < overlayColorData.channelCount; j++)
			{
				if (!overlayColorData.isDefault(j))
				{
					Color color = overlayColorData.channelMask[j];
					Color color2 = overlayColorData.channelAdditiveMask[j];
					list2.Add(new ColorDef(j, ColorDef.ToUInt(color), ColorDef.ToUInt(color2)));
				}
			}
			if (list2.Count > 0)
			{
				item.SetChannels(list2.ToArray());
				list.Add(item);
			}
		}
		Colors = list.ToArray();
	}

	public void SetDefaultColors(string[] colorNames, uint[] colors)
	{
		if (colorNames.Length != colors.Length)
		{
			Debug.LogError("Color lengths must match");
			return;
		}
		List<SharedColorDef> list = new List<SharedColorDef>();
		for (int i = 0; i < colorNames.Length; i++)
		{
			SharedColorDef sharedColorDef = new SharedColorDef(colorNames[i], 1);
			ColorDef colorDef = new ColorDef(1, colors[i], 0u);
			sharedColorDef.channels = new ColorDef[1];
			sharedColorDef.channels[0] = colorDef;
		}
		Colors = list.ToArray();
	}

	public void SetDNA(PredefinedDNA dna)
	{
		List<DnaDef> list = new List<DnaDef>();
		foreach (DnaValue preloadValue in dna.PreloadValues)
		{
			list.Add(new DnaDef(preloadValue.Name, preloadValue.Value));
		}
		Dna = list.ToArray();
	}

	public void SetDNA(DnaValue[] dna)
	{
		Dna = new DnaDef[dna.Length];
		for (int i = 0; i < dna.Length; i++)
		{
			Dna[i].Name = dna[i].Name;
			Dna[i].Value = dna[i].Value;
		}
	}

	public void SetDNA(string[] names, float[] values)
	{
		if (names.Length != values.Length)
		{
			Debug.LogError("SetDNA: length of names and values must match.");
			return;
		}
		Dna = new DnaDef[names.Length];
		for (int i = 0; i < names.Length; i++)
		{
			Dna[i].Name = names[i];
			Dna[i].Value = values[i];
		}
	}

	public string ToCompressedString(string seperator = "\n")
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("AA*");
		stringBuilder.Append(seperator);
		stringBuilder.Append("R:");
		stringBuilder.Append(RaceName);
		stringBuilder.Append(seperator);
		if (Wardrobe != null)
		{
			stringBuilder.Append("W:");
			string[] wardrobe = Wardrobe;
			foreach (string value in wardrobe)
			{
				stringBuilder.Append(value);
				stringBuilder.Append(",");
			}
			stringBuilder.Append(seperator);
		}
		if (Colors != null)
		{
			SharedColorDef[] colors = Colors;
			for (int i = 0; i < colors.Length; i++)
			{
				SharedColorDef sharedColorDef = colors[i];
				stringBuilder.Append("C:");
				stringBuilder.Append(sharedColorDef.name);
				stringBuilder.Append(',');
				stringBuilder.Append(sharedColorDef.count);
				stringBuilder.Append('=');
				ColorDef[] channels = sharedColorDef.channels;
				for (int j = 0; j < channels.Length; j++)
				{
					ColorDef colorDef = channels[j];
					stringBuilder.Append(colorDef.chan);
					stringBuilder.Append(',');
					uint mCol = colorDef.mCol;
					stringBuilder.Append(mCol.ToString("X"));
					if (colorDef.aCol != 0)
					{
						stringBuilder.Append(',');
						mCol = colorDef.aCol;
						stringBuilder.Append(mCol.ToString("X"));
					}
					stringBuilder.Append(';');
				}
				stringBuilder.Append(seperator);
			}
		}
		if (Dna != null)
		{
			stringBuilder.Append("D:");
			DnaDef[] dna = Dna;
			for (int i = 0; i < dna.Length; i++)
			{
				DnaDef dnaDef = dna[i];
				stringBuilder.Append(dnaDef.Name);
				stringBuilder.Append('=');
				int j = dnaDef.val;
				stringBuilder.Append(j.ToString("X"));
				stringBuilder.Append(';');
			}
			stringBuilder.Append(seperator);
		}
		return stringBuilder.ToString();
	}

	public static AvatarDefinition FromCompressedString(string compressed, char seperator = '\n')
	{
		char[] array = new char[1];
		AvatarDefinition result = default;
		array[0] = seperator;
		string[] array2 = compressed.Split(array);
		List<SharedColorDef> list = new List<SharedColorDef>();
		string[] array3 = array2;
		foreach (string text in array3)
		{
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			switch (text.get_Chars(0))
			{
			case 'R':
				result.RaceName = text.Substring(2).Trim();
				break;
			case 'W':
				array[0] = ',';
				result.Wardrobe = text.Substring(2).Trim().Split(array, StringSplitOptions.RemoveEmptyEntries);
				break;
			case 'C':
			{
				array[0] = '=';
				string[] array7 = text.Substring(2).Trim().Split(array, StringSplitOptions.RemoveEmptyEntries);
				if (array7.Length <= 1)
				{
					break;
				}
				SharedColorDef item2 = default;
				array[0] = ',';
				string[] array8 = array7[0].Split(array, StringSplitOptions.RemoveEmptyEntries);
				if (array8.Length <= 1)
				{
					break;
				}
				item2.name = array8[0];
				item2.count = Convert.ToInt32(array8[1]);
				array[0] = ';';
				string[] array9 = array7[1].Split(array, StringSplitOptions.RemoveEmptyEntries);
				List<ColorDef> list3 = new List<ColorDef>();
				if (array9 != null && array9.Length != 0)
				{
					string[] array5 = array9;
					foreach (string obj2 in array5)
					{
						array[0] = ',';
						string[] array10 = obj2.Split(array, StringSplitOptions.RemoveEmptyEntries);
						if (array10.Length == 2)
						{
							ColorDef item3 = new ColorDef(Convert.ToInt32(array10[0]), Convert.ToUInt32(array10[1], 16), 0u);
							list3.Add(item3);
						}
						else if (array10.Length == 3)
						{
							ColorDef item4 = new ColorDef(Convert.ToInt32(array10[0]), Convert.ToUInt32(array10[1], 16), Convert.ToUInt32(array10[2], 16));
							list3.Add(item4);
						}
					}
				}
				item2.channels = list3.ToArray();
				list.Add(item2);
				break;
			}
			case 'D':
			{
				array[0] = ';';
				string[] array4 = text.Substring(2).Trim().Split(array, StringSplitOptions.RemoveEmptyEntries);
				if (array4.Length == 0)
				{
					break;
				}
				List<DnaDef> list2 = new List<DnaDef>();
				string[] array5 = array4;
				foreach (string obj in array5)
				{
					array[0] = '=';
					string[] array6 = obj.Split(array, StringSplitOptions.RemoveEmptyEntries);
					if (array6.Length > 1)
					{
						DnaDef item = new DnaDef(array6[0], Convert.ToInt32(array6[1], 16));
						list2.Add(item);
					}
				}
				result.Dna = list2.ToArray();
				break;
			}
			}
		}
		result.Colors = list.ToArray();
		return result;
	}

	public byte[] ToASCIIString()
	{
		return Encoding.ASCII.GetBytes(ToCompressedString());
	}

	public static AvatarDefinition FromASCIIString(byte[] asciiString)
	{
		return FromCompressedString(Encoding.ASCII.GetString(asciiString));
	}
}
