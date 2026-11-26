using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellReputationForce : UIModule
{
	protected const string FILL_AMOUNT_SATIETY = "fillAmountSatiety";

	protected const string TXT_LEVEL = "txtLevel";

	protected const string TXT_NAME = "txtName";

	protected const string TXT_PROCRESS = "txtProcress";

	protected const string TFM_PROCRESS = "tfmProcress";

	protected const string IMG_PHOTO = "imgPhoto";

	protected const string IMG_FORCE = "imgForce";

	protected const string IMG_SELECTED = "imgSelected";

	protected const string IMG_UN_SELECTED = "imgUnSelected";

	protected const string ON_CLICK_BG = "onClickBg";

	protected LImageBinderWrapFloat m_fillAmountSatiety;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLevel;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtProcress;

	protected GameObjectBinderWrapBool m_tfmProcress;

	protected LImageBinderWrap<string> m_imgPhoto;

	protected LImageBinderWrap<string> m_imgForce;

	protected GameObjectBinderWrapBool m_imgSelected;

	protected GameObjectBinderWrapBool m_imgUnSelected;

	protected LButtonBinderWrap<UnityAction> m_onClickBg;

	protected const string RECT = "rect";

	protected RectTransform m_rect;

	private int m_forceId;

	private bool m_isSelected;

	private Action<int> m_clickCallback;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rect = bind.GetComponent<RectTransform>("rect");
		m_fillAmountSatiety = new LImageBinderWrapFloat("fillAmountSatiety", bind);
		m_txtLevel = new LTextMeshProUGUIBinderWrap<string>("txtLevel", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txtName", bind);
		m_txtProcress = new LTextMeshProUGUIBinderWrap<string>("txtProcress", bind);
		m_tfmProcress = new GameObjectBinderWrapBool("tfmProcress", bind);
		m_imgPhoto = new LImageBinderWrap<string>("imgPhoto", bind);
		m_imgForce = new LImageBinderWrap<string>("imgForce", bind);
		m_imgSelected = new GameObjectBinderWrapBool("imgSelected", bind);
		m_imgUnSelected = new GameObjectBinderWrapBool("imgUnSelected", bind);
		m_onClickBg = new LButtonBinderWrap<UnityAction>("onClickBg", bind);
	}

	public int GetForceId()
	{
		return m_forceId;
	}

	public override void Created()
	{
		m_onClickBg.Add = OnBtnClickBg;
	}

	public override void OnClose()
	{
		m_clickCallback = null;
		base.OnClose();
	}

	private void OnBtnClickBg()
	{
		if (m_clickCallback != null && m_forceId > 0)
		{
			m_clickCallback(m_forceId);
		}
	}

	public void SetData(int forceId, bool isSelected, Action<int> callback = null)
	{
		m_forceId = forceId;
		m_isSelected = isSelected;
		m_clickCallback = callback;
		RefreshCell();
	}

	private void RefreshCell()
	{
		TDGroups data = TDBaseTable<TDGroupsTable, TDGroups, int>.GetData(m_forceId);
		if (data == null)
		{
			return;
		}
		ReputationItem reputationItemById = ReputationStore.GetStore().GetReputationItemById(m_forceId);
		int level = 1;
		int num = 0;
		if (reputationItemById != null)
		{
			level = reputationItemById.Level;
			num = reputationItemById.ReputationValue;
		}
		m_txtLevel.Value = level.ToString();
		TDReputationLevel tplByForceLv = TDReputationLevelTable.GetTplByForceLv(m_forceId, level);
		if (!(tplByForceLv == null) && reputationItemById != null)
		{
			string[] icon = data.icon;
			if (icon != null && icon.Length > 0 && !string.IsNullOrEmpty(data.icon[2]))
			{
				m_imgForce.Value = data.icon[2];
			}
			icon = data.reputationTabIcon;
			if (icon != null && icon.Length > 0 && !string.IsNullOrEmpty(data.reputationTabIcon[0]))
			{
				m_imgPhoto.Value = data.reputationTabIcon[0];
			}
			int reputationNeed = tplByForceLv.reputationNeed;
			m_txtName.Value = data.name.value;
			m_fillAmountSatiety.Value = ((reputationNeed > 0) ? ((float)num / (float)tplByForceLv.reputationNeed) : 1f);
			m_txtProcress.Value = ((reputationNeed > 0) ? $"{num}/{reputationNeed}" : string.Empty);
			RefreshSelected();
		}
	}

	public void SetSelected(bool isSelected)
	{
		m_isSelected = isSelected;
		RefreshSelected();
	}

	private void RefreshSelected()
	{
		if (bind != null)
		{
			m_imgSelected.Value = m_isSelected;
			m_imgUnSelected.Value = !m_isSelected;
			m_tfmProcress.Value = m_isSelected;
		}
	}
}
