using System;
using System.Collections.Generic;
using System.Text;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class cellExplorationSections : UIModule
{
	protected const string COMMON_BG = "commonBg";

	protected const string SELECT_BG = "selectBg";

	protected const string M_ARROW = "m_arrow";

	protected const string M_DESC = "m_desc";

	protected const string ON_CLICK = "onClick";

	protected const string BODY = "body";

	protected const string BODY_DYNAMIC = "bodyDynamic";

	protected const string BODYBG = "bodybg";

	protected const string M_DESC_SELECT = "m_desc_select";

	protected GameObjectBinderWrapBool m_commonBg;

	protected GameObjectBinderWrapBool m_selectBg;

	protected RectTransformBinderWrapVector3 m_mArrow;

	protected LTextMeshProUGUIBinderWrap<string> m_mDesc;

	protected LButtonBinderWrap<UnityAction> m_onClick;

	protected GameObjectBinderWrapBool m_body;

	protected LDynamicModuleBinderWrap<string> m_bodyDynamic;

	protected GameObjectBinderWrapBool m_bodybg;

	protected LTextMeshProUGUIBinderWrap<string> m_mDescSelect;

	protected const string CELL_ANIMATION = "cell_animation";

	protected const string M_TRANSFORM = "m_transform";

	protected Animation m_cellAnimation;

	protected RectTransform m_mTransform;

	protected RectTransform m_bodyRect;

	protected VerticalLayoutGroup m_bodyLayoutGroup;

	protected LayoutElement m_cellLayout;

	protected float m_headerHeight;

	private Action<int> m_headerClick;

	private int m_sectionIndex = -1;

	private float m_cachedBodyHeight = -1f;

	private string m_lastContentKey = string.Empty;

	private LDynamicModule BodyDynamicModule => m_bodyDynamic.bindData.obj as LDynamicModule;

	public override void BindComponent()
	{
		base.BindComponent();
		m_cellAnimation = bind.GetComponent<Animation>("cell_animation");
		m_mTransform = bind.GetComponent<RectTransform>("m_transform");
		m_commonBg = new GameObjectBinderWrapBool("commonBg", bind);
		m_selectBg = new GameObjectBinderWrapBool("selectBg", bind);
		m_mArrow = new RectTransformBinderWrapVector3("m_arrow", bind);
		m_mDesc = new LTextMeshProUGUIBinderWrap<string>("m_desc", bind);
		m_onClick = new LButtonBinderWrap<UnityAction>("onClick", bind);
		m_body = new GameObjectBinderWrapBool("body", bind);
		m_bodyDynamic = new LDynamicModuleBinderWrap<string>("bodyDynamic", bind);
		m_bodybg = new GameObjectBinderWrapBool("bodybg", bind);
		m_mDescSelect = new LTextMeshProUGUIBinderWrap<string>("m_desc_select", bind);
		m_bodyRect = (m_body.bindData.obj as GameObject)?.transform as RectTransform;
		m_bodyLayoutGroup = ((m_bodyRect != null) ? m_bodyRect.GetComponent<VerticalLayoutGroup>() : null);
		m_cellLayout = ((m_mTransform != null) ? m_mTransform.GetComponent<LayoutElement>() : null);
		m_headerHeight = ((m_mTransform != null) ? m_mTransform.sizeDelta.y : 0f);
	}

	public override void Created()
	{
		m_onClick.Add = OnHeaderButtonClicked;
		MapExplorationSectionBodyRuntime.Register(BodyDynamicModule);
	}

	public override void Destroy()
	{
		m_onClick.Remove = OnHeaderButtonClicked;
		base.Destroy();
	}

	public void PlayExpandAnimation()
	{
		m_cellAnimation.Stop();
		m_cellAnimation.Play();
	}

	public void SetDataContent(MapExplorationSectionCellData data, int index, Action<int> onHeaderClick)
	{
		m_sectionIndex = index;
		m_headerClick = onHeaderClick;
		ClosePetTips();
		if (data == null)
		{
			m_lastContentKey = string.Empty;
			m_cachedBodyHeight = -1f;
			m_mDesc.Value = string.Empty;
			m_mDescSelect.Value = string.Empty;
			m_commonBg.Value = true;
			m_selectBg.Value = false;
			m_mArrow.Value = Vector3.zero;
			m_body.Value = false;
			m_bodybg.Value = false;
			HideSectionBody();
			ApplyCellHeight(0f);
			return;
		}
		string text = BuildContentKey(data);
		if (text != m_lastContentKey)
		{
			m_lastContentKey = text;
			m_cachedBodyHeight = -1f;
		}
		m_mDesc.Value = data.HeaderText ?? string.Empty;
		m_mDescSelect.Value = data.HeaderText ?? string.Empty;
		m_commonBg.Value = !data.Expanded;
		m_selectBg.Value = data.Expanded;
		m_mArrow.Value = (data.Expanded ? new Vector3(0f, 0f, 180f) : Vector3.zero);
		m_body.Value = data.Expanded;
		m_bodybg.Value = data.Expanded;
		if (!data.Expanded)
		{
			ApplyCellHeight(0f);
		}
		else if (m_cachedBodyHeight >= 0f)
		{
			ResetBodyContentPosition();
			ApplyCellHeight(m_cachedBodyHeight);
		}
		else
		{
			RefreshSectionBody(data);
		}
	}

	private void RefreshSectionBody(MapExplorationSectionCellData data)
	{
		LDynamicModule bodyDynamicModule = BodyDynamicModule;
		if (bodyDynamicModule == null)
		{
			ApplyCellHeight(0f);
			return;
		}
		if (data == null || !data.Expanded || data.BodyKind == MapExplorationSectionBodyKind.None)
		{
			HideSectionBody();
			ApplyCellHeight(0f);
			return;
		}
		if (!MapExplorationSectionBodyDefinitions.TryGet(data.BodyKind, out var definition) || string.IsNullOrEmpty(definition.PrefabPath))
		{
			HideSectionBody();
			ApplyCellHeight(0f);
			return;
		}
		switch (data.BodyKind)
		{
		case MapExplorationSectionBodyKind.Boss:
			bodyDynamicModule.SetCurrentModuleByKey(this, definition.Key, ELPrefabLoadType.ForceSync, (section_boss module) =>
			{
				module?.SetDataContent(data.BodyData);
				module?.ResetContentPosition();
				OnBodyHeightReady(module?.BodyPreferredHeight ?? 0f);
			});
			break;
		case MapExplorationSectionBodyKind.Build:
			bodyDynamicModule.SetCurrentModuleByKey(this, definition.Key, ELPrefabLoadType.ForceSync, (section_build module) =>
			{
				module?.SetDataContent(data.BodyData);
				module?.ResetContentPosition();
				OnBodyHeightReady(module?.BodyPreferredHeight ?? 0f);
			});
			break;
		case MapExplorationSectionBodyKind.Pet:
			bodyDynamicModule.SetCurrentModuleByKey(this, definition.Key, ELPrefabLoadType.ForceSync, (section_pet module) =>
			{
				module?.SetDataContent(data.BodyData);
				module?.ResetContentPosition();
				OnBodyHeightReady(module?.BodyPreferredHeight ?? 0f);
			});
			break;
		case MapExplorationSectionBodyKind.Photo:
			bodyDynamicModule.SetCurrentModuleByKey(this, definition.Key, ELPrefabLoadType.ForceSync, (section_photo module) =>
			{
				module?.SetDataContent(data.BodyData);
				module?.ResetContentPosition();
				OnBodyHeightReady(module?.BodyPreferredHeight ?? 0f);
			});
			break;
		case MapExplorationSectionBodyKind.StarTrans:
			bodyDynamicModule.SetCurrentModuleByKey(this, definition.Key, ELPrefabLoadType.ForceSync, (section_starTrans module) =>
			{
				module?.SetDataContent(data.BodyData);
				module?.ResetContentPosition();
				OnBodyHeightReady(module?.BodyPreferredHeight ?? 0f);
			});
			break;
		default:
			HideSectionBody();
			ApplyCellHeight(0f);
			break;
		}
	}

	private void ResetBodyContentPosition()
	{
		(BodyDynamicModule?.GetCurrentUIModule() as SectionBodyBase)?.ResetContentPosition();
	}

	private void OnBodyHeightReady(float bodyHeight)
	{
		m_cachedBodyHeight = bodyHeight;
		ApplyCellHeight(bodyHeight);
	}

	private void ApplyCellHeight(float bodyHeight)
	{
		float num = 0f;
		if (m_bodyLayoutGroup != null && m_body.Value)
		{
			num = m_bodyLayoutGroup.padding.top + m_bodyLayoutGroup.padding.bottom;
		}
		float num2 = m_headerHeight + bodyHeight + num;
		if (m_bodyRect != null)
		{
			m_bodyRect.sizeDelta = new Vector2(m_bodyRect.sizeDelta.x, bodyHeight + num);
		}
		if (m_mTransform != null)
		{
			m_mTransform.sizeDelta = new Vector2(m_mTransform.sizeDelta.x, num2);
		}
		if (m_cellLayout != null)
		{
			m_cellLayout.preferredHeight = num2;
		}
	}

	private void HideSectionBody()
	{
		BodyDynamicModule?.SetCurrentModule(null);
	}

	private static string BuildContentKey(MapExplorationSectionCellData data)
	{
		if (data == null)
		{
			return string.Empty;
		}
		MapExplorationSectionBodyData bodyData = data.BodyData;
		if (bodyData == null)
		{
			return $"{data.HeaderText}|{(int)data.BodyKind}|{data.Expanded}";
		}
		StringBuilder stringBuilder = new StringBuilder(128);
		stringBuilder.Append(data.HeaderText);
		stringBuilder.Append('|');
		stringBuilder.Append((int)data.BodyKind);
		stringBuilder.Append('|');
		stringBuilder.Append(data.Expanded);
		AppendTransferIds(stringBuilder, bodyData.BigTransferItems);
		AppendTransferIds(stringBuilder, bodyData.LittleTransferItems);
		AppendCommonIds(stringBuilder, bodyData.BuildItems);
		AppendCommonIds(stringBuilder, bodyData.CommonPetItems);
		AppendCommonIds(stringBuilder, bodyData.BigPetItems);
		AppendCommonIds(stringBuilder, bodyData.BigBossItems);
		AppendCommonIds(stringBuilder, bodyData.EliteBossItems);
		AppendCommonIds(stringBuilder, bodyData.PhotoItems);
		return stringBuilder.ToString();
	}

	private static void AppendCommonIds(StringBuilder key, List<MapExplorationCommonItemData> items)
	{
		key.Append('|');
		int count = items.Count;
		key.Append(count);
		for (int i = 0; i < count; i++)
		{
			key.Append(',');
			key.Append(items.get_Item(i).Id);
		}
	}

	private static void AppendTransferIds(StringBuilder key, List<MapExplorationTransferItemData> items)
	{
		key.Append('|');
		int count = items.Count;
		key.Append(count);
		for (int i = 0; i < count; i++)
		{
			key.Append(',');
			key.Append(items.get_Item(i).Id);
		}
	}

	private void ClosePetTips()
	{
		(BodyDynamicModule?.GetCurrentUIModule() as section_pet)?.CloseOpenPetTips();
	}

	private void OnHeaderButtonClicked()
	{
		if (m_sectionIndex >= 0)
		{
			m_headerClick?.Invoke(m_sectionIndex);
		}
	}
}
