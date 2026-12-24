namespace VGame.YIUI
{
	[Event(SceneType.Client)]
	public class CellBoxCharacterCardDragHandler : AEvent<Evt_UI_CellBoxCharacterCardDrag>
	{
		protected override void Run(Scene scene, Evt_UI_CellBoxCharacterCardDrag evt)
		{
			int num = 1;
			BoardEditorPanelPanel boardEditorPanelPanel = default;
			SkillBoard skillBoard = default;
			object obj = default;
			BoardViewItem boardViewItem2 = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				default:
				{
					BoardEditorPanelPanel boardEditorPanelPanel2 = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<BoardEditorPanelPanel>();
					if (boardEditorPanelPanel2 == null)
					{
						boardEditorPanelPanel = boardEditorPanelPanel2;
						num = 2;
					}
					else
					{
						boardEditorPanelPanel = boardEditorPanelPanel2;
						num = 5;
					}
					break;
				}
				case 0:
					skillBoard = (SkillBoard)obj;
					if ((UnityEngine.Object)(skillBoard) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 4;
					break;
				case 6:
					obj2 = null;
					goto IL_00c1;
				case 2:
					obj2 = null;
					goto IL_00c1;
				case 3:
					obj2 = ((BoardViewItemBase)(boardViewItem2)).u_ComBoardSkillBoard;
					goto IL_00c1;
				case 5:
				{
					BoardViewItem boardViewItem = ((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_UIBoardViewItem;
					if (boardViewItem == null)
					{
						boardViewItem2 = boardViewItem;
						num = 6;
					}
					else
					{
						boardViewItem2 = boardViewItem;
						num = 3;
					}
					break;
				}
				case 4:
					{
						skillBoard.allowCharacterCardDrag = evt.CanDrag;
						return;
					}
					IL_00c1:
					obj = obj2;
					num = 0;
					break;
				}
			}
		}
	}
}
