using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;

namespace Lens.Gameplay.UI;

public class CellRogueInsideElementIcon : UIModule
{
	public class Const
	{
		public const string IMG_ELEMENT_ICON = "img_elementIcon";

		public const string TXT_CONTENT = "txt_conent";
	}

	private LTextMeshProUGUI txt_conent;

	private LImage img_elementIcon;

	private int m_Type;

	private int m_NowConent;

	private int m_MaxConent;

	public override void Created()
	{
		txt_conent = bind.GetComponent<LTextMeshProUGUI>("txt_conent");
		img_elementIcon = bind.GetComponent<LImage>("img_elementIcon");
	}

	public void Refresh(pageRogueInsideElement options)
	{
		if (options != null)
		{
			m_Type = options.img_Element;
			string path = TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData(options.img_Element).dungeonElementIcon[0];
			img_elementIcon.LoadSprite(path);
			m_NowConent = options.nowConent;
			m_MaxConent = options.maxConent;
			ShowSchedule();
		}
	}

	public void HintSchedule()
	{
		if (m_NowConent + 1 < m_MaxConent)
		{
			txt_conent.text = $"<color=#FF0000>{m_NowConent}</color> + 1<color=#00FF00></color>/{m_MaxConent}";
		}
		else
		{
			txt_conent.text = $"<color=#00FF00>{m_NowConent}</color> + 1<color=#00FF00></color>/{m_MaxConent}";
		}
	}

	public void ShowSchedule()
	{
		if (m_NowConent < m_MaxConent)
		{
			txt_conent.text = $"<color=#FF0000>{m_NowConent}</color>/{m_MaxConent}";
		}
		else
		{
			txt_conent.text = $"<color=#00FF00>{m_NowConent}</color>/{m_MaxConent}";
		}
	}

	public int GetByType()
	{
		return m_Type;
	}
}
