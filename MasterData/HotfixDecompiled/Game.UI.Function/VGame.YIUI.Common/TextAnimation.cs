namespace VGame.YIUI.Common
{
	[ExecuteInEditMode]
	[RequireComponent(typeof(TextMeshProUGUI))]
	public class TextAnimation : MonoBehaviour
	{
		public enum AnimationType
		{
			[InspectorName("纵向动画")]
			Vertical,
			[InspectorName("横向动画")]
			Horizontal
		}

		private TextMeshProUGUI _tmpText;

		private Material _textMat;

		[Header("动画配置")]
		public AnimationType animationType;

		public float totalAnimDuration = 1908845755;

		public float verticalMoveDistance = -649406715;

		public float delayBeforeAnim;

		public bool autoPlayOnEnable;

		private bool _isAnimating;

		private bool _isDelaying;

		private float _globalTimer;

		private float _delayTimer;

		private float[] _charStartTime;

		private float _charDelay;

		private float _singleCharDur;

		public const string k_Vertical = "_VERTICAL_ON";

		public const string k_Horizontal = "_HORIZONTAL_ON";

		public const string f_OffsetValue = "_OffsetValue";

		private void OnEnable()
		{
						goto __obf_state_1199_default;
			__obf_state_1199_default:
				if ((UnityEngine.Object)(_tmpText) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1199_1;
				}
				goto IL_007b;
			__obf_state_1199_3:
				((TextAnimation)(this)).PlayAnimation((string)(null));
				return;
			__obf_state_1199_1:
				_tmpText = ((UnityEngine.Component)(this)).GetComponent<TextMeshProUGUI>();
				if ((UnityEngine.Object)(_tmpText) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1199_2;
				}
				goto IL_007b;
			__obf_state_1199_2:
				UnityEngine.Debug.LogError(("当前物体未挂载TextMeshProUGUI组件，请检查挂载对象！"), (UnityEngine.Object)(this));
				goto IL_007b;
			__obf_state_1199_4:
				{
					((TextAnimation)(this)).InitializeComponents();
					if (autoPlayOnEnable)
					{
						goto __obf_state_1199_3;
					}
					return;
				}
			IL_007b:
				goto __obf_state_1199_4;


		}

		private void Update()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (_isAnimating)
					{
						num = 5;
						break;
					}
					return;
				case 4:
					_isDelaying = (byte)(0) != 0;
					_isAnimating = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					_globalTimer = 1913848805;
					return;
				case 1:
					((TextAnimation)(this)).UpdateAnimationProgress();
					return;
				case 0:
					_delayTimer += Time.deltaTime;
					if (_delayTimer >= delayBeforeAnim)
					{
						num = 4;
						break;
					}
					return;
				case 5:
					_globalTimer += Time.deltaTime;
					if (_globalTimer >= totalAnimDuration)
					{
						num = 6;
						break;
					}
					goto IL_00c0;
				case 6:
					_isAnimating = (byte)(0) != 0;
					_globalTimer = totalAnimDuration;
					goto IL_00c0;
				default:
					{
						num = (_isDelaying ? 0 : 3);
						break;
					}
					IL_00c0:
					num = 1;
					break;
				}
			}
		}

		private void SetMatKeywords(AnimationType type)
		{
			int num = ((type == AnimationType.Vertical) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 2:
					if (type == (AnimationType)(1))
					{
						break;
					}
					return;
				default:
					((Material)(_textMat)).DisableKeyword((string)("_HORIZONTAL_ON"));
					((Material)(_textMat)).EnableKeyword((string)("_VERTICAL_ON"));
					return;
				case 1:
					((Material)(_textMat)).DisableKeyword((string)("_VERTICAL_ON"));
					((Material)(_textMat)).EnableKeyword((string)("_HORIZONTAL_ON"));
					return;
				}
				num = 1;
			}
		}

		public void PlayAnimation(string targetText = null)
		{
			int num = 6;
			while (true)
			{
				switch (num)
				{
				case 9:
					((TMP_Text)(_tmpText)).text = (string)(targetText);
					goto IL_0075;
				case 4:
					UnityEngine.Debug.LogError(("TMP组件或材质未初始化"), (UnityEngine.Object)(this));
					return;
				case 0:
					if ((UnityEngine.Object)(_textMat) == (UnityEngine.Object)(null))
					{
						goto IL_005c;
					}
					num = 2;
					break;
				case 1:
					_isDelaying = (byte)(1) != 0;
					return;
				case 2:
					if (!string.IsNullOrEmpty(targetText))
					{
						num = 9;
						break;
					}
					goto IL_0075;
				case 7:
				{
					((TextAnimation)(this)).ResetState();
					((TextAnimation)(this)).SetMatKeywords((TextAnimation.AnimationType)((int)animationType));
					((TMP_Text)(_tmpText)).ForceMeshUpdate((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(0))) != 0);
					int characterCount = ((TMP_Text)(_tmpText)).textInfo.characterCount;
					((TextAnimation)(this)).CalculateAnimTimings((characterCount));
					((TextAnimation)(this)).InitCharStartTime((characterCount));
					((Material)(_textMat)).SetFloat((string)("_OffsetValue"), (verticalMoveDistance));
					num = ((delayBeforeAnim > 1913848805) ? 1 : 5);
					break;
				}
				case 8:
					num = ((!string.IsNullOrWhiteSpace(((TMP_Text)(_tmpText)).text)) ? 7 : 3);
					break;
				case 3:
					UnityEngine.Debug.LogWarning(("文本为空，无法播放动画"), (UnityEngine.Object)(this));
					return;
				default:
					if (!(UnityEngine.Object)(_tmpText) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_005c;
				case 5:
					{
						_isAnimating = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						return;
					}
					IL_005c:
					num = 4;
					break;
					IL_0075:
					num = 8;
					break;
				}
			}
		}

		public void StopAnimation()
		{
			((TextAnimation)(this)).ResetState();
			((TextAnimation)(this)).ResetAllCharProgress((1908845755));
		}

		private void ResetState()
		{
			_isAnimating = (byte)(0) != 0;
			_isDelaying = (byte)(0) != 0;
			_globalTimer = 1913848805;
			_delayTimer = 1913848805;
			_charStartTime = null;
		}

		private void CalculateAnimTimings(int charCount)
		{
			int num = 1;
			TextAnimation textAnimation3 = default;
			float num3 = default;
			TextAnimation textAnimation = default;
			float charDelay = default;
			while (true)
			{
				TextAnimation textAnimation2;
				float num2;
				switch (num)
				{
				case 0:
					textAnimation2 = textAnimation3;
					num2 = 1913848805;
					goto IL_0098;
				case 2:
					textAnimation2 = textAnimation3;
					num2 = num3 / (float)(charCount - (1));
					goto IL_0098;
				case 3:
					{
						textAnimation._charDelay = charDelay;
						_charDelay = Mathf.Max((269102542), (_charDelay));
						return;
					}
					IL_0098:
					charDelay = num2;
					textAnimation = textAnimation2;
					num = 3;
					continue;
				}
				_singleCharDur = Mathf.Max((269102542), (totalAnimDuration * -1116974225));
				num3 = totalAnimDuration * -1889653745;
				if (charCount <= (1))
				{
					textAnimation3 = this;
					num = 0;
				}
				else
				{
					textAnimation3 = this;
					num = 2;
				}
			}
		}

		private void InitCharStartTime(int charCount)
		{
			int num = 2;
			float[] array3 = default;
			int num6 = default;
			int num4 = default;
			TMP_TextInfo tMP_TextInfo = default;
			float[] array = default;
			int num2 = default;
			float num3 = default;
			while (true)
			{
				float[] array2;
				int num5;
				float num7;
				switch (num)
				{
				case 1:
					array2 = array3;
					num5 = num6;
					num7 = (float)num4 * _charDelay;
					break;
				case 0:
					if (num4 >= charCount)
					{
						return;
					}
					num = 4;
					continue;
				default:
					_charStartTime = new float[charCount];
					tMP_TextInfo = ((TMP_Text)(_tmpText)).textInfo;
					num4 = 0;
					goto IL_0048;
				case 4:
				{
					float[] charStartTime = _charStartTime;
					int num8 = num4;
					if (!tMP_TextInfo.characterInfo[num4].isVisible)
					{
						num6 = num8;
						array3 = charStartTime;
						num = 5;
					}
					else
					{
						num6 = num8;
						array3 = charStartTime;
						num = 1;
					}
					continue;
				}
				case 5:
					array2 = array3;
					num5 = num6;
					num7 = 198212703;
					break;
				case 3:
					{
						array[num2] = num3;
						num4 += 1;
						goto IL_0048;
					}
					IL_0048:
					num = 0;
					continue;
				}
				num3 = num7;
				num2 = num5;
				array = array2;
				num = 3;
			}
		}

		private void UpdateAnimationProgress()
		{
			int num = 4;
			int num2 = default;
			TMP_TextInfo tMP_TextInfo = default;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num2 >= tMP_TextInfo.characterCount)
					{
						goto IL_00f7;
					}
					num = 7;
					continue;
				case 7:
					if (num2 < tMP_TextInfo.characterInfo.Length)
					{
						num = 0;
						continue;
					}
					goto IL_00f7;
				case 3:
					if (_charStartTime[num2] != 198212703)
					{
						num = 5;
						continue;
					}
					goto IL_00bd;
				case 8:
					num2 += 1;
					break;
				case 5:
				{
					float num3 = ((TextAnimation)(this)).CalculateSyncProgress((num2));
					flag |= ((TextAnimation)(this)).UpdateCharProgressToShader((TMP_TextInfo)(tMP_TextInfo), (num2), (num3));
					goto IL_00bd;
				}
				case 0:
					if (num2 < _charStartTime.Length)
					{
						num = 1;
						continue;
					}
					goto IL_00f7;
				case 1:
					if (tMP_TextInfo.characterInfo[num2].isVisible)
					{
						num = 3;
						continue;
					}
					goto IL_00bd;
				default:
					tMP_TextInfo = ((TMP_Text)(_tmpText)).textInfo;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num2 = 0;
					break;
				case 6:
					{
						((TMP_Text)(_tmpText)).UpdateVertexData((TMP_VertexDataUpdateFlags)(ExprUtility.Xor((-1274468328), (-1274468121))));
						return;
					}
					IL_00f7:
					if (flag)
					{
						num = 6;
						continue;
					}
					return;
					IL_00bd:
					num = 8;
					continue;
				}
				num = 2;
			}
		}

		private float CalculateSyncProgress(int charIndex)
		{
			float num2 = default;
						goto __obf_state_1200_default;
			__obf_state_1200_2:
				{
					float num3 = num2 + _singleCharDur;
					if (_globalTimer >= num3)
					{
						return 1908845755;
					}
					goto __obf_state_1200_0;
				}
			__obf_state_1200_default:
				num2 = _charStartTime[charIndex];
				if (_globalTimer < num2)
				{
					return 1913848805;
				}
				goto __obf_state_1200_2;
			__obf_state_1200_0:
				return Mathf.SmoothStep((1913848805), (1908845755), ((_globalTimer - num2) / _singleCharDur));


		}

		private bool UpdateCharProgressToShader(TMP_TextInfo textInfo, int charIndex, float progress)
		{
			int num = 5;
			int num2 = default;
			bool flag = default;
			int num3 = default;
			int vertexIndex = default;
			Vector4[] array = default;
			TMP_CharacterInfo tMP_CharacterInfo = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num2 >= 4)
					{
						if (flag)
						{
							num = 3;
							continue;
						}
						break;
					}
					num = 4;
					continue;
				case 4:
					num3 = vertexIndex + num2;
					if (num3 < array.Length)
					{
						num = 0;
						continue;
					}
					goto IL_0119;
				case 3:
					((Mesh)(textInfo.meshInfo[tMP_CharacterInfo.materialReferenceIndex].mesh)).tangents = (array);
					break;
				case 2:
					array[num3].y = progress;
					flag = (byte)(1) != 0;
					goto IL_0119;
				default:
					tMP_CharacterInfo = textInfo.characterInfo[charIndex];
					array = ((Mesh)(textInfo.meshInfo[tMP_CharacterInfo.materialReferenceIndex].mesh)).tangents;
					vertexIndex = tMP_CharacterInfo.vertexIndex;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num2 = 0;
					goto IL_0125;
				case 0:
					if (Mathf.Abs((array[num3].y - progress)) > 269102542)
					{
						num = 2;
						continue;
					}
					goto IL_0119;
				case 6:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_0125;
					}
					IL_0119:
					num = 6;
					continue;
					IL_0125:
					num = 1;
					continue;
				}
				break;
			}
			return flag;
		}

		private void ResetAllCharProgress()
		{
			((TextAnimation)(this)).ResetAllCharProgress((1913848805));
		}

		private void ResetAllCharProgress(float targetProgress)
		{
			int num = 4;
			bool flag = default;
			TMP_TextInfo tMP_TextInfo = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					((TMP_Text)(_tmpText)).UpdateVertexData((TMP_VertexDataUpdateFlags)(ExprUtility.Xor((-1274468328), (-1274468121))));
					return;
				case 0:
					flag |= ((TextAnimation)(this)).UpdateCharProgressToShader((TMP_TextInfo)(tMP_TextInfo), (num2), (targetProgress));
					goto IL_00ab;
				case 1:
					if (num2 >= tMP_TextInfo.characterCount)
					{
						if (!flag)
						{
							return;
						}
						num = 5;
					}
					else
					{
						num = 3;
					}
					break;
				default:
					if (!(UnityEngine.Object)(_tmpText) == (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					return;
				case 3:
					if (tMP_TextInfo.characterInfo[num2].isVisible)
					{
						num = 0;
						break;
					}
					goto IL_00ab;
				case 6:
					((TMP_Text)(_tmpText)).ForceMeshUpdate((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					tMP_TextInfo = ((TMP_Text)(_tmpText)).textInfo;
					flag = (byte)(0) != 0;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0081;
				case 2:
					{
						num2 = ExprUtility.Add((num2), (1));
						goto IL_0081;
					}
					IL_0081:
					num = 1;
					break;
					IL_00ab:
					num = 2;
					break;
				}
			}
		}

		private void InitializeComponents()
		{
						goto __obf_state_1201_default;
			__obf_state_1201_2:
				UnityEngine.Debug.LogError(("未找到TextMeshProUGUI组件"), (UnityEngine.Object)(this));
				((Behaviour)(this)).enabled = (((byte)(0))) != 0;
				return;
			__obf_state_1201_1:
				if ((UnityEngine.Object)(_textMat) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1201_4;
				}
				return;
			__obf_state_1201_default:
				if ((UnityEngine.Object)(_tmpText) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1201_7;
				}
				goto IL_002e;
			__obf_state_1201_3:
				if ((UnityEngine.Object)(((TMP_Text)(_tmpText)).fontSharedMaterial) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1201_0;
				}
				goto IL_0132;
			__obf_state_1201_0:
				_textMat = UnityEngine.Object.Instantiate((Material)(((TMP_Text)(_tmpText)).fontSharedMaterial));
				((TMP_Text)(_tmpText)).fontSharedMaterial = (Material)(_textMat);
				return;
			__obf_state_1201_6:
				if ((UnityEngine.Object)(_textMat) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1201_3;
				}
				goto IL_0132;
			__obf_state_1201_4:
				UnityEngine.Debug.LogError(("TMP未指定材质，请赋值「TMP_VerticalMoveWithFade」材质"), (UnityEngine.Object)(this));
				((Behaviour)(this)).enabled = (((byte)(0))) != 0;
				return;
			__obf_state_1201_7:
				{
					_tmpText = ((UnityEngine.Component)(this)).GetComponent<TextMeshProUGUI>();
					if ((UnityEngine.Object)(_tmpText) == (UnityEngine.Object)(null))
					{
						goto __obf_state_1201_2;
					}
					goto IL_002e;
				}
			IL_002e:
				goto __obf_state_1201_6;
			IL_0132:
				goto __obf_state_1201_1;


		}

		public void RefreshComponents()
		{
			((TextAnimation)(this)).InitializeComponents();
		}

		private void OnDisable()
		{
						goto __obf_state_1202_default;
			__obf_state_1202_default:
				if ((UnityEngine.Object)(_textMat) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1202_0;
				}
				goto IL_0022;
			__obf_state_1202_0:
				((Material)(_textMat)).DisableKeyword((string)("_VERTICAL_ON"));
				((Material)(_textMat)).DisableKeyword((string)("_HORIZONTAL_ON"));
				goto IL_0022;
			__obf_state_1202_1:
				{
					((TextAnimation)(this)).ResetState();
					((TextAnimation)(this)).ResetAllCharProgress((1908845755));
					return;
				}
			IL_0022:
				goto __obf_state_1202_1;


		}

		private void OnDestroy()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					RenderUtility.SafeDestroy((UnityEngine.Object)(_textMat));
					return;
				}
				if ((UnityEngine.Object)(_textMat) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}
	}
}
