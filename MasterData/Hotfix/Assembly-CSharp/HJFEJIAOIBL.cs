using System.Collections.Generic;

public class HJFEJIAOIBL
{
	public enum KICBNCCJMBF
	{
		Settlement,
		InBattle,
		OutBattle
	}

	public struct JGBILIJAMDJ
	{
		public uint BAKDNDAAMGE;

		public Dictionary<uint, uint> EDJPIHLJLOO;

		public Dictionary<uint, bool> BOCLMPOPODO;
	}

	public readonly KICBNCCJMBF GJGHCBJJOJK;

	public readonly LCDPPDDNNMK JLCICGGIDIK;

	public readonly uint IAKGCPIIGDE;

	public readonly uint KOGEDNIBIGD;

	public readonly uint PNCABKDACKB;

	public readonly JGBILIJAMDJ? MCJHJKHKFPA;

	public HJFEJIAOIBL(int ACDPPKFBGHE, LCDPPDDNNMK LCENGOIFPEB, uint DONIJOKCEHD, uint AABOHNOOMCM, JGBILIJAMDJ? HDOOMKEBMAM = null)
	{
		GJGHCBJJOJK = (KICBNCCJMBF)ACDPPKFBGHE;
		JLCICGGIDIK = LCENGOIFPEB;
		IAKGCPIIGDE = DONIJOKCEHD;
		PNCABKDACKB = AABOHNOOMCM;
		KOGEDNIBIGD = LKPKEOCIFAI.GLBHINEALKO.GetDataById(AABOHNOOMCM).BJHCINKIEBB;
		MCJHJKHKFPA = HDOOMKEBMAM;
	}
}
