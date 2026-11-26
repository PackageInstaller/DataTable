using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using DG.Tweening;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.Scenario;

public class ModuleTravelAttribute_Qiandai : ModuleTravelAttribute
{
	private const string GO_STAMINA_FILL_ADD = "go_staminaFillAdd";

	private const string PROGRESS_STAMINA_FILL_ADD = "progress_staminaFillAdd";

	private const string RECT_HANDLE_POS = "rect_handlePos";

	protected const string COLOR_STAMINA = "color_stamina";

	protected const string IMG_STAMINA_FILL = "img_staminaFill";

	protected const string IMG_EMOJ_ICON = "img_EmojIcon";

	protected const string IMG_EMOJ_BG = "img_EmojBg";

	protected const string BTN_EMOJ = "btn_Emoj";

	protected const string TXT_SP_CUR = "txt_spCur";

	protected const string TXT_VALUE_ALL = "txt_valueAll";

	private GameObjectBinderWrapBool m_goStaminaFillAdd;

	private LImageBinderWrapFloat m_progressStaminaFillAdd;

	private RectTransformBinderWrapVector2 m_rectHandlePos;

	private LListBinderModuleWrap<CellRaisingActorAttributeTravel_Qiandai> m_listActorAttributes_Qiandai;

	protected LImageBinderWrapColor m_colorStamina;

	protected LImageBinderWrapFloat m_imgStaminaFill;

	protected LImageBinderWrap<string> m_imgEmojIcon;

	protected LImageBinderWrap<string> m_imgEmojBg;

	protected LButtonBinderWrap<UnityAction> m_btnEmoj;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSpCur;

	protected LTextMeshProUGUIBinderWrap<string> m_txtValueAll;

	private const float TWEEN_DURATION = 0.6f;

	protected Tween m_progressTween;

	private int m_lastStaminaMax = -1;

	protected override void BindAttributesList()
	{
		m_listActorAttributes_Qiandai = new LListBinderModuleWrap<CellRaisingActorAttributeTravel_Qiandai>("list_actorAttributes", bind, this);
	}

	protected override void DisposeAttributeList()
	{
		m_listActorAttributes_Qiandai.Dispose();
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_goStaminaFillAdd = new GameObjectBinderWrapBool("go_staminaFillAdd", bind);
		m_progressStaminaFillAdd = new LImageBinderWrapFloat("progress_staminaFillAdd", bind);
		m_rectHandlePos = new RectTransformBinderWrapVector2("rect_handlePos", bind);
		m_colorStamina = new LImageBinderWrapColor("color_stamina", bind);
		m_imgStaminaFill = new LImageBinderWrapFloat("img_staminaFill", bind);
		m_imgEmojIcon = new LImageBinderWrap<string>("img_EmojIcon", bind);
		m_imgEmojBg = new LImageBinderWrap<string>("img_EmojBg", bind);
		m_btnEmoj = new LButtonBinderWrap<UnityAction>("btn_Emoj", bind);
		m_txtSpCur = new LTextMeshProUGUIBinderWrap<string>("txt_spCur", bind);
		m_txtValueAll = new LTextMeshProUGUIBinderWrap<string>("txt_valueAll", bind);
	}

	public override void Created()
	{
		base.Created();
		m_btnEmoj.Add = BtnHandle_MoodTip;
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		int stamina = AzurWorld.scenarioManager.RuntimeData.Stamina;
		int staminaMax = AzurWorld.scenarioManager.RuntimeData.StaminaMax;
		m_imgStaminaFill.Value = ((staminaMax > 0) ? ((float)stamina / (float)staminaMax) : 0f);
	}

	public override void Destroy()
	{
		m_progressTween?.Kill();
		m_progressTween = null;
		base.Destroy();
	}

	protected override void InitAttributeList()
	{
		m_listActorAttributes_Qiandai.SetOnAddAction(ListHandle_Attribute);
	}

	protected override void SetAttributesCount(int count)
	{
		if (count > 0)
		{
			m_listActorAttributes_Qiandai.Count = count;
		}
	}

	protected override void Refresh()
	{
		base.Refresh();
		RefreshView_Stamina();
		RefreshView_Mood();
	}

	private void RefreshView_Stamina()
	{
		int stamina = AzurWorld.scenarioManager.RuntimeData.Stamina;
		int staminaMax = AzurWorld.scenarioManager.RuntimeData.StaminaMax;
		if (stamina != lastStamina || staminaMax != m_lastStaminaMax)
		{
			m_txtSpCur.Value = stamina.ToString();
			m_txtValueAll.Value = StringTool.Format("/{0}", staminaMax);
			lastStamina = stamina;
			m_lastStaminaMax = staminaMax;
			float num = ((staminaMax > 0) ? ((float)stamina / (float)staminaMax) : 0f);
			m_goStaminaFillAdd.Value = true;
			m_progressStaminaFillAdd.Value = num;
			m_rectHandlePos.Value = new Vector2((staminaMax > 0) ? (((float)stamina / (float)staminaMax - 0.5f) * 140f * 2f) : 0f, 0f);
			m_progressTween = DOTween.To(() => m_imgStaminaFill.Value, (float x) =>
			{
				m_imgStaminaFill.Value = x;
			}, num, 0.6f).SetEase(Ease.InOutCubic).OnComplete(() =>
			{
				m_goStaminaFillAdd.Value = false;
			});
			m_colorStamina.Value = AzurWorld.scenarioManager.GetStaminaColor(stamina, staminaMax);
		}
	}

	protected void RefreshView_Mood()
	{
		int activityID = AzurWorld.scenarioManager.RuntimeData.ActivityID;
		int moodLevel = AzurWorld.scenarioManager.RuntimeData.MoodLevel;
		TDGameEventsCulMood data = TDBaseTable<TDGameEventsCulMoodTable, TDGameEventsCulMood, int>.GetInstance().GetData(activityID, moodLevel);
		if (data != null)
		{
			m_imgEmojIcon.Value = data.iconEmoji[0];
			m_imgEmojBg.Value = data.iconBg[0];
		}
	}

	protected void BtnHandle_MoodTip()
	{
		UITipBubbleParams uITipBubbleParams = ClassManager.Get<UITipBubbleParams>();
		uITipBubbleParams.bCanTouch = true;
		uITipBubbleParams.bHideArrow = false;
		uITipBubbleParams.alpha = 1f;
		uITipBubbleParams.trans = bind.Get<LButton>("btn_Emoj").gameObject.transform;
		uITipBubbleParams.prefabPath = "UI/Pages/Scenario/Tips/moduleRaisingTipMood.prefab";
		uITipBubbleParams.moduleType = typeof(ModuleRaisingTipMood);
		uITipBubbleParams.pointTo = 2;
		uITipBubbleParams.posOffset = new Vector3(-9f, -5f, 0f);
		uITipBubbleParams.borderDistance = new Vector2(25f, 20f);
		UIManager.Open<PageTipBubbleNew>(uITipBubbleParams);
	}
}
