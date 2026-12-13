using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XiYouRelicChooseUIController : UIControllerBase
{
	private int m_chooseCount;

	private readonly List<int> m_chooseIndexList = new List<int>();

	private readonly GameObjectPool<XiYouRelicSimpleItemUIController> m_relicItemPool = new GameObjectPool<XiYouRelicSimpleItemUIController>();

	private GameObject m_relicItemTemplate;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelStateCtrl;

	[AutoBind("./Detail/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	[AutoBind("./Detail/TreasureGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_relicItemContainer;

	[AutoBind("./SelectGroup/CanChooseGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_chooseCountText;

	[AutoBind("./SelectGroup/SelectButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_confirmButton;

	[AutoBind("./Detail/SkipButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_skipButton;

	public List<int> ChooseIndexList => m_chooseIndexList;

	public UIProcess CreateUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelStateCtrl, _1 ? "Show" : "Close");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_relicItemTemplate = XiYouRelicSimpleItemUIController.CreateUIController(m_relicItemContainer).gameObject;
		m_relicItemTemplate.SetActiveSafely(_1: false);
		m_relicItemPool.Setup(m_relicItemTemplate, m_relicItemTemplate.transform.parent.gameObject);
	}

	public void ClearCache()
	{
		m_chooseIndexList.Clear();
	}

	public void UpdateView(List<int> _1, int _1, bool _1)
	{
		m_chooseCount = _1;
		m_relicItemPool.Deactive();
		for (int i = 0; i < _1.Count; i++)
		{
			XiYouRelicSimpleItemUIController xiYouRelicSimpleItemUIController = m_relicItemPool.Allocate(out var _2);
			if (_2)
			{
				xiYouRelicSimpleItemUIController.Init();
				xiYouRelicSimpleItemUIController.EventOnClickItem += OnClickRelicItem;
			}
			xiYouRelicSimpleItemUIController.Index = i;
			xiYouRelicSimpleItemUIController.UpdateView(_1.get_Item(i));
			xiYouRelicSimpleItemUIController.SetSelected(m_chooseIndexList.Contains(i), _1: true);
		}
		m_skipButton.SetActiveSafely(_1);
		UpdateChooseCount();
	}

	public void UpdateView(List<XiyouRelicInfo> _1, int _1, bool _1)
	{
		m_chooseCount = _1;
		m_relicItemPool.Deactive();
		for (int i = 0; i < _1.Count; i++)
		{
			XiYouRelicSimpleItemUIController xiYouRelicSimpleItemUIController = m_relicItemPool.Allocate(out var _2);
			if (_2)
			{
				xiYouRelicSimpleItemUIController.Init();
				xiYouRelicSimpleItemUIController.EventOnClickItem += OnClickRelicItem;
			}
			xiYouRelicSimpleItemUIController.Index = i;
			xiYouRelicSimpleItemUIController.UpdateView(_1.get_Item(i));
			xiYouRelicSimpleItemUIController.SetSelected(m_chooseIndexList.Contains(i), _1: true);
		}
		m_skipButton.SetActiveSafely(_1);
		UpdateChooseCount();
	}

	private void UpdateChooseCount()
	{
		m_chooseCountText.text = m_chooseIndexList.Count + "/" + m_chooseCount;
	}

	private void OnClickRelicItem(UIControllerBase _1)
	{
		XiYouRelicSimpleItemUIController xiYouRelicSimpleItemUIController = _1 as XiYouRelicSimpleItemUIController;
		if (xiYouRelicSimpleItemUIController == null)
		{
			return;
		}
		if (m_chooseIndexList.Contains(xiYouRelicSimpleItemUIController.Index))
		{
			m_chooseIndexList.Remove(xiYouRelicSimpleItemUIController.Index);
			xiYouRelicSimpleItemUIController.SetSelected(false, false);
		}
		else if (m_chooseCount > 0)
		{
			if (m_chooseIndexList.Count >= m_chooseCount)
			{
				int num = m_chooseIndexList.get_Item(0);
				m_chooseIndexList.RemoveAt(0);
				foreach (XiYouRelicSimpleItemUIController item in m_relicItemPool.GetList())
				{
					if (item.isActiveAndEnabled && item.Index == num)
					{
						item.SetSelected(false, false);
					}
				}
			}
			m_chooseIndexList.Add(xiYouRelicSimpleItemUIController.Index);
			xiYouRelicSimpleItemUIController.SetSelected(true, false);
		}
		UpdateChooseCount();
	}
}
