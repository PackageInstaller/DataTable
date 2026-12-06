using System.Collections.Generic;
using System.Text;

public struct OFDDBOLHJPB(MIDCHPOCOAJ IMJEPJKHLDA, MDOOOEFIHNC IEELGIJIDAL, uint FKOKEAEMJJB, List<uint> PIEJFHCIGKA, HashSet<LDFCDLCBJGF> BLJCMHLJNID)
{
	public MIDCHPOCOAJ FOGGPDJOKBP = IMJEPJKHLDA;

	public MDOOOEFIHNC KKGEHCPMFDC = IEELGIJIDAL;

	public AKJAHNFLLBL JFEDPPDDLGN = ((IEELGIJIDAL is MIDCHPOCOAJ mIDCHPOCOAJ) ? mIDCHPOCOAJ.GKHFIMHFEOP : ((AKJAHNFLLBL)IEELGIJIDAL));

	public uint GDCJCGOHAHK = FKOKEAEMJJB;

	public List<uint> BJADPACOOND = PIEJFHCIGKA;

	public HashSet<LDFCDLCBJGF> LPLLFOCGIBE = BLJCMHLJNID;

	public bool MBJFHPPMFHA = false;

	public double MPGHBLBLGCD = 0.0;

	public uint BBDOHCJJNOP = 0u;

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("[ResultParams]");
		stringBuilder.AppendLine($"|--Source={FOGGPDJOKBP}");
		stringBuilder.AppendLine($"|--Target={KKGEHCPMFDC}");
		stringBuilder.AppendLine($"|--ResultId={GDCJCGOHAHK}");
		stringBuilder.Append("|--AttrResultIds=[");
		if (BJADPACOOND != null)
		{
			foreach (uint item in BJADPACOOND)
			{
				stringBuilder.Append($"{item},");
			}
		}
		stringBuilder.AppendLine("]");
		stringBuilder.Append("|--DmgTags=[");
		if (LPLLFOCGIBE != null)
		{
			foreach (LDFCDLCBJGF item2 in LPLLFOCGIBE)
			{
				stringBuilder.Append($"{item2},");
			}
		}
		stringBuilder.AppendLine("]");
		stringBuilder.AppendLine("[ResultParams END]");
		return stringBuilder.ToString();
	}
}
