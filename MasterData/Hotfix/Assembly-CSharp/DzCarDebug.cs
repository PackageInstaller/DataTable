using System;
using System.Collections.Generic;
using UnityEngine;

public class DzCarDebug : DzMonoDebugBase<DzCarDebug>
{
	private static uint HKDDDDPPGNN;

	private static uint[] OAHAHLGDPLI;

	private static uint[] LFPIKKGJPHK;

	public uint carForwardId;

	public uint carBackId;

	private int EGKHJCDMFJB;

	private int IBEADHHMCJL = 700;

	private static uint PPKLEACKPHO;

	[SerializeField]
	private uint mCurPointId = PPKLEACKPHO;

	[SerializeField]
	private CKGMLKHKBNH mCurDzCarState;

	private BDMBBEEBBJP JNHDFCOGKHI;

	[SerializeField]
	private int x1 = 16;

	[SerializeField]
	private int y1 = 20;

	[SerializeField]
	private int x2 = 19;

	[SerializeField]
	private int y2 = 20;

	[SerializeField]
	private int x3 = 19;

	[SerializeField]
	private int y3 = 16;

	private int HLIKBOIBKHC;

	private void KDKFGNNBKAB()
	{
		DMAIBPDOCDD.HHDCINFCBBF.KDKFGNNBKAB(HLIKBOIBKHC);
	}

	private void GHFGBLAJOCO()
	{
		if (KNOHAFAPDHF.NEGECCCBBDE() != IBEADHHMCJL)
		{
			OAFCDALCGPN("1#AddBuff@9001@1");
			OAFCDALCGPN($"1#GMSetCarProperty@1005@{IBEADHHMCJL}");
		}
		else
		{
			OAFCDALCGPN("1#RmBuffByType@1@9001");
			OAFCDALCGPN($"1#GMSetCarProperty@1005@{KNOHAFAPDHF.PLFJJJEDOJD()}");
		}
	}

	public static void KHDNIEKDHFE(uint FPGCHBEENMA, uint OACODMDEKON)
	{
		HKDDDDPPGNN = FPGCHBEENMA;
		PPKLEACKPHO = OACODMDEKON;
		BOMAOJKJEJK dataById = LKPKEOCIFAI.HIHBPIONINF.GetDataById(OACODMDEKON, ignoreEmpty: true);
		if (dataById == null)
		{
			return;
		}
		List<uint> list = new List<uint>();
		string[] array = dataById.FOBJNGDGMON.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
		if (array != null && array.Length != 0)
		{
			string[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				string[] array3 = array2[i].Split(new char[1] { ':' }, StringSplitOptions.RemoveEmptyEntries);
				if (array3 != null && array3.Length != 0)
				{
					list.Add(uint.Parse(array3[0]));
				}
			}
		}
		OAHAHLGDPLI = list.ToArray();
		list.Clear();
		array = dataById.LDHAJNLDGHF.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
		if (array != null && array.Length != 0)
		{
			string[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				string[] array4 = array2[i].Split(new char[1] { ':' }, StringSplitOptions.RemoveEmptyEntries);
				if (array4 != null && array4.Length != 0)
				{
					list.Add(uint.Parse(array4[0]));
				}
			}
		}
		LFPIKKGJPHK = list.ToArray();
	}

	public override string NFOHNMBCPAM()
	{
		return "暗区矿车工具";
	}

	private void GIMEKBMDIPB()
	{
		if (carForwardId != 0)
		{
			OAFCDALCGPN($"2#GmAddCarPath@{carForwardId}");
		}
	}

	private void GADILFPNDLF()
	{
		if (carBackId != 0)
		{
			OAFCDALCGPN($"2#GmAddCarPath@{carBackId}");
		}
	}

	private void FPEFBOPOHJM()
	{
		NCNLJOAEJGK item = DKJAJHIHMBN.CHOCBICLEMN(x1, y1);
		NCNLJOAEJGK item2 = DKJAJHIHMBN.CHOCBICLEMN(x2, y2);
		NCNLJOAEJGK item3 = DKJAJHIHMBN.CHOCBICLEMN(x3, y3);
		HLIKBOIBKHC = DMAIBPDOCDD.HHDCINFCBBF.FPEFBOPOHJM(new List<NCNLJOAEJGK> { item, item2, item3 });
	}

	private void FixedUpdate()
	{
		if (DMAIBPDOCDD.LJDOEGJAKGD != null && JNHDFCOGKHI == null && DMAIBPDOCDD.LJDOEGJAKGD.HBDBLNDHGOA(HKDDDDPPGNN, out JNHDFCOGKHI))
		{
			mCurDzCarState = (CKGMLKHKBNH)JNHDFCOGKHI.JJBHJHOIKJJ.JLEPJJLANJG;
		}
	}
}
