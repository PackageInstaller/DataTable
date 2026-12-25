using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class MusicalNoteView : UIControllerBase
{
	[SerializeField]
	private MusicalNoteMediator m_mediator;

	public void SetData(MusicalNoteMediator p1)
	{
		m_mediator = p1;
	}
}
