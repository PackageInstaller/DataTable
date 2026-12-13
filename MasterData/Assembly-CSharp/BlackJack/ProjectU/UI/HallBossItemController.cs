using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HallBossItemController : HallSceneBaseItemController
{
	[AutoBind("./Qipao", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_qipao;

	[AutoBind("./TextGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	[AutoBind("./Qipao", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_qipaoBtn;

	public void ShowItem(HallCharSlotSetting _1)
	{
		m_slot = _1;
		ShowInternal();
	}

	protected override void ShowInternal()
	{
		ConfigDataSouShenConstInfo constConf = HallUtils.GetConstConf();
		if (constConf != null)
		{
			m_text.text = constConf.BossChallengeName;
		}
		m_qipao.SetToUIStateExtra("Monster");
	}

	protected override void OnBindFiledsCompleted()
	{
		m_qipaoBtn.onClick.AddListener(OnClick);
		base.OnBindFiledsCompleted();
	}
}
