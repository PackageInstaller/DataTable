using Azur.Gameplay.Table;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class ModuleBattleBuffInfoBox : UIModule
{
	private const string TEXT_NAME = "text_name";

	private const string TEXT_DESC = "text_desc";

	private const string TEXT_TYPE_NAME = "text_typeName";

	private const string TEXT_LAYER = "text_layer";

	private const string IMAGE_ICON = "image_icon";

	private const string IMG_MASK = "img_mask";

	private const string INFO_BOX = "info_box";

	private LTextMeshProUGUIBinderWrap<string> m_textName;

	private LTextMeshProUGUIBinderWrap<string> m_textDesc;

	private LTextMeshProUGUIBinderWrap<string> m_textTypeName;

	private LTextMeshProUGUIBinderWrap<string> m_textLayer;

	private LImageBinderWrap<string> m_imageIcon;

	private GameObjectBinderWrapBool m_imgMask;

	private GameObjectBinderWrapBool m_infoBox;

	public override void BindComponent()
	{
		base.BindComponent();
		m_textName = new LTextMeshProUGUIBinderWrap<string>("text_name", bind);
		m_textDesc = new LTextMeshProUGUIBinderWrap<string>("text_desc", bind);
		m_textTypeName = new LTextMeshProUGUIBinderWrap<string>("text_typeName", bind);
		m_textLayer = new LTextMeshProUGUIBinderWrap<string>("text_layer", bind);
		m_imageIcon = new LImageBinderWrap<string>("image_icon", bind);
		m_imgMask = new GameObjectBinderWrapBool("img_mask", bind);
		m_infoBox = new GameObjectBinderWrapBool("info_box", bind);
	}

	public override void Created()
	{
	}

	public void InitModuleInfo(int buffId, int layer, int elementType)
	{
		RefreshTitle(buffId, elementType);
		RefreshContent(buffId, layer);
	}

	private void RefreshTitle(int buffId, int elementType)
	{
		TDBuffInfo data = TDBaseTable<TDBuffInfoTable, TDBuffInfo, int>.GetData(buffId);
		if (!(data == null))
		{
			m_textName.Value = data.name.value;
			m_imgMask.Value = elementType == 15;
			m_infoBox.Value = false;
			m_imageIcon.Value = data.attrIcon[0];
		}
	}

	private void RefreshContent(int buffId, int layer)
	{
		TDBuffInfo data = TDBaseTable<TDBuffInfoTable, TDBuffInfo, int>.GetData(buffId);
		if (!(data == null))
		{
			m_textDesc.Value = data.desc.value;
			int stages = data.stages;
			m_textLayer.Value = ((stages == 1) ? (TDWordsTable.GetValue("ui_hintFight_01") + layer) : "");
		}
	}
}
