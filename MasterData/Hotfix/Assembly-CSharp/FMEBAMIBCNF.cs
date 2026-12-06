using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using CommonFrameWork;
using GF2.Message;
using LitJson;
using UnityEngine;

public class FMEBAMIBCNF
{
	[CompilerGenerated]
	private sealed class PPALIKDONLN
	{
		public HPPALPEGGBL postLabelData;

		internal void MGOHAPHADEH(Texture2D tex)
		{
			postLabelData.IFECOKPIPNB = CPCHHGOFGPK.LEHLOOFLHLG(tex);
		}

		public PPALIKDONLN()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	public static string POGEJDHKFAD = "/notice?platform=";

	public static string GOBMKBAFOEK = "/poster?platform=";

	public static List<DFHMOFCICDJ> NDMHJDCNNMG = new List<DFHMOFCICDJ>();

	public static List<LCAEANNBMLP> PLKFECOAAEI = new List<LCAEANNBMLP>();

	public static List<BGJHHBLDLID> HAOHPGEADDA = new List<BGJHHBLDLID>();

	public static HashSet<long> PJIJABEHNIN = new HashSet<long>();

	public static bool DNMIHIBDLLH = false;

	public static bool JNNADCCEOJF = false;

	public static long HGAINKMFHCO = 0L;

	public static int JBMGMKEGIMH = 0;

	public static int AOPDHIEKCAC = 0;

	private static char[] NLDIALKNOIJ = new char[2] { ';', ',' };

	private static List<long> IEHMJMMJJKA = new List<long>();

	private static StringBuilder NLPHAFMBOPM;

	public static void EAANAPDFJFL(string MCKHOKCGENJ)
	{
		DNMIHIBDLLH = false;
		if (MCKHOKCGENJ == null)
		{
			NDMHJDCNNMG = null;
			DNMIHIBDLLH = true;
			return;
		}
		if (NDMHJDCNNMG == null)
		{
			NDMHJDCNNMG = new List<DFHMOFCICDJ>();
		}
		NDMHJDCNNMG.Clear();
		if (string.IsNullOrEmpty(MCKHOKCGENJ))
		{
			return;
		}
		try
		{
			JsonData jsonData = JsonMapper.ToObject(MCKHOKCGENJ);
			JsonData jsonData2 = jsonData.get_Item("data").get_Item("list");
			HGAINKMFHCO = long.Parse(jsonData.get_Item("data").get_Item("first").ToString());
			JBMGMKEGIMH = int.Parse(jsonData.get_Item("data").get_Item("first_type").ToString());
			AOPDHIEKCAC = int.Parse(jsonData.get_Item("data").get_Item("version").ToString());
			if (jsonData2 == null)
			{
				return;
			}
			try
			{
				if (jsonData2.Count == 0)
				{
					DNMIHIBDLLH = true;
				}
				foreach (JsonData item in (IEnumerable)jsonData2)
				{
					DFHMOFCICDJ dFHMOFCICDJ = new DFHMOFCICDJ();
					dFHMOFCICDJ.IHCHOJFOAAJ = long.Parse(item.get_Item("id").ToString());
					dFHMOFCICDJ.PAPJDGEPNMB = int.Parse(item.get_Item("type").ToString());
					NDMHJDCNNMG.Add(dFHMOFCICDJ);
				}
			}
			catch (Exception)
			{
			}
		}
		catch (Exception)
		{
		}
	}

	public static void PFFPCEBAJIB(string MCKHOKCGENJ)
	{
		HAOHPGEADDA.Clear();
		if (MCKHOKCGENJ == null)
		{
			return;
		}
		JsonData jsonData = JsonMapper.ToObject(MCKHOKCGENJ).get_Item("data");
		if (jsonData == null)
		{
			return;
		}
		foreach (JsonData item in (IEnumerable)jsonData)
		{
			bool flag = true;
			BGJHHBLDLID bGJHHBLDLID = new BGJHHBLDLID();
			foreach (JsonData item2 in (IEnumerable)item.get_Item("conditions"))
			{
				if (int.Parse(item2.get_Item("type").ToString()) == 1)
				{
					if (Singleton<AccountNetCmdHandler>.Instance.GetLevel() < int.Parse(item2.get_Item("param").ToString()))
					{
						flag = false;
						break;
					}
				}
				else if (int.Parse(item2.get_Item("type").ToString()) == 2)
				{
					if (Singleton<AccountNetCmdHandler>.Instance.GetLevel() > int.Parse(item2.get_Item("param").ToString()))
					{
						flag = false;
						break;
					}
				}
				else if (int.Parse(item2.get_Item("type").ToString()) == 3)
				{
					if (Singleton<AccountNetCmdHandler>.Instance.GMFPGLCJCPC() < int.Parse(item2.get_Item("param").ToString()))
					{
						flag = false;
						break;
					}
				}
				else if (int.Parse(item2.get_Item("type").ToString()) == 4)
				{
					if (Singleton<AccountNetCmdHandler>.Instance.ILDAGHJCFOK() < int.Parse(item2.get_Item("param").ToString()))
					{
						flag = false;
						break;
					}
				}
				else if (int.Parse(item2.get_Item("type").ToString()) == 5 && Singleton<AccountNetCmdHandler>.Instance.GMFPGLCJCPC() > int.Parse(item2.get_Item("param").ToString()))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				bGJHHBLDLID.IHCHOJFOAAJ = long.Parse(item.get_Item("id").ToString());
				bGJHHBLDLID.HIBFHPKDCLF = item.get_Item("pic_name").ToString();
				bGJHHBLDLID.FKNHBPDIBCC = item.get_Item("pic_url").ToString();
				bGJHHBLDLID.LKKDKMMMOKM = int.Parse(item.get_Item("type_id").ToString());
				bGJHHBLDLID.LGOIJLLEAIE = item.get_Item("extra").ToString();
				bGJHHBLDLID.LEEOJJADBJO = uint.Parse(item.get_Item("jump_id").ToString());
				bGJHHBLDLID.JIDLHMHCDBG = uint.Parse(item.get_Item("jump_arg").ToString());
				bGJHHBLDLID.LDFDKFBCNIF = uint.Parse(item.get_Item("delay").ToString());
				bGJHHBLDLID.ACFFDNHHDGH = DateTime.Parse(item.get_Item("start_time").ToString()).Ticks;
				bGJHHBLDLID.GINCOJIAGKC = DateTime.Parse(item.get_Item("end_time").ToString()).Ticks;
				HAOHPGEADDA.Add(bGJHHBLDLID);
			}
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(1413u, null);
	}

	public static bool FHLFNJNMKKA()
	{
		if (JNNADCCEOJF)
		{
			return false;
		}
		string value = DKPKAKAEJLO.ODOGCFLNIEM(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD()).ToString("yyyy-MM-dd");
		if (!PlayerPrefs.HasKey(PGCDLFJOLEL.FAKOFOLONOK.IKNPHNAAGEP))
		{
			PlayerPrefs.SetString(PGCDLFJOLEL.FAKOFOLONOK.IKNPHNAAGEP, value);
			return true;
		}
		string text = PlayerPrefs.GetString(PGCDLFJOLEL.FAKOFOLONOK.IKNPHNAAGEP);
		PlayerPrefs.SetString(PGCDLFJOLEL.FAKOFOLONOK.IKNPHNAAGEP, value);
		if (!text.Equals(value))
		{
			return true;
		}
		return false;
	}

	public static void JKPBNENPPOA()
	{
	}

	private void HALIDNLADIA(HPPALPEGGBL BDMFHGIAJLF)
	{
		PPALIKDONLN CS_0024_003C_003E8__locals7 = new PPALIKDONLN();
		CS_0024_003C_003E8__locals7.postLabelData = BDMFHGIAJLF;
		if (CS_0024_003C_003E8__locals7.postLabelData.DGJICGOKMBJ.Contains("https://") || CS_0024_003C_003E8__locals7.postLabelData.DGJICGOKMBJ.Contains("http://"))
		{
			HNPDKPBBNJF.EMMKENJHCLG(CS_0024_003C_003E8__locals7.postLabelData.DGJICGOKMBJ, (Texture2D tex) =>
			{
				CS_0024_003C_003E8__locals7.postLabelData.IFECOKPIPNB = CPCHHGOFGPK.LEHLOOFLHLG(tex);
			});
		}
		else
		{
			CS_0024_003C_003E8__locals7.postLabelData.IFECOKPIPNB = Singleton<JIHMNDGPNMF>.Instance.OOIALDOLBOF("UIRes/UISprite/Post", CS_0024_003C_003E8__locals7.postLabelData.DGJICGOKMBJ);
		}
	}

	public static void IMONNPPJILH()
	{
		if (!DNMIHIBDLLH)
		{
			PJIJABEHNIN.Clear();
			ulong uID = Singleton<AccountNetCmdHandler>.Instance.GetUID();
			if (!PlayerPrefs.HasKey(uID + "_READ_POST_ID"))
			{
				PlayerPrefs.SetString(uID + "_READ_POST_ID", string.Empty);
			}
			string eFBNCCHMFCE = PlayerPrefs.GetString(uID + "_READ_POST_ID");
			PPFFPNFJBPA.BCOENDIHMAE.CMAAAGGFBDD(eFBNCCHMFCE, NLDIALKNOIJ);
			int num = PPFFPNFJBPA.BCOENDIHMAE.PLOJGEPEHHL();
			for (int i = 0; i < num; i++)
			{
				PJIJABEHNIN.Add(PPFFPNFJBPA.BCOENDIHMAE.FCIIPMMABOG());
			}
		}
	}

	public static void CCOGMDMLLJN()
	{
		if (NLPHAFMBOPM == null)
		{
			NLPHAFMBOPM = new StringBuilder();
		}
		NLPHAFMBOPM.Clear();
		if (PJIJABEHNIN == null)
		{
			return;
		}
		ulong uID = Singleton<AccountNetCmdHandler>.Instance.GetUID();
		foreach (long item in PJIJABEHNIN)
		{
			NLPHAFMBOPM.Append(item);
			NLPHAFMBOPM.Append(",");
		}
		PlayerPrefs.SetString(uID + "_READ_POST_ID", NLPHAFMBOPM.ToString());
		PlayerPrefs.Save();
		NLPHAFMBOPM.Clear();
	}

	public static void PEAGHKKCNJP(long IHCHOJFOAAJ)
	{
		Singleton<ONBHCLCNKEA>.Instance.GNFEBHGFGMG(IHCHOJFOAAJ, 0L);
		if (PJIJABEHNIN != null)
		{
			PJIJABEHNIN.Add(IHCHOJFOAAJ);
		}
		CCOGMDMLLJN();
	}

	public static void FIOGLNFJCJM(string MCKHOKCGENJ)
	{
		JNNADCCEOJF = false;
		if (MCKHOKCGENJ == null)
		{
			PLKFECOAAEI = null;
			JNNADCCEOJF = true;
			return;
		}
		if (PLKFECOAAEI == null)
		{
			PLKFECOAAEI = new List<LCAEANNBMLP>();
		}
		PLKFECOAAEI.Clear();
		JsonData jsonData = JsonMapper.ToObject(MCKHOKCGENJ).get_Item("data").get_Item("list");
		if (jsonData.Count == 0)
		{
			JNNADCCEOJF = true;
		}
		foreach (JsonData item in (IEnumerable)jsonData)
		{
			LCAEANNBMLP lCAEANNBMLP = new LCAEANNBMLP();
			lCAEANNBMLP.BJHIGAPDGBP = long.Parse(item.get_Item("Id").ToString());
			lCAEANNBMLP.CGGDBKDMMPF = item.get_Item("Pic").ToString();
			lCAEANNBMLP.BBAHNNKLJLL = item.get_Item("Url").ToString();
			lCAEANNBMLP.OLFFCCHBKAN = long.Parse(item.get_Item("start_time").ToString());
			lCAEANNBMLP.OLHCEDOOEKK = long.Parse(item.get_Item("end_time").ToString());
			PLKFECOAAEI.Add(lCAEANNBMLP);
		}
	}

	public FMEBAMIBCNF()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public static bool OCJKEGCCIBB()
	{
		if (Singleton<NCKLJKNEGLD>.Instance.DLDODDIOEEN(100027) != 1)
		{
			return false;
		}
		if (DNMIHIBDLLH && !Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Notice))
		{
			return false;
		}
		string value = DKPKAKAEJLO.ODOGCFLNIEM(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD()).ToString("yyyy-MM-dd");
		if (!PlayerPrefs.HasKey(PGCDLFJOLEL.FAKOFOLONOK.MOHBAPBIAMB))
		{
			PlayerPrefs.SetString(PGCDLFJOLEL.FAKOFOLONOK.MOHBAPBIAMB, value);
			return true;
		}
		string text = PlayerPrefs.GetString(PGCDLFJOLEL.FAKOFOLONOK.MOHBAPBIAMB);
		PlayerPrefs.SetString(PGCDLFJOLEL.FAKOFOLONOK.MOHBAPBIAMB, value);
		if (!text.Equals(value))
		{
			return true;
		}
		return false;
	}

	public static void DAMHGBOPMNJ(string DMLAAAJAFLL)
	{
		IEHMJMMJJKA.Clear();
		PJIJABEHNIN.Clear();
		if (!MFOJJCADFLK.FNGCCMMKDEK(DMLAAAJAFLL))
		{
			DMLAAAJAFLL.DBBGOBMJOJA(IEHMJMMJJKA, ',');
		}
		foreach (long item in IEHMJMMJJKA)
		{
			PJIJABEHNIN.Add(item);
		}
		CCOGMDMLLJN();
	}

	public static int MAIFJPCNBGP()
	{
		if (NDMHJDCNNMG == null || !Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Notice))
		{
			return 0;
		}
		int num = 0;
		foreach (DFHMOFCICDJ item in NDMHJDCNNMG)
		{
			if (!PJIJABEHNIN.Contains(item.IHCHOJFOAAJ))
			{
				num++;
			}
		}
		return num;
	}
}
