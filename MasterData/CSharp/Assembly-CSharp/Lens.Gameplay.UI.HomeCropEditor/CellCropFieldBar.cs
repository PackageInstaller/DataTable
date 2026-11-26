using System;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Home;

namespace Lens.Gameplay.UI.HomeCropEditor;

public class CellCropFieldBar : UIModule
{
	private LButton m_clickBtn;

	private LImage m_selectImg;

	private LImage m_iconImg;

	private LTextMeshProUGUI m_numText;

	private bool m_hasSetData;

	private int m_cellIndex;

	private uint m_lastRefreshBuildId;

	private uint m_buildId;

	private Action<int> m_clickCellCallback;

	private Action<int> m_longPressCellCallback;

	private void InitBind()
	{
		m_clickBtn = bind.GetComponent<LButton>("clickBtn");
		m_clickBtn.onClick.AddListener(OnClickBtn);
		m_clickBtn.onLongPress.AddListener(OnLongPressBtn);
		m_selectImg = bind.GetComponent<LImage>("selectImg");
		m_iconImg = bind.GetComponent<LImage>("iconImg");
		m_numText = bind.GetComponent<LTextMeshProUGUI>("numText");
	}

	private void DisposeBind()
	{
		m_clickBtn.onClick.RemoveAllListeners();
		m_clickBtn.onLongPress.RemoveListener(OnLongPressBtn);
		m_clickBtn = null;
		m_selectImg = null;
		m_iconImg = null;
		m_numText = null;
	}

	private void InitFields()
	{
		m_hasSetData = false;
		m_cellIndex = -1;
		m_lastRefreshBuildId = 0u;
		m_buildId = 0u;
		m_clickCellCallback = null;
		m_longPressCellCallback = null;
	}

	private void DisposeFields()
	{
		m_hasSetData = false;
		m_cellIndex = -1;
		m_lastRefreshBuildId = 0u;
		m_buildId = 0u;
		m_clickCellCallback = null;
		m_longPressCellCallback = null;
	}

	public bool GetHasSetData()
	{
		return m_hasSetData;
	}

	public int GetCellIndex()
	{
		return m_cellIndex;
	}

	public override void Created()
	{
		InitBind();
		InitFields();
	}

	public override void OnClose()
	{
		DisposeBind();
		DisposeFields();
	}

	public void SetData(int cellIndex, uint buildId, Action<int> clickCellCallback, Action<int> longPressCellCallback)
	{
		m_cellIndex = cellIndex;
		m_buildId = buildId;
		m_clickCellCallback = clickCellCallback;
		m_longPressCellCallback = longPressCellCallback;
		m_hasSetData = true;
	}

	public void RefreshView()
	{
		if (!m_hasSetData)
		{
			MJLog.LogError("[耕田交互] CellCropFieldBar SetData后才能RefreshView", ELogModule.Home);
			return;
		}
		if (TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData((int)m_buildId) == null)
		{
			MJLog.LogError($"[耕田交互] CellCropFieldBar build异常:{m_buildId}", ELogModule.Home);
			return;
		}
		m_iconImg.LoadSprite(TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData((int)m_buildId).GetBuildIcon());
		RefreshNum();
	}

	public void RefreshSelect(bool isSelect)
	{
		m_selectImg.gameObject.TrySetActive(isSelect);
	}

	public void RefreshNum()
	{
		int buildNumById = StoreManager.GetStore<HomeStore>().GetBuildNumById((int)m_buildId);
		int maxBuildNumById = AzurWorld.HomeMgr.GetMaxBuildNumById((int)m_buildId);
		m_numText.text = $"{buildNumById}/{maxBuildNumById}";
	}

	private void OnClickBtn()
	{
		m_clickCellCallback?.Invoke(m_cellIndex);
	}

	private void OnLongPressBtn()
	{
		m_longPressCellCallback?.Invoke(m_cellIndex);
	}
}
