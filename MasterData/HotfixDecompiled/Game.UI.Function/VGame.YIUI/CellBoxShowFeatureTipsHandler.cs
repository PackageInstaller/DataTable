namespace VGame.YIUI
{
	[Event(SceneType.Client)]
	public class CellBoxShowFeatureTipsHandler : AEvent<Evt_UI_CellBoxFeatureTipsVisible>
	{
		protected override void Run(Scene scene, Evt_UI_CellBoxFeatureTipsVisible evt)
		{
			int num = 5;
			BoardEditorPanelPanel boardEditorPanelPanel2 = default;
			BoardViewItem boardViewItem2 = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 4:
				{
					BoardViewItem boardViewItem = ((BoardEditorPanelPanelBase)(boardEditorPanelPanel2)).u_UIBoardViewItem;
					if (boardViewItem == null)
					{
						boardViewItem2 = boardViewItem;
						num = 1;
					}
					else
					{
						boardViewItem2 = boardViewItem;
						num = 3;
					}
					break;
				}
				case 0:
					obj2 = null;
					goto IL_0098;
				case 1:
					obj2 = null;
					goto IL_0098;
				case 3:
					obj2 = ((BoardViewItemBase)(boardViewItem2)).u_ComBoardSkillBoard;
					goto IL_0098;
				default:
				{
					BoardEditorPanelPanel boardEditorPanelPanel = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<BoardEditorPanelPanel>();
					if (boardEditorPanelPanel == null)
					{
						boardEditorPanelPanel2 = boardEditorPanelPanel;
						num = 0;
					}
					else
					{
						boardEditorPanelPanel2 = boardEditorPanelPanel;
						num = 4;
					}
					break;
				}
				case 2:
					{
						CellBoxShowFeatureTipsHandler.Apply((SkillBoard)(obj), (string)(evt.Cells), ((evt.Show ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_0098:
					obj = obj2;
					num = 2;
					break;
				}
			}
		}

		public static void Apply(SkillBoard board, string cells, bool show)
		{
			int num2 = default;
			string[] array = default;
			string[] array2 = default;
			int result2 = default;
			int result = default;
						goto __obf_state_117_default;
			__obf_state_117_8:
				if (string.IsNullOrEmpty(cells))
				{
					return;
				}
				goto __obf_state_117_5;
			__obf_state_117_2:
				num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_007d;
			__obf_state_117_3:
				if (num2 >= array.Length)
				{
					return;
				}
				goto __obf_state_117_6;
			__obf_state_117_4:
				if (int.TryParse(array2[1].Trim(), out result2))
				{
					goto __obf_state_117_1;
				}
				goto IL_00c9;
			__obf_state_117_1:
				((SkillBoard)(board)).ForceShowTips((new Vector2_Int(result, result2)), ((show ? ((byte)1) : ((byte)0))) != 0);
				goto IL_00c9;
			__obf_state_117_0:
				if (int.TryParse(array2[0].Trim(), out result))
				{
					goto __obf_state_117_4;
				}
				goto IL_00c9;
			__obf_state_117_5:
				array = cells.Split((char)(124), (StringSplitOptions)(0));
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_007d;
			__obf_state_117_6:
				array2 = array[num2].Split((char)(44), (StringSplitOptions)ExprUtility.Multiply((-1691519837), (0)));
				if (array2.Length == 2)
				{
					goto __obf_state_117_0;
				}
				goto IL_00c9;
			__obf_state_117_default:
				{
					if (!(UnityEngine.Object)(board) == (UnityEngine.Object)(null))
					{
						goto __obf_state_117_8;
					}
					return;
				}
			IL_007d:
				goto __obf_state_117_3;
			IL_00c9:
				goto __obf_state_117_2;


		}
	}
}
