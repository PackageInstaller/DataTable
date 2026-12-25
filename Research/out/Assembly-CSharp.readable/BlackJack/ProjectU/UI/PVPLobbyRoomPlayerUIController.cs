using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PVPLobbyRoomPlayerUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./HeadGroup/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_playerHeader;

	[AutoBind("./HeadGroup/RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_playerRarity;

	[AutoBind("./HeadGroup/HeadFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_headerFrameDummy;

	[AutoBind("./HeadGroup/LevelImage/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_playerLevel;

	[AutoBind("./HeadGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_playerName;

	[AutoBind("./HeadGroup/NameTagDunmmy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mingPaiDummy;

	[AutoBind("./LevelGroup/IconGroupDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_gradeIconDummy;

	[AutoBind("./LevelGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_grade;

	public void UpdateInfo(PVPLobbyRoomPlayerBaseInfo p1, bool p2)
	{
		if (p1 != null && p1.BaseInfo != null)
		{
			PlayerSimpleInfo baseInfo = p1.BaseInfo;
			UIUtility.SetPlayerHeadIcon(baseInfo.HeadIcon, m_playerHeader, m_playerRarity, m_headerFrameDummy.transform);
			m_playerLevel.SetTextSafely(baseInfo.Level);
			UIUtility.SetPlayerNameplate(m_mingPaiDummy.transform, baseInfo.EquipTitle);
			m_playerName.SetTextSafely(baseInfo.Name);
			PeakArenaUtils.AttachGradeIcon(p1.Grade, m_gradeIconDummy.transform, p3: true);
			ConfigDataPeakArenaDanInfo configDataPeakArenaDanInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaDanInfo(p1.Grade);
			m_grade.SetTextSafely(configDataPeakArenaDanInfo?.Name ?? "— —");
		}
	}
}
