using System.Collections.Generic;
using Azur.Gameplay.Rogue;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageRogueInsideGetItems : UIOptions
{
	public List<int> m_idLst;

	public List<int> m_numLst;

	public ERogueItemType m_itemsType;

	public bool is_EventRunning;

	public bool is_Add;

	public int is_SelectFlag;

	public override void OnReset()
	{
		base.OnReset();
		m_idLst = new List<int>();
		m_numLst = new List<int>();
		is_EventRunning = false;
		is_Add = true;
		is_SelectFlag = 0;
	}
}
