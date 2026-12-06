using System.Collections.Generic;
using CommonFrameWork;
using CriWare;
using Google.Protobuf.Collections;
using LogEngine;
using UI.UIGizmos.Tips;
using UnityEngine;
using UnityEngine.Playables;

public class CGBMGEDJEOK
{
	private static List<int> NAEGAPEOPEP = new List<int>();

	private const string LHNBEHLLKOD = "AudioDebug.prefab";

	private static GameObject OPDFPILPGCN;

	private static List<AudioDebug> KPPFCCHHIGA = new List<AudioDebug>();

	public static string GLHDNKFANJI = "CueName";

	public static bool HPLABDHEMHP = false;

	public static void PJHOJMFANMO(int GBDEDFINMJB, int OLOFBADPAJK, PIHHLFFNOCK PAPJDGEPNMB)
	{
		NAEGAPEOPEP.Clear();
		for (int i = GBDEDFINMJB; i < OLOFBADPAJK + 1; i++)
		{
			if (LKPKEOCIFAI.PCHOPDFEJAH.GetDataById(i, ignoreEmpty: true) != null)
			{
				NAEGAPEOPEP.Add(i);
			}
		}
		if (NAEGAPEOPEP.Count != 0)
		{
			int index = Random.Range(0, NAEGAPEOPEP.Count - 1);
			NJBNBKIMMBB(NAEGAPEOPEP.get_Item(index), PAPJDGEPNMB);
		}
	}

	public static void NKOKCJFCDPD(int IHCHOJFOAAJ, Vector3 OPADFCOKLIM, string JKHGACPNEMP = null, string NKBLLIDEIHL = null)
	{
		if (ICPHCBHKMOM(IHCHOJFOAAJ, out var BDIEBJOKKBI, out var IPOOHDCBDBG, out var BEBFPFAFNNB))
		{
			CriWareAudioController.EJGNJLLBJLP(OPADFCOKLIM, BDIEBJOKKBI, IPOOHDCBDBG, JKHGACPNEMP, NKBLLIDEIHL, BEBFPFAFNNB);
		}
	}

	internal static void OJMKMFCLKOJ(int IHCHOJFOAAJ, GameObject IMJEPJKHLDA, PlayableDirector DGHDEHALJAN, GameObject AGFOOEIJDHF, long FCLJJBBIDIB)
	{
		BGDBJAEOCMN(IHCHOJFOAAJ, IMJEPJKHLDA);
	}

	public static void JMNDMIHKECG(int IHCHOJFOAAJ)
	{
		if (!(CriWareAudioController.IMEHFOJFKKB == null))
		{
			PBFHMIAFLMF dataById = LKPKEOCIFAI.KFHLCPMNANK.GetDataById(IHCHOJFOAAJ);
			if (dataById != null)
			{
				JMNDMIHKECG(dataById.OALBLBHCHJH);
			}
		}
	}

	public static void HOJGFFBKCPA(int IHCHOJFOAAJ, PIHHLFFNOCK PAPJDGEPNMB = PIHHLFFNOCK.Sound)
	{
		//IL_0007: Invalid comparison between Unknown and F4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((float)/*Error near IL_0009: Stack underflow*/ <= 5.2715E-25f)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (short)/*Error near IL_000a: Stack underflow*/;
			/*Error near IL_000a: ldloc 2 (out-of-bounds)*/;
			/*Error near IL_000b: Unknown opcode: 0x24*/;
		}
	}

	public CGBMGEDJEOK()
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

	public static void PEFGABHKBJH(int IHCHOJFOAAJ)
	{
		if (IHCHOJFOAAJ == 0)
		{
			return;
		}
		DPPCEEFOKPG dataById = LKPKEOCIFAI.HOMCOAOACPP.GetDataById(IHCHOJFOAAJ);
		if (dataById != null && dataById.OALBLBHCHJH.Length > 0)
		{
			PBFHMIAFLMF dataById2 = LKPKEOCIFAI.KFHLCPMNANK.GetDataById(dataById.OALBLBHCHJH[0]);
			if (dataById2 != null)
			{
				PEFGABHKBJH(dataById2.OALBLBHCHJH, (int)dataById.OFEAMDIDEMG, dataById.JKHGACPNEMP, dataById.ELNHEKLHDIE);
			}
		}
	}

	public static void OBOBBICCALA(int IHCHOJFOAAJ, GameObject LLJMDMEOLKJ = null)
	{
		if (!(CriWareAudioController.IMEHFOJFKKB == null) && LKPKEOCIFAI.KFHLCPMNANK != null && IHCHOJFOAAJ != 0)
		{
			PBFHMIAFLMF dataById = LKPKEOCIFAI.KFHLCPMNANK.GetDataById(IHCHOJFOAAJ);
			if (dataById != null)
			{
				MIIEONNGKPC(dataById.OALBLBHCHJH, LLJMDMEOLKJ);
			}
			else
			{
				NKPCJIMOOLG.NHADPLDNKPF("Stop Audio 缺少指定音效ID：" + IHCHOJFOAAJ);
			}
		}
	}

	public static float NLABLHIAPKE()
	{
		float b = ((HPLABDHEMHP || Singleton<HAMNFKMOPPG>.Instance.OIFHJCBGEOI) ? 1f : Time.timeScale);
		return Mathf.Min(2f, b);
	}

	internal static void FPONFGEEMIP(int IHCHOJFOAAJ, GameObject IMJEPJKHLDA, PlayableDirector DGHDEHALJAN, GameObject AGFOOEIJDHF, long FCLJJBBIDIB, string JKHGACPNEMP, string NKBLLIDEIHL, string[] KGGIHHCFEMI, string[] JBEENJPEHNA)
	{
		GIHGGCIHBLK(IHCHOJFOAAJ, IMJEPJKHLDA, JKHGACPNEMP, NKBLLIDEIHL, KGGIHHCFEMI, JBEENJPEHNA, 1f, OEHIBBCOGFI: true);
	}

	public static void FKDEFLOOFDH(string LJOKKHADJFE, GameObject OLHEHALKJGM = null, GameObject JLBBIEIJHOE = null, string JKHGACPNEMP = null, string NKBLLIDEIHL = null, PIHHLFFNOCK PAPJDGEPNMB = PIHHLFFNOCK.BGEffect)
	{
		string[] array = LJOKKHADJFE.Split(FOLNGIKNDAM.CKOIMEADDLI);
		_ = array.Length;
		_ = 2;
		if (array.Length == 2)
		{
			string bDIEBJOKKBI = array[0];
			string gAOLLCBEAPP = array[1];
			CriWareAudioController.ADGMBHOPOHE(bDIEBJOKKBI, gAOLLCBEAPP, OLHEHALKJGM, JLBBIEIJHOE, JKHGACPNEMP, NKBLLIDEIHL, PAPJDGEPNMB);
		}
	}

	public static void BDMJNEDNEBM(string LJOKKHADJFE, GameObject OLHEHALKJGM = null, GameObject JLBBIEIJHOE = null, string JKHGACPNEMP = null, string NKBLLIDEIHL = null, bool OEHIBBCOGFI = false, PIHHLFFNOCK PAPJDGEPNMB = PIHHLFFNOCK.Voice)
	{
		if (!OEHIBBCOGFI && CriWareAudioController.IsSlgMaskOn)
		{
			return;
		}
		string[] array = LJOKKHADJFE.Split(FOLNGIKNDAM.BMJKGGMKMKC);
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(FOLNGIKNDAM.CKOIMEADDLI);
			if (array2.Length == 2)
			{
				string bDIEBJOKKBI = array2[0];
				string gAOLLCBEAPP = array2[1];
				if (OLHEHALKJGM == null)
				{
					CriWareAudioController.BDMJNEDNEBM(bDIEBJOKKBI, gAOLLCBEAPP, JKHGACPNEMP, NKBLLIDEIHL, PAPJDGEPNMB);
				}
				else
				{
					CriWareAudioController.BDMJNEDNEBM(bDIEBJOKKBI, gAOLLCBEAPP, OLHEHALKJGM, JLBBIEIJHOE, JKHGACPNEMP, NKBLLIDEIHL, PAPJDGEPNMB);
				}
			}
			else
			{
				Debug.LogError("错误的音效配置：" + LJOKKHADJFE + "! 请确保配置正确的sheet和name全路径");
			}
		}
	}

	public static void MMHPCCHOEDP(long CFOJAGIBLJB, bool GCKPICGHAPN = false)
	{
		GIHGGCIHBLK((int)CFOJAGIBLJB);
	}

	public static bool ICPHCBHKMOM(int IHCHOJFOAAJ, out string BDIEBJOKKBI, out string IPOOHDCBDBG, out PIHHLFFNOCK BEBFPFAFNNB, bool JJILELKKDLH = true)
	{
		BDIEBJOKKBI = string.Empty;
		IPOOHDCBDBG = string.Empty;
		if (!BIGFBIMBBLH(IHCHOJFOAAJ, out var HEBLKCKHGKI, out BEBFPFAFNNB, JJILELKKDLH))
		{
			return false;
		}
		string[] array = HEBLKCKHGKI.Split(FOLNGIKNDAM.BMJKGGMKMKC);
		if (array.Length != 1)
		{
			if (JJILELKKDLH)
			{
				NKPCJIMOOLG.NHADPLDNKPF($"音效ID：{IHCHOJFOAAJ} 配置了多个路径，当前接口只支持单一路径：{HEBLKCKHGKI}");
			}
			return false;
		}
		string[] array2 = array[0].Split(FOLNGIKNDAM.CKOIMEADDLI);
		if (array2.Length == 2 && !string.IsNullOrEmpty(array2[0]) && !string.IsNullOrEmpty(array2[1]))
		{
			BDIEBJOKKBI = array2[0];
			IPOOHDCBDBG = array2[1];
			return true;
		}
		if (JJILELKKDLH)
		{
			Debug.LogError("错误的音效配置：" + HEBLKCKHGKI + "! 请确保配置正确的sheet和name全路径");
		}
		return false;
	}

	public static void GCPEBKCMAHP(string LJOKKHADJFE, PIHHLFFNOCK PAPJDGEPNMB = PIHHLFFNOCK.LoadingPanel)
	{
		string[] array = LJOKKHADJFE.Split(FOLNGIKNDAM.CKOIMEADDLI);
		if (array.Length == 2)
		{
			string bDIEBJOKKBI = array[0];
			string gAOLLCBEAPP = array[1];
			CriWareAudioController.GCPEBKCMAHP(bDIEBJOKKBI, gAOLLCBEAPP, null, null, PAPJDGEPNMB);
		}
	}

	public static void DOJNJLNOHIF(string EMMOGKMBEIP, string KAILFNFONHF, GameObject IDDEOJAIIGM)
	{
		if (IDDEOJAIIGM == null)
		{
			return;
		}
		if (OPDFPILPGCN == null)
		{
			OPDFPILPGCN = GameObject.Find("Canvas");
		}
		AudioDebug audioDebug = null;
		GameObject gameObject = IDDEOJAIIGM;
		Transform transform = gameObject.transform.Find("lgp_Head");
		if (transform != null)
		{
			gameObject = transform.gameObject;
		}
		foreach (AudioDebug item in KPPFCCHHIGA)
		{
			if (!item.JMPMDLNJKKJ)
			{
				audioDebug = item;
				audioDebug.Reset();
				break;
			}
		}
		if (audioDebug == null)
		{
			GameObject gameObject2 = Singleton<JIHMNDGPNMF>.Instance.FEFGPJKFHJM("AudioDebug.prefab");
			if (gameObject2 == null)
			{
				return;
			}
			audioDebug = Object.Instantiate(gameObject2).GetComponent<AudioDebug>();
			KPPFCCHHIGA.Add(audioDebug);
		}
		string text = KAILFNFONHF ?? "";
		audioDebug.Text.text = text;
		BoxCollider boxCollider = audioDebug.Text.gameObject.GetComponent<BoxCollider>();
		if (boxCollider == null)
		{
			boxCollider = audioDebug.Text.gameObject.AddComponent<BoxCollider>();
		}
		else
		{
			boxCollider.gameObject.AddComponent<BoxCollider>();
		}
		Bounds bounds = audioDebug.Text.GetComponent<MeshRenderer>().bounds;
		boxCollider.size = new Vector3(Mathf.Abs(bounds.max.x - bounds.min.x), Mathf.Abs(bounds.max.y - bounds.min.y), 0f);
		audioDebug.transform.position = HHJBGLIMLPF(gameObject, boxCollider.size);
		audioDebug.Line.SetPosition(0, audioDebug.transform.position);
		audioDebug.Line.SetPosition(1, gameObject.transform.position);
	}

	public static void GIHGGCIHBLK(int IHCHOJFOAAJ, GameObject CELFFGEOFKA = null, string JKHGACPNEMP = null, string NKBLLIDEIHL = null, string[] KGGIHHCFEMI = null, string[] JBEENJPEHNA = null, float GMLNMKJCLGK = 1f, bool OEHIBBCOGFI = false, GameObject KDMEAIEELKD = null)
	{
		if (BIGFBIMBBLH(IHCHOJFOAAJ, out var HEBLKCKHGKI, out var BEBFPFAFNNB))
		{
			PADJHECFOCO(HEBLKCKHGKI, BEBFPFAFNNB, CELFFGEOFKA, KDMEAIEELKD, JKHGACPNEMP, NKBLLIDEIHL, KGGIHHCFEMI, JBEENJPEHNA, GMLNMKJCLGK, OEHIBBCOGFI);
		}
	}

	public static void GNLCJEHFIOO(int IHCHOJFOAAJ, GameObject CELFFGEOFKA)
	{
		if (CELFFGEOFKA == null || !BIGFBIMBBLH(IHCHOJFOAAJ, out var HEBLKCKHGKI, out var BEBFPFAFNNB))
		{
			return;
		}
		switch (BEBFPFAFNNB)
		{
		case PIHHLFFNOCK.BattleSound:
		case PIHHLFFNOCK.BattleNoSpeedUp:
			MIIEONNGKPC(HEBLKCKHGKI, CELFFGEOFKA);
			break;
		case PIHHLFFNOCK.Voice:
			CriWareAudioController.NIFKNICFMKK(CELFFGEOFKA);
			break;
		case PIHHLFFNOCK.BGMSound:
			break;
		case PIHHLFFNOCK.Sound:
		case PIHHLFFNOCK.BGEffect:
		case PIHHLFFNOCK.StreamingSound:
		{
			string[] array = HEBLKCKHGKI.Split(FOLNGIKNDAM.BMJKGGMKMKC);
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split(FOLNGIKNDAM.CKOIMEADDLI);
				if (array2.Length == 2)
				{
					string bDIEBJOKKBI = array2[0];
					string gAOLLCBEAPP = array2[1];
					if (BEBFPFAFNNB == PIHHLFFNOCK.BGEffect)
					{
						CriWareAudioController.BJLGFOCMDBJ(bDIEBJOKKBI, gAOLLCBEAPP, CELFFGEOFKA);
					}
					else
					{
						CriWareAudioController.FIFOKKDPEHH(bDIEBJOKKBI, gAOLLCBEAPP, CELFFGEOFKA);
					}
				}
				else
				{
					Debug.LogError("Invalid audio path: " + HEBLKCKHGKI + ". Expected sheet/cue.");
				}
			}
			break;
		}
		}
	}

	public static void KNIKIAHLHPM(string LJOKKHADJFE)
	{
		if (CriWareAudioController.IMEHFOJFKKB == null)
		{
			return;
		}
		string[] array = LJOKKHADJFE.Split(FOLNGIKNDAM.BMJKGGMKMKC);
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(FOLNGIKNDAM.CKOIMEADDLI);
			if (array2.Length == 2)
			{
				string bDIEBJOKKBI = array2[0];
				string gAOLLCBEAPP = array2[1];
				CriWareAudioController.JBBOLFPILAB(bDIEBJOKKBI, gAOLLCBEAPP);
			}
			else
			{
				Debug.LogError("错误的音效配置：" + LJOKKHADJFE + "! 请确保配置正确的sheet和name全路径");
			}
		}
	}

	public static void NPHMIBDANLB(string LJOKKHADJFE)
	{
		if (CriWareAudioController.IMEHFOJFKKB == null)
		{
			return;
		}
		string[] array = LJOKKHADJFE.Split(FOLNGIKNDAM.BMJKGGMKMKC);
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(FOLNGIKNDAM.CKOIMEADDLI);
			if (array2.Length == 2)
			{
				string bDIEBJOKKBI = array2[0];
				string gAOLLCBEAPP = array2[1];
				CriWareAudioController.GFGNMJLDJEM(bDIEBJOKKBI, gAOLLCBEAPP);
			}
			else
			{
				Debug.LogError("错误的音效配置：" + LJOKKHADJFE + "! 请确保配置正确的sheet和name全路径");
			}
		}
	}

	public static void MOGDNOHENCJ(int IHCHOJFOAAJ)
	{
		if (!(CriWareAudioController.IMEHFOJFKKB == null))
		{
			PBFHMIAFLMF dataById = LKPKEOCIFAI.KFHLCPMNANK.GetDataById(IHCHOJFOAAJ);
			if (dataById != null)
			{
				MOGDNOHENCJ(dataById.OALBLBHCHJH);
			}
		}
	}

	public static bool BIGFBIMBBLH(int IHCHOJFOAAJ, out string HEBLKCKHGKI, out PIHHLFFNOCK BEBFPFAFNNB, bool JJILELKKDLH = true)
	{
		HEBLKCKHGKI = string.Empty;
		BEBFPFAFNNB = PIHHLFFNOCK.NoneCategory;
		if (LKPKEOCIFAI.KFHLCPMNANK == null || IHCHOJFOAAJ == 0)
		{
			return false;
		}
		PBFHMIAFLMF dataById = LKPKEOCIFAI.KFHLCPMNANK.GetDataById(IHCHOJFOAAJ, ignoreEmpty: true);
		if (dataById != null)
		{
			HEBLKCKHGKI = dataById.OALBLBHCHJH;
			if (!string.IsNullOrEmpty(HEBLKCKHGKI))
			{
				HEBLKCKHGKI = HEBLKCKHGKI.Replace('\\', '/');
			}
			if (!string.IsNullOrEmpty(HEBLKCKHGKI) && APBHHJMBOJF(dataById.DNJKIJKGJMI, out BEBFPFAFNNB))
			{
				return true;
			}
		}
		if (JJILELKKDLH)
		{
			NKPCJIMOOLG.NHADPLDNKPF($"缺少指定音效ID：{IHCHOJFOAAJ}，或者audioType类型不支持");
		}
		return false;
	}

	public static void LDNBJAEBIGI()
	{
		GIHGGCIHBLK(30119);
		CriWareAudioController.IMIOPINBCLD();
		CriWareAudioController.CurBGMLabel = string.Empty;
		CriWareAudioController.s_CurBGMCue = string.Empty;
		CriWareAudioController.s_CurBGMSheet = string.Empty;
	}

	public static void NJBNBKIMMBB(int IHCHOJFOAAJ, PIHHLFFNOCK PAPJDGEPNMB = PIHHLFFNOCK.Sound)
	{
		if (IHCHOJFOAAJ != 0 && LKPKEOCIFAI.PCHOPDFEJAH.GetDataById(IHCHOJFOAAJ, ignoreEmpty: true) != null)
		{
			uint num = LKPKEOCIFAI.PCHOPDFEJAH.GetDataById(IHCHOJFOAAJ).AOECDNMGOLO;
			PBFHMIAFLMF dataById = LKPKEOCIFAI.KFHLCPMNANK.GetDataById(num, ignoreEmpty: true);
			if (dataById != null)
			{
				PADJHECFOCO(dataById.OALBLBHCHJH, PAPJDGEPNMB);
			}
		}
		else
		{
			NKPCJIMOOLG.NHADPLDNKPF("缺少指定音效ID：" + IHCHOJFOAAJ);
		}
	}

	public static void MOGDNOHENCJ(string LJOKKHADJFE)
	{
		string[] array = LJOKKHADJFE.Split(FOLNGIKNDAM.BMJKGGMKMKC);
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(FOLNGIKNDAM.CKOIMEADDLI);
			if (array2.Length == 2)
			{
				string bDIEBJOKKBI = array2[0];
				string gAOLLCBEAPP = array2[1];
				CriWareAudioController.OFEHJKCGAFF(bDIEBJOKKBI, gAOLLCBEAPP);
			}
			else
			{
				Debug.LogError("错误的音效配置：" + LJOKKHADJFE + "! 请确保配置正确的sheet和name全路径");
			}
		}
	}

	public static void JFOPOFOAAHD(string LJOKKHADJFE)
	{
		string[] array = LJOKKHADJFE.Split(FOLNGIKNDAM.CKOIMEADDLI);
		if (array.Length == 2)
		{
			string bDIEBJOKKBI = array[0];
			string gAOLLCBEAPP = array[1];
			CriWareAudioController.AMKNLFKIFDO(bDIEBJOKKBI, gAOLLCBEAPP);
		}
	}

	public static void PADJHECFOCO(string LJOKKHADJFE, PIHHLFFNOCK PAPJDGEPNMB, GameObject OLHEHALKJGM = null, GameObject JLBBIEIJHOE = null, string JKHGACPNEMP = null, string NKBLLIDEIHL = null, string[] KGGIHHCFEMI = null, string[] JBEENJPEHNA = null, float GMLNMKJCLGK = 1f, bool OEHIBBCOGFI = false)
	{
		switch (PAPJDGEPNMB)
		{
		case PIHHLFFNOCK.Sound:
			AMKNLFKIFDO(LJOKKHADJFE, OLHEHALKJGM, JLBBIEIJHOE, JKHGACPNEMP, NKBLLIDEIHL, KGGIHHCFEMI, JBEENJPEHNA, PHIJBHMFKMN: false, OEHIBBCOGFI, PAPJDGEPNMB);
			break;
		case PIHHLFFNOCK.Voice:
			BDMJNEDNEBM(LJOKKHADJFE, OLHEHALKJGM, JLBBIEIJHOE, JKHGACPNEMP, NKBLLIDEIHL, OEHIBBCOGFI, PAPJDGEPNMB);
			break;
		case PIHHLFFNOCK.BattleSound:
			COPHHBFHPJM(LJOKKHADJFE, OLHEHALKJGM, JLBBIEIJHOE, JKHGACPNEMP, NKBLLIDEIHL, KGGIHHCFEMI, JBEENJPEHNA, GMLNMKJCLGK * NLABLHIAPKE(), OEHIBBCOGFI, PAPJDGEPNMB);
			break;
		case PIHHLFFNOCK.BattleNoSpeedUp:
			COPHHBFHPJM(LJOKKHADJFE, OLHEHALKJGM, JLBBIEIJHOE, JKHGACPNEMP, NKBLLIDEIHL, KGGIHHCFEMI, JBEENJPEHNA, GMLNMKJCLGK, OEHIBBCOGFI, PAPJDGEPNMB);
			break;
		case PIHHLFFNOCK.BGMSound:
			PEFGABHKBJH(LJOKKHADJFE, 0, JKHGACPNEMP, NKBLLIDEIHL, JGCLFAOLKDD: false, PAPJDGEPNMB);
			break;
		case PIHHLFFNOCK.BGEffect:
			FKDEFLOOFDH(LJOKKHADJFE, OLHEHALKJGM, JLBBIEIJHOE, JKHGACPNEMP, NKBLLIDEIHL, PAPJDGEPNMB);
			break;
		case PIHHLFFNOCK.StreamingSound:
			AMKNLFKIFDO(LJOKKHADJFE, OLHEHALKJGM, JLBBIEIJHOE, JKHGACPNEMP, NKBLLIDEIHL, KGGIHHCFEMI, JBEENJPEHNA, PHIJBHMFKMN: true, OEHIBBCOGFI, PAPJDGEPNMB);
			break;
		case PIHHLFFNOCK.LoadingPanel:
			GCPEBKCMAHP(LJOKKHADJFE, PAPJDGEPNMB);
			break;
		}
	}

	public static void JMNDMIHKECG(string LJOKKHADJFE)
	{
		string[] array = LJOKKHADJFE.Split(FOLNGIKNDAM.BMJKGGMKMKC);
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(FOLNGIKNDAM.CKOIMEADDLI);
			if (array2.Length == 2)
			{
				string bDIEBJOKKBI = array2[0];
				string gAOLLCBEAPP = array2[1];
				CriWareAudioController.GCFEHKPHMEE(bDIEBJOKKBI, gAOLLCBEAPP);
			}
			else
			{
				Debug.LogError("错误的音效配置：" + LJOKKHADJFE + "! 请确保配置正确的sheet和name全路径");
			}
		}
	}

	public static void MMNDAHJOHCB(RepeatedField<int> PAGMKAEHAIO)
	{
		foreach (int item in PAGMKAEHAIO)
		{
			GIHGGCIHBLK(item);
		}
	}

	public static void COPHHBFHPJM(string LJOKKHADJFE, GameObject OLHEHALKJGM = null, GameObject JLBBIEIJHOE = null, string JKHGACPNEMP = null, string NKBLLIDEIHL = null, string[] KGGIHHCFEMI = null, string[] JBEENJPEHNA = null, float GMLNMKJCLGK = 1f, bool OEHIBBCOGFI = false, PIHHLFFNOCK PAPJDGEPNMB = PIHHLFFNOCK.BattleSound)
	{
		if (!OEHIBBCOGFI && CriWareAudioController.IsSlgMaskOn)
		{
			return;
		}
		string[] array = LJOKKHADJFE.Split(FOLNGIKNDAM.BMJKGGMKMKC);
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(FOLNGIKNDAM.CKOIMEADDLI);
			if (array2.Length == 2)
			{
				string bDIEBJOKKBI = array2[0];
				string gAOLLCBEAPP = array2[1];
				CriWareAudioController.BGCIIBBGDOD(bDIEBJOKKBI, gAOLLCBEAPP, OLHEHALKJGM, JLBBIEIJHOE, GMLNMKJCLGK, JKHGACPNEMP, NKBLLIDEIHL, KGGIHHCFEMI, JBEENJPEHNA, PAPJDGEPNMB);
			}
			else
			{
				Debug.LogError("错误的音效配置：" + LJOKKHADJFE + "! 请确保配置正确的sheet和name全路径");
			}
		}
	}

	private static void AMKNLFKIFDO(string LJOKKHADJFE, GameObject OLHEHALKJGM = null, GameObject JLBBIEIJHOE = null, string JKHGACPNEMP = null, string NKBLLIDEIHL = null, string[] KGGIHHCFEMI = null, string[] JBEENJPEHNA = null, bool PHIJBHMFKMN = false, bool OEHIBBCOGFI = false, PIHHLFFNOCK PAPJDGEPNMB = PIHHLFFNOCK.Sound)
	{
		if (OEHIBBCOGFI || !CriWareAudioController.IsSlgMaskOn)
		{
			string[] array = LJOKKHADJFE.Split(FOLNGIKNDAM.CKOIMEADDLI);
			_ = array.Length;
			_ = 2;
			if (array.Length == 2)
			{
				string bDIEBJOKKBI = array[0];
				string gAOLLCBEAPP = array[1];
				CriWareAudioController.AMKNLFKIFDO(bDIEBJOKKBI, gAOLLCBEAPP, OLHEHALKJGM, JLBBIEIJHOE, JKHGACPNEMP, NKBLLIDEIHL, KGGIHHCFEMI, JBEENJPEHNA, PHIJBHMFKMN, PAPJDGEPNMB);
			}
		}
	}

	public static void PEFGABHKBJH(string LJOKKHADJFE, int OFEAMDIDEMG = 0, string JKHGACPNEMP = null, string NKBLLIDEIHL = null, bool JGCLFAOLKDD = false, PIHHLFFNOCK PAPJDGEPNMB = PIHHLFFNOCK.BGMSound)
	{
		string[] array = LJOKKHADJFE.Split(FOLNGIKNDAM.BMJKGGMKMKC);
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(FOLNGIKNDAM.CKOIMEADDLI);
			if (array2.Length == 2)
			{
				string bDIEBJOKKBI = array2[0];
				string gAOLLCBEAPP = array2[1];
				CriWareAudioController.NBHMHMBKFDF(bDIEBJOKKBI, gAOLLCBEAPP, OFEAMDIDEMG, JKHGACPNEMP, NKBLLIDEIHL, JGCLFAOLKDD, PAPJDGEPNMB);
			}
			else
			{
				Debug.LogError("错误的音效配置：" + LJOKKHADJFE + "! 请确保配置正确的sheet和name全路径");
			}
		}
	}

	public static bool BIKDKDKMMAF(int CFOJAGIBLJB, out PIHHLFFNOCK BEBFPFAFNNB)
	{
		PBFHMIAFLMF dataById = LKPKEOCIFAI.KFHLCPMNANK.GetDataById(CFOJAGIBLJB, ignoreEmpty: true);
		if (dataById != null && APBHHJMBOJF(dataById.NLDHJCNFKCF, out var MBLPFGDKBDM))
		{
			BEBFPFAFNNB = MBLPFGDKBDM;
			return true;
		}
		BEBFPFAFNNB = PIHHLFFNOCK.NoneCategory;
		return false;
	}

	public static void MBOIIFIOBIN(string KAILFNFONHF)
	{
		if (KAILFNFONHF.Contains(","))
		{
			string[] array = KAILFNFONHF.Split(FOLNGIKNDAM.DLOCGCPIOLD);
			{
				foreach (AudioDebug item in KPPFCCHHIGA)
				{
					string[] array2 = array;
					foreach (string text in array2)
					{
						if (!MFOJJCADFLK.FNGCCMMKDEK(text) && item.Text.text.Contains(text))
						{
							item.Reset();
						}
					}
				}
				return;
			}
		}
		foreach (AudioDebug item2 in KPPFCCHHIGA)
		{
			if (item2.Text.text.Contains(KAILFNFONHF))
			{
				item2.Reset();
			}
		}
	}

	public static void FOCAJLGDIHB(int CFOJAGIBLJB, GameObject OLHEHALKJGM, GameObject JLBBIEIJHOE = null, int EHHGIPJCGNJ = 0, int LBHNIGPAMBA = 1, float OFMJKELJMAL = 1f, string JKHGACPNEMP = null, string NKBLLIDEIHL = null, string[] KGGIHHCFEMI = null, string[] JBEENJPEHNA = null)
	{
		string BDIEBJOKKBI;
		string IPOOHDCBDBG;
		PIHHLFFNOCK BEBFPFAFNNB;
		if (CFOJAGIBLJB == 0)
		{
			NKPCJIMOOLG.NHADPLDNKPF("开火loop音效ID为空，跳过播放");
		}
		else if (ICPHCBHKMOM(CFOJAGIBLJB, out BDIEBJOKKBI, out IPOOHDCBDBG, out BEBFPFAFNNB))
		{
			if (BEBFPFAFNNB != PIHHLFFNOCK.BattleSound && BEBFPFAFNNB != PIHHLFFNOCK.BattleNoSpeedUp)
			{
				NKPCJIMOOLG.NHADPLDNKPF($"开火loop音效ID：{CFOJAGIBLJB} 的audioType={BEBFPFAFNNB}，仅支持BattleSound或BattleNoSpeedUp");
			}
			else
			{
				CriWareAudioController.EJOCNHJHOOC(BDIEBJOKKBI, IPOOHDCBDBG, OLHEHALKJGM, JLBBIEIJHOE, EHHGIPJCGNJ, LBHNIGPAMBA, OFMJKELJMAL, JKHGACPNEMP, NKBLLIDEIHL, KGGIHHCFEMI, JBEENJPEHNA, BEBFPFAFNNB);
			}
		}
	}

	public static List<string> LLLFKIJCKCF(string FGLIGEOLJLN)
	{
		if (string.IsNullOrEmpty(FGLIGEOLJLN))
		{
			return null;
		}
		if (HOMJKCMHFCE.GKFEFILPIFB(FGLIGEOLJLN, out var OKJFAENFLCA))
		{
			return OKJFAENFLCA;
		}
		return null;
	}

	public static void NKKGDLBIJJL(int IHCHOJFOAAJ, GameObject OLHEHALKJGM = null, GameObject JLBBIEIJHOE = null, string JKHGACPNEMP = null, string NKBLLIDEIHL = null, bool OEHIBBCOGFI = false)
	{
		try
		{
			GIHGGCIHBLK(IHCHOJFOAAJ, OLHEHALKJGM, JKHGACPNEMP, NKBLLIDEIHL, null, null, 1f, OEHIBBCOGFI, JLBBIEIJHOE);
		}
		finally
		{
		}
	}

	public static bool HEIPLFPIEDA(int IHCHOJFOAAJ, GameObject AGFOOEIJDHF, string JKHGACPNEMP = null, string NKBLLIDEIHL = null, bool OEHIBBCOGFI = false, List<CriAtomExPlayback> AMPJEGJMOPG = null)
	{
		if (!BIGFBIMBBLH(IHCHOJFOAAJ, out var HEBLKCKHGKI, out var BEBFPFAFNNB) || BEBFPFAFNNB != PIHHLFFNOCK.Voice)
		{
			return false;
		}
		GBHEBPMFKAC(HEBLKCKHGKI, AGFOOEIJDHF, JKHGACPNEMP, NKBLLIDEIHL, OEHIBBCOGFI, AMPJEGJMOPG);
		return true;
	}

	internal static void FHNOAKBJLBJ(int IHCHOJFOAAJ, string LJOKKHADJFE, PlayableDirector DGHDEHALJAN, GameObject AGFOOEIJDHF, long FCLJJBBIDIB, string JKHGACPNEMP, string NKBLLIDEIHL, List<CriAtomExPlayback> AMPJEGJMOPG, string[] KGGIHHCFEMI, string[] JBEENJPEHNA)
	{
		GBHEBPMFKAC(LJOKKHADJFE, AGFOOEIJDHF, JKHGACPNEMP, NKBLLIDEIHL, OEHIBBCOGFI: true, AMPJEGJMOPG, KGGIHHCFEMI, JBEENJPEHNA);
	}

	public static void MIIEONNGKPC(string LJOKKHADJFE, GameObject LLJMDMEOLKJ)
	{
		if (CriWareAudioController.IMEHFOJFKKB == null)
		{
			return;
		}
		string[] array = LJOKKHADJFE.Split(FOLNGIKNDAM.BMJKGGMKMKC);
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(FOLNGIKNDAM.CKOIMEADDLI);
			if (array2.Length == 2)
			{
				string bDIEBJOKKBI = array2[0];
				string gAOLLCBEAPP = array2[1];
				CriWareAudioController.LIDNPINJGHD(bDIEBJOKKBI, gAOLLCBEAPP, LLJMDMEOLKJ);
			}
			else
			{
				Debug.LogError("错误的音效配置：" + LJOKKHADJFE + "! 请确保配置正确的sheet和name全路径");
			}
		}
	}

	public static bool PFAAGMOBFOF(int IHCHOJFOAAJ)
	{
		while (IHCHOJFOAAJ >= 1000)
		{
			IHCHOJFOAAJ /= 10;
		}
		return IHCHOJFOAAJ == 112;
	}

	public static void FHDBJEBELGP(int DFHMOBBEIOL)
	{
		DPPCEEFOKPG dataById = LKPKEOCIFAI.HOMCOAOACPP.GetDataById(DFHMOBBEIOL);
		if (dataById == null || dataById.OALBLBHCHJH.Length == 0)
		{
			LoggerHelper.Error($"BGMId不存在：{DFHMOBBEIOL}!");
			return;
		}
		PBFHMIAFLMF dataById2 = LKPKEOCIFAI.KFHLCPMNANK.GetDataById(dataById.OALBLBHCHJH[0]);
		if (dataById2 == null)
		{
			LoggerHelper.Error($"BGM对应的音效Id不存在：BGMId:{DFHMOBBEIOL}, AudioID:{dataById.OALBLBHCHJH[0]}!");
		}
		else
		{
			PEFGABHKBJH(dataById2.OALBLBHCHJH, (int)dataById.OFEAMDIDEMG, dataById.JKHGACPNEMP, dataById.ELNHEKLHDIE);
		}
	}

	private static Vector3 HHJBGLIMLPF(GameObject IEELGIJIDAL, Vector3 NKKAKNLKIIK)
	{
		Vector3 position = IEELGIJIDAL.transform.position;
		return new Vector3(position.x + Random.Range(-0.8f, 0.8f), position.y + NKKAKNLKIIK.y, position.z + Random.Range(-0.8f, 0.8f));
	}

	public static void GBHEBPMFKAC(string LJOKKHADJFE, GameObject AGFOOEIJDHF, string JKHGACPNEMP = null, string NKBLLIDEIHL = null, bool OEHIBBCOGFI = false, List<CriAtomExPlayback> AMPJEGJMOPG = null, string[] KGGIHHCFEMI = null, string[] JBEENJPEHNA = null)
	{
		if ((!OEHIBBCOGFI && CriWareAudioController.IsSlgMaskOn) || string.IsNullOrEmpty(LJOKKHADJFE))
		{
			return;
		}
		if (AMPJEGJMOPG != null && AMPJEGJMOPG.Count > 20)
		{
			AMPJEGJMOPG.RemoveAll((CriAtomExPlayback playback) => playback.status == CriAtomExPlayback.Status.Removed);
		}
		string[] array = LJOKKHADJFE.Split(FOLNGIKNDAM.BMJKGGMKMKC);
		foreach (string text in array)
		{
			string[] array2 = text.Split(FOLNGIKNDAM.CKOIMEADDLI);
			if (array2.Length != 2)
			{
				LoggerHelper.Error("[CriWare Audio] Invalid owned Voice path: " + text + ". Expected sheet/cue.");
				continue;
			}
			CriAtomExPlayback item = CriWareAudioController.GBHEBPMFKAC(array2[0], array2[1], AGFOOEIJDHF, JKHGACPNEMP, NKBLLIDEIHL, KGGIHHCFEMI, JBEENJPEHNA);
			if (item.id != uint.MaxValue)
			{
				AMPJEGJMOPG?.Add(item);
			}
		}
	}

	public static bool APBHHJMBOJF(uint BEBFPFAFNNB, out PIHHLFFNOCK MBLPFGDKBDM)
	{
		MBLPFGDKBDM = PIHHLFFNOCK.Sound;
		switch (BEBFPFAFNNB)
		{
		case 1u:
		case 2u:
			MBLPFGDKBDM = PIHHLFFNOCK.Sound;
			return true;
		case 3u:
		case 4u:
			MBLPFGDKBDM = PIHHLFFNOCK.BGMSound;
			return true;
		case 5u:
			MBLPFGDKBDM = PIHHLFFNOCK.BattleSound;
			return true;
		case 6u:
			MBLPFGDKBDM = PIHHLFFNOCK.BattleNoSpeedUp;
			return true;
		case 7u:
		case 8u:
			MBLPFGDKBDM = PIHHLFFNOCK.Voice;
			return true;
		case 9u:
			MBLPFGDKBDM = PIHHLFFNOCK.BGEffect;
			return true;
		case 10u:
			MBLPFGDKBDM = PIHHLFFNOCK.StreamingSound;
			return true;
		case 11u:
			MBLPFGDKBDM = PIHHLFFNOCK.LoadingPanel;
			return true;
		default:
			return false;
		}
	}

	public static bool HOMPJGPKJNM(long IHCHOJFOAAJ, GameObject OLHEHALKJGM = null)
	{
		PAJACDPGGCJ dataById = LKPKEOCIFAI.PCHOPDFEJAH.GetDataById(IHCHOJFOAAJ, ignoreEmpty: true);
		if (dataById != null)
		{
			uint num = dataById.AOECDNMGOLO;
			PBFHMIAFLMF dataById2 = LKPKEOCIFAI.KFHLCPMNANK.GetDataById(num, ignoreEmpty: true);
			if (dataById2 != null)
			{
				string[] array = dataById2.OALBLBHCHJH.Split(FOLNGIKNDAM.BMJKGGMKMKC);
				if (array.Length == 2)
				{
					string bDIEBJOKKBI = array[0];
					string gAOLLCBEAPP = array[1];
					return CriWareAudioController.HOMPJGPKJNM(bDIEBJOKKBI, gAOLLCBEAPP, OLHEHALKJGM);
				}
			}
		}
		else
		{
			NKPCJIMOOLG.NHADPLDNKPF("缺少指定音效ID：" + IHCHOJFOAAJ);
		}
		return false;
	}

	public static void BGDBJAEOCMN(int IHCHOJFOAAJ, GameObject CELFFGEOFKA = null)
	{
		if (LKPKEOCIFAI.KFHLCPMNANK == null || IHCHOJFOAAJ == 0)
		{
			return;
		}
		PBFHMIAFLMF dataById = LKPKEOCIFAI.KFHLCPMNANK.GetDataById(IHCHOJFOAAJ, ignoreEmpty: true);
		if (dataById != null && APBHHJMBOJF(dataById.DNJKIJKGJMI, out var MBLPFGDKBDM))
		{
			string lJOKKHADJFE = dataById.OALBLBHCHJH;
			switch (MBLPFGDKBDM)
			{
			case PIHHLFFNOCK.Sound:
				NPHMIBDANLB(lJOKKHADJFE);
				break;
			case PIHHLFFNOCK.BattleSound:
			case PIHHLFFNOCK.BattleNoSpeedUp:
				MIIEONNGKPC(lJOKKHADJFE, CELFFGEOFKA);
				break;
			case PIHHLFFNOCK.Voice:
				CriWareAudioController.NIFKNICFMKK(CELFFGEOFKA);
				break;
			case PIHHLFFNOCK.BGMSound:
				CriWareAudioController.AHLADIMICNF();
				break;
			case PIHHLFFNOCK.BGEffect:
				KNIKIAHLHPM(lJOKKHADJFE);
				break;
			case PIHHLFFNOCK.StreamingSound:
				NPHMIBDANLB(lJOKKHADJFE);
				break;
			}
		}
		else
		{
			NKPCJIMOOLG.NHADPLDNKPF($"缺少指定音效ID：{IHCHOJFOAAJ}，或者audioType类型不支持");
		}
	}
}
