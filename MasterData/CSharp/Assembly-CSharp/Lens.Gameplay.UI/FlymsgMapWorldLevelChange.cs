using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;

namespace Lens.Gameplay.UI;

public class FlymsgMapWorldLevelChange : FlymsgModule
{
	private const string LEVEL_BEFORE_TEXT = "txtLvBef";

	private const string LEVEL_CURRENT_TEXT = "txtLvCur";

	private const string MAP_NAME_TEXT = "txtMapName";

	private const string MAP_NAME_ALT_TEXT = "txtMapName2";

	private const string LEVEL_TEXT = "txtLevel";

	private const string LEVEL_NEW_TEXT = "txtLevelNew";

	private LTextMeshProUGUIBinderWrap<string> m_levelBeforeText;

	private LTextMeshProUGUIBinderWrap<string> m_levelCurrentText;

	private LTextMeshProUGUIBinderWrap<string> m_mapNameText;

	private LTextMeshProUGUIBinderWrap<string> m_mapNameTextAlt;

	private LTextMeshProUGUIBinderWrap<string> m_levelText;

	private LTextMeshProUGUIBinderWrap<string> m_levelNewText;

	private int m_closeTimerHandle = -1;

	private MapWorldLevelChangeData m_refData;

	public override void BindComponent()
	{
		base.BindComponent();
		m_levelBeforeText = new LTextMeshProUGUIBinderWrap<string>("txtLvBef", bind);
		m_levelCurrentText = new LTextMeshProUGUIBinderWrap<string>("txtLvCur", bind);
		m_mapNameText = new LTextMeshProUGUIBinderWrap<string>("txtMapName", bind);
		m_mapNameTextAlt = new LTextMeshProUGUIBinderWrap<string>("txtMapName2", bind);
		m_levelText = new LTextMeshProUGUIBinderWrap<string>("txtLevel", bind);
		m_levelNewText = new LTextMeshProUGUIBinderWrap<string>("txtLevelNew", bind);
	}

	protected override void SetData(object data)
	{
		if (data is MapWorldLevelChangeData refData)
		{
			m_refData = refData;
		}
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		ClearCloseTimer();
		if (m_refData == null)
		{
			return;
		}
		if (WorldMapLvDifficultyContentUtil.TryGetDifficultyRow(m_refData.mapId, m_refData.currentLevel, out var row))
		{
			m_levelCurrentText.Value = row.name.ToString();
		}
		List<int> allArea = TDWorldAreaTable.GetAllArea(m_refData.mapId);
		if (allArea != null && allArea.Count > 0)
		{
			int id = TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(allArea.get_Item(0)).id;
			int num = int.MaxValue;
			foreach (var (num3, tDArea2) in TDBaseTable<TDAreaTable, TDArea, int>.GetInstance())
			{
				if (tDArea2.worldAreaId == id && num3 < num)
				{
					num = num3;
				}
			}
			TDArea data = TDBaseTable<TDAreaTable, TDArea, int>.GetData(num);
			m_mapNameText.Value = data.areaName.value;
			m_mapNameTextAlt.Value = data.areaName.value;
		}
		m_levelText.Value = DataConst.Number2Roma.get_Item(m_refData.prevLevel);
		m_levelNewText.Value = DataConst.Number2Roma.get_Item(m_refData.currentLevel);
		AudioManager.Play("Play_SFX_System_UI_StarDifficult_Switch_Confirm");
		m_closeTimerHandle = TimerMgr.instance.Once(OnTimeout, 3.5f);
	}

	private void ClearCloseTimer()
	{
		if (m_closeTimerHandle != -1)
		{
			TimerMgr.instance.Stop(m_closeTimerHandle);
			m_closeTimerHandle = -1;
		}
	}

	private void OnTimeout(float t)
	{
		ClearCloseTimer();
		CloseFlymsg();
	}

	public override bool OnPause()
	{
		bool result = base.OnPause();
		ClearCloseTimer();
		return result;
	}
}
