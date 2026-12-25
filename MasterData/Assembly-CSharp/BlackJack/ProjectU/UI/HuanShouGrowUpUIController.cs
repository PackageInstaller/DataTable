using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HuanShouGrowUpUIController : UIControllerBase
{
	private GameObjectPool<HuanShouGrowRateItemCtrl> m_basicCtrl = new GameObjectPool<HuanShouGrowRateItemCtrl>();

	private List<HuanShouGrowRateItemCtrl> m_rateCtrls = new List<HuanShouGrowRateItemCtrl>();

	public ConfigDataSBSectHuanShouBaseInfo m_huanShouConf;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_ctrlState;

	[AutoBind("./BlackImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_blackImage;

	[AutoBind("./Detail/NumGroup/LayoutGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_layoutGroup;

	[AutoBind("./Detail/NumGroup/LayoutGroup/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_item1;

	[AutoBind("./Detail/NumGroup/LayoutGroup2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_layoutGroup2;

	[AutoBind("./Detail/NumGroup/LayoutGroup2/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_item2;

	[AutoBind("./Detail/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_ctrlState, p1 ? "Show" : "Close"));
	}

	public void UpdatePanel(ConfigDataSBSectHuanShouBaseInfo p1)
	{
		m_huanShouConf = p1;
		m_titleText.text = ConfigDataUtils._0024Shb(m_huanShouConf.NameStrKey);
		ShowBasicProp();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_basicCtrl.Setup(m_item1, m_layoutGroup);
		m_item1.SetActiveSafely(p2: false);
		int childCount = m_layoutGroup2.transform.childCount;
		for (int i = 1; i < childCount; i++)
		{
			HuanShouGrowRateItemCtrl item = GameObjectUtility.AddControllerToGameObject<HuanShouGrowRateItemCtrl>(m_layoutGroup2.transform.GetChild(i).gameObject);
			m_rateCtrls.Add(item);
		}
	}

	private void ShowBasicProp()
	{
		PropertiesId[] propIds = new PropertiesId[6]
		{
			PropertiesId.PropertiesId_HpMaxGrowth,
			PropertiesId.PropertiesId_PhysicDefendGrowth,
			PropertiesId.PropertiesId_AttackGrowth,
			PropertiesId.PropertiesId_SpiritGrowth,
			PropertiesId.PropertiesId_MagicDefendGrowth,
			PropertiesId.PropertiesId_CriticalRateGrowth_S
		};
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(m_huanShouConf.CharId);
		if (configDataCharacterInfo == null)
		{
			Debug.LogError("in ShowBasicProp, conf is null ~~~");
			return;
		}
		m_basicCtrl.Deactive();
		RepeatedField<int> propertiesTemplateGroupIds = configDataCharacterInfo.PropertiesTemplateGroupIds;
		if (propertiesTemplateGroupIds.Count <= 0)
		{
			return;
		}
		ConfigDataCharPropertiesTemplate configDataCharPropertiesTemplate = ConfigDataLoader.Instance.GetConfigDataCharPropertiesTemplate(propertiesTemplateGroupIds.get_Item(0));
		int i;
		for (i = 0; i < propIds.Length; i++)
		{
			m_basicCtrl.Allocate().ShowProp(p2: configDataCharPropertiesTemplate.PropertiesList.Find((CommonPropertyInfo p1) => p1.Id == propIds[i])?.Value ?? 0, p1: propIds[i]);
		}
	}
}
