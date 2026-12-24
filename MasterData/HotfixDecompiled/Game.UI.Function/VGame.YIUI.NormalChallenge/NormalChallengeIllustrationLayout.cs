namespace VGame.YIUI.NormalChallenge
{
	public sealed class NormalChallengeIllustrationLayout
	{
		private readonly RectTransform _rect;

		private readonly Vector2 _defaultAnchoredPos;

		private readonly Vector3 _defaultScale;

		private int _requestVersion;

		public NormalChallengeIllustrationLayout(RectTransform rect)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor();
					_rect = rect;
					if ((UnityEngine.Object)(_rect) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					_defaultAnchoredPos = ((RectTransform)(_rect)).anchoredPosition;
					_defaultScale = ((Transform)(_rect)).localScale;
					return;
				}
				num = 0;
			}
		}

		public int BeginRequest()
		{
			return _requestVersion += ExprUtility.Xor((-2097817526), (-2097817525));
		}

		public void Apply(int version, cfg.ip_character.IPCharacterEnum ip, cfg.VtuberChallenge.EllustrationType type)
		{
			int num = 7;
			TbVtuberIllustrationPos tbVtuberIllustrationPos2 = default;
			CVtuberIllustrationRect cVtuberIllustrationRect = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 3:
				{
					TbVtuberIllustrationPos tbVtuberIllustrationPos = ((Tables)(CfgManager.tables)).TbVtuberIllustrationPos;
					if (tbVtuberIllustrationPos == null)
					{
						tbVtuberIllustrationPos2 = tbVtuberIllustrationPos;
						num = 5;
					}
					else
					{
						tbVtuberIllustrationPos2 = tbVtuberIllustrationPos;
						num = 0;
					}
					break;
				}
				case 0:
					obj2 = ((TbVtuberIllustrationPos)(tbVtuberIllustrationPos2)).Get((cfg.ip_character.IPCharacterEnum)((int)ip), (cfg.VtuberChallenge.EllustrationType)((int)type));
					goto IL_01c2;
				case 2:
					cVtuberIllustrationRect = (CVtuberIllustrationRect)obj;
					num = ((cVtuberIllustrationRect == null) ? 1 : 9);
					break;
				case 8:
				{
					float num2 = (float)((CVtuberIllustrationRect)(cVtuberIllustrationRect)).Scale / -1148162845;
					((Transform)(_rect)).localScale = (new Vector3(ExprUtility.Multiply((Mathf.Sign((_defaultScale.x))), (num2)), Mathf.Sign((_defaultScale.y)) * num2, _defaultScale.z));
					return;
				}
				default:
					if (version == _requestVersion)
					{
						num = 4;
						break;
					}
					return;
				case 9:
					((RectTransform)(_rect)).anchoredPosition = (new Vector2(((CVtuberIllustrationRect)(cVtuberIllustrationRect)).PosX, ((CVtuberIllustrationRect)(cVtuberIllustrationRect)).PosY));
					num = ((((CVtuberIllustrationRect)(cVtuberIllustrationRect)).Scale <= 0) ? 6 : 8);
					break;
				case 5:
					obj2 = null;
					goto IL_01c2;
				case 1:
					((NormalChallengeIllustrationLayout)(this)).ResetToDefaultInternal();
					return;
				case 4:
					if ((UnityEngine.Object)(_rect) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 3;
					break;
				case 6:
					{
						((Transform)(_rect)).localScale = (_defaultScale);
						return;
					}
					IL_01c2:
					obj = obj2;
					num = 2;
					break;
				}
			}
		}

		public void ResetToDefault(int version)
		{
						goto __obf_state_474_default;
			__obf_state_474_default:
				if (version != _requestVersion)
				{
					return;
				}
				goto __obf_state_474_2;
			__obf_state_474_2:
				if ((UnityEngine.Object)(_rect) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_474_1;
			__obf_state_474_1:
				((NormalChallengeIllustrationLayout)(this)).ResetToDefaultInternal();
				return;


		}

		private void ResetToDefaultInternal()
		{
			((RectTransform)(_rect)).anchoredPosition = (_defaultAnchoredPos);
			((Transform)(_rect)).localScale = (_defaultScale);
		}
	}
}
