using System;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Assets.Scripts.Gameplay.UI;

public class EntrustTaskNewPage1Item : UIModule
{
	protected const string TXT_NAME = "txt_name";

	protected const string GB_SELECT = "gb_select";

	protected const string IMG_LOCK = "imgLock";

	protected const string GB_NORMAL = "gb_normal";

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected GameObjectBinderWrapBool m_gbSelect;

	protected GameObjectBinderWrapBool m_imgLock;

	protected GameObjectBinderWrapBool m_gbNormal;

	protected const string RECT_REWARD_RED_DOT = "rect_rewardRedDot";

	protected const string DARKEN_SAFE_HELPER = "DarkenSafeHelper";

	protected const string RECT_NEW_RED_DOT = "rect_newRedDot";

	protected RectTransform m_rectRewardRedDot;

	protected UIDarkenSafeHelper m_darkenSafeHelper;

	protected RectTransform m_rectNewRedDot;

	public PageEntrustTaskNew.PageItemInfo Info;

	private Action<EntrustTaskNewPage1Item> m_clickCall;

	private string m_redDotName;

	public EntrustTaskNewStore m_taskStore;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectRewardRedDot = bind.GetComponent<RectTransform>("rect_rewardRedDot");
		m_darkenSafeHelper = bind.GetComponent<UIDarkenSafeHelper>("DarkenSafeHelper");
		m_rectNewRedDot = bind.GetComponent<RectTransform>("rect_newRedDot");
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_gbSelect = new GameObjectBinderWrapBool("gb_select", bind);
		m_imgLock = new GameObjectBinderWrapBool("imgLock", bind);
		m_gbNormal = new GameObjectBinderWrapBool("gb_normal", bind);
	}

	public override void Created()
	{
		gameObject.GetComponent<LButton>().onClick.AddListener(OnClick);
		m_taskStore = StoreManager.GetStore<EntrustTaskNewStore>();
	}

	public override void OnClose()
	{
		if (!string.IsNullOrEmpty(m_redDotName))
		{
			AzurWorld.RedDotMgr.UnBindRedDotRenderer(m_redDotName);
		}
		base.OnClose();
	}

	public bool IsKiboDuelLocked()
	{
		if (m_taskStore.GetTaskType(Info.Data) == EntrustTaskNewStore.TrainTaskType.kiBoDuel)
		{
			return !AzurWorld.IntegrateMgr.SystemUnlockModule.Check(1010);
		}
		return false;
	}

	public void OnClick()
	{
		if (IsKiboDuelLocked())
		{
			AzurWorld.KiboArenaSystemMgr.OnClick_kiboLock();
		}
		else
		{
			m_clickCall(this);
		}
	}

	public void Refresh()
	{
		m_gbSelect.Value = Info.IsSelect;
		m_gbNormal.Value = !Info.IsSelect;
		bool flag = IsKiboDuelLocked();
		m_imgLock.Value = flag;
		if (flag)
		{
			m_darkenSafeHelper.SetGray();
		}
		else
		{
			m_darkenSafeHelper.ResetColors();
		}
		if (flag)
		{
			m_rectNewRedDot.gameObject.SetActive(value: false);
			m_rectRewardRedDot.gameObject.SetActive(value: false);
		}
		else
		{
			RefreshNewRedDot();
		}
	}

	public void RefreshNewRedDot()
	{
		bool active = false;
		if (m_taskStore != null)
		{
			bool flag = m_taskStore.HasAnyNewState(Info.Data.groupId);
			bool redDotState = AzurWorld.RedDotMgr.GetRedDotState(AzurWorld.DungeonEntrustManager.GetIntroductoryTrainingGroupRedName(Info.Data.groupId));
			active = flag && !redDotState;
		}
		m_rectNewRedDot.gameObject.SetActive(active);
	}

	public void SetData(PageEntrustTaskNew.PageItemInfo info, Action<EntrustTaskNewPage1Item> clickCall)
	{
		Info = info;
		Info.Item = this;
		m_txtName.Value = info.Data.trainTaskName.value;
		m_clickCall = clickCall;
		Refresh();
		if (Info.IsSelect)
		{
			OnClick();
		}
		if (!string.IsNullOrEmpty(m_redDotName))
		{
			AzurWorld.RedDotMgr.UnBindRedDotRenderer(m_redDotName);
		}
		m_redDotName = AzurWorld.DungeonEntrustManager.GetIntroductoryTrainingGroupTabRedName(info.Data.groupId);
		AzurWorld.RedDotMgr.BindRedDotRenderer(m_redDotName, m_rectRewardRedDot.gameObject);
	}
}
