using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CloudGalleryExtraScoreActorItemUI : UIControllerBase
{
	public int m_charId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btn;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIState;

	[AutoBind("./QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qualityImage;

	[AutoBind("./HeadImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_headImage;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if ((bool)m_btn)
		{
			m_btn.OnClick.AddListener(() =>
			{
				CharacterAssistTipUITask.StartTask(gameObject, m_charId, null);
			});
		}
	}

	public void RefreshUI(int _1, bool _1)
	{
		m_charId = _1;
		m_mainUIState.SetToUIStateExtra(_1 ? "Grey" : "Normal", true);
		UIUtility.SetSmallHeadIcon(m_headImage, m_qualityImage, _1);
	}
}
