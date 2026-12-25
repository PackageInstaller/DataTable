using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class RelicMissionDetailUICtrl : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BGButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_bGButton;

	[AutoBind("./ItemGroup/TitleGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_nameText;

	[AutoBind("./ItemGroup/EffectImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_effectImage;

	[AutoBind("./ItemGroup/ScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_descText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void UpdateView(int p1)
	{
		ConfigDataRelicBattleAchieveEffectInfo configDataRelicBattleAchieveEffectInfo = ConfigDataLoader.Instance.GetConfigDataRelicBattleAchieveEffectInfo(p1);
		if (configDataRelicBattleAchieveEffectInfo == null)
		{
			m_mainStateCtrl.SetToUIStateExtra("Close", p2: true);
			return;
		}
		m_mainStateCtrl.SetToUIStateExtra("Show");
		m_nameText.SetTextSafely(configDataRelicBattleAchieveEffectInfo.Name);
		m_descText.SetTextSafely(configDataRelicBattleAchieveEffectInfo.Desc);
		m_effectImage.sprite = AssetUtility.GetSprite(configDataRelicBattleAchieveEffectInfo.Icon);
	}

	public void CloseUI()
	{
		m_mainStateCtrl.SetToUIStateExtra("Close");
	}
}
