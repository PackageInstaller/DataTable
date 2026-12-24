namespace VGame.YIUI.SkillDisplayHud
{
	public sealed class Item_Skill : Item_SkillBase
	{
		private DG.Tweening.Sequence _triggerSequence;

		private bool isRightSide;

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
			int num = 0;
			DG.Tweening.Sequence sequence = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = 2;
					continue;
				case 1:
					((Tween)(sequence)).Kill((((byte)(0))) != 0);
					goto case 3;
				case 2:
					_triggerSequence = null;
					return;
				}
				DG.Tweening.Sequence triggerSequence = _triggerSequence;
				if (triggerSequence == null)
				{
					sequence = triggerSequence;
					num = 3;
				}
				else
				{
					sequence = triggerSequence;
					num = 1;
				}
			}
		}

		public void SetIsRightSide(bool isRightSide)
		{
			this.isRightSide = isRightSide;
			((UIStateBinder)(((Item_SkillBase)(this)).u_ComIsRight)).ApplyState(((isRightSide ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((Item_SkillBase)(this)).u_UIItem_SkillTipsRight.OwnerGameObject)).SetActive(((isRightSide ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((Item_SkillBase)(this)).u_UIItem_SkillTips.OwnerGameObject)).SetActive(((((isRightSide ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
		}

		public void SetTriggerTips(ItemSkillComData item_SkillData)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					((Item_SkillTips)(((Item_SkillBase)(this)).u_UIItem_SkillTipsRight)).SetCfg((PassiveSkill)(item_SkillData.conf));
					((Item_SkillTips)(((Item_SkillBase)(this)).u_UIItem_SkillTipsRight)).SetCharacterIcon((item_SkillData.characterId));
					return;
				default:
					num = ((!isRightSide) ? 0 : 2);
					break;
				case 0:
					((Item_SkillTips)(((Item_SkillBase)(this)).u_UIItem_SkillTips)).SetCfg((PassiveSkill)(item_SkillData.conf));
					((Item_SkillTips)(((Item_SkillBase)(this)).u_UIItem_SkillTips)).SetCharacterIcon((item_SkillData.characterId));
					return;
				}
			}
		}

		public void TriggerTips(bool isRightSide, bool isActive)
		{
			int num = (isRightSide ? 3 : 1);
			while (true)
			{
				switch (num)
				{
				case 2:
					((ETTask)(((Animator)(((Item_SkillBase)(this)).u_ComItem_SkillAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.ShowHash), (1913848805), (1908845755), (0), (ExprUtility.Multiply((-1691519837), (0))), (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0))).Coroutine();
					return;
				case 1:
					((Item_SkillTips)(((Item_SkillBase)(this)).u_UIItem_SkillTips)).SwitchActive(((isActive ? ((byte)1) : ((byte)0))) != 0);
					goto IL_009e;
				default:
					((Item_SkillTips)(((Item_SkillBase)(this)).u_UIItem_SkillTipsRight)).SwitchActive(((isActive ? ((byte)1) : ((byte)0))) != 0);
					goto IL_009e;
				case 0:
					{
						((ETTask)(((Animator)(((Item_SkillBase)(this)).u_ComItem_SkillAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.HideHash), (1913848805), (1908845755), (0), (ExprUtility.Multiply((-1691519837), (0))), (ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Coroutine();
						return;
					}
					IL_009e:
					num = ((!isActive) ? 0 : 2);
					break;
				}
			}
		}

		public void SetCharacterIcon(int configId)
		{
			switch ((configId != 0) ? 0 : 1)
			{
			default:
				((GameObject)(((UnityEngine.Component)(((Item_SkillBase)(this)).u_ComHeadRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
				break;
			case 0:
				((GameObject)(((UnityEngine.Component)(((Item_SkillBase)(this)).u_ComHeadRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
				((ETTask)(((Image)(((Item_SkillBase)(this)).u_ComImg_HeadImage)).SetCharacterIconByID((configId), (((byte)(0))) != 0, (((byte)(1))) != 0, (ECharacterIconSize)(0)))).Coroutine();
				((Item_SkillTips)(((Item_SkillBase)(this)).u_UIItem_SkillTips)).SetCharacterIcon((configId));
				((Item_SkillTips)(((Item_SkillBase)(this)).u_UIItem_SkillTipsRight)).SetCharacterIcon((configId));
				break;
			}
		}

		public void SetCfg(PassiveSkill cfg)
		{
			int num = 0;
			Item_Skill item_Skill2 = default;
			Item_Skill item_Skill3 = default;
			int num3 = default;
			CharacterPassiveSkill characterPassiveSkill = default;
			while (true)
			{
				Item_Skill item_Skill;
				int num2;
				switch (num)
				{
				case 2:
					item_Skill = item_Skill2;
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0133;
				case 3:
					((Item_Skill)(item_Skill3)).ChangSkillItemState((num3));
					return;
				case 1:
					if (((CharacterPassiveSkill)(characterPassiveSkill)).CharacterUIType != (ECharacterPassiveUIType)2)
					{
						item_Skill2 = this;
						num = 2;
					}
					else
					{
						item_Skill2 = this;
						num = 4;
					}
					continue;
				case 4:
					{
						item_Skill = item_Skill2;
						num2 = 2;
						goto IL_0133;
					}
					IL_0133:
					num3 = num2;
					item_Skill3 = item_Skill;
					num = 3;
					continue;
				}
				((ETTask)(((Image)(((Item_SkillBase)(this)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(((PassiveSkill)(cfg)).Icon), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
				((ETTask)(((Image)(((Item_SkillBase)(this)).u_ComImg_Icon_greyImage)).SetImageSpriteByIconStr((string)(((PassiveSkill)(cfg)).Icon), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
				characterPassiveSkill = cfg as CharacterPassiveSkill;
				if (characterPassiveSkill != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public void ChangSkillItemState(int state)
		{
			int num = ((state != 0) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					((GameObject)(((UnityEngine.Component)(((Item_SkillBase)(this)).u_ComImg_Icon_greyImage)).gameObject)).SetActive((((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_SkillBase)(this)).u_ComImg_IconImage)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_SkillBase)(this)).u_ComUI_Item_Skill_EffectRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				case 0:
					((GameObject)(((UnityEngine.Component)(((Item_SkillBase)(this)).u_ComImg_Icon_greyImage)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_SkillBase)(this)).u_ComImg_IconImage)).gameObject)).SetActive((((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_SkillBase)(this)).u_ComUI_Item_Skill_EffectRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				case 4:
					if (state == 2)
					{
						num = 0;
						break;
					}
					return;
				case 1:
					((GameObject)(((UnityEngine.Component)(((Item_SkillBase)(this)).u_ComImg_Icon_greyImage)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_SkillBase)(this)).u_ComImg_IconImage)).gameObject)).SetActive((((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_SkillBase)(this)).u_ComUI_Item_Skill_EffectRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				case 2:
					num = ((state == (1)) ? 1 : 4);
					break;
				}
			}
		}

		public void PlayTriggerAnimation()
		{
			int num = 1;
			DG.Tweening.Sequence sequence = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((Tween)(sequence)).Kill((((byte)(0))) != 0);
					goto case 2;
				case 2:
					num = 0;
					break;
				default:
				{
					DG.Tweening.Sequence triggerSequence = _triggerSequence;
					if (triggerSequence == null)
					{
						sequence = triggerSequence;
						num = 2;
					}
					else
					{
						sequence = triggerSequence;
						num = 3;
					}
					break;
				}
				case 0:
				{
					RectTransform ownerRectTransform = OwnerRectTransform;
					((Transform)(ownerRectTransform)).localScale = (Vector3.one);
					((Graphic)(((Item_SkillBase)(this)).u_ComImg_IconImage)).color = (new Color(((Graphic)(((Item_SkillBase)(this)).u_ComImg_IconImage)).color.r, ((Graphic)(((Item_SkillBase)(this)).u_ComImg_IconImage)).color.g, ((Graphic)(((Item_SkillBase)(this)).u_ComImg_IconImage)).color.b, 1908845755));
					_triggerSequence = DOTween.Sequence();
					((DG.Tweening.Sequence)(_triggerSequence)).Append((Tween)(((TweenerCore<Vector3, Vector3, VectorOptions>)(((Transform)(ownerRectTransform)).DOScale((-1719887780), (1657413863)))).SetEase((Ease)(6))));
					((DG.Tweening.Sequence)(_triggerSequence)).Join((Tween)(((TweenerCore<Color, Color, ColorOptions>)(((Image)(((Item_SkillBase)(this)).u_ComImg_IconImage)).DOFade((1913848805), (1657413863)))).SetEase((Ease)(6))));
					((DG.Tweening.Sequence)(_triggerSequence)).AppendInterval((1555229842));
					((DG.Tweening.Sequence)(_triggerSequence)).Join((Tween)(((TweenerCore<Color, Color, ColorOptions>)(((Image)(((Item_SkillBase)(this)).u_ComImg_IconImage)).DOFade((1908845755), (1657413863)))).SetEase((Ease)(6))));
					((DG.Tweening.Sequence)(_triggerSequence)).AppendInterval((1555229842));
					((DG.Tweening.Sequence)(_triggerSequence)).Join((Tween)(((TweenerCore<Color, Color, ColorOptions>)(((Image)(((Item_SkillBase)(this)).u_ComImg_IconImage)).DOFade((1913848805), (1657413863)))).SetEase((Ease)(6))));
					((DG.Tweening.Sequence)(_triggerSequence)).AppendInterval((1555229842));
					((DG.Tweening.Sequence)(_triggerSequence)).Join((Tween)(((TweenerCore<Color, Color, ColorOptions>)(((Image)(((Item_SkillBase)(this)).u_ComImg_IconImage)).DOFade((1908845755), (1657413863)))).SetEase((Ease)(6))));
					((DG.Tweening.Sequence)(_triggerSequence)).AppendInterval((1555229842));
					((DG.Tweening.Sequence)(_triggerSequence)).Join((Tween)(((TweenerCore<Color, Color, ColorOptions>)(((Image)(((Item_SkillBase)(this)).u_ComImg_IconImage)).DOFade((1913848805), (1657413863)))).SetEase((Ease)(6))));
					((DG.Tweening.Sequence)(_triggerSequence)).AppendInterval((1555229842));
					((DG.Tweening.Sequence)(_triggerSequence)).Join((Tween)(((TweenerCore<Color, Color, ColorOptions>)(((Image)(((Item_SkillBase)(this)).u_ComImg_IconImage)).DOFade((1908845755), (1657413863)))).SetEase((Ease)(6))));
					((DG.Tweening.Sequence)(_triggerSequence)).AppendInterval((1555229842));
					((DG.Tweening.Sequence)(_triggerSequence)).Append((Tween)(((TweenerCore<Vector3, Vector3, VectorOptions>)(((Transform)(ownerRectTransform)).DOScale((1908845755), (-300083321)))).SetEase((Ease)(0x663CB294 ^ 1715253903))));
					((DG.Tweening.Sequence)(_triggerSequence)).SetUpdate((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((DG.Tweening.Sequence)(_triggerSequence)).SetLink((GameObject)(((UnityEngine.Component)(ownerRectTransform)).gameObject));
					return;
				}
				}
			}
		}
	}
}
