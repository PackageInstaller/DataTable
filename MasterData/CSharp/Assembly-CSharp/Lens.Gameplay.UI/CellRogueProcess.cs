using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellRogueProcess : UIModule
{
	private const string IMG = "img";

	private const string TXT_LEFT = "txtLeft";

	private const string TXT_RIGHT = "txtRight";

	public LImage m_img;

	public LTextMeshProUGUI m_txtLeft;

	public LTextMeshProUGUI m_txtRight;

	private int m_addCount;

	private int m_process;

	private int m_total;

	public override void Created()
	{
		m_img = bind.GetComponent<LImage>("img");
		m_txtLeft = bind.GetComponent<LTextMeshProUGUI>("txtLeft");
		m_txtRight = bind.GetComponent<LTextMeshProUGUI>("txtRight");
	}

	public void SetContent(string img, int process, int total)
	{
		m_process = process;
		m_total = total;
		m_img.LoadSprite(img);
		m_txtLeft.text = process.ToString();
		m_txtRight.text = total.ToString();
		m_txtLeft.color = ((process >= total) ? Color.white : Color.red);
	}

	public void AddCount(int count)
	{
		m_addCount = count;
		m_txtLeft.text = (m_process + m_addCount).ToString();
		m_txtLeft.color = ((m_process + m_addCount >= m_total) ? Color.green : Color.red);
	}
}
