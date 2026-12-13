using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class RelicBattleRankUISkillTipController : UIControllerBase
{
	private RelicBattleRankUICharGroupTipController m_charGroupCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_detailRoot;

	[AutoBind("./Detail/HeroGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_charRoot;

	[AutoBind("./Detail/JiNengGroup/SkillImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_skillImage;

	[AutoBind("./BlackImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_charGroupCtrl = GameObjectUtility.AddControllerToGameObject<RelicBattleRankUICharGroupTipController>(m_charRoot);
		m_backButton.onClick.AddListener(() =>
		{
			ShowOrHidePanel(false, false);
		});
	}

	public void ShowOrHidePanel(bool _1, bool _1)
	{
		m_stateCtrl.SetToUIStateExtra(_1 ? "Show" : "Close", _1);
	}

	public void UpdatePanel(RelicBattleCompletedInfo _1, int _1)
	{
		RelicBattleLevelRecordInfo relicBattleLevelRecordInfo = ((_1 != null && _1.RecordInfos.Count > 0) ? _1.RecordInfos.get_Item(0) : null);
		if (relicBattleLevelRecordInfo != null)
		{
			m_charGroupCtrl.UpdatePanel(relicBattleLevelRecordInfo, _1, relicBattleLevelRecordInfo.SkillDamage);
			SkillTypeEnum skillType = SBSectMechanismUIUtil.GetSkillType(relicBattleLevelRecordInfo.SkillId);
			bool flag = false;
			if (skillType == SkillTypeEnum.PositiveSkill)
			{
				flag = ConfigDataLoader.Instance.GetConfigDataSkillInfo(relicBattleLevelRecordInfo.SkillId)?.IsCommonSkill ?? false;
			}
			if (flag)
			{
				m_skillImage.sprite = AssetUtility.GetSprite("Assets/GameProject/RuntimeAssets/UI/UIImage/Icon/Skill_ABS/Skill_Guard_1012.png@Skill_Guard_1012");
			}
			else
			{
				m_skillImage.sprite = AssetUtility.GetSprite(SBSectMechanismUIUtil.GetSkillIconPath(relicBattleLevelRecordInfo.SkillId));
			}
		}
	}
}
