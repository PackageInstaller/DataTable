using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FaBaoChallengeLevelItemController : UIControllerBase
{
	public int m_characterId;

	private int m_skillId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_clickButton;

	[AutoBind("./HeadImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_headImg;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_detailObj;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Sign", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_signImg;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_clickButton.onClick.AddListener(() =>
		{
			if (m_skillId > 0)
			{
				CommonSkillDescUITask.StartUITask(m_skillId, SBSectMechanismUIUtil.GetSkillType(m_skillId));
			}
		});
	}

	public void UpdateItem(int p1, int p2)
	{
		m_characterId = p1;
		m_skillId = p2;
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
		if (configDataCharacterInfo != null)
		{
			ConfigDataActorSignInfo configDataActorSignInfo = ConfigDataLoader.Instance.GetConfigDataActorSignInfo((int)configDataCharacterInfo.ActorSign);
			m_headImg.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterCircleHeadIconPath());
			m_signImg.sprite = AssetUtility.GetSprite(configDataActorSignInfo.NormalSignIconPath);
			m_nameText.text = ConfigDataUtils._0024Shb(configDataCharacterInfo.NameStrKey);
			m_detailObj.SetActiveSafely(m_skillId > 0);
		}
	}
}
