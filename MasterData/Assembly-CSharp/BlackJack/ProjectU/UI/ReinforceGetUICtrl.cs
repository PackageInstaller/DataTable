using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ReinforceGetUICtrl : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/DescText ", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_skillName;

	[AutoBind("./Detail/SkillDummy/SkillItemUIPrefab/SkillIconImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_skillIcon;

	[AutoBind("./Detail/ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_closeBtn;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_closeBtn.onClick.AddListener(OnCloseClick);
	}

	public void UpdateView(int _1, int _1)
	{
		ConfigDataCharacterReInforceInfo configDataCharacterReInforceInfo = ConfigDataLoader.Instance.GetConfigDataCharacterReInforceInfo(_1);
		if (configDataCharacterReInforceInfo != null)
		{
			m_mainStateCtrl.SetToUIStateExtra("Show");
			IStaticActor staticActor = GameStaticVar.gamePlayer._0024qmD(_1);
			int skillId = configDataCharacterReInforceInfo.GetSkillId(staticActor._0024BFC(), _1: true);
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(skillId);
			m_skillIcon.sprite = AssetUtility.GetSprite(configDataSkillInfo.Icon);
			m_skillName.SetTextSafely(configDataSkillInfo.Name);
		}
	}

	private void OnCloseClick()
	{
		m_mainStateCtrl.SetToUIStateExtra("Close");
	}
}
