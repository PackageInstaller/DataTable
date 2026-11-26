using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class CellHomeDormitoryHero : UIModule
{
	private const string CELL_ENTER_ANIMATION = "anim_homecenter_pet_cell_in";

	private RectTransform m_cellRectTrans;

	private RectTransform m_selectRectTrans;

	private RectTransform m_nextLineRectTrans;

	private LImage m_heroMImg;

	private RectTransform m_heroEntityInHomeRectTrans;

	private RectTransform m_inCurHomeDormRectTrans;

	private RectTransform m_inHomeDormRectTrans;

	private LTextMeshProUGUI m_favorabilityNumText;

	private LTextMeshProUGUI m_heroNameText;

	private LButton m_cellBtn;

	public string mainStateName;

	public int updateTimerId = -1;

	public CellHomeDormitoryHeroBaseData m_cellHomeDormitoryHeroBaseData;

	public CanvasGroup cellCanvasGroup { get; private set; }

	public LAnimation cellAnim { get; private set; }

	public override void Created()
	{
		m_cellRectTrans = bind.GetComponent<RectTransform>("cellRectTrans");
		m_selectRectTrans = bind.GetComponent<RectTransform>("selectRectTrans");
		m_nextLineRectTrans = bind.GetComponent<RectTransform>("nextLineRectTrans");
		m_heroMImg = bind.GetComponent<LImage>("heroMImg");
		m_heroEntityInHomeRectTrans = bind.GetComponent<RectTransform>("heroEntityInHomeRectTrans");
		m_inCurHomeDormRectTrans = bind.GetComponent<RectTransform>("inCurHomeDormRectTrans");
		m_inHomeDormRectTrans = bind.GetComponent<RectTransform>("inHomeDormRectTrans");
		m_favorabilityNumText = bind.GetComponent<LTextMeshProUGUI>("favorabilityNumText");
		m_heroNameText = bind.GetComponent<LTextMeshProUGUI>("heroNameText");
		m_cellBtn = bind.GetComponent<LButton>("cellBtn");
		m_cellBtn.onClick.AddListener(OnClickCell);
		cellAnim = bind.GetComponent<LAnimation>("cellAnim");
		cellCanvasGroup = cellAnim.GetComponent<CanvasGroup>();
	}

	public override void OnOpen()
	{
		m_cellBtn.onSelected.AddListener(OnNavSelected);
		updateTimerId = TimerMgr.instance.Repeat(OnUpdate, 0f);
	}

	public override void OnClose()
	{
		m_cellBtn.onSelected.RemoveListener(OnNavSelected);
		TimerMgr.instance.Stop(updateTimerId);
		updateTimerId = -1;
		m_cellHomeDormitoryHeroBaseData = default;
		base.OnClose();
	}

	private void OnNavSelected()
	{
		if (InputManager.IsEnableGamePad)
		{
			Animation animation = cellAnim.Animation;
			AnimationState animationState = animation.get_Item("anim_homecenter_pet_cell_in");
			if (!(animationState == null) && (animation.IsPlaying("anim_homecenter_pet_cell_in") || !(cellCanvasGroup.alpha >= 1f)))
			{
				animation.Stop("anim_homecenter_pet_cell_in");
				animationState.clip.SampleAnimation(animation.gameObject, animationState.length);
				cellCanvasGroup.alpha = 1f;
			}
		}
	}

	public void OnUpdate(float deltaTime)
	{
		if (!cellAnim.Animation.isPlaying && !(cellCanvasGroup.alpha >= 1f))
		{
			cellCanvasGroup.alpha = 1f;
		}
	}

	public void RefreshData(CellHomeDormitoryHeroBaseData cellHomeDormitoryHeroBaseData)
	{
		m_cellHomeDormitoryHeroBaseData = cellHomeDormitoryHeroBaseData;
	}

	public void RefreshView()
	{
		m_cellRectTrans.gameObject.SetActive(m_cellHomeDormitoryHeroBaseData.HeroGuid != 0);
		m_selectRectTrans.gameObject.SetActive(m_cellHomeDormitoryHeroBaseData.IsSelect);
		m_nextLineRectTrans.gameObject.SetActive(m_cellHomeDormitoryHeroBaseData.IsHasNextLine);
		if (m_cellHomeDormitoryHeroBaseData.HeroGuid != 0L)
		{
			m_heroMImg.LoadSprite(m_cellHomeDormitoryHeroBaseData.HeroMImgPath);
			m_heroEntityInHomeRectTrans.gameObject.SetActive(m_cellHomeDormitoryHeroBaseData.IsHeroEntityInHome);
			m_inCurHomeDormRectTrans.gameObject.SetActive(m_cellHomeDormitoryHeroBaseData.IsInCurHomeDorm);
			m_inHomeDormRectTrans.gameObject.SetActive(m_cellHomeDormitoryHeroBaseData.IsInHomeDorm);
			m_favorabilityNumText.text = ((m_cellHomeDormitoryHeroBaseData.HeroFavorabilityLevel == -1) ? "" : $"{m_cellHomeDormitoryHeroBaseData.HeroFavorabilityLevel}");
			m_heroNameText.text = m_cellHomeDormitoryHeroBaseData.HeroName;
		}
	}

	public void OnClickCell()
	{
		VarList varList = VarList.Get() < m_cellHomeDormitoryHeroBaseData.HeroGuid < m_cellHomeDormitoryHeroBaseData.Index;
		EventAdapter<EPageHomeDormitoryEvent>.instance?.Dispatch(EPageHomeDormitoryEvent.ClickCellHomeDormitoryHero, varList);
	}

	public void SetSelect(bool isSelect)
	{
		m_cellHomeDormitoryHeroBaseData.IsSelect = isSelect;
		m_selectRectTrans.gameObject.SetActive(m_cellHomeDormitoryHeroBaseData.IsSelect);
	}
}
