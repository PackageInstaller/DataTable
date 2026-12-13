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
		m_itemProto.SetActiveSafely(_1: false);
	}

	public void ShowUI(List<SouShenFengYaoLuInfo> _1, Dictionary<int, IEnumerable<int>> _1, int _1 = -1)
	{
		if (_1 == null)
		{
			m_mainState.SetToUIStateExtra("Show");
			return;
		}
		_1.Sort(ComparisonMentorItem);
		m_allMentorItems = _1;
		m_newItemDict = _1;
		m_newItemIds = new HashSet<int>(_1.SelectMany((KeyValuePair<int, IEnumerable<int>> keyValuePair2) => keyValuePair2.Value));
		m_showedItemIds.Clear();
		if (_1 > 0)
		{
			int num = _1.FindIndex((SouShenFengYaoLuInfo souShenFengYaoLuInfo) => souShenFengYaoLuInfo.ID == _1);
			if (num % 2 != 0)
			{
				num = Math.Max(0, num - 1);
			}
			m_mentorItemScrollRect.totalCount = _1.Count;
			m_mentorItemScrollRect.RefillCells(num);
		}
		else
		{
			KeyValuePair<int, IEnumerable<int>> keyValuePair = _1.FirstOrDefault((KeyValuePair<int, IEnumerable<int>> keyValuePair2) => keyValuePair2.Value.Any());
			int firstNewItemId = ((keyValuePair.Value != null) ? keyValuePair.Value.FirstOrDefault() : 0);
			int num2 = _1.FindIndex((SouShenFengYaoLuInfo souShenFengYaoLuInfo) => souShenFengYaoLuInfo.ID == firstNewItemId);
			if (num2 % 2 != 0)
			{
				num2 = Math.Max(0, num2 - 1);
			}
			bool flag = firstNewItemId == 0;
			m_mentorItemScrollRect.totalCount = _1.Count;
			m_mentorItemScrollRect.RefillCells(num2, flag);
		}
		m_totalMentorCount.SetTextSafely("/" + ConfigDataLoader.Instance.GetAllConfigDataSouShenFengYaoLuInfo().Count);
		m_unlockMentorCount.SetTextSafely(Enumerable.Count(_1, (SouShenFengYaoLuInfo souShenFengYaoLuInfo) => souShenFengYaoLuInfo.UnlockInGallery && souShenFengYaoLuInfo.UnlockHeadImg && souShenFengYaoLuInfo.UnlockName && souShenFengYaoLuInfo.UnlockAppearPlace && souShenFengYaoLuInfo.UnlockAppearTime));
		m_mainState.SetToUIStateExtra("Show");
	}

	public void CloseUI(Action _1 = null)
	{
		m_mainState.SetToUIStateExtra("Close", _1: false, _1: true, (bool flag) =>
		{
			if (flag && _1 != null)
			{
				_1();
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

	private void OnSkinItemCreate(string _1, GameObject _1)
	{
		MentorVolumeItemUIController mentorVolumeItemUIController = GameObjectUtility.AddControllerToGameObject<MentorVolumeItemUIController>(_1);
		mentorVolumeItemUIController.Init(mentorVolumeItemUIController);
		mentorVolumeItemUIController.EventOnUIItemNeedFill = OnItemNeedFill;
	}

	private void OnItemNeedFill(UIControllerBase _1)
	{
		MentorVolumeItemUIController mentorVolumeItemUIController = _1 as MentorVolumeItemUIController;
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

	private int ComparisonMentorItem(SouShenFengYaoLuInfo _1, SouShenFengYaoLuInfo _1)
	{
		if (!_1.UnlockInGallery || !_1.UnlockInGallery)
		{
			if (!_1.UnlockInGallery)
			{
				return 1;
			}
			return -1;
		}
		if (!_1.UnlockHeadImg || !_1.UnlockHeadImg)
		{
			if (!_1.UnlockHeadImg)
			{
				return 1;
			}
			return -1;
		}
		if (!_1.UnlockName || !_1.UnlockName)
		{
			if (!_1.UnlockName)
			{
				return 1;
			}
			return -1;
		}
		if (!_1.UnlockAppearPlace || !_1.UnlockAppearPlace)
		{
			if (!_1.UnlockAppearPlace)
			{
				return 1;
			}
			return -1;
		}
		if (!_1.UnlockAppearTime || !_1.UnlockAppearTime)
		{
			if (!_1.UnlockAppearTime)
			{
				return 1;
			}
			return -1;
		}
		return _1.ID - _1.ID;
	}

	private void ClearShowedRedPoint()
	{
		foreach (KeyValuePair<int, HashSet<int>> showedItemId in m_showedItemIds)
		{
			GameStaticVar.gamePlayer._0024BZd(GameFunctionType.GameFunctionType_SouShenMentorVolume, showedItemId.Key, out var );
			if ( != null)
			{
				.AddRange(showedItemId.Value);
			}
			else
			{
				 = showedItemId.Value.ToList();
			}
			 = .Distinct().ToList();
			GameStaticVar.gamePlayer._0024bZd(GameFunctionType.GameFunctionType_SouShenMentorVolume, showedItemId.Key);
			GameStaticVar.gamePlayer._0024AZd(GameFunctionType.GameFunctionType_SouShenMentorVolume, showedItemId.Key, );
		}
	}
}
