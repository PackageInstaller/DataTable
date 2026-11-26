using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.UI.Util;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("PageGameActkiboDispatchSetReward")]
public class PageGameActkiboDispatchSetReward : Page
{
	private const string LIST_REWARDS = "list_rewards";

	private const string BTN_GO = "btn_go";

	private const string BTN_CLOSE = "btn_close";

	private const string LIST_PET = "list_pet";

	private const string BTN_CLOSE_M = "btn_closeM";

	private LGridViewBinderModuleWrap<ActDispatchRewardListItem> m_listRewards;

	private LGridViewBinderModuleWrap<ActDispatchRewardPetListItem> m_listPet;

	private DispatchSetRewardInfo info;

	private LButton m_btnClose;

	private LButton m_btnCloseM;

	private LButton m_btnGo;

	private GameActDispatchSetStore store;

	public override void BindComponent()
	{
		base.BindComponent();
		m_listRewards = new LGridViewBinderModuleWrap<ActDispatchRewardListItem>("list_rewards", bind, this);
		m_listPet = new LGridViewBinderModuleWrap<ActDispatchRewardPetListItem>("list_pet", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listRewards.Dispose();
		m_listPet.Dispose();
	}

	public override void Created()
	{
		m_btnClose = bind.Get<RectTransform>("btn_close").GetComponent<LButton>();
		m_btnCloseM = bind.Get<RectTransform>("btn_closeM").GetComponent<LButton>();
		m_btnGo = bind.Get<RectTransform>("btn_go").GetComponent<LButton>();
		info = options as DispatchSetRewardInfo;
		m_listRewards.Count = info.List.Count;
		m_listRewards.SetOnAddAction(OnRewardUpdateItem);
		m_listPet.Count = info.PetList.Count;
		m_listPet.SetOnAddAction(OnPetUpdateItem);
		m_btnClose.GetComponent<LButton>();
		m_btnClose.onClick.AddListener(OnClickClose);
		m_btnCloseM.onClick.AddListener(OnClickClose);
		m_btnGo.onClick.AddListener(OnClickGo);
		store = StoreManager.GetStore<GameActDispatchSetStore>();
		m_btnClose.gameObject.SetActive(value: false);
		m_btnGo.gameObject.SetActive(value: false);
		m_btnCloseM.gameObject.SetActive(value: false);
		if (store.HasCanDispatchCount())
		{
			m_btnClose.gameObject.SetActive(value: true);
			m_btnGo.gameObject.SetActive(value: true);
		}
		else
		{
			m_btnCloseM.gameObject.SetActive(value: true);
		}
	}

	public override void OnShow()
	{
		base.OnShow();
	}

	private void OnClickClose()
	{
		UIManager.Close("PageGameActkiboDispatchSetReward");
	}

	private void OnClickGo()
	{
		List<ulong> list = new List<ulong>();
		for (int i = 0; i < info.PetList.Count; i++)
		{
			list.Add(info.PetList.get_Item(i).guid);
		}
		TryDispatch(list);
	}

	private void TryDispatch(List<ulong> petList)
	{
		Action send = () =>
		{
			store.SendCSProtoStartKiboTour((uint)info.AreaCid, petList);
			OnClickClose();
		};
		Action action = () =>
		{
			PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
			pageCommonTipParams.txtContent = TDWordsTable.GetValue("notice_kibo_tour_text_6");
			pageCommonTipParams.confirmCallback = () =>
			{
				send();
			};
			GameUtil.ShowCommonTip(pageCommonTipParams);
		};
		if (store.HasMaxLevelPet(petList))
		{
			action();
		}
		else
		{
			send();
		}
	}

	private void OnPetUpdateItem(GameObject cell, int index, bool isReload, ActDispatchRewardPetListItem item)
	{
		_ = cell.gameObject;
		item.SetData(info.PetList.get_Item(index));
	}

	private void OnRewardUpdateItem(GameObject cell, int index, bool isReload, ActDispatchRewardListItem item)
	{
		_ = cell.gameObject;
		item.SetData(info.List.get_Item(index));
	}
}
