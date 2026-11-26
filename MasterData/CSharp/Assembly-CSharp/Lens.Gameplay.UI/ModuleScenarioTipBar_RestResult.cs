using Azur.Gameplay.UI;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleScenarioTipBar_RestResult : ModuleScenarioTipBar_RestResultBase<UIModule>
{
	protected const string IMG_STAMINA_FILL = "img_staminaFill";

	protected const string TXT_DESC = "txt_desc";

	protected const string TXT_ADD_NUM = "txt_addNum";

	protected const string BTN_HIT_AREA = "btn_hitArea";

	protected LImageBinderWrapFloat m_imgStaminaFill;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	protected LTextMeshProUGUIBinderWrap<string> m_txtAddNum;

	protected LButtonBinderWrap<UnityAction> m_btnHitArea;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgStaminaFill = new LImageBinderWrapFloat("img_staminaFill", bind);
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txt_desc", bind);
		m_txtAddNum = new LTextMeshProUGUIBinderWrap<string>("txt_addNum", bind);
		m_btnHitArea = new LButtonBinderWrap<UnityAction>("btn_hitArea", bind);
	}

	protected override ref LImageBinderWrapFloat ImgStaminaFill()
	{
		return ref m_imgStaminaFill;
	}

	protected override ref LTextMeshProUGUIBinderWrap<string> TxtDesc()
	{
		return ref m_txtDesc;
	}

	protected override ref LTextMeshProUGUIBinderWrap<string> TxtAddNum()
	{
		return ref m_txtAddNum;
	}
}
