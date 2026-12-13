using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CaveRaidRewardPreviewItemUIController : UIControllerBase
{
	public enum EState
	{
		Normal,
		Empty
	}

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./ItemGroup/ItemBG1/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_itemDummy1;

	[AutoBind("./ItemGroup/ItemBG2/ItemDummy2", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_itemDummy2;

	[AutoBind("./ItemGroup/ItemBG3/ItemDummy3", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_itemDummy3;

	[AutoBind("./NumImage/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_indexText;

	private List<CommonItemIconUIController> m_itemCtrlList = new List<CommonItemIconUIController>();

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitItemCtrl(m_itemDummy1);
		InitItemCtrl(m_itemDummy2);
		InitItemCtrl(m_itemDummy3);
	}

	public void UpdateView(int _1, CaveRaidChapterInfo _1)
	{
		ConfigDataMountainChapterInfo config = _1.config;
		ConfigDataNumberInfo configDataNumberInfo = ConfigDataLoader.Instance.GetConfigDataNumberInfo(_1 + 1);
		m_indexText.text = configDataNumberInfo.Complex;
		UIUtility.RefreshItemCtrlListByDropGroup(m_itemCtrlList, config.Preview);
	}

	public void SetState(EState _1)
	{
		m_mainStateCtrl.SetToUIStateExtra(GetStateName(_1));
	}

	private void InitItemCtrl(GameObject _1)
	{
		CommonItemIconUIController item = UIUtility.AttachCommonItemIconCtrl(_1.transform, true, false);
		m_itemCtrlList.Add(item);
	}

	private string GetStateName(EState _1)
	{
		return _1 switch
		{
			EState.Normal => "White", 
			EState.Empty => "Empty", 
			_ => string.Empty, 
		};
	}
}
