using System.Collections.Generic;

public struct ILPGCLCBJNC
{
	public uint FGKPAACLKHF;

	public List<uint> LPIKNPLDGDJ;

	public static ILPGCLCBJNC MBJEKCKOAJM(JGPJCNIDCEF OHOBGIGFMNL, uint PAPJDGEPNMB)
	{
		string[] array = OHOBGIGFMNL.PEMFHGIGLOO.Split(FOLNGIKNDAM.BMJKGGMKMKC);
		ILPGCLCBJNC result = default;
		switch (PAPJDGEPNMB)
		{
		case 35u:
		{
			result.FGKPAACLKHF = uint.Parse(array[0]);
			result.LPIKNPLDGDJ = new List<uint>();
			string[] array2 = array[1].Split('-');
			foreach (string text in array2)
			{
				if (string.IsNullOrEmpty(text))
				{
					break;
				}
				uint num2 = uint.Parse(text);
				if (num2 != 0)
				{
					result.LPIKNPLDGDJ.Add(num2);
				}
			}
			break;
		}
		case 25u:
		{
			result.FGKPAACLKHF = uint.Parse(array[0]);
			result.LPIKNPLDGDJ = new List<uint>();
			uint num = uint.Parse(array[3]);
			if (num != 0)
			{
				result.LPIKNPLDGDJ.Add(num);
			}
			break;
		}
		}
		return result;
	}
}
