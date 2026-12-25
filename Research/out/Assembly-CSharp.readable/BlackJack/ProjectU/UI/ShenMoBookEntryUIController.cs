using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class ShenMoBookEntryUIController : UIControllerBase
{
	public Action ActionOnBackBtnClick;

	public Action<int> ActionOnItemClick;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./TopRoot/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBtn;

	[AutoBind("./CenterRoot/StoryGroup", AutoBindAttribute.InitState.NotInit, false)]
	public XRollScrollView m_rollScrollView;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_backBtn.AddClickListener(OnBackBtnClick);
	}

	public void ShowUI()
	{
		List<ConfigDataTianDiCollectGodDemonStoryInfo> list = ConfigDataLoader.Instance.GetAllConfigDataTianDiCollectGodDemonStoryInfo().Values.ToList();
		m_rollScrollView.Clear();
		for (int i = 0; i < m_rollScrollView.transform.childCount; i++)
		{
			GameObject gameObject = m_rollScrollView.transform.GetChild(i).gameObject;
			ShenMoBookEntryItemUIController shenMoBookEntryItemUIController = GameObjectUtility.AddControllerToGameObject<ShenMoBookEntryItemUIController>(gameObject);
			shenMoBookEntryItemUIController.SetActiveSafely(p2: true);
			m_rollScrollView.m_listRollItems.Add(shenMoBookEntryItemUIController);
			if (i < list.Count && !gameObject.name.StartsWith("NoneStoryItem"))
			{
				shenMoBookEntryItemUIController.Init(list.get_Item(i));
				shenMoBookEntryItemUIController.ActionOnItemClick = OnItemClick;
			}
		}
		m_rollScrollView.Initlize(0);
		m_mainState.SetToUIStateExtra("Show");
	}

	public void CloseUI(Action p1 = null)
	{
		m_mainState.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (flag && p1 != null)
			{
				p1();
			}
		});
	}

	private void OnBackBtnClick()
	{
		ActionOnBackBtnClick?.Invoke();
	}

	private void OnItemClick(int p1)
	{
		ActionOnItemClick?.Invoke(p1);
	}
}
