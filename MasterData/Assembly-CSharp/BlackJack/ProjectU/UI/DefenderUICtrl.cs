using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using BlackJack.UtilityTools;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DefenderUICtrl : UIControllerBase
{
	private GameObject m_headFrameObj;

	private GameObject m_nameplateObj;

	private GameObject m_plaqueObj;

	private Sprite m_defaultQualityImg;

	[AutoBind("./HeadFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_playerHeadDummy;

	[AutoBind("./HeadFrameDummy/AvatarImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_playerAvatarImg;

	[AutoBind("./HeadFrameDummy/QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_playerQualityImg;

	[AutoBind("./HeadFrameDummy/LevelGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_playerLevelText;

	[AutoBind("./NameTagDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_playerNameDummy;

	[AutoBind("./NameTagDummy/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_playerName;

	[AutoBind("./TotalPowerGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_playerTotalPower;

	[AutoBind("./SectsGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_playerForce;

	[AutoBind("./Plaque", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_plaqueDummy;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_defaultQualityImg = m_playerQualityImg.sprite;
	}

	public void UpdateDefenderUI(SBSectMatchUserSummary _1, bool _1 = false)
	{
		if (_1 == null || _1.DefencePlayerInfo == null)
		{
			Debug.LogError("matchedPlayer == null || matchedPlayer.DefencePlayerInfo == null");
			return;
		}
		if (!_1.DefencePlayerInfo.IsRobot && _1.DefencePlayerSummaryInfo == null)
		{
			Debug.LogError("matchedPlayer.BaseUserSummary == null");
			return;
		}
		ConfigDataSelfBuildSectRobotDefenceInfo configDataSelfBuildSectRobotDefenceInfo = null;
		if (_1.DefencePlayerInfo.IsRobot && int.TryParse(_1.DefencePlayerInfo.UserId, out var result))
		{
			configDataSelfBuildSectRobotDefenceInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectRobotDefenceInfo(result);
		}
		if (m_headFrameObj != null)
		{
			Object.Destroy(m_headFrameObj);
		}
		if (m_nameplateObj != null)
		{
			Object.Destroy(m_nameplateObj);
		}
		if (_1.DefencePlayerInfo.IsRobot && configDataSelfBuildSectRobotDefenceInfo != null)
		{
			GameObject asset = AssetUtility.GetAsset<GameObject>(UIUtility.GetPlayerHeadFrameName(configDataSelfBuildSectRobotDefenceInfo.HeadFrameInfo));
			if (asset != null)
			{
				m_headFrameObj = GameObjectInstanteUtil.Instantiate(asset, m_playerHeadDummy.transform);
				m_headFrameObj.transform.SetSiblingIndex(1);
				UIUtility.SetCircleRarityImg((int)UIUtility.GetItemRarity(configDataSelfBuildSectRobotDefenceInfo.HeadFrameInfo, ItemType.ItemType_Character), m_playerQualityImg);
			}
			else
			{
				m_playerQualityImg.SetSpriteSafely(m_defaultQualityImg);
			}
			string playerSmallHeadIconImageName = UIUtility.GetPlayerSmallHeadIconImageName(configDataSelfBuildSectRobotDefenceInfo.HeadInfo);
			m_playerAvatarImg.SetSpriteSafely(AssetUtility.GetSprite(playerSmallHeadIconImageName));
			GameObject asset2 = AssetUtility.GetAsset<GameObject>(UIUtility.GetPlayerNameplate(configDataSelfBuildSectRobotDefenceInfo.Nameplate));
			if (asset2 != null)
			{
				m_nameplateObj = GameObjectInstanteUtil.Instantiate(asset2, m_playerNameDummy.transform);
				m_nameplateObj.transform.SetAsFirstSibling();
			}
			m_playerName.SetTextSafely(configDataSelfBuildSectRobotDefenceInfo.Name);
		}
		else if (_1.DefencePlayerSummaryInfo != null)
		{
			GameObject asset3 = AssetUtility.GetAsset<GameObject>(UIUtility.GetPlayerHeadFrameName(HeadIconTools.GetHeadFrame(_1.DefencePlayerSummaryInfo.HeadIcon)));
			if (asset3 != null)
			{
				m_headFrameObj = GameObjectInstanteUtil.Instantiate(asset3, m_playerHeadDummy.transform);
				m_headFrameObj.transform.SetSiblingIndex(1);
				string headRarityPathByHeadIcon = UIUtility.GetHeadRarityPathByHeadIcon(_1.DefencePlayerSummaryInfo.HeadIcon);
				m_playerQualityImg.SetSpriteSafely(AssetUtility.GetSprite(headRarityPathByHeadIcon));
			}
			else
			{
				m_playerQualityImg.SetSpriteSafely(m_defaultQualityImg);
			}
			string headSmallIconNameByHeadIcon = UIUtility.GetHeadSmallIconNameByHeadIcon(_1.DefencePlayerSummaryInfo.HeadIcon);
			m_playerAvatarImg.SetSpriteSafely(AssetUtility.GetSprite(headSmallIconNameByHeadIcon));
			GameObject asset4 = AssetUtility.GetAsset<GameObject>(UIUtility.GetPlayerNameplate(_1.DefencePlayerSummaryInfo.EquipTitleId));
			if (asset4 != null)
			{
				m_nameplateObj = GameObjectInstanteUtil.Instantiate(asset4, m_playerNameDummy.transform);
				m_nameplateObj.transform.SetAsFirstSibling();
			}
			m_playerName.SetTextSafely(_1.DefencePlayerSummaryInfo.Name);
		}
		else
		{
			Debug.LogError("matchedPlayer.DefencePlayerInfo not robot and BaseUserSummary is null!");
		}
		if (m_plaqueObj != null)
		{
			Object.Destroy(m_plaqueObj);
		}
		if (m_plaqueDummy != null)
		{
			GameObject asset5 = AssetUtility.GetAsset<GameObject>(SBSectHomeUIUtil.GetPlaquePrefabPath(_1.DefencePlayerInfo.PlaqueStyleId));
			if (asset5 != null)
			{
				m_plaqueObj = GameObjectInstanteUtil.Instantiate(asset5, m_plaqueDummy.transform);
			}
		}
		int num = ((_1.DefencePlayerSummaryInfo == null) ? GameStaticVar.gamePlayer._0024VdD() : _1.DefencePlayerSummaryInfo.Level);
		m_playerLevelText.SetTextSafely(num);
		m_playerForce.SetTextSafely(_1.DefencePlayerInfo.Force);
		if (_1)
		{
			m_playerTotalPower.SetTextSafely((_1.CurRank <= 0) ? StringTableId.StringTableId_SBSectNotInRank.GetString() : _1.CurRank.ToString());
			return;
		}
		int num2 = 0;
		SBSectChallengeInfo sBSectChallengeInfo = GameStaticVar.gamePlayer._0024BYD();
		if (sBSectChallengeInfo != null)
		{
			foreach (KeyValuePair<int, SBSectCityDefenceInfo> cityDefenceInfo in sBSectChallengeInfo.DefenderInfo.CityDefenceInfos)
			{
				num2 += sBSectChallengeInfo.DefenderInfo._0024qlb(cityDefenceInfo.Key, num);
			}
		}
		m_playerTotalPower.SetTextSafely(num2);
	}
}
