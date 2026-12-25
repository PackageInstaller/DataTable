using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class MentorVolumeUIController : UIControllerBase
{
	public Action ActionOnCloseBtnClick;

	private List<SouShenFengYaoLuInfo> m_allMentorItems;

	private Dictionary<int, IEnumerable<int>> m_newItemDict;

	private Dictionary<int, HashSet<int>> m_showedItemIds = new Dictionary<int, HashSet<int>>();

	private HashSet<int> m_newItemIds;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./BJGroup/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnClose;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bgClose;

	[AutoBind("./ContentGroup/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_mentorItemScrollRect;

	[AutoBind("./ContentGroup/ScrollView/Viewport/Content/Itemgroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemProto;

	[AutoBind("./VisitGroup/Text01", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_unlockMentorCount;

	[AutoBind("./VisitGroup/Text02", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_totalMentorCount;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btnClose.AddClickListener(OnCloseBtnClick);
		m_bgClose.AddClickListener(OnCloseBtnClick);
		m_mentorItemScrollRect.prefabPool.EventOnPoolObjectCreated += OnSkinItemCreate;
		m_mentorItemScrollRect.prefabPool.CreatePools();
		m_itemProto.SetActiveSafely(p2: false);
	}

	public void ShowUI(List<SouShenFengYaoLuInfo> p1, Dictionary<int, IEnumerable<int>> p2, int p3 = -1)
	{
		if (p1 == null)
		{
			m_mainState.SetToUIStateExtra("Show");
			return;
		}
		p1.Sort(ComparisonMentorItem);
		m_allMentorItems = p1;
		m_newItemDict = p2;
		m_newItemIds = new HashSet<int>(p2.SelectMany((KeyValuePair<int, IEnumerable<int>> keyValuePair2) => keyValuePair2.Value));
		m_showedItemIds.Clear();
		if (p3 > 0)
		{
			int num = p1.FindIndex((SouShenFengYaoLuInfo souShenFengYaoLuInfo) => souShenFengYaoLuInfo.ID == p3);
			if (num % 2 != 0)
			{
				num = Math.Max(0, num - 1);
			}
			m_mentorItemScrollRect.totalCount = p1.Count;
			m_mentorItemScrollRect.RefillCells(num);
		}
		else
		{
			KeyValuePair<int, IEnumerable<int>> keyValuePair = p2.FirstOrDefault((KeyValuePair<int, IEnumerable<int>> keyValuePair2) => keyValuePair2.Value.Any());
			int firstNewItemId = ((keyValuePair.Value != null) ? keyValuePair.Value.FirstOrDefault() : 0);
			int num2 = p1.FindIndex((SouShenFengYaoLuInfo souShenFengYaoLuInfo) => souShenFengYaoLuInfo.ID == firstNewItemId);
			if (num2 % 2 != 0)
			{
				num2 = Math.Max(0, num2 - 1);
			}
			bool p4 = firstNewItemId == 0;
			m_mentorItemScrollRect.totalCount = p1.Count;
			m_mentorItemScrollRect.RefillCells(num2, p4);
		}
		m_totalMentorCount.SetTextSafely("/" + ConfigDataLoader.Instance.GetAllConfigDataSouShenFengYaoLuInfo().Count);
		m_unlockMentorCount.SetTextSafely(Enumerable.Count(p1, (SouShenFengYaoLuInfo souShenFengYaoLuInfo) => souShenFengYaoLuInfo.UnlockInGallery && souShenFengYaoLuInfo.UnlockHeadImg && souShenFengYaoLuInfo.UnlockName && souShenFengYaoLuInfo.UnlockAppearPlace && souShenFengYaoLuInfo.UnlockAppearTime));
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

	private void OnCloseBtnClick()
	{
		ClearShowedRedPoint();
		if (ActionOnCloseBtnClick != null)
		{
			ActionOnCloseBtnClick();
		}
	}

	private void OnSkinItemCreate(string p1, GameObject p2)
	{
		MentorVolumeItemUIController mentorVolumeItemUIController = GameObjectUtility.AddControllerToGameObject<MentorVolumeItemUIController>(p2);
		mentorVolumeItemUIController.Init(mentorVolumeItemUIController);
		mentorVolumeItemUIController.EventOnUIItemNeedFill = OnItemNeedFill;
	}

	private void OnItemNeedFill(UIControllerBase p1)
	{
		MentorVolumeItemUIController mentorVolumeItemUIController = p1 as MentorVolumeItemUIController;
		if (mentorVolumeItemUIController == null || m_allMentorItems == null || mentorVolumeItemUIController.ItemIndex >= m_allMentorItems.Count)
		{
			return;
		}
		SouShenFengYaoLuInfo souShenFengYaoLuInfo = m_allMentorItems.get_Item(mentorVolumeItemUIController.ItemIndex);
		mentorVolumeItemUIController.SetItemInfo(souShenFengYaoLuInfo);
		if (!m_newItemIds.Contains(souShenFengYaoLuInfo.ID))
		{
			return;
		}
		foreach (KeyValuePair<int, IEnumerable<int>> item in m_newItemDict)
		{
			if (item.Value.Contains(souShenFengYaoLuInfo.ID))
			{
				if (!m_showedItemIds.ContainsKey(item.Key))
				{
					m_showedItemIds.set_Item(item.Key, new HashSet<int>());
				}
				m_showedItemIds.get_Item(item.Key).Add(souShenFengYaoLuInfo.ID);
			}
		}
	}

	private int ComparisonMentorItem(SouShenFengYaoLuInfo p1, SouShenFengYaoLuInfo p2)
	{
		if (!p1.UnlockInGallery || !p2.UnlockInGallery)
		{
			if (!p1.UnlockInGallery)
			{
				return 1;
			}
			return -1;
		}
		if (!p1.UnlockHeadImg || !p2.UnlockHeadImg)
		{
			if (!p1.UnlockHeadImg)
			{
				return 1;
			}
			return -1;
		}
		if (!p1.UnlockName || !p2.UnlockName)
		{
			if (!p1.UnlockName)
			{
				return 1;
			}
			return -1;
		}
		if (!p1.UnlockAppearPlace || !p2.UnlockAppearPlace)
		{
			if (!p1.UnlockAppearPlace)
			{
				return 1;
			}
			return -1;
		}
		if (!p1.UnlockAppearTime || !p2.UnlockAppearTime)
		{
			if (!p1.UnlockAppearTime)
			{
				return 1;
			}
			return -1;
		}
		return p1.ID - p2.ID;
	}

	private void ClearShowedRedPoint()
	{
		foreach (KeyValuePair<int, HashSet<int>> showedItemId in m_showedItemIds)
		{
			GameStaticVar.gamePlayer._0024DAD(GameFunctionType.GameFunctionType_SouShenMentorVolume, showedItemId.Key, out var p);
			if (p != null)
			{
				p.AddRange(showedItemId.Value);
			}
			else
			{
				p = showedItemId.Value.ToList();
			}
			p = p.Distinct().ToList();
			GameStaticVar.gamePlayer._0024dAD(GameFunctionType.GameFunctionType_SouShenMentorVolume, showedItemId.Key);
			GameStaticVar.gamePlayer._0024CAD(GameFunctionType.GameFunctionType_SouShenMentorVolume, showedItemId.Key, p);
		}
	}
}
