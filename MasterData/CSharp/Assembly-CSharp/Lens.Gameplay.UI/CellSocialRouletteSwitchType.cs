using Azur.Gameplay.UI;
using Lens.Framework;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellSocialRouletteSwitchType : UIModule
{
	private const string ON_CLICK_SELECT = "onClick_select";

	private const string TXT_NAME = "txt_Name";

	private LButtonBinderWrap<UnityAction> m_onClickSelect;

	private LTextMeshProUGUIBinderWrap<string> m_txtName;

	private int type;

	public override void BindComponent()
	{
		base.BindComponent();
		m_onClickSelect = new LButtonBinderWrap<UnityAction>("onClick_select", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_Name", bind);
	}

	public override void Created()
	{
	}

	public override void OnClose()
	{
		m_onClickSelect.Remove = ClickSwitch;
	}

	public void InitType(bool isInit, int _type, string name)
	{
		if (isInit)
		{
			m_onClickSelect.Add = ClickSwitch;
		}
		m_txtName.Value = name;
		type = _type;
	}

	public void ClickSwitch()
	{
		SocialRouletteArgs socialRouletteArgs = ClassManager.Get<SocialRouletteArgs>();
		socialRouletteArgs.type = type;
		Emit(ESocialRoulette.ClickSwitchType, (BaseModuleEventArgs)socialRouletteArgs);
	}
}
