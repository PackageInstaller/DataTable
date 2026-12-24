namespace VGame.YIUI.GloryMemory
{
	public sealed class Group_TeamMembers : Group_TeamMembersBase
	{
		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		public void SetData(CTeamsNameConf teamNameConf)
		{
			int num = 3;
			int num2 = default;
			TextMeshProUGUI textMeshProUGUI4 = default;
			int num3 = default;
			cfg.ip_character.IPCharacterEnum[] array = default;
			Item_TeamStoryCharacter item_TeamStoryCharacter = default;
			int num4 = default;
			TextMeshProUGUI textMeshProUGUI2 = default;
			string text = default;
			TextMeshProUGUI textMeshProUGUI6 = default;
			object obj2 = default;
			TextMeshProUGUI textMeshProUGUI5 = default;
			object obj = default;
			while (true)
			{
				int num5;
				TextMeshProUGUI textMeshProUGUI3;
				string text2;
				TextMeshProUGUI textMeshProUGUI7;
				string text3;
				switch (num)
				{
				case 12:
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0453;
				case 4:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_03c1;
				case 16:
				{
					TextMeshProUGUI textMeshProUGUI8 = ((Group_TeamMembersBase)(this)).u_ComTxt_ExplainTextMeshProUGUI;
					if (((CTeamsNameConf)(teamNameConf)).Id != (cfg.TeamName.TeamID)999)
					{
						textMeshProUGUI4 = textMeshProUGUI8;
						num = 9;
					}
					else
					{
						textMeshProUGUI4 = textMeshProUGUI8;
						num = 2;
					}
					continue;
				}
				case 13:
				{
					bool flag = (byte)num3 != 0;
					((GameObject)(((UnityEngine.Component)(((Group_TeamMembersBase)(this)).u_ComTxt_ExplainTextMeshProUGUI)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					num = (flag ? 16 : 8);
					continue;
				}
				case 15:
					num2 = 0;
					goto IL_03c1;
				case 2:
					textMeshProUGUI3 = textMeshProUGUI4;
					text2 = YIUIL10N.GetText((300886));
					break;
				case 6:
					Log.LogWarning((string)("[GloryMemory][UI] 队伍成员数超出槽位数量，已截断: teamId={0}, count={1}"), ((int)((CTeamsNameConf)(teamNameConf)).Id), (array.Length));
					goto IL_0284;
				case 20:
					item_TeamStoryCharacter = ((Group_TeamMembersBase)(this)).Item_TeamStoryCharacterList[num2];
					num = ((num2 >= array.Length) ? 7 : 5);
					continue;
				case 11:
					((UIBase)(((Group_TeamMembersBase)(this)).Item_TeamStoryCharacterList[num4])).SetActive((((byte)(0))) != 0);
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_018d;
				case 9:
					textMeshProUGUI3 = textMeshProUGUI4;
					text2 = YIUIL10N.GetText((ExprUtility.Multiply((19531727), (-2103706892))), (string)(((CTeamsNameConf)(teamNameConf)).Name));
					break;
				case 17:
					if (num4 < ((Group_TeamMembersBase)(this)).Item_TeamStoryCharacterList.Count)
					{
						num = 11;
						continue;
					}
					return;
				case 0:
					num5 = (((nuint)array.LongLength > (nuint)(0)) ? 1 : 0);
					goto IL_0453;
				case 7:
					((UIBase)(item_TeamStoryCharacter)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_030d;
				case 18:
					textMeshProUGUI7 = textMeshProUGUI2;
					text3 = text;
					goto IL_0443;
				case 14:
					textMeshProUGUI7 = textMeshProUGUI2;
					text3 = "未知描述";
					goto IL_0443;
				case 1:
					((TMP_Text)(textMeshProUGUI6)).text = (string)(((string)(obj2)).ToStyle((ETextStyle)(ExprUtility.Xor((-2097817526), (-2097817525))), (((byte)(1))) != 0));
					if (array.Length > ((Group_TeamMembersBase)(this)).Item_TeamStoryCharacterList.Count)
					{
						num = 6;
						continue;
					}
					goto IL_0284;
				case 5:
					((UIBase)(item_TeamStoryCharacter)).SetActive((((byte)(1))) != 0);
					((Item_TeamStoryCharacter)(item_TeamStoryCharacter)).SetData((cfg.ip_character.IPCharacterEnum)((int)array[num2]));
					goto IL_030d;
				case 8:
					num4 = 0;
					goto IL_018d;
				case 19:
					((TMP_Text)(textMeshProUGUI5)).text = (string)(obj);
					((ETTask)(((Image)(((Group_TeamMembersBase)(this)).u_ComImg_LogoImage)).SetImageSpriteByIconStr((string)(((CTeamsNameConf)(teamNameConf)).Icon), (((byte)(1))) != 0, (((byte)(1))) != 0))).Coroutine();
					array = ((CTeamsNameConf)(teamNameConf)).TeamMember;
					num = ((array != null) ? 0 : 12);
					continue;
				case 10:
					if (num2 >= ((Group_TeamMembersBase)(this)).Item_TeamStoryCharacterList.Count)
					{
						return;
					}
					num = 20;
					continue;
				default:
					{
						text = Lang.GetText((((CTeamsNameConf)(teamNameConf)).DescriptionTextID), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						TextMeshProUGUI textMeshProUGUI = ((Group_TeamMembersBase)(this)).u_ComTxt_ContentTextMeshProUGUI;
						if (!string.IsNullOrEmpty(text))
						{
							textMeshProUGUI2 = textMeshProUGUI;
							num = 18;
						}
						else
						{
							textMeshProUGUI2 = textMeshProUGUI;
							num = 14;
						}
						continue;
					}
					IL_0284:
					num = 15;
					continue;
					IL_03c1:
					num = 10;
					continue;
					IL_0443:
					obj = text3;
					textMeshProUGUI5 = textMeshProUGUI7;
					num = 19;
					continue;
					IL_030d:
					num = 4;
					continue;
					IL_018d:
					num = 17;
					continue;
					IL_0453:
					num3 = num5;
					num = 13;
					continue;
				}
				obj2 = text2;
				textMeshProUGUI6 = textMeshProUGUI3;
				num = 1;
			}
		}
	}
}
