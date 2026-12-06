using System.Collections.Generic;

public class GridEffect
{
	public static string CAMERA_POS = "CAMERA_POS";

	public static string DX00 = "DX00";

	public static string DX01 = "DX01";

	public static string DX02 = "DX02";

	public static string DX03 = "DX03";

	public static string DX04 = "DX04";

	public static string DX05 = "DX05";

	public static string DX06 = "DX06";

	public static string DX07 = "DX07";

	public static string DX08 = "DX08";

	public static string DX09 = "DX09";

	public static string DX10 = "DX10";

	public static string DX11 = "DX11";

	public static string DX12 = "DX12";

	public static string DX13 = "DX13";

	public static string DX14 = "DX14";

	public static string DX15 = "DX15";

	public static string DX16 = "DX16";

	public static string DX17 = "DX17";

	public static string DX18 = "DX18";

	public static string DX19 = "DX19";

	public static string DX20 = "DX20";

	public static string DX21 = "DX21";

	public static string DX22 = "DX22";

	public static string DX23 = "DX23";

	public static string DX26 = "DX26";

	public static string DX27 = "DX27";

	public static string DX28 = "DX28";

	public static string DX30 = "DX30";

	public static string DX31 = "DX31";

	public static string DX32 = "DX32";

	public static string DX33 = "DX33";

	public static string DX34 = "DX34";

	public static string DX35 = "DX35";

	public static string DX36 = "DX36";

	public static string DX37 = "DX37";

	public static string DX38 = "DX38";

	public static string DX39 = "DX39";

	public static string DX40 = "DX40";

	public static string DX41 = "DX41";

	public static string DX42 = "DX42";

	public static string DX43 = "DX43";

	public static string DX44 = "DX44";

	public static string DX45 = "DX45";

	public static string DX46 = "DX46";

	public static string DX47 = "DX47";

	public static string DX48 = "DX48";

	public static string DX49 = "DX49";

	public static string DX50 = "DX50";

	public static string DX51 = "DX51";

	public static string DX54 = "DX54";

	public static string DX55 = "DX55";

	public static string DX56 = "DX56";

	public static string DX57 = "DX57";

	public static string DX58 = "DX58";

	public static string DX59 = "DX59";

	public static string DX60 = "DX60";

	public static string DX61 = "DX61";

	public static string DX62 = "DX62";

	public static string DX63 = "DX63";

	public static string DX64 = "DX64";

	public static string DX65 = "DX65";

	public static string DX66 = "DX66";

	public static string DX67 = "DX67";

	public static string DX68 = "DX68";

	public static string DX69 = "DX69";

	public static string DX70 = "DX70";

	public static string DX71 = "DX71";

	public static string DX72 = "DX72";

	public static string DX73 = "DX73";

	public static string DX74 = "DX74";

	public static string DX75 = "DX75";

	public static string DX76 = "DX76";

	public static string DX77 = "DX77";

	public static string DX78 = "DX78";

	public static string DX79 = "DX79";

	public static string DX80 = "DX80";

	public static string DX81 = "DX81";

	public static string DX82 = "DX82";

	public static string DX83 = "DX83";

	public static string DX84 = "DX84";

	public static string DX85 = "DX85";

	public static string DX86 = "DX86";

	public static List<string> SkillTypeEffect = new List<string>
	{
		DX06, DX07, DX08, DX09, DX10, DX11, DX12, DX13, DX14, DX15,
		DX16, DX17, DX18, DX21, DX22, DX23, DX26, DX27, DX33, DX34,
		DX35, DX36, DX39, DX40, DX41, DX42, DX43, DX45, DX46, DX47,
		DX51, DX54, DX56, DX57, DX58, DX59, DX60, DX61, DX62, DX63,
		DX64, DX65, DX66, DX67, DX68, DX69, DX70, DX71, DX72, DX73,
		DX74, DX75, DX76, DX77, DX78, DX79, DX80, DX82
	};

	public static bool IsSkill(string effect)
	{
		return SkillTypeEffect.Contains(effect);
	}

	public static bool NeedPreTrigger(string effect)
	{
		return effect == DX76 || effect == DX56;
	}
}
