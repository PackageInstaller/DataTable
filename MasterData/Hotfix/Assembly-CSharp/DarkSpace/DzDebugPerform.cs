using UnityEngine;

namespace DarkSpace;

public class DzDebugPerform : DzMonoDebugBase<DzDebugPerform>
{
	private const string FAKDBNJGMNA = "ShowPerformLog";

	private const string DLBFMFIHFIM = "隐藏表演日志";

	private const string HKDOLPBODNA = "显示表演日志";

	public static bool Show = false;

	private static string NPKGGGHLCMF = "";

	public override string NFOHNMBCPAM()
	{
		return "暗区表演信息";
	}

	private void Awake()
	{
		if (PlayerPrefs.HasKey("ShowPerformLog"))
		{
			Show = PlayerPrefs.GetInt("ShowPerformLog") == 1;
		}
		NPKGGGHLCMF = (Show ? "隐藏表演日志" : "显示表演日志");
	}

	private void CFMOLPEIGBJ()
	{
		Show = !Show;
		NPKGGGHLCMF = (Show ? "隐藏表演日志" : "显示表演日志");
		if (Show)
		{
			PlayerPrefs.SetInt("ShowPerformLog", 1);
		}
		else
		{
			PlayerPrefs.DeleteKey("ShowPerformLog");
		}
		PlayerPrefs.Save();
	}
}
