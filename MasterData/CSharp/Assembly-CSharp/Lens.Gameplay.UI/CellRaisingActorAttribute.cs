using Azur.Gameplay.Core;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellRaisingActorAttribute : UIModule
{
	protected const string IMG_ICON = "img_icon";

	protected const string TXT_NAME = "txt_name";

	protected const string TXT_CUR = "txt_cur";

	protected const string TXT_MAX = "txt_max";

	protected const string IMG_LEVEL = "img_level";

	protected const string IMG_FILL_1 = "img_fill_1";

	protected LImageBinderWrap<string> m_imgIcon;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCur;

	protected LTextMeshProUGUIBinderWrap<string> m_txtMax;

	protected LImageBinderWrap<string> m_imgLevel;

	protected LImageBinderWrapFloat m_imgFill1;

	protected const float Radius = 65f;

	protected const float Slider_Min = 0.12f;

	protected const float Slider_Max = 0.88f;

	private int _attributeId;

	protected int currentPreLevel;

	protected virtual string LevelIconPath => "ScenarioIcon/tex_cul{0}_common_word_{1}";

	public int AttributeID => _attributeId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_txtCur = new LTextMeshProUGUIBinderWrap<string>("txt_cur", bind);
		m_txtMax = new LTextMeshProUGUIBinderWrap<string>("txt_max", bind);
		m_imgLevel = new LImageBinderWrap<string>("img_level", bind);
		m_imgFill1 = new LImageBinderWrapFloat("img_fill_1", bind);
	}

	public override void Created()
	{
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVAttributeChange, OnAttrChange);
	}

	public override void Destroy()
	{
		base.Destroy();
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVAttributeChange, OnAttrChange);
	}

	public virtual void SetAttribute(int attrId)
	{
		_attributeId = attrId;
		TDGameEventsCulAttr data = TDBaseTable<TDGameEventsCulAttrTable, TDGameEventsCulAttr, int>.GetData(_attributeId);
		if (data == null)
		{
			MJLog.LogError("Raising attribute config not found: {0}", _attributeId);
			return;
		}
		m_txtName.Value = data.name.value;
		if (data.icon.Length > 1)
		{
			m_imgIcon.Value = data.icon[1];
		}
		SetAddValue(0);
	}

	public virtual void SetAddValue(int value)
	{
		RefreshShow();
	}

	protected int GetCurrentAttributeValue()
	{
		AzurWorld.scenarioManager.RuntimeData.attributeValue.TryGetValue(_attributeId, out var value);
		return value;
	}

	protected void UpdateFillWhite(float value)
	{
		m_imgFill1.Value = value;
	}

	protected void UpdateLevelIcon(int level)
	{
		int activityID = AzurWorld.scenarioManager.RuntimeData.ActivityID;
		TDGameEventsCulAttrRate data = TDBaseTable<TDGameEventsCulAttrRateTable, TDGameEventsCulAttrRate, int>.GetInstance().GetData(activityID, level);
		if (!(data == null))
		{
			int previousLevel = currentPreLevel;
			m_imgLevel.Value = string.Format(LevelIconPath, AzurWorld.scenarioManager.RuntimeData.RoleID, data.ratingText.value.ToLower());
			currentPreLevel = level;
			OnLevelChanged(previousLevel, level);
		}
	}

	protected virtual void OnLevelChanged(int previousLevel, int currentLevel)
	{
	}

	protected void GetAttrFillInfo(int attributeValue, out int curAttrRate, out float fill, out TDGameEventsCulAttrRate rateConfig)
	{
		int activityID = AzurWorld.scenarioManager.RuntimeData.ActivityID;
		rateConfig = TDBaseTable<TDGameEventsCulAttrRateTable, TDGameEventsCulAttrRate, int>.GetInstance().GetDataByValue(activityID, attributeValue);
		curAttrRate = ((rateConfig != null) ? rateConfig.rating : 0);
		TDGameEventsCulAttrRate nextData = TDBaseTable<TDGameEventsCulAttrRateTable, TDGameEventsCulAttrRate, int>.GetInstance().GetNextData(activityID, curAttrRate);
		if (rateConfig == null || nextData == null)
		{
			fill = 0.88f;
		}
		else
		{
			fill = Mathf.Lerp(0.12f, 0.88f, Mathf.Clamp01((float)(attributeValue - rateConfig.needAttr) / (float)(nextData.needAttr - rateConfig.needAttr)));
		}
	}

	protected void RefreshShow()
	{
		int currentAttributeValue = GetCurrentAttributeValue();
		GetAttrFillInfo(currentAttributeValue, out var curAttrRate, out var fill, out var rateConfig);
		TDGameEventsCulAttrRate nextData = TDBaseTable<TDGameEventsCulAttrRateTable, TDGameEventsCulAttrRate, int>.GetInstance().GetNextData(AzurWorld.scenarioManager.RuntimeData.ActivityID, curAttrRate);
		int num = ((nextData != null) ? nextData.needAttr : ((rateConfig != null) ? rateConfig.needAttr : 0));
		m_txtCur.Value = currentAttributeValue.ToString();
		m_txtMax.Value = $"/{num}";
		currentPreLevel = curAttrRate;
		UpdateFillWhite(fill);
		UpdateLevelIcon(curAttrRate);
	}

	protected virtual void OnAttrChange()
	{
		RefreshShow();
	}

	private void OnAttrChange(EScenarioEvent id, VarList args)
	{
		OnAttrChange();
	}
}
