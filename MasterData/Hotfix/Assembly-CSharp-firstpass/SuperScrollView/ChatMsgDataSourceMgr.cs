using System.Collections.Generic;
using UnityEngine;

namespace SuperScrollView;

public class ChatMsgDataSourceMgr : MonoBehaviour
{
	private Dictionary<int, AHFDEPMDELP> PMIIBJCHNPF = new Dictionary<int, AHFDEPMDELP>();

	private List<GOMAMKBPEDM> PLKMOILBNPP = new List<GOMAMKBPEDM>();

	private static ChatMsgDataSourceMgr BJNGHCLFJAL = null;

	private static string[] EANEEBJJLLA = new string[5] { "Support ListView and GridView.", "Support Infinity Vertical and Horizontal ScrollView.", "Support items in different sizes such as widths or heights. Support items with unknown size at init time.", "Support changing item count and item size at runtime. Support looping items such as spinners. Support item padding.", "Use only one C# script to help the UGUI ScrollRect to support any count items with high performance." };

	private static string[] DPPPLHAJIIM = new string[4] { "grid_pencil_128_g2", "grid_flower_200_3", "grid_pencil_128_g3", "grid_flower_200_7" };

	public static ChatMsgDataSourceMgr GMBACJEEACH
	{
		get
		{
			if (BJNGHCLFJAL == null)
			{
				BJNGHCLFJAL = Object.FindObjectOfType<ChatMsgDataSourceMgr>();
			}
			return BJNGHCLFJAL;
		}
	}

	public int HKCELMFCHDO => PLKMOILBNPP.Count;

	private void Awake()
	{
		LPGHBBNLIFA();
	}

	public AHFDEPMDELP LKENLFBKCJG(int LJIENOJBGKM)
	{
		AHFDEPMDELP value = null;
		if (PMIIBJCHNPF.TryGetValue(LJIENOJBGKM, out value))
		{
			return value;
		}
		return null;
	}

	private void NGJJPIOECEG()
	{
		PLKMOILBNPP.Clear();
		int num = EANEEBJJLLA.Length;
		int num2 = DPPPLHAJIIM.Length;
		for (int i = 0; i < 100; i++)
		{
			GOMAMKBPEDM gOMAMKBPEDM = new GOMAMKBPEDM();
			gOMAMKBPEDM.FAFFEJFDDEC = (LOILHDAELOJ)(Random.Range(0, 99) % 2);
			gOMAMKBPEDM.MHDKHAHALFJ = Random.Range(0, 99) % 2;
			gOMAMKBPEDM.GAKBJLDDCFA = EANEEBJJLLA[Random.Range(0, 99) % num];
			gOMAMKBPEDM.MIFKMFMPDGL = DPPPLHAJIIM[Random.Range(0, 99) % num2];
			PLKMOILBNPP.Add(gOMAMKBPEDM);
		}
	}

	public void LPGHBBNLIFA()
	{
		PMIIBJCHNPF.Clear();
		AHFDEPMDELP aHFDEPMDELP = new AHFDEPMDELP();
		aHFDEPMDELP.DOJFCNDMCNB = "grid_pencil_128_g8";
		aHFDEPMDELP.HHIGMHJBDFC = 0;
		aHFDEPMDELP.IELMFHBLJPM = "Jaci";
		PMIIBJCHNPF.Add(aHFDEPMDELP.HHIGMHJBDFC, aHFDEPMDELP);
		aHFDEPMDELP = new AHFDEPMDELP();
		aHFDEPMDELP.DOJFCNDMCNB = "grid_pencil_128_g5";
		aHFDEPMDELP.HHIGMHJBDFC = 1;
		aHFDEPMDELP.IELMFHBLJPM = "Toc";
		PMIIBJCHNPF.Add(aHFDEPMDELP.HHIGMHJBDFC, aHFDEPMDELP);
		NGJJPIOECEG();
	}

	public void GFKDKFMKPIA()
	{
		int num = EANEEBJJLLA.Length;
		int num2 = DPPPLHAJIIM.Length;
		GOMAMKBPEDM gOMAMKBPEDM = new GOMAMKBPEDM();
		gOMAMKBPEDM.FAFFEJFDDEC = (LOILHDAELOJ)(Random.Range(0, 99) % 2);
		gOMAMKBPEDM.MHDKHAHALFJ = Random.Range(0, 99) % 2;
		gOMAMKBPEDM.GAKBJLDDCFA = EANEEBJJLLA[Random.Range(0, 99) % num];
		gOMAMKBPEDM.MIFKMFMPDGL = DPPPLHAJIIM[Random.Range(0, 99) % num2];
		PLKMOILBNPP.Add(gOMAMKBPEDM);
	}

	public GOMAMKBPEDM KBJECODFKEC(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= PLKMOILBNPP.Count)
		{
			return null;
		}
		return PLKMOILBNPP.get_Item(JFDBEBMJNEE);
	}
}
