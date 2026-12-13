using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OPATPanelReinfroceSkillItemUICtrl : UIControllerBase
{
	private int m_characterId;

	private int m_skillId;

	[AutoBind("./Skill/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_nameText;

	[AutoBind("./Skill/Image", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_icon;

	[AutoBind("./Skill", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_clickBtn;

	[AutoBind("./Mask/Hero", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_heroImageParent;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_clickBtn.OnClick.AddListener(OnSkillClick);
	}

	public string UpdateInfo(int _1)
	{
		m_characterId = _1;
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		List<int> reInforceIds = configDataCharacterInfo.ReInforceIds;
		if (!reInforceIds.IsNullOrEmpty())
		{
			ConfigDataCharacterReInforceInfo configDataCharacterReInforceInfo = ConfigDataLoader.Instance.GetConfigDataCharacterReInforceInfo(reInforceIds.get_Item(0));
			m_skillId = configDataCharacterReInforceInfo.Skill56Star;
		}
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(m_skillId);
		m_nameText.SetTextSafely(configDataSkillInfo.Name);
		m_icon.sprite = AssetUtility.GetSprite(configDataSkillInfo.Icon);
		GameObject asset = AssetUtility.GetAsset<GameObject>(configDataCharacterInfo.GetCharacterShowInfo().HeroPainting);
		if (asset != null)
		{
			GameObjectInstanteUtil.Instantiate(asset).transform.SetParent(m_heroImageParent, worldPositionStays: false);
		}
		return configDataCharacterInfo.Name;
	}

	private void OnSkillClick()
	{
		CommonReinforceSkillDescUITask.StartUITask(m_skillId, m_characterId);
	}
}
