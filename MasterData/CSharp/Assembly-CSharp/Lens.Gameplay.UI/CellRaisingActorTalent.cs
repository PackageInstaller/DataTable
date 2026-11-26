using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Scenario;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellRaisingActorTalent : UIModule
{
	protected const string BTN_TALENT = "btn_talent";

	protected const string TXT_NAME = "txt_name";

	protected const string IMG_BG_ON = "img_bg_on";

	protected const string IMG_BG_OFF = "img_bg_off";

	protected const string COLOR_NAME = "color_name";

	protected LButtonBinderWrap<UnityAction> m_btnTalent;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected GameObjectBinderWrapBool m_imgBgOn;

	protected GameObjectBinderWrapBool m_imgBgOff;

	protected LTextMeshProUGUIBinderWrapColor m_colorName;

	protected const string HIGH_LIGHT_CTRL = "highLightCtrl";

	protected LStatusCtrl m_highLightCtrl;

	public override void BindComponent()
	{
		base.BindComponent();
		m_highLightCtrl = bind.GetComponent<LStatusCtrl>("highLightCtrl");
		m_btnTalent = new LButtonBinderWrap<UnityAction>("btn_talent", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		if (bind.uiBinding.BindComponentMap.ContainsKey("img_bg_on"))
		{
			m_imgBgOn = new GameObjectBinderWrapBool("img_bg_on", bind);
		}
		if (bind.uiBinding.BindComponentMap.ContainsKey("img_bg_off"))
		{
			m_imgBgOff = new GameObjectBinderWrapBool("img_bg_off", bind);
		}
		if (bind.uiBinding.BindComponentMap.ContainsKey("color_name"))
		{
			m_colorName = new LTextMeshProUGUIBinderWrapColor("color_name", bind);
		}
	}

	public override void Created()
	{
		m_highLightCtrl?.Bind(bind);
		m_btnTalent.Add = BtnClickHandle_Talent;
	}

	public void Init(int talentId, int index)
	{
		TDGameEventsCulStatus data = TDBaseTable<TDGameEventsCulStatusTable, TDGameEventsCulStatus, int>.GetData(talentId);
		if (data == null)
		{
			MJLog.LogError("未获取到天赋特性配置,ID:{0}", talentId);
			return;
		}
		m_txtName.Value = data.statusName.value;
		m_highLightCtrl?.ChangeStatus(1);
	}

	private void BtnClickHandle_Talent()
	{
		if (!AzurWorld.scenarioManager.DataHelper.TipShow)
		{
			UITipBubbleParams uITipBubbleParams = ClassManager.Get<UITipBubbleParams>();
			uITipBubbleParams.prefabPath = "UI/Pages/Scenario/Tips/moduleRaisingTipTalent.prefab";
			uITipBubbleParams.moduleType = typeof(ModuleRaisingTipTalent);
			uITipBubbleParams.trans = gameObject.transform;
			uITipBubbleParams.pointTo = 2;
			uITipBubbleParams.bCanTouch = true;
			uITipBubbleParams.alpha = 1f;
			uITipBubbleParams.posOffset = new Vector3(117f, 0f, 0f);
			uITipBubbleParams.borderDistance = new Vector2(0f, 30f);
			uITipBubbleParams.bHideArrow = false;
			ModuleRaisingTipTalentParams moduleRaisingTipTalentParams = ClassManager.Get<ModuleRaisingTipTalentParams>();
			moduleRaisingTipTalentParams.showType = "trait";
			uITipBubbleParams.moduleOptions = moduleRaisingTipTalentParams;
			UIManager.Open<PageTipBubbleNew>(uITipBubbleParams);
		}
	}
}
