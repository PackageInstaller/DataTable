namespace VGame.YIUI
{
	[Event(SceneType.Client)]
	public class CellBoxForceDragPosHandler : AEvent<Evt_UI_CellBoxForceDragPos>
	{
		protected override void Run(Scene scene, Evt_UI_CellBoxForceDragPos evt)
		{
			int num = 0;
			BoardViewItem boardViewItem2 = default;
			BoardEditorPanelPanel boardEditorPanelPanel = default;
			SkillBoard skillBoard = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 5:
					obj = null;
					goto IL_00c1;
				case 4:
					obj = ((BoardViewItemBase)(boardViewItem2)).u_ComBoardSkillBoard;
					goto IL_00c1;
				default:
				{
					BoardEditorPanelPanel boardEditorPanelPanel2 = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<BoardEditorPanelPanel>();
					if (boardEditorPanelPanel2 == null)
					{
						boardEditorPanelPanel = boardEditorPanelPanel2;
						num = 5;
					}
					else
					{
						boardEditorPanelPanel = boardEditorPanelPanel2;
						num = 3;
					}
					break;
				}
				case 1:
					obj = null;
					goto IL_00c1;
				case 6:
					skillBoard = (SkillBoard)obj2;
					if (!(UnityEngine.Object)(skillBoard) == (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					return;
				case 3:
				{
					BoardViewItem boardViewItem = ((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_UIBoardViewItem;
					if (boardViewItem == null)
					{
						boardViewItem2 = boardViewItem;
						num = 1;
					}
					else
					{
						boardViewItem2 = boardViewItem;
						num = 4;
					}
					break;
				}
				case 2:
					{
						((SkillBoard)(skillBoard)).SetForceSetPos(((evt.Force ? ((byte)1) : ((byte)0))) != 0, (new Vector2_Int(evt.X, evt.Y)));
						return;
					}
					IL_00c1:
					obj2 = obj;
					num = 6;
					break;
				}
			}
		}
	}
}
