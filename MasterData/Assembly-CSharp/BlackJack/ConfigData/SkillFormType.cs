using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum SkillFormType
{
	[OriginalName("SkillFormType_None")]
	SkillFormType_None = 0,
	[OriginalName("SkillFormType_Rhombus1")]
	SkillFormType_Rhombus1 = 1,
	[OriginalName("SkillFormType_Rhombus2")]
	SkillFormType_Rhombus2 = 2,
	[OriginalName("SkillFormType_Rhombus3")]
	SkillFormType_Rhombus3 = 3,
	[OriginalName("SkillFormType_Rhombus4")]
	SkillFormType_Rhombus4 = 4,
	[OriginalName("SkillFormType_Rhombus5")]
	SkillFormType_Rhombus5 = 5,
	[OriginalName("SkillFormType_Rhombus6")]
	SkillFormType_Rhombus6 = 6,
	[OriginalName("SkillFormType_Rhombus7")]
	SkillFormType_Rhombus7 = 7,
	[OriginalName("SkillFormType_Rhombus8")]
	SkillFormType_Rhombus8 = 8,
	[OriginalName("SkillFormType_Rhombus9")]
	SkillFormType_Rhombus9 = 9,
	[OriginalName("SkillFormType_Rhombus2to2")]
	SkillFormType_Rhombus2to2 = 10,
	[OriginalName("SkillFormType_Rhombus2to3")]
	SkillFormType_Rhombus2to3 = 11,
	[OriginalName("SkillFormType_Rhombus2to4")]
	SkillFormType_Rhombus2to4 = 12,
	[OriginalName("SkillFormType_Rhombus2to5")]
	SkillFormType_Rhombus2to5 = 13,
	[OriginalName("SkillFormType_Rhombus2to6")]
	SkillFormType_Rhombus2to6 = 14,
	[OriginalName("SkillFormType_Cross1")]
	SkillFormType_Cross1 = 15,
	[OriginalName("SkillFormType_Cross2")]
	SkillFormType_Cross2 = 16,
	[OriginalName("SkillFormType_Cross3")]
	SkillFormType_Cross3 = 17,
	[OriginalName("SkillFormType_Cross4")]
	SkillFormType_Cross4 = 18,
	[OriginalName("SkillFormType_Cross5")]
	SkillFormType_Cross5 = 19,
	[OriginalName("SkillFormType_Cross6")]
	SkillFormType_Cross6 = 20,
	[OriginalName("SkillFormType_Cross7")]
	SkillFormType_Cross7 = 21,
	[OriginalName("SkillFormType_Cross8")]
	SkillFormType_Cross8 = 22,
	[OriginalName("SkillFormType_Cross9")]
	SkillFormType_Cross9 = 23,
	[OriginalName("SkillFormType_Cross2to3")]
	SkillFormType_Cross2to3 = 24,
	[OriginalName("SkillFormType_Cross2to4")]
	SkillFormType_Cross2to4 = 25,
	[OriginalName("SkillFormType_Cross2to5")]
	SkillFormType_Cross2to5 = 26,
	[OriginalName("SkillFormType_Cross2to6")]
	SkillFormType_Cross2to6 = 27,
	[OriginalName("SkillFormType_Cross3to4")]
	SkillFormType_Cross3to4 = 28,
	[OriginalName("SkillFormType_Cross3to5")]
	SkillFormType_Cross3to5 = 29,
	[OriginalName("SkillFormType_Cross3to6")]
	SkillFormType_Cross3to6 = 30,
	[OriginalName("SkillFormType_Square1")]
	SkillFormType_Square1 = 31,
	[OriginalName("SkillFormType_Square2")]
	SkillFormType_Square2 = 32,
	[OriginalName("SkillFormType_Square3")]
	SkillFormType_Square3 = 33,
	[OriginalName("SkillFormType_Square4")]
	SkillFormType_Square4 = 34,
	[OriginalName("SkillFormType_Square5")]
	SkillFormType_Square5 = 35,
	[OriginalName("SkillFormType_Line3")]
	SkillFormType_Line3 = 36,
	[OriginalName("SkillFormType_Line4")]
	SkillFormType_Line4 = 37,
	[OriginalName("SkillFormType_Line5")]
	SkillFormType_Line5 = 38,
	[OriginalName("SkillFormType_Line6")]
	SkillFormType_Line6 = 39,
	[OriginalName("SkillFormType_Line7")]
	SkillFormType_Line7 = 40,
	[OriginalName("SkillFormType_Line8")]
	SkillFormType_Line8 = 41,
	[OriginalName("SkillFormType_Line9")]
	SkillFormType_Line9 = 42,
	[OriginalName("SkillFormType_Line2by3")]
	SkillFormType_Line2by3 = 43,
	[OriginalName("SkillFormType_Line2by5")]
	SkillFormType_Line2by5 = 44,
	[OriginalName("SkillFormType_Line3by5")]
	SkillFormType_Line3by5 = 45,
	[OriginalName("SkillFormType_Line4by5")]
	SkillFormType_Line4by5 = 46,
	[OriginalName("SkillFormType_Line3by3")]
	SkillFormType_Line3by3 = 47,
	[OriginalName("SkillFormType_Line4by3")]
	SkillFormType_Line4by3 = 48,
	[OriginalName("SkillFormType_Line5by3")]
	SkillFormType_Line5by3 = 49,
	[OriginalName("SkillFormType_Line6by3")]
	SkillFormType_Line6by3 = 50,
	[OriginalName("SkillFormType_Line7by3")]
	SkillFormType_Line7by3 = 51,
	[OriginalName("SkillFormType_Line4by19")]
	SkillFormType_Line4by19 = 52,
	[OriginalName("SkillFormType_SingleGridOrSelf")]
	SkillFormType_SingleGridOrSelf = 53,
	[OriginalName("SkillFormType_SpecifiedTarget")]
	SkillFormType_SpecifiedTarget = 54,
	[OriginalName("SkillFormType_Dir")]
	SkillFormType_Dir = 55,
	[OriginalName("SkillFormType_All")]
	SkillFormType_All = 56,
	[OriginalName("SkillFormType_GiantRange31")]
	SkillFormType_GiantRange31 = 57,
	[OriginalName("SkillFormType_GiantRange32")]
	SkillFormType_GiantRange32 = 58,
	[OriginalName("SkillFormType_GiantRange33")]
	SkillFormType_GiantRange33 = 59,
	[OriginalName("SkillFormType_Rhombus1to2")]
	SkillFormType_Rhombus1to2 = 60,
	[OriginalName("SkillFormType_Cross5by3")]
	SkillFormType_Cross5by3 = 61,
	[OriginalName("SkillFormType_Line16by3")]
	SkillFormType_Line16by3 = 62,
	[OriginalName("SkillFormType_Rhombus2to7")]
	SkillFormType_Rhombus2to7 = 63,
	[OriginalName("SkillFormType_Line5by3NoLine1by3")]
	SkillFormType_Line5by3NoLine1by3 = 64,
	[OriginalName("SkillFormType_BothSidesX7by5")]
	SkillFormType_BothSidesX7by5 = 65,
	[OriginalName("SkillFormType_BothSidesY7by5")]
	SkillFormType_BothSidesY7by5 = 66,
	[OriginalName("SkillFormType_Line15by33")]
	SkillFormType_Line15by33 = 67,
	[OriginalName("SkillFormType_BothSidesX33by15")]
	SkillFormType_BothSidesX33by15 = 68,
	[OriginalName("SkillFormType_BothSidesY33by15")]
	SkillFormType_BothSidesY33by15 = 69,
	[OriginalName("SkillFormType_TheFirstQuadrantSquare2")]
	SkillFormType_TheFirstQuadrantSquare2 = 70,
	[OriginalName("SkillFormType_Line6by3NoLine1by3")]
	SkillFormType_Line6by3NoLine1by3 = 71,
	[OriginalName("SkillFormType_Line7by3NoLine1by3")]
	SkillFormType_Line7by3NoLine1by3 = 72,
	[OriginalName("SkillFormType_Line8by3")]
	SkillFormType_Line8by3 = 73,
	[OriginalName("SkillFormType_BothSidesX1by1")]
	SkillFormType_BothSidesX1by1 = 74,
	[OriginalName("SkillFormType_BothSidesY1by1")]
	SkillFormType_BothSidesY1by1 = 75,
	[OriginalName("SkillFormType_BothSides1by1")]
	SkillFormType_BothSides1by1 = 76,
	[OriginalName("SkillFormType_Line4by3ExtraLogicLine4by1")]
	SkillFormType_Line4by3ExtraLogicLine4by1 = 77,
	[OriginalName("SkillFormType_CrossMax")]
	SkillFormType_CrossMax = 78,
	[OriginalName("SkillFormType_Line5by3NoLine5by1")]
	SkillFormType_Line5by3NoLine5by1 = 79,
	[OriginalName("SkillFormType_Line6by3NoLine6by1")]
	SkillFormType_Line6by3NoLine6by1 = 80,
	[OriginalName("SkillFormType_Line5by3ExtraLogicLine5by1")]
	SkillFormType_Line5by3ExtraLogicLine5by1 = 81,
	[OriginalName("SkillFormType_Line4by3NoLine4by1")]
	SkillFormType_Line4by3NoLine4by1 = 82,
	[OriginalName("SkillFormType_Line3by3ExtraLogicLine3by1")]
	SkillFormType_Line3by3ExtraLogicLine3by1 = 83,
	[OriginalName("SkillFormType_Line4by3NoLine1by3")]
	SkillFormType_Line4by3NoLine1by3 = 84,
	[OriginalName("SkillFormType_Cross2to2")]
	SkillFormType_Cross2to2 = 85,
	[OriginalName("SkillFormType_Line8by5")]
	SkillFormType_Line8by5 = 86,
	[OriginalName("SkillFormType_Line7by3NoLine7by1")]
	SkillFormType_Line7by3NoLine7by1 = 87,
	[OriginalName("SkillFormType_Rhombus2to8")]
	SkillFormType_Rhombus2to8 = 88,
	[OriginalName("SkillFormType_Rhombus2to9")]
	SkillFormType_Rhombus2to9 = 89,
	[OriginalName("SkillFormType_TheFirstQuadrantSquare3")]
	SkillFormType_TheFirstQuadrantSquare3 = 90,
	[OriginalName("SkillFormType_DirBothSides1by3")]
	SkillFormType_DirBothSides1by3 = 91,
	[OriginalName("SkillFormType_DirBothSides2by3")]
	SkillFormType_DirBothSides2by3 = 92,
	[OriginalName("SkillFormType_DirBothSides3by3")]
	SkillFormType_DirBothSides3by3 = 93,
	[OriginalName("SkillFormType_DirBothSides4by3")]
	SkillFormType_DirBothSides4by3 = 94,
	[OriginalName("SkillFormType_DirBothSides5by3")]
	SkillFormType_DirBothSides5by3 = 95,
	[OriginalName("SkillFormType_DirBothSides6by3")]
	SkillFormType_DirBothSides6by3 = 96,
	[OriginalName("SkillFormType_SevenStar")]
	SkillFormType_SevenStar = 97,
	[OriginalName("SkillFormType_Line1")]
	SkillFormType_Line1 = 98,
	[OriginalName("SkillFormType_GuardForm")]
	SkillFormType_GuardForm = 99,
	[OriginalName("SkillFormType_TargetDirFullLine")]
	SkillFormType_TargetDirFullLine = 100,
	[OriginalName("SkillFormType_Rhombus1to1")]
	SkillFormType_Rhombus1to1 = 101,
	[OriginalName("SkillFormType_Line5by5")]
	SkillFormType_Line5by5 = 102,
	[OriginalName("SkillFormType_Line1by3Include")]
	SkillFormType_Line1by3Include = 103,
	[OriginalName("SkillFormType_Line2by3Include")]
	SkillFormType_Line2by3Include = 104,
	[OriginalName("SkillFormType_Line3by3Include")]
	SkillFormType_Line3by3Include = 105,
	[OriginalName("SkillFormType_Line4by3Include")]
	SkillFormType_Line4by3Include = 106,
	[OriginalName("SkillFormType_Line5by3Include")]
	SkillFormType_Line5by3Include = 107,
	[OriginalName("SkillFormType_Line6by3Include")]
	SkillFormType_Line6by3Include = 108,
	[OriginalName("SkillFormType_Line7by3Include")]
	SkillFormType_Line7by3Include = 109,
	[OriginalName("SkillFormType_Vertical1")]
	SkillFormType_Vertical1 = 111,
	[OriginalName("SkillFormType_Vertical3")]
	SkillFormType_Vertical3 = 112,
	[OriginalName("SkillFormType_Vertical5")]
	SkillFormType_Vertical5 = 113,
	[OriginalName("SkillFormType_Vertical7")]
	SkillFormType_Vertical7 = 114,
	[OriginalName("SkillFormType_Vertical9")]
	SkillFormType_Vertical9 = 115,
	[OriginalName("SkillFormType_Parallel1")]
	SkillFormType_Parallel1 = 121,
	[OriginalName("SkillFormType_Parallel3")]
	SkillFormType_Parallel3 = 122,
	[OriginalName("SkillFormType_Parallel5")]
	SkillFormType_Parallel5 = 123,
	[OriginalName("SkillFormType_Parallel7")]
	SkillFormType_Parallel7 = 124,
	[OriginalName("SkillFormType_Parallel9")]
	SkillFormType_Parallel9 = 125,
	[OriginalName("SkillFormType_FanShaped1")]
	SkillFormType_FanShaped1 = 126,
	[OriginalName("SkillFormType_FanShaped2")]
	SkillFormType_FanShaped2 = 127,
	[OriginalName("SkillFormType_FanShaped3")]
	SkillFormType_FanShaped3 = 128,
	[OriginalName("SkillFormType_FanShaped4")]
	SkillFormType_FanShaped4 = 129,
	[OriginalName("SkillFormType_FanShaped5")]
	SkillFormType_FanShaped5 = 130,
	[OriginalName("SkillFormType_FanShaped6")]
	SkillFormType_FanShaped6 = 131,
	[OriginalName("SkillFormType_Cross1to1")]
	SkillFormType_Cross1to1 = 132,
	[OriginalName("SkillFormType_Cross1to2")]
	SkillFormType_Cross1to2 = 133,
	[OriginalName("SkillFormType_Cross1to3")]
	SkillFormType_Cross1to3 = 134,
	[OriginalName("SkillFormType_Cross1to4")]
	SkillFormType_Cross1to4 = 135,
	[OriginalName("SkillFormType_Cross1to5")]
	SkillFormType_Cross1to5 = 136,
	[OriginalName("SkillFormType_Cross1to6")]
	SkillFormType_Cross1to6 = 137,
	[OriginalName("SkillFormType_Cross1to7")]
	SkillFormType_Cross1to7 = 138,
	[OriginalName("SkillFormType_Line7by7")]
	SkillFormType_Line7by7 = 139,
	[OriginalName("SkillFormType_Cross2to7")]
	SkillFormType_Cross2to7 = 140,
	[OriginalName("SkillFormType_Cross2to8")]
	SkillFormType_Cross2to8 = 141,
	[OriginalName("SkillFormType_Cross2to9")]
	SkillFormType_Cross2to9 = 142,
	[OriginalName("SkillFormType_Line2")]
	SkillFormType_Line2 = 143,
	[OriginalName("SkillFormType_FanShaped7")]
	SkillFormType_FanShaped7 = 144,
	[OriginalName("SkillFormType_FanShaped8")]
	SkillFormType_FanShaped8 = 145,
	[OriginalName("SkillFormType_FanShaped9")]
	SkillFormType_FanShaped9 = 146,
	[OriginalName("SkillFormType_FanShaped10")]
	SkillFormType_FanShaped10 = 147,
	[OriginalName("SkillFormType_FanShaped11")]
	SkillFormType_FanShaped11 = 148,
	[OriginalName("SkillFormType_FanShaped12")]
	SkillFormType_FanShaped12 = 149,
	[OriginalName("SkillFormType_Rhombus0")]
	SkillFormType_Rhombus0 = 150,
	[OriginalName("SkillFormType_Diagonal1")]
	SkillFormType_Diagonal1 = 151,
	[OriginalName("SkillFormType_Diagonal2")]
	SkillFormType_Diagonal2 = 152,
	[OriginalName("SkillFormType_Diagonal3")]
	SkillFormType_Diagonal3 = 153,
	[OriginalName("SkillFormType_Diagonal4")]
	SkillFormType_Diagonal4 = 154,
	[OriginalName("SkillFormType_Diagonal5")]
	SkillFormType_Diagonal5 = 155,
	[OriginalName("SkillFormType_Trident1")]
	SkillFormType_Trident1 = 156,
	[OriginalName("SkillFormType_Trident2")]
	SkillFormType_Trident2 = 157,
	[OriginalName("SkillFormType_Trident3")]
	SkillFormType_Trident3 = 158,
	[OriginalName("SkillFormType_Trident4")]
	SkillFormType_Trident4 = 159,
	[OriginalName("SkillFormType_Trident5")]
	SkillFormType_Trident5 = 160,
	[OriginalName("SkillFormType_Trident6")]
	SkillFormType_Trident6 = 161,
	[OriginalName("SkillFormType_Trident7")]
	SkillFormType_Trident7 = 162,
	[OriginalName("SkillFormType_Trident8")]
	SkillFormType_Trident8 = 163,
	[OriginalName("SkillFormType_Trident9")]
	SkillFormType_Trident9 = 164,
	[OriginalName("SkillFormType_Diagonal6")]
	SkillFormType_Diagonal6 = 165,
	[OriginalName("SkillFormType_Diagonal7")]
	SkillFormType_Diagonal7 = 166,
	[OriginalName("SkillFormType_Diagonal8")]
	SkillFormType_Diagonal8 = 167,
	[OriginalName("SkillFormType_Diagonal9")]
	SkillFormType_Diagonal9 = 168,
	[OriginalName("SkillFormType_Line1by5Include")]
	SkillFormType_Line1by5Include = 169,
	[OriginalName("SkillFormType_Line2by5Include")]
	SkillFormType_Line2by5Include = 170,
	[OriginalName("SkillFormType_Line3by5Include")]
	SkillFormType_Line3by5Include = 171,
	[OriginalName("SkillFormType_Line4by5Include")]
	SkillFormType_Line4by5Include = 172,
	[OriginalName("SkillFormType_Line5by5Include")]
	SkillFormType_Line5by5Include = 173,
	[OriginalName("SkillFormType_Line6by5Include")]
	SkillFormType_Line6by5Include = 174,
	[OriginalName("SkillFormType_Line7by5Include")]
	SkillFormType_Line7by5Include = 175,
	[OriginalName("SkillFormType_Line1by3ExtraLogicLine1by1")]
	SkillFormType_Line1by3ExtraLogicLine1by1 = 176,
	[OriginalName("SkillFormType_Line2by3ExtraLogicLine2by1")]
	SkillFormType_Line2by3ExtraLogicLine2by1 = 177,
	[OriginalName("SkillFormType_Line6by3ExtraLogicLine6by1")]
	SkillFormType_Line6by3ExtraLogicLine6by1 = 178,
	[OriginalName("SkillFormType_Line7by3ExtraLogicLine7by1")]
	SkillFormType_Line7by3ExtraLogicLine7by1 = 179
}
