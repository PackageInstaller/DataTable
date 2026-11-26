using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Protocal.Cs;

namespace Lens.Gameplay.UI.Module;

public class CellMapAbbysBuffInfo : UIModule
{
	private const string TEXT_TITLE = "text_title";

	private const string TEXT_BUFFNAME = "text_buffName";

	private const string TEXT_BUFFDES = "text_buffDes";

	private const string IMG_BUFFICON = "img_buffIcon";

	private const string GO_TITLE = "go_title";

	private LTextMeshProUGUIBinderWrap<string> m_textTitle;

	private LTextMeshProUGUIBinderWrap<string> m_textBuffName;

	private LTextMeshProUGUIBinderWrap<string> m_textBuffDes;

	private LImageBinderWrap<string> m_imgBuffIcon;

	private GameObjectBinderWrapBool m_goTitle;

	public override void BindComponent()
	{
		base.BindComponent();
		m_textTitle = new LTextMeshProUGUIBinderWrap<string>("text_title", bind);
		m_textBuffName = new LTextMeshProUGUIBinderWrap<string>("text_buffName", bind);
		m_textBuffDes = new LTextMeshProUGUIBinderWrap<string>("text_buffDes", bind);
		m_imgBuffIcon = new LImageBinderWrap<string>("img_buffIcon", bind);
		m_goTitle = new GameObjectBinderWrapBool("go_title", bind);
	}

	public override void Created()
	{
	}

	public void RefreshBuff(bool isShow, TDAbbysBuff abbysBuffData, string simpleDesc, AbyssModeType modeType)
	{
		if (abbysBuffData == null || abbysBuffData.id == 0)
		{
			m_goTitle.Value = false;
			return;
		}
		m_textTitle.Value = ((modeType == AbyssModeType.AbyssModeRotation) ? TDWordsTable.GetData("ui_abyss_rotation_environment_buff").words.value : TDWordsTable.GetData("ui_abyss_level_environment_buff").words.value);
		m_textBuffName.Value = abbysBuffData.name.value;
		m_textBuffDes.Value = simpleDesc;
		m_imgBuffIcon.Value = abbysBuffData.icon[0];
		m_goTitle.Value = isShow;
	}
}
