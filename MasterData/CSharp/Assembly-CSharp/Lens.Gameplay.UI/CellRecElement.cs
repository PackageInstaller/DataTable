using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;

namespace Lens.Gameplay.UI;

public class CellRecElement : UIModule
{
	private LImage m_ImgElement;

	public override void Created()
	{
		InitStaticUI();
	}

	public override void OnOpen()
	{
	}

	public override void Destroy()
	{
		ClearStaticUI();
	}

	private void InitStaticUI()
	{
		m_ImgElement = bind.GetComponent<LImage>("img_icon");
		if (m_ImgElement == null)
		{
			MJLog.LogError("CellRecElement: m_ImgElement is null");
		}
	}

	private void ClearStaticUI()
	{
		m_ImgElement = null;
	}

	public void Refresh(int index)
	{
		TDElementType data = TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData(index);
		if (!(data == null) && data.skillElem.Length != 0)
		{
			m_ImgElement.LoadSprite(data.skillElem[0]);
		}
	}
}
