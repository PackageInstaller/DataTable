using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellAreaLevelUnlock : UIModule
{
	protected const string TXT_CONTENT = "txtContent";

	protected const string BTN_FIND = "btnFind";

	protected const string ON_CLICK_FIND_BTN = "onClickFindBtn";

	protected const string IMG_LOCK = "imgLock";

	protected const string IMG_UN_LOCK = "imgUnLock";

	protected const string ON_CLICK_CELL_BTN = "onClickCellBtn";

	protected const string ALPHA_TXT = "alpha_txt";

	protected LTextMeshProUGUIBinderWrap<string> m_txtContent;

	protected GameObjectBinderWrapBool m_btnFind;

	protected LButtonBinderWrap<UnityAction> m_onClickFindBtn;

	protected GameObjectBinderWrapBool m_imgLock;

	protected GameObjectBinderWrapBool m_imgUnLock;

	protected LButtonBinderWrap<UnityAction> m_onClickCellBtn;

	protected CanvasGroupBinderWrapFloat m_alphaTxt;

	protected const string ROOT_TRAN = "rootTran";

	protected RectTransform m_rootTran;

	public Action<int, RectTransform> OnClickItem;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rootTran = bind.GetComponent<RectTransform>("rootTran");
		m_txtContent = new LTextMeshProUGUIBinderWrap<string>("txtContent", bind);
		m_btnFind = new GameObjectBinderWrapBool("btnFind", bind);
		m_onClickFindBtn = new LButtonBinderWrap<UnityAction>("onClickFindBtn", bind);
		m_imgLock = new GameObjectBinderWrapBool("imgLock", bind);
		m_imgUnLock = new GameObjectBinderWrapBool("imgUnLock", bind);
		m_onClickCellBtn = new LButtonBinderWrap<UnityAction>("onClickCellBtn", bind);
		m_alphaTxt = new CanvasGroupBinderWrapFloat("alpha_txt", bind);
	}

	public override void Created()
	{
		m_onClickFindBtn.Add = OnBtnFindClick;
		m_onClickCellBtn.Add = OnBtnItemClick;
	}

	private void OnBtnFindClick()
	{
		if (options is CellAreaLevelUnlockOptions cellAreaLevelUnlockOptions && OnClickItem != null && cellAreaLevelUnlockOptions.skillId > 0)
		{
			OnClickItem(cellAreaLevelUnlockOptions.skillId, GetRootTran());
		}
	}

	private void OnBtnItemClick()
	{
		if (options is CellAreaLevelUnlockOptions cellAreaLevelUnlockOptions && OnClickItem != null)
		{
			OnClickItem(cellAreaLevelUnlockOptions.skillId, GetRootTran());
		}
	}

	public override void SetOptions(UIModuleOptions options)
	{
		base.SetOptions(options);
		if (bind != null)
		{
			Refresh();
		}
	}

	public RectTransform GetRootTran()
	{
		return m_rootTran;
	}

	private string GetUnlockSkillContent(int skillId)
	{
		TDSkill data = TDBaseTable<TDSkillTable, TDSkill, int>.GetData(skillId);
		if (data == null)
		{
			return "";
		}
		return string.Format(TDWordsTable.GetValue("ui_kiboduel_level_unlockskill"), data.name.ToString());
	}

	private void Refresh()
	{
		if (options is CellAreaLevelUnlockOptions cellAreaLevelUnlockOptions)
		{
			if (cellAreaLevelUnlockOptions.skillId > 0)
			{
				m_txtContent.Value = GetUnlockSkillContent(cellAreaLevelUnlockOptions.skillId);
				m_btnFind.Value = true;
			}
			else
			{
				m_txtContent.Value = cellAreaLevelUnlockOptions.desc;
				m_btnFind.Value = false;
			}
			m_imgUnLock.Value = cellAreaLevelUnlockOptions.isUnLock;
			m_imgLock.Value = !cellAreaLevelUnlockOptions.isUnLock;
			m_alphaTxt.Value = (cellAreaLevelUnlockOptions.isUnLock ? 1f : 0.6f);
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		m_onClickFindBtn.Remove = OnBtnFindClick;
		m_onClickCellBtn.Remove = OnBtnItemClick;
		OnClickItem = null;
	}
}
