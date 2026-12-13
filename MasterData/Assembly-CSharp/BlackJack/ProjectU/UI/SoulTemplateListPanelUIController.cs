using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class SoulTemplateListPanelUIController : UIControllerBase
{
	public Action<int> ActionOnPreviewTemplateChange;

	public Action ActionOnNextBatchBtnClick;

	private List<SoulTemplateItemUIController> m_soulTemplateCtrls = new List<SoulTemplateItemUIController>();

	[AutoBind("./ContentGroup/FilterView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_recTemplateRoot;

	[AutoBind("./ContentGroup/FilterView/Viewport/Content/PlanGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_recTemplateItem;

	[AutoBind("./ContentGroup/ChangeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_nextBatchBtn;

	[AutoBind("./ContentGroup/ToggleButton", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_chooseAllToggle;

	public IEnumerable<int> AllChooseTemplateIds => from soulTemplateItemUIController in m_soulTemplateCtrls
		where soulTemplateItemUIController.IsChoose
		select soulTemplateItemUIController.TemplateId;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_recTemplateItem.SetActiveSafely(_1: false);
		m_nextBatchBtn.AddClickListener(OnNextBatchBtnClick);
		m_chooseAllToggle.onValueChanged.AddListener(OnChooseAllToggleChange);
	}

	public void UpdateTemplates(List<int> _1)
	{
		m_soulTemplateCtrls.ForEach((SoulTemplateItemUIController soulTemplateItemUIController) =>
		{
			soulTemplateItemUIController.HideTemplate();
		});
		for (int num = 0; num < _1.Count; num++)
		{
			if (num >= m_soulTemplateCtrls.Count)
			{
				SoulTemplateItemUIController item = GameObjectUtility.AddControllerToGameObject<SoulTemplateItemUIController>(GameObjectInstanteUtil.Instantiate(m_recTemplateItem, m_recTemplateRoot, _1: false));
				m_soulTemplateCtrls.Add(item);
			}
			m_soulTemplateCtrls.get_Item(num).UpdateTemplate();
			m_soulTemplateCtrls.get_Item(num).ActionOnTemplatePreview = OnPreviewTemplate;
		}
	}

	private void OnPreviewTemplate(int _1)
	{
		m_soulTemplateCtrls.ForEach((SoulTemplateItemUIController soulTemplateItemUIController) =>
		{
			soulTemplateItemUIController.SetSelectState(soulTemplateItemUIController.TemplateId == _1);
		});
		if (ActionOnPreviewTemplateChange != null)
		{
			ActionOnPreviewTemplateChange(_1);
		}
	}

	private void OnNextBatchBtnClick()
	{
		if (ActionOnNextBatchBtnClick != null)
		{
			ActionOnNextBatchBtnClick();
		}
	}

	private void OnChooseAllToggleChange(bool _1)
	{
		m_soulTemplateCtrls.ForEach((SoulTemplateItemUIController soulTemplateItemUIController) =>
		{
			soulTemplateItemUIController.SetToggleState(m_chooseAllToggle.isOn);
		});
	}
}
