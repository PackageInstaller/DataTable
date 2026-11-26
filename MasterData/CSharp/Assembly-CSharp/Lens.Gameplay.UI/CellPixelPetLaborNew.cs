using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellPixelPetLaborNew : UIModule
{
	private const string LABOR_ICON = "laborIcon";

	private const string ACTIVE_LABOR_TYPE = "activeLaborType";

	private const string LABOR_GRADE = "laborGrade";

	private const string LABOR_TYPE_ICON = "laborTypeIcon";

	private const string IMG_FRAME = "img_frame";

	private const string IMG_LIGHT = "img_light";

	private LImageBinderWrap<string> m_laborIcon;

	private GameObjectBinderWrapBool m_activeLaborType;

	private LTextMeshProUGUIBinderWrap<string> m_laborGrade;

	private LImageBinderWrap<string> m_laborTypeIcon;

	private LImageBinderWrap<string> m_imgFrame;

	private LImageBinderWrap<string> m_imgLight;

	public override void BindComponent()
	{
		base.BindComponent();
		m_laborIcon = new LImageBinderWrap<string>("laborIcon", bind);
		m_activeLaborType = new GameObjectBinderWrapBool("activeLaborType", bind);
		m_laborGrade = new LTextMeshProUGUIBinderWrap<string>("laborGrade", bind);
		m_laborTypeIcon = new LImageBinderWrap<string>("laborTypeIcon", bind);
		m_imgFrame = new LImageBinderWrap<string>("img_frame", bind);
		m_imgLight = new LImageBinderWrap<string>("img_light", bind);
	}

	public override void Created()
	{
	}
}
