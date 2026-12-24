namespace VGame.YIUI
{
	[Event(SceneType.Client)]
	public class UICultivationSelectEditingCharacterEvent : AEvent<Evt_UI_CultivationSelectEditingCharacter>
	{
		protected override void Run(Scene scene, Evt_UI_CultivationSelectEditingCharacter evt)
		{
			int num = 13;
			PanelMgr panelMgr = default;
			int num3 = default;
			bool? flag2 = default;
			CultivationMainPanel cultivationMainPanel2 = default;
			CultivationComponent cultivationComponent2 = default;
			CultivationScheduleComponent cultivationScheduleComponent = default;
			object obj = default;
			while (true)
			{
				object obj2;
				int num2;
				bool? flag;
				switch (num)
				{
				case 3:
					obj2 = null;
					goto IL_0185;
				case 12:
				{
					PanelMgr panelMgr2 = YIUIFramework.Singleton<PanelMgr>.Inst;
					if (panelMgr2 == null)
					{
						panelMgr = panelMgr2;
						num = 5;
					}
					else
					{
						panelMgr = panelMgr2;
						num = 6;
					}
					break;
				}
				case 0:
					Log.LogWarning((string)("[Cultivation][PanelStack] 忽略角色点击，剧情冻结中，CharacterPosition={0}"), (evt.CharacterPosition));
					return;
				case 5:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01d9;
				case 7:
					if (num3 != 0)
					{
						num = 0;
						break;
					}
					goto IL_00f3;
				case 10:
					num2 = (((int?)flag2 == (1)) ? 1 : 0);
					goto IL_01d9;
				case 4:
					if (!evt.ValidateInteractState)
					{
						num = 12;
						break;
					}
					goto IL_00f3;
				case 11:
					flag = ((CultivationMainPanel)(cultivationMainPanel2)).IsStoryFrozen;
					goto IL_01cb;
				case 9:
					obj2 = ((CultivationComponent)(cultivationComponent2)).ScheduleComp();
					goto IL_0185;
				case 1:
					cultivationScheduleComponent = (CultivationScheduleComponent)obj;
					if (cultivationScheduleComponent == null)
					{
						return;
					}
					num = 4;
					break;
				case 6:
				{
					CultivationMainPanel cultivationMainPanel = ((PanelMgr)(panelMgr)).GetPanel<CultivationMainPanel>();
					if (cultivationMainPanel == null)
					{
						cultivationMainPanel2 = cultivationMainPanel;
						num = 2;
					}
					else
					{
						cultivationMainPanel2 = cultivationMainPanel;
						num = 11;
					}
					break;
				}
				case 2:
					flag = null;
					goto IL_01cb;
				default:
				{
					CultivationComponent cultivationComponent = ((Entity)(scene)).CultivationComp();
					if (cultivationComponent == null)
					{
						cultivationComponent2 = cultivationComponent;
						num = 3;
					}
					else
					{
						cultivationComponent2 = cultivationComponent;
						num = 9;
					}
					break;
				}
				case 8:
					{
						((CultivationScheduleComponent)(cultivationScheduleComponent)).SetEditingCharacterPosition((evt.CharacterPosition), (((byte)(1))) != 0, ((evt.ValidateInteractState ? ((byte)1) : ((byte)0))) != 0, (1));
						return;
					}
					IL_00f3:
					num = 8;
					break;
					IL_01d9:
					num3 = num2;
					num = 7;
					break;
					IL_01cb:
					flag2 = flag;
					num = 10;
					break;
					IL_0185:
					obj = obj2;
					num = 1;
					break;
				}
			}
		}
	}
}
