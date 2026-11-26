using System;
using Azur.Gameplay.Table;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.Scenario;

public class CellScenarioSkillNode_Qiandai : CellScenarioSkillNodeBase
{
	protected const string ON_SELECTION = "OnSelection";

	protected const string TOGGLE_IS_ON = "toggle_is_on";

	protected const string IMG_ICON = "img_icon";

	protected const string TOGGLE_INTERACTABLE = "toggle_interactable";

	protected LToggleBinderWrap<UnityAction> m_onSelection;

	protected LToggleBinderWrapBool m_toggleIsOn;

	protected LImageBinderWrap<string> m_imgIcon;

	protected LToggleBinderWrapBool m_toggleInteractable;

	protected const string STYLE_CTRL = "styleCtrl";

	protected const string ANIM = "animation";

	protected const string STYLE_1_DYN = "skill_1_dyn";

	protected const string STYLE_2_DYN = "skill_2_dyn";

	protected const string STYLE_3_DYN = "skill_3_dyn";

	protected const string FX_RENDER_GROUP = "fx_rg";

	protected LUIStateController m_styleCtrl;

	protected Animation m_anim;

	protected LDynamicChild m_style1Dyn;

	protected LDynamicChild m_style2Dyn;

	protected LDynamicChild m_style3Dyn;

	protected LRendererGroup m_fxRg;

	private bool m_isChildReady;

	private Action<CellScenarioSkillNode_Qiandai> m_pageCallback;

	public string Style
	{
		get
		{
			return m_styleCtrl.CurrentState.stateName;
		}
		set
		{
			m_styleCtrl.SetToUIState(value);
		}
	}

	public override bool Select
	{
		get
		{
			return m_toggleIsOn.Value;
		}
		set
		{
			m_toggleIsOn.Value = value;
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_styleCtrl = bind.GetComponent<LUIStateController>("styleCtrl");
		m_anim = bind.GetComponent<Animation>("animation");
		m_style1Dyn = bind.GetComponent<LDynamicChild>("skill_1_dyn");
		m_style2Dyn = bind.GetComponent<LDynamicChild>("skill_2_dyn");
		m_style3Dyn = bind.GetComponent<LDynamicChild>("skill_3_dyn");
		m_fxRg = bind.GetComponent<LRendererGroup>("fx_rg");
		m_onSelection = new LToggleBinderWrap<UnityAction>("OnSelection", bind);
		m_toggleIsOn = new LToggleBinderWrapBool("toggle_is_on", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_toggleInteractable = new LToggleBinderWrapBool("toggle_interactable", bind);
	}

	public override void Created()
	{
		m_onSelection.Add = OnSelection;
		base.Created();
		if (m_style1Dyn != null)
		{
			m_style1Dyn.AddLoadCompleteListener(OnChildLoaded);
		}
		if (m_style2Dyn != null)
		{
			m_style2Dyn.AddLoadCompleteListener(OnChildLoaded);
		}
		if (m_style3Dyn != null)
		{
			m_style3Dyn.AddLoadCompleteListener(OnChildLoaded);
		}
	}

	public override void Destroy()
	{
		m_style1Dyn?.ClearListener();
		m_style2Dyn?.ClearListener();
		m_style3Dyn?.ClearListener();
		base.Destroy();
	}

	private void OnChildLoaded()
	{
		if (m_fxRg != null)
		{
			m_fxRg.SetRenderersDirty();
			m_fxRg.RebindController();
			m_fxRg.Controller?.ApplyValues();
		}
		if (!m_isChildReady)
		{
			m_isChildReady = true;
			m_pageCallback?.Invoke(this);
		}
	}

	public void SetOnLoadedCallback(Action<CellScenarioSkillNode_Qiandai> cb)
	{
		m_pageCallback = cb;
	}

	public override void SetToggleInteractable(bool isInteractable = true)
	{
		m_toggleInteractable.Value = isInteractable;
	}

	public override void RefreshSkillVisual(bool obtained, bool unlocked)
	{
		TDGameEventsCulSkillTree data = TDBaseTable<TDGameEventsCulSkillTreeTable, TDGameEventsCulSkillTree, int>.GetData(SkillID);
		if (!unlocked)
		{
			Style = "lock_l_" + (data.style + 1);
		}
		else if (!obtained)
		{
			Style = "lock_s_" + (data.style + 1);
		}
		else
		{
			Style = "style_" + (data.style + 1);
		}
		switch (data.style)
		{
		case 0:
			m_style1Dyn.LoadPrefab(LDynamicChild.LodType.None);
			break;
		case 1:
			m_style2Dyn.LoadPrefab(LDynamicChild.LodType.None);
			break;
		case 2:
			m_style3Dyn.LoadPrefab(LDynamicChild.LodType.None);
			break;
		}
		if (unlocked)
		{
			if (data != null && data.icon.Length > 1)
			{
				m_imgIcon.Value = (obtained ? data.icon[0] : data.icon[1]);
			}
		}
		else if (data != null && data.icon.Length > 1)
		{
			m_imgIcon.Value = data.icon[1];
		}
	}

	public override void CopyFrom(CellScenarioSkillNodeBase other)
	{
		SetSkill(other.SkillID, other.ActivityId, other.SaveId);
		if (other is CellScenarioSkillNode_Qiandai cellScenarioSkillNode_Qiandai)
		{
			Style = cellScenarioSkillNode_Qiandai.Style;
		}
	}

	private void OnSelection()
	{
		onSelection?.Invoke(this);
	}

	public void EndAndStopAnimation()
	{
		if (!(m_anim == null) && !(m_anim.clip == null))
		{
			AnimationState animationState = m_anim.get_Item(m_anim.clip.name);
			if (!(animationState == null))
			{
				animationState.enabled = true;
				animationState.time = animationState.length;
				m_anim.Sample();
				m_anim.Stop();
				animationState.enabled = false;
			}
		}
	}
}
