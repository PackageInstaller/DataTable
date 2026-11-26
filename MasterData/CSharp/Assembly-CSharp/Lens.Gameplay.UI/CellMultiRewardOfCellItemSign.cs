using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class CellMultiRewardOfCellItemSign : UIModule
{
	private LImage m_bgImg;

	private LImage m_iconImg;

	private LButton m_btn;

	private LTextMeshProUGUI m_numText;

	private CellMultiRewardOfCellItemSignData m_cellMultiRewardOfCellItemSignData;

	public override void Created()
	{
		m_bgImg = bind.GetComponent<LImage>("bgImg");
		m_iconImg = bind.GetComponent<LImage>("iconImg");
		m_btn = m_iconImg.GetComponent<LButton>();
		m_btn.onClick.AddListener(OnClickCellRewardOneOfCellItemSign);
		m_numText = bind.GetComponent<LTextMeshProUGUI>("numText");
	}

	public override void Destroy()
	{
		m_bgImg = null;
		m_iconImg = null;
		m_btn.onClick.RemoveAllListeners();
		m_btn = null;
		m_numText = null;
		m_cellMultiRewardOfCellItemSignData.Dispose();
		m_cellMultiRewardOfCellItemSignData = null;
		base.Destroy();
	}

	private void OnClickCellRewardOneOfCellItemSign()
	{
		ClickCellItemSignRewardParams clickCellItemSignRewardParams = new ClickCellItemSignRewardParams
		{
			ClickedCellItemSignIndex = m_cellMultiRewardOfCellItemSignData.ClickedCellItemSignIndex,
			IsCanReceiveReward = m_cellMultiRewardOfCellItemSignData.IsCanReceiveReward,
			ItemType = m_cellMultiRewardOfCellItemSignData.ItemType,
			ItemId = m_cellMultiRewardOfCellItemSignData.ItemId
		};
		VarList varList = VarList.Get() < clickCellItemSignRewardParams;
		EventAdapter<EPageActivityNDaySignEvent>.GetInstance().Dispatch(EPageActivityNDaySignEvent.ClickCellItemSignReward, varList);
		clickCellItemSignRewardParams.Dispose();
		clickCellItemSignRewardParams = null;
	}

	public void RefreshData(CellMultiRewardOfCellItemSignData cellMultiRewardOfCellItemSignData)
	{
		m_cellMultiRewardOfCellItemSignData = cellMultiRewardOfCellItemSignData;
	}

	public void RefreshView()
	{
		m_bgImg.enabled = !m_cellMultiRewardOfCellItemSignData.IsCanReceiveReward;
		int itemType = m_cellMultiRewardOfCellItemSignData.ItemType;
		int itemId = m_cellMultiRewardOfCellItemSignData.ItemId;
		LuaTable itemConfigLuaTable = m_cellMultiRewardOfCellItemSignData.ItemConfigLuaTable;
		switch (itemType)
		{
		case 1:
			m_iconImg.LoadSprite(itemConfigLuaTable.Get<string>("icon_small"));
			m_iconImg.SetNativeSize();
			break;
		case 9:
		{
			TDSoulessence tpl = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(itemId, showErrorTips: false);
			string avatarTexture = TDSoulessenceTable.GetAvatarTexture(ref tpl, 0);
			m_iconImg.LoadSprite(avatarTexture);
			break;
		}
		default:
			m_iconImg.LoadSprite(itemConfigLuaTable.Get<string>("icon"));
			break;
		}
		List<float> list = m_cellMultiRewardOfCellItemSignData.TdGameEventsDayAttendance.iconScale;
		if (list == null)
		{
			list = new List<float>();
		}
		float x = list.SafeGetDataSlient(0, 1f);
		float y = list.SafeGetDataSlient(1, 1f);
		m_iconImg.rectTransform.localScale = new Vector3(x, y, 1f);
		m_numText.text = $"x{m_cellMultiRewardOfCellItemSignData.ItemNum}";
	}

	public void SetButtonInteractable(bool interactable)
	{
		if (m_btn != null)
		{
			m_btn.interactable = interactable;
		}
	}
}
