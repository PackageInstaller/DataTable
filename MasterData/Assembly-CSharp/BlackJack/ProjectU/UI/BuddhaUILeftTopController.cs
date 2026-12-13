using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BuddhaUILeftTopController : UIControllerBase
{
	private int m_curLevelId;

	private BuddhaParameterComp m_parameter;

	[AutoBind("./LeftPanel/NameGroup/LevelGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scoreTxt;

	[AutoBind("./LeftPanel/NameGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelName;

	[AutoBind("./LeftPanel/NameGroup/NameText/DangerText", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_levelDanger;

	[AutoBind("./LeftPanel/BuffGroup/BGImages/DangerEffectImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imageDanger;

	[AutoBind("./LeftPanel/ConditionScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scroll;

	[AutoBind("./LeftPanel/ConditionScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_objectPool;

	[AutoBind("./LeftPanel/ConditionScrollView/NoticGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_noticeObj;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_objectPool.CreatePools();
		m_objectPool.poolInfo[0].prefab.AddComponent<BuddhaAffixDetailItemUIController>();
		m_parameter = transform.GetComponent<BuddhaParameterComp>();
	}

	public void ShowLevel(BuddhaLevelType _1, int _1)
	{
		m_curLevelId = _1;
		int count = m_parameter.selectAffixIds.Count;
		int childCount = m_scroll.content.childCount;
		int num = ((childCount > count) ? (childCount - count) : 0);
		for (int i = 1; i <= num; i++)
		{
			m_objectPool.ReturnObjectToPool(m_scroll.content.GetChild(childCount - i).gameObject);
		}
		childCount = m_scroll.content.childCount;
		RectTransform rectTransform = null;
		int num2 = 0;
		for (int j = 0; j < m_parameter.selectAffixIds.Count; j++)
		{
			num2 = m_parameter.selectAffixIds.get_Item(j);
			if (j < childCount)
			{
				rectTransform = m_scroll.content.GetChild(j).GetComponent<RectTransform>();
			}
			else
			{
				rectTransform = m_objectPool.GetObjectFromPool(m_objectPool.poolInfo[0].poolName).transform as RectTransform;
				rectTransform.transform.SetParent(m_scroll.content, worldPositionStays: false);
				rectTransform.gameObject.SetActiveSafely(_1: true);
			}
			rectTransform.GetComponent<BuddhaAffixDetailItemUIController>().Show(_1, num2, _1: false);
		}
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(_1);
		ConfigDataBuddhaLevelGroupInfo configDataBuddhaLevelGroupInfo = ((configDataBuddhaAffixLevelInfo != null) ? ConfigDataLoader.Instance.GetConfigDataBuddhaLevelGroupInfo(configDataBuddhaAffixLevelInfo.Group) : null);
		m_levelName.text = ((configDataBuddhaLevelGroupInfo != null) ? ConfigDataUtils._0024kGb(configDataBuddhaLevelGroupInfo.NameStrKey) : string.Empty);
		m_scroll.verticalNormalizedPosition = 1f;
	}

	public void UpdateAffix(int _1, int _1, bool _1)
	{
		List<int> selectAffixIds = m_parameter.selectAffixIds;
		for (int num = m_scroll.content.childCount - 1; num >= 0; num--)
		{
			BuddhaAffixDetailItemUIController component = m_scroll.content.GetChild(num).GetComponent<BuddhaAffixDetailItemUIController>();
			if (component != null && !selectAffixIds.Contains(component.m_affixId))
			{
				m_objectPool.ReturnObjectToPool(component.gameObject);
			}
		}
		if (_1)
		{
			RectTransform obj = m_objectPool.GetObjectFromPool(m_objectPool.poolInfo[0].poolName).transform as RectTransform;
			obj.transform.SetParent(m_scroll.content, worldPositionStays: false);
			obj.gameObject.SetActive(value: true);
			obj.transform.SetAsFirstSibling();
			obj.GetComponent<BuddhaAffixDetailItemUIController>().Show(_1, _1);
			m_scroll.verticalNormalizedPosition = 1f;
		}
	}

	public void ResetSelectAffixs()
	{
		for (int num = m_scroll.content.childCount - 1; num >= 0; num--)
		{
			Transform child = m_scroll.content.GetChild(num);
			m_objectPool.ReturnObjectToPool(child.gameObject);
		}
	}

	public void UpdateAffixScore(int _1)
	{
		m_scoreTxt.text = _1.ToString();
		bool flag = BuddhaUIUtil.isDangerous(_1, m_parameter.m_curLevelInfo.BuddhaId);
		m_levelDanger.SetActiveSafely(flag);
		m_imageDanger.SetActiveSafely(flag);
		m_noticeObj.SetActiveSafely(m_parameter.selectAffixIds.Count <= 0);
	}
}
