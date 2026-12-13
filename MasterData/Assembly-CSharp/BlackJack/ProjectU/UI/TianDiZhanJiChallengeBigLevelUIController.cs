using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TianDiZhanJiChallengeBigLevelUIController : UIControllerBase
{
	private int m_levelId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./TitleImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Integral/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scoreText;

	[AutoBind("./Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bgImg;

	[AutoBind("./SelectedImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_selectedGroup;

	private const string NormalStateName = "Normal";

	private const string LockStateName = "Lock";

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void RefreshView(int _1, bool _1, int _1)
	{
		m_levelId = _1;
		ConfigDataTianDiZhanJiChallengeLevelInfo configDataTianDiZhanJiChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiChallengeLevelInfo(_1);
		m_nameText.text = configDataTianDiZhanJiChallengeLevelInfo.Name;
		m_scoreText.text = _1.ToString();
		m_bgImg.sprite = AssetUtility.GetSprite(configDataTianDiZhanJiChallengeLevelInfo.Icon);
		m_stateCtrl.SetToUIStateExtra(_1 ? "Normal" : "Lock");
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
