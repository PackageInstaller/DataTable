using System;
using System.Collections.Generic;
using System.Linq;
using LogEngine;
using UnityEngine;

public class ALMDPHINCBM
{
	public const string HIAHOBENJHB = "yyyy.MM.dd";

	public bool HJJDJGBFOGA;

	private AACKFODDAAE CDBAEONCJFH;

	private BIPIHHMNNAA HCBKCFGMCJA;

	private DKBBELAICIO DMNBKAIOEOD;

	public AACKFODDAAE DOFHAFPMKOG => CDBAEONCJFH;

	public BIPIHHMNNAA IOCNFGLPKME => HCBKCFGMCJA;

	public long IHCHOJFOAAJ => CDBAEONCJFH.BJHIGAPDGBP;

	public sbyte PAPJDGEPNMB => (sbyte)CDBAEONCJFH.NLCEOGLCJCH;

	public int HCMGLKPJBFK => (int)CDBAEONCJFH.AANGJHHACCO;

	public string FGEANDDHBBM => FMEBJNOIILL.EMBLPBIDCMJ(this);

	public DKBBELAICIO BJMKEJKHGHK
	{
		get
		{
			return DMNBKAIOEOD;
		}
		set
		{
			DMNBKAIOEOD = value;
		}
	}

	public string GIMFCCCJFAN
	{
		get
		{
			if (HCMGLKPJBFK != 0 && CDBAEONCJFH.NLCEOGLCJCH != MACHNDJCPKC.SystemGroup)
			{
				return JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.IPJGBPODAAI.GetDataById(uint.Parse(HCBKCFGMCJA.GIMFCCCJFAN)).LOFOELMBDBM);
			}
			if (!CDBAEONCJFH.DIBPOBMLOMN.Equals(string.Empty))
			{
				return CDBAEONCJFH.DIBPOBMLOMN;
			}
			if (CDBAEONCJFH.PGLIFEADPLM != 0)
			{
				return JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.IPJGBPODAAI.GetDataById(CDBAEONCJFH.PGLIFEADPLM).LOFOELMBDBM);
			}
			return "";
		}
	}

	public string FCMKJABEDAA => FMEBJNOIILL.IGKPPHCOPJM(this);

	public IHOGLENNNDM FMEBJNOIILL => OMIGGIJIPEG.JOKIFFFNFEJ(this);

	public string IKJBDDAKEGL => "[Obsolete字段]";

	public string[] IHOHLPGMLLH => CDBAEONCJFH.MGFILLAGFJK.ToArray();

	public sbyte DGHKDPIENPC
	{
		get
		{
			if (!CDBAEONCJFH.DIIELFEDCEA)
			{
				return 0;
			}
			return 1;
		}
		set
		{
			CDBAEONCJFH.DIIELFEDCEA = value == 1;
		}
	}

	public sbyte JAOENJACNJC
	{
		get
		{
			if (!CDBAEONCJFH.AKOLJNEPNDO)
			{
				return 0;
			}
			return 1;
		}
		set
		{
			CDBAEONCJFH.AKOLJNEPNDO = ((NOPGNEDPOFJ && value == 1) ? true : false);
		}
	}

	public long GICCEAMIJOO => CDBAEONCJFH.DNKNKPIAHHK;

	public long BIDGPANPFIJ => CDBAEONCJFH.FHDHKCANPLA;

	public string FCPIKHKANKK => HCBKCFGMCJA.FCPIKHKANKK;

	public int DIKIBEMMLJP => HCBKCFGMCJA.DIKIBEMMLJP;

	public string FJJMILBBPKG
	{
		get
		{
			if (HCBKCFGMCJA == null)
			{
				return string.Empty;
			}
			return HCBKCFGMCJA.CHLNGMOCKIA;
		}
	}

	public string LLAJEFFFNCD => DKPKAKAEJLO.ODOGCFLNIEM(GICCEAMIJOO).ToString("yyyy.MM.dd");

	public bool PKOEKOJIIGL => CDBAEONCJFH.EIPOJCHHEAN == HLGKKHKENHK.Join;

	public bool PGBLDKNGFDJ => CDBAEONCJFH.EIPOJCHHEAN == HLGKKHKENHK.Survey;

	public string CACOKALFJDF
	{
		get
		{
			if (BIDGPANPFIJ == 19999999999L)
			{
				return null;
			}
			uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			TimeSpan timeSpan = TimeSpan.FromSeconds(BIDGPANPFIJ - num);
			int days = timeSpan.Days;
			int hours = timeSpan.Hours;
			int minutes = timeSpan.Minutes;
			int seconds = timeSpan.Seconds;
			if (days >= 1)
			{
				return HOMJKCMHFCE.OEFJKLGKDEC(600005, days);
			}
			if (hours >= 1)
			{
				return HOMJKCMHFCE.OEFJKLGKDEC(600006, hours);
			}
			if (minutes >= 1)
			{
				return HOMJKCMHFCE.OEFJKLGKDEC(600007, minutes);
			}
			if (seconds > 0)
			{
				return HOMJKCMHFCE.OEFJKLGKDEC(600008, seconds);
			}
			return HOMJKCMHFCE.OEFJKLGKDEC(260028);
		}
	}

	public bool COICNIOPOCG
	{
		get
		{
			if (LCHOCBLOBMK())
			{
				return false;
			}
			uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			if (BIDGPANPFIJ - num <= 0)
			{
				return true;
			}
			return false;
		}
	}

	public uint IADFMFAGADN => CDBAEONCJFH.PLJCADJHJBA;

	public bool NOPGNEDPOFJ
	{
		get
		{
			if (CDBAEONCJFH.PLJCADJHJBA == 0)
			{
				return false;
			}
			return true;
		}
	}

	public bool MDKPJFNHADN
	{
		get
		{
			if (HCBKCFGMCJA == null)
			{
				return false;
			}
			if (HCBKCFGMCJA.FCPIKHKANKK.Equals(string.Empty))
			{
				return false;
			}
			return true;
		}
	}

	public Dictionary<long, int> DJPDHKHDOJD
	{
		get
		{
			Dictionary<long, int> dictionary = new Dictionary<long, int>();
			if (CDBAEONCJFH.IJIOGGFPGAN.Count == 0)
			{
				return dictionary;
			}
			foreach (CKNBAEMJBAB item in CDBAEONCJFH.IJIOGGFPGAN)
			{
				long key = item.BJHIGAPDGBP;
				int value = (int)item.DLNMMODBIIJ;
				dictionary.set_Item(key, value);
			}
			return dictionary;
		}
	}

	public bool LCHOCBLOBMK()
	{
		return DMNBKAIOEOD == DKBBELAICIO.Favorite;
	}

	public virtual bool FFNNLKDOCHN()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public bool DCFDJFCFCEL(MNOBPFMDNOB EIGKOBLENEM)
	{
		return EIGKOBLENEM switch
		{
			MNOBPFMDNOB.None => true, 
			MNOBPFMDNOB.Collect => LCHOCBLOBMK(), 
			_ => !LCHOCBLOBMK(), 
		};
	}

	public List<MPCAEBJJGFD> KGJBGDBKDCO()
	{
		List<MPCAEBJJGFD> list = new List<MPCAEBJJGFD>();
		for (int i = 0; i < CDBAEONCJFH.IJIOGGFPGAN.Count; i++)
		{
			CKNBAEMJBAB cKNBAEMJBAB = CDBAEONCJFH.IJIOGGFPGAN[i];
			MPCAEBJJGFD item = new MPCAEBJJGFD
			{
				IMJMMNPMIEH = (int)cKNBAEMJBAB.BJHIGAPDGBP,
				INBEPFFJIJG = (int)cKNBAEMJBAB.DLNMMODBIIJ
			};
			list.Add(item);
		}
		return list;
	}

	public ALMDPHINCBM(AACKFODDAAE KAPIMGHLKFL)
	{
		PKBKGFGNFBL(KAPIMGHLKFL);
	}

	public void PKBKGFGNFBL(AACKFODDAAE KAPIMGHLKFL)
	{
		if (KAPIMGHLKFL == null)
		{
			return;
		}
		uint num = 0u;
		num = ((CDBAEONCJFH == null) ? KAPIMGHLKFL.PLJCADJHJBA : CDBAEONCJFH.PLJCADJHJBA);
		CDBAEONCJFH = KAPIMGHLKFL;
		CDBAEONCJFH.PLJCADJHJBA = (uint)Mathf.Max(KAPIMGHLKFL.IJIOGGFPGAN.Count, num);
		if (KAPIMGHLKFL.AANGJHHACCO != 0 && KAPIMGHLKFL.NLCEOGLCJCH != MACHNDJCPKC.SystemGroup)
		{
			HCBKCFGMCJA = LKPKEOCIFAI.MJOLMCMNHFP.GetDataById(KAPIMGHLKFL.AANGJHHACCO);
			if (HCBKCFGMCJA == null)
			{
				LoggerHelper.Error("没有找到mail_temp_id:" + KAPIMGHLKFL.AANGJHHACCO);
			}
		}
	}

	public bool MMHKPEPPICO()
	{
		bool result = false;
		List<MPCAEBJJGFD> list = KGJBGDBKDCO();
		if (list == null)
		{
			return false;
		}
		foreach (MPCAEBJJGFD item in list)
		{
			long num = HOMJKCMHFCE.OMFPOKKFHHO(item.IMJMMNPMIEH).MIBCGNGAJNJ;
			if (num == 0L || (num > 0 && DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() < num))
			{
				result = true;
			}
		}
		return result;
	}
}
