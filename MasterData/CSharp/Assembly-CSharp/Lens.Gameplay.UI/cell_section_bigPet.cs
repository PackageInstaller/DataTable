using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class cell_section_bigPet : UIModule
{
	protected const string TOGGLE_FINISH = "toggle_finish";

	protected const string IMG_PET_ON = "img_petOn";

	protected const string IMG_PET_OFF = "img_petOff";

	protected const string SEE = "see";

	protected const string IMG_PET_SEE = "img_petSee";

	protected const string GO_REFRESH = "go_refresh";

	protected const string TXT_REFRESH = "txt_refresh";

	protected const string GO_TIPS = "go_tips";

	protected const string TXT_TIPS = "txt_tips";

	protected const string ON_CLICK = "onClick";

	protected LToggleBinderWrapBool m_toggleFinish;

	protected LImageBinderWrap<string> m_imgPetOn;

	protected LImageBinderWrap<string> m_imgPetOff;

	protected GameObjectBinderWrapBool m_see;

	protected LImageBinderWrap<string> m_imgPetSee;

	protected GameObjectBinderWrapBool m_goRefresh;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRefresh;

	protected GameObjectBinderWrapBool m_goTips;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTips;

	protected LButtonBinderWrap<UnityAction> m_onClick;

	private MapExplorationCommonItemData m_data;

	private Action<int> m_onTipsClick;

	private int m_index = -1;

	private bool m_showTips;

	private LToggle m_finishToggle;

	private GameObject m_inversGraphic;

	public override void BindComponent()
	{
		base.BindComponent();
		m_toggleFinish = new LToggleBinderWrapBool("toggle_finish", bind);
		m_imgPetOn = new LImageBinderWrap<string>("img_petOn", bind);
		m_imgPetOff = new LImageBinderWrap<string>("img_petOff", bind);
		m_see = new GameObjectBinderWrapBool("see", bind);
		m_imgPetSee = new LImageBinderWrap<string>("img_petSee", bind);
		m_goRefresh = new GameObjectBinderWrapBool("go_refresh", bind);
		m_txtRefresh = new LTextMeshProUGUIBinderWrap<string>("txt_refresh", bind);
		m_goTips = new GameObjectBinderWrapBool("go_tips", bind);
		m_txtTips = new LTextMeshProUGUIBinderWrap<string>("txt_tips", bind);
		m_onClick = new LButtonBinderWrap<UnityAction>("onClick", bind);
	}

	public override void Created()
	{
		m_onClick.Add = OnClickTips;
		m_finishToggle = bind.Get<LToggle>("toggle_finish");
		m_inversGraphic = m_finishToggle.inversGraphic;
	}

	public override void Destroy()
	{
		m_onClick.Remove = OnClickTips;
		m_finishToggle.inversGraphic = m_inversGraphic;
		base.Destroy();
	}

	public void SetDataContent(MapExplorationCommonItemData data, int index, Action<int> onTipsClick)
	{
		m_data = data ?? new MapExplorationCommonItemData();
		m_index = index;
		m_onTipsClick = onTipsClick;
		SetTipsVisible(show: false);
		string petPixelIconPath = GetPetPixelIconPath(m_data.Id);
		m_imgPetOn.Value = petPixelIconPath;
		m_imgPetOff.Value = petPixelIconPath;
		m_imgPetSee.Value = petPixelIconPath;
		ApplyPetSeeState(m_data.Finished, m_data.Seen);
		bool flag = !m_data.Finished && !string.IsNullOrEmpty(m_data.TipsText);
		m_goRefresh.Value = flag;
		m_txtRefresh.Value = (flag ? m_data.TipsText : string.Empty);
	}

	public void SetTipsVisible(bool show)
	{
		m_showTips = show;
		RefreshTips();
	}

	private void OnClickTips()
	{
		if (CanTrackPet())
		{
			PageBigMap.ShowExplorePetTrackConfirm(m_data.Id);
		}
		else if (CanShowTips())
		{
			m_onTipsClick?.Invoke(m_index);
		}
	}

	private bool CanTrackPet()
	{
		if (m_data != null && m_data.Id > 0)
		{
			if (!m_data.Finished)
			{
				return m_data.Seen;
			}
			return true;
		}
		return false;
	}

	private void RefreshTips()
	{
		bool flag = m_showTips && CanShowTips();
		m_goTips.Value = flag;
		m_txtTips.Value = (flag ? m_data.TipsText : string.Empty);
	}

	private bool CanShowTips()
	{
		if (m_data != null && !m_data.Finished && !m_data.Seen)
		{
			return !string.IsNullOrEmpty(m_data.TipsText);
		}
		return false;
	}

	private void ApplyPetSeeState(bool finished, bool seen)
	{
		bool flag = !finished & seen;
		m_finishToggle.inversGraphic = (flag ? null : m_inversGraphic);
		m_toggleFinish.Value = finished;
		m_finishToggle.UpdateStatus();
		m_see.Value = flag;
		if (flag)
		{
			m_inversGraphic.SetActive(value: false);
		}
	}

	private static string GetPetPixelIconPath(int petId)
	{
		if (petId <= 0)
		{
			return string.Empty;
		}
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(petId, showErrorTips: false);
		if (data.rowOffset == 0 || data.petPixelIcon == null || data.petPixelIcon.Length == 0)
		{
			return string.Empty;
		}
		return data.petPixelIcon[0] ?? string.Empty;
	}
}
