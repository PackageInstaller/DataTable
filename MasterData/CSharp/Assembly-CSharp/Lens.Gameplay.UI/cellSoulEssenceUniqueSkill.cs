using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class cellSoulEssenceUniqueSkill : UIModule
{
	private const string TXT_STAR = "txt_star";

	private const string TXT_SKILL = "txt_skill";

	private const string TXT_CURRENT = "txt_current";

	private const string ACTIVE_CURRENT_BG = "active_currentBg";

	private const string ACTIVE_NEXT_BG = "active_nextBg";

	private const string ALPHA_ROOT = "alpha_root";

	private LTextMeshProUGUIBinderWrap<string> m_txtStar;

	private LTextMeshProUGUIBinderWrap<string> m_txtSkill;

	private LTextMeshProUGUIBinderWrap<string> m_txtCurrent;

	private GameObjectBinderWrapBool m_activeCurrentBg;

	private GameObjectBinderWrapBool m_activeNextBg;

	private CanvasGroupBinderWrapFloat m_alphaRoot;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtStar = new LTextMeshProUGUIBinderWrap<string>("txt_star", bind);
		m_txtSkill = new LTextMeshProUGUIBinderWrap<string>("txt_skill", bind);
		m_txtCurrent = new LTextMeshProUGUIBinderWrap<string>("txt_current", bind);
		m_activeCurrentBg = new GameObjectBinderWrapBool("active_currentBg", bind);
		m_activeNextBg = new GameObjectBinderWrapBool("active_nextBg", bind);
		m_alphaRoot = new CanvasGroupBinderWrapFloat("alpha_root", bind);
	}

	public override void Created()
	{
	}

	public void Refresh(cellSoulEssenceUniqueSkillParams data)
	{
		m_txtStar.Value = data.starText ?? string.Empty;
		m_txtSkill.Value = data.skillText ?? string.Empty;
		m_txtCurrent.Value = data.currentText ?? string.Empty;
		m_activeCurrentBg.Value = data.currentBgActive;
		m_activeNextBg.Value = data.nextBgActive;
		m_alphaRoot.Value = Mathf.Clamp01(data.skillDesAlpha);
	}
}
