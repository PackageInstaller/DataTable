namespace VGame.YIUI.BoardEditorPanel
{
	public sealed class Item_ChatererSeqCard : Item_ChatererSeqCardBase
	{
		public cfg.ip_character.IPCharacterEnum ipid;

		public ChessSaveInfo Chess;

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

		public unsafe void SetInfo(int idx, ChessSaveInfo chessInfo, TeamSaveData dataSource, TeamAttrBuildReult result)
		{
			int num = 1;
			cfg.Board.CMercenary cMercenary = default;
			int num5 = default;
			cfg.Board.CChess cChess = default;
			int num2 = default;
			int num4 = default;
			TextMeshProUGUI[] array = default;
			TextMeshProUGUI[] array2 = default;
			CCharacterAttrShowConf current = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					cMercenary = ((cfg.Board.TbMercenary)(((Tables)(CfgManager.tables)).TbMercenary)).GetOrDefault((num5));
					if (cMercenary != null)
					{
						num = 0;
						break;
					}
					goto IL_0068;
				case 4:
					num5 = ((cfg.Board.CChessInfo)(((cfg.Board.CChessLevel)(((cfg.Board.CChess)(cChess)).DefaultLevel)).BaseInfo)).CharacterID;
					num2 = 0;
					num = ((((cfg.Board.CChess)(cChess)).Type == (cfg.Board.ECellType)ExprUtility.Xor((-2097817526), (-2097817525))) ? 2 : 5);
					break;
				case 0:
					num2 = ((cfg.Board.CMercenary)(cMercenary)).VTypeID;
					goto IL_0068;
				default:
					cChess = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((chessInfo.id));
					if (cChess != null)
					{
						num = 4;
						break;
					}
					switch (0)
					{
					}
					Log.Error((string)(ZString.Format((string)("缺少棋子配置{0}"), (chessInfo.id))));
					return;
				case 6:
				{
					Chess = chessInfo;
					CCharacter cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((num2));
					ipid = ((CCharacter)(cCharacter)).IpId;
					cfg.ip_character.CIPCharacter cIPCharacter = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).Get((cfg.ip_character.IPCharacterEnum)((int)((CCharacter)(cCharacter)).IpId));
					((TMP_Text)(((Item_ChatererSeqCardBase)(this)).u_ComTxt_NumberPlateTextMeshProUGUI)).SetText((string)(ZString.Format((string)("{0:D1}"), (idx))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((TMP_Text)(((Item_ChatererSeqCardBase)(this)).u_ComTxt_NameTextMeshProUGUI)).SetText((string)(((cfg.ip_character.CIPCharacter)(cIPCharacter)).Name), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((TMP_Text)(((Item_ChatererSeqCardBase)(this)).u_ComTxt_NickTextMeshProUGUI)).SetText((string)(((CUnit)(cCharacter)).Name), (((byte)(1))) != 0);
					((Image)(((Item_ChatererSeqCardBase)(this)).u_ComImg_CharaterImage)).SetImageSpriteByIconStr((string)(((CCharacter)(cCharacter)).Icon), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0);
					num4 = 0;
					TextMeshProUGUI[] array3 = new TextMeshProUGUI[4];
					array3[0] = ((Item_ChatererSeqCardBase)(this)).u_ComTxt_Attr1TextMeshProUGUI;
					array3[ExprUtility.Xor((-2097817526), (-2097817525))] = ((Item_ChatererSeqCardBase)(this)).u_ComTxt_Attr2TextMeshProUGUI;
					array3[2] = ((Item_ChatererSeqCardBase)(this)).u_ComTxt_Attr3TextMeshProUGUI;
					array3[3] = ((Item_ChatererSeqCardBase)(this)).u_ComTxt_Attr4TextMeshProUGUI;
					array = array3;
					TextMeshProUGUI[] array4 = new TextMeshProUGUI[4];
					array4[ExprUtility.Multiply((-1691519837), (0))] = ((Item_ChatererSeqCardBase)(this)).u_ComTxt_AttrValue1TextMeshProUGUI;
					array4[ExprUtility.Xor((-2097817526), (-2097817525))] = ((Item_ChatererSeqCardBase)(this)).u_ComTxt_AttrValue2TextMeshProUGUI;
					array4[2] = ((Item_ChatererSeqCardBase)(this)).u_ComTxt_AttrValue3TextMeshProUGUI;
					array4[3] = ((Item_ChatererSeqCardBase)(this)).u_ComTxt_AttrValue4TextMeshProUGUI;
					array2 = array4;
					if (result.result.ContainsKey(num2))
					{
						num = 3;
						break;
					}
					return;
				}
				case 2:
					num2 = ((TeamSaveData)(dataSource)).GetCharacterCurVtype((cfg.ip_character.IPCharacterEnum)(num5), (dataSource.selectBoardIdx), (idx));
					goto IL_0068;
				case 3:
					{
						List<CCharacterAttrShowConf>.Enumerator enumerator = ((TbCharacterAttrShowConf)(((Tables)(CfgManager.tables)).TbCharacterAttrShowConf)).DataList.GetEnumerator();
						try
						{
							while (true)
							{
								num = 3;
								while (true)
								{
									switch (num)
									{
									case 3:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 1;
										continue;
									case 0:
										((TMP_Text)(array[num4])).SetText((string)(((CCharacterAttrShowConf)(current)).Name), (((byte)(1))) != 0);
										((TMP_Text)(array2[num4])).SetText((num3));
										num4 += 1;
										if (num4 >= 4)
										{
											return;
										}
										break;
									case 4:
										num3 = ExprUtility.Multiply((-1691519837), (0));
										if (result.result[num2].ContainsKey(((CCharacterAttrShowConf)(current)).Numeric))
										{
											num = 2;
											continue;
										}
										goto IL_0463;
									default:
										current = enumerator.Current;
										if (((CCharacterAttrShowConf)(current)).ShowType == (cfg.Board.EAttrShowType)2)
										{
											num = 4;
											continue;
										}
										break;
									case 2:
										{
											FP fP = result.result[num2][((CCharacterAttrShowConf)(current)).Numeric];
											num3 = ((FP*)((nint)(&fP)))->AsInt();
											goto IL_0463;
										}
										IL_0463:
										num = 0;
										continue;
									}
									break;
								}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_0068:
					num = 6;
					break;
				}
			}
		}
	}
}
