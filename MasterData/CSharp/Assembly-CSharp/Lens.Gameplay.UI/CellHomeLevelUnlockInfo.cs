using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;

namespace Lens.Gameplay.UI;

public class CellHomeLevelUnlockInfo : UIModule
{
	protected const string IMG_ICON = "img_icon";

	protected const string TXT_TITLE = "txt_title";

	protected const string TXT_INFO_L = "txt_info_l";

	protected const string TXT_INFO_R = "txt_info_r";

	protected const string TXT_SINGLE_TITLE = "txt_singleTitle";

	protected const string TXT_SINGLE_INFO = "txt_singleInfo";

	protected const string IMG_SINGLE_ICON = "img_singleIcon";

	protected const string GO_SPACIAL = "goSpacial";

	protected const string GO_NORMAL = "goNormal";

	protected const string GO_NORMAL_ARROW = "goNormalArrow";

	protected const string GO_NORMAL_LEFT_TXT = "goNormalLeftTxt";

	protected const string GO_SPECIAL_ARROW = "goSpecialArrow";

	protected const string TXT_SPECIAL_L = "txt_special_l";

	protected const string TXT_SPECIAL_R = "txt_special_r";

	protected const string GO_SPECIAL_LEFT_TXT = "goSpecialLeftTxt";

	protected const string GO_SPECIAL_RIGHT_TXT = "goSpecialRightTxt";

	protected const string GO_SPECIAL_SINGLE_TXT = "goSpecialSingleTxt";

	protected const string GO_EMPTY = "go_Empty";

	protected LImageBinderWrap<string> m_imgIcon;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	protected LTextMeshProUGUIBinderWrap<string> m_txtInfoL;

	protected LTextMeshProUGUIBinderWrap<string> m_txtInfoR;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSingleTitle;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSingleInfo;

	protected LImageBinderWrap<string> m_imgSingleIcon;

	protected GameObjectBinderWrapBool m_goSpacial;

	protected GameObjectBinderWrapBool m_goNormal;

	protected GameObjectBinderWrapBool m_goNormalArrow;

	protected GameObjectBinderWrapBool m_goNormalLeftTxt;

	protected GameObjectBinderWrapBool m_goSpecialArrow;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSpecialL;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSpecialR;

	protected GameObjectBinderWrapBool m_goSpecialLeftTxt;

	protected GameObjectBinderWrapBool m_goSpecialRightTxt;

	protected GameObjectBinderWrapBool m_goSpecialSingleTxt;

	protected GameObjectBinderWrapBool m_goEmpty;

	protected const string ST_CTRL = "st_ctrl";

	protected const string ANIMATION = "animation";

	protected LStatusCtrl m_stCtrl;

	protected LAnimation m_animation;

	private const int st_special_single = 0;

	private const int st_special_compare = 3;

	private const int st_single = 1;

	private const int st_compare = 2;

	public override void BindComponent()
	{
		base.BindComponent();
		m_stCtrl = bind.GetComponent<LStatusCtrl>("st_ctrl");
		m_animation = bind.GetComponent<LAnimation>("animation");
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_title", bind);
		m_txtInfoL = new LTextMeshProUGUIBinderWrap<string>("txt_info_l", bind);
		m_txtInfoR = new LTextMeshProUGUIBinderWrap<string>("txt_info_r", bind);
		m_txtSingleTitle = new LTextMeshProUGUIBinderWrap<string>("txt_singleTitle", bind);
		m_txtSingleInfo = new LTextMeshProUGUIBinderWrap<string>("txt_singleInfo", bind);
		m_imgSingleIcon = new LImageBinderWrap<string>("img_singleIcon", bind);
		m_goSpacial = new GameObjectBinderWrapBool("goSpacial", bind);
		m_goNormal = new GameObjectBinderWrapBool("goNormal", bind);
		m_goNormalArrow = new GameObjectBinderWrapBool("goNormalArrow", bind);
		m_goNormalLeftTxt = new GameObjectBinderWrapBool("goNormalLeftTxt", bind);
		m_goSpecialArrow = new GameObjectBinderWrapBool("goSpecialArrow", bind);
		m_txtSpecialL = new LTextMeshProUGUIBinderWrap<string>("txt_special_l", bind);
		m_txtSpecialR = new LTextMeshProUGUIBinderWrap<string>("txt_special_r", bind);
		m_goSpecialLeftTxt = new GameObjectBinderWrapBool("goSpecialLeftTxt", bind);
		m_goSpecialRightTxt = new GameObjectBinderWrapBool("goSpecialRightTxt", bind);
		m_goSpecialSingleTxt = new GameObjectBinderWrapBool("goSpecialSingleTxt", bind);
		m_goEmpty = new GameObjectBinderWrapBool("go_Empty", bind);
	}

	public override void Created()
	{
		m_stCtrl.Bind(bind);
	}

	public void SetData(HomeLevelComparedData data, bool isAnim = false)
	{
		if (isAnim)
		{
			m_animation.playAnimation = "anim_home_level_levelup_info_show";
		}
		else
		{
			m_animation.playAnimation = "anim_home_level_levelup_info_init";
		}
		if (data == null)
		{
			m_goEmpty.Value = true;
			m_goNormal.Value = false;
			m_goSpacial.Value = false;
			return;
		}
		m_goEmpty.Value = false;
		_ = data.PropertyType;
		string icon = data.Property.Icon;
		if (!string.IsNullOrEmpty(icon))
		{
			m_imgIcon.Value = icon;
			m_imgSingleIcon.Value = icon;
		}
		if (data.IsSpacial)
		{
			string wordsKey = data.Property.WordsKey;
			m_txtSingleTitle.Value = (string.IsNullOrEmpty(data.title) ? TDWordsTable.Get(wordsKey) : data.title);
			if (data.OldValue == null)
			{
				m_stCtrl.ChangeStatus(0);
				m_txtSingleInfo.Value = data.LatestValue.ToString();
			}
			else
			{
				m_stCtrl.ChangeStatus(3);
				m_txtSpecialL.Value = data.OldValue.ToString();
				m_txtSpecialR.Value = data.LatestValue.ToString();
			}
		}
		else
		{
			string wordsKey2 = data.Property.WordsKey;
			m_txtTitle.Value = (string.IsNullOrEmpty(data.title) ? TDWordsTable.Get(wordsKey2) : data.title);
			if (data.OldValue == null)
			{
				m_stCtrl.ChangeStatus(1);
			}
			else
			{
				m_stCtrl.ChangeStatus(2);
				m_txtInfoL.Value = data.OldValue.ToString();
			}
			m_txtInfoR.Value = data.LatestValue.ToString();
		}
	}
}
