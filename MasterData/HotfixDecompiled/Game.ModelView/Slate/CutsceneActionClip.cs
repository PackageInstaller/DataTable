namespace Slate
{
	public class CutsceneActionClip : DirectorActionClip
	{
		protected override void OnRootEnabled()
		{
			int num = 8;
			CutsceneTrack cutsceneTrack = default;
			int num2 = default;
			List<CutsceneGroup> groups = default;
			int num3 = default;
			CutsceneGroup cutsceneGroup = default;
			object obj2 = default;
			Cutscene cutscene = default;
			List<CutsceneTrack> list = default;
			object obj4 = default;
			object obj5 = default;
			while (true)
			{
				object obj;
				object obj3;
				switch (num)
				{
				case 9:
					UnityEngine.Debug.Log(("TrackName=" + ((CutsceneTrack)(cutsceneTrack)).name));
					if (((CutsceneTrack)(cutsceneTrack)).clips.Count == ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 12;
						break;
					}
					goto IL_0240;
				case 11:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00e4;
				case 7:
				{
					CutsceneGroup cutsceneGroup2 = groups[num3];
					if ((object)cutsceneGroup2 == null)
					{
						cutsceneGroup = cutsceneGroup2;
						obj2 = "Cutscene Group: ";
						num = 2;
					}
					else
					{
						cutsceneGroup = cutsceneGroup2;
						obj2 = "Cutscene Group: ";
						num = 4;
					}
					break;
				}
				case 3:
					groups = cutscene.groups;
					num3 = 0;
					goto IL_0228;
				case 2:
					obj = obj2;
					obj3 = null;
					goto IL_02a6;
				case 10:
					cutsceneTrack = list[num2];
					if (((CutsceneTrack)(cutsceneTrack)).name.Contains("CharacterSubScene Track 0"))
					{
						num = 9;
						break;
					}
					goto IL_0240;
				case 5:
					if (num2 < list.Count)
					{
						num = 10;
						break;
					}
					return;
				default:
					((Slate.ActionClip)(this)).OnRootEnabled();
					cutscene = ((Slate.ActionClip)(this)).root as Cutscene;
					if ((UnityEngine.Object)(cutscene) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					return;
				case 1:
					UnityEngine.Debug.Log(((string)obj4 + (string)obj5));
					num3 += 1;
					goto IL_0228;
				case 0:
					num = ((num3 < groups.Count) ? 7 : 6);
					break;
				case 6:
					((Transform)(((UnityEngine.Component)(cutscene)).transform)).Find((string)("Cutscene_6000_QiHai_10100"));
					list = ((CutsceneGroup)(((Cutscene)(cutscene)).directorGroup)).tracks;
					num2 = 0;
					goto IL_00e4;
				case 4:
					obj = obj2;
					obj3 = cutsceneGroup.ToString();
					goto IL_02a6;
				case 12:
					{
						(UnityEngine.Object)(((CutsceneTrack)(cutsceneTrack)).clips[0] as SubCutscene) != (UnityEngine.Object)(null);
						goto IL_0240;
					}
					IL_0240:
					num = 11;
					break;
					IL_00e4:
					num = 5;
					break;
					IL_02a6:
					obj5 = obj3;
					obj4 = obj;
					num = 1;
					break;
					IL_0228:
					num = 0;
					break;
				}
			}
		}
	}
}
