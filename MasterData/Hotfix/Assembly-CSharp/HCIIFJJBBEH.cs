using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using GF2.Data;
using GF2.FixedMath;

[DefaultMember("Item")]
public class HCIIFJJBBEH : BJDMBPPFJHO
{
	private Dictionary<DevelopProperty, int> CLOEEMKPGFH;

	// C# has no syntax for parameterized property 'BBIPLPPPFFN'.
	public int JOKJKBCBJAG(DevelopProperty JJHIEGJDPCP, bool GMBJCDEDILC = false)
	{
		if (CLOEEMKPGFH.TryGetValue(JJHIEGJDPCP, out var value))
		{
			return value;
		}
		return 0;
	}

	public void HPBNKJPDKIC(DevelopProperty JJHIEGJDPCP, [Optional][DefaultParameterValue(false)] bool GMBJCDEDILC, int IMBDBDFDNLH)
	{
		CLOEEMKPGFH.set_Item(JJHIEGJDPCP, value);
	}

	protected bool DOFOPJEHKAC(DevelopProperty LOFOELMBDBM, int IMBDBDFDNLH)
	{
		if (!LEHHGPEGIBF(LOFOELMBDBM))
		{
			return false;
		}
		DevelopProperty developProperty = LOFOELMBDBM.HLGMFMIOKEB();
		if (developProperty != DevelopProperty.None)
		{
			if (IMBDBDFDNLH > CLOEEMKPGFH.get_Item(LOFOELMBDBM))
			{
				CLOEEMKPGFH.get_Item(developProperty) += Math.Abs(IMBDBDFDNLH - CLOEEMKPGFH.get_Item(LOFOELMBDBM));
			}
			else if (IMBDBDFDNLH < CLOEEMKPGFH.get_Item(LOFOELMBDBM))
			{
				if (CLOEEMKPGFH.get_Item(developProperty) > Math.Abs(CLOEEMKPGFH.get_Item(LOFOELMBDBM) - IMBDBDFDNLH))
				{
					CLOEEMKPGFH.get_Item(developProperty) -= Math.Abs(CLOEEMKPGFH.get_Item(LOFOELMBDBM) - IMBDBDFDNLH);
				}
				else if (developProperty == DevelopProperty.Hp)
				{
					CLOEEMKPGFH.set_Item(developProperty, 1);
				}
				else
				{
					CLOEEMKPGFH.set_Item(developProperty, 0);
				}
			}
		}
		CLOEEMKPGFH.set_Item(LOFOELMBDBM, IMBDBDFDNLH);
		return true;
	}

	public void EIPBEKLBCHN(EnemyBalanceData BIJBLMIOGLL)
	{
		string[] names = Enum.GetNames(typeof(DevelopProperty));
		foreach (string text in names)
		{
			DevelopProperty developProperty = text.FGGNFGFHFCG();
			if (developProperty.ODMCIJPMCAJ())
			{
				int num = fix64.BJIFBIPMJDG(fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(this.JOKJKBCBJAG(developProperty, true)), fix64.PFGINIDOEPH(fix64.One, fix64.EPKDOJLJKKD(BIJBLMIOGLL.GetPropertyValue(text), fix64.EN3)))).MOKLNBFLMFP();
				DevelopProperty developProperty2 = text.FGGNFGFHFCG();
				DOFOPJEHKAC(developProperty2, num);
				CLOEEMKPGFH.set_Item(developProperty2, num);
			}
		}
	}

	public void BGGDEANBEIC(int AIGHFDINNGE)
	{
		if (AIGHFDINNGE != 0)
		{
			HAIINOBKBPL dataById = LKPKEOCIFAI.PNHEJAMCOPJ.GetDataById(AIGHFDINNGE);
			if (dataById != null)
			{
				NEMDFPJAJGM(DevelopProperty.MaxHp, dataById.DDEPLGFNFGK, dataById.IJIMOBLPHDH);
				NEMDFPJAJGM(DevelopProperty.Pow, dataById.KOAFIDMDAAA, dataById.GMICMODELOK);
				NEMDFPJAJGM(DevelopProperty.ShieldArmor, dataById.INAEBLEEBBN, dataById.PDMACIACABJ);
				NEMDFPJAJGM(DevelopProperty.MaxWillValue, dataById.AKPJHAHNFCM, dataById.OHJBHALLNIG);
				NEMDFPJAJGM(DevelopProperty.SuppressValue, dataById.BFPOHIEOIDK, dataById.HAMLMALCHCG);
				NEMDFPJAJGM(DevelopProperty.Crit, dataById.AACONAHPLPK, dataById.AILOGGOBHIP);
				NEMDFPJAJGM(DevelopProperty.CritMult, dataById.DOGEMBBOJPO, dataById.IMNAHCDMCGI);
				NEMDFPJAJGM(DevelopProperty.MaxAp, dataById.NEKKCBLJAEP, dataById.BHLPALPFCBJ);
			}
		}
	}

	protected bool LEHHGPEGIBF(DevelopProperty LOFOELMBDBM)
	{
		bool result = false;
		switch (LOFOELMBDBM)
		{
		case DevelopProperty.MaxHp:
		case DevelopProperty.MaxAp:
		case DevelopProperty.MaxWillValue:
		case DevelopProperty.MaxPotential:
			result = true;
			break;
		}
		return result;
	}

	private void NEMDFPJAJGM(DevelopProperty EFKLPICPEEE, uint PAPJDGEPNMB, string IMBDBDFDNLH)
	{
		if (PAPJDGEPNMB != 0)
		{
			int value = CPECNGGHBHD(EFKLPICPEEE, (int)PAPJDGEPNMB, int.Parse(IMBDBDFDNLH));
			CLOEEMKPGFH.set_Item(EFKLPICPEEE, value);
		}
	}

	private void BJGPCFPBJCB(uint MJEBCJIFIGA, uint JJDBINEHHEK)
	{
		JDKDNHKCDMF jDKDNHKCDMF = LKPKEOCIFAI.DMEFAEJNMPN(MJEBCJIFIGA, (int)JJDBINEHHEK);
		if (jDKDNHKCDMF == null)
		{
			NKPCJIMOOLG.HCACLDKOOCC($"错误！levelPropertyData表中未找到groupID为{MJEBCJIFIGA}，level为{JJDBINEHHEK}的数据");
			return;
		}
		PropertyData dataById = LKPKEOCIFAI.HKCMNDLFBLG.GetDataById(jDKDNHKCDMF.FOFDDIEMHCJ);
		if (dataById == null)
		{
			NKPCJIMOOLG.HCACLDKOOCC($"错误！PropertyData表中未找到{jDKDNHKCDMF.FOFDDIEMHCJ} levelPropertyData表id = {jDKDNHKCDMF.IHCHOJFOAAJ}");
		}
		DevelopProperty[] array = NALGPDJGEOG.OPFBNANPLAJ;
		foreach (DevelopProperty developProperty in array)
		{
			if (developProperty.ODMCIJPMCAJ())
			{
				CLOEEMKPGFH.set_Item(developProperty, dataById.NDJKIMIILAN(developProperty));
			}
		}
	}

	public HCIIFJJBBEH()
	{
		CLOEEMKPGFH = new Dictionary<DevelopProperty, int>();
	}

	public HCIIFJJBBEH(uint MJEBCJIFIGA, uint JJDBINEHHEK)
	{
		CLOEEMKPGFH = new Dictionary<DevelopProperty, int>();
		BJGPCFPBJCB(MJEBCJIFIGA, JJDBINEHHEK);
	}

	protected int CPECNGGHBHD(DevelopProperty EFKLPICPEEE, int PAPJDGEPNMB, int IMBDBDFDNLH)
	{
		int num = this.JOKJKBCBJAG(EFKLPICPEEE, true);
		switch (PAPJDGEPNMB)
		{
		case 1:
			num = (int)((float)num * (1f + (float)IMBDBDFDNLH * 1f / 1000f));
			break;
		case 2:
			num += IMBDBDFDNLH;
			break;
		case 3:
			num = IMBDBDFDNLH;
			break;
		}
		return num;
	}
}
