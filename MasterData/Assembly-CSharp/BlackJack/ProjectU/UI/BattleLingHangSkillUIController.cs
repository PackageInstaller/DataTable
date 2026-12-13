using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleLingHangSkillUIController : UIControllerBase
{
	[AutoBind("./BuffGroup", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_clickButton;

	[AutoBind("./BuffGroup/TitleGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_nameText;

	[AutoBind("./BuffGroup/TitleGroup/Image1/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_iconImage;

	[AutoBind("./BuffGroup/Desc", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_descText;

	private bool m_isExpanded = true;

	public const string m_resPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/BattleLingHangSkillUIPrefab.prefab";

	public static BattleLingHangSkillUIController Create(Transform _1, bool _1)
	{
		BattleLingHangSkillUIController battleLingHangSkillUIController = GameObjectUtility.AddControllerToGameObject<BattleLingHangSkillUIController>(GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/BattleLingHangSkillUIPrefab.prefab"), _1));
		battleLingHangSkillUIController.SetExpanded(_1);
		return battleLingHangSkillUIController;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_clickButton.onClick.AddListener(OnClickButton);
	}

	public override void Clear()
	{
		m_clickButton.onClick.RemoveListener(OnClickButton);
		base.Clear();
	}

	public void UpdateView(int _1)
	{
		gameObject.SetActiveSafely(_1: false);
		if (!BattleHelper._0024PUb() || _1 <= 0 || !GameStaticVar.gamePlayer._0024ysd(_1))
		{
			return;
		}
		ConfigDataGDTribulationLeaderInfo configDataGDTribulationLeaderInfo = null;
		foreach (ConfigDataGDTribulationLeaderInfo value in ConfigDataLoader.Instance.GetAllConfigDataGDTribulationLeaderInfo().Values)
		{
			if (value.CharId == _1)
			{
				configDataGDTribulationLeaderInfo = value;
				break;
			}
		}
		if (configDataGDTribulationLeaderInfo == null)
		{
			return;
		}
		foreach (int skillId in configDataGDTribulationLeaderInfo.SkillIds)
		{
			if (GameStaticVar.gamePlayer._0024PpD(skillId))
			{
				ConfigDataGDTribulationLeaderSkillInfo configDataGDTribulationLeaderSkillInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLeaderSkillInfo(skillId);
				ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(configDataGDTribulationLeaderSkillInfo.BufId);
				m_nameText.SetTextSafely(configDataGDTribulationLeaderSkillInfo.SkillName);
				m_descText.SetTextSafely(configDataGDTribulationLeaderSkillInfo.SkillDesc);
				if (string.IsNullOrEmpty(configDataActorBufInfo.Icon))
				{
					m_iconImage.transform.parent.SetActiveSafely(_1: false);
				}
				else
				{
					m_iconImage.sprite = AssetUtility.GetSprite(configDataActorBufInfo.Icon);
					m_iconImage.transform.parent.SetActiveSafely(_1: true);
				}
				SetExpanded(m_isExpanded);
				gameObject.SetActiveSafely(_1: true);
				break;
			}
		}
	}

	public void SetExpanded(bool _1)
	{
		m_isExpanded = _1;
		m_descText.SetActiveSafely(m_isExpanded);
	}

	private void OnClickButton()
	{
		SetExpanded(!m_isExpanded);
	}
}
