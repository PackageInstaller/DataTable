using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class CellHomeDormitoryHeroPixel : UIModule
{
	private RectTransform m_selectRectTrans;

	private RectTransform m_empty;

	private RectTransform m_content;

	private RectTransform m_reddotSmall;

	private LTextMeshProUGUI m_orderText;

	private LButton m_cellBtn;

	private ModulePixelImg m_heroPixelImgModule;

	private CellHomeDormitoryHeroPixelBaseData m_cellHomeDormitoryHeroPixelBaseData;

	private string m_oldHeroPixelImgPath;

	private string m_redDotKey;

	private bool m_isNavAutoSubmit;

	public override void Created()
	{
		m_selectRectTrans = bind.GetComponent<RectTransform>("selectRectTrans");
		m_empty = bind.GetComponent<RectTransform>("empty");
		m_content = bind.GetComponent<RectTransform>("content");
		m_reddotSmall = bind.GetComponent<RectTransform>("reddotSmall");
		m_orderText = bind.GetComponent<LTextMeshProUGUI>("orderText");
		m_cellBtn = bind.GetComponent<LButton>("cellBtn");
		m_cellBtn.onClick.AddListener(OnClickCell);
		m_cellBtn.onSelected.AddListener(OnNavSelected);
		m_cellBtn.onDeselected.AddListener(OnNavDeselected);
		m_heroPixelImgModule = AddModule<ModulePixelImg, GameObject>(this, bind.GetComponent<UIBinding>("heroPixelImgModule").gameObject);
	}

	public override void OnClose()
	{
		UnRegisterRedDot();
		m_cellHomeDormitoryHeroPixelBaseData = default;
		m_cellBtn.onClick.RemoveAllListeners();
		m_isNavAutoSubmit = false;
		m_cellBtn.onSelected.RemoveListener(OnNavSelected);
		m_cellBtn.onDeselected.RemoveListener(OnNavDeselected);
		m_cellBtn = null;
		m_orderText = null;
		m_empty = null;
		m_content = null;
		m_selectRectTrans = null;
		m_heroPixelImgModule.Stop();
		m_heroPixelImgModule = null;
		base.OnClose();
	}

	private bool OnCheckHaveRoleDailyTopicDot(RedDotNode dotNode)
	{
		return StoreManager.GetStore<HomeDormStore>().HomeRoleDailyTopicData.IsHaveDailyTopicOfRole(m_cellHomeDormitoryHeroPixelBaseData.HeroGuid);
	}

	private void UnRegisterRedDot()
	{
		if (!string.IsNullOrEmpty(m_redDotKey))
		{
			AzurWorld.RedDotMgr.UnRegistRedDot(m_redDotKey);
			m_redDotKey = "";
		}
	}

	public void RefreshData(CellHomeDormitoryHeroPixelBaseData cellHomeDormitoryHeroPixelBaseData)
	{
		UnRegisterRedDot();
		m_oldHeroPixelImgPath = m_cellHomeDormitoryHeroPixelBaseData.HeroPixelImgPath;
		m_cellHomeDormitoryHeroPixelBaseData = cellHomeDormitoryHeroPixelBaseData;
		m_redDotKey = $"HomeDorm_RoleDailyTopic_MgrRole{m_cellHomeDormitoryHeroPixelBaseData.HeroGuid}";
		if (AzurWorld.RedDotMgr.GetRedDot(m_redDotKey) == null)
		{
			AzurWorld.RedDotMgr.RegistRedDotWithPrefix(m_redDotKey, OnCheckHaveRoleDailyTopicDot, isRefresh: true);
		}
		AzurWorld.RedDotMgr.BindRedDotRenderer(m_redDotKey, m_reddotSmall.gameObject);
	}

	public void RefreshView()
	{
		m_empty.gameObject.SetActive(m_cellHomeDormitoryHeroPixelBaseData.HeroGuid == 0);
		m_content.gameObject.SetActive(m_cellHomeDormitoryHeroPixelBaseData.HeroGuid != 0);
		if (m_cellHomeDormitoryHeroPixelBaseData.IsOnly)
		{
			m_orderText.gameObject.SetActive(value: false);
		}
		else
		{
			m_orderText.gameObject.SetActive(value: true);
			m_orderText.text = $"0{m_cellHomeDormitoryHeroPixelBaseData.HomeDormIndex}";
		}
		m_selectRectTrans.gameObject.SetActive(m_cellHomeDormitoryHeroPixelBaseData.IsSelect);
		RefreshHeroPixelImgModule();
	}

	private void RefreshHeroPixelImgModule()
	{
		if (!(m_oldHeroPixelImgPath == m_cellHomeDormitoryHeroPixelBaseData.HeroPixelImgPath) || string.IsNullOrEmpty(m_cellHomeDormitoryHeroPixelBaseData.HeroPixelImgPath))
		{
			if (string.IsNullOrEmpty(m_cellHomeDormitoryHeroPixelBaseData.HeroPixelImgPath))
			{
				m_heroPixelImgModule.gameObject.SetActive(value: false);
				m_heroPixelImgModule.Stop();
				return;
			}
			m_heroPixelImgModule.Stop();
			m_heroPixelImgModule.SetEndImg(m_cellHomeDormitoryHeroPixelBaseData.HeroPixelImgPath);
			m_heroPixelImgModule.Play();
			m_heroPixelImgModule.gameObject.SetActive(value: true);
		}
	}

	public void OnClickCell()
	{
		bool flag = !m_isNavAutoSubmit;
		m_isNavAutoSubmit = false;
		VarList varList = VarList.Get() < m_cellHomeDormitoryHeroPixelBaseData.HomeDormIndex < flag;
		EventAdapter<EPageHomeDormitoryEvent>.instance?.Dispatch(EPageHomeDormitoryEvent.ClickCellHomeDormitoryHeroPixel, varList);
	}

	private void OnNavSelected()
	{
		m_isNavAutoSubmit = InputManager.IsEnableGamePad && m_cellBtn.AutoSubmitAfterNavigate && !UIPageAreaStateMachine.instance.isPopping;
	}

	private void OnNavDeselected()
	{
		m_isNavAutoSubmit = false;
	}

	public void SetSelect(bool isSelect)
	{
		m_cellHomeDormitoryHeroPixelBaseData.IsSelect = isSelect;
		m_selectRectTrans.gameObject.SetActive(m_cellHomeDormitoryHeroPixelBaseData.IsSelect);
	}
}
