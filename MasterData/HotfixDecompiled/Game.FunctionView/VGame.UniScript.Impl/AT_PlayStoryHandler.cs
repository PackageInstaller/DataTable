namespace VGame.UniScript.Impl
{
	public class AT_PlayStoryHandler : ASimpleTaskHandler<AT_PlayStory>
	{
		protected unsafe override void OnExecute(AT_PlayStory task)
		{
			int num = 11;
			int num6 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num2 = default;
			int num11 = default;
			int num12 = default;
			int num7 = default;
			int num9 = default;
			StoryComponent storyComponent = default;
			int num10 = default;
			object obj2 = default;
			int num4 = default;
			BattleWorldTeam battleWorldTeam = default;
			Scene scene2 = default;
			Scene scene3 = default;
			object obj3 = default;
			int num13 = default;
			object obj4 = default;
			int configId = default;
			CUnit cUnit = default;
			int storyId = default;
			while (true)
			{
				int num5;
				object obj;
				int num3;
				string text;
				switch (num)
				{
				case 10:
					num6 = ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamOfUnit((num2));
					if (num6 != 0)
					{
						num = 14;
						break;
					}
					num5 = -1;
					goto IL_0348;
				case 2:
					num11 = num12;
					if (num11 >= 0)
					{
						num = 13;
						break;
					}
					goto IL_031b;
				case 12:
					num7 = ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitIndexOf((num9));
					if (num7 >= 0)
					{
						num = 3;
						break;
					}
					goto IL_01fd;
				case 9:
					((StoryComponent)(storyComponent)).CharacterSlots.Clear();
					goto IL_0279;
				case 16:
					num10 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_02d4;
				case 8:
					obj = obj2;
					num3 = num4;
					text = "";
					goto IL_0376;
				case 13:
					battleWorldTeam = ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((num11));
					num10 = 0;
					goto IL_02d4;
				case 7:
					scene2 = ((Entity)(scene3)).ClientScene();
					storyComponent = ((Entity)(scene3)).GetComponent<StoryComponent>();
					if (storyComponent != null)
					{
						num = 9;
						break;
					}
					goto IL_0279;
				case 5:
					Log.Info((string)(ZString.Format((string)(obj3), (num13), (string)(obj4))));
					if (storyComponent != null)
					{
						num = 0;
						break;
					}
					goto IL_01fd;
				case 17:
					if (num10 < battleWorldTeam.MemberCount)
					{
						num = 18;
						break;
					}
					goto IL_031b;
				case 18:
					num9 = ((BattleWorldSnapshot)(battleWorldSnapshot)).MemberAt(in *(BattleWorldTeam*)((UIntPtr)(&battleWorldTeam)), (num10));
					if (num9 != 0)
					{
						num = 12;
						break;
					}
					goto IL_01fd;
				case 3:
				{
					configId = result = ref ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitAt((num7)).ConfigId;
					cUnit = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetOrDefault((configId));
					int num8 = configId;
					if (cUnit == null)
					{
						num4 = num8;
						obj2 = "Add team member to character slots: {0} {1}";
						num = 8;
					}
					else
					{
						num4 = num8;
						obj2 = "Add team member to character slots: {0} {1}";
						num = 6;
					}
					break;
				}
				case 0:
					((StoryComponent)(storyComponent)).CharacterSlots.Add(new CharacterTeamSlot(configId));
					goto IL_01fd;
				case 4:
				{
					Scene scene4 = scene3;
					TraceRt.ViewEnter((50668574));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene4));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot != null)
					{
						num = 10;
						break;
					}
					goto IL_031b;
				}
				case 14:
					num5 = ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamIndexOf((num6));
					goto IL_0348;
				case 15:
					storyId = task.StoryId;
					scene3 = BattleViewActor.Scene;
					if (scene3 != null)
					{
						num = 7;
						break;
					}
					return;
				case 6:
					obj = obj2;
					num3 = num4;
					text = ((CUnit)(cUnit)).Name;
					goto IL_0376;
				default:
					num2 = BattleViewActor.UnitIdOf((IUniAgent)(((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(task)).agent));
					if (num2 != 0)
					{
						num = 15;
						break;
					}
					return;
				case 1:
					{
						ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
						Scene scene = scene2;
						Evt_PlayStoryFromTimeline evt_PlayStoryFromTimeline = new Evt_PlayStoryFromTimeline
						{
							StoryId = storyId,
							EvtScene = scene3
						};
						TraceRt.ViewEnter((310116391));
						((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_PlayStoryFromTimeline));
						TraceRt.ViewExit();
						return;
					}
					IL_02d4:
					num = 17;
					break;
					IL_0279:
					num = 4;
					break;
					IL_01fd:
					num = 16;
					break;
					IL_0348:
					num12 = num5;
					num = 2;
					break;
					IL_031b:
					num = 1;
					break;
					IL_0376:
					obj4 = text;
					num13 = num3;
					obj3 = obj;
					num = 5;
					break;
				}
			}
		}
	}
}
