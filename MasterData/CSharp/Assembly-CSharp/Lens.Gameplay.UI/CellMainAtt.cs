using Azur.Gameplay.Table;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellMainAtt : UIModule
{
	public enum mainAttElementType
	{
		main,
		sub,
		single
	}

	protected const string IMG_ELEMENT = "img_Element";

	protected const string TXT_ATT_NAME = "txt_attName";

	protected const string TXT_CURRENT_NUM = "txt_currentNum";

	protected const string ARROW_NODE = "arrowNode";

	protected const string GO_ELEMENT = "go_element";

	protected LImageBinderWrap<string> m_imgElement;

	protected LTextMeshProUGUIBinderWrap<string> m_txtAttName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCurrentNum;

	protected GameObjectBinderWrapBool m_arrowNode;

	protected GameObjectBinderWrapBool m_goElement;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgElement = new LImageBinderWrap<string>("img_Element", bind);
		m_txtAttName = new LTextMeshProUGUIBinderWrap<string>("txt_attName", bind);
		m_txtCurrentNum = new LTextMeshProUGUIBinderWrap<string>("txt_currentNum", bind);
		m_arrowNode = new GameObjectBinderWrapBool("arrowNode", bind);
		m_goElement = new GameObjectBinderWrapBool("go_element", bind);
	}

	public override void Created()
	{
	}

	public void InitCell(CellMainAttParams data)
	{
		m_txtAttName.Value = data.mainAttName;
		m_txtCurrentNum.Value = data.mainValue;
		m_goElement.Value = data.showEle;
		if (data.showEle)
		{
			TDElementType data2 = TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData(data.elementType);
			m_imgElement.Value = data2.elementIcon[2];
		}
		m_arrowNode.Value = data.isMatch;
	}
}
