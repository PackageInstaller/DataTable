using Azur.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleBagNumBottom : UIModule
{
	private const string TXT_NUM_LIMIT = "txt_numLimit";

	private const string TXT_NUM_LIMIT_MAX = "txt_numLimitMax";

	private const string GO_SMELT = "go_smelt";

	private const string GO_NUM_LIMIT = "go_numLimit";

	private const string ON_CLICK_SMELT = "onClick_smelt";

	private const string GO_DECOMPOSE = "go_decompose";

	private const string ON_CLICK_DECOMPOSE = "on_click_decompose";

	private LTextMeshProUGUIBinderWrap<string> m_txtNumLimit;

	private LTextMeshProUGUIBinderWrap<string> m_txtNumLimitMax;

	private GameObjectBinderWrapBool m_goSmelt;

	private GameObjectBinderWrapBool m_goNumLimit;

	private LButtonBinderWrap<UnityAction> m_onClickSmelt;

	private GameObjectBinderWrapBool m_goDecompose;

	private LButtonBinderWrap<UnityAction> m_onClickDecompose;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtNumLimit = new LTextMeshProUGUIBinderWrap<string>("txt_numLimit", bind);
		m_txtNumLimitMax = new LTextMeshProUGUIBinderWrap<string>("txt_numLimitMax", bind);
		m_goSmelt = new GameObjectBinderWrapBool("go_smelt", bind);
		m_goNumLimit = new GameObjectBinderWrapBool("go_numLimit", bind);
		m_onClickSmelt = new LButtonBinderWrap<UnityAction>("onClick_smelt", bind);
		m_goDecompose = new GameObjectBinderWrapBool("go_decompose", bind);
		m_onClickDecompose = new LButtonBinderWrap<UnityAction>("on_click_decompose", bind);
	}

	public override void Created()
	{
		m_onClickSmelt.Add = OnClick_Smelt;
		m_onClickDecompose.Add = _OnClickDecompose;
	}

	public void OnClick_Smelt()
	{
		UIManager.Open("pageAccessorySmelting");
	}

	public void refreshLimit(ModuleBagNumBottomParams data)
	{
		if (data == null)
		{
			return;
		}
		m_goNumLimit.Value = data.needShowNumLimit;
		m_goSmelt.Value = data.showSmelt;
		m_goDecompose.Value = data.showDecompose;
		if (data.needShowNumLimit)
		{
			m_txtNumLimitMax.Value = "/" + data.numLimit;
			if (data.hasNum < data.numLimit)
			{
				m_txtNumLimit.Value = data.hasNum.ToString();
			}
			else
			{
				m_txtNumLimit.Value = GameUtil.FillColor(data.hasNum.ToString(), "#ff7e6d");
			}
		}
	}

	private void _OnClickDecompose()
	{
		UIManager.Open<PageSoulEssenceDecompose>();
	}
}
