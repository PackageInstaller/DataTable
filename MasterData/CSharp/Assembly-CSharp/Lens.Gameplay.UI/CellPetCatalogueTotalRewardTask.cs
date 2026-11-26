using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Unity.Profiling;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellPetCatalogueTotalRewardTask : UIModule
{
	private static readonly ProfilerMarker s_refreshDataMarker = new ProfilerMarker("PetCatalogueRewardReceive.TaskCell.RefreshData");

	private const string TXT_TITLE = "txtTitle";

	private const string ACTIVE_ATTR = "activeAttr";

	private const string ACTIVE_PROBABILITY = "activeProbability";

	private LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	private GameObjectBinderWrapBool m_activeAttr;

	private GameObjectBinderWrapBool m_activeProbability;

	private const string RECT_CELL_CATALOG_PET = "rectCellCatalogPet";

	private const string RECT_ATTR_ROOT = "rectAttrRoot";

	private const string RECT_PROBABILITY_ROOT = "rectProbabilityRoot";

	private const string ANIMATOR = "animator";

	private const string ANIMATION_PET = "animationPet";

	private RectTransform m_rectCellCatalogPet;

	private RectTransform m_rectAttrRoot;

	private RectTransform m_rectProbabilityRoot;

	private Animator m_animator;

	private Animation m_animationPet;

	private CellCatalogPet m_cellCatalogPet;

	private readonly Queue<PetCatalogueUpType> m_upTypeQueue = new Queue<PetCatalogueUpType>();

	private int m_index;

	private float m_startTime;

	private bool m_finalAttrActive;

	private bool m_finalProbabilityActive;

	private Action<int> m_onAnimEnd;

	private bool m_isAnimEnd;

	private static readonly int AnimShow = Animator.StringToHash("Show");

	private static readonly int AnimAttribute = Animator.StringToHash("Attribute");

	private static readonly int AnimProbability = Animator.StringToHash("Probability");

	private static readonly int AnimSkip = Animator.StringToHash("Skip");

	private const string TIMER_NAME_SELF = "PetCatalogueUpSelf";

	private const string TIMER_NAME_UP_ROOT = "PetCatalogueUpShowType";

	private const float TIME_DELAY_SHOW = 1f;

	private const float TIME_ANIM_UP = 0.9f;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txtTitle", bind);
		m_activeAttr = new GameObjectBinderWrapBool("activeAttr", bind);
		m_activeProbability = new GameObjectBinderWrapBool("activeProbability", bind);
		m_rectCellCatalogPet = bind.GetComponent<RectTransform>("rectCellCatalogPet");
		m_rectAttrRoot = bind.GetComponent<RectTransform>("rectAttrRoot");
		m_rectProbabilityRoot = bind.GetComponent<RectTransform>("rectProbabilityRoot");
		m_animator = bind.GetComponent<Animator>("animator");
		m_animationPet = bind.GetComponent<Animation>("animationPet");
	}

	public override void Created()
	{
		m_cellCatalogPet = AddModule<CellCatalogPet, GameObject>(this, m_rectCellCatalogPet.gameObject);
	}

	public override void OnClose()
	{
		m_upTypeQueue.Clear();
		m_onAnimEnd = null;
		base.OnClose();
	}

	public void SetOnAnimEnd(Action<int> onAnimEnd)
	{
		m_onAnimEnd = onAnimEnd;
	}

	public void RefreshData(PagePetCatalogueSinglePetLvInfo info, int index, bool isSkipAnim, float startTime)
	{
		using (s_refreshDataMarker.Auto())
		{
			int petId = info.petId;
			int oldLv = info.oldLv;
			int targetLv = info.targetLv;
			m_index = index;
			m_startTime = startTime;
			TDIconographyLevelTable instance = TDBaseTable<TDIconographyLevelTable, TDIconographyLevel, int>.GetInstance();
			TDIconographyLevel dataByPetID = instance.GetDataByPetID(petId, oldLv);
			m_upTypeQueue.Clear();
			m_finalAttrActive = false;
			m_finalProbabilityActive = false;
			for (int i = oldLv + 1; i <= targetLv; i++)
			{
				int surveycoefficient = dataByPetID.surveycoefficient;
				dataByPetID = instance.GetDataByPetID(petId, i);
				PetCatalogueUpType petCatalogueUpType = PetCatalogueUpType.None;
				List<int> attrReward = dataByPetID.attrReward;
				if (attrReward != null && attrReward.Count > 0)
				{
					petCatalogueUpType |= PetCatalogueUpType.Attr;
					m_finalAttrActive = true;
				}
				if (dataByPetID.surveycoefficient > surveycoefficient)
				{
					petCatalogueUpType |= PetCatalogueUpType.Probability;
					m_finalProbabilityActive = true;
				}
				m_upTypeQueue.Enqueue(petCatalogueUpType);
			}
			m_txtTitle.Value = TDWordsTable.Get("ui_iconography_taskclear", dataByPetID.text.value);
			m_cellCatalogPet.SetDataContent(petId, isSelected: false, hideRedDot: true);
			if (isSkipAnim)
			{
				SkipAnim();
			}
			else
			{
				StartAnim();
			}
		}
	}

	private void StartAnim()
	{
		m_isAnimEnd = false;
		SetPetAnimation(isAuto: true);
		m_animator.SetBool(AnimSkip, value: false);
		m_animator.SetBool(AnimShow, value: false);
		m_activeAttr.Value = false;
		m_activeProbability.Value = false;
		float num = 1f * (float)m_index;
		float num2 = m_startTime + num - Time.time;
		if (num2 > 0f)
		{
			NewOrResetTimer("PetCatalogueUpSelf", OnTimerSelfShow, num2);
		}
		else
		{
			OnTimerSelfShow();
		}
	}

	public void SkipAnim()
	{
		m_animator.SetBool(AnimSkip, value: true);
		EndAnim();
	}

	private void EndAnim()
	{
		m_isAnimEnd = true;
		StopTimer("PetCatalogueUpShowType");
		SetPetAnimation(isAuto: false);
		m_animator.SetBool(AnimAttribute, value: false);
		m_animator.SetBool(AnimProbability, value: false);
		m_animator.SetBool(AnimShow, value: true);
		m_activeAttr.Value = m_finalAttrActive;
		m_activeProbability.Value = m_finalProbabilityActive;
		m_rectAttrRoot.localScale = Vector3.one;
		m_rectProbabilityRoot.localScale = Vector3.one;
	}

	private void SetPetAnimation(bool isAuto)
	{
		if ((bool)m_animationPet)
		{
			m_animationPet.playAutomatically = isAuto;
		}
	}

	private void OnTimerSelfShow(float value = 0f)
	{
		if (!m_isAnimEnd)
		{
			GameAudioManager.PlaySound("Play_SFX_System_QiboCatalogue_Pop");
			m_animator.SetBool(AnimShow, value: true);
			NewOrResetTimer("PetCatalogueUpShowType", OnTimerUpRootShow, 0.9f, -1);
		}
	}

	private void OnTimerUpRootShow(float value)
	{
		if (m_upTypeQueue.Count > 0)
		{
			PetCatalogueUpType petCatalogueUpType = m_upTypeQueue.Dequeue();
			GameAudioManager.PlaySound("Play_SFX_System_QiboCatalogue_AttributeUp");
			if (petCatalogueUpType.HasFlag(PetCatalogueUpType.Attr))
			{
				m_activeAttr.Value = true;
				m_animator.SetBool(AnimProbability, value: false);
				m_animator.SetBool(AnimAttribute, value: true);
			}
			if (petCatalogueUpType.HasFlag(PetCatalogueUpType.Probability))
			{
				m_activeProbability.Value = true;
				m_animator.SetBool(AnimAttribute, value: false);
				m_animator.SetBool(AnimProbability, value: true);
			}
		}
		else
		{
			EndAnim();
			m_onAnimEnd?.Invoke(m_index);
			m_onAnimEnd = null;
		}
	}
}
