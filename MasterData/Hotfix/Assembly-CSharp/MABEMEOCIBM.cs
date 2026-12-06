using System;
using System.IO;
using UnityEngine;

public static class MABEMEOCIBM
{
	internal static void NGNABNNGOAK(this BinaryReader HGFPPIHHEPK, RectTransform AJCPPGBMDJO)
	{
		HGFPPIHHEPK.LIGABNLFMNB(AJCPPGBMDJO);
		AJCPPGBMDJO.anchoredPosition3D = HGFPPIHHEPK.JMOCMOCCFMM();
		AJCPPGBMDJO.anchorMin = HGFPPIHHEPK.FEOINEDCLPI();
		AJCPPGBMDJO.anchorMax = HGFPPIHHEPK.FEOINEDCLPI();
		AJCPPGBMDJO.sizeDelta = HGFPPIHHEPK.FEOINEDCLPI();
		AJCPPGBMDJO.pivot = HGFPPIHHEPK.FEOINEDCLPI();
	}

	public static void KKOFLOEDLCF(this BinaryWriter AIHOMIDFEJF, Vector4 KABIAPCDDHC)
	{
		AIHOMIDFEJF.Write(KABIAPCDDHC.x);
		AIHOMIDFEJF.Write(KABIAPCDDHC.y);
		AIHOMIDFEJF.Write(KABIAPCDDHC.z);
		AIHOMIDFEJF.Write(KABIAPCDDHC.w);
	}

	public static Vector3 JMOCMOCCFMM(this BinaryReader HGFPPIHHEPK)
	{
		return new Vector3(HGFPPIHHEPK.ReadSingle(), HGFPPIHHEPK.ReadSingle(), HGFPPIHHEPK.ReadSingle());
	}

	public static Bounds APLDIAPEICH(this BinaryReader HGFPPIHHEPK)
	{
		return new Bounds(HGFPPIHHEPK.JMOCMOCCFMM(), HGFPPIHHEPK.JMOCMOCCFMM());
	}

	public static void KKOFLOEDLCF(this BinaryWriter AIHOMIDFEJF, Vector3 KABIAPCDDHC)
	{
		AIHOMIDFEJF.Write(KABIAPCDDHC.x);
		AIHOMIDFEJF.Write(KABIAPCDDHC.y);
		AIHOMIDFEJF.Write(KABIAPCDDHC.z);
	}

	public static void KKOFLOEDLCF(this BinaryWriter AIHOMIDFEJF, Color DEMILDDLMBN)
	{
		AIHOMIDFEJF.Write(DEMILDDLMBN.r);
		AIHOMIDFEJF.Write(DEMILDDLMBN.g);
		AIHOMIDFEJF.Write(DEMILDDLMBN.b);
		AIHOMIDFEJF.Write(DEMILDDLMBN.a);
	}

	public static void DDMIGMGFADP(this BinaryWriter AIHOMIDFEJF, byte[] CBGJPGEAHKH)
	{
		AIHOMIDFEJF.Write(CBGJPGEAHKH.Length);
		AIHOMIDFEJF.Write(CBGJPGEAHKH);
	}

	public static void LIGABNLFMNB(this BinaryReader HGFPPIHHEPK, Transform PPJGFEAOAKE)
	{
		PPJGFEAOAKE.localPosition = HGFPPIHHEPK.JMOCMOCCFMM();
		PPJGFEAOAKE.localEulerAngles = HGFPPIHHEPK.JMOCMOCCFMM();
		PPJGFEAOAKE.localScale = HGFPPIHHEPK.JMOCMOCCFMM();
	}

	public static void FEKDJHCCJDG(this BinaryWriter AIHOMIDFEJF, RectTransform AJCPPGBMDJO)
	{
		AIHOMIDFEJF.AOGJODHANIM(AJCPPGBMDJO);
		AIHOMIDFEJF.KKOFLOEDLCF(AJCPPGBMDJO.anchoredPosition3D);
		AIHOMIDFEJF.KKOFLOEDLCF(AJCPPGBMDJO.anchorMin);
		AIHOMIDFEJF.KKOFLOEDLCF(AJCPPGBMDJO.anchorMax);
		AIHOMIDFEJF.KKOFLOEDLCF(AJCPPGBMDJO.sizeDelta);
		AIHOMIDFEJF.KKOFLOEDLCF(AJCPPGBMDJO.pivot);
	}

	public static Quaternion LBKGPOFDFFI(this BinaryReader HGFPPIHHEPK)
	{
		return new Quaternion(HGFPPIHHEPK.ReadSingle(), HGFPPIHHEPK.ReadSingle(), HGFPPIHHEPK.ReadSingle(), HGFPPIHHEPK.ReadSingle());
	}

	public static byte[] LLINGPAECFD(this BinaryReader HGFPPIHHEPK)
	{
		return HGFPPIHHEPK.ReadBytes(HGFPPIHHEPK.ReadInt32());
	}

	public static void KKOFLOEDLCF(this BinaryWriter AIHOMIDFEJF, AnimationCurve FBPBBENCMPA)
	{
		if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public static void KKOFLOEDLCF(this BinaryWriter AIHOMIDFEJF, Quaternion POBNEHJCFBH)
	{
		AIHOMIDFEJF.Write(POBNEHJCFBH.x);
		AIHOMIDFEJF.Write(POBNEHJCFBH.y);
		AIHOMIDFEJF.Write(POBNEHJCFBH.z);
		AIHOMIDFEJF.Write(POBNEHJCFBH.w);
	}

	public static Rect IJBKKGJJJNP(this BinaryReader HGFPPIHHEPK)
	{
		return new Rect(HGFPPIHHEPK.ReadSingle(), HGFPPIHHEPK.ReadSingle(), HGFPPIHHEPK.ReadSingle(), HGFPPIHHEPK.ReadSingle());
	}

	public static void MIMFDCFFGOB(this BinaryReader HGFPPIHHEPK, object BPNAMLNEDMJ)
	{
		JsonUtility.FromJsonOverwrite(HGFPPIHHEPK.ReadString(), BPNAMLNEDMJ);
	}

	public static Color OLKEBEHNOBI(this BinaryReader HGFPPIHHEPK)
	{
		return new Color(HGFPPIHHEPK.ReadSingle(), HGFPPIHHEPK.ReadSingle(), HGFPPIHHEPK.ReadSingle(), HGFPPIHHEPK.ReadSingle());
	}

	public static Vector4 NHMAALCLJBH(this BinaryReader HGFPPIHHEPK)
	{
		return new Vector4(HGFPPIHHEPK.ReadSingle(), HGFPPIHHEPK.ReadSingle(), HGFPPIHHEPK.ReadSingle(), HGFPPIHHEPK.ReadSingle());
	}

	public static void KKOFLOEDLCF(this BinaryWriter AIHOMIDFEJF, Bounds DFADCJIPDON)
	{
		AIHOMIDFEJF.KKOFLOEDLCF(DFADCJIPDON.center);
		AIHOMIDFEJF.KKOFLOEDLCF(DFADCJIPDON.size);
	}

	public static void DDMIGMGFADP(this BinaryWriter AIHOMIDFEJF, Action<BinaryWriter> GNIKHAICFGD)
	{
		long position = AIHOMIDFEJF.BaseStream.Position;
		AIHOMIDFEJF.BaseStream.Position += 4L;
		GNIKHAICFGD(AIHOMIDFEJF);
		long position2 = AIHOMIDFEJF.BaseStream.Position;
		int value = (int)(position2 - position - 4);
		AIHOMIDFEJF.BaseStream.Position = position;
		AIHOMIDFEJF.Write(value);
		AIHOMIDFEJF.BaseStream.Position = position2;
	}

	public static void CJAEJFMBMKB(this BinaryWriter AIHOMIDFEJF, object BPNAMLNEDMJ)
	{
		AIHOMIDFEJF.Write(JsonUtility.ToJson(BPNAMLNEDMJ));
	}

	public static void AOGJODHANIM(this BinaryWriter AIHOMIDFEJF, Transform PPJGFEAOAKE)
	{
		AIHOMIDFEJF.KKOFLOEDLCF(PPJGFEAOAKE.localPosition);
		AIHOMIDFEJF.KKOFLOEDLCF(PPJGFEAOAKE.localEulerAngles);
		AIHOMIDFEJF.KKOFLOEDLCF(PPJGFEAOAKE.localScale);
	}

	public static void LLINGPAECFD(this BinaryReader HGFPPIHHEPK, Action<BinaryReader> EOBPBNHGDDO)
	{
		long position = HGFPPIHHEPK.BaseStream.Position;
		int num = HGFPPIHHEPK.ReadInt32();
		long num2 = position + 4 + num;
		bool flag = false;
		try
		{
			EOBPBNHGDDO(HGFPPIHHEPK);
			flag = HGFPPIHHEPK.BaseStream.Position != num2;
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.Message);
			flag = true;
		}
		if (flag)
		{
			Debug.LogError("Read Buffer Size Error");
			HGFPPIHHEPK.BaseStream.Position = num2;
		}
	}

	public static void KKOFLOEDLCF(this BinaryWriter AIHOMIDFEJF, Vector2 KABIAPCDDHC)
	{
		AIHOMIDFEJF.Write(KABIAPCDDHC.x);
		AIHOMIDFEJF.Write(KABIAPCDDHC.y);
	}

	public static Vector2 FEOINEDCLPI(this BinaryReader HGFPPIHHEPK)
	{
		return new Vector2(HGFPPIHHEPK.ReadSingle(), HGFPPIHHEPK.ReadSingle());
	}

	public static void KKOFLOEDLCF(this BinaryWriter AIHOMIDFEJF, Rect ODKMBEEDKME)
	{
		AIHOMIDFEJF.Write(ODKMBEEDKME.xMin);
		AIHOMIDFEJF.Write(ODKMBEEDKME.yMin);
		AIHOMIDFEJF.Write(ODKMBEEDKME.width);
		AIHOMIDFEJF.Write(ODKMBEEDKME.height);
	}

	public static void KENEAECJMIJ(this BinaryReader HGFPPIHHEPK)
	{
		int num = HGFPPIHHEPK.ReadInt32();
		HGFPPIHHEPK.BaseStream.Position += num;
	}
}
