using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TianDiZhanJiStoryMissionItemUIController : UIControllerBase
{
	private List<BagItem> m_items = new List<BagItem>(4);

	[SerializeField]
	private CommonItemIconUIController[] m_itemCtrls = new CommonItemIconUIController[4];

	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleTxt;

	[AutoBind("./DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descTxt;

	[AutoBind("./ProgressGroup/ProgessBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_progressBar;

	[AutoBind("./ProgressGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_progressValueTxt;

	[AutoBind("./ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy1;

	[AutoBind("./ItemDummy2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy2;

	[AutoBind("./ItemDummy3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy3;

	[AutoBind("./ItemDummy4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy4;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemCtrls[0] = UIUtility.AttachCommonItemIconCtrl(m_itemDummy1.transform, p2: true, p3: false);
		m_itemCtrls[1] = UIUtility.AttachCommonItemIconCtrl(m_itemDummy2.transform, p2: true, p3: false);
		m_itemCtrls[2] = UIUtility.AttachCommonItemIconCtrl(m_itemDummy3.transform, p2: true, p3: false);
		m_itemCtrls[3] = UIUtility.AttachCommonItemIconCtrl(m_itemDummy4.transform, p2: true, p3: false);
	}

	public void RefreshView(ILBGamePlayerProcessingMissionBase p1)
	{
		if (p1 == null)
		{
			return;
		}
		ConfigDataMissionInfo configDataMissionInfo = p1._0024Gje();
		if (configDataMissionInfo != null)
		{
			m_titleTxt.text = ConfigDataUtils._0024Shb(configDataMissionInfo.TitleStrKey);
			m_descTxt.text = ConfigDataUtils._0024Shb(configDataMissionInfo.DescStrKey);
		}
		else
		{
			m_titleTxt.text = p1._0024Hje().ToString();
			m_descTxt.text = string.Empty;
		}
		int num = p1._0024Ije();
		int num2 = p1._0024jje();
		if (num2 != 0)
		{
			m_progressBar.fillAmount = (float)num / (float)num2;
			m_progressValueTxt.text = $"<color=#F19149FF>{num}</color>/{num2}";
		}
		else
		{
			m_progressBar.fillAmount = (p1._0024ije() ? 1 : 0);
			m_progressValueTxt.text = $"<color=#F19149FF>{num}</color>/{num2}";
		}
		m_items.Clear();
		CommonLogicUtil.ConvertDropIdToBagItemBaseImp(p1._0024hje(), m_items);
		for (int i = 0; i < m_itemCtrls.Length; i++)
		{
			m_itemCtrls[i].SetActiveSafely(i < m_items.Count);
			if (i < m_items.Count)
			{
				m_itemCtrls[i].SetItemInfo(m_items.get_Item(i));
				m_itemCtrls[i].RegisterDefaultItemClick();
			}
		}
	}
}
