using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleCommonTipBubbleText : UIModule
{
	private const string TITLE_ACTIVE = "titleActive";

	private const string TEXT_ACTIVE = "textActive";

	private const string TITLE = "title";

	private const string TEXT = "text";

	private const string ROOT_SIZE = "rootSize";

	private GameObjectBinderWrapBool m_titleActive;

	private GameObjectBinderWrapBool m_textActive;

	private LTextMeshProUGUIBinderWrap<string> m_title;

	private LTextMeshProUGUIBinderWrap<string> m_text;

	private RectTransformBinderWrapVector2 m_rootSize;

	public override void BindComponent()
	{
		base.BindComponent();
		m_titleActive = new GameObjectBinderWrapBool("titleActive", bind);
		m_textActive = new GameObjectBinderWrapBool("textActive", bind);
		m_title = new LTextMeshProUGUIBinderWrap<string>("title", bind);
		m_text = new LTextMeshProUGUIBinderWrap<string>("text", bind);
		m_rootSize = new RectTransformBinderWrapVector2("rootSize", bind);
	}

	public override void Created()
	{
	}

	public override void SetOptions(UIModuleOptions options)
	{
		base.SetOptions(options);
		CommonTipBubbleTextParams commonTipBubbleTextParams = options as CommonTipBubbleTextParams;
		if (!string.IsNullOrEmpty(commonTipBubbleTextParams.txtTitle))
		{
			m_title.Value = commonTipBubbleTextParams.txtTitle;
			m_titleActive.Value = true;
		}
		else
		{
			m_titleActive.Value = false;
		}
		if (!string.IsNullOrEmpty(commonTipBubbleTextParams.txtDesc))
		{
			m_text.Value = commonTipBubbleTextParams.txtDesc;
			m_textActive.Value = true;
		}
		else
		{
			m_textActive.Value = false;
		}
		m_rootSize.Value = new Vector2(commonTipBubbleTextParams.width, 0f);
	}
}
