using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Protocal.Cs;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("pageAbbysBuffInfo")]
public class pageAbbysBuffInfo : Page
{
	private const string TXT_BUFFNAME = "txt_buffName";

	private const string TXT_BUFFCONTENT = "txt_buffContent";

	private const string BTN_CLICKCLOSE = "btn_clickClose";

	private const string IMG_BUFFICON = "img_buffIcon";

	private LTextMeshProUGUIBinderWrap<string> m_txtBuffName;

	private LTextMeshProUGUIBinderWrap<string> m_txtBuffContent;

	private LButtonBinderWrap<UnityAction> m_btnClickClose;

	private LImageBinderWrap<string> m_imgBuffIcon;

	private AbbysStore m_abbysStore;

	private pageAbbysBuffInfoOption m_options;

	protected virtual AbyssModeType modeType => AbyssModeType.AbyssModeNull;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtBuffName = new LTextMeshProUGUIBinderWrap<string>("txt_buffName", bind);
		m_txtBuffContent = new LTextMeshProUGUIBinderWrap<string>("txt_buffContent", bind);
		m_btnClickClose = new LButtonBinderWrap<UnityAction>("btn_clickClose", bind);
		m_imgBuffIcon = new LImageBinderWrap<string>("img_buffIcon", bind);
	}

	public override void Created()
	{
		m_options = options as pageAbbysBuffInfoOption;
		m_abbysStore = StoreManager.GetStore<AbbysStore>();
		m_btnClickClose.Add = OnClickClose;
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		TDAbbysBuff tDAbbysBuff = default;
		tDAbbysBuff = TDBaseTable<TDAbbysBuffTable, TDAbbysBuff, int>.GetData(m_options.buffId);
		AbyssModeType abyssModeType = ((modeType != AbyssModeType.AbyssModeNull) ? modeType : ((AbyssModeType)m_options.modeType));
		m_txtBuffName.Value = ((abyssModeType == AbyssModeType.AbyssModeRotation) ? (TDWordsTable.GetData("ui_abyss_rotation_environment_buff").words.value + "：" + tDAbbysBuff.name.value) : (TDWordsTable.GetData("ui_abyss_level_environment_buff").words.value + "：" + tDAbbysBuff.name.value));
		m_txtBuffContent.Value = tDAbbysBuff.simpleDesc2.value;
		m_imgBuffIcon.Value = tDAbbysBuff.icon[0];
	}

	private void OnClickClose()
	{
		UIManager.Close(name);
	}
}
