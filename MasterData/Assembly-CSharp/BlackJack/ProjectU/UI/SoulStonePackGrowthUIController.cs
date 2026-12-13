using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using FixMath.NET;
using Google.Protobuf.Collections;
using ProjectU.LogicBase.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SoulStonePackGrowthUIController : UIControllerBase
{
	public class PropGrowth
	{
		public CommonPropertyInfo m_propInfo;

		public Fix64 m_growCoefficient;

		public PropGrowth(CommonPropertyInfo _1, Fix64 _1)
		{
			m_propInfo = _1;
			m_growCoefficient = _1;
		}
	}

	private readonly List<PropGrowth> m_propGrowthList = new List<PropGrowth>();

	private readonly List<PropGrowthUIController> m_propGrowthUICtrlList = new List<PropGrowthUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_bgButton;

	[AutoBind("./Detail/BigTitleText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_soulStonePackName;

	[AutoBind("./Detail/Scroll View/Viewport/PropertyGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_soulStonePropRoot;

	[AutoBind("./Detail/Scroll View/Viewport/PropertyGroup/Hp", AutoBindAttribute.InitState.Inactive, false)]
	private GameObject m_propGrowthTemplate;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		PropGrowthUIController propGrowthUIController = GameObjectUtility.AddControllerToGameObject<PropGrowthUIController>(m_propGrowthTemplate);
		m_propGrowthTemplate = propGrowthUIController.gameObject;
		m_propGrowthUICtrlList.Add(propGrowthUIController);
		m_bgButton.onClick.AddListener(HideSoulStonePackGrowth);
	}

	public void ShowSoulStonePackGrowth(string _1, SoulItemInfo[] _1)
	{
		m_mainStateCtrl.SetToUIStateExtra("Show");
		UpdateMergedPropGrowthList(_1);
		m_soulStonePackName.text = _1;
		int count = m_propGrowthList.Count;
		int count2 = m_propGrowthUICtrlList.Count;
		if (count2 < count)
		{
			for (int i = 0; i < count - count2; i++)
			{
				PropGrowthUIController component = GameObjectInstanteUtil.Instantiate(m_propGrowthTemplate, m_soulStonePropRoot.transform, _1: false).GetComponent<PropGrowthUIController>();
				component.BindFields();
				m_propGrowthUICtrlList.Add(component);
			}
		}
		for (int j = 0; j < m_propGrowthUICtrlList.Count; j++)
		{
			PropGrowthUIController propGrowthUIController = m_propGrowthUICtrlList.get_Item(j);
			if (j < count)
			{
				propGrowthUIController.SetActiveSafely(_1: true);
				propGrowthUIController.UpdatePropGrowthInfo(m_propGrowthList.get_Item(j));
			}
			else
			{
				propGrowthUIController.SetActiveSafely(_1: false);
			}
		}
	}

	public void HideSoulStonePackGrowth()
	{
		m_mainStateCtrl.SetToUIStateExtra("Close");
		m_propGrowthList.Clear();
	}

	private void UpdateMergedPropGrowthList(SoulItemInfo[] _1)
	{
		m_propGrowthList.Clear();
		foreach (SoulItemInfo soulItemInfo in _1)
		{
			if (soulItemInfo == null)
			{
				continue;
			}
			List<PropGrowth> propGrowthList = GetPropGrowthList(soulItemInfo);
			for (int j = 0; j < propGrowthList.Count; j++)
			{
				PropGrowth prop = propGrowthList.get_Item(j);
				PropGrowth propGrowth = m_propGrowthList.Find((PropGrowth propGrowth2) => propGrowth2.m_propInfo.Id == prop.m_propInfo.Id);
				if (propGrowth != null)
				{
					int index = m_propGrowthList.IndexOf(propGrowth);
					m_propGrowthList.get_Item(index).m_growCoefficient += prop.m_growCoefficient;
				}
				else
				{
					m_propGrowthList.Add(prop);
				}
			}
		}
	}

	private List<PropGrowth> GetPropGrowthList(SoulItemInfo _1)
	{
		List<PropGrowth> list = new List<PropGrowth>();
		ConfigDataSoulStoneInfo config = _1.Config;
		RepeatedField<CommonPropertyInfo> baseProperties = config.BaseProperties;
		Dictionary<int, ConfigDataSoulPropertyGrowInfo> dictionary = ConfigDataSoulPropertyGrowInfo.GroupLevel2Infos.get_Item(config.BaseGrowGroupId);
		int level = _1.Level;
		ConfigDataSoulPropertyGrowInfo configDataSoulPropertyGrowInfo = null;
		if (dictionary.ContainsKey(level))
		{
			configDataSoulPropertyGrowInfo = dictionary.get_Item(level);
		}
		for (int i = 0; i < baseProperties.Count; i++)
		{
			Fix64 fix = Fix64.One;
			if (configDataSoulPropertyGrowInfo != null)
			{
				fix = (Fix64)configDataSoulPropertyGrowInfo.GrowCoefficient / Formula.Fix64_100;
			}
			list.Add(new PropGrowth(baseProperties.get_Item(i), (Fix64)baseProperties.get_Item(i).Value * fix));
		}
		ConfigDataSoulLevelInfo configDataSoulLevelInfo = ConfigDataLoader.Instance.GetConfigDataSoulLevelInfo(level);
		if (configDataSoulLevelInfo == null)
		{
			return list;
		}
		if (_1.AdvanceProperties.Count <= 0)
		{
			return list;
		}
		for (int j = 0; j < _1.AdvanceProperties.Count; j++)
		{
			if (configDataSoulLevelInfo.UnlockCount > j)
			{
				CommonPropertyInfo commonPropertyInfo = _1.AdvanceProperties.get_Item(j);
				list.Add(new PropGrowth(commonPropertyInfo, (Fix64)commonPropertyInfo.Value * Fix64.One));
			}
		}
		return list;
	}
}
