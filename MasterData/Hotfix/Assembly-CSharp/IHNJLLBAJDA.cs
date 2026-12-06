using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class IHNJLLBAJDA : PFBMJGNNMAN
{
	public enum FCIMEBLBBEG
	{
		ExistBoxWhenExitRoom = 1,
		NonExistBoxInMap
	}

	[CompilerGenerated]
	private List<IKPMJFDLGPG> DDDJAMKCBNE__BackingField;

	private Dictionary<uint, IKPMJFDLGPG> HEMFJNKHNNE;

	private Dictionary<uint, uint> AABDEEPHNKO;

	private Dictionary<Vector3Int, uint> KKEOHEFPECL;

	private HashSet<uint> PIEGCOIMJLH;

	private HashSet<uint> AAMLLFNINBO;

	private global::IONMAHHIBNF<int, string, string> LCDNMPJOIIL;

	public List<IKPMJFDLGPG> JPNKHDOIHPA
	{
		[CompilerGenerated]
		get
		{
			return DDDJAMKCBNE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DDDJAMKCBNE__BackingField = value;
		}
	}

	private void EOPKNMFBEGH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (AABDEEPHNKO != null)
		{
			foreach (KeyValuePair<uint, uint> item in AABDEEPHNKO)
			{
				uint value = item.Value;
				DMAIBPDOCDD.PBKBLLLCGDI.DACGDBFFHNN(value);
			}
			AABDEEPHNKO.Clear();
		}
		if (KKEOHEFPECL != null)
		{
			foreach (KeyValuePair<Vector3Int, uint> item2 in KKEOHEFPECL)
			{
				uint value2 = item2.Value;
				DMAIBPDOCDD.PBKBLLLCGDI.DACGDBFFHNN(value2);
			}
			KKEOHEFPECL.Clear();
		}
		if (HEMFJNKHNNE == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, IKPMJFDLGPG> item3 in HEMFJNKHNNE)
		{
			uint key = item3.Key;
			_ = item3.Value;
			if (PIEGCOIMJLH.Contains(key))
			{
				AAMLLFNINBO.Remove(key);
				HKAEILOMLIG();
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(1000048u, key);
		}
		HEMFJNKHNNE.Clear();
		JPNKHDOIHPA.Clear();
		Singleton<MessageSystemEx>.Instance.SendMessage(1000045u, JPNKHDOIHPA);
	}

	private void PFBACPCMLHI(string BLBAOLKJKLI)
	{
		if (uint.TryParse(BLBAOLKJKLI, out var result))
		{
			if (HEMFJNKHNNE.ContainsKey(result))
			{
				ICGIBJMKKJL.JDBICMFCDPD($"[DzGlobalEvent] 服务器发来的eventId，本地已经存在，Id:{result}");
				return;
			}
			KMHCKBPHMEG dataById = LKPKEOCIFAI.GJFJMCPHMFC.GetDataById(result, ignoreEmpty: true);
			if (dataById == null)
			{
				ICGIBJMKKJL.JDBICMFCDPD($"[DzGlobalEvent] 服务器发来的eventId，无法找到对应DzGlobalEventConfigData，Id:{result}");
				return;
			}
			if (PIEGCOIMJLH.Contains(result))
			{
				AAMLLFNINBO.Add(result);
				HKAEILOMLIG();
			}
			uint num = dataById.OFNGEEIAEOB;
			EGOAELNFEAF dataById2 = LKPKEOCIFAI.LBNPNDDIDMJ.GetDataById(num, ignoreEmpty: true);
			if (dataById2 == null)
			{
				ICGIBJMKKJL.JDBICMFCDPD($"[DzGlobalEvent] DzGlobalEventConfigData配置的show_id不对，无法找到对应DzGlobalEventShowData，Id:{num}");
				return;
			}
			IKPMJFDLGPG iKPMJFDLGPG = new IKPMJFDLGPG
			{
				IHCHOJFOAAJ = dataById2.IHCHOJFOAAJ,
				LOFOELMBDBM = dataById2.LOFOELMBDBM.EFBNCCHMFCE,
				CKDEHPPKOEB = dataById2.CKDEHPPKOEB.EFBNCCHMFCE,
				ICICHNFCOBD = (dataById2.LMPKNNDBFFF <= 0),
				LMPKNNDBFFF = dataById2.LMPKNNDBFFF
			};
			HEMFJNKHNNE.Add(result, iKPMJFDLGPG);
			JPNKHDOIHPA.Add(iKPMJFDLGPG);
			ECFMPNHKMBF.GIDEHOJLNNB(1000046u, null, iKPMJFDLGPG.IHCHOJFOAAJ, JPNKHDOIHPA);
			ECFMPNHKMBF.GIDEHOJLNNB(301085u, null, FKPHDNCIFLB());
		}
		else
		{
			ICGIBJMKKJL.JDBICMFCDPD("[DzGlobalEvent] 服务器发来的数据不对，无法转换成Id:" + BLBAOLKJKLI);
		}
	}

	public override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		if (JPNKHDOIHPA == null)
		{
			return;
		}
		for (int i = 0; i < JPNKHDOIHPA.Count; i++)
		{
			if (!JPNKHDOIHPA.get_Item(i).ICICHNFCOBD && JPNKHDOIHPA.get_Item(i).LMPKNNDBFFF > 0f)
			{
				JPNKHDOIHPA.get_Item(i).LMPKNNDBFFF -= Time.deltaTime;
			}
		}
	}

	private void NLHCHFBLJPP(string BLBAOLKJKLI)
	{
		if (uint.TryParse(BLBAOLKJKLI, out var result))
		{
			if (PIEGCOIMJLH.Contains(result))
			{
				AAMLLFNINBO.Remove(result);
				HKAEILOMLIG();
			}
			if (HEMFJNKHNNE.TryGetValue(result, out var value))
			{
				JPNKHDOIHPA.Remove(value);
				HEMFJNKHNNE.Remove(result);
				Singleton<MessageSystemEx>.Instance.SendMessage(1000048u, result);
				Singleton<MessageSystemEx>.Instance.SendMessage(1000045u, JPNKHDOIHPA);
			}
			else
			{
				ICGIBJMKKJL.JDBICMFCDPD($"[DzGlobalEvent] 服务器发来的eventId，无法找到对应data，Id:{result}");
			}
		}
		else
		{
			ICGIBJMKKJL.JDBICMFCDPD("[DzGlobalEvent] 服务器发来的数据不对，无法转换成Id:" + BLBAOLKJKLI);
		}
	}

	public List<uint> FKPHDNCIFLB()
	{
		List<uint> list = new List<uint>();
		foreach (IKPMJFDLGPG item in DMAIBPDOCDD.NGPPPKMKLDC.JPNKHDOIHPA)
		{
			list.Add(item.IHCHOJFOAAJ);
		}
		return list;
	}

	private void GLACDMENNPI(string BLBAOLKJKLI)
	{
		string[] array = BLBAOLKJKLI.Split('-');
		if (array.Length < 2)
		{
			ICGIBJMKKJL.HCACLDKOOCC("GlobalEvent PopUpPanel Param:({0}) Error", BLBAOLKJKLI);
			return;
		}
		if (!int.TryParse(array[0], out var result) || !int.TryParse(array[1], out var result2))
		{
			ICGIBJMKKJL.HCACLDKOOCC("GlobalEvent PopUpPanel Param:({0}) Error", BLBAOLKJKLI);
			return;
		}
		switch ((FCIMEBLBBEG)result)
		{
		case FCIMEBLBBEG.ExistBoxWhenExitRoom:
			DOGHNOFABIP(result2);
			break;
		case FCIMEBLBBEG.NonExistBoxInMap:
			HINIGFAELDD(result2);
			break;
		}
	}

	internal void CMGHKBPOABN(CAACJJFPMAO GBNEPFDMMOA)
	{
		LCDNMPJOIIL.HCLOOCDIAPE(GBNEPFDMMOA.JNJMGPMMKMM, GBNEPFDMMOA.DDFILLABJKL);
	}

	private void LPNECINONNN(string BLBAOLKJKLI)
	{
		if (int.TryParse(BLBAOLKJKLI, out var result))
		{
			ICGIBJMKKJL.JDBICMFCDPD("DzOxygenActive:全局事件激活氧气值");
			DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.HHMAJHLPDKB(JDHFEOIGKOI.DzOxygenActive);
			DMAIBPDOCDD.BNNAOFANOEO.CEHFLNFNONE.LGAGKFLAIKO((uint)result);
			Singleton<MessageSystemEx>.Instance.SendMessage(1000031u, result);
		}
		else
		{
			ICGIBJMKKJL.JDBICMFCDPD("服务器发来的数据不对，无法转换成Id:" + BLBAOLKJKLI);
		}
	}

	private void ICELPKPKICG(uint FGBALLEPPIP, int FKBBOPHFHMA, IAJJCPPMILO OLHENONLIMO)
	{
		if (DMAIBPDOCDD.LJDOEGJAKGD.HBDBLNDHGOA(FGBALLEPPIP, out var PLJIMODMACH))
		{
			if (AABDEEPHNKO.TryGetValue(FGBALLEPPIP, out var value))
			{
				DMAIBPDOCDD.PBKBLLLCGDI.MEDNBDNDAHI(value, FKBBOPHFHMA);
				return;
			}
			uint value2 = DMAIBPDOCDD.PBKBLLLCGDI.BNGBODHKGJL(PLJIMODMACH, FKBBOPHFHMA, OLHENONLIMO);
			AABDEEPHNKO.Add(FGBALLEPPIP, value2);
		}
		else
		{
			ICGIBJMKKJL.JDBICMFCDPD($"找不到这个id的darkunit实体，Id:{FGBALLEPPIP}");
		}
	}

	private void HINIGFAELDD(int KFHKDLHKMLC)
	{
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(KFHKDLHKMLC), MessageBox.MNHIMMPCGOE.eNone, (object)null, (MessageBoxAction)MAMIFCHAJPD, (MessageBoxAction)null, 0);
	}

	private void HKAEILOMLIG()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(1000001u, AAMLLFNINBO);
	}

	private void MONEEPDLHFE(string BLBAOLKJKLI)
	{
		string[] array = BLBAOLKJKLI.Split(FOLNGIKNDAM.GLJPJKMCGDD);
		if (uint.TryParse(array[0], out var result))
		{
			int result2 = 0;
			if (array.Length > 1)
			{
				int.TryParse(array[1], out result2);
			}
			IAJJCPPMILO oLHENONLIMO = IAJJCPPMILO.InteractableObjectGuide;
			if (array.Length > 2)
			{
				oLHENONLIMO = (IAJJCPPMILO)Enum.Parse(typeof(IAJJCPPMILO), array[2]);
			}
			ICELPKPKICG(result, result2, oLHENONLIMO);
		}
		else
		{
			ICGIBJMKKJL.JDBICMFCDPD("服务器发来的数据不对，无法转换成Id:" + BLBAOLKJKLI);
		}
	}

	private void KMPJNIIFHLN(string BLBAOLKJKLI)
	{
		string[] array = BLBAOLKJKLI.Split(FOLNGIKNDAM.GLJPJKMCGDD);
		if (array.Length >= 3 && int.TryParse(array[0], out var result) && int.TryParse(array[1], out var result2) && int.TryParse(array[2], out var result3))
		{
			int result4 = 0;
			if (array.Length >= 4)
			{
				int.TryParse(array[3], out result4);
			}
			Vector3Int key = new Vector3Int(result, result2, result3);
			if (KKEOHEFPECL.TryGetValue(key, out var value))
			{
				DMAIBPDOCDD.PBKBLLLCGDI.MEDNBDNDAHI(value, result4);
				return;
			}
			Vector3 hIBJHKBGELE = new Vector3(key.x, key.y, key.z) * 0.01f;
			uint value2 = DMAIBPDOCDD.PBKBLLLCGDI.AIFFNBOKNEM(hIBJHKBGELE, result4);
			KKEOHEFPECL.Add(key, value2);
		}
		else
		{
			ICGIBJMKKJL.JDBICMFCDPD("服务器发来的数据不对，无法转换成位置:" + BLBAOLKJKLI);
		}
	}

	public override void GHPCAEGMIMN()
	{
	}

	private void KEFFGCFMKNN(string BLBAOLKJKLI)
	{
		string[] array = BLBAOLKJKLI.Split(FOLNGIKNDAM.GLJPJKMCGDD);
		if (uint.TryParse(array[0], out var result))
		{
			int result2 = 0;
			if (array.Length > 1)
			{
				int.TryParse(array[1], out result2);
			}
			ICELPKPKICG(result, result2, IAJJCPPMILO.EnemyGuide);
		}
		else
		{
			ICGIBJMKKJL.JDBICMFCDPD("服务器发来的数据不对，无法转换成Id:" + BLBAOLKJKLI);
		}
	}

	private void NICHBBMFELP(string BLBAOLKJKLI)
	{
		string[] array = BLBAOLKJKLI.Split(IPDOOONLBFL.CCDLBLNFJLK);
		if (!int.TryParse(array[0], out var result))
		{
			ICGIBJMKKJL.JDBICMFCDPD("服务器发来的数据不对，无法转换成HintId:" + BLBAOLKJKLI);
			return;
		}
		int num = array.Length - 1;
		for (int i = 0; i < num; i++)
		{
			array[i] = array[i + 1];
		}
		array[num] = null;
		string format = HOMJKCMHFCE.OEFJKLGKDEC(result);
		object[] args = array;
		string text = string.Format(format, args);
		CHJKJFJFAFM cHJKJFJFAFM = new CHJKJFJFAFM();
		cHJKJFJFAFM.DMLAAAJAFLL = new object[2]
		{
			IDNKDAHDCBA.OpenBoxAddGlobalVigi,
			text
		};
		CHJKJFJFAFM fCMKJABEDAA = cHJKJFJFAFM;
		DMAIBPDOCDD.PGCECJFLBIG.KMNADPMNPJA(JMEPNBPMMML.DzMainTips, fCMKJABEDAA);
	}

	private void DOGHNOFABIP(int KFHKDLHKMLC)
	{
		DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		string fEKDBLLCBHK = $"{dateTime.Year}_{dateTime.Month}_{dateTime.Day}";
		string dAGKDNMBOKK = GHKPFHINDNP(FCIMEBLBBEG.ExistBoxWhenExitRoom.ToString());
		if (!DDKLHNIIDFP(dAGKDNMBOKK, fEKDBLLCBHK))
		{
			JBJDAHEKFPF.GEAMGMBIHOP lCHDHKPOFMB = new JBJDAHEKFPF.GEAMGMBIHOP(HOMJKCMHFCE.OEFJKLGKDEC(KFHKDLHKMLC), dAGKDNMBOKK, null, null, EIEFPGOLEPL: true, fEKDBLLCBHK, 64);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComTodayTipsDialog, lCHDHKPOFMB);
		}
	}

	public override void NICOKPIEMHN()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(NAOHNJFPNOP.DzNormal2Disconnect, EOPKNMFBEGH);
		if (LCDNMPJOIIL != null)
		{
			LCDNMPJOIIL?.NIJCKENBIHJ();
			HEMFJNKHNNE?.Clear();
			HEMFJNKHNNE = null;
			JPNKHDOIHPA?.Clear();
			JPNKHDOIHPA = null;
			AABDEEPHNKO?.Clear();
			AABDEEPHNKO = null;
			KKEOHEFPECL?.Clear();
			KKEOHEFPECL = null;
		}
	}

	private void MAMIFCHAJPD(object BLBAOLKJKLI)
	{
		_ = 4;
		_ = 3;
		/*Error near IL_0002: Unknown opcode: 0xEF*/;
	}

	private void GBFEPHJLAJB(string BLBAOLKJKLI)
	{
		float[] array = BLBAOLKJKLI.KCMIKGAOAPO("-");
		ICGIBJMKKJL.IIKAEJAGLLB(array.Length != 2, "[B_LOG] 暗区事件数. 触发镜头注视表演 参数错误");
		if (array.Length == 2)
		{
			uint num = (uint)array[0];
			uint aAJLHNBAJEF = Convert.ToUInt32(array[1]);
			if (DMAIBPDOCDD.LJDOEGJAKGD.HBDBLNDHGOA(num, out var PLJIMODMACH))
			{
				new CNDGKNIKACK(aAJLHNBAJEF, PLJIMODMACH.DIMLPEDMIBI.EKJFIIHOJHE(), Vector3.zero).DKFGGMGIDHM(IHFBLBCKPEO.DzCameraState);
			}
			else
			{
				ICGIBJMKKJL.HCACLDKOOCC($"没有找到对应的事件树发送的id {num}");
			}
		}
	}

	private unsafe void NHFOIFOFCDO(string BLBAOLKJKLI)
	{
		//IL_004b: Invalid comparison between Unknown and F4
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Invalid comparison between Unknown and F4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			((float[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (float)/*Error near IL_0003: Stack underflow*/;
			if ((int)/*Error near IL_0006: Stack underflow*/ == -1)
			{
				*(_003F*)(nint)/*Error near IL_0007: Stack underflow*/ = /*Error near IL_0007: Stack underflow*/;
				/*Error near IL_0007: Unknown opcode: 0xEC*/;
			}
			if (/*Error near IL_0043: Stack underflow*/ >= /*Error near IL_0043: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_004a: Stack underflow*/ < /*Error near IL_0045: Stack underflow*/- *(int*)(nint)/*Error near IL_0044: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((float)/*Error near IL_004d: Stack underflow*/ >= (float)/*Error near IL_004b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0052: Stack underflow*/ <= /*Error near IL_0052: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0054: Stack underflow*/ >= /*Error near IL_0054: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
		if (/*Error near IL_004a: Stack underflow*/ != /*Error near IL_004a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((float)/*Error near IL_004d: Stack underflow*/ >= (float)/*Error near IL_004b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0052: Stack underflow*/ <= /*Error near IL_0052: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0054: Stack underflow*/ >= /*Error near IL_0054: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private bool DDKLHNIIDFP(string DAGKDNMBOKK, string FEKDBLLCBHK)
	{
		string text = PlayerPrefs.GetString(DAGKDNMBOKK, string.Empty);
		if (string.IsNullOrWhiteSpace(text))
		{
			return false;
		}
		return text.Equals(FEKDBLLCBHK);
	}

	public override void FLEEKHBILKG()
	{
		PIEGCOIMJLH = new HashSet<uint>();
		foreach (uint item in LKPKEOCIFAI.FNDKCHDODEH.GENNIALNAPA)
		{
			PIEGCOIMJLH.Add(item);
		}
		AAMLLFNINBO = new HashSet<uint>();
		JPNKHDOIHPA = new List<IKPMJFDLGPG>();
		HEMFJNKHNNE = new Dictionary<uint, IKPMJFDLGPG>();
		AABDEEPHNKO = new Dictionary<uint, uint>();
		KKEOHEFPECL = new Dictionary<Vector3Int, uint>();
		LCDNMPJOIIL = new global::IONMAHHIBNF<int, string, string>();
		LCDNMPJOIIL.HBADCEFODGB(17, PFBACPCMLHI);
		LCDNMPJOIIL.HBADCEFODGB(18, NLHCHFBLJPP);
		LCDNMPJOIIL.HBADCEFODGB(11, KEFFGCFMKNN);
		LCDNMPJOIIL.HBADCEFODGB(12, NHFOIFOFCDO);
		LCDNMPJOIIL.HBADCEFODGB(13, MONEEPDLHFE);
		LCDNMPJOIIL.HBADCEFODGB(14, AJNGGJHCOFL);
		LCDNMPJOIIL.HBADCEFODGB(15, KMPJNIIFHLN);
		LCDNMPJOIIL.HBADCEFODGB(16, LMHKBAGFFHA);
		LCDNMPJOIIL.HBADCEFODGB(1002, PLBIBEGKPJN);
		LCDNMPJOIIL.HBADCEFODGB(25, LPNECINONNN);
		LCDNMPJOIIL.HBADCEFODGB(26, JIFJEGEJIAI);
		LCDNMPJOIIL.HBADCEFODGB(28, NICHBBMFELP);
		LCDNMPJOIIL.HBADCEFODGB(31, GBFEPHJLAJB);
		LCDNMPJOIIL.HBADCEFODGB(59, GLACDMENNPI);
		Singleton<MessageSystemEx>.Instance.AddListener(NAOHNJFPNOP.DzNormal2Disconnect, EOPKNMFBEGH);
	}

	private unsafe void AJNGGJHCOFL(string BLBAOLKJKLI)
	{
		//IL_004b: Invalid comparison between Unknown and F4
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Invalid comparison between Unknown and F4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			((float[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (float)/*Error near IL_0003: Stack underflow*/;
			if ((int)/*Error near IL_0006: Stack underflow*/ == -1)
			{
				*(_003F*)(nint)/*Error near IL_0007: Stack underflow*/ = /*Error near IL_0007: Stack underflow*/;
				/*Error near IL_0007: Unknown opcode: 0xEC*/;
			}
			if (/*Error near IL_0043: Stack underflow*/ >= /*Error near IL_0043: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_004a: Stack underflow*/ < /*Error near IL_0045: Stack underflow*/- *(int*)(nint)/*Error near IL_0044: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((float)/*Error near IL_004d: Stack underflow*/ >= (float)/*Error near IL_004b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0052: Stack underflow*/ <= /*Error near IL_0052: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0054: Stack underflow*/ >= /*Error near IL_0054: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
		if (/*Error near IL_004a: Stack underflow*/ != /*Error near IL_004a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((float)/*Error near IL_004d: Stack underflow*/ >= (float)/*Error near IL_004b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0052: Stack underflow*/ <= /*Error near IL_0052: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0054: Stack underflow*/ >= /*Error near IL_0054: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void JIFJEGEJIAI(string BLBAOLKJKLI)
	{
		float[] array = BLBAOLKJKLI.KCMIKGAOAPO("-");
		ICGIBJMKKJL.IIKAEJAGLLB(array.Length == 4, "[B_LOG] 暗区事件数. 触发镜头注视表演 参数错误");
		if (array.Length == 4)
		{
			Vector3 hIBJHKBGELE = new Vector3(array[0], array[1], array[2]);
			int eCLENHMCHJM = (int)array[3];
			new DJBKNMPFPJL(1110017u, eCLENHMCHJM, hIBJHKBGELE).DKFGGMGIDHM(IHFBLBCKPEO.DzCameraState);
		}
	}

	private string GHKPFHINDNP(string GNNNDOEBKNB)
	{
		return $"{GNNNDOEBKNB}_{Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK}";
	}

	public IHNJLLBAJDA()
	{
		//IL_0002: Unsupported input type for neg.
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ < (int)((short[])/*Error near IL_0004: Stack underflow*/)[0 - /*Error near IL_0003: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void PLBIBEGKPJN(string BLBAOLKJKLI)
	{
		new DJBKNMPFPJL(1110017u).DKFGGMGIDHM(IHFBLBCKPEO.DzCameraState);
	}

	private void HPCJJEPCMKH(uint FGBALLEPPIP, int? NCKJEFLCKJB)
	{
		if (AABDEEPHNKO.TryGetValue(FGBALLEPPIP, out var value))
		{
			DMAIBPDOCDD.PBKBLLLCGDI.DACGDBFFHNN(value, NCKJEFLCKJB);
			AABDEEPHNKO.Remove(FGBALLEPPIP);
		}
		else
		{
			ICGIBJMKKJL.JDBICMFCDPD($"不存在这个唯一Id的引导,无法移除,Id:{FGBALLEPPIP}");
		}
	}

	private void LMHKBAGFFHA(string BLBAOLKJKLI)
	{
		string[] array = BLBAOLKJKLI.Split(FOLNGIKNDAM.GLJPJKMCGDD);
		if (array.Length >= 3 && int.TryParse(array[0], out var result) && int.TryParse(array[1], out var result2) && int.TryParse(array[2], out var result3))
		{
			Vector3Int vector3Int = new Vector3Int(result, result2, result3);
			if (KKEOHEFPECL.TryGetValue(vector3Int, out var value))
			{
				int? nCKJEFLCKJB = null;
				if (array.Length > 3 && int.TryParse(array[3], out var result4))
				{
					nCKJEFLCKJB = result4;
				}
				DMAIBPDOCDD.PBKBLLLCGDI.DACGDBFFHNN(value, nCKJEFLCKJB);
				KKEOHEFPECL.Remove(vector3Int);
			}
			else
			{
				ICGIBJMKKJL.JDBICMFCDPD($"不存在这个位置的引导，无法移除,pos:{vector3Int}");
			}
		}
		else
		{
			ICGIBJMKKJL.JDBICMFCDPD("服务器发来的数据不对，无法转换成位置:" + BLBAOLKJKLI);
		}
	}
}
