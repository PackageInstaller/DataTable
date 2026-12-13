using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XiYouRogueEnterRefinerItemUIController : ScrollItemBaseUIController
{
	private SouShenCardGroupRefinerSkillController m_refinerCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./TipsButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_tipButton;

	[AutoBind("./CardImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroImage;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_heroName;

	[AutoBind("./SkillDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_skillIconDummy;

	[AutoBind("./ChooseImage", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_selectTrans;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_unlockTipText;

	public int RefinerId { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_tipButton.OnClick.AddListener(OnTipButtonClick);
		m_refinerCtrl = GameObjectUtility.AddControllerToGameObject<SouShenCardGroupRefinerSkillController>(gameObject);
		m_refinerCtrl.Init(m_skillIconDummy, null, m_heroImage);
	}

	public void UpdateView(int _1)
	{
		RefinerId = _1;
		ConfigDataSouShenMonsterRefinerNPCInfo configDataSouShenMonsterRefinerNPCInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerNPCInfo(RefinerId);
		ConfigDataSouShenMonsterRefinerInfo configDataSouShenMonsterRefinerInfo = ((configDataSouShenMonsterRefinerNPCInfo == null) ? null : ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerInfo(configDataSouShenMonsterRefinerNPCInfo.MonsterRefiner));
		ConfigDataXiyouMonsterRefinerInfo configDataXiyouMonsterRefinerInfo = ConfigDataLoader.Instance.GetConfigDataXiyouMonsterRefinerInfo(RefinerId);
		if (configDataSouShenMonsterRefinerInfo != null)
		{
			int monsterRefiner = configDataSouShenMonsterRefinerNPCInfo.MonsterRefiner;
			m_refinerCtrl.UpdateView(monsterRefiner);
			m_heroName.text = configDataSouShenMonsterRefinerInfo.Name;
			m_unlockTipText.SetTextSafely(configDataXiyouMonsterRefinerInfo.UnlockDesc);
			m_mainStateCtrl.SetToUIStateExtra(XiYouRogueEnterRelicsSelectUIController.IsRefinerUnlock(_1) ? "Common" : "Gray");
			m_refinerCtrl.SetGreyState(!XiYouRogueEnterRelicsSelectUIController.IsRefinerUnlock(_1));
		}
	}

	public void UpdateSelect(int _1)
	{
		m_selectTrans.SetActiveSafely(_1 == RefinerId);
	}

	private void OnTipButtonClick()
	{
		XiYouRogueRefinerInfoUITask.StartUITask(null, gameObject, RefinerId);
	}
}
