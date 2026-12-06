using System;
using System.Collections.Generic;
using CommonFrameWork;

public class EPDEPFDGKEI
{
	public const string HIAHOBENJHB = "MM/dd HH:mm";

	private List<OIJFLKHENML> CILJOICPMNN;

	private List<OIJFLKHENML> BKMEMODLIKP;

	private PPFOGGEBJNC HFGFEOFOJDP;

	public PPFOGGEBJNC JKBFIAPPDKF => HFGFEOFOJDP;

	public uint CNDOPKAALBE
	{
		get
		{
			if (HFGFEOFOJDP != null)
			{
				return HFGFEOFOJDP.IHCHOJFOAAJ;
			}
			return 0u;
		}
	}

	public uint MBLMHLDEJFD => HFGFEOFOJDP.HJIEKEMOAPE;

	public uint KEAADGMADJC => HFGFEOFOJDP.LEEOJJADBJO;

	public long HADLJHNHFNC => HFGFEOFOJDP.BJHIGAPDGBP;

	public string MOLMKCBPIAH
	{
		get
		{
			if (HFGFEOFOJDP != null)
			{
				return JPKBLHJDOAI.MEKONCAOKFG(HFGFEOFOJDP.LOFOELMBDBM);
			}
			return string.Empty;
		}
	}

	public long OBLPBDEBDOB => HFGFEOFOJDP.OLFFCCHBKAN;

	public long AHGFAHBBNPN => HFGFEOFOJDP.OLHCEDOOEKK;

	public string GKAJGGPDEPI => new DateTime(1970, 1, 1, 0, 0, 0).AddSeconds(OBLPBDEBDOB).ToString("MM/dd HH:mm");

	public string CIHOBLAFLGL => new DateTime(1970, 1, 1, 0, 0, 0).AddSeconds(AHGFAHBBNPN).ToString("MM/dd HH:mm");

	public string DAJJDBCIHGN
	{
		get
		{
			DateTime dateTime = new DateTime(1970, 1, 1);
			TimeSpan timeSpan = DateTime.UtcNow - dateTime;
			TimeSpan timeSpan2 = TimeSpan.FromSeconds((double)AHGFAHBBNPN - timeSpan.TotalSeconds - (double)PlatInfoConfig.TimeZoneDelta);
			int days = timeSpan2.Days;
			int hours = timeSpan2.Hours;
			_ = timeSpan2.Minutes;
			_ = timeSpan2.Seconds;
			if (days < 0)
			{
				return string.Empty;
			}
			return $"剩余时间：{days}天{hours}小时";
		}
	}

	public uint AMHINKGEENA => Singleton<HAICIEFCEOB>.Instance.HCLDIJKILLJ(HFGFEOFOJDP.IHCHOJFOAAJ);

	public bool CPFDFBDLDFF
	{
		get
		{
			uint num = Singleton<HAICIEFCEOB>.Instance.PGBAGBPBCHP(HFGFEOFOJDP.IHCHOJFOAAJ);
			if (HFGFEOFOJDP.GGEOOOHMANB != 0)
			{
				return HFGFEOFOJDP.GGEOOOHMANB > num;
			}
			return true;
		}
	}

	public string FFIJJHHEPPH
	{
		get
		{
			DateTime dateTime = new DateTime(1970, 1, 1);
			TimeSpan timeSpan = DateTime.UtcNow - dateTime;
			TimeSpan timeSpan2 = TimeSpan.FromSeconds((double)AHGFAHBBNPN - timeSpan.TotalSeconds - (double)PlatInfoConfig.TimeZoneDelta);
			int days = timeSpan2.Days;
			int hours = timeSpan2.Hours;
			int minutes = timeSpan2.Minutes;
			_ = timeSpan2.Seconds;
			if (days >= 1)
			{
				return "剩余" + (days + 1) + "天";
			}
			if (days < 1 && hours >= 1)
			{
				return "剩余" + (hours + 1) + "小时";
			}
			if (hours < 1)
			{
				return "剩余" + (minutes + 1) + "分钟";
			}
			return string.Empty;
		}
	}

	public string CPPDKACFDPM => JPKBLHJDOAI.MEKONCAOKFG(HFGFEOFOJDP.CPPDKACFDPM);

	public string GANHIELKIFP => HFGFEOFOJDP.GANHIELKIFP.Replace("\\t", "\t").Replace("\\n", "\n");

	public Dictionary<uint, float> OHHPIBLJCFC
	{
		get
		{
			Dictionary<uint, float> dictionary = new Dictionary<uint, float>();
			if (string.IsNullOrEmpty(HFGFEOFOJDP.EONPFNPAFGI))
			{
				return dictionary;
			}
			string[] array = HFGFEOFOJDP.EONPFNPAFGI.Replace(";", "").Split(FOLNGIKNDAM.DLOCGCPIOLD);
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split(FOLNGIKNDAM.JCPGMGCIBNJ);
				uint key = uint.Parse(array2[0]);
				float value = float.Parse(array2[1]);
				dictionary.set_Item(key, value);
			}
			return dictionary;
		}
	}

	public string IFNONMEJKOE
	{
		get
		{
			if (HFGFEOFOJDP != null)
			{
				return HFGFEOFOJDP.BOMCFIJHLCF;
			}
			return string.Empty;
		}
	}

	public long OLFFCCHBKAN
	{
		get
		{
			if (HFGFEOFOJDP != null)
			{
				return HFGFEOFOJDP.ACFFDNHHDGH;
			}
			return 0L;
		}
	}

	public long OLHCEDOOEKK
	{
		get
		{
			if (HFGFEOFOJDP != null)
			{
				return HFGFEOFOJDP.GINCOJIAGKC;
			}
			return 0L;
		}
	}

	public uint JNEHDFNPICI
	{
		get
		{
			if (HFGFEOFOJDP != null && HFGFEOFOJDP.MCMELFEKIFB != "")
			{
				return uint.Parse(HFGFEOFOJDP.MCMELFEKIFB);
			}
			return 0u;
		}
	}

	public uint FCFICLIHHCC
	{
		get
		{
			if (HFGFEOFOJDP != null && HFGFEOFOJDP.GKHPHAGLAGF != "")
			{
				return uint.Parse(HFGFEOFOJDP.GKHPHAGLAGF.Split(',')[0].Split(':')[1]);
			}
			return 0u;
		}
	}

	public uint[] JLFPEAMMFNP
	{
		get
		{
			uint[] array = new uint[2];
			if (HFGFEOFOJDP != null)
			{
				array[0] = HFGFEOFOJDP.KOCJHLDNGOA[0];
				array[1] = HFGFEOFOJDP.KOCJHLDNGOA[1];
			}
			return array;
		}
	}

	public string FJMAKMNILDC
	{
		get
		{
			if (HFGFEOFOJDP != null)
			{
				return JPKBLHJDOAI.MEKONCAOKFG(HFGFEOFOJDP.KHMNMNLBEMB);
			}
			return string.Empty;
		}
	}

	public string NGJGPIPFKIA
	{
		get
		{
			if (HFGFEOFOJDP != null)
			{
				return HFGFEOFOJDP.GKGBOLBIGLJ;
			}
			return string.Empty;
		}
	}

	public string HBCDMJGECOA
	{
		get
		{
			if (HFGFEOFOJDP != null)
			{
				return HFGFEOFOJDP.JJJCIPHCKHN;
			}
			return string.Empty;
		}
	}

	public bool DDHBKOMBKBJ
	{
		get
		{
			if (HFGFEOFOJDP != null)
			{
				return HFGFEOFOJDP.PAPJDGEPNMB == 1;
			}
			return true;
		}
	}

	public int NLCEOGLCJCH
	{
		get
		{
			if (HFGFEOFOJDP != null)
			{
				return HFGFEOFOJDP.PAPJDGEPNMB;
			}
			return -1;
		}
	}

	public uint GMBBBCJOBAB
	{
		get
		{
			if (HFGFEOFOJDP != null)
			{
				return HFGFEOFOJDP.GGEOOOHMANB;
			}
			return 0u;
		}
	}

	public List<OIJFLKHENML> DCHDPKGGAIH
	{
		get
		{
			if (HFGFEOFOJDP != null && CILJOICPMNN == null)
			{
				CILJOICPMNN = new List<OIJFLKHENML>(HFGFEOFOJDP.PKAOJLPPMII.Count);
				foreach (uint item in HFGFEOFOJDP.PKAOJLPPMII)
				{
					CILJOICPMNN.Add(HOMJKCMHFCE.OMFPOKKFHHO(item));
				}
			}
			return CILJOICPMNN;
		}
	}

	public List<OIJFLKHENML> BKABJCBFOLK
	{
		get
		{
			if (HFGFEOFOJDP != null && BKMEMODLIKP == null)
			{
				BKMEMODLIKP = new List<OIJFLKHENML>(HFGFEOFOJDP.DIAMALIEHCN.Count);
				foreach (uint item in HFGFEOFOJDP.DIAMALIEHCN)
				{
					BKMEMODLIKP.Add(HOMJKCMHFCE.OMFPOKKFHHO(item));
				}
			}
			return BKMEMODLIKP;
		}
	}

	public uint EJINJNLEOFD
	{
		get
		{
			if (HFGFEOFOJDP != null)
			{
				return HFGFEOFOJDP.CKGCAOMHEGM;
			}
			return 0u;
		}
	}

	public EPDEPFDGKEI(int IHCHOJFOAAJ)
	{
		HFGFEOFOJDP = HOMJKCMHFCE.LEODJLJAABK(IHCHOJFOAAJ);
	}

	public EPDEPFDGKEI()
	{
		HFGFEOFOJDP = HOMJKCMHFCE.LEODJLJAABK(1L);
	}
}
