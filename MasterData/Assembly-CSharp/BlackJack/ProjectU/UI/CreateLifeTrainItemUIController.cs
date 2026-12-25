using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CreateLifeTrainItemUIController : UnchartedDailyTrainItemUIController
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./SweepButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_sweepBtn;

	[AutoBind("./AttackButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_startBtn;

	[AutoBind("./ConsumeGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_energyCostText;

	[AutoBind("./MonsterLevelTitleText/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_levelText;

	[AutoBind("./ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_itemSlotObj1;

	[AutoBind("./ItemDummy2", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_itemSlotObj2;

	[AutoBind("./ItemDummy3", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_itemSlotObj3;

	[AutoBind("./ItemDummy4", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_itemSlotObj4;

	[AutoBind("./PropertyImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_propertyImage;

	[AutoBind("./BlessingBtn", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_blessBtn;

	[AutoBind("./EntrustItem", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_entrustObj;

	[AutoBind("./Tips", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_tipStateCtrl;

	protected override CommonUIStateController mainStateCtrl => m_mainStateCtrl;

	protected override Button sweepBtn => m_sweepBtn;

	protected override Button startBtn => m_startBtn;

	protected override Text energyCostText => m_energyCostText;

	protected override Text levelText => m_levelText;

	protected override Text nameText => null;

	protected override Button blessBtn => m_blessBtn;

	protected override GameObject entrustObj => m_entrustObj;

	protected override CommonUIStateController tipStateCtrl => m_tipStateCtrl;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InstantiateItemCtrl(m_itemSlotObj1);
		InstantiateItemCtrl(m_itemSlotObj2);
		InstantiateItemCtrl(m_itemSlotObj3);
		InstantiateItemCtrl(m_itemSlotObj4);
	}

	public override void UpdateView(UnchartedDailyGroupItemInfo p1)
	{
		base.UpdateView(p1);
		ActorSign valueSafely = (p1.groupInfo as CreateLifeGroupInfo).config.SuperioritySignActors.GetValueSafely(0, ActorSign.ActorSign_Unknow);
		SetPropertyImage(m_propertyImage, valueSafely);
	}
}
