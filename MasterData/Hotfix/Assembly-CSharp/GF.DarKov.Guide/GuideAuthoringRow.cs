using System;
using System.Collections.Generic;
using System.Globalization;

namespace GF.DarKov.Guide;

[Serializable]
public sealed class GuideAuthoringRow
{
	public List<GuideAuthoringCell> cells = new List<GuideAuthoringCell>();

	public string GMBACJEEACH(string JJHIEGJDPCP)
	{
		for (int i = 0; i < cells.Count; i++)
		{
			if (cells.get_Item(i) != null && cells.get_Item(i).key == JJHIEGJDPCP)
			{
				return cells.get_Item(i).value ?? string.Empty;
			}
		}
		return string.Empty;
	}

	public GuideAuthoringRow MIAONEDPMMA()
	{
		GuideAuthoringRow guideAuthoringRow = new GuideAuthoringRow();
		for (int i = 0; i < cells.Count; i++)
		{
			if (cells.get_Item(i) != null)
			{
				guideAuthoringRow.cells.Add(new GuideAuthoringCell
				{
					key = cells.get_Item(i).key,
					value = cells.get_Item(i).value
				});
			}
		}
		return guideAuthoringRow;
	}

	public int OOCOIBFDPPE(string JJHIEGJDPCP)
	{
		return CGJDGLGCHDO(GMBACJEEACH(JJHIEGJDPCP));
	}

	public bool HMJGALHBBFB(string JJHIEGJDPCP)
	{
		string text = GMBACJEEACH(JJHIEGJDPCP);
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		if (!string.Equals(text, "true", StringComparison.OrdinalIgnoreCase))
		{
			return CGJDGLGCHDO(text) != 0;
		}
		return true;
	}

	public void FEFCMDCNIAL(string JJHIEGJDPCP, string IMBDBDFDNLH)
	{
		for (int i = 0; i < cells.Count; i++)
		{
			if (cells.get_Item(i) != null && cells.get_Item(i).key == JJHIEGJDPCP)
			{
				cells.get_Item(i).value = IMBDBDFDNLH;
				return;
			}
		}
		cells.Add(new GuideAuthoringCell
		{
			key = JJHIEGJDPCP,
			value = IMBDBDFDNLH
		});
	}

	public float EMNDFIBKDBE(string JJHIEGJDPCP)
	{
		if (!float.TryParse(GMBACJEEACH(JJHIEGJDPCP), NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
		{
			return 0f;
		}
		return result;
	}

	private static int CGJDGLGCHDO(string EFAOABPGIJN)
	{
		if (string.IsNullOrEmpty(EFAOABPGIJN))
		{
			return 0;
		}
		if (!double.TryParse(EFAOABPGIJN, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
		{
			return 0;
		}
		return (int)Math.Round(result);
	}

	public void DCCGHOCEIOF(string JJHIEGJDPCP, List<int> PLDNADKNAIA)
	{
		PLDNADKNAIA.Clear();
		string text = GMBACJEEACH(JJHIEGJDPCP);
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		string[] array = text.Replace(";", string.Empty).Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			string text2 = array[i].Trim();
			if (text2.Length != 0)
			{
				int num = CGJDGLGCHDO(text2);
				if (num != 0)
				{
					PLDNADKNAIA.Add(num);
				}
			}
		}
	}
}
