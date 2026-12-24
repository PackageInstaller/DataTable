namespace Slate.ActionClips
{
	[Name("面部细节配置")]
	[Attachable(new System.Type[] { typeof(CFaceExpressionTransTrack) })]
	[Category("C类编辑器")]
	public class CFaceExpressionTransClip : BaseDialogueActorActionClip<CFaceExpressionTransClipParams>
	{
		private GameObject _performer;

		private ExpressionController _expressionController;

		private ActiveExpression _activeExpression;

		private CharacterPerformGraph _characterGraph;

		[SerializeField]
		[HideInInspector]
		private float _length = 1908845755;

		private const float NoEyeSpeedOverride = -1f;

		private float _appliedEyeSpeed = 943836882;

		public override float length
		{
			get
			{
				return _length;
			}
			set
			{
				_length = value;
			}
		}

		public override string info
		{
			get
			{
				int num = 0;
				CEditorFaceExpression cEditorFaceExpression = default;
				TbCEditorFaceExpression tbCEditorFaceExpression = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						cEditorFaceExpression = ((TbCEditorFaceExpression)(tbCEditorFaceExpression)).GetOrDefault((((BaseDialogueActorActionClip<CFaceExpressionTransClipParams>)(this)).GetCfg().expressionID));
						if (cEditorFaceExpression != null)
						{
							num = 1;
							continue;
						}
						break;
					default:
						tbCEditorFaceExpression = ((Tables)(CfgManager.tables)).TbCEditorFaceExpression;
						if (tbCEditorFaceExpression != null)
						{
							num = 2;
							continue;
						}
						break;
					case 1:
						return ((CEditorFaceExpression)(cEditorFaceExpression)).Detail;
					}
					break;
				}
				return "面部细节片段";
			}
		}

		private static string BuildCharacterTextureName(string prefabPath, int characterId)
		{
			int num = 5;
			string fileNameWithoutExtension = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					fileNameWithoutExtension = System.IO.Path.GetFileNameWithoutExtension(prefabPath);
					if (characterId > 0)
					{
						num = 1;
						continue;
					}
					return fileNameWithoutExtension;
				case 1:
					num2 = fileNameWithoutExtension.LastIndexOf((char)(95));
					if (num2 > 0)
					{
						num = 0;
						continue;
					}
					break;
				default:
					if (!string.IsNullOrEmpty(prefabPath))
					{
						num = 2;
						continue;
					}
					return null;
				case 4:
				{
					if (long.TryParse(fileNameWithoutExtension.Substring(num2 + (1)), out var _))
					{
						num = 3;
						continue;
					}
					break;
				}
				case 0:
					if (num2 < fileNameWithoutExtension.Length - ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 4;
						continue;
					}
					break;
				case 3:
					return fileNameWithoutExtension.Substring(0, num2 + (1)) + characterId;
				}
				break;
			}
			return fileNameWithoutExtension;
		}

		private int ResolveDisplayCharacterId()
		{
			int num = 13;
			Transform transform = default;
			DialogueActorGroup dialogueActorGroup = default;
			List<CharacterTeamSlot> list = default;
			object obj2 = default;
			int num3 = default;
			object obj4 = default;
			ET.Scene scene = default;
			CharacterTeamSlot characterTeamSlot2 = default;
			StoryComponent storyComponent = default;
			int num4 = default;
			while (true)
			{
				object obj3;
				object obj;
				int num2;
				switch (num)
				{
				case 11:
					obj3 = ((UnityEngine.Component)(transform)).GetComponent<DialogueActorGroup>();
					goto IL_0277;
				case 16:
					if (dialogueActorGroup.SlotID > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 4;
						break;
					}
					goto IL_021a;
				case 18:
					list = (List<CharacterTeamSlot>)obj2;
					if (list != null)
					{
						num = 8;
						break;
					}
					goto IL_021a;
				case 9:
					num3 = dialogueActorGroup.CharacterID;
					if (num3 <= 0)
					{
						num = 19;
						break;
					}
					goto IL_021a;
				case 10:
					dialogueActorGroup = (DialogueActorGroup)obj4;
					num = ((!(UnityEngine.Object)(dialogueActorGroup) == (UnityEngine.Object)(null)) ? 9 : 5);
					break;
				case 7:
					obj3 = null;
					goto IL_0277;
				case 8:
					if (dialogueActorGroup.SlotID <= list.Count)
					{
						num = 3;
						break;
					}
					goto IL_021a;
				case 2:
					obj = null;
					goto IL_02b8;
				case 19:
					if (Application.isPlaying)
					{
						num = 16;
						break;
					}
					goto IL_021a;
				case 5:
					return ExprUtility.Multiply((-1691519837), (0));
				case 20:
					if (num3 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 0;
						break;
					}
					return num3;
				case 4:
				{
					ET.Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 14;
					}
					else
					{
						scene = clientScene;
						num = 12;
					}
					break;
				}
				default:
				{
					Transform transform2 = ((Transform)(((UnityEngine.Component)(this)).transform)).parent;
					if ((object)transform2 == null)
					{
						transform = transform2;
						num = 7;
					}
					else
					{
						transform = transform2;
						num = 11;
					}
					break;
				}
				case 1:
					num2 = ((CharacterTeamSlot)(characterTeamSlot2)).GetCurrentCharacterID();
					goto IL_02df;
				case 12:
				{
					StoryComponent storyComponent2 = ((Entity)(scene)).GetComponent<StoryComponent>();
					if (storyComponent2 == null)
					{
						storyComponent = storyComponent2;
						num = 2;
					}
					else
					{
						storyComponent = storyComponent2;
						num = 6;
					}
					break;
				}
				case 14:
					obj = null;
					goto IL_02b8;
				case 17:
					num3 = num4;
					goto IL_021a;
				case 3:
				{
					CharacterTeamSlot characterTeamSlot = list[dialogueActorGroup.SlotID - (1)];
					if (characterTeamSlot == null)
					{
						characterTeamSlot2 = characterTeamSlot;
						num = 15;
					}
					else
					{
						characterTeamSlot2 = characterTeamSlot;
						num = 1;
					}
					break;
				}
				case 15:
					num2 = 0;
					goto IL_02df;
				case 6:
					obj = ((StoryComponent)(storyComponent)).PreloadCharacterSlots;
					goto IL_02b8;
				case 0:
					{
						return 0;
					}
					IL_02b8:
					obj2 = obj;
					num = 18;
					break;
					IL_02df:
					num4 = num2;
					num = 17;
					break;
					IL_0277:
					obj4 = obj3;
					num = 10;
					break;
					IL_021a:
					num = 20;
					break;
				}
			}
		}

		protected override void OnEnter()
		{
			int num = 0;
			CUnit cUnit = default;
			object obj2 = default;
			ExpressionController expressionController2 = default;
			CFaceExpressionTransClip cFaceExpressionTransClip2 = default;
			int num2 = default;
			object obj6 = default;
			CFaceExpressionTransClip cFaceExpressionTransClip3 = default;
			ExpressionController expressionController3 = default;
			object obj5 = default;
			object obj4 = default;
			while (true)
			{
				object obj7;
				CFaceExpressionTransClip cFaceExpressionTransClip;
				ExpressionController expressionController;
				object obj;
				object obj3;
				switch (num)
				{
				case 8:
				{
					string text = ((CFaceExpressionTransClipParams)(((BaseDialogueActorActionClip<CFaceExpressionTransClipParams>)(this)).GetCfg())).GetExpressionName();
					ExpressionController expressionController4 = _expressionController;
					if (cUnit == null)
					{
						obj2 = text;
						expressionController2 = expressionController4;
						cFaceExpressionTransClip2 = this;
						num = 12;
					}
					else
					{
						obj2 = text;
						expressionController2 = expressionController4;
						cFaceExpressionTransClip2 = this;
						num = 4;
					}
					break;
				}
				case 7:
					obj7 = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetOrDefault((num2));
					goto IL_0275;
				default:
					_performer = ((Slate.ActionClip)(this)).GetActor();
					if ((UnityEngine.Object)(_performer) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 9;
					break;
				case 4:
					cFaceExpressionTransClip = cFaceExpressionTransClip2;
					expressionController = expressionController2;
					obj = obj2;
					obj3 = ((CUnit)(cUnit)).Prefab;
					goto IL_02a4;
				case 12:
					cFaceExpressionTransClip = cFaceExpressionTransClip2;
					expressionController = expressionController2;
					obj = obj2;
					obj3 = null;
					goto IL_02a4;
				case 11:
					_characterGraph = ((GameObject)(_performer)).GetComponent<CharacterPerformGraph>();
					goto IL_0097;
				case 2:
					if ((UnityEngine.Object)(_characterGraph) == (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					goto IL_0097;
				case 9:
					num2 = ((CFaceExpressionTransClip)(this)).ResolveDisplayCharacterId();
					if (num2 <= 0)
					{
						obj7 = null;
						goto IL_0275;
					}
					num = 7;
					break;
				case 6:
					cUnit = (CUnit)obj6;
					_expressionController = ((GameObject)(_performer)).GetComponentInChildren<ExpressionController>();
					if ((UnityEngine.Object)(_expressionController) != (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					goto IL_0113;
				case 5:
					cFaceExpressionTransClip3._activeExpression = ((ExpressionController)(expressionController3)).PlayExpression((string)(obj5), (string)(CFaceExpressionTransClip.BuildCharacterTextureName((string)(obj4), (num2))));
					_appliedEyeSpeed = 943836882;
					((CFaceExpressionTransClip)(this)).SyncEyeSpeed((CFaceExpressionTransClipParams)(((BaseDialogueActorActionClip<CFaceExpressionTransClipParams>)(this)).GetCfg()));
					goto IL_0113;
				case 1:
					((CharacterPerformGraph)(_characterGraph)).UpdateAfterAnim -= (Action)(new Action(_activeExpression.UpdateWeight));
					((CharacterPerformGraph)(_characterGraph)).UpdateAfterAnim += (Action)(new Action(_activeExpression.UpdateWeight));
					return;
				case 10:
					if (_activeExpression != null)
					{
						num = 1;
						break;
					}
					return;
				case 3:
					{
						if ((UnityEngine.Object)(_characterGraph) != (UnityEngine.Object)(null))
						{
							num = 10;
							break;
						}
						return;
					}
					IL_02a4:
					obj4 = obj3;
					obj5 = obj;
					expressionController3 = expressionController;
					cFaceExpressionTransClip3 = cFaceExpressionTransClip;
					num = 5;
					break;
					IL_0113:
					num = 2;
					break;
					IL_0275:
					obj6 = obj7;
					num = 6;
					break;
					IL_0097:
					num = 3;
					break;
				}
			}
		}

		private void SyncEyeSpeed(CFaceExpressionTransClipParams cfg)
		{
			int num = 3;
			float num3 = default;
			float num5 = default;
			ActiveExpression activeExpression3 = default;
			ActiveExpression activeExpression = default;
			float? num2 = default;
			while (true)
			{
				float num6;
				ActiveExpression activeExpression2;
				float? num4;
				switch (num)
				{
				case 0:
					num6 = Mathf.Max((1913848805), (cfg.eyeSpeed));
					goto IL_00c8;
				default:
					if (_activeExpression != null && cfg != null)
					{
						num = 7;
						break;
					}
					return;
				case 5:
					num3 = num5;
					if (!Mathf.Approximately((num3), (_appliedEyeSpeed)))
					{
						num = 2;
						break;
					}
					return;
				case 7:
					if (cfg.overrideEyeSpeed)
					{
						num = 0;
						break;
					}
					num6 = 943836882;
					goto IL_00c8;
				case 4:
					activeExpression2 = activeExpression3;
					num4 = null;
					goto IL_00ee;
				case 2:
				{
					ActiveExpression activeExpression4 = _activeExpression;
					if (!(num3 >= 1913848805))
					{
						activeExpression3 = activeExpression4;
						num = 4;
					}
					else
					{
						activeExpression3 = activeExpression4;
						num = 6;
					}
					break;
				}
				case 6:
					activeExpression2 = activeExpression3;
					num4 = num3;
					goto IL_00ee;
				case 1:
					{
						((ActiveExpression)(activeExpression)).SetEyeExpressionSpeed((num2));
						_appliedEyeSpeed = num3;
						return;
					}
					IL_00c8:
					num5 = num6;
					num = 5;
					break;
					IL_00ee:
					num2 = num4;
					activeExpression = activeExpression2;
					num = 1;
					break;
				}
			}
		}

		protected override void OnUpdate(float time, float previousTime)
		{
			CFaceExpressionTransClipParams cFaceExpressionTransClipParams = default;
			float num2 = default;
			float fadeInTime = default;
			float fadeOutTime = default;
						goto __obf_state_637_default;
			__obf_state_637_0:
				cFaceExpressionTransClipParams = ((BaseDialogueActorActionClip<CFaceExpressionTransClipParams>)(this)).GetCfg();
				num2 = 1908845755;
				fadeInTime = cFaceExpressionTransClipParams.fadeInTime;
				fadeOutTime = cFaceExpressionTransClipParams.fadeOutTime;
				if (fadeInTime > 1913848805)
				{
					goto __obf_state_637_2;
				}
				goto IL_0070;
			__obf_state_637_5:
				((ActiveExpression)(_activeExpression)).SetWeight((num2));
				((CFaceExpressionTransClip)(this)).SyncEyeSpeed((CFaceExpressionTransClipParams)(cFaceExpressionTransClipParams));
				return;
			__obf_state_637_2:
				num2 *= Mathf.Clamp01((ExprUtility.Divide((time), (fadeInTime))));
				goto IL_0070;
			__obf_state_637_default:
				if (_activeExpression != null)
				{
					goto __obf_state_637_0;
				}
				return;
			__obf_state_637_4:
				if (fadeOutTime > 1913848805)
				{
					goto __obf_state_637_1;
				}
				goto IL_002b;
			__obf_state_637_1:
				{
					num2 *= Mathf.Clamp01((ExprUtility.Divide((((Slate.ActionClip)(this)).length - time), (fadeOutTime))));
					goto IL_002b;
				}
			IL_002b:
				goto __obf_state_637_5;
			IL_0070:
				goto __obf_state_637_4;


		}

		protected override void OnExit()
		{
			((CFaceExpressionTransClip)(this)).CleanUpExpression();
		}

		protected override void OnReverseEnter()
		{
			((Slate.ActionClip)(this)).OnEnter();
		}

		protected override void OnReverse()
		{
			((Slate.ActionClip)(this)).OnExit();
		}

		protected override void OnRootDestroyed()
		{
			((CFaceExpressionTransClip)(this)).CleanUpExpression();
			((Slate.ActionClip)(this)).OnRootDestroyed();
		}

		private void CleanUpExpression()
		{
			int num = 7;
			while (true)
			{
				switch (num)
				{
				case 4:
					_activeExpression = null;
					goto IL_0100;
				case 8:
					((ActiveExpression)(_activeExpression)).CleanUp();
					goto IL_0073;
				case 2:
					num = ((UnityEngine.Object)(_expressionController) != (UnityEngine.Object)(null) ? 3 : 8);
					break;
				case 6:
					if (_activeExpression != null)
					{
						num = 2;
						break;
					}
					goto IL_0100;
				case 1:
					((CharacterPerformGraph)(_characterGraph)).UpdateAfterAnim -= (Action)(new Action(_activeExpression.UpdateWeight));
					goto IL_0059;
				default:
					if ((UnityEngine.Object)(_characterGraph) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_0059;
				case 3:
					((ExpressionController)(_expressionController)).StopExpression((ActiveExpression)(_activeExpression));
					goto IL_0073;
				case 0:
					if (_activeExpression != null)
					{
						num = 1;
						break;
					}
					goto IL_0059;
				case 5:
					{
						_expressionController = null;
						_characterGraph = null;
						_performer = null;
						return;
					}
					IL_0100:
					num = 5;
					break;
					IL_0059:
					num = 6;
					break;
					IL_0073:
					num = 4;
					break;
				}
			}
		}
	}
}
