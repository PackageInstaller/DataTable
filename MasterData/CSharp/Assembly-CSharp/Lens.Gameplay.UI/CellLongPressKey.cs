using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellLongPressKey : UIModule
{
	protected const string PRESS_PERCENT = "press_percent";

	protected const string ACTIVE_PC = "active_pc";

	protected const string ACTIVE_MOBILE = "active_mobile";

	protected LImageBinderWrapFloat m_pressPercent;

	protected GameObjectBinderWrapBool m_activePc;

	protected GameObjectBinderWrapBool m_activeMobile;

	protected const string IMG_BOTTOM = "img_Bottom";

	protected RectTransform m_imgBottom;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgBottom = bind.GetComponent<RectTransform>("img_Bottom");
		m_pressPercent = new LImageBinderWrapFloat("press_percent", bind);
		m_activePc = new GameObjectBinderWrapBool("active_pc", bind);
		m_activeMobile = new GameObjectBinderWrapBool("active_mobile", bind);
	}

	public override void Created()
	{
	}

	public override void Destroy()
	{
		ClearShortKey();
		base.Destroy();
	}

	public void RefreshPlatform(bool isPc)
	{
		m_activePc.Value = false;
		m_activeMobile.Value = !isPc;
	}

	public void ClearShortKey()
	{
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
	}

	public void SetPressPercent(float percent)
	{
		m_pressPercent.Value = percent;
	}

	public void ResetPressPercent()
	{
		SetPressPercent(0f);
	}
}
