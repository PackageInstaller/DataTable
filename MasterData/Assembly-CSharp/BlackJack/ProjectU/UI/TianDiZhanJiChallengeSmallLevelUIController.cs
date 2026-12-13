using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TianDiZhanJiChallengeSmallLevelUIController : UIControllerBase
{
	private int m_levelId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./TitleImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bgImg;

	[AutoBind("./SelectedImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_selectedGroup;

	private const string NormalStateName = "Normal";

	private const string UndoneStateName = "Undone";

	private const string LockStateName = "Lock";

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void RefreshView(int _1, bool _1, bool _1)
	{
		m_levelId = _1;
		ConfigDataTianDiZhanJiChallengeLevelInfo configDataTianDiZhanJiChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiChallengeLevelInfo(_1);
		m_nameText.text = configDataTianDiZhanJiChallengeLevelInfo.Name;
		m_bgImg.sprite = AssetUtility.GetSprite(configDataTianDiZhanJiChallengeLevelInfo.Icon);
		if (!_1)
		{
			m_stateCtrl.SetToUIStateExtra("Lock");
		}
		else if (_1)
		{
			m_stateCtrl.SetToUIStateExtra("Normal");
		}
		else
		{
			m_stateCtrl.SetToUIStateExtra("Undone");
		}
	}

	public void SetSelected(bool _1)
	{
		m_selectedGroup.SetActiveSafely(_1);
	}

	public int GetLevelId()
	{
		return m_levelId;
	}
}
